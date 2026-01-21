using IZI.DA.Application.Dto.Args.Task;
using IZI.DA.Application.Dto.DTOs.Explanation;
using IZI.DA.Application.Utilities.Utils;

namespace IZI.DA.Application.Interface.Interface.IRepositories
{
    public interface IExplanationTemplateMappingRepository : IRepository<ExplanationTemplateMappingDTO>
    {
        //public Task<TemplateApi<ExplanationTemplateMappingDTO>> GetExplanationTemplateMappingById(Guid id);
        public Task<TemplateApi<ExplanationTemplateMappingDTO>> GetListTabAndData(Guid idReport, string indexCode);
        public Task<TemplateApi<ExplanationTemplateMappingDTO>> GetTabByIndexCode(Guid idReport, string indexCode);
        public Task<TemplateApi<ExplanationTemplateMappingDTO>> DeleteExplanationTemplateMappingById(Guid id);
        public Task<TemplateApi<ExplanationTemplateMappingDTO>> GetListExplanationTemplateMappingByType(Guid idParent);
        public Task<TemplateApi<ExplanationTemplateMappingDTO>> GetListTabExplanationTemplateMapping(Guid idReport);

        public Task<TemplateApi<ExplanationTemplateMappingDTO>> UpSertExplanationTemplateMapping(ExplanationTemplateDetailV1 args, Guid idUserCurrent, string fullName);
        public Task<TemplateApi<ExplanationTemplateMappingDTO>> CloneExplanationTemplateMapping(Guid id, Guid idUserCurrent, string fullName);
    }
}
