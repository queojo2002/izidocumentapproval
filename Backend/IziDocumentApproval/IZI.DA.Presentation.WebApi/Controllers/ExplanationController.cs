using IZI.DA.Application.Dto.Args;
using IZI.DA.Application.Dto.Args.Task;
using IZI.DA.Application.Dto.DTOs.Explanation;
using IZI.DA.Application.Interface;
using IZI.DA.Domain.Kernel.Utils;
using IZI.DA.Presentation.WebApi.Permission;
using Microsoft.AspNetCore.Mvc;

namespace IZI.DA.Presentation.WebApi.Controllers
{
    [ApiController]
    [Route("api/v1/explanation")]

    public class ExplanationController : Controller
    {
        #region ===[ Private Members ]=============================================================

        private readonly IUnitOfWork _unitOfWork;
        private readonly ILogger<ExplanationController> _logger;
        private readonly string TEMPLATE_PATH;

        #endregion

        #region ===[ Constructor ]=================================================================

        public ExplanationController(IUnitOfWork unitOfWork, ILogger<ExplanationController> logger, IWebHostEnvironment env)
        {
            _unitOfWork = unitOfWork;
            _logger = logger;
            TEMPLATE_PATH = Path.Combine(env.ContentRootPath, "Templates", "ReportExplanation.xlsx");
        }

        #endregion
        [HttpGet("getListExplanationTemplate")]
        [Authorize(ListRole.User)]
        public async Task<IActionResult> GetListExplanationTemplate(int pageNumber, int pageSize)
        {
            var idUserCurrent = (Guid)Request.HttpContext.Items["UserId"]!;
            var nameUserCurrent = (string)Request.HttpContext.Items["UserName"]!;

            var templateApi = await _unitOfWork.Explanation.GetListExplanationTemplate(pageNumber, pageSize);
            _logger.LogInformation("Thành công : {message}", templateApi.Message);
            return Ok(templateApi);
        }
        [HttpGet("getListTabExplanationTemplate")]
        [Authorize(ListRole.User)]
        public async Task<IActionResult> GetListTabExplanationTemplate(Guid idExplanationTemplate)
        {
            var idUserCurrent = (Guid)Request.HttpContext.Items["UserId"]!;
            var nameUserCurrent = (string)Request.HttpContext.Items["UserName"]!;

            var templateApi = await _unitOfWork.Explanation.GetListTabExplanationTemplate(idExplanationTemplate);
            _logger.LogInformation("Thành công : {message}", templateApi.Message);
            return Ok(templateApi);
        }
        [HttpGet("getListExplanation")]
        [Authorize(ListRole.User)]
        public async Task<IActionResult> GetListExplanation(int pageNumber, int pageSize)
        {
            var idUserCurrent = (Guid)Request.HttpContext.Items["UserId"]!;
            var nameUserCurrent = (string)Request.HttpContext.Items["UserName"]!;

            var templateApi = await _unitOfWork.Explanation.GetAllAsync(pageNumber, pageSize);
            _logger.LogInformation("Thành công : {message}", templateApi.Message);
            return Ok(templateApi);
        }
        [HttpGet("getExplanationById")]
        [Authorize(ListRole.User)]
        public async Task<IActionResult> GetExplanationById(Guid id)
        {
            var idUserCurrent = (Guid)Request.HttpContext.Items["UserId"]!;
            var nameUserCurrent = (string)Request.HttpContext.Items["UserName"]!;

            var templateApi = await _unitOfWork.Explanation.GetByIdAsync(id);
            _logger.LogInformation("Thành công : {message}", templateApi.Message);
            return Ok(templateApi);
        }
        [HttpGet("getListExplanationByIdParent")]
        public async Task<IActionResult> GetListExplanationByIdParent(int pageNumber, int pageSize, Guid idParent)
        {
            var templateApi = await _unitOfWork.Explanation.GetAllExplanationByIdParent(idParent, pageNumber, pageSize);
            _logger.LogInformation("Thành công : {message}", templateApi.Message);
            return Ok(templateApi);
        }

        [HttpGet("getExplanationTemplateById")]
        [Authorize(ListRole.User)]
        public async Task<IActionResult> getExplanationTemplateById(Guid id)
        {
            var idUserCurrent = (Guid)Request.HttpContext.Items["UserId"]!;
            var nameUserCurrent = (string)Request.HttpContext.Items["UserName"]!;

            var templateApi = await _unitOfWork.Explanation.GetExplanationTemplateById(id);
            _logger.LogInformation("Thành công : {message}", templateApi.Message);
            return Ok(templateApi);
        }


        [HttpGet("getListExplanationTemplateByType")]
        [Authorize(ListRole.User)]
        public async Task<IActionResult> GetListExplanationTemplateByType(Guid idParent)
        {
            var idUserCurrent = (Guid)Request.HttpContext.Items["UserId"]!;
            var nameUserCurrent = (string)Request.HttpContext.Items["UserName"]!;

            var templateApi = await _unitOfWork.Explanation.GetListExplanationTemplateByType(idParent);
            _logger.LogInformation("Thành công : {message}", templateApi.Message);
            return Ok(templateApi);
        }
        [HttpPost("upSertExplanationTemplate")]
        [Authorize(ListRole.User)]
        public async Task<IActionResult> UpSertExplanationTemplate(ExplanationTemplateDetailV1 args)
        {
            var idUserCurrent = (Guid)Request.HttpContext.Items["UserId"]!;
            var nameUserCurrent = (string)Request.HttpContext.Items["UserName"]!;

            var templateApi = await _unitOfWork.Explanation.UpSertExplanationTemplate(args, idUserCurrent, nameUserCurrent);
            _logger.LogInformation("Thành công : {message}", templateApi.Message);
            return Ok(templateApi);
        }
        [HttpGet("cloneExplanationTemplate")]
        [Authorize(ListRole.User)]
        public async Task<IActionResult> CloneExplanationTemplate(Guid id)
        {
            var idUserCurrent = (Guid)Request.HttpContext.Items["UserId"]!;
            var nameUserCurrent = (string)Request.HttpContext.Items["UserName"]!;

            var templateApi = await _unitOfWork.Explanation.CloneExplanationTemplate(id, idUserCurrent, nameUserCurrent);
            _logger.LogInformation("Thành công : {message}", templateApi.Message);
            return Ok(templateApi);
        }

        [HttpDelete("deleteExplanationTemplateById")]
        [Authorize(ListRole.User)]
        public async Task<IActionResult> DeleteExplanationTemplateById(Guid id)
        {
            var idUserCurrent = (Guid)Request.HttpContext.Items["UserId"]!;
            var nameUserCurrent = (string)Request.HttpContext.Items["UserName"]!;

            var templateApi = await _unitOfWork.Explanation.DeleteExplanationTemplateById(id);
            _logger.LogInformation("Thành công : {message}", templateApi.Message);
            return Ok(templateApi);
        }

        //[HttpPost("generateExplanation")]
        //[Authorize(ListRole.User)]
        //public async Task<IActionResult> GenerateExplanation(GenerateExplanationArgs args)
        //{
        //    var idUserCurrent = (Guid)Request.HttpContext.Items["UserId"]!;
        //    var nameUserCurrent = (string)Request.HttpContext.Items["UserName"]!;

        //    var templateApi = await _unitOfWork.Explanation.GenerateExplanation(args, idUserCurrent, nameUserCurrent);
        //    _logger.LogInformation("Thành công : {message}", templateApi.Message);
        //    return Ok(templateApi);
        //}

        [HttpGet("setDefaultExplanationTemplate")]
        [Authorize(ListRole.User)]
        public async Task<IActionResult> SetDefaultExplanationTemplate(Guid id)
        {
            var idUserCurrent = (Guid)Request.HttpContext.Items["UserId"]!;
            var nameUserCurrent = (string)Request.HttpContext.Items["UserName"]!;

            var templateApi = await _unitOfWork.Explanation.SetDefaultExplanationTemplate(id, idUserCurrent, nameUserCurrent);
            _logger.LogInformation("Thành công : {message}", templateApi.Message);
            return Ok(templateApi);
        }

        [HttpPost("insertAndUpdateExplanation")]
        [Authorize(ListRole.User)]
        public async Task<IActionResult> InsertAndUpdateExplanation(GenerateExplanationArgs args)
        {
            var idUserCurrent = (Guid)Request.HttpContext.Items["UserId"]!;
            var nameUserCurrent = (string)Request.HttpContext.Items["UserName"]!;

            ExplanationDTO sheetDTO = new ExplanationDTO
            {
                Id = args.Id.HasValue ? args.Id.Value : Guid.Empty,
                Name = args.Name,
                CompanyId = args.CompanyId,

            };


            var result = await _unitOfWork.Explanation.InsertAsync(sheetDTO, idUserCurrent, nameUserCurrent);

            _logger.LogInformation("Thành công : {message}", result.Message);
            return Ok(result);
        }
        [HttpGet("exportExplanation")]
        [Authorize(ListRole.User)]
        public async Task<IActionResult> ExportExplanation(Guid id)
        {
            var idUserCurrent = (Guid)Request.HttpContext.Items["UserId"]!;
            var nameUserCurrent = (string)Request.HttpContext.Items["UserName"]!;
            var fileBytes = await _unitOfWork.Explanation.ExportExplanation(TEMPLATE_PATH, idUserCurrent, id);

            var fileName = $"BaoCao_ThuyetMinh_{DateTime.Now:yyyyMMddHHmmss}.xlsx";

            return File(fileBytes, "application/vnd.openxmlformats-officedocument.spreadsheetml.sheet", fileName);

        }



    }
}
