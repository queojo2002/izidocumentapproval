using IZI.DA.Application.Dto.DTOs;
using IZI.DA.Application.Utilities.Utils;

namespace IZI.DA.Application.Interface.Interface.IRepositories
{
    public interface ISignatureRepository : IRepository<SignatureDTO>
    {
        public Task<TemplateApi<SignatureDTO>> GetAllSignature(int pageNumber, int pageSize);
        public Task<TemplateApi<SignatureDTO>> SetDefaultSignature(Guid id, Guid idUserCurrent, string fullName);
        public Task<TemplateApi<SignatureDTO>> GetListSignatureByUserId(Guid userId);
        public Task<TemplateApi<SignatureDTO>> RemoveByUserIdAsync(List<Guid> idUsers, Guid idUserCurrent, string fullName);

    }
}
