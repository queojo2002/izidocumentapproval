using Dapper;
using IZI.DA.Application.Dto.Args.BusinessPlan;
using IZI.DA.Application.Dto.DTOs.BusinessPlan;
using IZI.DA.Application.Interface.Interface.IRepositories.IBusinessPlan;
using IZI.DA.Application.Interface.Interface.IServices;
using IZI.DA.Application.Queries.Queries;
using IZI.DA.Application.Queries.Queries.BusinessPlan;
using IZI.DA.Application.Utilities.Utils;
using IZI.DA.Domain.Core.Entities;
using Mapster;
using Microsoft.Data.SqlClient;
using Microsoft.Extensions.Configuration;
using System.Data;

namespace IZI.DA.Application.Implement.Repositories.BusinessPlanRepository;

public class BusinessPlanRepository : IBusinessPlanRepository
{
    private readonly IConfiguration _configuration;
    private readonly IReferenceNumberService _referenceService;
    private readonly IAuditService _auditService;

    public BusinessPlanRepository(IConfiguration configuration, IReferenceNumberService referenceService, IAuditService auditService)
    {
        _configuration = configuration;
        _referenceService = referenceService;
        _auditService = auditService;
    }
    public Task<bool> ExistsAsync(Guid id)
    {
        throw new NotImplementedException();
    }

    public async Task<TemplateApi<BusinessPlanDetailsDTO>> GenerateBusinessPlan(GenerateBusinessPlanArgs args, Guid idUserCurrent, string fullName)
    {
        using IDbConnection connection = new SqlConnection(_configuration.GetConnectionString("DBConnection"));
        connection.Open();
        using var tran = connection.BeginTransaction();


        try
        {
            var fromDate = args.FromDate;
            var toDate = args.ToDate.AddDays(1);

            var foundTemplate = (await connection.QueryFirstOrDefaultAsync<BusinessPlanTemplate>(BusinessPlanTemplateSqlQueries.QueryGetById, new { Id = args.BusinessPlanTemplateId }, transaction: tran));

            if (foundTemplate == null)
            {
                throw new Exception("NOT_FOUND_TEMPLATE");
            }

            var allGeneralJournalDetails = (await connection.QueryAsync<GeneralJournalDetail>(GeneralJournalSqlQueries.GetAllDetails, transaction: tran)).ToList();

            allGeneralJournalDetails = allGeneralJournalDetails.Where(x => x.DateOfPeriod.Date >= fromDate.Date && x.DateOfPeriod.Date < toDate.Date).ToList();


            var businessPlanTemplateDetails = (await connection.QueryAsync<BusinessPlanTemplateDetail>(BusinessPlanTemplateDetailsSqlQueries.QueryGetByBusinessPlanTemplateId, new { BusinessPlanTemplateId = foundTemplate.Id }, transaction: tran)).ToList();

            if (!businessPlanTemplateDetails.Any())
            {
                throw new Exception("NOT_FOUND_TEMPLATE_DETAIL");
            }

            var businessPlanDetail = businessPlanTemplateDetails.Adapt<List<BusinessPlanDetailsDTO>>();

            foreach (var item in businessPlanDetail)
            {
                item.BusinessPlanTemplateDetailId = item.Id;
                item.BusinessPlanDetailMonthlyValues = GetMonthYearList(item.KhId, args.FromDate, args.ToDate, allGeneralJournalDetails);
                item.Total = 0;
                item.Average = 0;
            }



            tran.Commit();
            return new TemplateApi<BusinessPlanDetailsDTO>(null, businessPlanDetail.ToArray(), "Thao tác thành công!", true, 0, 0, 0, 0);
        }
        catch (Exception ex)
        {
            tran.Rollback();
            return new TemplateApi<BusinessPlanDetailsDTO>(null, null, ex.Message, false, 0, 0, 0, 0);
        }
        finally
        {
            connection.Close();
        }
    }

    public async Task<TemplateApi<BusinessPlanDTO>> GetAllAsync(int pageNumber, int pageSize)
    {
        using IDbConnection connection = new SqlConnection(_configuration.GetConnectionString("DBConnection"));
        connection.Open();

        var datas = (await connection.QueryAsync<BusinessPlan>(BusinessPlanSqlQueries.QueryGetAll)).ToList();

        return new Pagination().HandleGetAllRespond(pageNumber, pageSize, datas.Select(u => u.Adapt<BusinessPlanDTO>()), datas.Count);
    }

    public Task<TemplateApi<BusinessPlanDTO>> GetAllAvailable(int pageNumber, int pageSize)
    {
        throw new NotImplementedException();
    }

    public async Task<TemplateApi<BusinessPlanDTO>> GetByIdAsync(Guid id)
    {
        using IDbConnection connection = new SqlConnection(_configuration.GetConnectionString("DBConnection"));
        connection.Open();

        var data = await connection.QueryFirstOrDefaultAsync<BusinessPlan>(BusinessPlanSqlQueries.QueryGetById, new { Id = id });

        if (data != null)
        {
            List<BusinessPlanDetail> details = (await connection.QueryAsync<BusinessPlanDetail>(BusinessPlanDetailsSqlQueries.QueryGetByBusinessPlanId, new { BusinessPlanId = data.Id })).ToList();

            data.BusinessPlanDetails = details.OrderBy(x => x.Index).ToList();

            foreach (var detail in data.BusinessPlanDetails)
            {
                detail.BusinessPlanDetailMonthlyValues = (await connection.QueryAsync<BusinessPlanDetailMonthlyValue>(BusinessPlanDetailMonthlyValuesSqlQueries.QueryGetByBusinessPlanDetailId, new { BusinessPlanDetailId = detail.Id })).ToList();

                detail.BusinessPlanDetailMonthlyValues = detail.BusinessPlanDetailMonthlyValues.OrderBy(x => int.Parse(x.Year)).ThenBy(x => int.Parse(x.Month)).ToList();
            }
        }

        return new Pagination().HandleGetByIdRespond(data.Adapt<BusinessPlanDTO>());
    }

    public Task<TemplateApi<BusinessPlanDTO>> InsertAsync(BusinessPlanDTO model, Guid idUserCurrent, string fullName)
    {
        throw new NotImplementedException();
    }

    public async Task<TemplateApi<BusinessPlanDTO>> LockBusinessPlan(Guid id, Guid idUserCurrent, string fullName)
    {
        using IDbConnection connection = new SqlConnection(_configuration.GetConnectionString("DBConnection"));
        connection.Open();
        using var tran = connection.BeginTransaction();


        try
        {
            var businessPlan = await connection.QueryFirstOrDefaultAsync<BusinessPlan>(BusinessPlanSqlQueries.QueryGetById, new { Id = id }, transaction: tran);

            if (businessPlan == null)
            {
                throw new Exception("NOT_FOUND_ITEM");
            }
            businessPlan.IsBlocked = true;
            await connection.ExecuteAsync(BusinessPlanSqlQueries.QueryUpdate, businessPlan, transaction: tran);


            tran.Commit();
            return new TemplateApi<BusinessPlanDTO>(null, null, "Thao tác thành công!", true, 0, 0, 0, 0);
        }
        catch (Exception ex)
        {
            tran.Rollback();
            return new TemplateApi<BusinessPlanDTO>(null, null, ex.Message, false, 0, 0, 0, 0);
        }
        finally
        {
            connection.Close();
        }
    }

    public async Task<TemplateApi<BusinessPlanDTO>> RemoveListAsync(List<Guid> ids, Guid idUserCurrent, string fullName)
    {
        using IDbConnection connection = new SqlConnection(_configuration.GetConnectionString("DBConnection"));
        connection.Open();
        using var tran = connection.BeginTransaction();

        try
        {
            foreach (Guid id in ids)
            {
                var existingRecord = await connection.QueryFirstOrDefaultAsync<BusinessPlan>(BusinessPlanSqlQueries.QueryGetById, new { Id = id }, transaction: tran);

                if (existingRecord == null)
                    throw new Exception("Không tồn tại kế hoạch kinh doanh!");
                if (existingRecord.IsBlocked == true)
                    throw new Exception("Kế hoạch kinh doanh này đã bị khóa, không thể xóa!");

                var detailIds = (await connection.QueryAsync<Guid>(BusinessPlanDetailsSqlQueries.QueryGetIdsByBusinessPlanId, new { BusinessPlanId = id }, transaction: tran)).ToList();

                if (detailIds.Any())
                {
                    await connection.ExecuteAsync($"DELETE FROM BusinessPlanDetailMonthlyValues WHERE BusinessPlanDetailId IN @Ids", new { Ids = detailIds }, tran);
                    await connection.ExecuteAsync($"DELETE FROM BusinessPlanDetails WHERE BusinessPlanId = @BusinessPlanId", new { BusinessPlanId = id }, tran);
                }

                await connection.ExecuteAsync(BusinessPlanSqlQueries.QueryDeleteById, new { Id = id }, tran);

                var diary = new Diary()
                {
                    Id = Guid.NewGuid(),
                    Content = $"{fullName} đã xóa BusinessPlan (Id={id})",
                    UserId = idUserCurrent,
                    UserName = fullName,
                    DateCreate = DateTime.Now,
                    Title = "Xóa dữ liệu",
                    Operation = "Delete",
                    Table = "BusinessPlan",
                    IsSuccess = true,
                    WithId = id
                };

                await connection.ExecuteAsync(DiarySqlQueries.QuerySaveDiary, diary, tran);
            }

            tran.Commit();
            return new TemplateApi<BusinessPlanDTO>(null, null, "Thao tác thành công!", true, 0, 0, 0, 0);
        }
        catch (Exception ex)
        {
            tran.Rollback();
            return new TemplateApi<BusinessPlanDTO>(null, null, ex.Message, false, 0, 0, 0, 0);
        }
        finally
        {
            connection.Close();
        }
    }


    public async Task<TemplateApi<BusinessPlanDTO>> SaveBusinessPlan(SaveBusinessPlanArgs args, Guid idUserCurrent, string fullName)
    {
        using IDbConnection connection = new SqlConnection(_configuration.GetConnectionString("DBConnection"));
        connection.Open();
        using var tran = connection.BeginTransaction();


        try
        {
            var user = (await connection.QueryFirstOrDefaultAsync<User>(UserSqlQueries.UserById, new { Id = idUserCurrent }, transaction: tran));

            if (user == null)
            {
                throw new Exception($"User not found");
            }


            if (args.Id == Guid.Empty || args.Id == null)
            {

                var businessPlan = new BusinessPlan()
                {
                    Id = Guid.NewGuid(),
                    FromDate = args.FromDate,
                    ToDate = args.ToDate,
                    CompanyId = user.UnitId,
                    Name = args.Name ?? string.Empty,
                    Note = args.Note,
                    BusinessPlanTemplateId = args.BusinessPlanTemplateId,
                    IsBlocked = false,
                };
                businessPlan.ReferenceNumber = await _referenceService.GenerateAsync(connection, tran, "BusinessPlan", "BP");
                _auditService.ApplyAuditFieldsFromUser(businessPlan, user, true);
                await connection.ExecuteAsync(BusinessPlanSqlQueries.QueryInsert, businessPlan, transaction: tran);


                List<BusinessPlanDetail> businessPlanDetails = new List<BusinessPlanDetail>();
                List<BusinessPlanDetailMonthlyValue> businessPlanDetailMonthlyValueAll = new List<BusinessPlanDetailMonthlyValue>();

                int detailIndex = 0;

                foreach (var detailArg in args.BusinessPlanDetails)
                {
                    detailIndex++;

                    int nonZeroMonthCount = 0;
                    decimal monthlyValueTotal = 0m;
                    double averageCalculated = 0;

                    var detailEntity = detailArg.Adapt<BusinessPlanDetail>();
                    detailEntity.Id = Guid.NewGuid();
                    detailEntity.BusinessPlanId = businessPlan.Id;
                    detailEntity.BusinessPlanTemplateDetailId = detailArg.BusinessPlanTemplateDetailId;
                    _auditService.ApplyAuditFieldsFromUser(detailEntity, user, true);

                    foreach (var monthlyValueArg in detailArg.BusinessPlanDetailMonthlyValues)
                    {
                        var monthlyValueEntity = monthlyValueArg.Adapt<BusinessPlanDetailMonthlyValue>();
                        monthlyValueEntity.Id = Guid.NewGuid();
                        monthlyValueEntity.BusinessPlanDetailId = detailEntity.Id;
                        monthlyValueEntity.Month = monthlyValueArg.Month.Trim().Replace(" ", "");
                        monthlyValueEntity.Year = monthlyValueArg.Year.Trim().Replace(" ", "");

                        _auditService.ApplyAuditFieldsFromUser(monthlyValueEntity, user, true);
                        businessPlanDetailMonthlyValueAll.Add(monthlyValueEntity);

                        monthlyValueTotal += monthlyValueEntity.Value;
                        if (monthlyValueEntity.Value != 0)
                        {
                            nonZeroMonthCount++;
                        }
                    }


                    if (monthlyValueTotal != detailArg.Total)
                    {
                        throw new Exception($"TOTAL_NOT_MATCH at detail index {detailIndex} (IndexCode={detailArg.IndexCode})");
                    }
                    else if (nonZeroMonthCount > 0)
                    {
                        averageCalculated = (double)(monthlyValueTotal / nonZeroMonthCount);

                        averageCalculated = Math.Round(averageCalculated, 2, MidpointRounding.AwayFromZero);

                        if (averageCalculated != detailArg.Average)
                        {
                            throw new Exception($"AVERAGE_NOT_MATCH at detail index {detailIndex} (IndexCode={detailArg.IndexCode})");
                        }
                    }

                    businessPlanDetails.Add(detailEntity);
                }



                await connection.ExecuteAsync(BusinessPlanDetailsSqlQueries.QueryInsert, businessPlanDetails, transaction: tran);
                await connection.ExecuteAsync(BusinessPlanDetailMonthlyValuesSqlQueries.QueryInsert, businessPlanDetailMonthlyValueAll, transaction: tran);

            }
            else
            {
                var businessPlan = await connection.QueryFirstOrDefaultAsync<BusinessPlan>(BusinessPlanSqlQueries.QueryGetById, new { Id = args.Id }, transaction: tran);
                if (businessPlan == null)
                {
                    throw new Exception("NOT_FOUND_ITEM");
                }
                else if (businessPlan.IsBlocked)
                {
                    throw new Exception("BUSINESS_PLAN_IS_LOCKED");
                }

                businessPlan.Name = args.Name ?? string.Empty;
                businessPlan.Note = args.Note;
                businessPlan.BusinessPlanTemplateId = args.BusinessPlanTemplateId;

                _auditService.ApplyAuditFieldsFromUser(businessPlan, user, false);
                await connection.ExecuteAsync(BusinessPlanSqlQueries.QueryUpdate, businessPlan, transaction: tran);


                var findBusinessDetail = (await connection.QueryAsync<BusinessPlanDetail>(BusinessPlanDetailsSqlQueries.QueryGetByBusinessPlanId, new { BusinessPlanId = businessPlan.Id }, transaction: tran)).ToList();

                foreach (var item in findBusinessDetail)
                {
                    var findMonthlyValues = (await connection.QueryAsync<BusinessPlanDetailMonthlyValue>(BusinessPlanDetailMonthlyValuesSqlQueries.QueryGetByBusinessPlanDetailId, new { BusinessPlanDetailId = item.Id }, transaction: tran)).ToList();
                    if (findMonthlyValues.Any())
                    {
                        foreach (var monthlyValue in findMonthlyValues)
                        {
                            await connection.ExecuteAsync(BusinessPlanDetailMonthlyValuesSqlQueries.QueryDeleteById, new { Id = monthlyValue.Id }, transaction: tran);
                        }
                    }
                    await connection.ExecuteAsync(BusinessPlanDetailsSqlQueries.QueryDeleteById, new { Id = item.Id }, transaction: tran);
                }

                List<BusinessPlanDetail> businessPlanDetails = new List<BusinessPlanDetail>();
                List<BusinessPlanDetailMonthlyValue> businessPlanDetailMonthlyValueAll = new List<BusinessPlanDetailMonthlyValue>();
                int detailIndex = 0;

                foreach (var itemDetail in args.BusinessPlanDetails)
                {
                    detailIndex++;

                    int nonZeroMonthCount = 0;
                    decimal monthlyValueTotal = 0m;
                    double averageCalculated = 0;


                    var mapped = itemDetail.Adapt<BusinessPlanDetail>();
                    mapped.Id = Guid.NewGuid();
                    mapped.BusinessPlanId = businessPlan.Id;
                    _auditService.ApplyAuditFieldsFromUser(mapped, user, true);


                    foreach (var monthlyValue in itemDetail.BusinessPlanDetailMonthlyValues)
                    {
                        var monthlyValueEntity = monthlyValue.Adapt<BusinessPlanDetailMonthlyValue>();
                        monthlyValueEntity.Id = Guid.NewGuid();
                        monthlyValueEntity.BusinessPlanDetailId = mapped.Id;
                        _auditService.ApplyAuditFieldsFromUser(monthlyValueEntity, user, true);

                        businessPlanDetailMonthlyValueAll.Add(monthlyValueEntity);

                        monthlyValueTotal += monthlyValueEntity.Value;
                        if (monthlyValueEntity.Value != 0)
                        {
                            nonZeroMonthCount++;
                        }
                    }


                    if (monthlyValueTotal != itemDetail.Total)
                    {
                        throw new Exception($"TOTAL_NOT_MATCH at detail index {detailIndex} (IndexCode={itemDetail.IndexCode})");
                    }
                    else if (nonZeroMonthCount > 0)
                    {
                        averageCalculated = (double)(monthlyValueTotal / nonZeroMonthCount);

                        averageCalculated = Math.Round(averageCalculated, 2, MidpointRounding.AwayFromZero);

                        if (averageCalculated != itemDetail.Average)
                        {
                            throw new Exception($"AVERAGE_NOT_MATCH at detail index {detailIndex} (IndexCode={itemDetail.IndexCode})");
                        }
                    }

                    businessPlanDetails.Add(mapped);
                }

                await connection.ExecuteAsync(BusinessPlanDetailsSqlQueries.QueryInsert, businessPlanDetails, transaction: tran);
                await connection.ExecuteAsync(BusinessPlanDetailMonthlyValuesSqlQueries.QueryInsert, businessPlanDetailMonthlyValueAll, transaction: tran);
            }

            tran.Commit();
            return new TemplateApi<BusinessPlanDTO>(null, null, "Thao tác thành công!", true, 0, 0, 0, 0);
        }
        catch (Exception ex)
        {
            tran.Rollback();
            return new TemplateApi<BusinessPlanDTO>(null, null, ex.Message, false, 0, 0, 0, 0);
        }
        finally
        {
            connection.Close();
        }
    }

    public Task<TemplateApi<BusinessPlanDTO>> UpdateAsync(BusinessPlanDTO model, Guid idUserCurrent, string fullName)
    {
        throw new NotImplementedException();
    }

    private List<BusinessPlanDetailMonthlyValuesDTO> GetMonthYearList(Guid? khId, DateTimeOffset fromDate, DateTimeOffset toDate, IEnumerable<GeneralJournalDetail> allGeneralJournalDetails)
    {
        var result = new List<BusinessPlanDetailMonthlyValuesDTO>();

        // Bắt đầu từ ngày đầu tiên của tháng fromDate
        var current = new DateTime(fromDate.Year, fromDate.Month, 1);

        // So sánh đến ngày đầu tiên của tháng toDate
        var end = new DateTime(toDate.Year, toDate.Month, 1);
        var rd = new Random();

        while (current <= end)
        {
            result.Add(new BusinessPlanDetailMonthlyValuesDTO
            {
                Id = Guid.NewGuid(),
                Month = current.Month.ToString("D2"),
                Year = current.Year.ToString(),
                Value = allGeneralJournalDetails
                    .Where(x => x.KhId != null && khId == x.KhId && x.DateOfPeriod.Year == current.Year && x.DateOfPeriod.Month == current.Month)
                    .Sum(x => x.Amount)
            });

            current = current.AddMonths(1);
        }

        return result;
    }

}

