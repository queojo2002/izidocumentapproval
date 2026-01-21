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
    public class GeneralJournalsDraftMappingRepository : IGeneralJournalsDraftMappingRepository
    {
        #region ===[ Private Members ]=============================================================

        private readonly IConfiguration _configuration;

        #endregion

        #region ===[ Constructor ]=================================================================

        public GeneralJournalsDraftMappingRepository(IConfiguration configuration)
        {
            _configuration = configuration;
        }

        #endregion
        public Task<bool> ExistsAsync(Guid id)
        {
            throw new NotImplementedException();
        }

        public async Task<TemplateApi<GeneralJournalsDraftMappingDTO>> GetAllAsync(int pageNumber, int pageSize)
        {
            using IDbConnection connection = new SqlConnection(_configuration.GetConnectionString("DBConnection"));
            connection.Open();

            var field = (await connection.QueryAsync<GeneralJournalsDraftMapping>(GeneralJournalsDraftMappingQueries.QueryGetAll))
                .ToList();

            return new Pagination().HandleGetAllRespond(pageNumber, pageSize,
                field.Select(u => u.Adapt<GeneralJournalsDraftMappingDTO>()),
                field.Count);
        }

        public Task<TemplateApi<GeneralJournalsDraftMappingDTO>> GetAllAvailable(int pageNumber, int pageSize)
        {
            throw new NotImplementedException();
        }

        public async Task<TemplateApi<GeneralJournalsDraftMappingDTO>> GetByAppId(Guid appId)
        {
            using IDbConnection connection = new SqlConnection(_configuration.GetConnectionString("DBConnection"));
            var generalJournalsDraftMappingDTO = await connection.QueryAsync<GeneralJournalsDraftMapping>(
                GeneralJournalsDraftMappingQueries.QueryGetGeneralJournalsDraftMappingByAppId, new { AppId = appId });
            var mappedResult = generalJournalsDraftMappingDTO.Select(u => u.Adapt<GeneralJournalsDraftMappingDTO>()).ToList();
            return new Pagination().HandleGetAllRespond(0, 0,
                mappedResult.Select(u => u.Adapt<GeneralJournalsDraftMappingDTO>()),
                mappedResult.Count);
        }

        public Task<TemplateApi<GeneralJournalsDraftMappingDTO>> GetByIdAsync(Guid id)
        {
            throw new NotImplementedException();
        }

        public async Task<TemplateApi<GeneralJournalsDraftMappingDTO>> GetLinkMappingByGeneralJournalsDraft(Guid appDataLinkConfigId, Guid appFieldTargetId)
        {
            using IDbConnection connection = new SqlConnection(_configuration.GetConnectionString("DBConnection"));
            connection.Open();

            var data = await connection.QueryFirstOrDefaultAsync<GeneralJournalsDraftMapping>(GeneralJournalsDraftMappingQueries.QueryGetLinkMappingByGeneralJournalsDraft, new { AppDataLinkConfigId = appDataLinkConfigId, AppFieldTargetId = appFieldTargetId });

            return new Pagination().HandleGetByIdRespond(data.Adapt<GeneralJournalsDraftMappingDTO>());
        }

        public async Task<TemplateApi<GeneralJournalsDraftMappingDTO>> InsertAsync(GeneralJournalsDraftMappingDTO model, Guid idUserCurrent, string fullName)
        {
            using IDbConnection connection = new SqlConnection(_configuration.GetConnectionString("DBConnection"));
            connection.Open();
            using var tran = connection.BeginTransaction();

            try
            {
                await connection.ExecuteAsync(GeneralJournalsDraftMappingQueries.QueryInsert, model, tran);

                var diary = new Diary()
                {
                    Id = Guid.NewGuid(),
                    Content = $"{fullName} đã thêm mới bảng GeneralJournalsDraftMapping",
                    UserId = idUserCurrent,
                    UserName = fullName,
                    DateCreate = DateTime.Now,
                    Title = "Thêm mới CSDL",
                    Operation = "Create",
                    Table = "GeneralJournalsDraftMapping",
                    IsSuccess = true,
                    WithId = model.Id
                };

                await connection.ExecuteAsync(DiarySqlQueries.QuerySaveDiary, diary, tran);

                tran.Commit();
                return new TemplateApi<GeneralJournalsDraftMappingDTO>(null, null, "Thêm mới thành công !", true, 0, 0, 0, 0);
            }
            catch (Exception)
            {
                // roll the transaction back
                tran.Rollback();
                throw;
            }
        }

        public Task<TemplateApi<GeneralJournalsDraftMappingDTO>> RemoveListAsync(List<Guid> ids, Guid idUserCurrent, string fullName)
        {
            throw new NotImplementedException();
        }

        public async Task<TemplateApi<GeneralJournalsDraftMappingDTO>> UpdateAsync(GeneralJournalsDraftMappingDTO model, Guid idUserCurrent, string fullName)
        {
            using IDbConnection connection = new SqlConnection(_configuration.GetConnectionString("DBConnection"));
            connection.Open();
            using var tran = connection.BeginTransaction();

            try
            {
                // Kiểm tra tồn tại
                var exist = await connection.QueryFirstOrDefaultAsync(GeneralJournalsDraftMappingQueries.QueryGetByIdGeneralJournalsDraftMapping, new { Id = model.Id }, tran);
                if (exist == null)
                {
                    tran.Rollback();
                    return new TemplateApi<GeneralJournalsDraftMappingDTO>(null, null, "Không tìm thấy danh mục!", false, 0, 0, 0, 0);
                }

                await connection.ExecuteAsync(GeneralJournalsDraftMappingQueries.QueryUpdate, model, tran);

                var diary = new Diary()
                {
                    Id = Guid.NewGuid(),
                    Content = $"{fullName} đã cập nhật bảng GeneralJournalsDraftMapping",
                    UserId = idUserCurrent,
                    UserName = fullName,
                    DateCreate = DateTime.Now,
                    Title = "Cập nhật CSDL",
                    Operation = "Update",
                    Table = "GeneralJournalsDraftMapping",
                    IsSuccess = true,
                    WithId = model.Id
                };
                await connection.ExecuteAsync(DiarySqlQueries.QuerySaveDiary, diary, tran);

                tran.Commit();
                return new TemplateApi<GeneralJournalsDraftMappingDTO>(null, null, "Cập nhật thành công!", true, 0, 0, 0, 0);
            }
            catch (Exception)
            {
                tran.Rollback();
                throw;
            }
        }
    }
}
