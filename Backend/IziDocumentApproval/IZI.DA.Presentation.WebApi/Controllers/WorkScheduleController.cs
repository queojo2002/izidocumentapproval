using IZI.DA.Application.Dto.DTOs;
using IZI.DA.Application.Dto.DTOs.Task;
using IZI.DA.Application.Interface;
using IZI.DA.Domain.Kernel.Utils;
using IZI.DA.Presentation.Validation.Models;
using IZI.DA.Presentation.Validation.Models.Discussion;
using IZI.DA.Presentation.WebApi.Permission;
using Mapster;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;

namespace IZI.DA.Presentation.WebApi.Controllers
{
    [Route("api/v1/WorkSchedule")]
    [ApiController]
    public class WorkScheduleController : ControllerBase
    {
        private readonly IUnitOfWork _unitOfWork;
        private readonly ILogger<WorkScheduleController> _logger;

        public WorkScheduleController(IUnitOfWork unitOfWork, ILogger<WorkScheduleController> logger)
        {
            _unitOfWork = unitOfWork;
            _logger = logger;
        }
        [HttpPost("insertWorkSchedule")]
        [Authorize(ListRole.User)]
        public async Task<IActionResult> InsertWorkSchedule(WorkScheduleModel model)
        {
            var idUserCurrent = (Guid)Request.HttpContext.Items["UserId"]!;
            var nameUserCurrent = (string)Request.HttpContext.Items["UserName"]!;
            var workSchedule = model.Adapt<WorkScheduleDTO>();
            workSchedule.Id = Guid.NewGuid();
            workSchedule.CreateDate = DateTime.Now;
            workSchedule.IdUser = idUserCurrent;
            var result = await _unitOfWork.WorkSchedule.InsertAsync(workSchedule, idUserCurrent, nameUserCurrent);
            _logger.LogInformation("Thành công : {message}", result.Message);
            return Ok(result);
        }
    }
}
