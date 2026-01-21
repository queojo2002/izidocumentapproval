using IZI.DA.Application.Dto.DTOs;
using IZI.DA.Application.Dto.DTOs.Custom;
using IZI.DA.Application.Interface;
using IZI.DA.Application.Utilities.Utils;
using IZI.DA.Domain.Kernel.Utils;
using IZI.DA.Presentation.Validation.Models.GeneralJournalDraftDetails;
using IZI.DA.Presentation.Validation.Models.GeneralJournalsDraft;
using IZI.DA.Presentation.Validation.Models.GeneralJournalsDraftMapping;
using IZI.DA.Presentation.Validation.Models.MappingColumn;
using IZI.DA.Presentation.WebApi.Permission;
using Mapster;
using Microsoft.AspNetCore.Mvc;

namespace IZI.DA.Presentation.WebApi.Controllers
{
    [Route("api/v1/generalJournalsDraftr")]
    [ApiController]
    public class GeneralJournalsDraftrController : ControllerBase
    {
        #region ===[ Private Members ]=============================================================

        private readonly IUnitOfWork _unitOfWork;
        private readonly ILogger<GeneralJournalsDraftrController> _logger;

        #endregion

        #region ===[ Constructor ]=================================================================

        public GeneralJournalsDraftrController(IUnitOfWork unitOfWork, ILogger<GeneralJournalsDraftrController> logger)
        {
            _unitOfWork = unitOfWork;
            _logger = logger;
        }

        #endregion

        #region ===[ UnitController ]=================================================================

        // GET: api/Unit/getListGeneralJournalsDraft
        [HttpGet("getListGeneralJournalsDraft")]
        public async Task<IActionResult> GetListGeneralJournalsDraft(int pageNumber, int pageSize)
        {
            var templateApi = await _unitOfWork.GeneralJournalsDraftr.GetAllAsync(pageNumber, pageSize);
            _logger.LogInformation("Thành công : {message}", templateApi.Message);
            return Ok(templateApi);
        }
        [HttpGet("getListGeneralJournalsDraftById")]
        public async Task<IActionResult> GetListGeneralJournalsDraftById(Guid id)
        {
            var templateApi = await _unitOfWork.GeneralJournalsDraftr.GetByIdAsync(id);
            _logger.LogInformation("Thành công : {message}", templateApi.Message);
            return Ok(templateApi);
        }
        [HttpGet("getListGeneralJournalDraftDetailById")]
        public async Task<IActionResult> GetListGeneralJournalDraftDetailById(Guid id)
        {
            var templateApi = await _unitOfWork.GeneralJournalDraftDetails.GetByIdAsync(id);
            _logger.LogInformation("Thành công : {message}", templateApi.Message);
            return Ok(templateApi);
        }
        [HttpGet("getByIdGeneralJournalId")]
        public async Task<IActionResult> GetByIdGeneralJournalId(Guid id)
        {
            var templateApi = await _unitOfWork.GeneralJournalDraftDetails.GetByIdGeneralJournalId(id);
            _logger.LogInformation("Thành công : {message}", templateApi.Message);
            return Ok(templateApi);
        }
        [HttpGet("getAllKHMasterDatas")]
        public async Task<IActionResult> GetAllKHMasterDatas(int pageNumber, int pageSize)
        {
            var templateApi = await _unitOfWork.GeneralJournalsDraftr.GetAllKHMasterDatasAsync(pageNumber, pageSize);
            _logger.LogInformation("Thành công : {message}", templateApi.Message);
            return Ok(templateApi);
        }
        [HttpGet("getAllFinancialAccounts")]
        public async Task<IActionResult> GetAllFinancialAccounts(int pageNumber, int pageSize)
        {
            var templateApi = await _unitOfWork.GeneralJournalsDraftr.GetAllFinancialAccountsAsync(pageNumber, pageSize);
            _logger.LogInformation("Thành công : {message}", templateApi.Message);
            return Ok(templateApi);
        }
        [HttpGet("getAllGeneralJournalType")]
        public async Task<IActionResult> GetAllGeneralJournalType(int pageNumber, int pageSize)
        {
            var templateApi = await _unitOfWork.GeneralJournalsDraftr.GetAllGeneralJournalTypeAsync(pageNumber, pageSize);
            _logger.LogInformation("Thành công : {message}", templateApi.Message);
            return Ok(templateApi);
        }
        [HttpGet("getAllObjectMaster")]
        public async Task<IActionResult> GetAllObjectMaster(int pageNumber, int pageSize)
        {
            var templateApi = await _unitOfWork.GeneralJournalsDraftr.GetAllObjectMasterAsync(pageNumber, pageSize);
            _logger.LogInformation("Thành công : {message}", templateApi.Message);
            return Ok(templateApi);
        }
        [HttpGet("getListGeneralJournalsDraftByField")]
        public async Task<IActionResult> GetListGeneralJournalsDraftByField(int pageNumber, int pageSize)
        {
            var templateApi = await _unitOfWork.GeneralJournalsDraftByField.GetAllAsync(pageNumber, pageSize);
            _logger.LogInformation("Thành công : {message}", templateApi.Message);
            return Ok(templateApi);
        }
        [HttpGet("getListMappingColumnByAppId")]
        public async Task<IActionResult> GetListMappingColumnByAppId(Guid AppId)
        {
            var templateApi = await _unitOfWork.MappingColumn.GetByAllByAppId(AppId);
            return Ok(templateApi);
        }
        [HttpGet("getLinkMappingByGeneralJournalsDraft")]
        [Authorize(ListRole.User)]
        public async Task<IActionResult> GetLinkMappingByGeneralJournalsDraft(Guid appDataLinkConfigId, Guid appFieldTargetId)
        {
            var result = await _unitOfWork.GeneralJournalsDraftMapping.GetLinkMappingByGeneralJournalsDraft(appDataLinkConfigId, appFieldTargetId);

            if (result.Payload == null)
            {
                return Ok(new TemplateApi<AppDataLinkMappingDTO>(new AppDataLinkMappingDTO(), null, "Không có dữ liệu.", true, 0, 0, 0, 0));
            }

            _logger.LogInformation("Lấy AppDataLinkMapping theo ID: {message}", result.Message);
            return Ok(result);
        }
        // GET: api/Unit/getListGeneralJournalsDraftAvailable
        [HttpGet("getListGeneralJournalsDraftAvailable")]
        public async Task<IActionResult> GetListGeneralJournalsDraftAvailable(int pageNumber, int pageSize)
        {
            var templateApi = await _unitOfWork.GeneralJournalsDraftr.GetAllAvailable(pageNumber, pageSize);
            _logger.LogInformation("Thành công : {message}", templateApi.Message);
            return Ok(templateApi);
        }
        // GET: api/Unit/getGeneralJournalsDraftrById
        [HttpGet("getGeneralJournalsDraftById")]
        public async Task<IActionResult> GetGeneralJournalsDraftById(Guid idUnit)
        {
            var templateApi = await _unitOfWork.GeneralJournalsDraftr.GetByIdAsync(idUnit);
            _logger.LogInformation("Thành công : {message}", templateApi.Message);
            return Ok(templateApi);
        }
        [HttpPost("insertGeneralJournalsDraftMapping")]
        [Authorize(ListRole.User)]
        public async Task<IActionResult> InsertGeneralJournalsDraftMapping(GeneralJournalsDraftMappingModel generalJournalsDraftMappingModel)
        {
            var idUserCurrent = (Guid)Request.HttpContext.Items["UserId"]!;
            var nameUserCurrent = (string)Request.HttpContext.Items["UserName"]!;

            var generalJournalsDraftMappingDto = generalJournalsDraftMappingModel.Adapt<GeneralJournalsDraftMappingDTO>();

            generalJournalsDraftMappingDto.Id = Guid.NewGuid();
            generalJournalsDraftMappingDto.CreateDate = DateTime.Now;
            generalJournalsDraftMappingDto.CreateUpdate = DateTime.Now;

            var result = await _unitOfWork.GeneralJournalsDraftMapping.InsertAsync(generalJournalsDraftMappingDto, idUserCurrent, nameUserCurrent);

            _logger.LogInformation("Thành công : {message}", result.Message);
            return Ok(result);
        }
        [HttpPost("insertMappingColumn")]
        [Authorize(ListRole.User)]
        public async Task<IActionResult> InsertMappingColumn(MappingColumnModel mappingColumnModel)
        {
            var idUserCurrent = (Guid)Request.HttpContext.Items["UserId"]!;
            var nameUserCurrent = (string)Request.HttpContext.Items["UserName"]!;

            var mappingColumnDto = mappingColumnModel.Adapt<MappingColumnDTO>();

            mappingColumnDto.Id = Guid.NewGuid();
            mappingColumnDto.CreateDate = DateTime.Now;

            var result = await _unitOfWork.MappingColumn.InsertAsync(mappingColumnDto, idUserCurrent, nameUserCurrent);

            return Ok(result.ListPayload);

        }
        [HttpPut("updateGeneralJournalsDraftMapping")]
        [Authorize(ListRole.User)]
        public async Task<IActionResult> UpdateGeneralJournalsDraftMapping(GeneralJournalsDraftMappingModel generalJournalsDraftMappingModel)
        {
            var idUserCurrent = (Guid)Request.HttpContext.Items["UserId"]!;
            var nameUserCurrent = (string)Request.HttpContext.Items["UserName"]!;

            var generalJournalsDraftMappingDto = generalJournalsDraftMappingModel.Adapt<GeneralJournalsDraftMappingDTO>();

            var result = await _unitOfWork.GeneralJournalsDraftMapping.UpdateAsync(generalJournalsDraftMappingDto, idUserCurrent, nameUserCurrent);
            _logger.LogInformation("Thành công : {message}", result.Message);
            return Ok(result);
        }
        [HttpPut("updateGeneralJournalsDraft")]
        [Authorize(ListRole.User)]
        public async Task<IActionResult> UpdateGeneralJournalsDraft(GeneralJournalsDraftModel generalJournalsDraftModel)
        {
            var idUserCurrent = (Guid)Request.HttpContext.Items["UserId"]!;
            var nameUserCurrent = (string)Request.HttpContext.Items["UserName"]!;
            var listUser = _unitOfWork.User.GetByIdAsync(idUserCurrent).Result;
            var generalJournalsDraftModelDto = generalJournalsDraftModel.Adapt<GeneralJournalsDraftDTO>();
            generalJournalsDraftModelDto.DepartmentId = listUser.Payload.UnitId;
            var result = await _unitOfWork.GeneralJournalsDraftr.UpdateAsync(generalJournalsDraftModelDto, idUserCurrent, nameUserCurrent);
            _logger.LogInformation("Thành công : {message}", result.Message);
            return Ok(result);
        }
        [HttpPut("updateGeneralJournalDraftDetail")]
        [Authorize(ListRole.User)]
        public async Task<IActionResult> UpdateGeneralJournalDraftDetail(GeneralJournalDraftDetailsModel generalJournalDetailsModel)
        {
            var idUserCurrent = (Guid)Request.HttpContext.Items["UserId"]!;
            var nameUserCurrent = (string)Request.HttpContext.Items["UserName"]!;
            var listUser = _unitOfWork.User.GetByIdAsync(idUserCurrent).Result;
            var generalJournalDetailsDto = generalJournalDetailsModel.Adapt<GeneralJournalDraftDetailsDTO>();
            generalJournalDetailsDto.DepartmentId = listUser.Payload.UnitId;
            var result = await _unitOfWork.GeneralJournalDraftDetails.UpdateAsync(generalJournalDetailsDto, idUserCurrent, nameUserCurrent);
            _logger.LogInformation("Thành công : {message}", result.Message);
            return Ok(result);
        }

        [HttpPost("insertMappingData")]
        public async Task<IActionResult> InsertMappingData(Guid id)
        {
            var idUserCurrent = (Guid)Request.HttpContext.Items["UserId"]!;
            var nameUserCurrent = (string)Request.HttpContext.Items["UserName"]!;

            var result = await _unitOfWork.GeneralJournalsDraftr.InsertMappingData(id, idUserCurrent, nameUserCurrent);

            _logger.LogInformation("Thành công : {message}", result.Message);
            return Ok(result);
        }

        [HttpDelete("deleteMappingColumn")]
        [Authorize(ListRole.User)]
        public async Task<IActionResult> DeleteMappingColumn([FromBody] List<Guid> ids)
        {
            var idUserCurrent = (Guid)Request.HttpContext.Items["UserId"]!;
            var nameUserCurrent = (string)Request.HttpContext.Items["UserName"]!;
            var listMappingField = await _unitOfWork.GeneralJournalsDraftMapping.GetAllAsync(0, 0);
            foreach (var id in ids)
            {
                var check = listMappingField.ListPayload.Where(x => x.AppFieldId == id);
                if (check.Any())
                {
                    return Ok(new TemplateApi<MappingColumnDTO>(null, null, "Cột dữ liệu đã được ánh xạ không thể xóa!", false, 0, 0, 0, 0));
                }
            }
            var result = await _unitOfWork.MappingColumn.RemoveListAsync(ids, idUserCurrent, nameUserCurrent);
            _logger.LogInformation("Xóa Category: {message}", result.Message);
            return Ok(result);
        }
        [HttpPost("insertAndUpdateGeneralJournalsDraft")]
        [Authorize(ListRole.User)]
        public async Task<IActionResult> InsertAndUpdateGeneralJournalsDraft(GeneralJournalsDraftRequestAddModel model)
        {
            var idUserCurrent = (Guid)Request.HttpContext.Items["UserId"]!;
            var nameUserCurrent = (string)Request.HttpContext.Items["UserName"]!;

            var generalJournal = model.Adapt<GeneralJournalsDraftRequestAdd>();

            if (!model.Id.HasValue) generalJournal.IsEdit = false;
            else generalJournal.IsEdit = true;

            var result = await _unitOfWork.GeneralJournalsDraftr.InsertAndUpdateAsync(generalJournal, idUserCurrent, nameUserCurrent);

            _logger.LogInformation("Thành công : {message}", result.Message);
            return Ok(result);
        }
        #endregion
    }

}
