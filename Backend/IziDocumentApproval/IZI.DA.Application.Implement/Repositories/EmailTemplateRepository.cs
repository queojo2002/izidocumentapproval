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

public class EmailTemplateRepository : IEmailTemplateRepository
{
    private readonly IConfiguration _configuration;
    private readonly Channel<EmailMessage> _channel;
    private readonly IReferenceNumberService _referenceService;
    private readonly IAuditService _auditService;

    public EmailTemplateRepository(IConfiguration configuration, Channel<EmailMessage> channel, IReferenceNumberService referenceService, IAuditService auditService)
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

    public async Task<TemplateApi<EmailTemplateDTO>> GetAllAsync(int pageNumber, int pageSize)
    {
        using IDbConnection connection = new SqlConnection(_configuration.GetConnectionString("DBConnection"));
        connection.Open();

        var datas = (await connection.QueryAsync<EmailTemplate>(EmailTemplateSqlQueries.QueryGetAll)).ToList();

        return new Pagination().HandleGetAllRespond(pageNumber, pageSize, datas.Select(u => u.Adapt<EmailTemplateDTO>()), datas.Count);
    }

    public async Task<TemplateApi<EmailTemplateDTO>> GetAllAvailable(int pageNumber, int pageSize)
    {
        using IDbConnection connection = new SqlConnection(_configuration.GetConnectionString("DBConnection"));
        connection.Open();

        var datas = (await connection.QueryAsync<EmailTemplate>(EmailTemplateSqlQueries.QueryGetAllAvailable)).ToList();

        return new Pagination().HandleGetAllRespond(pageNumber, pageSize, datas.Select(u => u.Adapt<EmailTemplateDTO>()), datas.Count);
    }

    public async Task<TemplateApi<EmailTemplateDTO>> GetByIdAsync(Guid id)
    {
        using IDbConnection connection = new SqlConnection(_configuration.GetConnectionString("DBConnection"));
        connection.Open();

        var data = await connection.QueryFirstOrDefaultAsync<EmailTemplate>(EmailTemplateSqlQueries.QueryGetById, new { Id = id });

        return new Pagination().HandleGetByIdRespond(data.Adapt<EmailTemplateDTO>());
    }

    public async Task<TemplateApi<EmailTemplateDTO>> GetByTemplateCodeAsync(string templateCode,
        string receiverName,
        string senderName,
        string itemCode,
        string itemTitle,
        string message,
        string linkToSystem,
        string appName,
        string? nextApprover = null)
    {
        using IDbConnection connection = new SqlConnection(_configuration.GetConnectionString("DBConnection"));
        connection.Open();

        var data = await connection.QueryFirstOrDefaultAsync<EmailTemplate>(EmailTemplateSqlQueries.QueryGetByTemplateCode, new { TemplateCode = templateCode });

        if (data != null && !string.IsNullOrEmpty(data.BodyHTML) && !string.IsNullOrEmpty(data.Subject))
        {
            data.BodyHTML = data.BodyHTML
               .Replace("{{ReceiverName}}", receiverName ?? string.Empty)
               .Replace("{{SenderName}}", senderName ?? string.Empty)
               .Replace("{{ItemCode}}", itemCode ?? string.Empty)
               .Replace("{{ItemTitle}}", itemTitle ?? string.Empty)
               .Replace("{{Message}}", message ?? string.Empty)
               .Replace("{{LinkToSystem}}", linkToSystem ?? string.Empty)
               .Replace("{{AppName}}", appName ?? string.Empty)
               .Replace("{{NextApprover}}", nextApprover ?? string.Empty);
        }

        if (data != null && !string.IsNullOrEmpty(data.Subject))
        {
            data.Subject = data.Subject
               .Replace("{{ReceiverName}}", receiverName ?? string.Empty)
               .Replace("{{SenderName}}", senderName ?? string.Empty)
               .Replace("{{ItemCode}}", itemCode ?? string.Empty)
               .Replace("{{ItemTitle}}", itemTitle ?? string.Empty)
               .Replace("{{Message}}", message ?? string.Empty)
               .Replace("{{LinkToSystem}}", linkToSystem ?? string.Empty)
               .Replace("{{AppName}}", appName ?? string.Empty)
               .Replace("{{NextApprover}}", nextApprover ?? string.Empty);
        }

        return new Pagination().HandleGetByIdRespond(data.Adapt<EmailTemplateDTO>());
    }

    public async Task<TemplateApi<EmailTemplateDTO>> InsertAsync(EmailTemplateDTO model, Guid idUserCurrent, string fullName)
    {
        using IDbConnection connection = new SqlConnection(_configuration.GetConnectionString("DBConnection"));
        connection.Open();
        using var tran = connection.BeginTransaction();

        try
        {
            model.Id = Guid.NewGuid();
            model.IsDeleted = false;
            model.IsHidden = false;

            await _auditService.SetAuditFields(model, idUserCurrent, true);

            await connection.ExecuteAsync(EmailTemplateSqlQueries.QueryInsert, model, tran);

            var diary = new Diary()
            {
                Id = Guid.NewGuid(),
                Content = $"{fullName} đã thêm mới bảng EmailTemplate",
                UserId = idUserCurrent,
                UserName = fullName,
                DateCreate = DateTime.Now,
                Title = "Thêm mới CSDL",
                Operation = "Create",
                Table = "EmailTemplate",
                IsSuccess = true,
                WithId = model.Id
            };

            await connection.ExecuteAsync(DiarySqlQueries.QuerySaveDiary, diary, tran);

            tran.Commit();

            return new TemplateApi<EmailTemplateDTO>(null, null, "Thêm mới thành công !", true, 0, 0, 0, 0);
        }
        catch (Exception ex)
        {
            tran.Rollback();
            return new TemplateApi<EmailTemplateDTO>(null, null, "Có lỗi khi thêm mới dữ liệu!", false, 0, 0, 0, 0);
        }
    }

    public Task<TemplateApi<EmailTemplateDTO>> RemoveListAsync(List<Guid> ids, Guid idUserCurrent, string fullName)
    {
        throw new NotImplementedException();
    }

    public async Task<TemplateApi<EmailTemplateDTO>> UpdateAsync(EmailTemplateDTO model, Guid idUserCurrent, string fullName)
    {
        using IDbConnection connection = new SqlConnection(_configuration.GetConnectionString("DBConnection"));
        connection.Open();
        using var tran = connection.BeginTransaction();

        try
        {
            var oldData = await connection.QueryFirstOrDefaultAsync<EmailTemplateDTO>(EmailTemplateSqlQueries.QueryGetById, new { Id = model.Id }, tran);

            if (oldData == null)
            {
                throw new Exception("Không tìm thấy dữ liệu để cập nhật!");
            }

            model.IsDeleted = false;
            model.IsHidden = false;
            model.TemplateName = oldData.TemplateName;
            model.TemplateCode = oldData.TemplateCode;
            model.TemplateDescription = oldData.TemplateDescription;

            await _auditService.SetAuditFields(model, idUserCurrent, false);

            await connection.ExecuteAsync(EmailTemplateSqlQueries.QueryUpdate, model, tran);

            var diary = new Diary()
            {
                Id = Guid.NewGuid(),
                Content = "Đã chỉnh sửa ở bảng EmailTemplates",
                UserId = idUserCurrent,
                UserName = fullName,
                DateCreate = DateTime.Now,
                Title = "Cập nhật CSDL",
                Operation = "Update",
                Table = "EmailTemplates",
                IsSuccess = true,
                WithId = model.Id
            };

            await connection.ExecuteAsync(DiarySqlQueries.QuerySaveDiary, diary, tran);

            tran.Commit();

            return new TemplateApi<EmailTemplateDTO>(null, null, "Cập nhật thành công!", true, 0, 0, 0, 0);
        }
        catch (Exception ex)
        {
            tran.Rollback();
            return new TemplateApi<EmailTemplateDTO>(null, null, "Có lỗi khi chỉnh sửa dữ liệu!", false, 0, 0, 0, 0);
        }
    }
}

