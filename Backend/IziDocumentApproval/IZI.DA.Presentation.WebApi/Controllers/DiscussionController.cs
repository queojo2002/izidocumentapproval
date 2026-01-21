using IZI.DA.Application.Dto.DTOs;
using IZI.DA.Application.Interface;
using IZI.DA.Domain.Kernel.Utils;
using IZI.DA.Presentation.Validation.Models.Discussion;
using IZI.DA.Presentation.WebApi.Permission;
using Mapster;
using Microsoft.AspNetCore.Mvc;

namespace IZI.DA.Presentation.WebApi.Controllers
{
    [Route("api/v1/Discussion")]
    [ApiController]
    public class DiscussionController : ControllerBase
    {
        #region ===[ Private Members ]=============================================================

        private readonly IUnitOfWork _unitOfWork;
        private readonly ILogger<DiscussionController> _logger;

        #endregion

        #region ===[ Constructor ]=================================================================

        public DiscussionController(IUnitOfWork unitOfWork, ILogger<DiscussionController> logger)
        {
            _unitOfWork = unitOfWork;
            _logger = logger;
        }

        #endregion
       
        [HttpGet("getListDiscussionByIdDocument")]
        public async Task<IActionResult> GetListDiscussionByIdDocument(Guid idDocument, int pageNumber, int pageSize)
        {
            var templateApi = await _unitOfWork.Discussion.GetByIdDocumentAsync(idDocument, pageNumber, pageSize);
            _logger.LogInformation("Thành công : {message}", templateApi.Message);
            return Ok(templateApi);
        }
        [HttpPost("insertDiscussion")]
        [Authorize(ListRole.User)]
        public async Task<IActionResult> InsertDocument(DiscussionModel discussionModel)
        {
            var idUserCurrent = (Guid)Request.HttpContext.Items["UserId"]!;
            var nameUserCurrent = (string)Request.HttpContext.Items["UserName"]!;
            var user = _unitOfWork.User.GetByIdAsync(idUserCurrent).Result;
            var discussionDto = discussionModel.Adapt<DiscussionDTO>();

            discussionDto.Id = Guid.NewGuid();
            discussionDto.Created = DateTime.Now;
            discussionDto.Modified = DateTime.Now;
            discussionDto.CreatedByFullName = nameUserCurrent;
            discussionDto.CreatedBy = user?.Payload?.Email;
            discussionDto.CreatedById = idUserCurrent;
            discussionDto.ParentDiscussionId = idUserCurrent;

            var result = await _unitOfWork.Discussion.InsertAsync(discussionDto, idUserCurrent, nameUserCurrent);
            if (result.Success)
            {
                var rd = new DocumentDiscussionMappingDTO
                {
                    Id = Guid.NewGuid(),
                    DiscussionId = discussionDto.Id,
                    DocumentId = discussionModel.IdDocument ?? Guid.Empty,
                    Created = DateTimeOffset.Now,
                    Modified = DateTimeOffset.Now
                };

                await _unitOfWork.Discussion.InsertDocumentDiscussionMappingAsync(rd, idUserCurrent, nameUserCurrent);
            }

            _logger.LogInformation("Thành công : {message}", result.Message);
            return Ok(result);
        }
    }
}
