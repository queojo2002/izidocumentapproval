using Dapper;
using IZI.DA.Application.Dto.DTOs;
using IZI.DA.Application.Dto.DTOs.Custom;
using IZI.DA.Application.Interface.Interface.IRepositories;
using IZI.DA.Application.Interface.Interface.IServices;
using IZI.DA.Application.Queries.Queries;
using IZI.DA.Application.Utilities.Utils;
using IZI.DA.Domain.Core.Entities;
using IZI.DA.Domain.Kernel.Utils;
using Mapster;
using Microsoft.Data.SqlClient;
using Microsoft.Extensions.Configuration;
using System.Data;

namespace IZI.DA.Application.Implement.Repositories;

public class DocumentTemplateDataRepository : IDocumentTemplateDataRepository
{
    private readonly IConfiguration _configuration;
    private readonly IAuditService _auditService;

    public DocumentTemplateDataRepository(IConfiguration configuration, IAuditService auditService)
    {
        _configuration = configuration;
        _auditService = auditService;
    }

    public Task<bool> ExistsAsync(Guid id)
    {
        throw new NotImplementedException();
    }

    public async Task<TemplateApi<DocumentTemplateDataDTO>> GetAllAsync(int pageNumber, int pageSize)
    {
        using IDbConnection connection = new SqlConnection(_configuration.GetConnectionString("DBConnection"));
        connection.Open();

        var datas = (await connection.QueryAsync<DocumentTemplateDataDTO>(DocumentTemplateDataQueries.QueryGetAll)).ToList();

        foreach (var item in datas)
        {
            var attachmentFile = (await connection.QueryFirstOrDefaultAsync<AttachmentFileDTO>(AttachmentFileSqlQueries.QueryGetById, new { Id = item.IdAttachmentFile }));
            if (attachmentFile != null)
            {
                item.AttachmentFile = attachmentFile;

                string ext = Path.GetExtension(item.AttachmentFile.FileName ?? "");

                string type = HelperUtilities.GetDocumentTypeFromExtension(ext);

                item.Type = type;
            }
        }

        return new Pagination().HandleGetAllRespond(pageNumber, pageSize, datas.Select(u => u.Adapt<DocumentTemplateDataDTO>()), datas.Count);
    }

    public Task<TemplateApi<DocumentTemplateDataDTO>> GetAllAvailable(int pageNumber, int pageSize)
    {
        throw new NotImplementedException();
    }

    public async Task<TemplateApi<DocumentTemplateDataDTO>> GetByIdAsync(Guid id)
    {
        using IDbConnection connection = new SqlConnection(_configuration.GetConnectionString("DBConnection"));
        connection.Open();

        var data = await connection.QueryFirstOrDefaultAsync<DocumentTemplateDataDTO>(DocumentTemplateDataQueries.QueryGetById, new { Id = id });

        if (data != null)
        {
            var attachmentFile = (await connection.QueryFirstOrDefaultAsync<AttachmentFileDTO>(AttachmentFileSqlQueries.QueryGetById, new { Id = data.IdAttachmentFile }));
            if (attachmentFile != null) data.AttachmentFile = attachmentFile;
        }

        return new Pagination().HandleGetByIdRespond(data.Adapt<DocumentTemplateDataDTO>());
    }

    public async Task<TemplateApi<DocumentStorageStatisticsDTO>> GetDocumentStorageStatistics(string folderPath)
    {
        using IDbConnection connection = new SqlConnection(_configuration.GetConnectionString("DBConnection"));
        connection.Open();

        var datas = (await connection.QueryAsync<DocumentTemplateDataDTO>(DocumentTemplateDataQueries.QueryGetAll)).ToList();

        var types = GetDefaultTypes();

        // Lấy thông tin ổ đĩa
        var drive = new DriveInfo(Path.GetPathRoot(folderPath ?? "")!);
        long totalDriveSizeBytes = drive.TotalSize;
        long freeDriveSizeBytes = drive.AvailableFreeSpace;

        double totalDriveSizeGB = HelperUtilities.BytesToGB(totalDriveSizeBytes);
        double freeDriveSizeGB = HelperUtilities.BytesToGB(freeDriveSizeBytes);

        foreach (var item in datas)
        {
            var attachmentFile = (await connection.QueryFirstOrDefaultAsync<AttachmentFileDTO>(AttachmentFileSqlQueries.QueryGetById, new { Id = item.IdAttachmentFile }));

            if (attachmentFile != null)
            {
                item.AttachmentFile = attachmentFile;

                string ext = Path.GetExtension(item.AttachmentFile.FileName ?? "");

                string type = HelperUtilities.GetDocumentTypeFromExtension(ext);

                var typeObj = types.First(x => x.Value == type);

                string filePath = Path.Combine(folderPath, item.AttachmentFile.FileUniqueName ?? "");

                if (File.Exists(filePath))
                {
                    long sizeBytes = new FileInfo(filePath).Length;

                    typeObj.TotalSize += HelperUtilities.BytesToGB(sizeBytes);

                    typeObj.TotalFiles += 1;
                }

            }
        }

        foreach (var t in types)
        {
            t.UsedPercentage = Math.Round((t.TotalSize / totalDriveSizeGB) * 100, 2);
        }

        var result = new DocumentStorageStatisticsDTO
        {
            TotalDriveSizeGB = totalDriveSizeGB,
            FreeDriveSizeGB = freeDriveSizeGB,
            Types = types
        };

        return new Pagination().HandleGetByIdRespond(result);
    }

    public async Task<TemplateApi<DocumentTemplateDataDTO>> InsertAsync(DocumentTemplateDataDTO model, Guid idUserCurrent, string fullName)
    {
        using IDbConnection connection = new SqlConnection(_configuration.GetConnectionString("DBConnection"));
        connection.Open();
        using var tran = connection.BeginTransaction();

        try
        {
            var roles = (await connection.QueryAsync<Role>(RoleSqlQueries.GetRoleByIdUser, new { IdUser = idUserCurrent }, tran)).ToList();

            if (!roles.Any(r => r.IsAdmin == true))
            {
                throw new Exception("Bạn không có quyền thêm mới tài liệu mẫu!");
            }

            if (model.AttachmentFileIds != null && model.AttachmentFileIds.Any())
            {
                foreach (var attachmentFileId in model.AttachmentFileIds)
                {
                    var findAttachment = await connection.QueryFirstOrDefaultAsync<AttachmentFile>(AttachmentFileSqlQueries.QueryGetById, new { Id = attachmentFileId }, tran);

                    if (findAttachment != null)
                    {

                        DocumentTemplateDataDTO templateDataDTO = new DocumentTemplateDataDTO()
                        {
                            Id = Guid.NewGuid(),
                            IdAttachmentFile = attachmentFileId,
                            Name = model.Name,
                            Description = model.Description ?? string.Empty,
                        };

                        await _auditService.SetAuditFields(templateDataDTO, idUserCurrent, true);

                        await connection.ExecuteAsync(DocumentTemplateDataQueries.QueryInsert, templateDataDTO, tran);
                    }
                }
            }

            var diary = new Diary()
            {
                Id = Guid.NewGuid(),
                Content = $"{fullName} đã thêm mới bảng DocumentTemplateData",
                UserId = idUserCurrent,
                UserName = fullName,
                DateCreate = DateTime.Now,
                Title = "Thêm mới CSDL",
                Operation = "Create",
                Table = "DocumentTemplateData",
                IsSuccess = true,
                WithId = model.Id
            };

            await connection.ExecuteAsync(DiarySqlQueries.QuerySaveDiary, diary, tran);

            tran.Commit();
            return new TemplateApi<DocumentTemplateDataDTO>(null, null, "Thêm mới thành công !", true, 0, 0, 0, 0);
        }
        catch (Exception ex)
        {
            tran.Rollback();
            return new TemplateApi<DocumentTemplateDataDTO>(null, null, ex.Message, false, 0, 0, 0, 0);
        }
    }

    public async Task<TemplateApi<DocumentTemplateDataDTO>> RemoveListAsync(List<Guid> ids, Guid idUserCurrent, string fullName)
    {
        using IDbConnection connection = new SqlConnection(_configuration.GetConnectionString("DBConnection"));
        connection.Open();
        using var tran = connection.BeginTransaction();

        try
        {
            foreach (var id in ids)
            {
                var data = await connection.QueryFirstOrDefaultAsync<DocumentTemplateData>(DocumentTemplateDataQueries.QueryGetById, new { Id = id });

                if (data != null)
                {
                    await connection.ExecuteAsync(AttachmentFileSqlQueries.QueryDelete, new { Id = data.IdAttachmentFile }, tran);
                }
            }

            await connection.ExecuteAsync(DocumentTemplateDataQueries.QueryDelete, new { Ids = ids }, tran);

            var diaries = ids.Select(id => new Diary
            {
                Id = Guid.NewGuid(),
                Content = $"{fullName} đã xóa từ bảng DocumentTemplateData",
                UserId = idUserCurrent,
                UserName = fullName,
                DateCreate = DateTime.Now,
                Title = "Xóa từ CSDL",
                Operation = "Delete",
                Table = "DocumentTemplateData",
                IsSuccess = true,
                WithId = id
            }).ToList();

            await connection.ExecuteAsync(DiarySqlQueries.QuerySaveDiary, diaries, tran);

            tran.Commit();
            return new TemplateApi<DocumentTemplateDataDTO>(null, null, "Xóa thành công!", true, 0, 0, 0, 0);
        }
        catch (Exception ex)
        {
            tran.Rollback();
            return new TemplateApi<DocumentTemplateDataDTO>(null, null, ex.Message, false, 0, 0, 0, 0);
        }
    }

    public async Task<TemplateApi<DocumentTemplateDataDTO>> RemoveListAsync(List<Guid> ids, string uploadedFilesFolder, Guid idUserCurrent, string fullName)
    {
        using IDbConnection connection = new SqlConnection(_configuration.GetConnectionString("DBConnection"));
        connection.Open();
        using var tran = connection.BeginTransaction();

        try
        {
            var roles = (await connection.QueryAsync<Role>(RoleSqlQueries.GetRoleByIdUser, new { IdUser = idUserCurrent }, tran)).ToList();

            if (!roles.Any(r => r.IsAdmin == true))
            {
                throw new Exception("Bạn không có quyền xóa tài liệu mẫu!");
            }

            foreach (var id in ids)
            {
                var data = await connection.QueryFirstOrDefaultAsync<DocumentTemplateData>(DocumentTemplateDataQueries.QueryGetById, new { Id = id }, transaction: tran);

                if (data == null) continue;

                var dataAttachmentFile = await connection.QueryFirstOrDefaultAsync<AttachmentFile>(AttachmentFileSqlQueries.QueryGetById, new { Id = data.IdAttachmentFile }, transaction: tran);

                if (dataAttachmentFile == null) continue;

                await connection.ExecuteAsync(AttachmentFileSqlQueries.QueryDelete, new { Id = dataAttachmentFile.Id }, tran);

                string filePath = Path.Combine(uploadedFilesFolder, dataAttachmentFile.FileUniqueName ?? string.Empty);

                if (File.Exists(filePath))
                {
                    File.Delete(filePath);
                }
            }

            await connection.ExecuteAsync(DocumentTemplateDataQueries.QueryDelete, new { Ids = ids }, tran);

            var diaries = ids.Select(id => new Diary
            {
                Id = Guid.NewGuid(),
                Content = $"{fullName} đã xóa từ bảng DocumentTemplateData",
                UserId = idUserCurrent,
                UserName = fullName,
                DateCreate = DateTime.Now,
                Title = "Xóa từ CSDL",
                Operation = "Delete",
                Table = "DocumentTemplateData",
                IsSuccess = true,
                WithId = id
            }).ToList();

            await connection.ExecuteAsync(DiarySqlQueries.QuerySaveDiary, diaries, tran);

            tran.Commit();
            return new TemplateApi<DocumentTemplateDataDTO>(null, null, "Xóa thành công!", true, 0, 0, 0, 0);
        }
        catch (Exception ex)
        {
            tran.Rollback();
            return new TemplateApi<DocumentTemplateDataDTO>(null, null, ex.Message, false, 0, 0, 0, 0);
        }
    }

    public async Task<TemplateApi<DocumentTemplateDataDTO>> UpdateAsync(DocumentTemplateDataDTO model, Guid idUserCurrent, string fullName)
    {
        using IDbConnection connection = new SqlConnection(_configuration.GetConnectionString("DBConnection"));
        connection.Open();
        using var tran = connection.BeginTransaction();

        try
        {
            var roles = (await connection.QueryAsync<Role>(RoleSqlQueries.GetRoleByIdUser, new { IdUser = idUserCurrent }, tran)).ToList();

            if (!roles.Any(r => r.IsAdmin == true))
            {
                throw new Exception("Bạn không có quyền chỉnh sửa tài liệu mẫu!");
            }

            var data = await connection.QueryFirstOrDefaultAsync<DocumentTemplateData>(DocumentTemplateDataQueries.QueryGetById, new { Id = model.Id }, transaction: tran);

            if (data == null)
            {
                throw new Exception($"Tài liệu mẫu không tồn tại!");
            }

            if (model.AttachmentFileIds != null && model.AttachmentFileIds.Any())
            {
                foreach (var attachmentFileId in model.AttachmentFileIds)
                {
                    var findAttachment = await connection.QueryFirstOrDefaultAsync<AttachmentFile>(AttachmentFileSqlQueries.QueryGetById, new { Id = attachmentFileId }, tran);

                    if (findAttachment == null)
                    {
                        return new TemplateApi<DocumentTemplateDataDTO>(null, null, "Tài liệu mẫu không hợp lệ!", false, 0, 0, 0, 0);
                    }
                    else
                    {
                        model.IdAttachmentFile = attachmentFileId;
                        break;
                    }
                }
            }

            await connection.ExecuteAsync(DocumentTemplateDataQueries.QueryUpdate, model, tran);

            var diary = new Diary()
            {
                Id = Guid.NewGuid(),
                Content = $"{fullName} đã cập nhật bảng DocumentTemplateData",
                UserId = idUserCurrent,
                UserName = fullName,
                DateCreate = DateTime.Now,
                Title = "Cập nhật CSDL",
                Operation = "Update",
                Table = "DocumentTemplateData",
                IsSuccess = true,
                WithId = model.Id
            };

            await connection.ExecuteAsync(DiarySqlQueries.QuerySaveDiary, diary, tran);

            tran.Commit();

            return new TemplateApi<DocumentTemplateDataDTO>(null, null, "Cập nhật thành công !", true, 0, 0, 0, 0);
        }
        catch (Exception ex)
        {
            tran.Rollback();
            return new TemplateApi<DocumentTemplateDataDTO>(null, null, ex.Message, false, 0, 0, 0, 0);
        }
    }

    public static long GetDirectorySize(string folderPath)
    {
        return Directory.GetFiles(folderPath, "*.*", SearchOption.AllDirectories).Sum(file => new FileInfo(file).Length);
    }

    public static List<DocumentStorageTypeSummaryDTO> GetDefaultTypes()
    {
        return new List<DocumentStorageTypeSummaryDTO>
        {
            new() { Label="image", Value="image", Icon="mdi:image-outline", Color="rgba(22, 119, 255, 0.7)" },
            new() { Label="document", Value="document", Icon="mdi:file-document-outline", Color="rgba(255, 165, 0, 0.7)" },
            new() { Label="audio", Value="audio", Icon="mdi:music-note-outline", Color="rgba(70, 130, 180, 0.7)" },
            new() { Label="video", Value="video", Icon="mdi:video-outline", Color="rgba(255, 99, 71, 0.7)" },
            new() { Label="archive", Value="archive", Icon="mdi:archive-outline", Color="#12b76a" },
            new() { Label="other", Value="other", Icon="mdi:file-outline", Color="rgba(107, 114, 128, 0.7)" }
        };
    }



}

