using IZI.DA.Application.Dto.DTOs;
using IZI.DA.Application.Interface.Interface.IRepositories;
using IZI.DA.Application.Interface.Interface.IServices;
using IZI.DA.Application.Utilities.Utils;
using Microsoft.Extensions.Configuration;

namespace IZI.DA.Application.Implement.Repositories;

public class CommentLikeRepository : ICommentLikeRepository
{

    private readonly IConfiguration _configuration;
    private readonly IAuditService _auditService;


    public CommentLikeRepository(IConfiguration configuration, IAuditService auditService)
    {
        _configuration = configuration;
        _auditService = auditService;
    }

    public Task<bool> ExistsAsync(Guid id)
    {
        throw new NotImplementedException();
    }

    public Task<TemplateApi<CommentLikeDTO>> GetAllAsync(int pageNumber, int pageSize)
    {
        throw new NotImplementedException();
    }

    public Task<TemplateApi<CommentLikeDTO>> GetAllAvailable(int pageNumber, int pageSize)
    {
        throw new NotImplementedException();
    }

    public Task<TemplateApi<CommentLikeDTO>> GetByIdAsync(Guid id)
    {
        throw new NotImplementedException();
    }

    public Task<TemplateApi<CommentLikeDTO>> InsertAsync(CommentLikeDTO model, Guid idUserCurrent, string fullName)
    {
        throw new NotImplementedException();
    }

    public Task<TemplateApi<CommentLikeDTO>> RemoveListAsync(List<Guid> ids, Guid idUserCurrent, string fullName)
    {
        throw new NotImplementedException();
    }

    public Task<TemplateApi<CommentLikeDTO>> UpdateAsync(CommentLikeDTO model, Guid idUserCurrent, string fullName)
    {
        throw new NotImplementedException();
    }
}

