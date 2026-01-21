
using IZI.DA.Application.Dto.DTOs;
using IZI.DA.Application.Interface;
using IZI.DA.Application.Utilities.Utils;
using IZI.DA.Domain.Kernel.Utils;
using IZI.DA.Presentation.Validation.Models.Unit;
using IZI.DA.Presentation.WebApi.Permission;
using Mapster;
using Microsoft.AspNetCore.Mvc;

namespace DPD.HR.Infrastructure.WebApi.Controllers;

[ApiController]
[Route("api/v1/unit")]
public class UnitController : Controller
{
    #region ===[ Private Members ]=============================================================

    private readonly IUnitOfWork _unitOfWork;
    private readonly ILogger<UnitController> _logger;

    #endregion

    #region ===[ Constructor ]=================================================================

    public UnitController(IUnitOfWork unitOfWork, ILogger<UnitController> logger)
    {
        _unitOfWork = unitOfWork;
        _logger = logger;
    }

    #endregion

    #region ===[ UnitController ]=================================================================

    // GET: api/Unit/getListUnit
    [HttpGet("getListUnit")]
    public async Task<IActionResult> GetListUnit(int pageNumber, int pageSize)
    {
        var templateApi = await _unitOfWork.Unit.GetAllAsync(pageNumber, pageSize);
        _logger.LogInformation("Thành công : {message}", templateApi.Message);
        return Ok(templateApi);
    }

    // GET: api/Unit/getListUnitAvailable
    [HttpGet("getListUnitAvailable")]
    public async Task<IActionResult> GetListUnitAvailable(int pageNumber, int pageSize)
    {
        var templateApi = await _unitOfWork.Unit.GetAllAvailable(pageNumber, pageSize);
        _logger.LogInformation("Thành công : {message}", templateApi.Message);
        return Ok(templateApi);
    }

    // GET: api/Unit/getListUnitByIdParent
    [HttpGet("getListUnitByIdParent")]
    public async Task<IActionResult> GetListUnitByIdParent(int pageNumber, int pageSize, Guid idParent)
    {
        var templateApi = await _unitOfWork.Unit.GetAllUnitByIdParent(idParent, pageNumber, pageSize);
        _logger.LogInformation("Thành công : {message}", templateApi.Message);
        return Ok(templateApi);
    }

    // GET: api/Unit/getUnitById
    [HttpGet("getUnitById")]
    public async Task<IActionResult> GetUnitById(Guid idUnit)
    {
        var templateApi = await _unitOfWork.Unit.GetByIdAsync(idUnit);
        _logger.LogInformation("Thành công : {message}", templateApi.Message);
        return Ok(templateApi);
    }

    // HttpPost: /api/Unit/insertUnit
    [HttpPost("insertUnit")]
    [Authorize(ListRole.User)]
    public async Task<IActionResult> InsertUnit(UnitRequest unitRequest)
    {
        var idUserCurrent = (Guid)Request.HttpContext.Items["UserId"]!;
        var nameUserCurrent = (string)Request.HttpContext.Items["UserName"]!;

        var unitDto = unitRequest.Adapt<UnitDTO>();

        unitDto.Id = Guid.NewGuid();
        unitDto.CreatedDate = DateTime.Now;
        unitDto.Status = 0;
        unitDto.IsHide = false;
        unitDto.CreatedBy = idUserCurrent;
        unitDto.UnitCode = DateTimeOffset.Now.ToUnixTimeMilliseconds().ToString();

        var result = await _unitOfWork.Unit.InsertAsync(unitDto, idUserCurrent, nameUserCurrent);

        _logger.LogInformation("Thành công : {message}", result.Message);
        return Ok(result);
    }

    // HttpPost: /api/Unit/insertListUnit
    [HttpPost("insertListUnit")]
    [Authorize(ListRole.User)]
    public async Task<IActionResult> InsertListUnit(UnitRequest unitRequest)
    {
        var idUserCurrent = (Guid)Request.HttpContext.Items["UserId"]!;
        var nameUserCurrent = (string)Request.HttpContext.Items["UserName"]!;
        var unitId = (Guid)Request.HttpContext.Items["UnitId"]!;


        var unitDto = unitRequest.Adapt<UnitDTO>();
        unitDto.Status = 0;
        unitDto.IsHide = false;
        unitDto.CreatedBy = idUserCurrent;

        string[] splitUnitNames = unitDto.UnitName
                    .Split(new[] { '\n' }, StringSplitOptions.RemoveEmptyEntries)  // Tách chuỗi theo dấu xuống dòng
                    .Where(unitName => !string.IsNullOrWhiteSpace(unitName))        // Lọc các phần tử chứa chỉ khoảng trắng hoặc chuỗi trống
                    .Select(unitName => unitName.Trim())                             // Loại bỏ khoảng trắng ở đầu và cuối mỗi chuỗi
                    .ToArray();  // Chuyển kết quả về dạng mảng


        if (splitUnitNames.Length == 0)
        {
            return Ok(new TemplateApi<UnitDTO>(null, null, "Danh sách tên đơn vị không được để trống!", false, 0, 0, 0, 0));
        }


        var originalLinesDict = new Dictionary<string, string>();
        foreach (var line in splitUnitNames)
        {
            var trimmedLower = line.Trim().ToLower();
            if (trimmedLower.Length == 0)
            {
                continue;
            }
            if (!originalLinesDict.ContainsKey(trimmedLower))
            {
                originalLinesDict[trimmedLower] = line.Trim();
            }
        }
        var processedUnitNames = originalLinesDict.Values.ToList();


        foreach (var item in processedUnitNames)
        {
            var getListUnitChildren = await _unitOfWork.Unit.GetAllAsync(0, 0); // lấy toàn bộ con của 1 đơn vị

            foreach (var itemChildren in getListUnitChildren?.ListPayload!)
            {
                if (itemChildren.UnitName.Trim().Equals(item.Trim(), StringComparison.OrdinalIgnoreCase))
                {
                    return Ok(new TemplateApi<UnitDTO>(null, null, "Tên đơn vị: " + item + " đã tồn tại trong hệ thống!", false, 0, 0, 0, 0));
                }
            }
        }



        foreach (var item in processedUnitNames)
        {
            unitDto.Id = Guid.NewGuid();
            unitDto.CreatedDate = DateTime.Now;
            unitDto.UnitCode = DateTimeOffset.Now.ToUnixTimeMilliseconds().ToString();
            unitDto.UnitName = item;

            var result = await _unitOfWork.Unit.InsertAsync(unitDto, idUserCurrent, nameUserCurrent);

            if (!result.Success)
            {
                return Ok(result);
            }
        }


        return Ok(new TemplateApi<UnitDTO>(null, null, "Thêm mới đơn vị thành công!", true, 0, 0, 0, 0));
    }

    // HttpPut: api/Unit/UpdateUnit
    [HttpPut("updateUnit")]
    [Authorize(ListRole.User)]
    public async Task<IActionResult> UpdateUnit(UnitRequest unitRequest)
    {
        var idUserCurrent = (Guid)Request.HttpContext.Items["UserId"]!;
        var nameUserCurrent = (string)Request.HttpContext.Items["UserName"]!;

        var unitDto = unitRequest.Adapt<UnitDTO>();

        var result = await _unitOfWork.Unit.UpdateAsync(unitDto, idUserCurrent, nameUserCurrent);
        _logger.LogInformation("Thành công : {message}", result.Message);
        return Ok(result);
    }

    // HttpDelete: /api/Unit/DeleteUnit
    [HttpDelete("deleteUnit")]
    [Authorize(ListRole.User)]
    public async Task<IActionResult> DeleteUnit(List<Guid> idUnit)
    {
        var idUserCurrent = (Guid)Request.HttpContext.Items["UserId"]!;
        var nameUserCurrent = (string)Request.HttpContext.Items["UserName"]!;
        //foreach (var item in idUnit)
        //{
        //    var getUserUnit = await _unitOfWork.Unit.GetByIdUnit(item);

        //    if (getUserUnit.Payload != null)
        //    {
        //        return Ok(new TemplateApi<RoleDTO>(null, null, "Đơn vị/phòng ban đã được sử dụng", false, 0, 0, 0, 0));
        //    }
        //}


        var result = await _unitOfWork.Unit.RemoveListAsync(idUnit, idUserCurrent, nameUserCurrent);
        return Ok(result);
    }

    // HttpPut: /api/Unit/HideUnit
    [HttpPut("hideUnit")]
    [Authorize(ListRole.User)]
    public async Task<IActionResult> HideUnit(List<Guid> idUnit, bool isHide)
    {
        var idUserCurrent = (Guid)Request.HttpContext.Items["UserId"]!;
        var nameUserCurrent = (string)Request.HttpContext.Items["UserName"]!;
        foreach (var item in idUnit)
        {
            var unit = await _unitOfWork.Unit.GetByIdAsync(item);

            var getUserUnit = await _unitOfWork.Unit.GetByIdUnit(item);

            if (getUserUnit.Payload != null && isHide == true)
            {
                return Ok(new TemplateApi<RoleDTO>(null, null, "Đơn vị/phòng ban đang được sử dụng không thể khóa", false, 0, 0, 0, 0));
            }

            if (unit.Payload == null || unit.Payload == null)
            {
                return Ok(new TemplateApi<UnitDTO>(null, null, "Tài khoản có này không tồn tại !", false, 0, 0, 0, 0));
            }

            if (unit.Payload.IsHide == true && isHide == true)
            {
                return Ok(new TemplateApi<UnitDTO>(null, null, "Phòng ban: " + unit.Payload.UnitName + " đã được khóa !", false, 0, 0, 0, 0));
            }
            else if (unit.Payload.IsHide == false && isHide == false)
            {
                return Ok(new TemplateApi<UnitDTO>(null, null, "Phòng ban: " + unit.Payload.UnitName + " đã được kích hoạt !", true, 0, 0, 0, 0));
            }
            else if (idUserCurrent == item)
            {
                return Ok(new TemplateApi<UserDTO>(null, null, "Không thể thao tác trên tài khoản của bạn !", false, 0, 0, 0, 0));
            }
        }
        var result = await _unitOfWork.Unit.HideByList(idUnit, isHide, idUserCurrent, nameUserCurrent);
        return Ok(result);
    }

    [HttpPost("insertUserByIdUnit")]
    [Authorize(ListRole.User)]
    public async Task<IActionResult> InsertUserByIdUnit(List<Guid> ids, Guid idUnit)
    {
        var idUserCurrent = (Guid)Request.HttpContext.Items["UserId"]!;
        var nameUserCurrent = (string)Request.HttpContext.Items["UserName"]!;
        var templateApi = await _unitOfWork.Unit.InsertUserByIdUnit(ids, idUnit, idUserCurrent, nameUserCurrent);
        _logger.LogInformation("Thành công : {message}", templateApi.Message);
        return Ok(templateApi);
    }

    [HttpPut("deleteUserByIdUnit")]
    [Authorize(ListRole.User)]
    public async Task<IActionResult> DeleteUserByIdUnit([FromBody] List<Guid> ids, Guid idUnit)
    {
        var idUserCurrent = (Guid)Request.HttpContext.Items["UserId"]!;
        var nameUserCurrent = (string)Request.HttpContext.Items["UserName"]!;
        var templateApi = await _unitOfWork.Unit.DeleteUserByIdUnit(ids, idUnit, idUserCurrent, nameUserCurrent);
        _logger.LogInformation("Thành công : {message}", templateApi.Message);
        return Ok(templateApi);
    }

    #endregion
}