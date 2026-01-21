using Dapper;
using IZI.DA.Application.Dto.DTOs;
using IZI.DA.Application.Interface.Interface.IRepositories;
using IZI.DA.Application.Queries.Queries;
using IZI.DA.Application.Utilities.Utils;
using Microsoft.Data.SqlClient;
using Microsoft.Extensions.Configuration;
using System.Data;

namespace IZI.DA.Application.Implement.Repositories
{
    public class SearchIndexRepository : ISearchIndexRepository
    {
        private readonly IConfiguration _configuration;

        public SearchIndexRepository(IConfiguration configuration)
        {
            _configuration = configuration;
        }

        //public async Task<int> InsertAsync(SearchIndexDTO dto)
        //{
        //    dto.Id = Guid.NewGuid();
        //    return await _connection.ExecuteAsync(SearchIndexSqlQueries.Insert, dto);
        //}

        //public async Task<int> UpdateAsync(SearchIndexDTO dto)
        //{
        //    return await _connection.ExecuteAsync(SearchIndexSqlQueries.Update, dto);
        //}

        //public async Task<int> DeleteAsync(Guid id)
        //{
        //    return await _connection.ExecuteAsync(SearchIndexSqlQueries.Delete, new { Id = id });
        //}

        //public async Task<IEnumerable<SearchIndexDTO>> SearchAsync(string? keyword)
        //{
        //    return await _connection.QueryAsync<SearchIndexDTO>(SearchIndexSqlQueries.Search, new { Keyword = keyword });
        //}

        public Task<TemplateApi<SearchIndexDTO>> GetAllAsync(int pageNumber, int pageSize)
        {
            throw new NotImplementedException();
        }

        public Task<TemplateApi<SearchIndexDTO>> GetByIdAsync(Guid id)
        {
            throw new NotImplementedException();
        }

        public Task<TemplateApi<SearchIndexDTO>> GetAllAvailable(int pageNumber, int pageSize)
        {
            throw new NotImplementedException();
        }

        public async Task<TemplateApi<SearchIndexDTO>> InsertAsync(SearchIndexDTO model, Guid idUserCurrent, string fullName)
        {
            using IDbConnection connection = new SqlConnection(_configuration.GetConnectionString("DBConnection"));

            connection.Open();

            using var tran = connection.BeginTransaction();

            try
            {
                model.Id = Guid.NewGuid();
                await connection.ExecuteAsync(SearchIndexSqlQueries.Insert, model, tran);
                tran.Commit();
                return new TemplateApi<SearchIndexDTO>(null, null, null, true, 0, 0, 0, 0);
            }
            catch (Exception)
            {
                // roll the transaction back
                tran.Rollback();
                throw;
            }
        }

        public Task<TemplateApi<SearchIndexDTO>> UpdateAsync(SearchIndexDTO model, Guid idUserCurrent, string fullName)
        {
            throw new NotImplementedException();
        }

        public Task<TemplateApi<SearchIndexDTO>> RemoveListAsync(List<Guid> ids, Guid idUserCurrent, string fullName)
        {
            throw new NotImplementedException();
        }

        public Task<bool> ExistsAsync(Guid id)
        {
            throw new NotImplementedException();
        }
    }
}
