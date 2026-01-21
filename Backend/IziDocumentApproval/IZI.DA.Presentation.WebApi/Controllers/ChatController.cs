using Microsoft.AspNetCore.Mvc;
using System.Net.Http.Headers;
using System.Text;
using System.Text.Json;
using IZI.DA.Application.Interface.Interface.IRepositories;
using IZI.DA.Application.Implement.Repositories;
using static System.Net.WebRequestMethods;
using System.Security.Cryptography;
using GemBox.Document;
using DocumentFormat.OpenXml.Packaging;

namespace IZI.DA.Presentation.WebApi.Controllers;

[ApiController]
[Route("api/v1/chatbot")]
public class ChatController : ControllerBase
{
    private readonly HttpClient _http;
    private readonly IConfiguration _config;
    private readonly IChatRepository _chatRepository;

    public ChatController(IConfiguration config, IChatRepository chatRepository)
    {
        _config = config;
        _chatRepository = chatRepository;

        _http = new HttpClient
        {
            BaseAddress = new Uri("https://api.groq.com/openai/")
        };

        var apiKey = _config["Groq:ApiKey"];
        _http.DefaultRequestHeaders.Authorization =
            new AuthenticationHeaderValue("Bearer", apiKey);
    }

    [HttpPost("chatAI")]
    public async Task<IActionResult> Ask([FromBody] ChatRequest request)
    {
        if (string.IsNullOrWhiteSpace(request.Question))
            return BadRequest("Vui lòng nhập câu hỏi.");

        var classifyBody = new
        {
            model = _config["Groq:Model"],
            messages = new[]
      {
        new {
            role = "system",
            content = @"
                        Phân loại câu hỏi.
                        Nếu câu hỏi liên quan đến phần mềm, hệ thống, nghiệp vụ, chức năng sử dụng phần mềm,phần mềm iziwork
                        thì chỉ trả về đúng chữ: system
                        Nếu câu hỏi chỉ trò chuyện, không liên quan phần mềm
                        thì chỉ trả về đúng chữ: chat.
                        Không trả lời thêm bất kỳ nội dung nào khác."
                },
                new { role = "user", content = request.Question }
            },
            temperature = 0,          
            max_tokens = 10,          
            response_format = new { type = "text" }  
        };

        var classifyJson = JsonSerializer.Serialize(classifyBody);
        var classifyRequest = new HttpRequestMessage(HttpMethod.Post, "v1/chat/completions")
        {
            Content = new StringContent(classifyJson, Encoding.UTF8, "application/json")
        };

        var classifyResp = await _http.SendAsync(classifyRequest);
        var classifyResult = await classifyResp.Content.ReadAsStringAsync();

        var classifyDoc = JsonDocument.Parse(classifyResult);
        var classifyAnswer = classifyDoc.RootElement
            .GetProperty("choices")[0]
            .GetProperty("message")
            .GetProperty("content")
            .GetString()
            ?.Trim()
        ?.ToLower();

        bool isSystemQuestion = classifyAnswer == "system";


        string manualText = FindBestManual(request.Question);


        object body;

        if (isSystemQuestion)
        {
            body = new
            {
                model = _config["Groq:Model"],
                messages = new[]
                {
                    new {
                        role = "system",
                                content =$@"
                                    Bạn là trợ lý AI của hệ thống.
                                    Chỉ được trả lời dựa trên tài liệu hướng dẫn dưới đây.
                                    Không dùng emoji, không markdown.
                                    Nếu tài liệu không có thông tin phù hợp thì trả lời:
                                    'Xin lỗi, tài liệu hiện chưa hỗ trợ nội dung này.'
                                    Tài liệu:
                                    {manualText}"
                            },
                            new { role = "user", content = request.Question }
                        },
                max_tokens = 600
            };
        }
        else
        {
            
            body = new
            {
                model = _config["Groq:Model"],
                messages = new[]
                {
                            new {
                                role = "system",
                                content = "Bạn là trợ lý AI thân thiện, trả lời tiếng Việt, dễ hiểu, không emoji, không markdown."
                            },
                            new { role = "user", content = request.Question }
                        },
                max_tokens = 500
            };
        }

       
        var json = JsonSerializer.Serialize(body);
        var httpRequest = new HttpRequestMessage(HttpMethod.Post, "v1/chat/completions")
        {
            Content = new StringContent(json, Encoding.UTF8, "application/json")
        };

        var resp = await _http.SendAsync(httpRequest);

        if (!resp.IsSuccessStatusCode)
        {
            var err = await resp.Content.ReadAsStringAsync();
            return StatusCode((int)resp.StatusCode, err);
        }

        var resultJson = await resp.Content.ReadAsStringAsync();
        var doc = JsonDocument.Parse(resultJson);

        var answer = doc.RootElement
            .GetProperty("choices")[0]
            .GetProperty("message")
            .GetProperty("content")
            .GetString();

        return Ok(new { answer });
    }

    private string FindBestManual(string question)
    {
        var dir = Path.Combine(Directory.GetCurrentDirectory(), "Manual");

        var files = Directory.GetFiles(dir, "*.docx");

        string bestContent = "";
        int bestScore = 0;

        foreach (var file in files)
        {
            var text = ReadDocx(file);
            int score = 0;

            foreach (var word in question.Split(' '))
            {
                if (text.Contains(word, StringComparison.OrdinalIgnoreCase))
                    score++;
            }

            if (score > bestScore)
            {
                bestScore = score;
                bestContent = text;
            }
        }

        // đảm bảo không quá lớn
        if (bestContent.Length > 8000)
            bestContent = bestContent.Substring(0, 8000);

        return bestContent;
    }
    [HttpGet("split-manual")]
    public async Task<IActionResult> Split()
    {
        await _chatRepository.SplitDocByHeading();
        return Ok("Done Split File!");
    }
    private string ReadDocx(string path)
    {
        byte[] bytes = System.IO.File.ReadAllBytes(path);

        using var ms = new MemoryStream(bytes);
        using var doc = WordprocessingDocument.Open(ms, false);

        return doc.MainDocumentPart.Document.Body.InnerText;
    }

}

public class ChatRequest
{
    public string Question { get; set; } = string.Empty;
}
