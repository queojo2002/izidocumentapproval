using Dapper;
using IZI.DA.Application.Dto.Args.Task;
using IZI.DA.Application.Dto.DTOs;
using IZI.DA.Application.Dto.DTOs.Explanation;
using IZI.DA.Application.Interface.Interface.IRepositories;
using IZI.DA.Application.Interface.Interface.IServices;
using IZI.DA.Application.Queries.Queries;
using IZI.DA.Application.Queries.Queries.Explanation;
using IZI.DA.Application.Utilities.Utils;
using IZI.DA.Domain.Core.Entities;
using Mapster;
using Microsoft.Data.SqlClient;
using Microsoft.Extensions.Configuration;
using System.Data;
using System.Threading.Channels;

namespace IZI.DA.Application.Implement.Repositories
{
    public class ExplanationTemplateMappingRepository : IExplanationTemplateMappingRepository
    {
        #region ===[ Private Members ]=============================================================

        private readonly IConfiguration _configuration;
        private readonly Channel<EmailMessage> _channel;
        private readonly IReferenceNumberService _referenceService;
        private readonly IAuditService _auditService;


        #endregion

        #region ===[ Constructor ]=================================================================

        public ExplanationTemplateMappingRepository(IConfiguration configuration, Channel<EmailMessage> channel, IReferenceNumberService referenceService, IAuditService auditService)
        {
            _configuration = configuration;
            _channel = channel;
            _referenceService = referenceService;
            _auditService = auditService;
        }
        #endregion

        #region ===[ ExplanationRepository Methods ]==========================================
        public Task<bool> ExistsAsync(Guid id)
        {
            throw new NotImplementedException();
        }

        public async Task<TemplateApi<ExplanationTemplateMappingDTO>> GetAllAsync(int pageNumber, int pageSize)
        {
            using IDbConnection connection = new SqlConnection(_configuration.GetConnectionString("DBConnection"));
            connection.Open();

            var datas = (await connection.QueryAsync<ExplanationTemplateMapping>(ExplanationTemplateMappingSqlQueries.GetAllExplanationTemplateMappingDefaul)).ToList();

            return new Pagination().HandleGetAllRespond(pageNumber, pageSize, datas.Select(u => u.Adapt<ExplanationTemplateMappingDTO>()), datas.Count);

        }

        public async Task<TemplateApi<ExplanationTemplateMappingDTO>> GetByIdAsync(Guid id)
        {
            using IDbConnection connection = new SqlConnection(_configuration.GetConnectionString("DBConnection"));
            connection.Open();

            var data = await connection.QueryFirstOrDefaultAsync<Explanation>(ExplanationSqlQueries.QueryGetById, new { Id = id });

            return new Pagination().HandleGetByIdRespond(data.Adapt<ExplanationTemplateMappingDTO>());
        }

        public async Task<TemplateApi<ExplanationTemplateMappingDTO>> GetListTabExplanationTemplateMapping(Guid idReport)
        {
            using IDbConnection connection = new SqlConnection(_configuration.GetConnectionString("DBConnection"));
            connection.Open();


            var datas = (await connection.QueryAsync<ExplanationTemplateMapping>(ExplanationTemplateMappingSqlQueries.GetAllTabExplanationTemplateMapping, new { IdReport = idReport })).ToList();
            foreach (var item in datas)
            {
                if (item == null)
                    Console.WriteLine("Một phần tử trong datas bị null");
            }

            return new Pagination().HandleGetAllRespond(0, 0, datas.Select(u => u.Adapt<ExplanationTemplateMappingDTO>()), datas.Count);
        }

        public async Task<TemplateApi<ExplanationTemplateMappingDTO>> GetListTabAndData(Guid idReport, string indexCode)
        {
            using IDbConnection connection = new SqlConnection(_configuration.GetConnectionString("DBConnection"));
            connection.Open();


            var datas = (await connection.QueryAsync<ExplanationTemplateMapping>(ExplanationTemplateMappingSqlQueries.QueryGetDataParentAndChill, new { IdReport = idReport, IndexCode = indexCode })).ToList();


            return new Pagination().HandleGetAllRespond(0, 0, datas.Select(u => u.Adapt<ExplanationTemplateMappingDTO>()), datas.Count);

        }

        public async Task<TemplateApi<ExplanationTemplateMappingDTO>> GetTabByIndexCode(Guid idReport, string indexCode)
        {
            using IDbConnection connection = new SqlConnection(_configuration.GetConnectionString("DBConnection"));
            connection.Open();


            var tab = await connection.QueryFirstOrDefaultAsync<ExplanationTemplateMapping>(ExplanationTemplateMappingSqlQueries.QueryGetTabByIndexCode, new { IdReport = idReport, IndexCode = indexCode });

            return new Pagination().HandleGetByIdRespond(tab.Adapt<ExplanationTemplateMappingDTO>());
        }

        public async Task<TemplateApi<ExplanationTemplateMappingDTO>> InsertAsync(ExplanationTemplateMappingDTO model, Guid idUserCurrent, string fullName)
        {
            using IDbConnection connection = new SqlConnection(_configuration.GetConnectionString("DBConnection"));
            connection.Open();
            using var tran = connection.BeginTransaction();

            try
            {
                await _auditService.SetAuditFields(model, idUserCurrent, true);

                //(DateTime curStart, DateTime curEnd) = GetCurrentRange(model.Filter!);

                //List<ExplanationDetail> ExplanationDetails = await CalculateAccountingBalanceSheeAsync(connection, tran, curStart, curEnd, model.ExplanationTemplateMappingId.HasValue ? model.ExplanationTemplateMappingId.Value : Guid.Empty, model.CompanyId);

                var ExplanationDetails = new ExplanationTemplateMappingDTO();

                if (model.Id == Guid.Empty)
                {
                    model.Id = Guid.NewGuid();
                    //model.ReferenceNumber = await _referenceService.GenerateAsync(connection, tran, "Explanations", "ACCBS");
                    //model.Status = "Manual";
                    await connection.ExecuteAsync(ExplanationSqlQueries.QueryInsertExplanation, model, tran);

                    var diary = new Diary()
                    {
                        Id = Guid.NewGuid(),
                        Content = $"{fullName} đã thêm mới bảng Explanation",
                        UserId = idUserCurrent,
                        UserName = fullName,
                        DateCreate = DateTime.Now,
                        Title = "Thêm mới CSDL",
                        Operation = "Create",
                        Table = "Explanation",
                        IsSuccess = true,
                        WithId = model.Id
                    };

                    await connection.ExecuteAsync(DiarySqlQueries.QuerySaveDiary, diary, tran);
                }
                else
                {
                    var check = await connection.QueryFirstOrDefaultAsync<Explanation>(ExplanationSqlQueries.QueryGetById, new { Id = model.Id }, tran);

                    if (check == null)
                    {
                        tran.Rollback();
                        return new TemplateApi<ExplanationTemplateMappingDTO>(null, null, "Dữ liệu không tồn tại !", false, 0, 0, 0, 0);
                    }

                    //model.Status = "Manual";
                    await _auditService.SetAuditFields(model, idUserCurrent, false);
                    await connection.ExecuteAsync(ExplanationSqlQueries.QueryUpdateExplanation, model, tran);
                    //await connection.ExecuteAsync(ExplanationSqlQueries.QueryDeleteDetailsBySheetId, new { ExplanationId = model.Id }, tran);

                    var diary = new Diary()
                    {
                        Id = Guid.NewGuid(),
                        Content = $"{fullName} đã chỉnh sửa bảng Explanation",
                        UserId = idUserCurrent,
                        UserName = fullName,
                        DateCreate = DateTime.Now,
                        Title = "Chỉnh sửa CSDL",
                        Operation = "Update",
                        Table = "Explanation",
                        IsSuccess = true,
                        WithId = model.Id
                    };

                    await connection.ExecuteAsync(DiarySqlQueries.QuerySaveDiary, diary, tran);
                }

                //int index = 1;

                //foreach (var detail in ExplanationDetails)
                //{
                //    detail.Id = Guid.NewGuid();
                //    detail.ExplanationId = model.Id;
                //    detail.Index = index;
                //    await _auditService.SetAuditFields(detail, idUserCurrent, true);
                //    await connection.ExecuteAsync(ExplanationSqlQueries.QueryInsertDetails, detail, tran);

                //    index++;
                //}

                tran.Commit();

                return new TemplateApi<ExplanationTemplateMappingDTO>(null, null, "Thao tác thành công !", true, 0, 0, 0, 0);
            }
            catch (Exception)
            {
                tran.Rollback();
                throw;
            }
        }

        public async Task<TemplateApi<ExplanationTemplateMappingDTO>> GetListExplanationTemplateMappingByType(Guid idParent)
        {
            using IDbConnection connection = new SqlConnection(_configuration.GetConnectionString("DBConnection"));
            connection.Open();

            var datas = (await connection.QueryAsync<ExplanationTemplateMapping>(ExplanationTemplateMappingSqlQueries.QueryExplanationTemplateParentAndChill, new { TabId = idParent })).ToList();


            return new Pagination().HandleGetAllRespond(0, 0, datas.Select(u => u.Adapt<ExplanationTemplateMappingDTO>()), datas.Count);
        }
        public async Task<TemplateApi<ExplanationTemplateMappingDTO>> UpSertExplanationTemplateMapping(ExplanationTemplateDetailV1 args, Guid idUserCurrent, string fullName)
        {
            using IDbConnection connection = new SqlConnection(_configuration.GetConnectionString("DBConnection"));
            connection.Open();
            using var tran = connection.BeginTransaction();

            try
            {

                foreach (var item in args.ExplanationTemplateDetails)
                {
                    var findTemplate = await connection.QueryFirstOrDefaultAsync<ExplanationTemplateMapping>(
                        ExplanationTemplateMappingSqlQueries.QueryGetById,
                        new { Id = item.Id },
                        transaction: tran);

                    if (findTemplate == null || item.Id == Guid.Empty)
                    {
                        // Insert
                        var newItem = new ExplanationTemplateMapping
                        {
                            Id = Guid.NewGuid(),
                            IdReport = args.Id,
                            IdParent = item.IdParent,
                            IdExplanationTemplate = item.IdExplanationTemplate,
                            Type = args.Type,
                            Index = item.Index,
                            IndexCode = item.IndexCode,
                            Name = item.Name,
                            Description = item.Description,
                            MaSo = item.MaSo,
                            ExplanationDetailName = item.ExplanationDetailName,
                            PartOf = item.PartOf,
                            IsBold = item.IsBold,
                            RowType = item.RowType,
                            SubTable = item.SubTable
                        };

                        await _auditService.SetAuditFields(newItem, idUserCurrent, true);
                        await connection.ExecuteAsync(ExplanationTemplateMappingSqlQueries.QueryInsertExplanationTemplateMapping, newItem, transaction: tran);
                    }
                    else
                    {
                        // Update
                        findTemplate.Type = args.Type;
                        findTemplate.IdParent = item.IdParent;
                        findTemplate.Index = item.Index;
                        findTemplate.Name = item.Name;
                        findTemplate.Description = item.Description;
                        findTemplate.MaSo = item.MaSo;
                        findTemplate.ExplanationDetailName = item.ExplanationDetailName;
                        findTemplate.PartOf = item.PartOf;
                        findTemplate.IsBold = item.IsBold;
                        findTemplate.RowType = item.RowType;
                        findTemplate.SubTable = item.SubTable;

                        await _auditService.SetAuditFields(findTemplate, idUserCurrent, false);
                        await connection.ExecuteAsync(ExplanationTemplateMappingSqlQueries.QueryUpdateExplanationTemplateMapping, findTemplate, transaction: tran);
                    }
                }

                tran.Commit();
                return new TemplateApi<ExplanationTemplateMappingDTO>(null, null, "Thao tác thành công!", true, 0, 0, 0, 0);
            }
            catch (Exception ex)
            {
                tran.Rollback();
                return new TemplateApi<ExplanationTemplateMappingDTO>(null, null, ex.Message, false, 0, 0, 0, 0);
            }
            finally
            {
                connection.Close();
            }
        }

        public async Task<TemplateApi<ExplanationTemplateMappingDTO>> CloneExplanationTemplateMapping(Guid id, Guid idUserCurrent, string fullName)
        {
            using IDbConnection connection = new SqlConnection(_configuration.GetConnectionString("DBConnection"));
            connection.Open();
            using var tran = connection.BeginTransaction();
            try
            {
                var user = await connection.QueryFirstOrDefaultAsync<User>(UserSqlQueries.UserById, new { Id = idUserCurrent }, transaction: tran);
                var findTemplate = await connection.QueryFirstOrDefaultAsync<ExplanationTemplateMapping>(
                        ExplanationTemplateMappingSqlQueries.GetAllIdReport,
                        new { IdReport = id },
                        transaction: tran);

                if (findTemplate == null)
                {

                    var addArrayItem = new List<ExplanationTemplateMapping>();
                    var idMapping = new Dictionary<Guid, Guid>();


                    var findExplanationTemplateMapping = await connection.QueryAsync<ExplanationTemplateDetail>(ExplanationTemplateMappingSqlQueries.GetAllExplanationTemplateMappingDefaul, transaction: tran);
                    if (findExplanationTemplateMapping.Any())
                    {
                        foreach (var item in findExplanationTemplateMapping)
                        {
                            var newId = Guid.NewGuid();
                            idMapping[item.Id] = newId;

                            var newItem = new ExplanationTemplateMapping
                            {
                                Id = newId,
                                IdReport = id,
                                IdExplanationTemplate = item.IdExplanationTemplate,
                                IdParent = item.IdParent,
                                Name = item.Name,
                                Type = item.Type,
                                Index = item.Index,
                                Description = item.Description,
                                IndexCode = item.IndexCode,
                                RowType = item.RowType,
                                SubTable = item.SubTable

                            };

                            _auditService.ApplyAuditFieldsFromUser(newItem, user, true);
                            addArrayItem.Add(newItem);
                        }
                    }
                    foreach (var detail in addArrayItem)
                    {
                        if (detail.IdParent != null && idMapping.ContainsKey(detail.IdParent.Value))
                        {
                            detail.IdParent = idMapping[detail.IdParent.Value];
                        }
                    }

                    foreach (var item in addArrayItem)
                        await connection.ExecuteAsync(ExplanationTemplateMappingSqlQueries.QueryInsertExplanationTemplateMapping, item, transaction: tran);
                }




                tran.Commit();
                return new TemplateApi<ExplanationTemplateMappingDTO>(null, null, "Thao tác thành công!", true, 0, 0, 0, 0);
            }
            catch (Exception ex)
            {
                tran.Rollback();
                return new TemplateApi<ExplanationTemplateMappingDTO>(null, null, ex.Message, false, 0, 0, 0, 0);
            }
            finally
            {
                connection.Close();
            }
        }

        public async Task<TemplateApi<ExplanationTemplateMappingDTO>> DeleteExplanationTemplateMappingById(Guid id)
        {
            using IDbConnection connection = new SqlConnection(_configuration.GetConnectionString("DBConnection"));
            connection.Open();
            using var tran = connection.BeginTransaction();

            try
            {
                await connection.ExecuteAsync(ExplanationTemplateMappingSqlQueries.QueryDeleteById, new { Id = id }, transaction: tran);

                tran.Commit();

                return new TemplateApi<ExplanationTemplateMappingDTO>(null, null, "Thao tác thành công!", true, 0, 0, 0, 0);
            }
            catch (Exception ex)
            {
                tran.Rollback();
                return new TemplateApi<ExplanationTemplateMappingDTO>(null, null, ex.Message, false, 0, 0, 0, 0);
            }
        }



        public Task<TemplateApi<ExplanationTemplateMappingDTO>> GetAllAvailable(int pageNumber, int pageSize)
        {
            throw new NotImplementedException();
        }




        public Task<TemplateApi<ExplanationTemplateMappingDTO>> RemoveListAsync(List<Guid> ids, Guid idUserCurrent, string fullName)
        {
            throw new NotImplementedException();
        }

        public Task<TemplateApi<ExplanationTemplateMappingDTO>> UpdateAsync(ExplanationTemplateMappingDTO model, Guid idUserCurrent, string fullName)
        {
            throw new NotImplementedException();
        }

        #endregion
    }
}
