using IZI.DA.Application.Dto.DTOs;
using IZI.DA.Application.Utilities.Utils;

namespace IZI.DA.Application.Interface.Interface.IRepositories
{
    public interface IDocumentsOutgoingTextRepository : IRepository<DocumentsOutgoingTextDTO>
    {
        Task<TemplateApi<DocumentsOutgoingTextDTO>> GetAllAsync(int pageNumber, int pageSize, Guid userId);
        Task<TemplateApi<DocumentHistoriesDTO>> GetListHistoryByDocumentId(int pageNumber, int pageSize, Guid documentId);
        Task<TemplateApi<DocumentsOutgoingTextDTO>> UpdateStatusAsync(Guid idDocumnet, string status);
        Task<TemplateApi<dynamic>> FilterAndSortDataAsync(IEnumerable<dynamic> data, Guid userId);
        Task<TemplateApi<string>> ExportWordAsync(Guid idDocument, string templatePath);
        Task<Dictionary<string, object>> ExportPdfAsync(Guid idDocument);
    }
}
