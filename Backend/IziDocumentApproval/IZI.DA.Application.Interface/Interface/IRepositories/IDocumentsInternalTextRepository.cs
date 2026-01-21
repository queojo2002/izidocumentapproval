using IZI.DA.Application.Dto.DTOs;
using IZI.DA.Application.Utilities.Utils;

namespace IZI.DA.Application.Interface.Interface.IRepositories;

public interface IDocumentsInternalTextRepository : IRepository<DocumentsInternalTextDTO>
{
    Task<TemplateApi<DocumentsInternalTextDTO>> GetAllAsync(int pageNumber, int pageSize, Guid userId);
    Task<TemplateApi<DocumentsInternalTextDTO>> UpdateStatusAsync(Guid idDocumnet, string status);
    Task<TemplateApi<string>> ExportWordAsync(Guid idDocument, string templatePath);
    Task<Dictionary<string, string>> ExportPdfAsync(Guid idDocument);
}

