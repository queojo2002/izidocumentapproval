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
    public class GeneralJournalsDraftByFieldRepository : IGeneralJournalsDraftByFieldRepository
    {
        #region ===[ Private Members ]=============================================================

        private readonly IConfiguration _configuration;

        #endregion

        #region ===[ Constructor ]=================================================================

        public GeneralJournalsDraftByFieldRepository(IConfiguration configuration)
        {
            _configuration = configuration;
        }

        #endregion
        public Task<bool> ExistsAsync(Guid id)
        {
            throw new NotImplementedException();
        }

        public async Task<TemplateApi<GeneralJournalsDraftByFieldDTO>> GetAllAsync(int pageNumber, int pageSize)
        {
            using IDbConnection connection = new SqlConnection(_configuration.GetConnectionString("DBConnection"));
            connection.Open();

            var field = (await connection.QueryAsync<GeneralJournalsDraftByField>(GeneralJournalsDraftByFieldQueries.QueryGetAll))
                .ToList();

            return new Pagination().HandleGetAllRespond(pageNumber, pageSize,
                field.Select(u => u.Adapt<GeneralJournalsDraftByFieldDTO>()),
                field.Count);
        }

        public Task<TemplateApi<GeneralJournalsDraftByFieldDTO>> GetAllAvailable(int pageNumber, int pageSize)
        {
            throw new NotImplementedException();
        }

        public Task<TemplateApi<GeneralJournalsDraftByFieldDTO>> GetByIdAsync(Guid id)
        {
            throw new NotImplementedException();
        }

        public Task<TemplateApi<GeneralJournalsDraftByFieldDTO>> InsertAsync(GeneralJournalsDraftByFieldDTO model, Guid idUserCurrent, string fullName)
        {
            throw new NotImplementedException();
        }

        public Task<TemplateApi<GeneralJournalsDraftByFieldDTO>> RemoveListAsync(List<Guid> ids, Guid idUserCurrent, string fullName)
        {
            throw new NotImplementedException();
        }

        public Task<TemplateApi<GeneralJournalsDraftByFieldDTO>> UpdateAsync(GeneralJournalsDraftByFieldDTO model, Guid idUserCurrent, string fullName)
        {
            throw new NotImplementedException();
        }
    }
}
