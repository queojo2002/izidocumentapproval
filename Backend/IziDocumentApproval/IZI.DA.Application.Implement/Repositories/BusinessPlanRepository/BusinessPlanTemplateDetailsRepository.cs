using Dapper;
using IZI.DA.Application.Dto.Args.BusinessPlan;
using IZI.DA.Application.Dto.DTOs.BusinessPlan;
using IZI.DA.Application.Dto.DTOs.Formula;
using IZI.DA.Application.Interface.Interface.IRepositories.IBusinessPlan;
using IZI.DA.Application.Interface.Interface.IServices;
using IZI.DA.Application.Queries.Queries.BusinessPlan;
using IZI.DA.Application.Queries.Queries.CashFlow;
using IZI.DA.Application.Utilities.Utils;
using IZI.DA.Domain.Core.Entities;
using Mapster;
using Microsoft.Data.SqlClient;
using Microsoft.Extensions.Configuration;
using Newtonsoft.Json;
using System.Data;

namespace IZI.DA.Application.Implement.Repositories.BusinessPlanRepository;

public class BusinessPlanTemplateDetailsRepository : IBusinessPlanTemplateDetailsRepository
{
    private readonly IConfiguration _configuration;
    private readonly IReferenceNumberService _referenceService;
    private readonly IAuditService _auditService;

    public BusinessPlanTemplateDetailsRepository(IConfiguration configuration, IReferenceNumberService referenceService, IAuditService auditService)
    {
        _configuration = configuration;
        _referenceService = referenceService;
        _auditService = auditService;
    }

    public Task<bool> ExistsAsync(Guid id)
    {
        throw new NotImplementedException();
    }

    public async Task<TemplateApi<BusinessPlanTemplateDetailsDTO>> GetAllAsync(int pageNumber, int pageSize)
    {
        using IDbConnection connection = new SqlConnection(_configuration.GetConnectionString("DBConnection"));
        connection.Open();

        var datas = (await connection.QueryAsync<BusinessPlanTemplateDetail>(BusinessPlanTemplateDetailsSqlQueries.QueryGetAll)).ToList();

        return new Pagination().HandleGetAllRespond(pageNumber, pageSize, datas.Select(u => u.Adapt<BusinessPlanTemplateDetailsDTO>()), datas.Count);
    }

    public Task<TemplateApi<BusinessPlanTemplateDetailsDTO>> GetAllAvailable(int pageNumber, int pageSize)
    {
        throw new NotImplementedException();
    }

    public async Task<TemplateApi<BusinessPlanTemplateDetailsDTO>> GetByIdAsync(Guid id)
    {
        using IDbConnection connection = new SqlConnection(_configuration.GetConnectionString("DBConnection"));
        connection.Open();

        var data = await connection.QueryFirstOrDefaultAsync<BusinessPlanTemplateDetail>(BusinessPlanTemplateDetailsSqlQueries.QueryGetById, new { Id = id });

        return new Pagination().HandleGetByIdRespond(data.Adapt<BusinessPlanTemplateDetailsDTO>());
    }

    public Task<TemplateApi<BusinessPlanTemplateDetailsDTO>> InsertAsync(BusinessPlanTemplateDetailsDTO model, Guid idUserCurrent, string fullName)
    {
        throw new NotImplementedException();
    }

    public async Task<TemplateApi<BusinessPlanTemplateDetailsDTO>> RemoveListAsync(List<Guid> ids, Guid idUserCurrent, string fullName)
    {
        using IDbConnection connection = new SqlConnection(_configuration.GetConnectionString("DBConnection"));
        connection.Open();
        using var tran = connection.BeginTransaction();

        try
        {
            foreach (Guid id in ids)
            {
                var findTemplateDetails = (await connection.QueryFirstOrDefaultAsync<BusinessPlanTemplateDetail>(BusinessPlanTemplateDetailsSqlQueries.QueryGetById, new { Id = id }, transaction: tran));

                if (findTemplateDetails == null)
                {
                    throw new Exception("CANNOT_FIND_TEMPLATE_DETAIL");
                }

                var findTemplate = (await connection.QueryFirstOrDefaultAsync<BusinessPlanTemplate>(BusinessPlanTemplateSqlQueries.QueryGetById, new { Id = findTemplateDetails.BusinessPlanTemplateId }, transaction: tran));

                if (findTemplate == null)
                {
                    throw new Exception("CANNOT_FIND_TEMPLATE");
                }
                else if (findTemplate.IsDefault)
                {
                    throw new Exception("CANNOT_DELETE_TEMPLATE_DETAIL_DEFAULT");
                }

                await connection.ExecuteAsync(CashFlowTemplateDetailSqlQueries.QueryDeleteById, new { Id = id }, transaction: tran);
            }

            tran.Commit();

            return new TemplateApi<BusinessPlanTemplateDetailsDTO>(null, null, "Thao tác thành công!", true, 0, 0, 0, 0);
        }
        catch (Exception ex)
        {
            tran.Rollback();
            return new TemplateApi<BusinessPlanTemplateDetailsDTO>(null, null, ex.Message, false, 0, 0, 0, 0);
        }
    }

    public Task<TemplateApi<BusinessPlanTemplateDetailsDTO>> UpdateAsync(BusinessPlanTemplateDetailsDTO model, Guid idUserCurrent, string fullName)
    {
        throw new NotImplementedException();
    }

    public async Task<TemplateApi<BusinessPlanTemplateDetailsDTO>> UpSertFormula(BusinessPlanTemplateDetailArgsV2 args, Guid idUserCurrent, string fullName)
    {
        using IDbConnection connection = new SqlConnection(_configuration.GetConnectionString("DBConnection"));
        connection.Open();
        using var tran = connection.BeginTransaction();


        try
        {
            var currentItem = (await connection.QueryFirstOrDefaultAsync<BusinessPlanTemplateDetail>(BusinessPlanTemplateDetailsSqlQueries.QueryGetById, new { Id = args.Id }, transaction: tran));

            if (currentItem == null)
            {
                throw new Exception("BUSINESS_PLAN_TEMPLATE_DETAILS_NOT_FOUND");
            }

            List<string> operationValid = new List<string> { "+", "-", "*", "/" };

            if (args.Details.Any(x => !operationValid.Contains(x.Operator)))
            {
                throw new Exception("OPERATOR_NOT_VALID");
            }

            var newReportList = new List<ReportFormulaDTO>();

            foreach (var itemLoop in args.Details)
            {
                var newReportFormulas = new ReportFormulaDTO();
                newReportFormulas.Id = itemLoop.FormulaId;
                newReportFormulas.Index = itemLoop.Index;
                newReportFormulas.Operator = itemLoop.Operator;
                newReportFormulas.FormulaId = itemLoop.FormulaId; // Id của BusinessPlanTemplateDetail
                newReportFormulas.FormulaName = itemLoop.FormulaName!;

                //var findDetails = (await connection.QueryFirstOrDefaultAsync<BusinessPlanTemplateDetail>(BusinessPlanTemplateDetailsSqlQueries.QueryGetById, new { Id = args.Id }, transaction: tran));

                //if (findDetails != null)
                //{
                //    newReportFormulas.FormulaName = findDetails.IndexCode!;
                //}
                newReportList.Add(newReportFormulas);
            }

            currentItem.InternalFormula = JsonConvert.SerializeObject(newReportList);

            await _auditService.SetAuditFields(currentItem, idUserCurrent, false);

            await connection.ExecuteAsync(BusinessPlanTemplateDetailsSqlQueries.QueryUpdate, currentItem, transaction: tran);



            tran.Commit();
            return new TemplateApi<BusinessPlanTemplateDetailsDTO>(null, null, "Thao tác thành công!", true, 0, 0, 0, 0);
        }
        catch (Exception ex)
        {
            tran.Rollback();
            return new TemplateApi<BusinessPlanTemplateDetailsDTO>(null, null, ex.Message, false, 0, 0, 0, 0);
        }
        finally
        {
            connection.Close();
        }
    }
}

