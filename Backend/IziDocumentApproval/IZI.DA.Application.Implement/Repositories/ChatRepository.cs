using Dapper;
using DocumentFormat.OpenXml.Packaging;
using IZI.DA.Application.Dto.DTOs;
using IZI.DA.Application.Interface.Interface.IRepositories;
using IZI.DA.Application.Queries.Queries;
using IZI.DA.Application.Utilities.Utils;
using IZI.DA.Domain.Core.Entities;
using Mapster;
using Microsoft.Data.SqlClient;
using Microsoft.Extensions.Configuration;
using System.Data;
using System.Text;
using Xceed.Words.NET;

namespace IZI.DA.Application.Implement.Repositories;


public class ChatRepository : IChatRepository
{
    #region ===[ Private Members ]=============================================================

    private readonly IConfiguration _configuration;
    private readonly HttpClient _http;


    #endregion

    #region ===[ Constructor ]=================================================================

    public ChatRepository(IConfiguration configuration)
    {
        _configuration = configuration;
        _http = new HttpClient
        {
            BaseAddress = new Uri("https://api.groq.com/openai/")
        };
        var apiKey = _configuration["Groq:ApiKey"];
        _http.DefaultRequestHeaders.Authorization = new System.Net.Http.Headers.AuthenticationHeaderValue("Bearer", apiKey);
    }

    public async Task<string> ReadManual()
    {
        var path = Path.Combine(Directory.GetCurrentDirectory(), "Manual", "HDSD_PM_IZIWORK_V1.4.docx");

        using var doc = WordprocessingDocument.Open(path, false);
        var body = doc.MainDocumentPart.Document.Body;

        return body.InnerText;
    }
  

    public async Task SplitDocByHeading()
    {
        var path = Path.Combine(Directory.GetCurrentDirectory(), "Manual", "HDSD_PM_IZIWORK_V1.4.docx");

        using var doc = WordprocessingDocument.Open(path, false);
        var body = doc.MainDocumentPart.Document.Body;

        var parts = new List<string>();
        var sb = new StringBuilder();

        foreach (var p in body.Elements<DocumentFormat.OpenXml.Wordprocessing.Paragraph>())
        {
            var styleId = p.ParagraphProperties?
                .ParagraphStyleId?
                .Val?
                .Value;

            if (!string.IsNullOrEmpty(styleId) &&
                (styleId.Contains("Heading1") ||
                 styleId.Contains("Heading2") ||
                 styleId.Contains("Title")))
            {
                if (sb.Length > 0)
                {
                    parts.Add(sb.ToString());
                    sb.Clear();
                }
            }

            sb.AppendLine(p.InnerText);
        }

        if (sb.Length > 0)
            parts.Add(sb.ToString());

        var dir = Path.Combine(Directory.GetCurrentDirectory(), "Manual/ManualSplit");
        Directory.CreateDirectory(dir);

        for (int i = 0; i < parts.Count; i++)
        {
            await File.WriteAllTextAsync(
                Path.Combine(dir, $"part-{i + 1}.txt"),
                parts[i]);
        }
    }
    #endregion

}
