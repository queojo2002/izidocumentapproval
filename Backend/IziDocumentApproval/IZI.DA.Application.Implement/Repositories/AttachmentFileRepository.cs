using Dapper;
using DocumentFormat.OpenXml.EMMA;
using IZI.DA.Application.Dto.DTOs;
using IZI.DA.Application.Implement.Services;
using IZI.DA.Application.Interface.Interface.IRepositories;
using IZI.DA.Application.Interface.Interface.IServices;
using IZI.DA.Application.Queries.Queries;
using IZI.DA.Application.Utilities.Utils;
using IZI.DA.Domain.Core.Entities;
using Mapster;
using Microsoft.Data.SqlClient;
using Microsoft.Extensions.Configuration;
using System.Data;
using System.Threading.Channels;

namespace IZI.DA.Application.Implement.Repositories;

public class AttachmentFileRepository : IAttachmentFileRepository
{
    #region ===[ Private Members ]=============================================================

    private readonly IConfiguration _configuration;
    private readonly Channel<EmailMessage> _channel;
    private readonly IReferenceNumberService _referenceService;
    private readonly IAuditService _auditService;


    #endregion

    #region ===[ Constructor ]=================================================================

    public AttachmentFileRepository(IConfiguration configuration, Channel<EmailMessage> channel, IReferenceNumberService referenceService, IAuditService auditService)
    {
        _configuration = configuration;
        _channel = channel;
        _referenceService = referenceService;
        _auditService = auditService;
    }

    #endregion

    #region ===[ AttachmentFileRepository Methods ]==========================================

    public async Task<TemplateApi<AttachmentFileDTO>> GetAllAsync(int pageNumber, int pageSize)
    {
        using IDbConnection connection = new SqlConnection(_configuration.GetConnectionString("DBConnection"));
        connection.Open();

        var datas = (await connection.QueryAsync<AttachmentFileDTO>(AttachmentFileSqlQueries.QueryGetAll)).ToList();

        return new Pagination().HandleGetAllRespond(pageNumber, pageSize, datas.Select(u => u.Adapt<AttachmentFileDTO>()), datas.Count);
    }

    public async Task<TemplateApi<AttachmentFileDTO>> GetByFileNameAsync(string fileName)
    {
        using IDbConnection connection = new SqlConnection(_configuration.GetConnectionString("DBConnection"));
        connection.Open();

        var data = await connection.QueryFirstOrDefaultAsync<AttachmentFile>(AttachmentFileSqlQueries.QueryGetByFileName, new { FileUniqueName = fileName });

        return new Pagination().HandleGetByIdRespond(data.Adapt<AttachmentFileDTO>());
    }
    public async Task<TemplateApi<AttachmentFileDTO>> GetByIdAsync(Guid id)
    {
        using IDbConnection connection = new SqlConnection(_configuration.GetConnectionString("DBConnection"));
        connection.Open();

        var data = await connection.QueryFirstOrDefaultAsync<AttachmentFile>(AttachmentFileSqlQueries.QueryGetById, new { Id = id });

        return new Pagination().HandleGetByIdRespond(data.Adapt<AttachmentFileDTO>());
    }

    public Task<TemplateApi<AttachmentFileDTO>> GetAllAvailable(int pageNumber, int pageSize)
    {
        throw new NotImplementedException();
    }

    public Task<bool> ExistsAsync(Guid id)
    {
        throw new NotImplementedException();
    }

    public async Task<TemplateApi<AttachmentFileDTO>> InsertAsync(AttachmentFileDTO model, Guid idUserCurrent, string fullName)
    {
        using IDbConnection connection = new SqlConnection(_configuration.GetConnectionString("DBConnection"));
        connection.Open();
        using var tran = connection.BeginTransaction();

        try
        {
            await _auditService.SetAuditFields(model, idUserCurrent, true);

            await connection.ExecuteAsync(AttachmentFileSqlQueries.QueryInsert, model, tran);

            tran.Commit();

            return new TemplateApi<AttachmentFileDTO>(null, null, "Thêm mới thành công !", true, 0, 0, 0, 0);
        }
        catch (Exception)
        {
            tran.Rollback();
            throw;
        }
    }

    public async Task<TemplateApi<AttachmentFileDTO>> RemoveListAsync(List<Guid> ids, Guid idUserCurrent, string fullName)
    {
        using IDbConnection connection = new SqlConnection(_configuration.GetConnectionString("DBConnection"));
        connection.Open();
        using var tran = connection.BeginTransaction();

        try
        {
            await connection.ExecuteAsync(AttachmentFileSqlQueries.QueryRemoveList, new { Ids = ids }, tran);

            tran.Commit();

            return new TemplateApi<AttachmentFileDTO>(null, null, "Xóa thành công !", true, 0, 0, 0, 0);
        }
        catch (Exception)
        {
            tran.Rollback();
            throw;
        }
    }
    public async Task<TemplateApi<AttachmentFileDTO>> RemoveListByIdAsync(Guid ids, Guid idUserCurrent, string fullName)
    {
        using IDbConnection connection = new SqlConnection(_configuration.GetConnectionString("DBConnection"));
        connection.Open();
        using var tran = connection.BeginTransaction();

        try
        {
            await connection.ExecuteAsync(AttachmentFileSqlQueries.QueryDelete, new { Id = ids }, tran);

            tran.Commit();

            return new TemplateApi<AttachmentFileDTO>(null, null, "Xóa thành công !", true, 0, 0, 0, 0);
        }
        catch (Exception)
        {
            tran.Rollback();
            throw;
        }
    }
    public async Task<TemplateApi<AttachmentFileDTO>> UpdateListByFileNameAsync(string fileName, Guid documentId, Guid attachmentId,Guid idUserCurrent)
    {
        using IDbConnection connection = new SqlConnection(_configuration.GetConnectionString("DBConnection"));
        connection.Open();
        using var tran = connection.BeginTransaction();

        try
        {
            var data = await connection.QueryFirstOrDefaultAsync<AttachmentFile>(AttachmentFileSqlQueries.QueryGetByFileName, new { FileUniqueName = fileName });

            //await connection.ExecuteAsync(AttachmentFileSqlQueries.QueryRemoveList, new { Ids = data.Id }, tran);
            await connection.ExecuteAsync(ReceivingDepartmentDocumentQueries.DeleteDocumentAttachmentMappings, new { DocumentId = documentId, AttachmentFileId =  data.Id}, tran);

            var oldAttachmentFiles = await connection.QueryAsync<DocumentAttachmentMappingDTO>(ReceivingDepartmentDocumentQueries.GetByIdDocument, new { DocumentId = documentId }, tran);
            if (oldAttachmentFiles != null)
            {
                foreach (var item in oldAttachmentFiles) await connection.ExecuteAsync(ReceivingDepartmentDocumentQueries.QueryDeleteDocumentAttachmentMappingsById, new { Id = item.Id }, tran);
            }

            var findAttachment = await connection.QueryFirstOrDefaultAsync<AttachmentFile>(AttachmentFileSqlQueries.QueryGetById, new { Id = attachmentId }, tran);
            if (findAttachment != null)
            {
                var documentAttachmentMappingDTO = new DocumentAttachmentMappingDTO
                {
                    Id = Guid.NewGuid(),
                    DocumentId = documentId,
                    AttachmentFileId = attachmentId,
                    Type = 1
                };

                await _auditService.SetAuditFields(documentAttachmentMappingDTO, idUserCurrent, true);
                await connection.ExecuteAsync(ReceivingDepartmentDocumentQueries.InsertDocumentAttachmentMappings, documentAttachmentMappingDTO, tran);
            }
            tran.Commit();

            return new TemplateApi<AttachmentFileDTO>(null, null, "Xóa thành công !", true, 0, 0, 0, 0);
        }
        catch (Exception)
        {
            tran.Rollback();
            throw;
        }
    }

    public async Task<TemplateApi<AttachmentFileDTO>> UpdateAsync(AttachmentFileDTO model, Guid idUserCurrent, string fullName)
    {
        using IDbConnection connection = new SqlConnection(_configuration.GetConnectionString("DBConnection"));
        connection.Open();
        using var tran = connection.BeginTransaction();

        try
        {
            var attachmentFile = model.Adapt<AttachmentFile>();
            await connection.ExecuteAsync(AttachmentFileSqlQueries.QueryUpdate, attachmentFile, tran);

            var diary = new Diary()
            {
                Id = Guid.NewGuid(),
                Content = $"{fullName} đã cập nhật bảng AttachmentFile",
                UserId = idUserCurrent,
                UserName = fullName,
                DateCreate = DateTime.Now,
                Title = "Cập nhật CSDL",
                Operation = "Update",
                Table = "AttachmentFile",
                IsSuccess = true,
                WithId = model.Id
            };

            await connection.ExecuteAsync(DiarySqlQueries.QuerySaveDiary, diary, tran);

            tran.Commit();

            return new TemplateApi<AttachmentFileDTO>(null, null, "Cập nhật thành công !", true, 0, 0, 0, 0);
        }
        catch (Exception)
        {
            // roll the transaction back
            tran.Rollback();
            throw;
        }
    }
    #endregion
}

