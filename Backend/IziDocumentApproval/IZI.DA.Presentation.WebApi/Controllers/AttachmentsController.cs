using CloudinaryDotNet;
using CloudinaryDotNet.Actions;
using IZI.DA.Application.Dto.DTOs;
using IZI.DA.Application.Interface;
using IZI.DA.Application.Utilities.Utils;
using Microsoft.AspNetCore.Mvc;

namespace IZI.DA.Presentation.WebApi.Controllers
{
    [Route("api/v1/AttachmentsApi")]
    [ApiController]
    public class AttachmentsController : ControllerBase
    {
        private readonly IUnitOfWork _unitOfWork;
        private readonly ILogger<AttachmentsController> _logger;
        private string _uploadedFilesFolder = null;
        private string _printDocuments = null;
        private string _uploadedTemplate = null;
        private readonly IWebHostEnvironment _env;
        private readonly IConfiguration _configuration;
        public AttachmentsController(IConfiguration configuration, IWebHostEnvironment env, IUnitOfWork unitOfWork, ILogger<AttachmentsController> logger)
        {
            _configuration = configuration;
            _uploadedFilesFolder = Path.Combine(env.ContentRootPath, "Attachments");
            _printDocuments = Path.Combine(env.ContentRootPath, "PrintDocument");
            _uploadedTemplate = Path.Combine(env.ContentRootPath, "UploadTemplate");
            _logger = logger;
            _unitOfWork = unitOfWork;
            _env = env;
            Directory.CreateDirectory(_uploadedFilesFolder);
            Directory.CreateDirectory(_printDocuments);
            Directory.CreateDirectory(_uploadedTemplate);
        }

        [HttpGet("UploadCloudinaryFromServer")]
        public async Task<IActionResult> UploadCloudinaryFromServer(string fileUniqueName)
        {
            var filePath = Path.Combine("Attachments", fileUniqueName);
            if (!System.IO.File.Exists(filePath))
                return BadRequest(new { success = false, message = "File không tồn tại" });
            var fileInfo = new FileInfo(filePath);
            if (fileInfo.Length > 10 * 1024 * 1024)
            {
                return Ok(new TemplateApi<AttachmentFileDTO>(null, null, "Tệp có dung lượng vượt quá 10MB, không thể xem trước.!", false, 0, 0, 0, 0));
            }

            var account = new Account(_configuration["Cloudinary:Cloud"]!.ToString(), _configuration["Cloudinary:ApiKey"]!.ToString(), _configuration["Cloudinary:ApiSecret"]!.ToString());

            var cloudinary = new Cloudinary(account);
            using var stream = System.IO.File.OpenRead(filePath);
            var uploadParams = new RawUploadParams
            {
                File = new FileDescription(fileUniqueName, stream),

                Folder = "uploads",

            };
            var uploadResult = cloudinary.UploadLarge(uploadParams);
            //var uploadResult = await cloudinary.UploadAsync(uploadParams);
            if (uploadResult.StatusCode == System.Net.HttpStatusCode.OK)
            {
                return Ok(new
                {
                    success = true,
                    url = uploadResult.SecureUrl.ToString()
                });
            }

            return Ok(new
            {
                success = false,
                message = "Upload lên Cloudinary thất bại"
            });
        }

    }
}
