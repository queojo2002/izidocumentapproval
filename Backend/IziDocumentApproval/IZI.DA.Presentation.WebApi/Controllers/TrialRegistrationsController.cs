using IZI.DA.Application.Dto.DTOs;
using IZI.DA.Application.Interface;
using IZI.DA.Application.Utilities.Utils;
using IZI.DA.Presentation.Validation.Models.TrialRegistration;
using Mapster;
using Microsoft.AspNetCore.Mvc;

namespace IZI.DA.Presentation.WebApi.Controllers;


[Route("api/v1/trialRegistrations")]
[ApiController]
public class TrialRegistrationsController : Controller
{
    private readonly IUnitOfWork _unitOfWork;
    private readonly ILogger<TrialRegistrationsController> _logger;

    public TrialRegistrationsController(IUnitOfWork unitOfWork, ILogger<TrialRegistrationsController> logger, IWebHostEnvironment env)
    {
        _unitOfWork = unitOfWork;
        _logger = logger;
    }

    [HttpPost("register")]
    public async Task<IActionResult> TrialRegister(TrialRegistrationsModel model)
    {
        // Validate thủ công
        if (string.IsNullOrWhiteSpace(model.Product))
        {
            return Ok(new TemplateApi<TrialRegistrationsDTO>(null, null, "Vui lòng chọn sản phẩm", false, 0, 0, 0, 0));
        }

        if (model.BusinessType != 0 && model.BusinessType != 1)
        {
            return Ok(new TemplateApi<TrialRegistrationsDTO>(null, null, "Loại hình kinh doanh không hợp lệ", false, 0, 0, 0, 0));
        }

        if (model.BusinessType == 1) // Hộ kinh doanh
        {
            if (string.IsNullOrWhiteSpace(model.CCCD) || model.CCCD.Length != 12 || !model.CCCD.All(char.IsDigit))
            {
                return Ok(new TemplateApi<TrialRegistrationsDTO>(null, null, "CCCD phải đủ 12 chữ số", false, 0, 0, 0, 0));
            }
        }

        if (string.IsNullOrWhiteSpace(model.TaxCode))
        {
            return Ok(new TemplateApi<TrialRegistrationsDTO>(null, null, "Vui lòng nhập mã số thuế", false, 0, 0, 0, 0));
        }

        if (string.IsNullOrWhiteSpace(model.TenantName))
        {
            var msg = model.BusinessType == 0 ? "Vui lòng nhập tên công ty" : "Vui lòng nhập tên hộ kinh doanh";
            return Ok(new TemplateApi<TrialRegistrationsDTO>(null, null, msg, false, 0, 0, 0, 0));
        }

        if (string.IsNullOrWhiteSpace(model.LastName))
        {
            return Ok(new TemplateApi<TrialRegistrationsDTO>(null, null, "Vui lòng nhập họ và đệm", false, 0, 0, 0, 0));
        }

        if (string.IsNullOrWhiteSpace(model.FirstName))
        {
            return Ok(new TemplateApi<TrialRegistrationsDTO>(null, null, "Vui lòng nhập tên", false, 0, 0, 0, 0));
        }

        if (string.IsNullOrWhiteSpace(model.Email) || !model.Email.Contains("@"))
        {
            return Ok(new TemplateApi<TrialRegistrationsDTO>(null, null, "Định dạng email không hợp lệ", false, 0, 0, 0, 0));
        }

        if (string.IsNullOrWhiteSpace(model.Phone) || model.Phone.Length != 10 || !model.Phone.All(char.IsDigit))
        {
            return Ok(new TemplateApi<TrialRegistrationsDTO>(null, null, "Số điện thoại phải đủ 10 chữ số", false, 0, 0, 0, 0));
        }

        // Nếu doanh nghiệp thì bắt buộc chọn vị trí
        if (model.BusinessType == 0 && string.IsNullOrWhiteSpace(model.JobPosition))
        {
            return Ok(new TemplateApi<TrialRegistrationsDTO>(null, null, "Vui lòng chọn vị trí công việc", false, 0, 0, 0, 0));
        }


        var modelDTO = model.Adapt<TrialRegistrationsDTO>();
        modelDTO.Id = Guid.NewGuid();

        var result = await _unitOfWork.TrialRegistration.InsertAsync(modelDTO, Guid.Empty, string.Empty);

        return Ok(result);
    }
    [HttpGet("getAllListTrialRegistrations")]
    public async Task<IActionResult> GetAllListTrialRegistrations(int pageNumber, int pageSize)
    {
        var datas = await _unitOfWork.TrialRegistration.GetAllAsync(pageNumber, pageSize);
        return Ok(datas);
    }
    [HttpGet("getAllListTrialRegistrationsById")]
    public async Task<IActionResult> GetAllListTrialRegistrationsById(Guid id)
    {
        var datas = await _unitOfWork.TrialRegistration.GetByIdAsync(id);
        return Ok(datas);
    }
}

