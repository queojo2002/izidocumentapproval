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
    public class PLMasterDataRepository : IPLMasterDataRepository
    {
        private readonly IConfiguration _configuration;
        private readonly IAuditService _auditService;

        public PLMasterDataRepository(IConfiguration configuration, IAuditService auditService)
        {
            this._configuration = configuration;
            _auditService = auditService;
        }
        public Task<bool> ExistsAsync(Guid id)
        {
            throw new NotImplementedException();
        }

        public async Task<TemplateApi<PLMasterDataDTO>> GetAllAsync(int pageNumber, int pageSize)
        {
            using IDbConnection connection = new SqlConnection(_configuration.GetConnectionString("DBConnection"));
            connection.Open();

            var App = (await connection.QueryAsync<PLMasterData>(PLMasterDataSqlQueries.GetAllPLMasterData))
                .ToList();

            return new Pagination().HandleGetAllRespond(pageNumber, pageSize,
                App.Select(u => u.Adapt<PLMasterDataDTO>()),
                App.Count);
        }

        public Task<TemplateApi<PLMasterDataDTO>> GetAllAvailable(int pageNumber, int pageSize)
        {
            throw new NotImplementedException();
        }

        public Task<TemplateApi<PLMasterDataDTO>> GetByIdAsync(Guid id)
        {
            throw new NotImplementedException();
        }

        public async Task<TemplateApi<PLMasterDataDTO>> InsertAsync(PLMasterDataDTO model, Guid idUserCurrent, string fullName)
        {
            using IDbConnection connection = new SqlConnection(_configuration.GetConnectionString("DBConnection"));

            connection.Open();

            using var tran = connection.BeginTransaction();

            try
            {
                model.Id = Guid.NewGuid();
                model.IsDeleted = false;
                await _auditService.SetAuditFields(model, idUserCurrent, true);
                await connection.ExecuteAsync(PLMasterDataSqlQueries.QueryInsertPLMasterData, model, tran);

                var diary = new Diary()
                {
                    Id = Guid.NewGuid(),
                    Content = $"{fullName} đã thêm mới bảng PLMasterDatas",
                    UserId = idUserCurrent,
                    UserName = fullName,
                    DateCreate = DateTime.Now,
                    Title = "Thêm mới CSDL",
                    Operation = "Create",
                    Table = "PLMasterDatas",
                    IsSuccess = true,
                    WithId = model.Id
                };

                await connection.ExecuteAsync(DiarySqlQueries.QuerySaveDiary, diary, tran);

                tran.Commit();
                return new TemplateApi<PLMasterDataDTO>(null, null, "Thêm mới thành công !", true, 0, 0, 0, 0);
            }
            catch (Exception)
            {
                // roll the transaction back
                tran.Rollback();
                throw;
            }
        }



        public async Task<TemplateApi<PLMasterDataDTO>> RemoveListAsync(List<Guid> ids, Guid idUserCurrent, string fullName)
        {
            using IDbConnection connection = new SqlConnection(_configuration.GetConnectionString("DBConnection"));
            connection.Open();
            using var tran = connection.BeginTransaction();

            try
            {
                await connection.ExecuteAsync(PLMasterDataSqlQueries.QueryDeletePLMasterData, new { Ids = ids }, tran);

                var diaries = ids.Select(item => new Diary
                {
                    Id = Guid.NewGuid(),
                    Content = $"{fullName} đã xóa từ bảng PLMasterDatas",
                    UserId = idUserCurrent,
                    UserName = fullName,
                    DateCreate = DateTime.Now,
                    Title = "Xóa từ CSDL",
                    Operation = "Delete",
                    Table = "PLMasterDatas",
                    IsSuccess = true,
                    WithId = item
                }).ToList();

                await connection.ExecuteAsync(DiarySqlQueries.QuerySaveDiary, diaries, tran);




                tran.Commit();
                return new TemplateApi<PLMasterDataDTO>(null, null, "Xóa thành công !", true, 0, 0, 0, 0);
            }
            catch (Exception)
            {
                // roll the transaction back
                tran.Rollback();
                throw;
            }
        }

        public async Task<TemplateApi<PLMasterDataDTO>> UpdateAsync(PLMasterDataDTO model, Guid idUserCurrent, string fullName)
        {
            using IDbConnection connection = new SqlConnection(_configuration.GetConnectionString("DBConnection"));
            connection.Open();
            using var tran = connection.BeginTransaction();

            try
            {
                await _auditService.SetAuditFields(model, idUserCurrent, false);
                await connection.ExecuteAsync(PLMasterDataSqlQueries.QueryUpdatePLMasterData, model, tran);

                var diary = new Diary()
                {
                    Id = Guid.NewGuid(),
                    Content = $"{fullName} đã cập nhật bảng PLMasterDatas",
                    UserId = idUserCurrent,
                    UserName = fullName,
                    DateCreate = DateTime.Now,
                    Title = "Cập nhật CSDL",
                    Operation = "Update",
                    Table = "PLMasterDatas",
                    IsSuccess = true,
                    WithId = model.Id
                };
                await connection.ExecuteAsync(DiarySqlQueries.QuerySaveDiary, diary, tran);

                tran.Commit();
                return new TemplateApi<PLMasterDataDTO>(null, null, "Cập nhật thành công!", true, 0, 0, 0, 0);
            }
            catch (Exception)
            {
                tran.Rollback();
                throw;
            }
        }
    }
}
