using Dapper;
using IZI.DA.Application.Dto.Args.BusinessPlan.Actual;
using IZI.DA.Application.Dto.DTOs.BusinessPlan;
using IZI.DA.Application.Dto.DTOs.BusinessPlan.Actual;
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

public class BusinessPlanActualRepository : IBusinessPlanActualRepository
{
    private readonly IConfiguration _configuration;
    private readonly IReferenceNumberService _referenceService;
    private readonly IAuditService _auditService;

    public BusinessPlanActualRepository(IConfiguration configuration, IReferenceNumberService referenceService, IAuditService auditService)
    {
        _configuration = configuration;
        _referenceService = referenceService;
        _auditService = auditService;
    }

    public Task<bool> ExistsAsync(Guid id)
    {
        throw new NotImplementedException();
    }

    public async Task<TemplateApi<BusinessPlanActualDTO>> GenerateBusinessPlanActual(GenerateBusinessPlanActualArgs args, Guid idUserCurrent, string fullName)
    {
        using IDbConnection connection = new SqlConnection(_configuration.GetConnectionString("DBConnection"));
        connection.Open();
        using var tran = connection.BeginTransaction();

        try
        {
            var plans = (await connection.QueryAsync<BusinessPlan>(BusinessPlanSqlQueries.QueryGetByIds, new { Ids = args.BusinessPlanIds }, transaction: tran)).ToList();

            if (plans == null || !plans.Any())
            {
                throw new Exception("Không tìm thấy Kế hoạch kinh doanh nào với các ID đã cung cấp.");
            }

            if (plans.Any(e => e.IsBlocked == false))
            {
                throw new Exception("Vui lòng khóa dữ liệu của tất cả Kế hoạch kinh doanh trước khi thực hiện thao tác này.");
            }

            var distinctTemplateIds = plans.Select(p => p.BusinessPlanTemplateId).Distinct().ToList();
            if (distinctTemplateIds.Count > 1)
            {
                throw new Exception("Các Kế hoạch kinh doanh phải sử dụng cùng một mẫu.");
            }

            var allGeneralJournalDetails = (await connection.QueryAsync<GeneralJournalDetail>(GeneralJournalSqlQueries.GetAllDetails, transaction: tran)).ToList();

            foreach (var data in plans)
            {
                List<BusinessPlanDetail> details = (await connection.QueryAsync<BusinessPlanDetail>(BusinessPlanDetailsSqlQueries.QueryGetByBusinessPlanId, new { BusinessPlanId = data.Id }, transaction: tran)).ToList();

                data.BusinessPlanDetails = details.OrderBy(x => x.Index).ToList();

                foreach (var detail in data.BusinessPlanDetails)
                {
                    detail.BusinessPlanDetailMonthlyValues = (await connection.QueryAsync<BusinessPlanDetailMonthlyValue>(BusinessPlanDetailMonthlyValuesSqlQueries.QueryGetByBusinessPlanDetailId, new { BusinessPlanDetailId = detail.Id }, transaction: tran)).ToList();

                    detail.BusinessPlanDetailMonthlyValues = detail.BusinessPlanDetailMonthlyValues.OrderBy(x => int.Parse(x.Year)).ThenBy(x => int.Parse(x.Month)).ToList();
                }
            }

            var planDtos = plans.Adapt<List<BusinessPlanDTO>>();
            BusinessPlanActualDTO merged = MergePlans(planDtos, allGeneralJournalDetails);


            return new TemplateApi<BusinessPlanActualDTO>(merged, null, "Tạo dữ liệu thành công", true, 0, 0, 0, 0);

        }
        catch (Exception ex)
        {
            tran.Rollback();
            return new TemplateApi<BusinessPlanActualDTO>(null, null, ex.Message, false, 0, 0, 0, 0);
        }
        finally
        {
            connection.Close();
        }
    }

    public async Task<TemplateApi<BusinessPlanActualDTO>> GetAllAsync(int pageNumber, int pageSize)
    {
        using IDbConnection connection = new SqlConnection(_configuration.GetConnectionString("DBConnection"));
        connection.Open();

        var datas = (await connection.QueryAsync<BusinessPlanActual>(BusinessPlanActualSqlQueries.QueryGetAll)).ToList();

        return new Pagination().HandleGetAllRespond(pageNumber, pageSize, datas.Select(u => u.Adapt<BusinessPlanActualDTO>()), datas.Count);
    }

    public Task<TemplateApi<BusinessPlanActualDTO>> GetAllAvailable(int pageNumber, int pageSize)
    {
        throw new NotImplementedException();
    }

    public async Task<TemplateApi<BusinessPlanActualDTO>> GetByIdAsync(Guid id)
    {
        using IDbConnection connection = new SqlConnection(_configuration.GetConnectionString("DBConnection"));
        connection.Open();

        var data = await connection.QueryFirstOrDefaultAsync<BusinessPlanActual>(BusinessPlanActualSqlQueries.QueryGetById, new { Id = id });

        if (data != null)
        {
            List<BusinessPlanActualDetail> details = (await connection.QueryAsync<BusinessPlanActualDetail>(BusinessPlanActualDetailsSqlQueries.QueryGetByBusinessPlanActualId, new { BusinessPlanActualId = data.Id })).ToList();

            data.BusinessPlanActualDetails = details.OrderBy(x => x.Index).ToList();

            foreach (var detail in data.BusinessPlanActualDetails)
            {
                detail.BusinessPlanActualDetailMonthlyValues = (await connection.QueryAsync<BusinessPlanActualDetailMonthlyValue>(BusinessPlanActualDetailMonthlyValuesSqlQueries.QueryGetByBusinessPlanActualDetailId, new { BusinessPlanActualDetailId = detail.Id })).ToList();
            }

            List<BusinessPlanActualMapping> mappingDetails = (await connection.QueryAsync<BusinessPlanActualMapping>(BusinessPlanActualMappingSqlQueries.QueryGetByBusinessPlanActualId, new { BusinessPlanActualId = data.Id })).ToList();

            data.BusinessPlanActualMappings = mappingDetails;
        }

        return new Pagination().HandleGetByIdRespond(data.Adapt<BusinessPlanActualDTO>());
    }

    public Task<TemplateApi<BusinessPlanActualDTO>> InsertAsync(BusinessPlanActualDTO model, Guid idUserCurrent, string fullName)
    {
        throw new NotImplementedException();
    }

    public async Task<TemplateApi<BusinessPlanActualDTO>> RemoveListAsync(List<Guid> ids, Guid idUserCurrent, string fullName)
    {
        using IDbConnection connection = new SqlConnection(_configuration.GetConnectionString("DBConnection"));
        connection.Open();
        using var tran = connection.BeginTransaction();

        try
        {
            foreach (Guid id in ids)
            {
                var existingRecord = await connection.QueryFirstOrDefaultAsync<BusinessPlanActual>(BusinessPlanActualSqlQueries.QueryGetById, new { Id = id }, transaction: tran);

                if (existingRecord == null)
                    throw new Exception("Không tồn tại kế hoạch kinh doanh thực tế!");
                if (existingRecord.IsBlocked == true)
                    throw new Exception("Kế hoạch kinh doanh thực tế này đã bị khóa, không thể xóa!");

                var detailIds = (await connection.QueryAsync<Guid>(BusinessPlanActualDetailsSqlQueries.QueryGetIdsByBusinessPlanActualId, new { BusinessPlanActualId = id }, transaction: tran)).ToList();

                if (detailIds.Any())
                {
                    await connection.ExecuteAsync("DELETE FROM BusinessPlanActualDetailMonthlyValues WHERE BusinessPlanActualDetailId IN @Ids", new { Ids = detailIds }, tran);
                    await connection.ExecuteAsync("DELETE FROM BusinessPlanActualDetails WHERE BusinessPlanActualId = @BusinessPlanActualId", new { BusinessPlanActualId = id }, tran);
                }

                await connection.ExecuteAsync(BusinessPlanActualMappingSqlQueries.QueryDeleteByActualId, new { BusinessPlanActualId = id }, tran);
                await connection.ExecuteAsync(BusinessPlanActualSqlQueries.QueryDeleteById, new { Id = id }, tran);

                var diary = new Diary()
                {
                    Id = Guid.NewGuid(),
                    Content = $"{fullName} đã xóa BusinessPlanActual (Id={id})",
                    UserId = idUserCurrent,
                    UserName = fullName,
                    DateCreate = DateTime.Now,
                    Title = "Xóa dữ liệu",
                    Operation = "Delete",
                    Table = "BusinessPlanActual",
                    IsSuccess = true,
                    WithId = id
                };

                await connection.ExecuteAsync(DiarySqlQueries.QuerySaveDiary, diary, tran);
            }

            tran.Commit();
            return new TemplateApi<BusinessPlanActualDTO>(null, null, "Thao tác thành công!", true, 0, 0, 0, 0);
        }
        catch (Exception ex)
        {
            tran.Rollback();
            return new TemplateApi<BusinessPlanActualDTO>(null, null, ex.Message, false, 0, 0, 0, 0);
        }
        finally
        {
            connection.Close();
        }
    }


    public Task<TemplateApi<BusinessPlanActualDTO>> UpdateAsync(BusinessPlanActualDTO model, Guid idUserCurrent, string fullName)
    {
        throw new NotImplementedException();
    }

    private BusinessPlanActualDTO MergePlans(List<BusinessPlanDTO> plans, IEnumerable<GeneralJournalDetail> allGeneralJournalDetails)
    {
        if (plans == null || !plans.Any()) return null;

        var minDate = plans.Min(p => p.FromDate);
        var maxDate = plans.Max(p => p.ToDate);

        var merged = new BusinessPlanActualDTO
        {
            Id = Guid.NewGuid(),
            FromDate = minDate,
            ToDate = maxDate,
        };

        var detailGroups = plans.SelectMany(p => p.BusinessPlanDetails).GroupBy(d => d.BusinessPlanTemplateDetailId);

        foreach (var group in detailGroups)
        {
            var mergedDetail = new BusinessPlanActualDetailsDTO
            {
                Id = Guid.NewGuid(),
                BusinessPlanTemplateDetailId = group.Key,
                Name = group.First().Name,
                IndexCode = group.First().IndexCode,
                Index = group.First().Index,
                IsTitle = group.First().IsTitle,
                IsBold = group.First().IsBold,
                PartOf = group.First().PartOf,
                KhId = group.First().KhId,
                UomId = group.First().UomId,
                VatRateId = group.First().VatRateId,
                IsDefault = group.First().IsDefault,
                IsUseKh = group.First().IsUseKh,
                IsInternalFormula = group.First().IsInternalFormula,
                InternalFormula = group.First().InternalFormula,
                Description = group.First().Description,
                BusinessPlanActualDetailMonthlyValues = new List<BusinessPlanActualDetailMonthlyValuesDTO>()
            };

            int index = 0;
            Random random = new Random();
            for (var date = new DateTime(minDate.Year, minDate.Month, 1);
                 date <= maxDate;
                 date = date.AddMonths(1))
            {
                decimal valueActual = 0;
                var khId = group.First().KhId;

                if (khId != null)
                {
                    valueActual = allGeneralJournalDetails
                    .Where(x => x.KhId != null && khId == x.KhId && x.DateOfPeriod.Year == date.Year && x.DateOfPeriod.Month == date.Month)
                    .Sum(x => x.Amount);
                }

                decimal sumValue = group
                    .SelectMany(d => d.BusinessPlanDetailMonthlyValues)
                    .Where(m => m.Year == date.Year.ToString() && m.Month == date.Month.ToString("D2"))
                    .Sum(m => m.Value);

                mergedDetail.BusinessPlanActualDetailMonthlyValues.Add(new BusinessPlanActualDetailMonthlyValuesDTO
                {
                    Id = Guid.NewGuid(),
                    BusinessPlanActualDetailId = mergedDetail.Id,
                    Year = date.Year.ToString(),
                    Month = date.Month.ToString("D2"),
                    Value = sumValue,
                    Title = "Plan",
                    Index = ++index
                });

                decimal percentValue = 0;

                if (sumValue == 0 && valueActual == 0)
                {
                    percentValue = 0;
                }
                else if (sumValue == valueActual)
                {
                    percentValue = 100;
                }
                else if (sumValue > 0 && valueActual > 0)
                {
                    if (valueActual > sumValue)
                    {
                        percentValue = -Math.Round((decimal)valueActual / sumValue * 100, 2);
                    }
                    else
                    {
                        percentValue = Math.Round((decimal)valueActual / sumValue * 100, 2);
                    }
                }

                mergedDetail.BusinessPlanActualDetailMonthlyValues.Add(new BusinessPlanActualDetailMonthlyValuesDTO
                {
                    Id = Guid.NewGuid(),
                    BusinessPlanActualDetailId = mergedDetail.Id,
                    Year = date.Year.ToString(),
                    Month = date.Month.ToString("D2"),
                    Value = percentValue,
                    Title = "%Plan/ Actual",
                    Index = ++index
                });

                mergedDetail.BusinessPlanActualDetailMonthlyValues.Add(new BusinessPlanActualDetailMonthlyValuesDTO
                {
                    Id = Guid.NewGuid(),
                    BusinessPlanActualDetailId = mergedDetail.Id,
                    Year = date.Year.ToString(),
                    Month = date.Month.ToString("D2"),
                    Value = valueActual,
                    Title = "Actual",
                    Index = ++index
                });
            }

            merged.BusinessPlanActualDetails.Add(mergedDetail);
        }

        return merged;
    }


    public async Task<TemplateApi<BusinessPlanActualDTO>> SaveBusinessPlanActual(SaveBusinessPlanActualArgs args, Guid idUserCurrent, string fullName)
    {
        using IDbConnection connection = new SqlConnection(_configuration.GetConnectionString("DBConnection"));
        connection.Open();
        using var tran = connection.BeginTransaction();


        try
        {

            var user = (await connection.QueryFirstOrDefaultAsync<User>(UserSqlQueries.UserById, new { Id = idUserCurrent }, transaction: tran));

            if (user == null)
            {
                throw new Exception("NOT_FOUND_USER");
            }

            var plans = (await connection.QueryAsync<BusinessPlan>(BusinessPlanSqlQueries.QueryGetByIds, new { Ids = args.BusinessPlanIds }, transaction: tran)).ToList();

            if (plans == null || !plans.Any())
            {
                throw new Exception("Không tìm thấy Kế hoạch kinh doanh nào với các ID đã cung cấp.");
            }

            if (plans.Any(e => e.IsBlocked == false))
            {
                throw new Exception("Vui lòng khóa dữ liệu của tất cả Kế hoạch kinh doanh trước khi thực hiện thao tác này.");
            }

            var distinctTemplateIds = plans.Select(p => p.BusinessPlanTemplateId).Distinct().ToList();
            if (distinctTemplateIds.Count > 1)
            {
                throw new Exception("Các Kế hoạch kinh doanh phải sử dụng cùng một mẫu.");
            }

            var allGeneralJournalDetails = (await connection.QueryAsync<GeneralJournalDetail>(GeneralJournalSqlQueries.GetAllDetails, transaction: tran)).ToList();


            foreach (var data in plans)
            {
                List<BusinessPlanDetail> details = (await connection.QueryAsync<BusinessPlanDetail>(BusinessPlanDetailsSqlQueries.QueryGetByBusinessPlanId, new { BusinessPlanId = data.Id }, transaction: tran)).ToList();

                data.BusinessPlanDetails = details.OrderBy(x => x.Index).ToList();

                foreach (var detail in data.BusinessPlanDetails)
                {
                    detail.BusinessPlanDetailMonthlyValues = (await connection.QueryAsync<BusinessPlanDetailMonthlyValue>(BusinessPlanDetailMonthlyValuesSqlQueries.QueryGetByBusinessPlanDetailId, new { BusinessPlanDetailId = detail.Id }, transaction: tran)).ToList();

                    detail.BusinessPlanDetailMonthlyValues = detail.BusinessPlanDetailMonthlyValues.OrderBy(x => int.Parse(x.Year)).ThenBy(x => int.Parse(x.Month)).ToList();
                }
            }

            var planDtos = plans.Adapt<List<BusinessPlanDTO>>();
            BusinessPlanActualDTO merged = MergePlans(planDtos, allGeneralJournalDetails);


            if (args.Id == Guid.Empty || args.Id == null)
            {

                var businessPlanActual = new BusinessPlanActual()
                {
                    Id = Guid.NewGuid(),
                    BusinessPlanTemplateId = args.BusinessPlanTemplateId,
                    FromDate = merged.FromDate,
                    ToDate = merged.ToDate,
                    CompanyId = user.UnitId,
                    Name = args.Name ?? string.Empty,
                    Note = args.Note,
                    IsBlocked = false,
                };
                businessPlanActual.ReferenceNumber = await _referenceService.GenerateAsync(connection, tran, "BusinessPlanActual", "BPA");
                _auditService.ApplyAuditFieldsFromUser(businessPlanActual, user, true);
                await connection.ExecuteAsync(BusinessPlanActualSqlQueries.QueryInsert, businessPlanActual, transaction: tran);

                foreach (var mapping in args.BusinessPlanIds)
                {
                    var mappingEntity = mapping.Adapt<BusinessPlanActualMapping>();
                    mappingEntity.Id = Guid.NewGuid();
                    mappingEntity.BusinessPlanActualId = businessPlanActual.Id;
                    mappingEntity.BusinessPlanId = mapping;
                    _auditService.ApplyAuditFieldsFromUser(mappingEntity, user, true);
                    await connection.ExecuteAsync(BusinessPlanActualMappingSqlQueries.QueryInsert, mappingEntity, transaction: tran);
                }


                List<BusinessPlanActualDetail> businessPlanActualDetails = new List<BusinessPlanActualDetail>();
                List<BusinessPlanActualDetailMonthlyValue> businessPlanActualDetailMonthlyValues = new List<BusinessPlanActualDetailMonthlyValue>();

                int detailIndex = 0;

                foreach (var detailArg in merged.BusinessPlanActualDetails)
                {
                    detailIndex++;

                    var dataArgs = args.BusinessPlanActualDetails.Where(e => e.BusinessPlanTemplateDetailId == detailArg.BusinessPlanTemplateDetailId).FirstOrDefault();
                    var detailEntity = detailArg.Adapt<BusinessPlanActualDetail>();
                    detailEntity.Id = Guid.NewGuid();
                    detailEntity.BusinessPlanActualId = businessPlanActual.Id;
                    detailEntity.VatRateId = dataArgs != null ? dataArgs.VatRateId : null;
                    detailEntity.UomId = dataArgs != null ? dataArgs.UomId : null;
                    detailEntity.Sddk = dataArgs != null ? dataArgs.Sddk : null;

                    _auditService.ApplyAuditFieldsFromUser(detailEntity, user, true);

                    foreach (var monthlyValueArg in detailArg.BusinessPlanActualDetailMonthlyValues)
                    {
                        var monthlyValueEntity = monthlyValueArg.Adapt<BusinessPlanActualDetailMonthlyValue>();
                        monthlyValueEntity.Id = Guid.NewGuid();
                        monthlyValueEntity.BusinessPlanActualDetailId = detailEntity.Id;
                        monthlyValueEntity.Month = monthlyValueArg.Month.Trim().Replace(" ", "");
                        monthlyValueEntity.Year = monthlyValueArg.Year.Trim().Replace(" ", "");

                        _auditService.ApplyAuditFieldsFromUser(monthlyValueEntity, user, true);
                        businessPlanActualDetailMonthlyValues.Add(monthlyValueEntity);
                    }
                    businessPlanActualDetails.Add(detailEntity);
                }

                await connection.ExecuteAsync(BusinessPlanActualDetailsSqlQueries.QueryInsert, businessPlanActualDetails, transaction: tran);
                await connection.ExecuteAsync(BusinessPlanActualDetailMonthlyValuesSqlQueries.QueryInsert, businessPlanActualDetailMonthlyValues, transaction: tran);

            }
            else
            {
                var businessPlanActual = await connection.QueryFirstOrDefaultAsync<BusinessPlanActual>(BusinessPlanActualSqlQueries.QueryGetById, new { Id = args.Id }, transaction: tran);
                if (businessPlanActual == null)
                {
                    throw new Exception("NOT_FOUND_ITEM");
                }
                else if (businessPlanActual.IsBlocked)
                {
                    throw new Exception("BUSINESS_PLAN_IS_LOCKED");
                }

                businessPlanActual.Name = args.Name ?? string.Empty;
                businessPlanActual.Note = args.Note;
                businessPlanActual.FromDate = merged.FromDate;
                businessPlanActual.ToDate = merged.ToDate;
                businessPlanActual.BusinessPlanTemplateId = args.BusinessPlanTemplateId;


                _auditService.ApplyAuditFieldsFromUser(businessPlanActual, user, false);
                await connection.ExecuteAsync(BusinessPlanActualSqlQueries.QueryUpdate, businessPlanActual, transaction: tran);
                await connection.ExecuteAsync(BusinessPlanActualMappingSqlQueries.QueryDeleteByActualId, new { BusinessPlanActualId = businessPlanActual.Id }, transaction: tran);

                foreach (var mapping in args.BusinessPlanIds)
                {
                    var mappingEntity = mapping.Adapt<BusinessPlanActualMapping>();
                    mappingEntity.Id = Guid.NewGuid();
                    mappingEntity.BusinessPlanActualId = businessPlanActual.Id;
                    mappingEntity.BusinessPlanId = mapping;
                    _auditService.ApplyAuditFieldsFromUser(mappingEntity, user, true);
                    await connection.ExecuteAsync(BusinessPlanActualMappingSqlQueries.QueryInsert, mappingEntity, transaction: tran);
                }

                var findDetail = (await connection.QueryAsync<BusinessPlanActualDetail>(BusinessPlanActualDetailsSqlQueries.QueryGetByBusinessPlanActualId, new { BusinessPlanActualId = businessPlanActual.Id }, transaction: tran)).ToList();

                foreach (var item in findDetail)
                {
                    var findMonthlyValues = (await connection.QueryAsync<BusinessPlanActualDetailMonthlyValue>(BusinessPlanActualDetailMonthlyValuesSqlQueries.QueryGetByBusinessPlanActualDetailId, new { BusinessPlanActualDetailId = item.Id }, transaction: tran)).ToList();
                    if (findMonthlyValues.Any())
                    {
                        foreach (var monthlyValue in findMonthlyValues)
                        {
                            await connection.ExecuteAsync(BusinessPlanActualDetailMonthlyValuesSqlQueries.QueryDeleteById, new { Id = monthlyValue.Id }, transaction: tran);
                        }
                    }
                    await connection.ExecuteAsync(BusinessPlanActualDetailsSqlQueries.QueryDeleteById, new { Id = item.Id }, transaction: tran);
                }

                List<BusinessPlanActualDetail> businessPlanActualDetails = new List<BusinessPlanActualDetail>();
                List<BusinessPlanActualDetailMonthlyValue> businessPlanActualDetailMonthlyValues = new List<BusinessPlanActualDetailMonthlyValue>();

                int detailIndex = 0;

                foreach (var detailArg in merged.BusinessPlanActualDetails)
                {
                    detailIndex++;

                    var dataArgs = args.BusinessPlanActualDetails.Where(e => e.BusinessPlanTemplateDetailId == detailArg.BusinessPlanTemplateDetailId).FirstOrDefault();
                    var mapped = detailArg.Adapt<BusinessPlanActualDetail>();
                    mapped.Id = Guid.NewGuid();
                    mapped.BusinessPlanActualId = businessPlanActual.Id;
                    mapped.BusinessPlanTemplateDetailId = detailArg.BusinessPlanTemplateDetailId;
                    mapped.VatRateId = dataArgs != null ? dataArgs.VatRateId : null;
                    mapped.UomId = dataArgs != null ? dataArgs.UomId : null;
                    mapped.Sddk = dataArgs != null ? dataArgs.Sddk : null;
                    _auditService.ApplyAuditFieldsFromUser(mapped, user, true);


                    foreach (var monthlyValue in detailArg.BusinessPlanActualDetailMonthlyValues)
                    {
                        var monthlyValueEntity = monthlyValue.Adapt<BusinessPlanActualDetailMonthlyValue>();
                        monthlyValueEntity.Id = Guid.NewGuid();
                        monthlyValueEntity.BusinessPlanActualDetailId = mapped.Id;
                        monthlyValueEntity.Month = monthlyValue.Month.Trim().Replace(" ", "");
                        monthlyValueEntity.Year = monthlyValue.Year.Trim().Replace(" ", "");
                        _auditService.ApplyAuditFieldsFromUser(monthlyValueEntity, user, true);
                        businessPlanActualDetailMonthlyValues.Add(monthlyValueEntity);
                    }

                    businessPlanActualDetails.Add(mapped);
                }

                await connection.ExecuteAsync(BusinessPlanActualDetailsSqlQueries.QueryInsert, businessPlanActualDetails, transaction: tran);
                await connection.ExecuteAsync(BusinessPlanActualDetailMonthlyValuesSqlQueries.QueryInsert, businessPlanActualDetailMonthlyValues, transaction: tran);
            }

            tran.Commit();
            return new TemplateApi<BusinessPlanActualDTO>(null, null, "Thao tác thành công!", true, 0, 0, 0, 0);
        }
        catch (Exception ex)
        {
            tran.Rollback();
            return new TemplateApi<BusinessPlanActualDTO>(null, null, ex.Message, false, 0, 0, 0, 0);
        }
        finally
        {
            connection.Close();
        }
    }

    public async Task<TemplateApi<BusinessPlanActualDTO>> LockBusinessPlanActual(Guid id, Guid idUserCurrent, string fullName)
    {
        using IDbConnection connection = new SqlConnection(_configuration.GetConnectionString("DBConnection"));
        connection.Open();
        using var tran = connection.BeginTransaction();


        try
        {
            var businessPlanActual = await connection.QueryFirstOrDefaultAsync<BusinessPlanActual>(BusinessPlanActualSqlQueries.QueryGetById, new { Id = id }, transaction: tran);

            if (businessPlanActual == null)
            {
                throw new Exception("NOT_FOUND_ITEM");
            }

            businessPlanActual.IsBlocked = true;
            await connection.ExecuteAsync(BusinessPlanActualSqlQueries.QueryUpdate, businessPlanActual, transaction: tran);


            tran.Commit();
            return new TemplateApi<BusinessPlanActualDTO>(null, null, "Thao tác thành công!", true, 0, 0, 0, 0);
        }
        catch (Exception ex)
        {
            tran.Rollback();
            return new TemplateApi<BusinessPlanActualDTO>(null, null, ex.Message, false, 0, 0, 0, 0);
        }
        finally
        {
            connection.Close();
        }
    }
}

