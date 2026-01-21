using IZI.DA.Application.Dto.DTOs;
using IZI.DA.Application.Utilities.Utils;
using IZI.DA.Presentation.Validation.Models.Document;

namespace IZI.DA.Application.Interface.Interface.IRepositories;

public interface IDocumentsIncomingTextRepository : IRepository<DocumentsIncomingTextDTO>
{
    Task<TemplateApi<DocumentsIncomingTextDTO>> GetAllAsync(int pageNumber, int pageSize, Guid userId);
    Task<string> GenerateNewReferenceNumber(string name);
    Task<TemplateApi<DocumentsIncomingTextDTO>> UpdateStatusAsync(Guid idDocumnet, string status);
    Task<TemplateApi<List<DocumentsIncomingTextDTO>>> SearchDocument(SearchDocumentRequest searchDocumentRequest, Guid idUserCurrent);
    Task<TemplateApi<PartnerDTO>> GetAllPartnerByDocumentIdAsync(int pageNumber, int pageSize, Guid documentId);
    Task<TemplateApi<string>> ExportWordAsync(Guid idDocument, string templatePath);
    Task<Dictionary<string, object>> ExportPdfAsync(Guid idDocument);
    Task<List<(string fullName, string signatureBase64)>> GetSignaturesAsync(Guid idDocument);
}

