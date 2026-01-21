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
    public class ReceivingDepartmentDocumentRepository : IReceivingDepartmentDocumentRepository
    {
        #region ===[ Private Members ]=============================================================

        private readonly IConfiguration _configuration;

        #endregion

        #region ===[ Constructor ]=================================================================

        public ReceivingDepartmentDocumentRepository(IConfiguration configuration)
        {
            this._configuration = configuration;
        }

        #endregion
        public Task<bool> ExistsAsync(Guid id)
        {
            throw new NotImplementedException();
        }

        public Task<TemplateApi<ReceivingDepartmentDocumentDTO>> GetAllAsync(int pageNumber, int pageSize)
        {
            throw new NotImplementedException();
        }

        public Task<TemplateApi<ReceivingDepartmentDocumentDTO>> GetAllAvailable(int pageNumber, int pageSize)
        {
            throw new NotImplementedException();
        }

        public Task<TemplateApi<ReceivingDepartmentDocumentDTO>> GetByIdAsync(Guid id)
        {
            throw new NotImplementedException();
        }

        public async Task<TemplateApi<ReceivingDepartmentDocumentDTO>> GetByIdDocumentAsync(Guid idDocument, int pageNumber, int pageSize)
        {
            using IDbConnection connection = new SqlConnection(_configuration.GetConnectionString("DBConnection"));
            connection.Open();

            var news = (await connection.QueryAsync<ReceivingDepartmentDocument>(ReceivingDepartmentDocumentQueries.GetByIdDocument, new { DocumentId = idDocument })).ToList();

            return new Pagination().HandleGetAllRespond(pageNumber, pageSize, news.Select(u => u.Adapt<ReceivingDepartmentDocumentDTO>()), news.Count);
        }
        public async Task<TemplateApi<AttachmentFileDTO>> GetAttachmentFileByIdDocumentAsync(Guid idDocument, int pageNumber, int pageSize)
        {
            using IDbConnection connection = new SqlConnection(_configuration.GetConnectionString("DBConnection"));
            connection.Open();

            var news = (await connection.QueryAsync<AttachmentFile>(ReceivingDepartmentDocumentQueries.GetAllAttachmentFilesByIdDocument, new { DocumentId = idDocument })).ToList();

            return new Pagination().HandleGetAllRespond(pageNumber, pageSize, news.Select(u => u.Adapt<AttachmentFileDTO>()),
                news.Count);
        }
        public async Task<TemplateApi<ReceivingDepartmentDocumentDTO>> InsertAsync(ReceivingDepartmentDocumentDTO model, Guid idUserCurrent, string fullName)
        {
            using IDbConnection connection = new SqlConnection(_configuration.GetConnectionString("DBConnection"));
            connection.Open();
            using var tran = connection.BeginTransaction();

            try
            {
                await connection.ExecuteAsync(ReceivingDepartmentDocumentQueries.Insert, model, transaction: tran);

                var diary = new Diary()
                {
                    Id = Guid.NewGuid(),
                    Content = $"{fullName} đã thêm mới bảng ReceivingDepartmentDocument",
                    UserId = idUserCurrent,
                    UserName = fullName,
                    DateCreate = DateTime.Now,
                    Title = "Thêm mới CSDL",
                    Operation = "Create",
                    Table = "ReceivingDepartmentDocument",
                    IsSuccess = true,
                    WithId = model.Id
                };

                await connection.ExecuteAsync(DiarySqlQueries.QuerySaveDiary, diary, tran);

                tran.Commit();
                return new TemplateApi<ReceivingDepartmentDocumentDTO>(null, null, "Thêm mới thành công !", true, 0, 0, 0, 0);
            }
            catch (Exception)
            {
                // roll the transaction back
                tran.Rollback();
                throw;
            }
        }
        public async Task<TemplateApi<AttachmentFileDTO>> InsertAttachmentFileAsync(AttachmentFileDTO model, Guid idUserCurrent, string fullName)
        {
            using IDbConnection connection = new SqlConnection(_configuration.GetConnectionString("DBConnection"));

            connection.Open();

            using var tran = connection.BeginTransaction();

            try
            {
                model.Id = Guid.NewGuid();
                await connection.ExecuteAsync(ReceivingDepartmentDocumentQueries.InsertAttachmentFiles, model, tran);

                var diary = new Diary()
                {
                    Id = Guid.NewGuid(),
                    Content = $"{fullName} đã thêm mới bảng AttachmentFile",
                    UserId = idUserCurrent,
                    UserName = fullName,
                    DateCreate = DateTime.Now,
                    Title = "Thêm mới CSDL",
                    Operation = "Create",
                    Table = "AttachmentFile",
                    IsSuccess = true,
                    WithId = model.Id
                };

                await connection.ExecuteAsync(DiarySqlQueries.QuerySaveDiary, diary, tran);

                tran.Commit();
                return new TemplateApi<AttachmentFileDTO>(null, null, "Thêm mới thành công !", true, 0, 0, 0, 0);
            }
            catch (Exception)
            {
                // roll the transaction back
                tran.Rollback();
                throw;
            }
        }
        public async Task<TemplateApi<DocumentAttachmentMappingDTO>> InsertDocumentAttachmentMappingAsync(DocumentAttachmentMappingDTO model, Guid idUserCurrent, string fullName)
        {
            using IDbConnection connection = new SqlConnection(_configuration.GetConnectionString("DBConnection"));

            connection.Open();

            using var tran = connection.BeginTransaction();

            try
            {
                model.Id = Guid.NewGuid();
                await connection.ExecuteAsync(ReceivingDepartmentDocumentQueries.InsertDocumentAttachmentMappings, model, tran);

                var diary = new Diary()
                {
                    Id = Guid.NewGuid(),
                    Content = $"{fullName} đã thêm mới bảng DocumentAttachmentMapping",
                    UserId = idUserCurrent,
                    UserName = fullName,
                    DateCreate = DateTime.Now,
                    Title = "Thêm mới CSDL",
                    Operation = "Create",
                    Table = "DocumentAttachmentMapping",
                    IsSuccess = true,
                    WithId = model.Id
                };

                await connection.ExecuteAsync(DiarySqlQueries.QuerySaveDiary, diary, tran);

                tran.Commit();
                return new TemplateApi<DocumentAttachmentMappingDTO>(null, null, "Thêm mới thành công !", true, 0, 0, 0, 0);
            }
            catch (Exception)
            {
                // roll the transaction back
                tran.Rollback();
                throw;
            }
        }
        public async Task<TemplateApi<ReceivingDepartmentDocumentDTO>> RemoveByIdAsync(Guid ids, Guid idUserCurrent, string fullName)
        {
            using IDbConnection connection = new SqlConnection(_configuration.GetConnectionString("DBConnection"));
            connection.Open();
            using var tran = connection.BeginTransaction();

            try
            {
                await connection.ExecuteAsync(ReceivingDepartmentDocumentQueries.Delete, new { DocumentId = ids }, tran);

                tran.Commit();
                return new TemplateApi<ReceivingDepartmentDocumentDTO>(null, null, "Xóa thành công !", true, 0, 0, 0, 0);
            }
            catch (Exception)
            {
                tran.Rollback();
                throw;
            }
        }
        public async Task<TemplateApi<DocumentAttachmentMappingDTO>> RemoveDocumentAttachmentMapping(Guid ids, Guid idUserCurrent, string fullName)
        {
            using IDbConnection connection = new SqlConnection(_configuration.GetConnectionString("DBConnection"));
            connection.Open();
            using var tran = connection.BeginTransaction();

            try
            {
                await connection.ExecuteAsync(ReceivingDepartmentDocumentQueries.DeleteDocumentAttachmentMappings, new { DocumentId = ids }, tran);

                tran.Commit();
                return new TemplateApi<DocumentAttachmentMappingDTO>(null, null, "Xóa thành công !", true, 0, 0, 0, 0);
            }
            catch (Exception)
            {
                // roll the transaction back
                tran.Rollback();
                throw;
            }
        }
        public async Task<TemplateApi<AttachmentFileDTO>> RemoveByIdAttachmentFile(Guid ids, Guid idUserCurrent, string fullName)
        {
            using IDbConnection connection = new SqlConnection(_configuration.GetConnectionString("DBConnection"));
            connection.Open();
            using var tran = connection.BeginTransaction();

            try
            {
                await connection.ExecuteAsync(ReceivingDepartmentDocumentQueries.DeleteAttachmentFiles, new { Id = ids }, tran);

                tran.Commit();
                return new TemplateApi<AttachmentFileDTO>(null, null, "Xóa thành công !", true, 0, 0, 0, 0);
            }
            catch (Exception)
            {
                // roll the transaction back
                tran.Rollback();
                throw;
            }
        }

        public async Task<TemplateApi<ReceivingDepartmentDocumentDTO>> RemoveListAsync(List<Guid> ids, Guid idUserCurrent, string fullName)
        {
            using IDbConnection connection = new SqlConnection(_configuration.GetConnectionString("DBConnection"));
            connection.Open();
            using var tran = connection.BeginTransaction();

            try
            {
                await connection.ExecuteAsync(ReceivingDepartmentDocumentQueries.Delete, new { Ids = ids }, tran);

                var diaries = ids.Select(item => new Diary
                {
                    Id = Guid.NewGuid(),
                    Content = $"{fullName} đã xóa từ bảng ReceivingDepartmentDocument",
                    UserId = idUserCurrent,
                    UserName = fullName,
                    DateCreate = DateTime.Now,
                    Title = "Xóa từ CSDL",
                    Operation = "Delete",
                    Table = "ReceivingDepartmentDocument",
                    IsSuccess = true,
                    WithId = item
                }).ToList();

                await connection.ExecuteAsync(DiarySqlQueries.QuerySaveDiary, diaries, tran);




                tran.Commit();
                return new TemplateApi<ReceivingDepartmentDocumentDTO>(null, null, "Xóa thành công !", true, 0, 0, 0, 0);
            }
            catch (Exception)
            {
                // roll the transaction back
                tran.Rollback();
                throw;
            }
        }

        public Task<TemplateApi<ReceivingDepartmentDocumentDTO>> UpdateAsync(ReceivingDepartmentDocumentDTO model, Guid idUserCurrent, string fullName)
        {
            throw new NotImplementedException();
        }

        public async Task<TemplateApi<DocumentTemplateDataDTO>> GetByIdAttachmentFileAsync(Guid id)
        {
            using IDbConnection connection = new SqlConnection(_configuration.GetConnectionString("DBConnection"));
            connection.Open();

            var data = await connection.QueryFirstOrDefaultAsync<DocumentTemplateData>(DocumentTemplateDataQueries.QueryGetById, new { Id = id });

            if (data != null)
            {
                var dataAttachmentFile = await connection.QueryFirstOrDefaultAsync<AttachmentFile>(AttachmentFileSqlQueries.QueryGetById, new { Id = data.IdAttachmentFile });

                if (dataAttachmentFile != null)
                    data.AttachmentFile = dataAttachmentFile;
            }


            return new Pagination().HandleGetByIdRespond(data.Adapt<DocumentTemplateDataDTO>());
        }
    }
}
