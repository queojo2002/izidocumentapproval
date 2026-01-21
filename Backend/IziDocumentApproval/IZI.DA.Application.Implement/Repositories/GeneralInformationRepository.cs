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
    public class GeneralInformationRepository : IGeneralInformationRepository
    {
        #region ===[ Private Members ]=============================================================

        private readonly IConfiguration _configuration;
        private readonly IAuditService _auditService;


        #endregion

        #region ===[ Constructor ]=================================================================

        public GeneralInformationRepository(IConfiguration configuration, IAuditService auditService)
        {
            this._configuration = configuration;
            _auditService = auditService;
        }

        #endregion
        public Task<bool> ExistsAsync(Guid id)
        {
            throw new NotImplementedException();
        }

        public Task<TemplateApi<GeneralInformationDTO>> GetAllAsync(int pageNumber, int pageSize)
        {
            throw new NotImplementedException();
        }

        public Task<TemplateApi<GeneralInformationDTO>> GetAllAvailable(int pageNumber, int pageSize)
        {
            throw new NotImplementedException();
        }

        public Task<TemplateApi<GeneralInformationDTO>> GetByIdAsync(Guid id)
        {
            throw new NotImplementedException();
        }
        public async Task<TemplateApi<GeneralInformationDTO>> GetByIdAsync()
        {
            using IDbConnection connection = new SqlConnection(_configuration.GetConnectionString("DBConnection"));
            connection.Open();

            var result = await connection.QuerySingleOrDefaultAsync<GeneralInformation>(GeneralInformationSqlQueries.GetById, new { Id = "AEBAEC98-6BB9-46B5-A276-49BBD58F6364" });
            return new Pagination().HandleGetByIdRespond(result.Adapt<GeneralInformationDTO>());
        }
        public Task<TemplateApi<GeneralInformationDTO>> InsertAsync(GeneralInformationDTO model, Guid idUserCurrent, string fullName)
        {
            throw new NotImplementedException();

        }

        public Task<TemplateApi<GeneralInformationDTO>> RemoveListAsync(List<Guid> ids, Guid idUserCurrent, string fullName)
        {
            throw new NotImplementedException();
        }

        public async Task<TemplateApi<GeneralInformationDTO>> UpdateAsync(GeneralInformationDTO model, Guid idUserCurrent, string fullName)
        {
            using IDbConnection connection = new SqlConnection(_configuration.GetConnectionString("DBConnection"));

            connection.Open();

            using var tran = connection.BeginTransaction();

            try
            {

                model.Created = DateTimeOffset.Now;
                model.CreatedById = idUserCurrent;
                model.CreatedByFullName = fullName;

                await _auditService.SetAuditFields(model, idUserCurrent, true);

                await connection.ExecuteAsync(GeneralInformationSqlQueries.Update, model, tran);

                var diary = new Diary()
                {
                    Id = Guid.NewGuid(),
                    Content = $"{fullName} đã cập nhật bảng GeneralInformations",
                    UserId = idUserCurrent,
                    UserName = fullName,
                    DateCreate = DateTime.Now,
                    Title = "Cập nhật CSDL",
                    Operation = "Update",
                    Table = "GeneralInformations",
                    IsSuccess = true,
                    WithId = model.Id
                };

                await connection.ExecuteAsync(DiarySqlQueries.QuerySaveDiary, diary, tran);

                tran.Commit();
                return new TemplateApi<GeneralInformationDTO>(null, null, "Cập nhật thành công !", true, 0, 0, 0, 0);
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
