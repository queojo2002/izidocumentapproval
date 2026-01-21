using IZI.DA.Application.Dto.DTOs;
using IZI.DA.Application.Interface;
using IZI.DA.Application.Interface.Interface.IServices;
using IZI.DA.Application.Utilities.Utils;
using IZI.DA.Domain.Kernel.Utils;
using IZI.DA.Presentation.Validation.Models.AttachmentFile;
using IZI.DA.Presentation.WebApi.Permission;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.StaticFiles;
using System.Net.Http.Headers;
using System.Net.Mail;
namespace IZI.DA.Presentation.WebApi.Controllers;


[ApiController]
[Route("api/v1/attachmentFile")]
public class AttachmentFileController : ControllerBase
{
    private readonly IUnitOfWork _unitOfWork;
    private readonly ILogger<AttachmentFileController> _logger;
    private string _uploadedFilesFolder = null;
    private string _printDocuments = null;
    private string _printApp = null;
    private string _uploadedTemplate = null;
    private readonly IWebHostEnvironment _env;
    private readonly IConfiguration _configuration;
    private readonly ICloudinaryService _cloudinaryService;


    public AttachmentFileController(IWebHostEnvironment env, IUnitOfWork unitOfWork, ILogger<AttachmentFileController> logger, IConfiguration configuration, ICloudinaryService cloudinaryService)
    {

        _uploadedFilesFolder = Path.Combine(env.ContentRootPath, "Attachments");
        _printApp = Path.Combine(env.ContentRootPath, "Templates/Word");
        _printDocuments = Path.Combine(env.ContentRootPath, "PrintDocument");
        _uploadedTemplate = Path.Combine(env.ContentRootPath, "UploadTemplate");
        _logger = logger;
        _unitOfWork = unitOfWork;
        _env = env;
        _configuration = configuration;
        _cloudinaryService = cloudinaryService;
        Directory.CreateDirectory(_uploadedFilesFolder);
        Directory.CreateDirectory(_printApp);
        Directory.CreateDirectory(_printDocuments);
        Directory.CreateDirectory(_uploadedTemplate);
    }

    [RequestFormLimits(MultipartBodyLengthLimit = 1000 * 1024 * 1024)]
    [DisableRequestSizeLimit]
    [HttpPost]
    [Route("uploadFiles")]
    [Consumes("multipart/form-data")]
    [Authorize(ListRole.User)]
    public async Task<IActionResult> UploadFiles()
    {
        var idUserCurrent = (Guid)Request.HttpContext.Items["UserId"]!;
        var nameUserCurrent = (string)Request.HttpContext.Items["UserName"]!;

        try
        {

            var files = Request.Form.Files;
            var sizeInMb = _configuration.GetValue<int>("SizeUpload:Size");

            foreach (var file in files)
            {
                if (file.Length > sizeInMb * 1024L * 1024L)
                {
                    return BadRequest($"Kích thước file không được vượt quá {sizeInMb} MB");
                }
            }

            List<AttachmentFileDTO> fileResults = new List<AttachmentFileDTO>();

            foreach (var file in files)
            {
                string linkDownload = string.Empty;

                if (file.Length > 0)
                {
                    var fileName = ContentDispositionHeaderValue
                                    .Parse(file.ContentDisposition)
                                    .FileName!
                                    .Trim('"');

                    string originalFileName = fileName;
                    string fileUniqueName = $"{Path.GetFileNameWithoutExtension(originalFileName)}_{Guid.NewGuid()}{Path.GetExtension(originalFileName)}";
                    string filePath = Path.Combine(_uploadedFilesFolder, fileUniqueName);

                    if (System.IO.File.Exists(filePath))
                    {
                        System.IO.File.Delete(filePath);
                    }

                    using (var stream = new FileStream(filePath, FileMode.Create))
                    {
                        await file.CopyToAsync(stream);

                        var uploadResult = await _cloudinaryService.UploadExcelAsync(stream, fileUniqueName, "document-templates-data");

                        linkDownload = uploadResult.SecureUrl?.ToString() ?? string.Empty;
                    }

                    AttachmentFileDTO attachmentFileDTO = new AttachmentFileDTO
                    {
                        Id = Guid.NewGuid(),
                        FileName = originalFileName,
                        Extension = Path.GetExtension(originalFileName),
                        FileDisplayName = originalFileName,
                        FileUniqueName = fileUniqueName,
                        Size = (int)Math.Ceiling(file.Length / 1024.0),
                        Type = file.ContentType,
                        LinkDownload = linkDownload
                    };

                    var result = await _unitOfWork.AttachmentFile.InsertAsync(attachmentFileDTO, idUserCurrent, nameUserCurrent);

                    if (result.Success)
                    {
                        fileResults.Add(attachmentFileDTO);
                    }

                }
            }

            return Ok(new TemplateApi<AttachmentFileDTO>(null, fileResults.ToArray(), "Tải tệp thành công!", true, 0, 0, 0, 0));
        }
        catch (Exception ex)
        {
            _logger.LogError(ex.Message);

            return Ok(new TemplateApi<AttachmentFileDTO>(null, null, "Có lỗi khi tải tệp!" + ex.Message, false, 0, 0, 0, 0));
        }
    }
    [HttpPut("uploadByFileName")]
    [Authorize(ListRole.User)]
    [Consumes("multipart/form-data")]
    [DisableRequestSizeLimit]
    public async Task<IActionResult> UploadByFileName([FromForm] AttachmentFileRequest attachmentFileRequest)
    {
        var idUserCurrent = (Guid)Request.HttpContext.Items["UserId"]!;
        var nameUserCurrent = (string)Request.HttpContext.Items["UserName"]!;

        try
        {
            var file = Request.Form.Files.FirstOrDefault();
            if (file == null || file.Length == 0)
                return BadRequest("Không nhận được file từ client!");
            if (!string.IsNullOrEmpty(attachmentFileRequest.FileUniqueName))
            {
                var oldFilePath = Path.Combine(_uploadedFilesFolder, attachmentFileRequest.FileUniqueName);

                if (System.IO.File.Exists(oldFilePath))
                {
                    System.IO.File.Delete(oldFilePath);
                    _logger.LogInformation("Đã xóa file cũ: " + oldFilePath);
                }
            }
            var sizeInMb = _configuration.GetValue<int>("SizeUpload:Size");
            if (file.Length > sizeInMb * 1024L * 1024L)
                return BadRequest($"Kích thước file không được vượt quá {sizeInMb} MB");

            var extension = Path.GetExtension(file.FileName);

            string fileUniqueName = $"{Path.GetFileNameWithoutExtension(attachmentFileRequest.FileName)}_{Guid.NewGuid()}{extension}";
            string savePath = Path.Combine(_uploadedFilesFolder, fileUniqueName);

            using (var stream = new FileStream(savePath, FileMode.Create))
            {
                await file.CopyToAsync(stream);
            }
            string linkDownload = string.Empty;

            using (var stream = new FileStream(savePath, FileMode.Open))
            {
                var uploadResult = await _cloudinaryService.UploadExcelAsync(
                    stream,
                    fileUniqueName,
                    "document-templates-data"
                );

                linkDownload = uploadResult?.SecureUrl?.ToString() ?? string.Empty;
            }

            var dto = new AttachmentFileDTO
            {
                Id = attachmentFileRequest.AttachmentId??Guid.Empty,
                FileName = attachmentFileRequest.FileName,
                Extension = extension,
                FileDisplayName = attachmentFileRequest.FileName,
                FileUniqueName = fileUniqueName,
                Size = (int)Math.Ceiling(file.Length / 1024.0),
                Type = "application/vnd.openxmlformats-officedocument.wordprocessingml.document",
                LinkDownload = linkDownload
            };
            await _unitOfWork.AttachmentFile.RemoveListByIdAsync(attachmentFileRequest.AttachmentId??Guid.Empty, idUserCurrent,nameUserCurrent);
            var result = await _unitOfWork.AttachmentFile.InsertAsync(dto, idUserCurrent, nameUserCurrent);
            
            //var result = await _unitOfWork.AttachmentFile.UpdateListByFileNameAsync(attachmentFileRequest.FileName, attachmentFileRequest.DocumentId??Guid.Empty, attachmentFileRequest.AttachmentId??Guid.Empty, idUserCurrent);

            _logger.LogInformation("Thành công : {message}", result.Message);

            return Ok(result);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, ex.Message);
            return Ok(new TemplateApi<AttachmentFileDTO>(
                null,
                null,
                "Có lỗi khi thao tác file! " + ex.Message,
                false,
                0, 0, 0, 0
            ));
        }
    }

    [RequestFormLimits(MultipartBodyLengthLimit = 1000 * 1024 * 1024)]
    [DisableRequestSizeLimit]
    [HttpPost]
    [Route("uploadFilesPrinter")]
    [Consumes("multipart/form-data")]
    [Authorize(ListRole.User)]
    public async Task<IActionResult> UploadFilesPrinter()
    {
        var idUserCurrent = (Guid)Request.HttpContext.Items["UserId"]!;
        var nameUserCurrent = (string)Request.HttpContext.Items["UserName"]!;

        try
        {

            var files = Request.Form.Files;
            var sizeInMb = _configuration.GetValue<int>("SizeUpload:Size");
            foreach (var file in files)
            {
                if (file.Length > sizeInMb * 1024L * 1024L)
                {
                    return BadRequest($"Kích thước file không được vượt quá {sizeInMb} MB");
                }
            }
            List<AttachmentFileDTO> fileResults = new List<AttachmentFileDTO>();

            foreach (var file in files)
            {
                if (file.Length > 0)
                {
                    var fileName = ContentDispositionHeaderValue
                                    .Parse(file.ContentDisposition)
                                    .FileName!
                                    .Trim('"');

                    string originalFileName = fileName;
                    string fileUniqueName = $"{Path.GetFileNameWithoutExtension(originalFileName)}{Path.GetExtension(originalFileName)}";
                    string filePath = Path.Combine(_printApp, fileUniqueName);

                    if (System.IO.File.Exists(filePath))
                    {
                        System.IO.File.Delete(filePath);
                    }

                    using (var stream = new FileStream(filePath, FileMode.Create))
                    {
                        await file.CopyToAsync(stream);
                    }

                    AttachmentFileDTO attachmentFileDTO = new AttachmentFileDTO
                    {
                        Id = Guid.NewGuid(),
                        FileName = originalFileName,
                        Extension = Path.GetExtension(originalFileName),
                        FileDisplayName = originalFileName,
                        FileUniqueName = fileUniqueName,
                        Size = (int)Math.Ceiling(file.Length / 1024.0),
                        Type = file.ContentType
                    };

                    var result = await _unitOfWork.AttachmentFile.InsertAsync(attachmentFileDTO, idUserCurrent, nameUserCurrent);

                    if (result.Success)
                    {
                        fileResults.Add(attachmentFileDTO);
                    }

                }
            }

            return Ok(new TemplateApi<AttachmentFileDTO>(null, fileResults.ToArray(), "Tải tệp thành công!", true, 0, 0, 0, 0));
        }
        catch (Exception ex)
        {
            _logger.LogError(ex.Message);

            return Ok(new TemplateApi<AttachmentFileDTO>(null, null, "Có lỗi khi tải tệp!" + ex.Message, false, 0, 0, 0, 0));
        }
    }

    [HttpGet("Preview/{fileName}")]
    public IActionResult Preview(string fileName)
    {
        var filePath = Path.Combine(_env.ContentRootPath, "Attachments", fileName);

        if (!System.IO.File.Exists(filePath))
            return NotFound();

        var ext = Path.GetExtension(fileName).ToLowerInvariant();

        // Nếu là PDF hoặc ảnh -> trả trực tiếp
        if (ext == ".pdf")
            return PhysicalFile(filePath, "application/pdf");

        if (ext == ".jpg" || ext == ".jpeg")
            return PhysicalFile(filePath, "image/jpeg");

        if (ext == ".png")
            return PhysicalFile(filePath, "image/png");

        // Nếu là Word -> convert sang PDF
        //if (ext == ".doc" || ext == ".docx")
        //{
        //    var doc = new Aspose.Words.Document(filePath);
        //    using (var stream = new MemoryStream())
        //    {
        //        doc.Save(stream, Aspose.Words.SaveFormat.Pdf);
        //        stream.Position = 0;
        //        return File(stream.ToArray(), "application/pdf");
        //    }
        //}

        // Nếu không hỗ trợ thì tải về
        return PhysicalFile(filePath, "application/octet-stream");
    }

    [HttpGet]
    [Route("downloadAttachmentById")]
    public async Task<IActionResult> DownloadAttachmentById(Guid id)
    {
        var resultDto = new ResultDTO();
        byte[] fileBytes = null;
        try
        {
            if (id == Guid.Empty)
            {
                resultDto.Messages.Add("Guid not empty");
                return Ok(resultDto);
            }

            var attachment = await _unitOfWork.AttachmentFile.GetByIdAsync(id);
            if (attachment.Payload == null)
            {
                resultDto.Messages.Add("File Id not found");
                return Ok(resultDto);
            }

            // nếu vẫn bằng null thì vòng quay lại Attachment down xem có không cho chắc
            if (fileBytes == null)
            {
                Directory.CreateDirectory(_uploadedFilesFolder); // Make sure the folder exists
                var filepath = Path.Combine(_uploadedFilesFolder, attachment.Payload.FileUniqueName!);

                if (!System.IO.File.Exists(filepath) && attachment.Payload.Extension!.Equals(".zip", StringComparison.InvariantCultureIgnoreCase))
                {
                    filepath = Path.Combine(_uploadedFilesFolder, "zip", attachment.Payload.FileUniqueName!);
                }

                if (!System.IO.File.Exists(filepath))
                {
                    resultDto.Messages.Add("File not found");
                    return Ok(resultDto);
                }

                fileBytes = System.IO.File.ReadAllBytes(filepath);
            }

            if (fileBytes != null)
            {
                var fileName = attachment.Payload.FileName!;

                var provider = new FileExtensionContentTypeProvider();
                if (!provider.TryGetContentType(fileName, out string contentType))
                {
                    contentType = "application/octet-stream";
                }

                return File(fileBytes, contentType, fileName);
            }
            else
            {
                resultDto.Messages.Add("File Id not found");
                return Ok(resultDto);
            }
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, ex.Message);
            resultDto.Messages.Add(ex.Message);
            return Ok(resultDto);
        }
    }

    [HttpGet]
    [Route("downloadPrintAttachmentById")]
    public async Task<IActionResult> DownloadPrintAttachmentById(Guid id)
    {
        var resultDto = new ResultDTO();
        byte[] fileBytes = null;
        try
        {
            if (id == Guid.Empty)
            {
                resultDto.Messages.Add("Guid not empty");
                return Ok(resultDto);
            }

            var attachment = await _unitOfWork.AttachmentFile.GetByIdAsync(id);
            if (attachment.Payload == null)
            {
                resultDto.Messages.Add("File Id not found");
                return Ok(resultDto);
            }

            if (fileBytes == null)
            {
                Directory.CreateDirectory(_printApp);
                var filepath = Path.Combine(_printApp, attachment.Payload.FileName!);

                if (!System.IO.File.Exists(filepath) && attachment.Payload.Extension!.Equals(".zip", StringComparison.InvariantCultureIgnoreCase))
                {
                    filepath = Path.Combine(_printApp, "zip", attachment.Payload.FileName!);
                }

                if (!System.IO.File.Exists(filepath))
                {
                    resultDto.Messages.Add("File not found");
                    return Ok(resultDto);
                }

                fileBytes = System.IO.File.ReadAllBytes(filepath);
            }

            if (fileBytes != null)
            {
                var fileName = attachment.Payload.FileName!;

                var provider = new FileExtensionContentTypeProvider();
                if (!provider.TryGetContentType(fileName, out string contentType))
                {
                    contentType = "application/octet-stream";
                }

                return File(fileBytes, contentType, fileName);
            }
            else
            {
                resultDto.Messages.Add("File Id not found");
                return Ok(resultDto);
            }
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, ex.Message);
            resultDto.Messages.Add(ex.Message);
            return Ok(resultDto);
        }
    }
}

