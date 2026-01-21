using IZI.DA.Application.Dto.DTOs;
using IZI.DA.Application.Utilities.Utils;

namespace IZI.DA.Application.Interface.Interface.IRepositories
{
    public interface IDocumentDraftRepository : IRepository<DocumentDraftDTO>
    {
        Task<TemplateApi<DocumentDraftDTO>> RemoveByIdAsync(Guid id, Guid idUserCurrent, string fullName);
    }

}
