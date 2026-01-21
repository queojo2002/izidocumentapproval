using Dapper;
using IZI.DA.Application.Dto.DTOs;
using IZI.DA.Application.Interface.Interface.IRepositories;
using IZI.DA.Application.Interface.Interface.IServices;
using IZI.DA.Application.Queries.Queries;
using IZI.DA.Application.Utilities.Utils;
using IZI.DA.Domain.Core.Entities;
using Mapster;
using Microsoft.Data.SqlClient;
using Microsoft.Extensions.Configuration;
using System.Data;

namespace IZI.DA.Application.Implement.Repositories
{
    public class GeneralJournalTypeRepository : IGeneralJournalTypeRepository
    {
        #region ===[ Private Members ]=============================================================

        private readonly IConfiguration _configuration;
        private readonly IAuditService _auditService;

        #endregion

        #region ===[ Constructor ]=================================================================

        public GeneralJournalTypeRepository(IConfiguration configuration, IAuditService auditService)
        {
            this._configuration = configuration;
            _auditService = auditService;
        }

        #endregion
        public Task<bool> ExistsAsync(Guid id)
        {
            throw new NotImplementedException();
        }

        public async Task<TemplateApi<GeneralJournalTypeDTO>> GetAllAsync(int pageNumber, int pageSize)
        {
            using IDbConnection connection = new SqlConnection(_configuration.GetConnectionString("DBConnection"));
            connection.Open();

            var App = (await connection.QueryAsync<GeneralJournalType>(GeneralJournalTypeSqlQueries.GetAllGeneralJournalTypes))
                .ToList();

            return new Pagination().HandleGetAllRespond(pageNumber, pageSize,
                App.Select(u => u.Adapt<GeneralJournalTypeDTO>()),
                App.Count);
        }

        public Task<TemplateApi<GeneralJournalTypeDTO>> GetAllAvailable(int pageNumber, int pageSize)
        {
            throw new NotImplementedException();
        }

        public Task<TemplateApi<GeneralJournalTypeDTO>> GetByIdAsync(Guid id)
        {
            throw new NotImplementedException();
        }

        public async Task<TemplateApi<GeneralJournalTypeDTO>> InsertAsync(GeneralJournalTypeDTO model, Guid idUserCurrent, string fullName)
        {
            using IDbConnection connection = new SqlConnection(_configuration.GetConnectionString("DBConnection"));

            connection.Open();

            using var tran = connection.BeginTransaction();

            try
            {
                model.Id = Guid.NewGuid();
                await _auditService.SetAuditFields(model, idUserCurrent, true);
                await connection.ExecuteAsync(GeneralJournalTypeSqlQueries.QueryInsertGeneralJournalType, model, tran);

                var diary = new Diary()
                {
                    Id = Guid.NewGuid(),
                    Content = $"{fullName} đã thêm mới bảng GeneralJournalTypes",
                    UserId = idUserCurrent,
                    UserName = fullName,
                    DateCreate = DateTime.Now,
                    Title = "Thêm mới CSDL",
                    Operation = "Create",
                    Table = "GeneralJournalTypes",
                    IsSuccess = true,
                    WithId = model.Id
                };

                await connection.ExecuteAsync(DiarySqlQueries.QuerySaveDiary, diary, tran);

                tran.Commit();
                return new TemplateApi<GeneralJournalTypeDTO>(null, null, "Thêm mới thành công !", true, 0, 0, 0, 0);
            }
            catch (Exception)
            {
                // roll the transaction back
                tran.Rollback();
                throw;
            }
        }



        public async Task<TemplateApi<GeneralJournalTypeDTO>> RemoveListAsync(List<Guid> ids, Guid idUserCurrent, string fullName)
        {
            using IDbConnection connection = new SqlConnection(_configuration.GetConnectionString("DBConnection"));
            connection.Open();
            using var tran = connection.BeginTransaction();

            try
            {

                foreach (Guid id in ids)
                {
                    GeneralJournalType generalJournal = new GeneralJournalType()
                    {
                        Id = id
                    };

                    await _auditService.SetAuditFields(generalJournal, idUserCurrent, false);

                    await connection.ExecuteAsync(GeneralJournalTypeSqlQueries.QueryDeleteGeneralJournalType, generalJournal, tran);
                }



                var diaries = ids.Select(item => new Diary
                {
                    Id = Guid.NewGuid(),
                    Content = $"{fullName} đã xóa từ bảng GeneralJournalTypes",
                    UserId = idUserCurrent,
                    UserName = fullName,
                    DateCreate = DateTime.Now,
                    Title = "Xóa từ CSDL",
                    Operation = "Delete",
                    Table = "GeneralJournalTypes",
                    IsSuccess = true,
                    WithId = item
                }).ToList();

                await connection.ExecuteAsync(DiarySqlQueries.QuerySaveDiary, diaries, tran);




                tran.Commit();
                return new TemplateApi<GeneralJournalTypeDTO>(null, null, "Xóa thành công !", true, 0, 0, 0, 0);
            }
            catch (Exception)
            {
                // roll the transaction back
                tran.Rollback();
                throw;
            }
        }

        public async Task<TemplateApi<GeneralJournalTypeDTO>> UpdateAsync(GeneralJournalTypeDTO model, Guid idUserCurrent, string fullName)
        {
            using IDbConnection connection = new SqlConnection(_configuration.GetConnectionString("DBConnection"));
            connection.Open();
            using var tran = connection.BeginTransaction();

            try
            {
                await _auditService.SetAuditFields(model, idUserCurrent, false);
                await connection.ExecuteAsync(GeneralJournalTypeSqlQueries.QueryUpdateGeneralJournalType, model, tran);

                var diary = new Diary()
                {
                    Id = Guid.NewGuid(),
                    Content = $"{fullName} đã cập nhật bảng GeneralJournalTypes",
                    UserId = idUserCurrent,
                    UserName = fullName,
                    DateCreate = DateTime.Now,
                    Title = "Cập nhật CSDL",
                    Operation = "Update",
                    Table = "GeneralJournalTypes",
                    IsSuccess = true,
                    WithId = model.Id
                };
                await connection.ExecuteAsync(DiarySqlQueries.QuerySaveDiary, diary, tran);

                tran.Commit();
                return new TemplateApi<GeneralJournalTypeDTO>(null, null, "Cập nhật thành công!", true, 0, 0, 0, 0);
            }
            catch (Exception)
            {
                tran.Rollback();
                throw;
            }
        }
    }
}
