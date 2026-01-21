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
    public class FieldOptionRepository : IFieldOptionRepository
    {
        #region ===[ Private Members ]=============================================================

        private readonly IConfiguration _configuration;

        #endregion

        #region ===[ Constructor ]=================================================================

        public FieldOptionRepository(IConfiguration configuration)
        {
            _configuration = configuration;
        }

        #endregion
        public Task<bool> ExistsAsync(Guid id)
        {
            throw new NotImplementedException();
        }

        public async Task<TemplateApi<FieldOptionDTO>> GetAllAsync(int pageNumber, int pageSize)
        {
            using IDbConnection connection = new SqlConnection(_configuration.GetConnectionString("DBConnection"));
            connection.Open();

            var datas = (await connection.QueryAsync<FieldOption>(FieldOptionQueries.QueryGetListAll)).ToList();

            return new Pagination().HandleGetAllRespond(pageNumber, pageSize, datas.Select(u => u.Adapt<FieldOptionDTO>()), datas.Count);
        }

        public Task<TemplateApi<FieldOptionDTO>> GetAllAvailable(int pageNumber, int pageSize)
        {
            throw new NotImplementedException();
        }

        public async Task<TemplateApi<FieldOptionDTO>> GetByIdAsync(Guid id)
        {
            using IDbConnection connection = new SqlConnection(_configuration.GetConnectionString("DBConnection"));
            connection.Open();

            var unit = await connection.QueryFirstOrDefaultAsync<FieldOption>(
                FieldOptionQueries.QueryGetByIdFieldOption, new { Id = id });

            return new Pagination().HandleGetByIdRespond(unit.Adapt<FieldOptionDTO>());
        }

        public async Task<TemplateApi<List<FieldOptionDTO>>> GetByIdField(Guid idField)
        {
            using IDbConnection connection = new SqlConnection(_configuration.GetConnectionString("DBConnection"));
            connection.Open();

            var unit = await connection.QueryAsync<FieldOption>(
                FieldOptionQueries.QueryGetFieldOptionsByFieldId, new { FieldId = idField });

            var dtoList = unit.Select(o => o.Adapt<FieldOptionDTO>()).ToList();

            return new Pagination().HandleGetByIdRespond(dtoList);
        }

        public async Task<TemplateApi<FieldOptionDTO>> InsertAsync(FieldOptionDTO model, Guid idUserCurrent, string fullName)
        {
            using IDbConnection connection = new SqlConnection(_configuration.GetConnectionString("DBConnection"));
            connection.Open();
            using var tran = connection.BeginTransaction();

            try
            {
                await connection.ExecuteAsync(FieldOptionQueries.QueryInsertFieldOption, model, tran);

                var diary = new Diary()
                {
                    Id = Guid.NewGuid(),
                    Content = $"{fullName} đã thêm mới bảng FieldOption",
                    UserId = idUserCurrent,
                    UserName = fullName,
                    DateCreate = DateTime.Now,
                    Title = "Thêm mới CSDL",
                    Operation = "Create",
                    Table = "FieldOption",
                    IsSuccess = true,
                    WithId = model.Id
                };

                await connection.ExecuteAsync(DiarySqlQueries.QuerySaveDiary, diary, tran);

                tran.Commit();
                return new TemplateApi<FieldOptionDTO>(null, null, "Thêm mới thành công !", true, 0, 0, 0, 0);
            }
            catch (Exception)
            {
                // roll the transaction back
                tran.Rollback();
                throw;
            }
        }

        public Task<TemplateApi<FieldOptionDTO>> RemoveListAsync(List<Guid> ids, Guid idUserCurrent, string fullName)
        {
            throw new NotImplementedException();
        }

        public async Task<TemplateApi<FieldOptionDTO>> UpdateAsync(FieldOptionDTO model, Guid idUserCurrent, string fullName)
        {
            using IDbConnection connection = new SqlConnection(_configuration.GetConnectionString("DBConnection"));
            connection.Open();
            using var tran = connection.BeginTransaction();

            try
            {
                var field = model.Adapt<FieldOption>();
                await connection.ExecuteAsync(FieldOptionQueries.QueryUpdateFieldOption, field, tran);

                var diary = new Diary()
                {
                    Id = Guid.NewGuid(),
                    Content = $"{fullName} đã cập nhật bảng FieldOption",
                    UserId = idUserCurrent,
                    UserName = fullName,
                    DateCreate = DateTime.Now,
                    Title = "Cập nhật CSDL",
                    Operation = "Update",
                    Table = "FieldOption",
                    IsSuccess = true,
                    WithId = model.Id
                };

                await connection.ExecuteAsync(DiarySqlQueries.QuerySaveDiary, diary, tran);

                tran.Commit();

                return new TemplateApi<FieldOptionDTO>(null, null, "Cập nhật thành công !", true, 0, 0, 0, 0);
            }
            catch (Exception)
            {
                // roll the transaction back
                tran.Rollback();
                throw;
            }
        }
    }
}
