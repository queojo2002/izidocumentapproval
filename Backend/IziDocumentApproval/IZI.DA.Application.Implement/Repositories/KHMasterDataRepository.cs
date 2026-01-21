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
    public class KHMasterDataRepository : IKHMasterDataRepository
    {
        private readonly IConfiguration _configuration;
        private readonly IAuditService _auditService;

        public KHMasterDataRepository(IConfiguration configuration, IAuditService auditService)
        {
            this._configuration = configuration;
            _auditService = auditService;
        }

        public Task<bool> ExistsAsync(Guid id)
        {
            throw new NotImplementedException();
        }

        public async Task<TemplateApi<KHMasterDataDTO>> GetAllAsync(int pageNumber, int pageSize)
        {
            using IDbConnection connection = new SqlConnection(_configuration.GetConnectionString("DBConnection"));
            connection.Open();

            var App = (await connection.QueryAsync<KHMasterData>(KHMasterDataSqlQueries.GetAllKhMasterData))
                .ToList();

            return new Pagination().HandleGetAllRespond(pageNumber, pageSize,
                App.Select(u => u.Adapt<KHMasterDataDTO>()),
                App.Count);
        }

        public Task<TemplateApi<KHMasterDataDTO>> GetAllAvailable(int pageNumber, int pageSize)
        {
            throw new NotImplementedException();
        }

        public Task<TemplateApi<KHMasterDataDTO>> GetByIdAsync(Guid id)
        {
            throw new NotImplementedException();
        }

        public async Task<TemplateApi<KHMasterDataDTO>> InsertAsync(KHMasterDataDTO model, Guid idUserCurrent, string fullName)
        {
            using IDbConnection connection = new SqlConnection(_configuration.GetConnectionString("DBConnection"));

            connection.Open();

            using var tran = connection.BeginTransaction();

            try
            {
                model.Id = Guid.NewGuid();
                model.IsDeleted = false;
                await _auditService.SetAuditFields(model, idUserCurrent, true);

                await connection.ExecuteAsync(KHMasterDataSqlQueries.QueryInsertKhMasterData, model, tran);

                var diary = new Diary()
                {
                    Id = Guid.NewGuid(),
                    Content = $"{fullName} đã thêm mới bảng KHMasterDatas",
                    UserId = idUserCurrent,
                    UserName = fullName,
                    DateCreate = DateTime.Now,
                    Title = "Thêm mới CSDL",
                    Operation = "Create",
                    Table = "KHMasterDatas",
                    IsSuccess = true,
                    WithId = model.Id
                };

                await connection.ExecuteAsync(DiarySqlQueries.QuerySaveDiary, diary, tran);

                tran.Commit();
                return new TemplateApi<KHMasterDataDTO>(null, null, "Thêm mới thành công !", true, 0, 0, 0, 0);
            }
            catch (Exception)
            {
                // roll the transaction back
                tran.Rollback();
                throw;
            }
        }



        public async Task<TemplateApi<KHMasterDataDTO>> RemoveListAsync(List<Guid> ids, Guid idUserCurrent, string fullName)
        {
            using IDbConnection connection = new SqlConnection(_configuration.GetConnectionString("DBConnection"));
            connection.Open();
            using var tran = connection.BeginTransaction();

            try
            {
                foreach (var khId in ids)
                {
                    var kh = await connection.QueryFirstOrDefaultAsync<KHMasterData>(KHMasterDataSqlQueries.QueryGetById, new { Id = khId }, tran);

                    if (kh == null)
                    {
                        tran.Rollback();
                        return new TemplateApi<KHMasterDataDTO>(null, null, "Dữ liệu không tồn tại!", false, 0, 0, 0, 0);
                    }

                    var existGeneralJournals = await connection.QueryFirstOrDefaultAsync(KHMasterDataSqlQueries.QueryCheckGeneralJournals, new { KhId = khId }, tran);
                    if (existGeneralJournals != null)
                    {
                        tran.Rollback();
                        return new TemplateApi<KHMasterDataDTO>(null, null, kh.Name + " này hiện đang được sử dụng ở Sổ nhật ký chung nên không thể xóa!", false, 0, 0, 0, 0);
                    }

                    var exist = await connection.QueryFirstOrDefaultAsync(KHMasterDataSqlQueries.QueryCheckGeneralJournalDetails, new { KhId = khId }, tran);
                    if (exist != null)
                    {
                        tran.Rollback();
                        return new TemplateApi<KHMasterDataDTO>(null, null, kh.Name + " này hiện đang được sử dụng ở Sổ nhật ký chung nên không thể xóa!", false, 0, 0, 0, 0);
                    }

                    var existBusinessPlan = await connection.QueryFirstOrDefaultAsync(KHMasterDataSqlQueries.QueryCheckBusinessPlanTemplateDetails, new { KhId = khId }, tran);
                    if (existBusinessPlan != null)
                    {
                        tran.Rollback();
                        return new TemplateApi<KHMasterDataDTO>(null, null, kh.Name + " này hiện đang được sử dụng ở Mẫu Kế Hoạch Kinh Doanh nên không thể xóa!", false, 0, 0, 0, 0);
                    }
                }

                await connection.ExecuteAsync(KHMasterDataSqlQueries.QueryHardDeleteKhMasterData, new { Ids = ids }, tran);

                var diaries = ids.Select(item => new Diary
                {
                    Id = Guid.NewGuid(),
                    Content = $"{fullName} đã xóa từ bảng KHMasterDatas",
                    UserId = idUserCurrent,
                    UserName = fullName,
                    DateCreate = DateTime.Now,
                    Title = "Xóa từ CSDL",
                    Operation = "Delete",
                    Table = "KHMasterDatas",
                    IsSuccess = true,
                    WithId = item
                }).ToList();

                await connection.ExecuteAsync(DiarySqlQueries.QuerySaveDiary, diaries, tran);




                tran.Commit();
                return new TemplateApi<KHMasterDataDTO>(null, null, "Xóa thành công !", true, 0, 0, 0, 0);
            }
            catch (Exception)
            {
                // roll the transaction back
                tran.Rollback();
                throw;
            }
        }

        public async Task<TemplateApi<KHMasterDataDTO>> UpdateAsync(KHMasterDataDTO model, Guid idUserCurrent, string fullName)
        {
            using IDbConnection connection = new SqlConnection(_configuration.GetConnectionString("DBConnection"));
            connection.Open();
            using var tran = connection.BeginTransaction();

            try
            {
                await _auditService.SetAuditFields(model, idUserCurrent, false);

                var existGeneralJournals = await connection.QueryFirstOrDefaultAsync(KHMasterDataSqlQueries.QueryCheckGeneralJournals, new { KhId = model.Id }, tran);
                var exist = await connection.QueryFirstOrDefaultAsync(KHMasterDataSqlQueries.QueryCheckGeneralJournalDetails, new { KhId = model.Id }, tran);
                var existBusinessPlan = await connection.QueryFirstOrDefaultAsync(KHMasterDataSqlQueries.QueryCheckBusinessPlanTemplateDetails, new { KhId = model.Id }, tran);

                if (existGeneralJournals != null || exist != null || existBusinessPlan != null)
                {
                    await connection.ExecuteAsync(KHMasterDataSqlQueries.QueryUpdateKhMasterDataCustom, model, tran);

                    var diary = new Diary()
                    {
                        Id = Guid.NewGuid(),
                        Content = $"{fullName} đã cập nhật bảng KHMasterDatas",
                        UserId = idUserCurrent,
                        UserName = fullName,
                        DateCreate = DateTime.Now,
                        Title = "Cập nhật CSDL",
                        Operation = "Update",
                        Table = "KHMasterDatas",
                        IsSuccess = true,
                        WithId = model.Id
                    };
                    await connection.ExecuteAsync(DiarySqlQueries.QuerySaveDiary, diary, tran);
                }
                else
                {
                    await connection.ExecuteAsync(KHMasterDataSqlQueries.QueryUpdateKhMasterData, model, tran);

                    var diary = new Diary()
                    {
                        Id = Guid.NewGuid(),
                        Content = $"{fullName} đã cập nhật bảng KHMasterDatas",
                        UserId = idUserCurrent,
                        UserName = fullName,
                        DateCreate = DateTime.Now,
                        Title = "Cập nhật CSDL",
                        Operation = "Update",
                        Table = "KHMasterDatas",
                        IsSuccess = true,
                        WithId = model.Id
                    };
                    await connection.ExecuteAsync(DiarySqlQueries.QuerySaveDiary, diary, tran);
                }


                tran.Commit();
                return new TemplateApi<KHMasterDataDTO>(null, null, "Cập nhật thành công!", true, 0, 0, 0, 0);
            }
            catch (Exception)
            {
                tran.Rollback();
                throw;
            }
        }
    }
}
