using IZI.DA.Application.Dto.Args.Task;
using IZI.DA.Application.Dto.DTOs.Explanation;
using IZI.DA.Application.Utilities.Utils;

namespace IZI.DA.Application.Interface.Interface.IRepositories
{
    public interface IExplanationRepository : IRepository<ExplanationDTO>
    {
        public Task<TemplateApi<ExplanationTemplateDTO>> GetListExplanationTemplate(int pageNumber, int pageSize);
        public Task<TemplateApi<ExplanationTemplateDTO>> GetExplanationTemplateById(Guid id);
        public Task<TemplateApi<ExplanationTemplateDTO>> DeleteExplanationTemplateById(Guid id);
        public Task<TemplateApi<ExplanationTemplateDetailDTO>> GetListExplanationTemplateByType(Guid idParent);
        public Task<TemplateApi<ExplanationTemplateDetailDTO>> GetListTabExplanationTemplate(Guid idExplanationTemplate);
        public Task<TemplateApi<ExplanationDTO>> GetAllExplanationByIdParent(Guid idExplanationParent, int pageNumber, int pageSize);

        public Task<TemplateApi<ExplanationTemplateDTO>> UpSertExplanationTemplate(ExplanationTemplateDetailV1 args, Guid idUserCurrent, string fullName);
        public Task<byte[]> ExportExplanation(string TEMPLATE_PATH, Guid idUserCurrent, Guid id);
        public Task<byte[]> ExportExplanations(Guid id, byte[] fileBytes, Guid idUserCurrent);
        public Task<TemplateApi<ExplanationTemplateDTO>> CloneExplanationTemplate(Guid id, Guid idUserCurrent, string fullName);
        public Task<TemplateApi<ExplanationTemplateDTO>> SetDefaultExplanationTemplate(Guid id, Guid idUserCurrent, string fullName);
    }
}
