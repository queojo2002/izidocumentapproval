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
    public class FormulaRepository : IFormulaRepository
    {
        #region ===[ Private Members ]=============================================================

        private readonly IConfiguration _configuration;

        #endregion

        #region ===[ Constructor ]=================================================================

        public FormulaRepository(IConfiguration configuration)
        {
            this._configuration = configuration;
        }

        #endregion
        public Task<bool> ExistsAsync(Guid id)
        {
            throw new NotImplementedException();
        }

        public async Task<TemplateApi<FormulaDTO>> GetAllAsync(int pageNumber, int pageSize)
        {
            using IDbConnection connection = new SqlConnection(_configuration.GetConnectionString("DBConnection"));
            connection.Open();

            var datas = (await connection.QueryAsync<Formula>(FormulaSqlQueries.GetAllFormulas)).ToList();

            return new Pagination().HandleGetAllRespond(pageNumber, pageSize, datas.Select(u => u.Adapt<FormulaDTO>()), datas.Count);
        }

        public Task<TemplateApi<FormulaDTO>> GetAllAvailable(int pageNumber, int pageSize)
        {
            throw new NotImplementedException();
        }

        public Task<TemplateApi<FormulaDTO>> GetByIdAsync(Guid id)
        {
            throw new NotImplementedException();
        }

        public async Task<TemplateApi<FormulaDTO>> InsertAsync(FormulaDTO model, Guid idUserCurrent, string fullName)
        {
            using IDbConnection connection = new SqlConnection(_configuration.GetConnectionString("DBConnection"));

            connection.Open();

            using var tran = connection.BeginTransaction();

            try
            {
                model.Id = Guid.NewGuid();
                model.IsDeleted = false;
                await connection.ExecuteAsync(FormulaSqlQueries.QueryInsertFormula, model, tran);

                var diary = new Diary()
                {
                    Id = Guid.NewGuid(),
                    Content = $"{fullName} đã thêm mới bảng Formulas",
                    UserId = idUserCurrent,
                    UserName = fullName,
                    DateCreate = DateTime.Now,
                    Title = "Thêm mới CSDL",
                    Operation = "Create",
                    Table = "Formulas",
                    IsSuccess = true,
                    WithId = model.Id
                };

                await connection.ExecuteAsync(DiarySqlQueries.QuerySaveDiary, diary, tran);

                tran.Commit();
                return new TemplateApi<FormulaDTO>(null, null, "Thêm mới thành công !", true, 0, 0, 0, 0);
            }
            catch (Exception)
            {
                // roll the transaction back
                tran.Rollback();
                throw;
            }
        }



        public async Task<TemplateApi<FormulaDTO>> RemoveListAsync(List<Guid> ids, Guid idUserCurrent, string fullName)
        {
            using IDbConnection connection = new SqlConnection(_configuration.GetConnectionString("DBConnection"));
            connection.Open();
            using var tran = connection.BeginTransaction();

            try
            {
                await connection.ExecuteAsync(FormulaSqlQueries.QueryDeleteFormula, new { Ids = ids }, tran);

                var diaries = ids.Select(item => new Diary
                {
                    Id = Guid.NewGuid(),
                    Content = $"{fullName} đã xóa từ bảng Formulas",
                    UserId = idUserCurrent,
                    UserName = fullName,
                    DateCreate = DateTime.Now,
                    Title = "Xóa từ CSDL",
                    Operation = "Delete",
                    Table = "Formulas",
                    IsSuccess = true,
                    WithId = item
                }).ToList();

                await connection.ExecuteAsync(DiarySqlQueries.QuerySaveDiary, diaries, tran);




                tran.Commit();
                return new TemplateApi<FormulaDTO>(null, null, "Xóa thành công !", true, 0, 0, 0, 0);
            }
            catch (Exception)
            {
                // roll the transaction back
                tran.Rollback();
                throw;
            }
        }

        public async Task<TemplateApi<FormulaDTO>> UpdateAsync(FormulaDTO model, Guid idUserCurrent, string fullName)
        {
            using IDbConnection connection = new SqlConnection(_configuration.GetConnectionString("DBConnection"));
            connection.Open();
            using var tran = connection.BeginTransaction();

            try
            {
                model.Modified = DateTime.Now;

                // Kiểm tra tồn tại
                //var exist = await connection.QueryFirstOrDefaultAsync(FormulaSqlQueries.QueryGetByIdFormula, new { Id = model.Id }, tran);
                //if (exist == null)
                //{
                //    tran.Rollback();
                //    return new TemplateApi<FormulaDTO>(null, null, "Không tìm thấy danh mục!", false, 0, 0, 0, 0);
                //}

                await connection.ExecuteAsync(FormulaSqlQueries.QueryUpdateFormula, model, tran);

                var diary = new Diary()
                {
                    Id = Guid.NewGuid(),
                    Content = $"{fullName} đã cập nhật bảng Formulas",
                    UserId = idUserCurrent,
                    UserName = fullName,
                    DateCreate = DateTime.Now,
                    Title = "Cập nhật CSDL",
                    Operation = "Update",
                    Table = "Formulas",
                    IsSuccess = true,
                    WithId = model.Id
                };
                await connection.ExecuteAsync(DiarySqlQueries.QuerySaveDiary, diary, tran);

                tran.Commit();
                return new TemplateApi<FormulaDTO>(null, null, "Cập nhật thành công!", true, 0, 0, 0, 0);
            }
            catch (Exception)
            {
                tran.Rollback();
                throw;
            }
        }
    }
}
