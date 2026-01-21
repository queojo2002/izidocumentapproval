using IZI.DA.Application.Dto.DTOs;
using IZI.DA.Application.Dto.DTOs.Custom;
using IZI.DA.Application.Utilities.Utils;

namespace IZI.DA.Application.Interface.Interface.IRepositories;

public interface ICommentRepository : IRepository<CommentDTO>
{
    Task<TemplateApi<CommentItemDTO>> GetByItemIdAsync(Guid itemId, Guid currentUserId);
    Task<TemplateApi<CommentDTO>> ToggleLikeAsync(Guid commentId, Guid userId, string fullName);


}

