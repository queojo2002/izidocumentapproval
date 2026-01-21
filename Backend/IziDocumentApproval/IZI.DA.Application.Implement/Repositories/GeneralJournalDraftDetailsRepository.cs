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
    public class GeneralJournalDraftDetailsRepository : IGeneralJournalDraftDetailsRepository
    {
        #region ===[ Private Members ]=============================================================

        private readonly IConfiguration _configuration;

        #endregion

        #region ===[ Constructor ]=================================================================

        public GeneralJournalDraftDetailsRepository(IConfiguration configuration)
        {
            _configuration = configuration;
        }

        #endregion
        public Task<bool> ExistsAsync(Guid id)
        {
            throw new NotImplementedException();
        }

        public Task<TemplateApi<GeneralJournalDraftDetailsDTO>> GetAllAsync(int pageNumber, int pageSize)
        {
            throw new NotImplementedException();
        }

        public Task<TemplateApi<GeneralJournalDraftDetailsDTO>> GetAllAvailable(int pageNumber, int pageSize)
        {
            throw new NotImplementedException();
        }

        public async Task<TemplateApi<GeneralJournalDraftDetailsDTO>> GetByIdAsync(Guid id)
        {
            using IDbConnection connection = new SqlConnection(_configuration.GetConnectionString("DBConnection"));
            var generalJournalsDetail = await connection.QueryFirstOrDefaultAsync<GeneralJournalDraftDetails>(
                GeneralJournalDraftDetailsQueries.QueryGetById, new { Id = id });
            return new Pagination().HandleGetByIdRespond(generalJournalsDetail.Adapt<GeneralJournalDraftDetailsDTO>());
        }

        public async Task<TemplateApi<GeneralJournalDraftDetailsDTO>> GetByIdGeneralJournalId(Guid generalJournalId)
        {
            using IDbConnection connection = new SqlConnection(_configuration.GetConnectionString("DBConnection"));
            var generalJournalsDraftMappingDTO = await connection.QueryAsync<GeneralJournalDraftDetails>(
                GeneralJournalDraftDetailsQueries.QueryGetListByIdGeneralJournalId, new { GeneralJournalId = generalJournalId });
            var mappedResult = generalJournalsDraftMappingDTO.Select(u => u.Adapt<GeneralJournalDraftDetailsDTO>()).ToList();
            return new Pagination().HandleGetAllRespond(0, 0,
                mappedResult.Select(u => u.Adapt<GeneralJournalDraftDetailsDTO>()),
                mappedResult.Count);
        }

        public async Task<TemplateApi<GeneralJournalDraftDetailsDTO>> InsertAsync(GeneralJournalDraftDetailsDTO model, Guid idUserCurrent, string fullName)
        {
            using IDbConnection connection = new SqlConnection(_configuration.GetConnectionString("DBConnection"));
            connection.Open();
            using var tran = connection.BeginTransaction();

            try
            {
                model.IsDeleted = false;

                await connection.ExecuteAsync(GeneralJournalDraftDetailsQueries.QueryInsert, model, tran);

                var diary = new Diary()
                {
                    Id = Guid.NewGuid(),
                    Content = $"{fullName} đã thêm mới bảng GeneralJournalDraftDetails",
                    UserId = idUserCurrent,
                    UserName = fullName,
                    DateCreate = DateTime.Now,
                    Title = "Thêm mới CSDL",
                    Operation = "Create",
                    Table = "GeneralJournalDraftDetails",
                    IsSuccess = true,
                    WithId = model.Id
                };

                await connection.ExecuteAsync(DiarySqlQueries.QuerySaveDiary, diary, tran);

                tran.Commit();
                return new TemplateApi<GeneralJournalDraftDetailsDTO>(null, null, "Thêm mới thành công !", true, 0, 0, 0, 0);
            }
            catch (Exception)
            {
                // roll the transaction back
                return new TemplateApi<GeneralJournalDraftDetailsDTO>(null, null, "Cấu hình ánh xạ dữ liệu sổ nhật ký chưa đầy đủ trường dữ liệu!", false, 0, 0, 0, 0);
            }
        }

        public async Task<TemplateApi<GeneralJournalDraftDetailsDTO>> RemoveListAsync(List<Guid> ids, Guid idUserCurrent, string fullName)
        {
            using IDbConnection connection = new SqlConnection(_configuration.GetConnectionString("DBConnection"));
            connection.Open();
            using var tran = connection.BeginTransaction();

            try
            {
                await connection.ExecuteAsync(GeneralJournalDraftDetailsQueries.QueryDeleteByGeneralJournalId, new { Ids = ids }, tran);

                var diaries = ids.Select(id => new Diary
                {
                    Id = Guid.NewGuid(),
                    Content = $"{fullName} đã xóa từ bảng GeneralJournalDraftDetails",
                    UserId = idUserCurrent,
                    UserName = fullName,
                    DateCreate = DateTime.Now,
                    Title = "Xóa từ CSDL",
                    Operation = "Delete",
                    Table = "GeneralJournalDraftDetails",
                    IsSuccess = true,
                    WithId = id
                }).ToList();

                await connection.ExecuteAsync(DiarySqlQueries.QuerySaveDiary, diaries, tran);

                tran.Commit();
                return new TemplateApi<GeneralJournalDraftDetailsDTO>(null, null, "Xóa thành công!", true, 0, 0, 0, 0);
            }
            catch (Exception)
            {
                tran.Rollback();
                throw;
            }
        }
        public async Task<TemplateApi<GeneralJournalDraftDetailsDTO>> UpdateByGeneralJournalIdAsync(GeneralJournalDraftDetailsDTO model, Guid idUserCurrent, string fullName)
        {
            using IDbConnection connection = new SqlConnection(_configuration.GetConnectionString("DBConnection"));
            connection.Open();
            using var tran = connection.BeginTransaction();

            try
            {
                var exist = await connection.QueryFirstOrDefaultAsync(GeneralJournalDraftDetailsQueries.QueryGetListByIdGeneralJournalId, new { GeneralJournalId = model.GeneralJournalId }, tran);
                if (exist == null)
                {
                    tran.Rollback();
                    return new TemplateApi<GeneralJournalDraftDetailsDTO>(null, null, "Không tìm thấy danh mục!", false, 0, 0, 0, 0);
                }

                await connection.ExecuteAsync(GeneralJournalDraftDetailsQueries.QueryUpdateByGeneralJournalId, model, tran);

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
                return new TemplateApi<GeneralJournalDraftDetailsDTO>(null, null, "Cập nhật thành công!", true, 0, 0, 0, 0);
            }
            catch (Exception)
            {
                tran.Rollback();
                throw;
            }
        }
        public async Task<TemplateApi<GeneralJournalDraftDetailsDTO>> UpdateAsync(GeneralJournalDraftDetailsDTO model, Guid idUserCurrent, string fullName)
        {
            using IDbConnection connection = new SqlConnection(_configuration.GetConnectionString("DBConnection"));
            connection.Open();
            using var tran = connection.BeginTransaction();

            try
            {

                var exist = await connection.QueryFirstOrDefaultAsync<GeneralJournalDraftDetails>(GeneralJournalDraftDetailsQueries.QueryGetById, new { Id = model.Id }, tran);

                if (exist == null)
                {
                    tran.Rollback();
                    return new TemplateApi<GeneralJournalDraftDetailsDTO>(null, null, "Không tìm thấy dữ liệu!", false, 0, 0, 0, 0);
                }

                var existDraft = await connection.QueryFirstOrDefaultAsync<GeneralJournalsDraft>(GeneralJournalsDraftQueries.QueryGetListById, new { Id = exist.GeneralJournalId }, tran);

                if (existDraft == null)
                {
                    tran.Rollback();
                    return new TemplateApi<GeneralJournalDraftDetailsDTO>(null, null, "Không tìm thấy sổ nhật ký cha!", false, 0, 0, 0, 0);
                }
                else if (existDraft.Status == 2)
                {
                    tran.Rollback();
                    return new TemplateApi<GeneralJournalDraftDetailsDTO>(null, null, "Dữ liệu này đã được gửi đi nên không thể chỉnh sửa!", false, 0, 0, 0, 0);
                }


                await connection.ExecuteAsync(GeneralJournalDraftDetailsQueries.QueryUpdate, model, tran);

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
                return new TemplateApi<GeneralJournalDraftDetailsDTO>(null, null, "Cập nhật thành công!", true, 0, 0, 0, 0);
            }
            catch (Exception)
            {
                tran.Rollback();
                throw;
            }
        }
    }
}
