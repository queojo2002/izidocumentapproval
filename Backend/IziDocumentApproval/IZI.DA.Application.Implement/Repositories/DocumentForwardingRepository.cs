using Dapper;
using DocumentFormat.OpenXml.Office2010.Word;
using DPD.HR.Application.Implement.Repositories;
using DPD.HR.Application.Queries.Queries;
using DPD.HumanResources.Interface.Interfaces;
using IZI.DA.Application.Dto.DTOs;
using IZI.DA.Application.Interface.Interface.IRepositories;
using IZI.DA.Application.Interface.Interface.IServices;
using IZI.DA.Application.Queries.Queries;
using IZI.DA.Application.Utilities.Utils;
using IZI.DA.Domain.Core.Entities;
using Mapster;
using Microsoft.Data.SqlClient;
using Microsoft.Extensions.Configuration;
using System.Data;

namespace IZI.DA.Application.Implement.Repositories;

public class DocumentForwardingRepository : IDocumentForwardingRepository
{
    #region ===[ Private Members ]=============================================================

    private readonly IConfiguration _configuration;
    private readonly IAuditService _auditService;
    private readonly IWorkFlowRepository _workFlowRepository;
    private readonly string HOST_URL = string.Empty;
  
    #endregion

    #region ===[ Constructor ]=================================================================

    public DocumentForwardingRepository(IConfiguration configuration, IAuditService auditService, IWorkFlowRepository workFlowRepository)
    {
        this._configuration = configuration;
        this._auditService = auditService;
        this._workFlowRepository = workFlowRepository;
        HOST_URL = _configuration["Host"]!;
      
    }

    #endregion
    public Task<bool> ExistsAsync(Guid id)
    {
        throw new NotImplementedException();
    }

    public async Task<TemplateApi<DocumentForwardingDTO>> GetAllAsync(int pageNumber, int pageSize)
    {
        using IDbConnection connection = new SqlConnection(_configuration.GetConnectionString("DBConnection"));
        connection.Open();

        var datas = (await connection.QueryAsync<DocumentForwarding>(DocumentForwardingQueries.QueryGetAll)).ToList();

        return new Pagination().HandleGetAllRespond(pageNumber, pageSize, datas.Select(u => u.Adapt<DocumentForwardingDTO>()), datas.Count);
    }
    public async Task<TemplateApi<DocumentForwardingDTO>> GetAllByDocumentIdAsync(int pageNumber, int pageSize, Guid documentId)
    {
        using IDbConnection connection = new SqlConnection(_configuration.GetConnectionString("DBConnection"));
        connection.Open();

        var datas = (await connection.QueryAsync<DocumentForwarding>(DocumentForwardingQueries.QueryGetByDocumentId, new { DocumentId = documentId})).ToList();

        return new Pagination().HandleGetAllRespond(pageNumber, pageSize, datas.Select(u => u.Adapt<DocumentForwardingDTO>()), datas.Count);
    }

    public Task<TemplateApi<DocumentForwardingDTO>> GetAllAvailable(int pageNumber, int pageSize)
    {
        throw new NotImplementedException();
    }

    public async Task<List<Guid>> GetAllListUserAllowAsync(Guid userId)
    {
        using IDbConnection connection = new SqlConnection(_configuration.GetConnectionString("DBConnection"));
        connection.Open();

        var datas = (await connection.QueryAsync<DocumentForwarding>(DocumentForwardingQueries.QueryGetByToUserId, new { ToUserId = userId })).ToList();

        return datas.Select(e => e.ToUserId).Distinct().ToList();
    }

    public Task<TemplateApi<DocumentForwardingDTO>> GetByIdAsync(Guid id)
    {
        throw new NotImplementedException();
    }

    public async Task<TemplateApi<DocumentForwardingDTO>> InsertAsync(DocumentForwardingDTO model, Guid idUserCurrent, string fullName)
    {
        using IDbConnection connection = new SqlConnection(_configuration.GetConnectionString("DBConnection"));

        connection.Open();

        using var tran = connection.BeginTransaction();

        try
        {
            var unitOfCreator = await connection.QueryFirstOrDefaultAsync<User>(UserSqlQueries.UserById, new { Id = idUserCurrent }, tran);
            var user = await connection.QueryFirstOrDefaultAsync<User>(UserSqlQueries.UserById, new { Id = model.ToUserId }, tran);
            var documentsIncomingText = await connection.QueryFirstOrDefaultAsync<DocumentsIncomingText>(DocumentsIncomingTextSqlQueries.QueryGetDocumentsIncomingTextById, new { Id = model.DocumentId }, tran);
            var documentsOutgoingText = await connection.QueryFirstOrDefaultAsync<DocumentsOutgoingText>(DocumentsOutgoingTextQueries.QueryGetDocumentsOutgoingTextById, new { Id = model.DocumentId }, tran);
            var documentsInternalText = (await connection.QueryFirstOrDefaultAsync<DocumentsInternalText>(DocumentsInternalTextQueries.QueryGetDocumentsInternalTextById, new { Id = model.DocumentId },tran));
            if (model.FromUserId == model.ToUserId)
            {
                throw new Exception("Người chuyển và người nhận không được trùng nhau!");
            }
            var isDuplicate = await connection.ExecuteScalarAsync<int>(DocumentForwardingQueries.QueryIsDuplicate, new { DocumentId = model.DocumentId, FromUserId = model.FromUserId, ToUserId = model.ToUserId }, tran);

            if (isDuplicate > 0)
                throw new Exception("Văn bản này đã được chuyển tiếp giữa hai người này trước đó. Vui lòng kiểm tra lại!");

            var isDuplicateReceiver = await connection.ExecuteScalarAsync<int>(DocumentForwardingQueries.QueryCheckUserHasReceivedDocumentBefore, new { DocumentId = model.DocumentId, UserId = model.ToUserId }, tran);

            if (isDuplicateReceiver > 0)
                throw new Exception("Văn bản này đã được chuyển tiếp đến cho người dùng này rồi!");


            model.Id = Guid.NewGuid();
            await _auditService.SetAuditFields(model, idUserCurrent, true);


            await connection.ExecuteAsync(DocumentForwardingQueries.QueryInsert, model, tran);
            
            await _workFlowRepository.SendNotificationByDocumentAsync(connection, tran, documentsIncomingText,documentsInternalText,documentsOutgoingText, user, unitOfCreator, HOST_URL);
            
            var diary = new Diary()
            {
                Id = Guid.NewGuid(),
                Content = $"{fullName} đã thêm mới bảng DocumentForwarding",
                UserId = idUserCurrent,
                UserName = fullName,
                DateCreate = DateTime.Now,
                Title = "Thêm mới CSDL",
                Operation = "Create",
                Table = "DocumentForwarding",
                IsSuccess = true,
                WithId = model.Id
            };

            await connection.ExecuteAsync(DiarySqlQueries.QuerySaveDiary, diary, tran);

            tran.Commit();
            return new TemplateApi<DocumentForwardingDTO>(null, null, "Chuyển tiếp thành công!", true, 0, 0, 0, 0);
        }
        catch (Exception ex)
        {
            tran.Rollback();
            return new TemplateApi<DocumentForwardingDTO>(null, null, ex.Message, false, 0, 0, 0, 0);
        }
    }

    public async Task<TemplateApi<DocumentForwardingDTO>> RemoveListAsync(List<Guid> ids, Guid idUserCurrent, string fullName)
    {
        using IDbConnection connection = new SqlConnection(_configuration.GetConnectionString("DBConnection"));
        connection.Open();
        using var tran = connection.BeginTransaction();

        try
        {
            await connection.ExecuteAsync(DocumentForwardingQueries.QueryDelete, new { DocumentId = ids }, tran);

            var diaries = ids.Select(id => new Diary
            {
                Id = Guid.NewGuid(),
                Content = $"{fullName} đã xóa từ bảng DocumentForwarding",
                UserId = idUserCurrent,
                UserName = fullName,
                DateCreate = DateTime.Now,
                Title = "Xóa từ CSDL",
                Operation = "Delete",
                Table = "DocumentForwarding",
                IsSuccess = true,
                WithId = id
            }).ToList();

            await connection.ExecuteAsync(DiarySqlQueries.QuerySaveDiary, diaries, tran);

            tran.Commit();
            return new TemplateApi<DocumentForwardingDTO>(null, null, "Xóa thành công!", true, 0, 0, 0, 0);
        }
        catch (Exception)
        {
            tran.Rollback();
            throw;
        }
    }

    public Task<TemplateApi<DocumentForwardingDTO>> UpdateAsync(DocumentForwardingDTO model, Guid idUserCurrent, string fullName)
    {
        throw new NotImplementedException();
    }
}

