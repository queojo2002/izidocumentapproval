using Dapper;
using IZI.DA.Application.Interface;
using IZI.DA.Application.Queries.Queries;
using IZI.DA.Domain.Core.Entities;
using IZI.DA.Domain.Kernel.Utils;
using IZI.DA.Presentation.Validation.Models.WorkflowDocument;
using IZI.DA.Presentation.WebApi.Permission;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Data.SqlClient;
using System.Data;


namespace IZI.DA.Presentation.WebApi.Controllers
{
    [ApiController]
    [Route("api/v1/workFlowDocument")]
    public class WorkflowDocumentController : Controller
    {
        private readonly IUnitOfWork _unitOfWork;
        private readonly ILogger<WorkflowDocumentController> _logger;
        private readonly IConfiguration _config;


        public WorkflowDocumentController(IUnitOfWork unitOfWork, ILogger<WorkflowDocumentController> logger, IConfiguration config)
        {
            _unitOfWork = unitOfWork;
            _logger = logger;
            _config = config;
        }


        [HttpPut("updateStepWorkFlow")]
        [Authorize(ListRole.User)]
        public async Task<IActionResult> UpdateStepWorkFlow(UpdateStepRequestToHiredByDocumentModel model)
        {
            try
            {
                var idUserCurrent = (Guid)Request.HttpContext.Items["UserId"]!;

                var nameUserCurrent = (string)Request.HttpContext.Items["UserName"]!;

                var result = await _unitOfWork.WorkflowDocument.UpdateStepWorkFlow(model.TypeDocument, model.ItemId, model.UserIdApprove, model.IsTerminated, model.IsRequestToChange, model.IsAssignment, model.Message, idUserCurrent);

                _logger.LogInformation("Thành công : {message}", result.Message);

                return Ok(result);
            }
            catch (Exception ex)
            {
                _logger.LogError("Lỗi : {message}", ex.Message);
                return BadRequest(ex.Message);
            }
        }

        [HttpPut("insertWorkFlowDocument")]
        [Authorize(ListRole.User)]
        public async Task<IActionResult> InsertWorkFlowDocument(InsertStepRequestToHiredByDocumentModel model)
        {
            using IDbConnection connection = new SqlConnection(_config.GetConnectionString("DBConnection"));

            try
            {
                var idUserCurrent = (Guid)Request.HttpContext.Items["UserId"]!;

                var nameUserCurrent = (string)Request.HttpContext.Items["UserName"]!;
                var template = await connection.QueryFirstOrDefaultAsync<WorkflowDocument>(WorkflowDocumentQueries.QueryGetByDocumentId, new { DocumentId = model.ItemId });
                var intances = await connection.QueryFirstOrDefaultAsync<WorkflowDocumentInstances>(WorkflowDocumentInstancesSqlQueries.QueryGetByItemId, new { ItemId = model.ItemId });
                if (intances == null)
                {
                    var results = await _unitOfWork.WorkflowDocument.InsertStepWorkFlowOfApp(model.TypeDocument, model.ItemId, idUserCurrent, template.TemplateId, model.userId, model.Message);
                    _logger.LogInformation("Thành công : {message}", results.Message);

                    return Ok(results);
                }
                var result = await _unitOfWork.WorkflowDocument.ResubmitWorkflowAsync(model.ItemId, model.TypeDocument, idUserCurrent, template.TemplateId, model.userId, model.Message);
                _logger.LogInformation("Thành công : {message}", result.Message);

                return Ok(result);


            }
            catch (Exception ex)
            {
                _logger.LogError("Lỗi : {message}", ex.Message);
                return BadRequest(ex.Message);
            }
        }


        [HttpGet("getListWorkflowHistoriesByIdInstance")]
        public async Task<IActionResult> GetListWorkflowHistoriesByIdInstance(int pageNumber, int pageSize, Guid idWorkFlowInstance)
        {
            var templateApi = await _unitOfWork.WorkFlowDocumentHistory.GetWorkFlowHistoryByIdInstance(idWorkFlowInstance, pageNumber, pageSize);
            _logger.LogInformation("Thành công : {message}", templateApi.Message);
            return Ok(templateApi);
        }
        [HttpGet("getListWorkflowHistoriesStepByIdInstance")]
        public async Task<IActionResult> GetListWorkflowHistoriesStepByIdInstance(int pageNumber, int pageSize, Guid idWorkFlowInstance, Guid templateId)
        {
            var templateApi = await _unitOfWork.WorkFlowDocumentHistory.GetWorkFlowHistoryStepByIdInstance(idWorkFlowInstance, templateId, pageNumber, pageSize);
            _logger.LogInformation("Thành công : {message}", templateApi.Message);
            return Ok(templateApi);
        }


        [HttpGet("getValidApprovers")]
        [Authorize(ListRole.User)]
        public async Task<IActionResult> GetValidApprovers(Guid itemId, string typeDocument)
        {
            try
            {
                var idUserCurrent = (Guid)Request.HttpContext.Items["UserId"]!;

                var datas = await _unitOfWork.WorkflowDocument.GetValidApproversAsync(itemId, typeDocument, idUserCurrent);

                return Ok(datas);
            }
            catch (Exception ex)
            {
                return BadRequest(ex.Message);
            }
        }

        [HttpGet("getWorkflowDocumentInstancesByItemId")]
        [Authorize(ListRole.User)]
        public async Task<IActionResult> GetWorkflowDocumentInstancesByItemId(Guid itemId)
        {
            try
            {
                var idUserCurrent = (Guid)Request.HttpContext.Items["UserId"]!;

                var datas = await _unitOfWork.WorkflowDocument.GetWorkflowDocumentInstancesByItemId(itemId);

                return Ok(datas);
            }
            catch (Exception ex)
            {
                return BadRequest(ex.Message);
            }
        }
    }
}
