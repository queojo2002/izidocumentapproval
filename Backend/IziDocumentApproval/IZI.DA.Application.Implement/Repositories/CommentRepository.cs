using Dapper;
using IZI.DA.Application.Dto.DTOs;
using IZI.DA.Application.Dto.DTOs.Custom;
using IZI.DA.Application.Implement.Hubs;
using IZI.DA.Application.Interface.Interface.IRepositories;
using IZI.DA.Application.Interface.Interface.IServices;
using IZI.DA.Application.Queries.Queries;
using IZI.DA.Application.Utilities.Utils;
using IZI.DA.Domain.Core.Entities;
using Microsoft.AspNetCore.SignalR;
using Microsoft.Data.SqlClient;
using Microsoft.Extensions.Configuration;
using System.Data;

namespace IZI.DA.Application.Implement.Repositories;

public class CommentRepository : ICommentRepository
{
    private readonly IConfiguration _configuration;
    private readonly IAuditService _auditService;
    private readonly IHubContext<CommentHub> _commentHub;



    public CommentRepository(IConfiguration configuration, IAuditService auditService, IHubContext<CommentHub> commentHub)
    {
        _configuration = configuration;
        _auditService = auditService;
        _commentHub = commentHub;
    }

    public Task<bool> ExistsAsync(Guid id)
    {
        throw new NotImplementedException();
    }

    public Task<TemplateApi<CommentDTO>> GetAllAsync(int pageNumber, int pageSize)
    {
        throw new NotImplementedException();
    }

    public Task<TemplateApi<CommentDTO>> GetAllAvailable(int pageNumber, int pageSize)
    {
        throw new NotImplementedException();
    }

    public Task<TemplateApi<CommentDTO>> GetByIdAsync(Guid id)
    {
        throw new NotImplementedException();
    }

    public async Task<TemplateApi<CommentItemDTO>> GetByItemIdAsync(Guid itemId, Guid currentUserId)
    {
        using IDbConnection connection = new SqlConnection(_configuration.GetConnectionString("DBConnection"));
        connection.Open();


        var result = await connection.QueryAsync<CommentItemDTO>(CommentSqlQueries.QueryGetByWorkId, new
        {
            ItemId = itemId,
            UserId = currentUserId
        });

        var list = result.ToList();

        var lookup = list.ToDictionary(x => x.Id, x => x);

        List<CommentItemDTO> roots = new();

        foreach (var c in list)
        {
            if (c.ParentId == null)
            {
                roots.Add(c);
            }
            else if (lookup.ContainsKey(c.ParentId.Value))
            {
                lookup[c.ParentId.Value].Replies.Add(c);
            }
        }

        return new Pagination().HandleGetAllRespond(0, 0, roots, roots.Count);
    }

    public async Task<TemplateApi<CommentDTO>> InsertAsync(CommentDTO model, Guid idUserCurrent, string fullName)
    {
        using IDbConnection connection = new SqlConnection(_configuration.GetConnectionString("DBConnection"));
        connection.Open();
        using var tran = connection.BeginTransaction();

        try
        {
            model.Id = Guid.NewGuid();
            model.UserId = idUserCurrent;
            model.CreatedAt = DateTime.Now;
            model.UpdatedAt = DateTime.Now;

            if (model.ParentId.HasValue)
            {
                var comment = await connection.QueryFirstOrDefaultAsync<CommentDTO>(CommentSqlQueries.QueryGetById, new { Id = model.ParentId }, tran);

                if (comment == null)
                {
                    throw new Exception("Không thể thực hiện thao tác thêm bình luận!");
                }
            }

            await connection.ExecuteAsync(CommentSqlQueries.QueryInsert, model, tran);

            var diary = new Diary()
            {
                Id = Guid.NewGuid(),
                Content = $"{fullName} đã thêm mới bảng Comment",
                UserId = idUserCurrent,
                UserName = fullName,
                DateCreate = DateTime.Now,
                Title = "Thêm mới CSDL",
                Operation = "Create",
                Table = "Comment",
                IsSuccess = true,
                WithId = model.Id
            };

            await connection.ExecuteAsync(DiarySqlQueries.QuerySaveDiary, diary, tran);

            tran.Commit();

            CommentItemDTO item = new CommentItemDTO
            {
                Id = model.Id,
                ParentId = model.ParentId,
                ItemId = model.ItemId,
                AuthorId = idUserCurrent,
                Author = fullName,
                Content = model.Content,
                Likes = 0,
                IsLiked = false,
                CreatedAt = model.CreatedAt
            };

            if (model.ParentId.HasValue)
            {
                await _commentHub.Clients.Group(model.ItemId.ToString()).SendAsync("ReplyAdded", new
                {
                    WorkId = model.ItemId.ToString(),
                    Reply = item
                });
            }
            else
            {
                await _commentHub.Clients.Group(model.ItemId.ToString()).SendAsync("CommentAdded", new
                {
                    WorkId = model.ItemId,
                    Comment = item
                });
            }

            return new TemplateApi<CommentDTO>(null, null, "Thao tác thêm mới thành công !", true, 0, 0, 0, 0);
        }
        catch (Exception)
        {
            tran.Rollback();
            throw;
        }
    }

    public async Task<TemplateApi<CommentDTO>> UpdateAsync(CommentDTO model, Guid idUserCurrent, string fullName)
    {
        using IDbConnection connection = new SqlConnection(_configuration.GetConnectionString("DBConnection"));
        connection.Open();
        using var tran = connection.BeginTransaction();

        try
        {

            var comment = await connection.QueryFirstOrDefaultAsync<CommentDTO>(CommentSqlQueries.QueryGetById, new { Id = model.Id }, tran);

            if (comment == null)
            {
                throw new Exception("Dữ liệu không tồn tại trong hệ thống!");
            }
            else if (string.IsNullOrEmpty(comment.Content))
            {
                return new TemplateApi<CommentDTO>(null, null, "Vui lòng nhập nội dung", false, 0, 0, 0, 0);
            }
            else if (comment.UserId != idUserCurrent)
            {
                return new TemplateApi<CommentDTO>(null, null, "Bạn không có quyền thao tác ở comment này!", false, 0, 0, 0, 0);
            }

            comment.Content = model.Content;
            comment.UpdatedAt = DateTime.Now;

            await connection.ExecuteAsync(CommentSqlQueries.QueryUpdate, comment, tran);

            var diary = new Diary()
            {
                Id = Guid.NewGuid(),
                Content = $"{fullName} đã cập nhật bảng Comment",
                UserId = idUserCurrent,
                UserName = fullName,
                DateCreate = DateTime.Now,
                Title = "Cập nhật CSDL",
                Operation = "Update",
                Table = "Comment",
                IsSuccess = true,
                WithId = model.Id
            };

            await connection.ExecuteAsync(DiarySqlQueries.QuerySaveDiary, diary, tran);

            var item = await connection.QueryFirstOrDefaultAsync<CommentItemDTO>(CommentSqlQueries.QueryGetByCommentId, new { CommentId = model.Id, UserId = idUserCurrent }, tran);
            item.Content = comment.Content;
            item.UpdatedAt = comment.UpdatedAt;

            tran.Commit();

            await _commentHub.Clients.Group(item.ItemId.ToString()).SendAsync("CommentUpdated", new
            {
                WorkId = item.ItemId.ToString(),
                Comment = item
            });

            return new TemplateApi<CommentDTO>(null, null, "Thao tác cập nhật thành công!", true, 0, 0, 0, 0);
        }
        catch (Exception)
        {
            tran.Rollback();
            throw;
        }
    }

    public async Task<TemplateApi<CommentDTO>> RemoveListAsync(List<Guid> ids, Guid idUserCurrent, string fullName)
    {
        using IDbConnection connection = new SqlConnection(_configuration.GetConnectionString("DBConnection"));
        connection.Open();
        using var tran = connection.BeginTransaction();

        try
        {
            foreach (var id in ids)
            {
                var comment = await connection.QueryFirstOrDefaultAsync<CommentDTO>(CommentSqlQueries.QueryGetById, new { Id = id }, tran);

                if (comment == null) continue;

                if (comment.UserId != idUserCurrent)
                {
                    return new TemplateApi<CommentDTO>(null, null, "Bạn không có quyền thao tác ở comment này!", false, 0, 0, 0, 0);
                }

                comment.UpdatedAt = DateTime.Now;
                comment.IsDeleted = true;

                await connection.ExecuteAsync(CommentSqlQueries.QuerySoftDelete, comment, tran);

                await _commentHub.Clients.Group(comment.ItemId.ToString()).SendAsync("CommentDeleted", new
                {
                    WorkId = comment.ItemId.ToString(),
                    CommentId = comment.Id.ToString(),
                });

                var diary = new Diary()
                {
                    Id = Guid.NewGuid(),
                    Content = $"{fullName} đã xóa dữ liệu bảng Comment",
                    UserId = idUserCurrent,
                    UserName = fullName,
                    DateCreate = DateTime.Now,
                    Title = "Xóa dữ liệu CSDL",
                    Operation = "Delete",
                    Table = "Comment",
                    IsSuccess = true,
                    WithId = id
                };

                await connection.ExecuteAsync(DiarySqlQueries.QuerySaveDiary, diary, tran);
            }

            tran.Commit();

            return new TemplateApi<CommentDTO>(null, null, "Thao tác xóa thành công!", true, 0, 0, 0, 0);
        }
        catch (Exception)
        {
            tran.Rollback();
            throw;
        }
    }

    public async Task<TemplateApi<CommentDTO>> ToggleLikeAsync(Guid commentId, Guid userId, string fullName)
    {
        using IDbConnection connection = new SqlConnection(_configuration.GetConnectionString("DBConnection"));
        connection.Open();
        using var tran = connection.BeginTransaction();

        try
        {
            // Check comment tồn tại
            var comment = await connection.QueryFirstOrDefaultAsync<CommentDTO>(CommentSqlQueries.QueryGetById, new { Id = commentId }, tran);

            if (comment == null)
                return new TemplateApi<CommentDTO>(null, null, "Comment không tồn tại", false, 0, 0, 0, 0);

            var isLiked = await connection.ExecuteScalarAsync<int>(CommentLikeSqlQueries.QueryCheckUserLiked, new { CommentId = commentId, UserId = userId }, tran);

            bool likedNow = false;

            if (isLiked > 0)
            {
                await connection.ExecuteAsync(CommentLikeSqlQueries.QueryDeleteLike, new { CommentId = commentId, UserId = userId }, tran);

                likedNow = false;
            }
            else
            {
                var like = new CommentLikeDTO
                {
                    Id = Guid.NewGuid(),
                    CommentId = commentId,
                    UserId = userId,
                    CreatedAt = DateTime.Now
                };

                await connection.ExecuteAsync(CommentLikeSqlQueries.QueryInsert, like, tran);

                likedNow = true;
            }

            var likeCount = await connection.ExecuteScalarAsync<int>(CommentLikeSqlQueries.QueryCountLikes, new { CommentId = commentId }, tran);

            var diary = new Diary
            {
                Id = Guid.NewGuid(),
                Content = $"{fullName} {(likedNow ? "đã thích" : "đã bỏ thích")} comment {commentId}",
                UserName = fullName,
                UserId = userId,
                DateCreate = DateTime.Now,
                Title = likedNow ? "Like Comment" : "Unlike Comment",
                Operation = likedNow ? "Insert" : "Delete",
                Table = "CommentLike",
                IsSuccess = true,
                WithId = commentId
            };

            await connection.ExecuteAsync(DiarySqlQueries.QuerySaveDiary, diary, tran);

            tran.Commit();

            await _commentHub.Clients.Group(comment.ItemId.ToString()).SendAsync("CommentLiked", new { WorkId = comment.ItemId, commentId = comment.Id, likeCount });

            return new TemplateApi<CommentDTO>(null, null, "Thao tác thành công", true, 0, 0, 0, 0);
        }
        catch
        {
            tran.Rollback();
            throw;
        }
    }



}

