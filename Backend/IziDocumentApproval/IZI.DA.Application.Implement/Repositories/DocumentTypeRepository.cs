using Dapper;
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

public class DocumentTypeRepository : IDocumentTypeRepository
{
    private readonly IConfiguration _configuration;
    private readonly Channel<EmailMessage> _channel;
    private readonly IReferenceNumberService _referenceService;
    private readonly IAuditService _auditService;

    public DocumentTypeRepository(IConfiguration configuration, Channel<EmailMessage> channel, IReferenceNumberService referenceService, IAuditService auditService)
    {
        _configuration = configuration;
        _channel = channel;
        _referenceService = referenceService;
        _auditService = auditService;
    }

    public Task<bool> ExistsAsync(Guid id)
    {
        throw new NotImplementedException();
    }

    public async Task<TemplateApi<DocumentTypeDTO>> GetAllAsync(int pageNumber, int pageSize)
    {
        using IDbConnection connection = new SqlConnection(_configuration.GetConnectionString("DBConnection"));
        connection.Open();

        var datas = (await connection.QueryAsync<DocumentType>(DocumentTypeSqlQueries.QueryGetAll)).ToList();

        return new Pagination().HandleGetAllRespond(pageNumber, pageSize, datas.Select(u => u.Adapt<DocumentTypeDTO>()), datas.Count);
    }

    public Task<TemplateApi<DocumentTypeDTO>> GetAllAvailable(int pageNumber, int pageSize)
    {
        throw new NotImplementedException();
    }

    public async Task<TemplateApi<DocumentTypeDTO>> GetByIdAsync(Guid id)
    {
        using IDbConnection connection = new SqlConnection(_configuration.GetConnectionString("DBConnection"));
        connection.Open();

        var data = await connection.QueryFirstOrDefaultAsync<DocumentType>(DocumentTypeSqlQueries.QueryGetById, new { Id = id });

        return new Pagination().HandleGetByIdRespond(data.Adapt<DocumentTypeDTO>());
    }

    public async Task<TemplateApi<DocumentTypeDTO>> InsertAsync(DocumentTypeDTO model, Guid idUserCurrent, string fullName)
    {
        using IDbConnection connection = new SqlConnection(_configuration.GetConnectionString("DBConnection"));
        connection.Open();
        using var tran = connection.BeginTransaction();

        try
        {
            model.Id = Guid.NewGuid();

            await _auditService.SetAuditFields(model, idUserCurrent, true);

            await connection.ExecuteAsync(DocumentTypeSqlQueries.QueryInsert, model, tran);

            var diary = new Diary()
            {
                Id = Guid.NewGuid(),
                Content = $"{fullName} đã thêm mới bảng DocumentType",
                UserId = idUserCurrent,
                UserName = fullName,
                DateCreate = DateTime.Now,
                Title = "Thêm mới CSDL",
                Operation = "Create",
                Table = "DocumentType",
                IsSuccess = true,
                WithId = model.Id
            };


            await connection.ExecuteAsync(DiarySqlQueries.QuerySaveDiary, diary, tran);

            tran.Commit();
            return new TemplateApi<DocumentTypeDTO>(null, null, "Thêm mới thành công!", true, 0, 0, 0, 0);
        }
        catch (Exception ex)
        {
            tran.Rollback();
            return new TemplateApi<DocumentTypeDTO>(null, null, "Có lỗi khi thêm mới dữ liệu!" + ex.Message, false, 0, 0, 0, 0);
        }
    }

    public async Task<TemplateApi<DocumentTypeDTO>> RemoveListAsync(List<Guid> ids, Guid idUserCurrent, string fullName)
    {
        using IDbConnection connection = new SqlConnection(_configuration.GetConnectionString("DBConnection"));
        connection.Open();
        using var tran = connection.BeginTransaction();

        try
        {
            var isDeletable = (await connection.QueryAsync<int>(DocumentTypeSqlQueries.IsDeletableQuery, new { Ids = ids }, tran)).SingleOrDefault();

            if (isDeletable == 1)
            {
                if (ids.Count == 1)
                {
                    return new TemplateApi<DocumentTypeDTO>(null, null, "Không thể xóa loại văn bản này vì đã được áp dụng!", false, 0, 0, 0, 0);
                }
                return new TemplateApi<DocumentTypeDTO>(null, null, "Không thể xóa danh sách loai văn bản này vì đã được áp dụng!", false, 0, 0, 0, 0);
            }

            await connection.ExecuteAsync(DocumentTypeSqlQueries.QueryDeleteByIds, new { Ids = ids }, tran);

            var diaries = ids.Select(item => new Diary
            {
                Id = Guid.NewGuid(),
                Content = $"{fullName} đã xóa từ bảng DocumentType",
                UserId = idUserCurrent,
                UserName = fullName,
                DateCreate = DateTime.Now,
                Title = "Xóa từ CSDL",
                Operation = "Delete",
                Table = "DocumentType",
                IsSuccess = true,
                WithId = item
            }).ToList();

            await connection.ExecuteAsync(DiarySqlQueries.QuerySaveDiary, diaries, tran);

            tran.Commit();
            return new TemplateApi<DocumentTypeDTO>(null, null, "Xóa dữ liệu thành công !", true, 0, 0, 0, 0);
        }
        catch (Exception ex)
        {
            tran.Rollback();
            return new TemplateApi<DocumentTypeDTO>(null, null, "Có lỗi khi thêm mới đối tác!", true, 0, 0, 0, 0);
        }
    }

    public async Task<TemplateApi<DocumentTypeDTO>> UpdateAsync(DocumentTypeDTO model, Guid idUserCurrent, string fullName)
    {
        using IDbConnection connection = new SqlConnection(_configuration.GetConnectionString("DBConnection"));
        connection.Open();
        using var tran = connection.BeginTransaction();

        try
        {
            var oldData = await connection.QueryFirstOrDefaultAsync<DocumentTypeDTO>(DocumentTypeSqlQueries.QueryGetById, new { Id = model.Id }, tran);
            var checkDocumentsIncomingText = await connection.QueryAsync<DocumentsIncomingText>(DocumentsIncomingTextSqlQueries.QueryGetListByDocumentTypeId, new { DocumentTypeId = model.Id }, tran);
            var checkDocumentsInternalText = await connection.QueryAsync<DocumentsInternalText>(DocumentsInternalTextQueries.QueryGetListByDocumentTypeId, new { DocumentTypeId = model.Id }, tran);
            var checkDocumentsOutgoingText = await connection.QueryAsync<DocumentsOutgoingText>(DocumentsOutgoingTextQueries.QueryGetListByDocumentTypeId, new { DocumentTypeId = model.Id }, tran);
            if(checkDocumentsIncomingText.Count() > 0 || checkDocumentsInternalText.Count() > 0 || checkDocumentsOutgoingText.Count() > 0)
            {
                return new TemplateApi<DocumentTypeDTO>(null, null, "Dữ liệu đang được sử dụng không thể cập nhật!", false, 0, 0, 0, 0);
            }
            if (oldData == null)
            {
                throw new Exception("Không tìm thấy dữ liệu để cập nhật!");
            }

            await _auditService.SetAuditFields(model, idUserCurrent, false);

            await connection.ExecuteAsync(DocumentTypeSqlQueries.QueryUpdate, model, tran);

            var changes = _auditService.GetChanges(oldData, model);

            string contentDiary = changes.Any() ? $"{fullName} đã cập nhật dữ liệu Loại văn bản (Id: {model.Id}):\n- {string.Join("\n- ", changes)}" : $"{fullName} cập nhật dữ liệu Loại văn bản (Id: {model.Id}) nhưng không có thay đổi dữ liệu.";

            var diary = new Diary()
            {
                Id = Guid.NewGuid(),
                Content = contentDiary,
                UserId = idUserCurrent,
                UserName = fullName,
                DateCreate = DateTime.Now,
                Title = "Cập nhật CSDL",
                Operation = changes.Any() ? "Update" : "NoChange",
                Table = "DocumentType",
                IsSuccess = true,
                WithId = model.Id
            };

            await connection.ExecuteAsync(DiarySqlQueries.QuerySaveDiary, diary, tran);

            tran.Commit();
            return new TemplateApi<DocumentTypeDTO>(null, null, "Cập nhật thành công!", true, 0, 0, 0, 0);
        }
        catch (Exception ex)
        {
            tran.Rollback();
            return new TemplateApi<DocumentTypeDTO>(null, null, "Có lỗi khi cập nhật dữ liệu!", true, 0, 0, 0, 0);
        }
    }
}

