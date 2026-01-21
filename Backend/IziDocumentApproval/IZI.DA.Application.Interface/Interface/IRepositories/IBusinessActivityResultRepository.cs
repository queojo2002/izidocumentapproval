using IZI.DA.Application.Dto.Args.BusinessActivityResults.Generate;
using IZI.DA.Application.Dto.DTOs;
using IZI.DA.Application.Dto.DTOs.BusinessActivityResults;
using IZI.DA.Application.Utilities.Utils;

namespace IZI.DA.Application.Interface.Interface.IRepositories;

public interface IBusinessActivityResultRepository : IRepository<BusinessActivityResultDTO>
{
    public Task<TemplateApi<ArrayResultDTO>> GenerateBusinessActivityResult(GenerateBusinessActivityResultArgs args, Guid idUserCurrent, string nameUserCurrent);

    public Task<byte[]> ExportBusinessActivityResult(Guid id, string TEMPLATE_PATH);

    public Task<Dictionary<string, dynamic>> GetBusinessActivityResultData(DateTime fromDate, DateTime toDate, Guid idUserCurrent, Guid? departmentId = null);

}

