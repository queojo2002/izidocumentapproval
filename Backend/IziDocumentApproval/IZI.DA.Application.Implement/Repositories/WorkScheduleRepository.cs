using Dapper;
using IZI.DA.Application.Dto.DTOs;
using IZI.DA.Application.Dto.DTOs.Task;
using IZI.DA.Application.Interface.Interface.IRepositories;
using IZI.DA.Application.Queries.Queries;
using IZI.DA.Application.Utilities.Utils;
using IZI.DA.Domain.Core.Entities;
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
    public class WorkScheduleRepository : IWorkScheduleRepository
    {
        private readonly IConfiguration _configuration;
        public WorkScheduleRepository(IConfiguration configuration) { _configuration = configuration; }
        public Task<bool> ExistsAsync(Guid id)
        {
            throw new NotImplementedException();
        }

        public Task<TemplateApi<WorkScheduleDTO>> GetAllAsync(int pageNumber, int pageSize)
        {
            throw new NotImplementedException();
        }

        public Task<TemplateApi<WorkScheduleDTO>> GetAllAvailable(int pageNumber, int pageSize)
        {
            throw new NotImplementedException();
        }

        public Task<TemplateApi<WorkScheduleDTO>> GetByIdAsync(Guid id)
        {
            throw new NotImplementedException();
        }

        public async Task<TemplateApi<WorkScheduleDTO>> InsertAsync(WorkScheduleDTO model, Guid idUserCurrent, string fullName)
        {
            using IDbConnection connection = new SqlConnection(_configuration.GetConnectionString("DBConnection"));
            connection.Open();
            using var tran = connection.BeginTransaction();

            try
            {
                await connection.ExecuteAsync(WorkScheduleQueries.Insert, model, tran);

                var diary = new Diary()
                {
                    Id = Guid.NewGuid(),
                    Content = $"{fullName} đã thêm mới bảng WorkSchedule",
                    UserId = idUserCurrent,
                    UserName = fullName,
                    DateCreate = DateTime.Now,
                    Title = "Thêm mới CSDL",
                    Operation = "Create",
                    Table = "WorkSchedule",
                    IsSuccess = true,
                    WithId = model.Id
                };

                await connection.ExecuteAsync(DiarySqlQueries.QuerySaveDiary, diary, tran);

                tran.Commit();
                return new TemplateApi<WorkScheduleDTO>(null, null, "Đã ẩn nhắc nhở thành công !", true, 0, 0, 0, 0);
            }
            catch (Exception)
            {
                // roll the transaction back
                tran.Rollback();
                throw;
            }
        }

        public Task<TemplateApi<WorkScheduleDTO>> RemoveListAsync(List<Guid> ids, Guid idUserCurrent, string fullName)
        {
            throw new NotImplementedException();
        }

        public Task<TemplateApi<WorkScheduleDTO>> UpdateAsync(WorkScheduleDTO model, Guid idUserCurrent, string fullName)
        {
            throw new NotImplementedException();
        }
    }
}
