using IZI.DA.Application.Dto.Args.Task;
using IZI.DA.Application.Interface;
using IZI.DA.Domain.Kernel.Utils;
using IZI.DA.Presentation.WebApi.Permission;
using Microsoft.AspNetCore.Mvc;

namespace IZI.DA.Presentation.WebApi.Controllers
{
    [ApiController]
    [Route("api/v1/ExplanationTemplateMapping")]

    public class ExplanationTemplateMappingController : Controller
    {
        #region ===[ Private Members ]=============================================================

        private readonly IUnitOfWork _unitOfWork;
        private readonly ILogger<ExplanationTemplateMappingController> _logger;
        private readonly string TEMPLATE_PATH;

        #endregion

        #region ===[ Constructor ]=================================================================

        public ExplanationTemplateMappingController(IUnitOfWork unitOfWork, ILogger<ExplanationTemplateMappingController> logger, IWebHostEnvironment env)
        {
            _unitOfWork = unitOfWork;
            _logger = logger;
            TEMPLATE_PATH = Path.Combine(env.ContentRootPath, "Templates", "ReportExplanationTemplateMapping.xlsx");
        }

        #endregion
        [HttpGet("getListTabExplanationTemplateMapping")]
        [Authorize(ListRole.User)]
        public async Task<IActionResult> GetListTabExplanationTemplateMapping(Guid idReport)
        {
            var idUserCurrent = (Guid)Request.HttpContext.Items["UserId"]!;
            var nameUserCurrent = (string)Request.HttpContext.Items["UserName"]!;

            var templateApi = await _unitOfWork.ExplanationTemplateMapping.GetListTabExplanationTemplateMapping(idReport);
            _logger.LogInformation("Thành công : {message}", templateApi.Message);
            return Ok(templateApi);
        }

        [HttpGet("getListTabAndData")]
        [Authorize(ListRole.User)]
        public async Task<IActionResult> getListTabAndData(Guid idReport, string indexCode)
        {
            var idUserCurrent = (Guid)Request.HttpContext.Items["UserId"]!;
            var nameUserCurrent = (string)Request.HttpContext.Items["UserName"]!;

            var templateApi = await _unitOfWork.ExplanationTemplateMapping.GetListTabAndData(idReport, indexCode);
            _logger.LogInformation("Thành công : {message}", templateApi.Message);
            return Ok(templateApi);
        }

        [HttpGet("getTabByIndexCode")]
        [Authorize(ListRole.User)]
        public async Task<IActionResult> GetTabByIndexCode(Guid idReport, string indexCode)
        {
            var idUserCurrent = (Guid)Request.HttpContext.Items["UserId"]!;
            var nameUserCurrent = (string)Request.HttpContext.Items["UserName"]!;

            var templateApi = await _unitOfWork.ExplanationTemplateMapping.GetTabByIndexCode(idReport, indexCode);
            _logger.LogInformation("Thành công : {message}", templateApi.Message);
            return Ok(templateApi);
        }

        [HttpGet("getListExplanationTemplateMapping")]
        [Authorize(ListRole.User)]
        public async Task<IActionResult> GetListExplanationTemplateMapping(int pageNumber, int pageSize)
        {
            var idUserCurrent = (Guid)Request.HttpContext.Items["UserId"]!;
            var nameUserCurrent = (string)Request.HttpContext.Items["UserName"]!;

            var templateApi = await _unitOfWork.ExplanationTemplateMapping.GetAllAsync(pageNumber, pageSize);
            _logger.LogInformation("Thành công : {message}", templateApi.Message);
            return Ok(templateApi);
        }


        [HttpGet("getListExplanationTemplateMappingByType")]
        [Authorize(ListRole.User)]
        public async Task<IActionResult> GetListExplanationTemplateMappingByType(Guid idParent)
        {
            var idUserCurrent = (Guid)Request.HttpContext.Items["UserId"]!;
            var nameUserCurrent = (string)Request.HttpContext.Items["UserName"]!;

            var templateApi = await _unitOfWork.ExplanationTemplateMapping.GetListExplanationTemplateMappingByType(idParent);
            _logger.LogInformation("Thành công : {message}", templateApi.Message);
            return Ok(templateApi);
        }
        [HttpPost("upSertExplanationTemplateMapping")]
        [Authorize(ListRole.User)]
        public async Task<IActionResult> UpSertExplanationTemplateMapping(ExplanationTemplateDetailV1 args)
        {
            var idUserCurrent = (Guid)Request.HttpContext.Items["UserId"]!;
            var nameUserCurrent = (string)Request.HttpContext.Items["UserName"]!;

            var templateApi = await _unitOfWork.ExplanationTemplateMapping.UpSertExplanationTemplateMapping(args, idUserCurrent, nameUserCurrent);
            _logger.LogInformation("Thành công : {message}", templateApi.Message);
            return Ok(templateApi);
        }
        [HttpGet("cloneExplanationTemplateMapping")]
        [Authorize(ListRole.User)]
        //public async Task<IActionResult> CloneExplanationTemplateMapping(Guid id)
        //{
        //    var idUserCurrent = (Guid)Request.HttpContext.Items["UserId"]!;
        //    var nameUserCurrent = (string)Request.HttpContext.Items["UserName"]!;

        //    var templateApi = await _unitOfWork.ExplanationTemplateMapping.CloneExplanationTemplateMapping(id, idUserCurrent, nameUserCurrent);
        //    _logger.LogInformation("Thành công : {message}", templateApi.Message);
        //    return Ok(templateApi);
        //}

        [HttpDelete("deleteExplanationTemplateMappingById")]
        [Authorize(ListRole.User)]
        public async Task<IActionResult> DeleteExplanationTemplateMappingById(Guid id)
        {
            var idUserCurrent = (Guid)Request.HttpContext.Items["UserId"]!;
            var nameUserCurrent = (string)Request.HttpContext.Items["UserName"]!;

            var templateApi = await _unitOfWork.ExplanationTemplateMapping.DeleteExplanationTemplateMappingById(id);
            _logger.LogInformation("Thành công : {message}", templateApi.Message);
            return Ok(templateApi);
        }





    }
}
