using Dapper;
using IZI.DA.Application.Dto.DTOs;
using IZI.DA.Application.Interface.Interface.IRepositories;
using IZI.DA.Application.Queries.Queries;
using IZI.DA.Application.Utilities.Utils;
using IZI.DA.Domain.Core.Entities;
using Mapster;
using Microsoft.Data.SqlClient;
using Microsoft.Extensions.Configuration;
using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace IZI.DA.Application.Implement.Repositories
{
    public class LinkDocumentRepository : ILinkDocumentRepository
    {
        private readonly IConfiguration _configuration;
        public LinkDocumentRepository(IConfiguration configuration) { _configuration = configuration; }

        public async Task<TemplateApi<LinkDocumentDTO>> GetAllAsync(int pageNumber, int pageSize, string? searchTerm)
        {
            using IDbConnection connection = new SqlConnection(_configuration.GetConnectionString("DBConnection"));

            var categories = (await connection.QueryAsync<LinkDocument>(LinkDocumentSqlQueries.QueryGetAllLinkDocument, new { searchTerm })).ToList();

            return new Pagination().HandleGetAllRespond(pageNumber, pageSize, categories.Select(c => c.Adapt<LinkDocumentDTO>()), categories.Count);
        }

        public Task<bool> ExistsAsync(Guid id)
        {
            throw new NotImplementedException();
        }
        public Task<TemplateApi<LinkDocumentDTO>> GetAllAvailable(int pageNumber, int pageSize)
        {
            throw new NotImplementedException();
        }

        public async Task<TemplateApi<LinkDocumentDTO>> GetAllAsync(int pageNumber, int pageSize)
        {
            using IDbConnection connection = new SqlConnection(_configuration.GetConnectionString("DBConnection"));
            connection.Open();

            // Nếu cần lấy tất cả không phân trang, có thể dùng lại QueryGetAllCategories với searchTerm = null
            var categories = (await connection.QueryAsync<LinkDocument>(
                LinkDocumentSqlQueries.QueryGetAllLinkDocument, new { searchTerm = (string?)null })).ToList();

            return new Pagination().HandleGetAllRespond(pageNumber, pageSize,
                categories.Select(u => u.Adapt<LinkDocumentDTO>()),
                categories.Count);
        }

        public async Task<TemplateApi<LinkDocumentDTO>> GetByIdAsync(Guid id)
        {
            using IDbConnection connection = new SqlConnection(_configuration.GetConnectionString("DBConnection"));
            var LinkDocument = await connection.QueryFirstOrDefaultAsync<LinkDocument>(
                LinkDocumentSqlQueries.QueryGetLinkDocumentByIdDocument, new { Id = id });
            return new Pagination().HandleGetByIdRespond(LinkDocument.Adapt<LinkDocumentDTO>());
        }

       
        public async Task<TemplateApi<LinkDocumentDTO>> InsertAsync(LinkDocumentDTO model, Guid idUserCurrent, string fullName)
        {
            using IDbConnection connection = new SqlConnection(_configuration.GetConnectionString("DBConnection"));
            connection.Open();
            using var tran = connection.BeginTransaction();

            try
            {
                await connection.ExecuteAsync(LinkDocumentSqlQueries.QueryInsertLinkDocument, model, tran);

                // Nhật ký thao tác (nếu cần)
                var diary = new Diary()
                {
                    Id = Guid.NewGuid(),
                    Content = $"{fullName} đã thêm mới bảng LinkDocument",
                    UserId = idUserCurrent,
                    UserName = fullName,
                    DateCreate = DateTime.Now,
                    Title = "Thêm mới CSDL",
                    Operation = "Create",
                    Table = "LinkDocument",
                    IsSuccess = true,
                    WithId = model.Id
                };
                await connection.ExecuteAsync(DiarySqlQueries.QuerySaveDiary, diary, tran);

                tran.Commit();
                return new TemplateApi<LinkDocumentDTO>(null, null, "Thêm mới thành công!", true, 0, 0, 0, 0);
            }
            catch (Exception)
            {
                tran.Rollback();
                throw;
            }
        }

        public async Task<TemplateApi<LinkDocumentDTO>> UpdateAsync(LinkDocumentDTO model, Guid idUserCurrent, string fullName)
        {
            using IDbConnection connection = new SqlConnection(_configuration.GetConnectionString("DBConnection"));
            connection.Open();
            using var tran = connection.BeginTransaction();

            try
            {
                await connection.ExecuteAsync(LinkDocumentSqlQueries.QueryUpdateLinkDocument, model, tran);

                var diary = new Diary()
                {
                    Id = Guid.NewGuid(),
                    Content = $"{fullName} đã cập nhật bảng LinkDocument",
                    UserId = idUserCurrent,
                    UserName = fullName,
                    DateCreate = DateTime.Now,
                    Title = "Cập nhật CSDL",
                    Operation = "Update",
                    Table = "LinkDocument",
                    IsSuccess = true,
                    WithId = model.Id
                };
                await connection.ExecuteAsync(DiarySqlQueries.QuerySaveDiary, diary, tran);

                tran.Commit();
                return new TemplateApi<LinkDocumentDTO>(null, null, "Cập nhật thành công!", true, 0, 0, 0, 0);
            }
            catch (Exception)
            {
                tran.Rollback();
                throw;
            }
        }

        public async Task<TemplateApi<LinkDocumentDTO>> RemoveListAsync(List<Guid> ids, Guid idUserCurrent, string fullName)
        {
            using IDbConnection connection = new SqlConnection(_configuration.GetConnectionString("DBConnection"));
            connection.Open();
            using var tran = connection.BeginTransaction();

            try
            {
                await connection.ExecuteAsync(LinkDocumentSqlQueries.QueryDeleteLinkDocument, new { Ids = ids }, tran);

                var diaries = ids.Select(id => new Diary
                {
                    Id = Guid.NewGuid(),
                    Content = $"{fullName} đã xóa từ bảng LinkDocument",
                    UserId = idUserCurrent,
                    UserName = fullName,
                    DateCreate = DateTime.Now,
                    Title = "Xóa từ CSDL",
                    Operation = "Delete",
                    Table = "LinkDocument",
                    IsSuccess = true,
                    WithId = id
                }).ToList();

                await connection.ExecuteAsync(DiarySqlQueries.QuerySaveDiary, diaries, tran);

                tran.Commit();
                return new TemplateApi<LinkDocumentDTO>(null, null, "Xóa thành công!", true, 0, 0, 0, 0);
            }
            catch (Exception)
            {
                tran.Rollback();
                throw;
            }
        }

        public async Task<TemplateApi<LinkDocumentDTO>> GetListLinkDocumentByIdDocumentAsync(int pageNumber, int pageSize, Guid idDocument)
        {
            using IDbConnection connection = new SqlConnection(_configuration.GetConnectionString("DBConnection"));
            connection.Open();

            // Nếu cần lấy tất cả không phân trang, có thể dùng lại QueryGetAllCategories với searchTerm = null
            var categories = (await connection.QueryAsync<LinkDocument>(
                LinkDocumentSqlQueries.QueryGetLinkDocumentByIdDocument, new { DocumentId = idDocument})).ToList();

            return new Pagination().HandleGetAllRespond(pageNumber, pageSize,
                categories.Select(u => u.Adapt<LinkDocumentDTO>()),
                categories.Count);
        }
    }
}
