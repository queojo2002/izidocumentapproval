using IZI.DA.Application.Dto.DTOs;
using IZI.DA.Application.Dto.DTOs.Custom;
using IZI.DA.Application.Utilities.Utils;

namespace IZI.DA.Application.Interface.Interface.IRepositories;

public interface IDocumentTemplateDataRepository : IRepository<DocumentTemplateDataDTO>
{
    Task<TemplateApi<DocumentTemplateDataDTO>> RemoveListAsync(List<Guid> ids, string uploadedFilesFolder, Guid idUserCurrent, string fullName);

    Task<TemplateApi<DocumentStorageStatisticsDTO>> GetDocumentStorageStatistics(string folderPath);
}

