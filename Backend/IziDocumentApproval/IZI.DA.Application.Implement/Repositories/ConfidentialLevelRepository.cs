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

public class ConfidentialLevelRepository : IConfidentialLevelRepository
{
    private readonly IConfiguration _configuration;
    private readonly Channel<EmailMessage> _channel;
    private readonly IReferenceNumberService _referenceService;
    private readonly IAuditService _auditService;

    public ConfidentialLevelRepository(IConfiguration configuration, Channel<EmailMessage> channel, IReferenceNumberService referenceService, IAuditService auditService)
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

    public async Task<TemplateApi<ConfidentialLevelDTO>> GetAllAsync(int pageNumber, int pageSize)
    {
        using IDbConnection connection = new SqlConnection(_configuration.GetConnectionString("DBConnection"));
        connection.Open();

        var datas = (await connection.QueryAsync<ConfidentialLevel>(ConfidentialLevelSqlQueries.QueryGetAll)).ToList();

        return new Pagination().HandleGetAllRespond(pageNumber, pageSize, datas.Select(u => u.Adapt<ConfidentialLevelDTO>()), datas.Count);
    }

    public Task<TemplateApi<ConfidentialLevelDTO>> GetAllAvailable(int pageNumber, int pageSize)
    {
        throw new NotImplementedException();
    }

    public async Task<TemplateApi<ConfidentialLevelDTO>> GetByIdAsync(Guid id)
    {
        using IDbConnection connection = new SqlConnection(_configuration.GetConnectionString("DBConnection"));
        connection.Open();

        var data = await connection.QueryFirstOrDefaultAsync<ConfidentialLevel>(ConfidentialLevelSqlQueries.QueryGetById, new { Id = id });

        return new Pagination().HandleGetByIdRespond(data.Adapt<ConfidentialLevelDTO>());
    }

    public async Task<TemplateApi<ConfidentialLevelDTO>> InsertAsync(ConfidentialLevelDTO model, Guid idUserCurrent, string fullName)
    {
        using IDbConnection connection = new SqlConnection(_configuration.GetConnectionString("DBConnection"));
        connection.Open();
        using var tran = connection.BeginTransaction();

        try
        {
            model.Id = Guid.NewGuid();

            await _auditService.SetAuditFields(model, idUserCurrent, true);

            await connection.ExecuteAsync(ConfidentialLevelSqlQueries.QueryInsert, model, tran);

            var diary = new Diary()
            {
                Id = Guid.NewGuid(),
                Content = $"{fullName} đã thêm mới bảng ConfidentialLevel",
                UserId = idUserCurrent,
                UserName = fullName,
                DateCreate = DateTime.Now,
                Title = "Thêm mới CSDL",
                Operation = "Create",
                Table = "ConfidentialLevel",
                IsSuccess = true,
                WithId = model.Id
            };


            await connection.ExecuteAsync(DiarySqlQueries.QuerySaveDiary, diary, tran);

            tran.Commit();
            return new TemplateApi<ConfidentialLevelDTO>(null, null, "Thêm mới thành công!", true, 0, 0, 0, 0);
        }
        catch (Exception ex)
        {
            tran.Rollback();
            return new TemplateApi<ConfidentialLevelDTO>(null, null, "Có lỗi khi thêm mới dữ liệu!", false, 0, 0, 0, 0);
        }
    }

    public async Task<TemplateApi<ConfidentialLevelDTO>> RemoveListAsync(List<Guid> ids, Guid idUserCurrent, string fullName)
    {
        using IDbConnection connection = new SqlConnection(_configuration.GetConnectionString("DBConnection"));
        connection.Open();
        using var tran = connection.BeginTransaction();

        try
        {
            var isDeletable = (await connection.QueryAsync<int>(ConfidentialLevelSqlQueries.IsDeletableQuery, new { Ids = ids }, tran)).SingleOrDefault();
            if (isDeletable == 1)
            {
                if (ids.Count == 1)
                {
                    return new TemplateApi<ConfidentialLevelDTO>(null, null, "Không thể xóa mức độ mật này vì đã được áp dụng!", false, 0, 0, 0, 0);
                }
                return new TemplateApi<ConfidentialLevelDTO>(null, null, "Không thể xóa danh sách mức độ mật này vì đã được áp dụng!", false, 0, 0, 0, 0);
            }

            await connection.ExecuteAsync(ConfidentialLevelSqlQueries.QueryDeleteByIds, new { Ids = ids }, tran);

            var diaries = ids.Select(item => new Diary
            {
                Id = Guid.NewGuid(),
                Content = $"{fullName} đã xóa từ bảng ConfidentialLevel",
                UserId = idUserCurrent,
                UserName = fullName,
                DateCreate = DateTime.Now,
                Title = "Xóa từ CSDL",
                Operation = "Delete",
                Table = "ConfidentialLevel",
                IsSuccess = true,
                WithId = item
            }).ToList();

            await connection.ExecuteAsync(DiarySqlQueries.QuerySaveDiary, diaries, tran);

            tran.Commit();
            return new TemplateApi<ConfidentialLevelDTO>(null, null, "Xóa dữ liệu thành công !", true, 0, 0, 0, 0);
        }
        catch (Exception ex)
        {
            tran.Rollback();
            return new TemplateApi<ConfidentialLevelDTO>(null, null, "Có lỗi khi thêm mới đối tác!", true, 0, 0, 0, 0);
        }
    }

    public async Task<TemplateApi<ConfidentialLevelDTO>> UpdateAsync(ConfidentialLevelDTO model, Guid idUserCurrent, string fullName)
    {
        using IDbConnection connection = new SqlConnection(_configuration.GetConnectionString("DBConnection"));
        connection.Open();
        using var tran = connection.BeginTransaction();

        try
        {
            var oldData = await connection.QueryFirstOrDefaultAsync<ConfidentialLevelDTO>(ConfidentialLevelSqlQueries.QueryGetById, new { Id = model.Id }, tran);

            if (oldData == null)
            {
                throw new Exception("Không tìm thấy dữ liệu để cập nhật!");
            }

            await _auditService.SetAuditFields(model, idUserCurrent, false);

            await connection.ExecuteAsync(ConfidentialLevelSqlQueries.QueryUpdate, model, tran);

            var changes = _auditService.GetChanges(oldData, model);

            string contentDiary = changes.Any() ? $"{fullName} đã cập nhật dữ liệu Mức độ mật (Id: {model.Id}):\n- {string.Join("\n- ", changes)}" : $"{fullName} cập nhật dữ liệu Mức độ mật (Id: {model.Id}) nhưng không có thay đổi dữ liệu.";

            var diary = new Diary()
            {
                Id = Guid.NewGuid(),
                Content = contentDiary,
                UserId = idUserCurrent,
                UserName = fullName,
                DateCreate = DateTime.Now,
                Title = "Cập nhật CSDL",
                Operation = changes.Any() ? "Update" : "NoChange",
                Table = "ConfidentialLevel",
                IsSuccess = true,
                WithId = model.Id
            };

            await connection.ExecuteAsync(DiarySqlQueries.QuerySaveDiary, diary, tran);

            tran.Commit();
            return new TemplateApi<ConfidentialLevelDTO>(null, null, "Cập nhật thành công!", true, 0, 0, 0, 0);
        }
        catch (Exception ex)
        {
            tran.Rollback();
            return new TemplateApi<ConfidentialLevelDTO>(null, null, "Có lỗi khi cập nhật dữ liệu!", true, 0, 0, 0, 0);
        }
    }
}

