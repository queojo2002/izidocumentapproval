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
    public class SignatureRepository : ISignatureRepository
    {
        #region ===[ Private Members ]=============================================================

        private readonly IConfiguration _configuration;
        private readonly IAuditService _auditService;


        #endregion

        #region ===[ Constructor ]=================================================================

        public SignatureRepository(IConfiguration configuration, IAuditService auditService)
        {
            this._configuration = configuration;
            _auditService = auditService;
        }

        #endregion
        public Task<bool> ExistsAsync(Guid id)
        {
            throw new NotImplementedException();
        }

        public async Task<TemplateApi<SignatureDTO>> GetAllAsync(int pageNumber, int pageSize)
        {
            using IDbConnection connection = new SqlConnection(_configuration.GetConnectionString("DBConnection"));
            connection.Open();

            var App = (await connection.QueryAsync<Signature>(SignatureSqlQueries.GetAll))
                .ToList();

            return new Pagination().HandleGetAllRespond(pageNumber, pageSize,
                App.Select(u => u.Adapt<SignatureDTO>()),
                App.Count);
        }

        public async Task<TemplateApi<SignatureDTO>> GetAllSignature(int pageNumber, int pageSize)
        {
            using IDbConnection connection = new SqlConnection(_configuration.GetConnectionString("DBConnection"));
            connection.Open();

            var App = (await connection.QueryAsync<Signature>(SignatureSqlQueries.GetAllSignature))
                .ToList();

            return new Pagination().HandleGetAllRespond(pageNumber, pageSize,
                App.Select(u => u.Adapt<SignatureDTO>()),
                App.Count);
        }

        public async Task<TemplateApi<SignatureDTO>> GetListSignatureByUserId(Guid userId)
        {
            using IDbConnection connection = new SqlConnection(_configuration.GetConnectionString("DBConnection"));
            connection.Open();

            var App = (await connection.QueryAsync<Signature>(SignatureSqlQueries.GetSignatureByUserId, new { UserId = userId }))
                .ToList();

            return new Pagination().HandleGetAllRespond(0, 0,
                App.Select(u => u.Adapt<SignatureDTO>()),
                App.Count);
        }

        public Task<TemplateApi<SignatureDTO>> GetAllAvailable(int pageNumber, int pageSize)
        {
            throw new NotImplementedException();
        }

        public Task<TemplateApi<SignatureDTO>> GetByIdAsync(Guid id)
        {
            throw new NotImplementedException();
        }

        public async Task<TemplateApi<SignatureDTO>> InsertAsync(SignatureDTO model, Guid idUserCurrent, string fullName)
        {
            using IDbConnection connection = new SqlConnection(_configuration.GetConnectionString("DBConnection"));

            connection.Open();

            using var tran = connection.BeginTransaction();

            try
            {
                model.Id = Guid.NewGuid();
                model.Created = DateTimeOffset.Now;
                model.CreatedById = idUserCurrent;
                model.CreatedByFullName = fullName;

                await _auditService.SetAuditFields(model, idUserCurrent, true);

                await connection.ExecuteAsync(SignatureSqlQueries.Insert, model, tran);

                var diary = new Diary()
                {
                    Id = Guid.NewGuid(),
                    Content = $"{fullName} đã thêm mới bảng Signatures",
                    UserId = idUserCurrent,
                    UserName = fullName,
                    DateCreate = DateTime.Now,
                    Title = "Thêm mới CSDL",
                    Operation = "Create",
                    Table = "Signatures",
                    IsSuccess = true,
                    WithId = model.Id
                };

                await connection.ExecuteAsync(DiarySqlQueries.QuerySaveDiary, diary, tran);

                tran.Commit();
                return new TemplateApi<SignatureDTO>(null, null, "Thêm mới thành công !", true, 0, 0, 0, 0);
            }
            catch (Exception)
            {
                // roll the transaction back
                tran.Rollback();
                throw;
            }
        }

        public async Task<TemplateApi<SignatureDTO>> SetDefaultSignature(Guid id, Guid idUserCurrent, string fullName)
        {
            using IDbConnection connection = new SqlConnection(_configuration.GetConnectionString("DBConnection"));
            connection.Open();
            using var tran = connection.BeginTransaction();
            try
            {
                var findSignature = await connection.QueryFirstOrDefaultAsync<Signature>(SignatureSqlQueries.GetById, new { Id = id }, transaction: tran);
                if (findSignature == null)
                {
                    throw new Exception($"CANNOT_FIND_SIGNATURE");
                }
                findSignature.IsActive = true;

                await _auditService.SetAuditFields(findSignature, idUserCurrent, false);

                await connection.ExecuteAsync(SignatureSqlQueries.Update, findSignature, transaction: tran);


                var findSignatures = (await connection.QueryAsync<Signature>(SignatureSqlQueries.GetSignatureByUserId, new { UserId = findSignature.UserId }, transaction: tran)).ToList();

                foreach (var item in findSignatures.Where(e => e.Id != id && e.IsActive))
                {
                    item.IsActive = false;
                    await _auditService.SetAuditFields(item, idUserCurrent, false);
                    await connection.ExecuteAsync(SignatureSqlQueries.Update, item, transaction: tran);
                }

                tran.Commit();
                return new TemplateApi<SignatureDTO>(null, null, "Thao tác thành công!", true, 0, 0, 0, 0);
            }
            catch (Exception ex)
            {
                tran.Rollback();
                return new TemplateApi<SignatureDTO>(null, null, ex.Message, false, 0, 0, 0, 0);
            }
            finally
            {
                connection.Close();
            }
        }



        public async Task<TemplateApi<SignatureDTO>> RemoveListAsync(List<Guid> ids, Guid idUserCurrent, string fullName)
        {
            using IDbConnection connection = new SqlConnection(_configuration.GetConnectionString("DBConnection"));
            connection.Open();
            using var tran = connection.BeginTransaction();

            try
            {
                foreach (var id in ids)
                {
                    var check = await connection.QueryFirstOrDefaultAsync<Signature>(SignatureSqlQueries.GetById, new { Id = id }, tran);
                    if (check.IsActive)
                        return new TemplateApi<SignatureDTO>(null, null, "Không thể xóa chữ ký đang được áp dụng!", false, 0, 0, 0, 0);
                }
                await connection.ExecuteAsync(SignatureSqlQueries.Delete, new { Ids = ids }, tran);

                var diaries = ids.Select(id => new Diary
                {
                    Id = Guid.NewGuid(),
                    Content = $"{fullName} đã xóa từ bảng Signatures",
                    UserId = idUserCurrent,
                    UserName = fullName,
                    DateCreate = DateTime.Now,
                    Title = "Xóa từ CSDL",
                    Operation = "Delete",
                    Table = "Signatures",
                    IsSuccess = true,
                    WithId = id
                }).ToList();

                await connection.ExecuteAsync(DiarySqlQueries.QuerySaveDiary, diaries, tran);

                tran.Commit();
                return new TemplateApi<SignatureDTO>(null, null, "Xóa thành công !", true, 0, 0, 0, 0);
            }
            catch (Exception)
            {
                // roll the transaction back
                tran.Rollback();
                throw;
            }
        }

        public async Task<TemplateApi<SignatureDTO>> RemoveByUserIdAsync(List<Guid> userIds, Guid idUserCurrent, string fullName)
        {
            using IDbConnection connection = new SqlConnection(_configuration.GetConnectionString("DBConnection"));
            connection.Open();
            using var tran = connection.BeginTransaction();

            try
            {

                foreach (var item in userIds)
                {
                    var user = await connection.QueryFirstOrDefaultAsync<Signature>(SignatureSqlQueries.GetById, new { Id = item }, tran);
                    var listSignature = (await connection.QueryAsync<Signature>(SignatureSqlQueries.GetSignatureByUserId, new { UserId = user.UserId }, transaction: tran)).ToList();
                    await connection.ExecuteAsync(SignatureSqlQueries.Delete, new { Ids = listSignature.Select(u => u.Id) }, tran);
                    var diaries = listSignature.Select(u => u.Id).Select(id => new Diary
                    {
                        Id = Guid.NewGuid(),
                        Content = $"{fullName} đã xóa từ bảng Signatures",
                        UserId = idUserCurrent,
                        UserName = fullName,
                        DateCreate = DateTime.Now,
                        Title = "Xóa từ CSDL",
                        Operation = "Delete",
                        Table = "Signatures",
                        IsSuccess = true,
                        WithId = id
                    }).ToList();

                    await connection.ExecuteAsync(DiarySqlQueries.QuerySaveDiary, diaries, tran);
                }



                tran.Commit();
                return new TemplateApi<SignatureDTO>(null, null, "Xóa thành công !", true, 0, 0, 0, 0);
            }
            catch (Exception ex)
            {
                tran.Rollback();
                return new TemplateApi<SignatureDTO>(null, null, ex.Message, false, 0, 0, 0, 0);
            }
        }

        public Task<TemplateApi<SignatureDTO>> UpdateAsync(SignatureDTO model, Guid idUserCurrent, string fullName)
        {
            throw new NotImplementedException();
        }
    }
}
