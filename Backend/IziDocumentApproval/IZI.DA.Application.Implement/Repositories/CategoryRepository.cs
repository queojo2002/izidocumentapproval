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
    public class CategoryRepository : ICategoryRepository
    {
        private readonly IConfiguration _configuration;
        public CategoryRepository(IConfiguration configuration) { _configuration = configuration; }

        public async Task<TemplateApi<CategoryDTO>> GetAllAsync(int pageNumber, int pageSize, string? searchTerm)
        {
            using IDbConnection connection = new SqlConnection(_configuration.GetConnectionString("DBConnection"));

            var categories = (await connection.QueryAsync<Category>(CategorySqlQueries.QueryGetAllCategory, new { searchTerm })).ToList();

            return new Pagination().HandleGetAllRespond(pageNumber, pageSize, categories.Select(c => c.Adapt<CategoryDTO>()), categories.Count);
        }

        public Task<bool> ExistsAsync(Guid id)
        {
            throw new NotImplementedException();
        }
        public Task<TemplateApi<CategoryDTO>> GetAllAvailable(int pageNumber, int pageSize)
        {
            throw new NotImplementedException();
        }

        public async Task<TemplateApi<CategoryDTO>> GetAllAsync(int pageNumber, int pageSize)
        {
            using IDbConnection connection = new SqlConnection(_configuration.GetConnectionString("DBConnection"));
            connection.Open();

            // Nếu cần lấy tất cả không phân trang, có thể dùng lại QueryGetAllCategories với searchTerm = null
            var categories = (await connection.QueryAsync<Category>(
                CategorySqlQueries.QueryGetAllCategory, new { searchTerm = (string?)null })).ToList();

            return new Pagination().HandleGetAllRespond(pageNumber, pageSize,
                categories.Select(u => u.Adapt<CategoryDTO>()),
                categories.Count);
        }

        public async Task<TemplateApi<CategoryDTO>> GetByIdAsync(Guid id)
        {
            using IDbConnection connection = new SqlConnection(_configuration.GetConnectionString("DBConnection"));
            var category = await connection.QueryFirstOrDefaultAsync<Category>(
                CategorySqlQueries.QueryGetCategoryById, new { Id = id });
            return new Pagination().HandleGetByIdRespond(category.Adapt<CategoryDTO>());
        }

        public async Task<TemplateApi<CategoryDTO>> ActiveListCategory(List<Guid> idsCategory, Guid idUserCurrent, string fullName)
        {
            using IDbConnection connection = new SqlConnection(_configuration.GetConnectionString("DBConnection"));
            connection.Open();
            using var tran = connection.BeginTransaction();
            try
            {

                await connection.ExecuteAsync(CategorySqlQueries.QueryActiveListCategory, new { Ids = idsCategory, UpdatedAt = DateTime.Now }, transaction: tran);

                var diaries = idsCategory.Select(id => new Diary
                {
                    Id = Guid.NewGuid(),
                    Content = $"{fullName} đã kích hoạt từ bảng Category",
                    UserId = idUserCurrent,
                    UserName = fullName,
                    DateCreate = DateTime.Now,
                    Title = "Xóa từ CSDL",
                    Operation = "Delete",
                    Table = $"App",
                    IsSuccess = true,
                    WithId = id
                }).ToList();

                await connection.ExecuteAsync(DiarySqlQueries.QuerySaveDiary, diaries, tran);

                tran.Commit();

                return new TemplateApi<CategoryDTO>(null, null, "Kích hoạt thành công !", true, 0, 0, 0, 0);
            }
            catch (Exception ex)
            {
                tran.Rollback();
                return new TemplateApi<CategoryDTO>(null, null, "Kích hoạt không thành công !" + ex.Message, false, 0, 0, 0, 0);
            }
        }

        public async Task<TemplateApi<CategoryDTO>> InsertAsync(CategoryDTO model, Guid idUserCurrent, string fullName)
        {
            using IDbConnection connection = new SqlConnection(_configuration.GetConnectionString("DBConnection"));
            connection.Open();
            using var tran = connection.BeginTransaction();

            try
            {
                model.Id = Guid.NewGuid();
                model.CreatedAt = DateTime.Now;
                model.UpdatedAt = DateTime.Now;
                model.CreatedBy = idUserCurrent;

                await connection.ExecuteAsync(CategorySqlQueries.QueryInsertCategory, model, tran);

                // Nhật ký thao tác (nếu cần)
                var diary = new Diary()
                {
                    Id = Guid.NewGuid(),
                    Content = $"{fullName} đã thêm mới bảng Category",
                    UserId = idUserCurrent,
                    UserName = fullName,
                    DateCreate = DateTime.Now,
                    Title = "Thêm mới CSDL",
                    Operation = "Create",
                    Table = "Category",
                    IsSuccess = true,
                    WithId = model.Id
                };
                await connection.ExecuteAsync(DiarySqlQueries.QuerySaveDiary, diary, tran);

                tran.Commit();
                return new TemplateApi<CategoryDTO>(null, null, "Thêm mới thành công!", true, 0, 0, 0, 0);
            }
            catch (Exception)
            {
                tran.Rollback();
                throw;
            }
        }

        public async Task<TemplateApi<CategoryDTO>> UpdateAsync(CategoryDTO model, Guid idUserCurrent, string fullName)
        {
            using IDbConnection connection = new SqlConnection(_configuration.GetConnectionString("DBConnection"));
            connection.Open();
            using var tran = connection.BeginTransaction();

            try
            {
                model.UpdatedAt = DateTime.Now;

                // Kiểm tra tồn tại
                var exist = await connection.QueryFirstOrDefaultAsync(CategorySqlQueries.QueryGetByIdCategory, new { Id = model.Id }, tran);
                if (exist == null)
                {
                    tran.Rollback();
                    return new TemplateApi<CategoryDTO>(null, null, "Không tìm thấy danh mục!", false, 0, 0, 0, 0);
                }

                await connection.ExecuteAsync(CategorySqlQueries.QueryUpdateCategory, model, tran);

                var diary = new Diary()
                {
                    Id = Guid.NewGuid(),
                    Content = $"{fullName} đã cập nhật bảng Category",
                    UserId = idUserCurrent,
                    UserName = fullName,
                    DateCreate = DateTime.Now,
                    Title = "Cập nhật CSDL",
                    Operation = "Update",
                    Table = "Category",
                    IsSuccess = true,
                    WithId = model.Id
                };
                await connection.ExecuteAsync(DiarySqlQueries.QuerySaveDiary, diary, tran);

                tran.Commit();
                return new TemplateApi<CategoryDTO>(null, null, "Cập nhật thành công!", true, 0, 0, 0, 0);
            }
            catch (Exception)
            {
                tran.Rollback();
                throw;
            }
        }

        public async Task<TemplateApi<CategoryDTO>> RemoveListAsync(List<Guid> ids, Guid idUserCurrent, string fullName)
        {
            using IDbConnection connection = new SqlConnection(_configuration.GetConnectionString("DBConnection"));
            connection.Open();
            using var tran = connection.BeginTransaction();

            try
            {
                await connection.ExecuteAsync(CategorySqlQueries.QueryDeleteCategory, new { Ids = ids }, tran);

                var diaries = ids.Select(id => new Diary
                {
                    Id = Guid.NewGuid(),
                    Content = $"{fullName} đã xóa từ bảng Category",
                    UserId = idUserCurrent,
                    UserName = fullName,
                    DateCreate = DateTime.Now,
                    Title = "Xóa từ CSDL",
                    Operation = "Delete",
                    Table = "Category",
                    IsSuccess = true,
                    WithId = id
                }).ToList();

                await connection.ExecuteAsync(DiarySqlQueries.QuerySaveDiary, diaries, tran);

                tran.Commit();
                return new TemplateApi<CategoryDTO>(null, null, "Xóa thành công!", true, 0, 0, 0, 0);
            }
            catch (Exception)
            {
                tran.Rollback();
                throw;
            }
        }
    }
}