using Dapper;
using IZI.DA.Application.Dto.DTOs;
using IZI.DA.Application.Interface.Interface.IRepositories;
using IZI.DA.Application.Queries.Queries;
using IZI.DA.Application.Utilities.Utils;
using IZI.DA.Domain.Core.Entities;
using Mapster;
using Microsoft.Data.SqlClient;
using Microsoft.Extensions.Configuration;
using System.Data;

namespace IZI.DA.Application.Implement.Repositories
{
    public class CategoryItemRepository : ICategoryItemRepository
    {
        private readonly IConfiguration _configuration;
        public CategoryItemRepository(IConfiguration configuration)
        {
            _configuration = configuration;
        }

        public async Task<TemplateApi<CategoryItemDTO>> GetByCategoryIdAsync(Guid categoryId, int pageNumber, int pageSize)
        {
            using IDbConnection connection = new SqlConnection(_configuration.GetConnectionString("DBConnection"));
            var fields = (await connection.QueryAsync<CategoryItem>(
                CategoryItemSqlQueries.QueryGetByCategoryId, new { CategoryId = categoryId })).ToList();
            return new Pagination().HandleGetAllRespond(pageNumber, pageSize, fields.Select(f => f.Adapt<CategoryItemDTO>()), fields.Count);
        }

        public async Task<TemplateApi<CategoryItemDTO>> GetByIdAsync(Guid id)
        {
            using IDbConnection connection = new SqlConnection(_configuration.GetConnectionString("DBConnection"));
            var field = await connection.QueryFirstOrDefaultAsync<CategoryItem>(
                CategoryItemSqlQueries.QueryGetById, new { Id = id });
            return new Pagination().HandleGetByIdRespond(field.Adapt<CategoryItemDTO>());
        }

        public async Task<TemplateApi<CategoryItemDTO>> InsertAsync(CategoryItemDTO model, Guid idUserCurrent, string fullName)
        {
            using IDbConnection connection = new SqlConnection(_configuration.GetConnectionString("DBConnection"));
            connection.Open();
            using var tran = connection.BeginTransaction();

            try
            {
                model.Id = Guid.NewGuid();
                model.CreatedAt = DateTime.Now;
                model.UpdatedAt = DateTime.Now;

                await connection.ExecuteAsync(CategoryItemSqlQueries.QueryInsert, model, tran);

                var diary = new Diary()
                {
                    Id = Guid.NewGuid(),
                    Content = $"{fullName} đã thêm mới bảng CategoryItem",
                    UserId = idUserCurrent,
                    UserName = fullName,
                    DateCreate = DateTime.Now,
                    Title = "Thêm mới CSDL",
                    Operation = "Create",
                    Table = "CategoryItem",
                    IsSuccess = true,
                    WithId = model.Id
                };
                await connection.ExecuteAsync(DiarySqlQueries.QuerySaveDiary, diary, tran);

                tran.Commit();
                return new TemplateApi<CategoryItemDTO>(null, null, "Thêm mới thành công!", true, 0, 0, 0, 0);
            }
            catch (Exception)
            {
                tran.Rollback();
                throw;
            }
        }

        public async Task<TemplateApi<CategoryItemDTO>> UpdateAsync(CategoryItemDTO model, Guid idUserCurrent, string fullName)
        {
            using IDbConnection connection = new SqlConnection(_configuration.GetConnectionString("DBConnection"));
            connection.Open();
            using var tran = connection.BeginTransaction();

            try
            {
                model.UpdatedAt = DateTime.Now;

                var exist = await connection.ExecuteScalarAsync<int>(
                    "SELECT COUNT(1) FROM CategoryItem WHERE Id = @Id", new { model.Id }, tran);
                if (exist == 0)
                {
                    tran.Rollback();
                    return new TemplateApi<CategoryItemDTO>(null, null, "Không tìm thấy trường!", false, 0, 0, 0, 0);
                }

                await connection.ExecuteAsync(CategoryItemSqlQueries.QueryUpdate, model, tran);

                var diary = new Diary()
                {
                    Id = Guid.NewGuid(),
                    Content = $"{fullName} đã cập nhật bảng CategoryItem",
                    UserId = idUserCurrent,
                    UserName = fullName,
                    DateCreate = DateTime.Now,
                    Title = "Cập nhật CSDL",
                    Operation = "Update",
                    Table = "CategoryItem",
                    IsSuccess = true,
                    WithId = model.Id
                };
                await connection.ExecuteAsync(DiarySqlQueries.QuerySaveDiary, diary, tran);

                tran.Commit();
                return new TemplateApi<CategoryItemDTO>(null, null, "Cập nhật thành công!", true, 0, 0, 0, 0);
            }
            catch (Exception)
            {
                tran.Rollback();
                throw;
            }
        }

        public async Task<TemplateApi<CategoryItemDTO>> RemoveListAsync(List<Guid> ids, Guid idUserCurrent, string fullName)
        {
            using IDbConnection connection = new SqlConnection(_configuration.GetConnectionString("DBConnection"));
            connection.Open();
            using var tran = connection.BeginTransaction();

            try
            {
                await connection.ExecuteAsync(CategoryItemSqlQueries.QueryDelete, new { Ids = ids }, tran);

                var diaries = ids.Select(id => new Diary
                {
                    Id = Guid.NewGuid(),
                    Content = $"{fullName} đã xóa từ bảng CategoryItem",
                    UserId = idUserCurrent,
                    UserName = fullName,
                    DateCreate = DateTime.Now,
                    Title = "Xóa từ CSDL",
                    Operation = "Delete",
                    Table = "CategoryItem",
                    IsSuccess = true,
                    WithId = id
                }).ToList();

                await connection.ExecuteAsync(DiarySqlQueries.QuerySaveDiary, diaries, tran);

                tran.Commit();
                return new TemplateApi<CategoryItemDTO>(null, null, "Xóa thành công!", true, 0, 0, 0, 0);
            }
            catch (Exception)
            {
                tran.Rollback();
                throw;
            }
        }
        public async Task<TemplateApi<CategoryItemDTO>> RemoveListByAppAsync(List<Guid> ids, string appCode, Guid idUserCurrent, string fullName)
        {
            using IDbConnection connection = new SqlConnection(_configuration.GetConnectionString("DBConnection"));
            connection.Open();
            using var tran = connection.BeginTransaction();

            try
            {
                var columns = (await connection.QueryAsync<string>(@"SELECT COLUMN_NAME FROM INFORMATION_SCHEMA.COLUMNS WHERE TABLE_NAME = @AppCode AND COLUMN_NAME LIKE 'Id_%'", new { AppCode = appCode }, tran)).ToList();

                foreach (var col in columns)
                {
                    var count = await connection.ExecuteScalarAsync<int>($@"SELECT COUNT(1) FROM [{appCode}] WHERE {col} IN @Ids", new { Ids = ids }, tran);

                    if (count > 0)
                    {
                        return new TemplateApi<CategoryItemDTO>(null, null, $"Không thể xóa, dữ liệu đang được sử dụng trong ứng dụng !", false, 0, 0, 0, 0);
                    }
                }

                await connection.ExecuteAsync(CategoryItemSqlQueries.QueryDelete, new { Ids = ids }, tran);

                var diaries = ids.Select(id => new Diary
                {
                    Id = Guid.NewGuid(),
                    Content = $"{fullName} đã xóa từ bảng CategoryItem",
                    UserId = idUserCurrent,
                    UserName = fullName,
                    DateCreate = DateTime.Now,
                    Title = "Xóa từ CSDL",
                    Operation = "Delete",
                    Table = "CategoryItem",
                    IsSuccess = true,
                    WithId = id
                }).ToList();

                await connection.ExecuteAsync(DiarySqlQueries.QuerySaveDiary, diaries, tran);

                tran.Commit();
                return new TemplateApi<CategoryItemDTO>(null, null, "Xóa thành công!", true, 0, 0, 0, 0);
            }
            catch (Exception)
            {
                tran.Rollback();
                throw;
            }
        }
        public async Task<TemplateApi<CategoryItemDTO>> GetAllAsync(int pageNumber, int pageSize)
        {
            using IDbConnection connection = new SqlConnection(_configuration.GetConnectionString("DBConnection"));
            var fields = (await connection.QueryAsync<CategoryItem>(CategoryItemSqlQueries.QueryGetAll)).ToList();
            return new Pagination().HandleGetAllRespond(pageNumber, pageSize, fields.Select(f => f.Adapt<CategoryItemDTO>()), fields.Count);
        }

        public Task<TemplateApi<CategoryItemDTO>> GetAllAvailable(int pageNumber, int pageSize)
        {
            throw new NotImplementedException();
        }

        public Task<bool> ExistsAsync(Guid id)
        {
            throw new NotImplementedException();
        }
    }
}