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
using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace IZI.DA.Application.Implement.Repositories
{
    public class HandlerRepository : IHandlerRepository
    {
        #region ===[ Private Members ]=============================================================

        private readonly IConfiguration _configuration;
        private readonly IAuditService _auditService;

        #endregion

        #region ===[ Constructor ]=================================================================

        public HandlerRepository(IConfiguration configuration, IAuditService auditService)
        {
            this._configuration = configuration;
            this._auditService = auditService;
        }

        #endregion
        public Task<bool> ExistsAsync(Guid id)
        {
            throw new NotImplementedException();
        }

        public async Task<TemplateApi<HandlerDTO>> GetAllAsync(int pageNumber, int pageSize)
        {
            using IDbConnection connection = new SqlConnection(_configuration.GetConnectionString("DBConnection"));
            connection.Open();

            var datas = (await connection.QueryAsync<Handler>(HandlerQueries.QueryGetAll)).ToList();

            return new Pagination().HandleGetAllRespond(pageNumber, pageSize, datas.Select(u => u.Adapt<HandlerDTO>()), datas.Count);
        }
        public async Task<TemplateApi<HandlerDTO>> GetAllByDocumentIdAsync(int pageNumber, int pageSize, Guid documentId)
        {
            using IDbConnection connection = new SqlConnection(_configuration.GetConnectionString("DBConnection"));
            connection.Open();

            var datas = (await connection.QueryAsync<Handler>(HandlerQueries.QueryGetByDocumentId, new { DocumentId = documentId })).ToList();

            return new Pagination().HandleGetAllRespond(pageNumber, pageSize, datas.Select(u => u.Adapt<HandlerDTO>()), datas.Count);
        }

        public Task<TemplateApi<HandlerDTO>> GetAllAvailable(int pageNumber, int pageSize)
        {
            throw new NotImplementedException();
        }

        public async Task<List<Guid>> GetAllListUserAllowAsync(Guid userId)
        {
            using IDbConnection connection = new SqlConnection(_configuration.GetConnectionString("DBConnection"));
            connection.Open();

            var datas = (await connection.QueryAsync<Handler>(HandlerQueries.QueryGetByToUserId, new { ToUserId = userId })).ToList();

            return datas.Select(e => e.ToUserId).Distinct().ToList();
        }

        public Task<TemplateApi<HandlerDTO>> GetByIdAsync(Guid id)
        {
            throw new NotImplementedException();
        }

        public async Task<TemplateApi<HandlerDTO>> InsertAsync(HandlerDTO model, Guid idUserCurrent, string fullName)
        {
            using IDbConnection connection = new SqlConnection(_configuration.GetConnectionString("DBConnection"));

            connection.Open();

            using var tran = connection.BeginTransaction();

            try
            {
                if (model.FromUserId == model.ToUserId)
                {
                    throw new Exception("Người chuyển và người nhận không được trùng nhau!");
                }


                var isDuplicate = await connection.ExecuteScalarAsync<int>(HandlerQueries.QueryIsDuplicate, new { DocumentId = model.DocumentId, FromUserId = model.FromUserId, ToUserId = model.ToUserId }, tran);

                if (isDuplicate > 0)
                    throw new Exception("Văn bản này đã được chuyển tiếp giữa hai người này trước đó. Vui lòng kiểm tra lại!");

                var isDuplicateReceiver = await connection.ExecuteScalarAsync<int>(HandlerQueries.QueryCheckUserHasReceivedDocumentBefore, new { DocumentId = model.DocumentId, UserId = model.ToUserId }, tran);

                if (isDuplicateReceiver > 0)
                    throw new Exception("Văn bản này đã được chuyển tiếp đến cho người dùng này rồi!");


                model.Id = Guid.NewGuid();
                await _auditService.SetAuditFields(model, idUserCurrent, true);


                await connection.ExecuteAsync(HandlerQueries.QueryInsert, model, tran);

                var diary = new Diary()
                {
                    Id = Guid.NewGuid(),
                    Content = $"{fullName} đã thêm mới bảng Handler",
                    UserId = idUserCurrent,
                    UserName = fullName,
                    DateCreate = DateTime.Now,
                    Title = "Thêm mới CSDL",
                    Operation = "Create",
                    Table = "Handler",
                    IsSuccess = true,
                    WithId = model.Id
                };

                await connection.ExecuteAsync(DiarySqlQueries.QuerySaveDiary, diary, tran);

                tran.Commit();
                return new TemplateApi<HandlerDTO>(null, null, "Chuyển tiếp thành công!", true, 0, 0, 0, 0);
            }
            catch (Exception ex)
            {
                tran.Rollback();
                return new TemplateApi<HandlerDTO>(null, null, ex.Message, false, 0, 0, 0, 0);
            }
        }

        public async Task<TemplateApi<HandlerDTO>> RemoveListAsync(List<Guid> ids, Guid idUserCurrent, string fullName)
        {
            using IDbConnection connection = new SqlConnection(_configuration.GetConnectionString("DBConnection"));
            connection.Open();
            using var tran = connection.BeginTransaction();

            try
            {
                await connection.ExecuteAsync(HandlerQueries.QueryDelete, new { DocumentId = ids }, tran);

                var diaries = ids.Select(id => new Diary
                {
                    Id = Guid.NewGuid(),
                    Content = $"{fullName} đã xóa từ bảng Handler",
                    UserId = idUserCurrent,
                    UserName = fullName,
                    DateCreate = DateTime.Now,
                    Title = "Xóa từ CSDL",
                    Operation = "Delete",
                    Table = "Handler",
                    IsSuccess = true,
                    WithId = id
                }).ToList();

                await connection.ExecuteAsync(DiarySqlQueries.QuerySaveDiary, diaries, tran);

                tran.Commit();
                return new TemplateApi<HandlerDTO>(null, null, "Xóa thành công!", true, 0, 0, 0, 0);
            }
            catch (Exception)
            {
                tran.Rollback();
                throw;
            }
        }

        public Task<TemplateApi<HandlerDTO>> UpdateAsync(HandlerDTO model, Guid idUserCurrent, string fullName)
        {
            throw new NotImplementedException();
        }
    }
}
