using Dapper;
using IZI.DA.Application.Dto.Args;
using IZI.DA.Application.Dto.DTOs;
using IZI.DA.Application.Dto.DTOs.AccountingBalanceSheet;
using IZI.DA.Application.Dto.DTOs.AccountingBalanceSheet.Template;
using IZI.DA.Application.Dto.DTOs.Custom;
using IZI.DA.Application.Dto.DTOs.Formula;
using IZI.DA.Application.Interface.Interface.IRepositories;
using IZI.DA.Application.Interface.Interface.IServices;
using IZI.DA.Application.Queries.Queries;
using IZI.DA.Application.Queries.Queries.Explanation;
using IZI.DA.Application.Utilities.Utils;
using IZI.DA.Domain.Core.Entities;
using IZI.DA.Domain.Kernel.Constans;
using IZI.DA.Domain.Kernel.Utils;
using Mapster;
using Microsoft.Data.SqlClient;
using Microsoft.Extensions.Configuration;
using Newtonsoft.Json;
using System.Data;
using System.Globalization;
using System.Threading.Channels;
using Formula = IZI.DA.Domain.Core.Entities.Formula;

namespace IZI.DA.Application.Implement.Repositories;

public class AccountingBalanceSheetRepository : IAccountingBalanceSheetRepository
{
    #region ===[ Private Members ]=============================================================

    private readonly IConfiguration _configuration;
    private readonly Channel<EmailMessage> _channel;
    private readonly IReferenceNumberService _referenceService;
    private readonly IAuditService _auditService;
    private readonly ICalcServices _calcServices;
    private readonly IExplanationTemplateMappingRepository _explanationTemplateMappingRepository;


    #endregion

    #region ===[ Constructor ]=================================================================

    public AccountingBalanceSheetRepository(IConfiguration configuration, Channel<EmailMessage> channel, IReferenceNumberService referenceService, IAuditService auditService, IExplanationTemplateMappingRepository explanationTemplateMappingRepository, ICalcServices calcServices)
    {
        _configuration = configuration;
        _channel = channel;
        _referenceService = referenceService;
        _auditService = auditService;
        _explanationTemplateMappingRepository = explanationTemplateMappingRepository;
        _calcServices = calcServices;
    }

    #endregion

    #region ===[ AccountingBalanceSheetRepository Methods ]==========================================

    public Task<bool> ExistsAsync(Guid id)
    {
        throw new NotImplementedException();
    }

    public async Task<TemplateApi<AccountingBalanceSheetDTO>> GetAllAsync(int pageNumber, int pageSize)
    {
        using IDbConnection connection = new SqlConnection(_configuration.GetConnectionString("DBConnection"));
        connection.Open();

        var datas = (await connection.QueryAsync<AccountingBalanceSheet>(AccountingBalanceSheetSqlQueries.QueryGetAll)).ToList();

        return new Pagination().HandleGetAllRespond(pageNumber, pageSize, datas.Select(u => u.Adapt<AccountingBalanceSheetDTO>()), datas.Count);

    }

    public async Task<TemplateApi<AccountingBalanceSheetDTO>> GetByIdAsync(Guid id)
    {
        using IDbConnection connection = new SqlConnection(_configuration.GetConnectionString("DBConnection"));
        connection.Open();

        var data = await connection.QueryFirstOrDefaultAsync<AccountingBalanceSheet>(AccountingBalanceSheetSqlQueries.QueryGetById, new { Id = id });

        if (data != null)
        {
            List<AccountingBalanceSheetDetail> details = (await connection.QueryAsync<AccountingBalanceSheetDetail>(AccountingBalanceSheetSqlQueries.QueryGetDetailsBySheetId, new { AccountingBalanceSheetId = data.Id })).ToList();

            data.AccountingBalanceSheetDetails = details;
        }

        return new Pagination().HandleGetByIdRespond(data.Adapt<AccountingBalanceSheetDTO>());
    }

    public async Task<TemplateApi<AccountingBalanceSheetTemplateDTO>> GetAccountingBalanceSheetTemplateById(Guid id)
    {
        using IDbConnection connection = new SqlConnection(_configuration.GetConnectionString("DBConnection"));
        connection.Open();

        var data = await connection.QueryFirstOrDefaultAsync<AccountingBalanceSheetTemplate>(AccountingBalanceSheetTemplatesSqlQueries.QueryGetById, new { Id = id });

        return new Pagination().HandleGetByIdRespond(data.Adapt<AccountingBalanceSheetTemplateDTO>());
    }

    public async Task<TemplateApi<AccountingBalanceSheetTemplateDTO>> GetListAccountingBalanceSheetTemplate(int pageNumber, int pageSize)
    {
        using IDbConnection connection = new SqlConnection(_configuration.GetConnectionString("DBConnection"));
        connection.Open();

        var datas = (await connection.QueryAsync<AccountingBalanceSheetTemplate>(AccountingBalanceSheetTemplatesSqlQueries.QueryGetAll)).ToList();

        foreach (var item in datas)
        {
            var details = (await connection.QueryAsync<AccountingBalanceSheetTemplateDetail>(AccountingBalanceSheetTemplatesSqlQueries.QueryGetDetailsByTemplateId, new { AccountingBalanceSheetTemplateId = item.Id })).ToList();

            item.AccountingBalanceSheetTemplateDetails = details;
        }

        return new Pagination().HandleGetAllRespond(pageNumber, pageSize, datas.Select(u => u.Adapt<AccountingBalanceSheetTemplateDTO>()), datas.Count);
    }

    public async Task<TemplateApi<AccountingBalanceSheetTemplateDetailDTO>> GetListAccountingBalanceSheetTemplateDetails(Guid accountingBalanceSheetTemplateId)
    {
        using IDbConnection connection = new SqlConnection(_configuration.GetConnectionString("DBConnection"));
        connection.Open();

        var datas = (await connection.QueryAsync<AccountingBalanceSheetTemplateDetail>(AccountingBalanceSheetTemplatesSqlQueries.QueryGetDetailsByTemplateId, new { AccountingBalanceSheetTemplateId = accountingBalanceSheetTemplateId })).ToList();

        return new Pagination().HandleGetAllRespond(0, 0, datas.Select(u => u.Adapt<AccountingBalanceSheetTemplateDetailDTO>()), datas.Count);
    }

    public async Task<TemplateApi<AccountingBalanceSheetTemplateDetailDTO>> GetListAccountingBalanceSheetTemplateDetailByType(Guid accountingBalanceSheetTemplateId, string type)
    {
        using IDbConnection connection = new SqlConnection(_configuration.GetConnectionString("DBConnection"));
        connection.Open();

        var datas = (await connection.QueryAsync<AccountingBalanceSheetTemplateDetail>(AccountingBalanceSheetTemplatesSqlQueries.QueryGetDetailsByTemplateIdAndType, new { AccountingBalanceSheetTemplateId = accountingBalanceSheetTemplateId, Type = type })).ToList();

        foreach (var item in datas)
        {
            if (item.IsInternalFormula)
            {
                if (!string.IsNullOrEmpty(item.InternalFormulaOpeningBalances))
                {
                    List<AccountingBalanceSheetTemplateDetailOpeningBalanceMappingDTO> accountingBalanceSheetTemplateDetailOpeningBalanceMappings = new List<AccountingBalanceSheetTemplateDetailOpeningBalanceMappingDTO>();

                    var parseData = JsonConvert.DeserializeObject<List<ReportFormulaDTO>>(item.InternalFormulaOpeningBalances);

                    foreach (var itemParseData in parseData!.OrderBy(x => x.Index).ToList())
                    {
                        var accountingBalanceSheetTemplateDetails = (await connection.QueryFirstOrDefaultAsync<AccountingBalanceSheetTemplateDetail>(AccountingBalanceSheetTemplatesSqlQueries.QueryGetDetailsById, new { Id = itemParseData.Id }));

                        if (accountingBalanceSheetTemplateDetails == null)
                        {
                            return new TemplateApi<AccountingBalanceSheetTemplateDetailDTO>(null, null, "Không tìm thấy dữ liệu ItemParseData !", false, 0, 0, 0, 0);
                        }

                        AccountingBalanceSheetTemplateDetailOpeningBalanceMappingDTO accountingBalanceSheetTemplateDetailOpeningBalanceMapping = new AccountingBalanceSheetTemplateDetailOpeningBalanceMappingDTO()
                        {
                            Id = itemParseData.Id != null ? itemParseData.Id.Value : itemParseData.FormulaId,
                            ReportFormulaId = itemParseData.Id != null ? itemParseData.Id.Value : itemParseData.FormulaId,
                            AccountingBalanceSheetTemplateDetailId = itemParseData.AccountingBalanceSheetTemplateDetailId != null ? itemParseData.AccountingBalanceSheetTemplateDetailId.Value : Guid.Empty,
                            ReportFormula = new ReportFormulaDTO()
                            {
                                Id = itemParseData.Id,
                                Index = itemParseData.Index,
                                Operator = itemParseData.Operator,
                                FormulaName = accountingBalanceSheetTemplateDetails.IndexCode + "." + accountingBalanceSheetTemplateDetails.Name,
                                FormulaId = itemParseData.FormulaId,
                                AccountingBalanceSheetTemplateDetailId = itemParseData.AccountingBalanceSheetTemplateDetailId
                            }
                        };

                        accountingBalanceSheetTemplateDetailOpeningBalanceMappings.Add(accountingBalanceSheetTemplateDetailOpeningBalanceMapping);
                    }

                    item.AccountingBalanceSheetTemplateDetailOpeningBalanceMappings = accountingBalanceSheetTemplateDetailOpeningBalanceMappings.Select(u => u.Adapt<AccountingBalanceSheetTemplateDetailOpeningBalanceMapping>()).ToList();
                }

                if (!string.IsNullOrEmpty(item.InternalFormulaClosingBalances))
                {
                    List<AccountingBalanceSheetTemplateDetailClosingBalanceMappingDTO> accountingBalanceSheetTemplateDetailClosingBalanceMappings = new List<AccountingBalanceSheetTemplateDetailClosingBalanceMappingDTO>();

                    var parseData = JsonConvert.DeserializeObject<List<ReportFormulaDTO>>(item.InternalFormulaClosingBalances);

                    foreach (var itemParseData in parseData!.OrderBy(x => x.Index).ToList())
                    {
                        var accountingBalanceSheetTemplateDetails = (await connection.QueryFirstOrDefaultAsync<AccountingBalanceSheetTemplateDetail>(AccountingBalanceSheetTemplatesSqlQueries.QueryGetDetailsById, new { Id = itemParseData.Id }));

                        //if (accountingBalanceSheetTemplateDetails == null)
                        //{
                        //    return new TemplateApi<AccountingBalanceSheetTemplateDetailDTO>(null, null, "Không tìm thấy dữ liệu ItemParseData !", false, 0, 0, 0, 0);
                        //}
                        if (accountingBalanceSheetTemplateDetails == null) continue;


                        AccountingBalanceSheetTemplateDetailClosingBalanceMappingDTO accountingBalanceSheetTemplateDetailOpeningBalanceMapping = new AccountingBalanceSheetTemplateDetailClosingBalanceMappingDTO()
                        {
                            Id = itemParseData.Id != null ? itemParseData.Id.Value : itemParseData.FormulaId,
                            ReportFormulaId = itemParseData.Id != null ? itemParseData.Id.Value : itemParseData.FormulaId,
                            AccountingBalanceSheetTemplateDetailId = itemParseData.AccountingBalanceSheetTemplateDetailId != null ? itemParseData.AccountingBalanceSheetTemplateDetailId.Value : Guid.Empty,
                            ReportFormula = new ReportFormulaDTO()
                            {
                                Id = itemParseData.Id,
                                Index = itemParseData.Index,
                                Operator = itemParseData.Operator,
                                FormulaName = accountingBalanceSheetTemplateDetails.IndexCode + "." + accountingBalanceSheetTemplateDetails.Name,
                                FormulaId = itemParseData.FormulaId,
                                AccountingBalanceSheetTemplateDetailId = itemParseData.AccountingBalanceSheetTemplateDetailId
                            }
                        };

                        accountingBalanceSheetTemplateDetailClosingBalanceMappings.Add(accountingBalanceSheetTemplateDetailOpeningBalanceMapping);
                    }

                    item.AccountingBalanceSheetTemplateDetailClosingBalanceMappings = accountingBalanceSheetTemplateDetailClosingBalanceMappings.Select(u => u.Adapt<AccountingBalanceSheetTemplateDetailClosingBalanceMapping>()).ToList();
                }
            }
            else
            {
                var findItemDetailOP = (await connection.QueryAsync<AccountingBalanceSheetTemplateDetailOpeningBalanceMapping>(AccountingBalanceSheetTemplatesSqlQueries.GetOpeningByDetailId, new { AccountingBalanceSheetTemplateDetailId = item.Id })).ToList();

                if (findItemDetailOP.Count > 0)
                {
                    foreach (var itemOP in findItemDetailOP)
                    {
                        var formula = (await connection.QueryFirstOrDefaultAsync<ReportFormula>(ReportFormulasSqlQueries.QueryGetById, new { Id = itemOP.ReportFormulaId }));
                        itemOP.ReportFormula = formula;
                    }
                }

                var findItemDetailClo = (await connection.QueryAsync<AccountingBalanceSheetTemplateDetailClosingBalanceMapping>(AccountingBalanceSheetTemplatesSqlQueries.GetClosingByDetailId, new { AccountingBalanceSheetTemplateDetailId = item.Id })).ToList();

                if (findItemDetailClo.Count > 0)
                {
                    foreach (var itemClo in findItemDetailClo)
                    {
                        var formula = (await connection.QueryFirstOrDefaultAsync<ReportFormula>(ReportFormulasSqlQueries.QueryGetById, new { Id = itemClo.ReportFormulaId }));
                        itemClo.ReportFormula = formula;
                    }
                }

                item.AccountingBalanceSheetTemplateDetailOpeningBalanceMappings = findItemDetailOP;
                item.AccountingBalanceSheetTemplateDetailClosingBalanceMappings = findItemDetailClo;
            }
        }

        return new Pagination().HandleGetAllRespond(0, 0, datas.Select(u => u.Adapt<AccountingBalanceSheetTemplateDetailDTO>()), datas.Count);
    }

    public Task<TemplateApi<AccountingBalanceSheetDTO>> GetAllAvailable(int pageNumber, int pageSize)
    {
        throw new NotImplementedException();
    }


    public async Task<TemplateApi<AccountingBalanceSheetDTO>> InsertAsync(AccountingBalanceSheetDTO model, Guid idUserCurrent, string fullName)
    {
        using IDbConnection connection = new SqlConnection(_configuration.GetConnectionString("DBConnection"));
        connection.Open();
        using var tran = connection.BeginTransaction();

        try
        {
            await _auditService.SetAuditFields(model, idUserCurrent, true);

            (DateTime curStart, DateTime curEnd) = GetCurrentRange(model.Filter!);

            List<AccountingBalanceSheetDetail> accountingBalanceSheetDetails = await CalculateAccountingBalanceSheetAsync(connection, tran, curStart, curEnd, model.AccountingBalanceSheetTemplateId.HasValue ? model.AccountingBalanceSheetTemplateId.Value : Guid.Empty, model.CompanyId);

            if (model.Id == Guid.Empty)
            {
                model.Id = Guid.NewGuid();
                model.ReferenceNumber = await _referenceService.GenerateAsync(connection, tran, "AccountingBalanceSheets", "ACCBS");
                model.IsDeleted = false;
                model.Status = "Manual";
                await connection.ExecuteAsync(AccountingBalanceSheetSqlQueries.QueryInsert, model, tran);
                await _explanationTemplateMappingRepository.CloneExplanationTemplateMapping(model.Id, idUserCurrent, fullName);

                var diary = new Diary()
                {
                    Id = Guid.NewGuid(),
                    Content = $"{fullName} đã thêm mới bảng AccountingBalanceSheet",
                    UserId = idUserCurrent,
                    UserName = fullName,
                    DateCreate = DateTime.Now,
                    Title = "Thêm mới CSDL",
                    Operation = "Create",
                    Table = "AccountingBalanceSheet",
                    IsSuccess = true,
                    WithId = model.Id
                };

                await connection.ExecuteAsync(DiarySqlQueries.QuerySaveDiary, diary, tran);
            }
            else
            {
                var check = await connection.QueryFirstOrDefaultAsync<AccountingBalanceSheet>(AccountingBalanceSheetSqlQueries.QueryGetById, new { Id = model.Id }, tran);

                if (check == null)
                {
                    tran.Rollback();
                    return new TemplateApi<AccountingBalanceSheetDTO>(null, null, "Dữ liệu không tồn tại !", false, 0, 0, 0, 0);
                }

                model.Status = "Manual";
                await _auditService.SetAuditFields(model, idUserCurrent, false);
                await connection.ExecuteAsync(AccountingBalanceSheetSqlQueries.QueryUpdate, model, tran);
                await connection.ExecuteAsync(AccountingBalanceSheetSqlQueries.QueryDeleteDetailsBySheetId, new { AccountingBalanceSheetId = model.Id }, tran);


                await _explanationTemplateMappingRepository.CloneExplanationTemplateMapping(model.Id, idUserCurrent, fullName);


                var diary = new Diary()
                {
                    Id = Guid.NewGuid(),
                    Content = $"{fullName} đã chỉnh sửa bảng AccountingBalanceSheet",
                    UserId = idUserCurrent,
                    UserName = fullName,
                    DateCreate = DateTime.Now,
                    Title = "Chỉnh sửa CSDL",
                    Operation = "Update",
                    Table = "AccountingBalanceSheet",
                    IsSuccess = true,
                    WithId = model.Id
                };

                await connection.ExecuteAsync(DiarySqlQueries.QuerySaveDiary, diary, tran);
            }

            int index = 1;

            foreach (var detail in accountingBalanceSheetDetails)
            {
                detail.Id = Guid.NewGuid();
                detail.AccountingBalanceSheetId = model.Id;
                detail.AccountingBalanceSheetTemplateDetailId = model.AccountingBalanceSheetTemplateId!.Value;
                detail.Index = index;
                await _auditService.SetAuditFields(detail, idUserCurrent, true);
                await connection.ExecuteAsync(AccountingBalanceSheetSqlQueries.QueryInsertDetails, detail, tran);

                index++;
            }

            tran.Commit();

            return new TemplateApi<AccountingBalanceSheetDTO>(null, null, "Thao tác thành công !", true, 0, 0, 0, 0);
        }
        catch (Exception)
        {
            tran.Rollback();
            throw;
        }
    }


    public Task<TemplateApi<AccountingBalanceSheetDTO>> UpdateAsync(AccountingBalanceSheetDTO model, Guid idUserCurrent, string fullName)
    {
        throw new NotImplementedException();
    }

    public async Task<TemplateApi<AccountingBalanceSheetDTO>> RemoveListAsync(List<Guid> ids, Guid idUserCurrent, string fullName)
    {
        using IDbConnection connection = new SqlConnection(_configuration.GetConnectionString("DBConnection"));
        connection.Open();
        using var tran = connection.BeginTransaction();

        try
        {
            foreach (Guid id in ids)
            {
                var existingRecord = await connection.QueryFirstOrDefaultAsync<AccountingBalanceSheet>(AccountingBalanceSheetSqlQueries.QueryGetById, new { Id = id }, transaction: tran);

                if (existingRecord == null)
                {
                    throw new Exception($"Không tồn tại bảng cân đối kế toán!");
                }
                else if (existingRecord.Status == "Auto")
                {
                    throw new Exception($"Bảng cân đối kế toán được tạo tự động, không thể xóa!");
                }

                await connection.ExecuteAsync(AccountingBalanceSheetSqlQueries.QueryDeleteById, new { Id = id }, tran);
                await connection.ExecuteAsync(AccountingBalanceSheetSqlQueries.QueryDeleteDetailByAccountingBalanceSheetId, new { AccountingBalanceSheetId = id }, tran);
                await connection.ExecuteAsync(ExplanationTemplateMappingSqlQueries.QueryDeleteByIdReport, new { IdReport = id }, transaction: tran);

                var diary = new Diary()
                {
                    Id = Guid.NewGuid(),
                    Content = $"{fullName} đã xóa bảng AccountingBalanceSheet (Id={id})",
                    UserId = idUserCurrent,
                    UserName = fullName,
                    DateCreate = DateTime.Now,
                    Title = "Xóa dữ liệu",
                    Operation = "Delete",
                    Table = "AccountingBalanceSheet",
                    IsSuccess = true,
                    WithId = id
                };

                await connection.ExecuteAsync(DiarySqlQueries.QuerySaveDiary, diary, tran);
            }

            tran.Commit();
            return new TemplateApi<AccountingBalanceSheetDTO>(null, null, "Thao tác thành công !", true, 0, 0, 0, 0);
        }
        catch (Exception ex)
        {
            tran.Rollback();
            return new TemplateApi<AccountingBalanceSheetDTO>(null, null, ex.Message, false, 0, 0, 0, 0);
        }
        finally
        {
            connection.Close();
        }
    }


    public async Task<TemplateApi<AccountingBalanceSheetTemplateDetailDTO>> GetFormulaOpeningBalanceByAccountingBalanceSheetTemplateDetailId(Guid accountingBalanceSheetTemplateDetailId)
    {
        using IDbConnection connection = new SqlConnection(_configuration.GetConnectionString("DBConnection"));
        connection.Open();

        var findItem = (await connection.QueryFirstOrDefaultAsync<AccountingBalanceSheetTemplateDetail>(AccountingBalanceSheetTemplatesSqlQueries.QueryGetDetailsById, new { Id = accountingBalanceSheetTemplateDetailId }));

        if (findItem == null)
        {
            return new TemplateApi<AccountingBalanceSheetTemplateDetailDTO>(null, null, "Không tìm thấy dữ liệu !", false, 0, 0, 0, 0);
        }

        if (findItem.IsInternalFormula)
        {
            if (!string.IsNullOrEmpty(findItem.InternalFormulaOpeningBalances) && findItem.IsInternalFormula == true)
            {
                var parseData = JsonConvert.DeserializeObject<List<ReportFormulaDTO>>(findItem.InternalFormulaOpeningBalances);

                findItem.AccountingBalanceSheetTemplateDetailOpeningBalanceMappings = parseData
                        .OrderBy(x => x.Index)
                        .Select(y => new AccountingBalanceSheetTemplateDetailOpeningBalanceMapping
                        {
                            Id = y.Id ?? y.FormulaId,
                            ReportFormulaId = y.Id ?? y.FormulaId,
                            AccountingBalanceSheetTemplateDetailId = y.AccountingBalanceSheetTemplateDetailId ?? Guid.Empty,
                            ReportFormula = new ReportFormula()
                            {
                                Id = y.Id ?? Guid.NewGuid(),
                                Index = y.Index,
                                Operator = y.Operator,
                                FormulaName = y.FormulaName,
                                FormulaId = y.FormulaId,
                                AccountingBalanceSheetTemplateDetailId = y.AccountingBalanceSheetTemplateDetailId
                            }
                        })
                        .ToList();
            }
        }
        else
        {
            var findItemDetailOP = (await connection.QueryAsync<AccountingBalanceSheetTemplateDetailOpeningBalanceMapping>(AccountingBalanceSheetTemplatesSqlQueries.GetOpeningByDetailId, new { AccountingBalanceSheetTemplateDetailId = accountingBalanceSheetTemplateDetailId })).ToList();

            if (findItemDetailOP.Count > 0)
            {
                foreach (var item in findItemDetailOP)
                {
                    var formula = (await connection.QueryFirstOrDefaultAsync<ReportFormula>(ReportFormulasSqlQueries.QueryGetById, new { Id = item.ReportFormulaId }));
                    item.ReportFormula = formula;
                }
            }

            findItem.AccountingBalanceSheetTemplateDetailOpeningBalanceMappings = findItemDetailOP;
        }


        return new Pagination().HandleGetByIdRespond(findItem.Adapt<AccountingBalanceSheetTemplateDetailDTO>());
    }

    public async Task<TemplateApi<AccountingBalanceSheetTemplateDetailDTO>> GetFormulaClosingBalanceByAccountingBalanceSheetTemplateDetailId(Guid accountingBalanceSheetTemplateDetailId)
    {
        using IDbConnection connection = new SqlConnection(_configuration.GetConnectionString("DBConnection"));
        connection.Open();

        var findItem = (await connection.QueryFirstOrDefaultAsync<AccountingBalanceSheetTemplateDetail>(AccountingBalanceSheetTemplatesSqlQueries.QueryGetDetailsById, new { Id = accountingBalanceSheetTemplateDetailId }));

        if (findItem == null)
        {
            return new TemplateApi<AccountingBalanceSheetTemplateDetailDTO>(null, null, "Không tìm thấy dữ liệu !", false, 0, 0, 0, 0);
        }

        if (!string.IsNullOrEmpty(findItem.InternalFormulaClosingBalances) && findItem.IsInternalFormula == true)
        {
            var parseData = JsonConvert.DeserializeObject<List<ReportFormulaDTO>>(findItem.InternalFormulaClosingBalances);

            findItem.AccountingBalanceSheetTemplateDetailClosingBalanceMappings = parseData
                    .OrderBy(x => x.Index)
                    .Select(y => new AccountingBalanceSheetTemplateDetailClosingBalanceMapping()
                    {
                        Id = y.Id != null ? y.Id.Value : Guid.Empty,
                        ReportFormulaId = y.Id != null ? y.Id.Value : Guid.Empty,
                        AccountingBalanceSheetTemplateDetailId = y.AccountingBalanceSheetTemplateDetailId != null ? y.AccountingBalanceSheetTemplateDetailId.Value : Guid.Empty,
                        ReportFormula = new ReportFormula()
                        {
                            Id = y.Id ?? Guid.NewGuid(),
                            Index = y.Index,
                            Operator = y.Operator,
                            FormulaName = y.FormulaName,
                            FormulaId = y.FormulaId,
                            AccountingBalanceSheetTemplateDetailId = y.AccountingBalanceSheetTemplateDetailId
                        }
                    }).ToList();
        }
        else
        {
            var findItemDetailClo = (await connection.QueryAsync<AccountingBalanceSheetTemplateDetailClosingBalanceMapping>(AccountingBalanceSheetTemplatesSqlQueries.GetClosingByDetailId, new { AccountingBalanceSheetTemplateDetailId = accountingBalanceSheetTemplateDetailId })).ToList();

            if (findItemDetailClo.Count > 0)
            {
                foreach (var item in findItemDetailClo)
                {
                    var formula = (await connection.QueryFirstOrDefaultAsync<ReportFormula>(ReportFormulasSqlQueries.QueryGetById, new { Id = item.ReportFormulaId }));
                    item.ReportFormula = formula;
                }
            }

            findItem.AccountingBalanceSheetTemplateDetailClosingBalanceMappings = findItemDetailClo;
        }



        return new Pagination().HandleGetByIdRespond(findItem.Adapt<AccountingBalanceSheetTemplateDetailDTO>());
    }

    public async Task<TemplateApi<AccountingBalanceSheetTemplateDetailDTO>> UpSertFormulaOpeningBalance(AccountingBalanceSheetTemplateDetailArgsV2 args, Guid idUserCurrent, string fullName)
    {
        using IDbConnection connection = new SqlConnection(_configuration.GetConnectionString("DBConnection"));
        connection.Open();
        using var tran = connection.BeginTransaction();


        try
        {
            var currentItem = (await connection.QueryFirstOrDefaultAsync<AccountingBalanceSheetTemplateDetail>(AccountingBalanceSheetTemplatesSqlQueries.QueryGetDetailsById, new { Id = args.Id }, transaction: tran));

            if (currentItem == null)
            {
                return new TemplateApi<AccountingBalanceSheetTemplateDetailDTO>(null, null, "Không tìm thấy dữ liệu !", false, 0, 0, 0, 0);
            }

            currentItem.IsInternalFormula = args.IsInternalFormula;

            if (args.IsInternalFormula)
            {
                var newReportList = new List<ReportFormulaDTO>();

                foreach (var itemLoop in args.Details)
                {
                    var newReportFormulas = new ReportFormulaDTO();
                    newReportFormulas.Id = itemLoop.FormulaId;
                    newReportFormulas.AccountingBalanceSheetTemplateDetailId = itemLoop.AccountingBalanceSheetTemplateDetailId;
                    newReportFormulas.Index = itemLoop.Index;
                    newReportFormulas.Operator = itemLoop.Operator;
                    newReportFormulas.FormulaId = itemLoop.FormulaId; // Id của AccountingBalanceSheetTemplateDetail
                    newReportFormulas.FormulaName = itemLoop.FormulaName!;

                    var findAccountBalanceSheetTemplateDetail = (await connection.QueryFirstOrDefaultAsync<AccountingBalanceSheetTemplateDetail>(AccountingBalanceSheetTemplatesSqlQueries.QueryGetDetailsById, new { Id = args.Id }, transaction: tran));

                    if (findAccountBalanceSheetTemplateDetail != null)
                    {
                        newReportFormulas.FormulaName = findAccountBalanceSheetTemplateDetail.IndexCode!;
                    }
                    newReportList.Add(newReportFormulas);
                }

                currentItem.InternalFormulaOpeningBalances = JsonConvert.SerializeObject(newReportList);

                await connection.ExecuteAsync(AccountingBalanceSheetTemplatesSqlQueries.QueryUpdateInternalFormulaOpeningBalances, currentItem, transaction: tran);

                await connection.ExecuteAsync(AccountingBalanceSheetTemplatesSqlQueries.QueryDeleteOpeningByDetailId, new { AccountingBalanceSheetTemplateDetailId = args.Id }, transaction: tran);
            }
            else
            {
                var findItem = (await connection.QueryAsync<AccountingBalanceSheetTemplateDetailOpeningBalanceMapping>(AccountingBalanceSheetTemplatesSqlQueries.GetOpeningByDetailId, new { AccountingBalanceSheetTemplateDetailId = args.Id }, transaction: tran)).ToList();

                if (findItem != null && findItem.Count > 0)
                {
                    await connection.ExecuteAsync(AccountingBalanceSheetTemplatesSqlQueries.QueryDeleteOpeningByDetailId, new { AccountingBalanceSheetTemplateDetailId = args.Id }, transaction: tran);
                }

                foreach (var itemLoop in args.Details)
                {
                    var findReportFormula = (await connection.QueryFirstOrDefaultAsync<Formula>(FormulaSqlQueries.QueryGetFormulaById, new { Id = itemLoop.FormulaId }, transaction: tran));

                    if (findReportFormula == null)
                    {
                        throw new Exception("FORMULA_ID_NOT_EXIST");
                    }

                    var newItemReportFormula = new ReportFormula();
                    newItemReportFormula.Id = Guid.NewGuid();
                    newItemReportFormula.FormulaId = findReportFormula.Id;
                    newItemReportFormula.FormulaName = findReportFormula.Name;
                    newItemReportFormula.ReportType = 1;
                    newItemReportFormula.Index = itemLoop.Index;
                    newItemReportFormula.Operator = itemLoop.Operator;

                    var findAccount = (await connection.QueryFirstOrDefaultAsync<FinancialAccount>(FinancialAccountSqlQueries.GetFinancialAccountById, new { Id = itemLoop.FinanceAccountId }, transaction: tran));
                    if (findAccount == null)
                    {
                        throw new Exception("FINANCE_ACCOUNT_ID_NOT_EXIST");
                    }

                    newItemReportFormula.FinanceAccountId = findAccount.Id;
                    newItemReportFormula.FinanceAccountNo = findAccount.AccountNo;
                    newItemReportFormula.FinanceAccountName = findAccount.AccountName;

                    var findContraAccount = (await connection.QueryFirstOrDefaultAsync<FinancialAccount>(FinancialAccountSqlQueries.GetFinancialAccountById, new { Id = itemLoop.ContraAccountId }, transaction: tran));
                    if (findContraAccount == null)
                    {
                        throw new Exception("FINANCE_ACCOUNT_ID_NOT_EXIST");
                    }

                    newItemReportFormula.ContraAccountId = findContraAccount.Id;
                    newItemReportFormula.ContraAccountNo = findContraAccount.AccountNo;
                    newItemReportFormula.ContraAccountName = findContraAccount.AccountName;

                    await _auditService.SetAuditFields(newItemReportFormula, idUserCurrent, true);
                    await connection.ExecuteAsync(ReportFormulasSqlQueries.QueryInsert, newItemReportFormula, transaction: tran);


                    var newMapping = new AccountingBalanceSheetTemplateDetailOpeningBalanceMapping();
                    newMapping.Id = Guid.NewGuid();
                    newMapping.AccountingBalanceSheetTemplateDetailId = currentItem.Id;
                    newMapping.ReportFormulaId = newItemReportFormula.Id;

                    await _auditService.SetAuditFields(newMapping, idUserCurrent, true);
                    await connection.ExecuteAsync(AccountingBalanceSheetTemplatesSqlQueries.QueryInsertOpening, newMapping, transaction: tran);
                }
            }


            tran.Commit();
            return new TemplateApi<AccountingBalanceSheetTemplateDetailDTO>(null, null, "Thao tác thành công!", true, 0, 0, 0, 0);
        }
        catch (Exception ex)
        {
            tran.Rollback();
            return new TemplateApi<AccountingBalanceSheetTemplateDetailDTO>(null, null, ex.Message, false, 0, 0, 0, 0);
        }
        finally
        {
            connection.Close();
        }
    }

    public async Task<TemplateApi<AccountingBalanceSheetTemplateDetailDTO>> UpSertFormulaClosingBalance(AccountingBalanceSheetTemplateDetailArgsV2 args, Guid idUserCurrent, string fullName)
    {
        using IDbConnection connection = new SqlConnection(_configuration.GetConnectionString("DBConnection"));
        connection.Open();
        using var tran = connection.BeginTransaction();


        try
        {
            var currentItem = (await connection.QueryFirstOrDefaultAsync<AccountingBalanceSheetTemplateDetail>(AccountingBalanceSheetTemplatesSqlQueries.QueryGetDetailsById, new { Id = args.Id }, transaction: tran));

            if (currentItem == null)
            {
                return new TemplateApi<AccountingBalanceSheetTemplateDetailDTO>(null, null, "Không tìm thấy dữ liệu !", false, 0, 0, 0, 0);
            }

            currentItem.IsInternalFormula = args.IsInternalFormula;

            if (args.IsInternalFormula)
            {
                var newReportList = new List<ReportFormulaDTO>();

                foreach (var itemLoop in args.Details)
                {
                    var newReportFormulas = new ReportFormulaDTO();
                    newReportFormulas.Id = itemLoop.FormulaId;
                    newReportFormulas.AccountingBalanceSheetTemplateDetailId = itemLoop.AccountingBalanceSheetTemplateDetailId;
                    newReportFormulas.Index = itemLoop.Index;
                    newReportFormulas.Operator = itemLoop.Operator;
                    newReportFormulas.FormulaId = itemLoop.FormulaId; // Id của AccountingBalanceSheetTemplateDetail
                    newReportFormulas.FormulaName = itemLoop.FormulaName!;

                    var findAccountBalanceSheetTemplateDetail = (await connection.QueryFirstOrDefaultAsync<AccountingBalanceSheetTemplateDetail>(AccountingBalanceSheetTemplatesSqlQueries.QueryGetDetailsById, new { Id = args.Id }, transaction: tran));

                    if (findAccountBalanceSheetTemplateDetail != null)
                    {
                        newReportFormulas.FormulaName = findAccountBalanceSheetTemplateDetail.IndexCode!;
                    }
                    newReportList.Add(newReportFormulas);
                }

                currentItem.InternalFormulaClosingBalances = JsonConvert.SerializeObject(newReportList);

                await connection.ExecuteAsync(AccountingBalanceSheetTemplatesSqlQueries.QueryUpdateInternalFormulaClosingBalances, currentItem, transaction: tran);

                await connection.ExecuteAsync(AccountingBalanceSheetTemplatesSqlQueries.QueryDeleteClosingByDetailId, new { AccountingBalanceSheetTemplateDetailId = args.Id }, transaction: tran);
            }
            else
            {
                var findItem = (await connection.QueryAsync<AccountingBalanceSheetTemplateDetailClosingBalanceMapping>(AccountingBalanceSheetTemplatesSqlQueries.GetClosingByDetailId, new { AccountingBalanceSheetTemplateDetailId = args.Id }, transaction: tran)).ToList();

                if (findItem != null && findItem.Count > 0)
                {
                    await connection.ExecuteAsync(AccountingBalanceSheetTemplatesSqlQueries.QueryDeleteClosingByDetailId, new { AccountingBalanceSheetTemplateDetailId = args.Id }, transaction: tran);
                }

                foreach (var itemLoop in args.Details)
                {
                    var findReportFormula = (await connection.QueryFirstOrDefaultAsync<Formula>(FormulaSqlQueries.QueryGetFormulaById, new { Id = itemLoop.FormulaId }, transaction: tran));

                    if (findReportFormula == null)
                    {
                        throw new Exception("FORMULA_ID_NOT_EXIST");
                    }

                    var newItemReportFormula = new ReportFormula();
                    newItemReportFormula.Id = Guid.NewGuid();
                    newItemReportFormula.FormulaId = findReportFormula.Id;
                    newItemReportFormula.FormulaName = findReportFormula.Name;
                    newItemReportFormula.ReportType = 1;
                    newItemReportFormula.Index = itemLoop.Index;
                    newItemReportFormula.Operator = itemLoop.Operator;

                    var findAccount = (await connection.QueryFirstOrDefaultAsync<FinancialAccount>(FinancialAccountSqlQueries.GetFinancialAccountById, new { Id = itemLoop.FinanceAccountId }, transaction: tran));
                    if (findAccount == null)
                    {
                        throw new Exception("FINANCE_ACCOUNT_ID_NOT_EXIST");
                    }

                    newItemReportFormula.FinanceAccountId = findAccount.Id;
                    newItemReportFormula.FinanceAccountNo = findAccount.AccountNo;
                    newItemReportFormula.FinanceAccountName = findAccount.AccountName;

                    var findContraAccount = (await connection.QueryFirstOrDefaultAsync<FinancialAccount>(FinancialAccountSqlQueries.GetFinancialAccountById, new { Id = itemLoop.ContraAccountId }, transaction: tran));
                    if (findContraAccount == null)
                    {
                        throw new Exception("FINANCE_ACCOUNT_ID_NOT_EXIST");
                    }

                    newItemReportFormula.ContraAccountId = findContraAccount.Id;
                    newItemReportFormula.ContraAccountNo = findContraAccount.AccountNo;
                    newItemReportFormula.ContraAccountName = findContraAccount.AccountName;

                    await _auditService.SetAuditFields(newItemReportFormula, idUserCurrent, true);
                    await connection.ExecuteAsync(ReportFormulasSqlQueries.QueryInsert, newItemReportFormula, transaction: tran);


                    var newMapping = new AccountingBalanceSheetTemplateDetailClosingBalanceMapping();
                    newMapping.Id = Guid.NewGuid();
                    newMapping.AccountingBalanceSheetTemplateDetailId = currentItem.Id;
                    newMapping.ReportFormulaId = newItemReportFormula.Id;

                    await _auditService.SetAuditFields(newMapping, idUserCurrent, true);
                    await connection.ExecuteAsync(AccountingBalanceSheetTemplatesSqlQueries.QueryInsertClosing, newMapping, transaction: tran);
                }
            }


            tran.Commit();
            return new TemplateApi<AccountingBalanceSheetTemplateDetailDTO>(null, null, "Thao tác thành công!", true, 0, 0, 0, 0);
        }
        catch (Exception ex)
        {
            tran.Rollback();
            return new TemplateApi<AccountingBalanceSheetTemplateDetailDTO>(null, null, ex.Message, false, 0, 0, 0, 0);
        }
        finally
        {
            connection.Close();
        }
    }

    public async Task<TemplateApi<AccountingBalanceSheetTemplateDTO>> UpSertAccountingBalanceSheetTemplate(AccountingBalanceSheetTemplateArgs args, Guid idUserCurrent, string fullName)
    {
        using IDbConnection connection = new SqlConnection(_configuration.GetConnectionString("DBConnection"));
        connection.Open();
        using var tran = connection.BeginTransaction();

        List<string> defaultTemplate = new List<string>()
        {
            CONST.ACCOUNT_BALANCE_SHEET_TEMPLATE_TYPE.NGUON_VON,
            CONST.ACCOUNT_BALANCE_SHEET_TEMPLATE_TYPE.TAI_SAN,
            CONST.ACCOUNT_BALANCE_SHEET_TEMPLATE_TYPE.CHI_TIEU
        };

        try
        {
            var findAccountBalanceSheetTemplate = (await connection.QueryFirstOrDefaultAsync<AccountingBalanceSheetTemplate>(AccountingBalanceSheetTemplatesSqlQueries.QueryGetById, new { Id = args.Id }, transaction: tran));

            if (findAccountBalanceSheetTemplate == null)
            {
                throw new Exception("CANNOT_FIND_ACCOUNT_BALANCE_SHEET_TEMPLATE");
            }
            else if (findAccountBalanceSheetTemplate.IsDefault)
            {
                throw new Exception("CANNOT_UPSERT_BALANCE_SHEET_TEMPLATE_DEFAULT");
            }
            else if (!string.IsNullOrEmpty(args.Name))
            {
                findAccountBalanceSheetTemplate.Name = args.Name;

                await _auditService.SetAuditFields(findAccountBalanceSheetTemplate, idUserCurrent, false);

                await connection.ExecuteAsync(AccountingBalanceSheetTemplatesSqlQueries.QueryUpdate, findAccountBalanceSheetTemplate, transaction: tran);
            }

            var findAccountBalanceSheetTemplateDetail = (await connection.QueryAsync<AccountingBalanceSheetTemplateDetail>(AccountingBalanceSheetTemplatesSqlQueries.QueryGetDetailsByTemplateId, new { AccountingBalanceSheetTemplateId = findAccountBalanceSheetTemplate.Id }, transaction: tran)).ToList();

            foreach (var item in args.AccountingBalanceSheetTemplateDetail)
            {
                if (item.Id == null)
                {
                    if (item.Index == 0)
                    {
                        throw new Exception($"{item.IndexCode} - {item.Name} => INDEX IS REQUIRED");
                    }

                    var newItem = new AccountingBalanceSheetTemplateDetail();
                    newItem.Id = Guid.NewGuid();
                    newItem.Index = item.Index;
                    newItem.AccountingBalanceSheetTemplateId = findAccountBalanceSheetTemplate.Id;
                    newItem.IndexCode = item.IndexCode;
                    newItem.Type = args.Type;
                    newItem.Name = item.Name;
                    newItem.PartOf = item.PartOf;
                    newItem.IsBold = item.IsBold;
                    newItem.MaSo = item.MaSo;
                    newItem.IsInternalFormula = item.IsInternalFormula;
                    newItem.ExplanationDetailName = item.ExplanationDetailName;
                    await _auditService.SetAuditFields(newItem, idUserCurrent, true);

                    await connection.ExecuteAsync(AccountingBalanceSheetTemplatesSqlQueries.QueryInsertDetails, newItem, transaction: tran);
                }
                else
                {
                    var findCurrentItem = findAccountBalanceSheetTemplateDetail == null
                        ? new AccountingBalanceSheetTemplateDetail() { }
                        : (await connection.QueryFirstOrDefaultAsync<AccountingBalanceSheetTemplateDetail>(AccountingBalanceSheetTemplatesSqlQueries.QueryGetDetailsById, new { Id = item.Id }, transaction: tran));
                    if (findCurrentItem == null)
                    {
                        throw new Exception("CANNOT_FIND_EXPLANATION_TEMPLATE");
                    }

                    findCurrentItem.Name = item.Name;
                    findCurrentItem.Index = item.Index;
                    findCurrentItem.IndexCode = item.IndexCode;
                    findCurrentItem.PartOf = item.PartOf;
                    findCurrentItem.IsBold = item.IsBold;
                    findCurrentItem.MaSo = item.MaSo;
                    findCurrentItem.IsInternalFormula = item.IsInternalFormula;
                    findCurrentItem.ExplanationDetailName = item.ExplanationDetailName;
                    await _auditService.SetAuditFields(findCurrentItem, idUserCurrent, false);

                    await connection.ExecuteAsync(AccountingBalanceSheetTemplatesSqlQueries.QueryUpdateDetails, findCurrentItem, transaction: tran);
                }
            }

            tran.Commit();
            return new TemplateApi<AccountingBalanceSheetTemplateDTO>(null, null, "Thao tác thành công!", true, 0, 0, 0, 0);
        }
        catch (Exception ex)
        {
            tran.Rollback();
            return new TemplateApi<AccountingBalanceSheetTemplateDTO>(null, null, ex.Message, false, 0, 0, 0, 0);
        }
        finally
        {
            connection.Close();
        }
    }

    public async Task<TemplateApi<AccountingBalanceSheetTemplateDetailDTO>> DeleteAccountingBalanceSheetTemplateByDetailId(Guid id)
    {
        using IDbConnection connection = new SqlConnection(_configuration.GetConnectionString("DBConnection"));
        connection.Open();
        using var tran = connection.BeginTransaction();

        try
        {
            await connection.ExecuteAsync(AccountingBalanceSheetTemplatesSqlQueries.QueryDeleteDetailsById, new { Id = id }, transaction: tran);

            tran.Commit();

            return new TemplateApi<AccountingBalanceSheetTemplateDetailDTO>(null, null, "Thao tác thành công!", true, 0, 0, 0, 0);
        }
        catch (Exception ex)
        {
            tran.Rollback();
            return new TemplateApi<AccountingBalanceSheetTemplateDetailDTO>(null, null, ex.Message, false, 0, 0, 0, 0);
        }
    }

    public async Task<TemplateApi<ArrayResultDTO>> GenerateAccountingBalanceSheet(GenerateAccountingBalanceSheetArgs args, Guid idUserCurrent, string fullName)
    {
        using IDbConnection connection = new SqlConnection(_configuration.GetConnectionString("DBConnection"));
        connection.Open();
        using var tran = connection.BeginTransaction();

        try
        {
            List<AccountingBalanceSheetDetail> listAccountingBalanceSheetDetail = await CalculateAccountingBalanceSheetAsync(connection, tran, args.StartDate!.Value, args.EndDate!.Value, args.AccountingBalanceSheetTemplateId, args.CompanyId);

            ArrayResultDTO arrayResultDTO = new ArrayResultDTO()
            {
                Count = listAccountingBalanceSheetDetail.Count,
                Data = listAccountingBalanceSheetDetail
            };

            tran.Commit();
            return new TemplateApi<ArrayResultDTO>(arrayResultDTO, null, "Thao tác thành công!", true, 0, 0, 0, 0);
        }
        catch (Exception ex)
        {
            tran.Rollback();
            return new TemplateApi<ArrayResultDTO>(null, null, ex.Message, false, 0, 0, 0, 0);
        }
    }

    public async Task<Dictionary<string, dynamic>> GetAccountingBalanceSheetData(DateTime fromDate, DateTime toDate, Guid idUserCurrent, Guid? departmentId = null)
    {
        using IDbConnection connection = new SqlConnection(_configuration.GetConnectionString("DBConnection"));
        connection.Open();
        using var tran = connection.BeginTransaction();

        try
        {
            var accountingBalanceSheetTemplates = await connection.QueryAsync<AccountingBalanceSheetTemplate>(AccountingBalanceSheetTemplatesSqlQueries.QueryGetAll, transaction: tran);

            var accountingBalanceSheetTemplate = accountingBalanceSheetTemplates.Where(e => e.IsDefault).FirstOrDefault();

            if (accountingBalanceSheetTemplate == null)
            {
                throw new Exception("Không tìm thấy mẫu bảng cân đối kế toán.");
            }

            List<AccountingBalanceSheetDetail> accountingBalanceSheetDetails = await CalculateAccountingBalanceSheetAsync(connection, tran, fromDate, toDate, accountingBalanceSheetTemplate.Id, null);

            var user = await connection.QueryFirstOrDefaultAsync<User>(
               UserSqlQueries.UserById,
               new { Id = idUserCurrent },
               transaction: tran
           );

            var unit = await connection.QueryFirstOrDefaultAsync<Unit>(
                UnitSqlQueries.GetByIdUnit,
                new { Id = user.UnitId },
                transaction: tran
            );

            if (accountingBalanceSheetDetails == null || !accountingBalanceSheetDetails.Any())
            {
                throw new Exception("Không tìm thấy chi tiết bảng cân đối kế toán.");
            }

            var accountingBalanceSheetDetailsExportData_TS = new List<Dictionary<string, object>>();
            var accountingBalanceSheetDetailsExportData_NV = new List<Dictionary<string, object>>();
            var accountingBalanceSheetDetailsExportData_CT = new List<Dictionary<string, object>>();


            if (!accountingBalanceSheetDetails.Where(e => e.Type == CONST.ACCOUNT_BALANCE_SHEET_TEMPLATE_TYPE.TAI_SAN).Any())
            {
                accountingBalanceSheetDetailsExportData_TS.Add(new Dictionary<string, object>
                {
                    { "TS_Name", "" },
                    { "TS_MaSo", "" },
                    { "TS_ThuyetMinh", "" },
                    { "TS_SoCuoiNam", "" },
                    { "TS_SoDauNam", "" }
                });
            }
            else
            {
                foreach (var detail in accountingBalanceSheetDetails.Where(e => e.Type == CONST.ACCOUNT_BALANCE_SHEET_TEMPLATE_TYPE.TAI_SAN))
                {
                    accountingBalanceSheetDetailsExportData_TS.Add(new Dictionary<string, object>
                    {
                        { "TS_Name", detail.IndexName + ". " + detail.Name! },
                        { "TS_MaSo", detail.MaSo! },
                        { "TS_ThuyetMinh", detail.ExplanationDetailName! },
                        { "TS_SoCuoiNam", detail.ClosingBalances.HasValue ? (detail.ClosingBalances < 0 ? $"({Math.Abs(detail.ClosingBalances.Value).ToString("N0", new CultureInfo("vi-VN"))})" : detail.ClosingBalances.Value.ToString("N0", new CultureInfo("vi-VN"))) : string.Empty},
                        { "TS_SoDauNam", detail.OpeningBalance.HasValue ? (detail.OpeningBalance < 0 ? $"({Math.Abs(detail.OpeningBalance.Value).ToString("N0", new CultureInfo("vi-VN"))})" : detail.OpeningBalance.Value.ToString("N0", new CultureInfo("vi-VN"))) : string.Empty}
                    });
                }
            }

            if (!accountingBalanceSheetDetails.Where(e => e.Type == CONST.ACCOUNT_BALANCE_SHEET_TEMPLATE_TYPE.CHI_TIEU).Any())
            {
                accountingBalanceSheetDetailsExportData_CT.Add(new Dictionary<string, object>
                {
                    { "CT_Name", "" },
                    { "CT_MaSo", "" },
                    { "CT_ThuyetMinh", "" },
                    { "CT_SoCuoiNam", "" },
                    { "CT_SoDauNam", "" }
                });
            }
            else
            {
                foreach (var detail in accountingBalanceSheetDetails.Where(e => e.Type == CONST.ACCOUNT_BALANCE_SHEET_TEMPLATE_TYPE.CHI_TIEU))
                {
                    accountingBalanceSheetDetailsExportData_CT.Add(new Dictionary<string, object>
                    {
                        { "CT_Name", detail.IndexName + ". " + detail.Name! },
                        { "CT_MaSo", detail.MaSo! },
                        { "CT_ThuyetMinh", detail.ExplanationDetailName! },
                        { "CT_SoCuoiNam", detail.ClosingBalances.HasValue ? (detail.ClosingBalances < 0 ? $"({Math.Abs(detail.ClosingBalances.Value).ToString("N0", new CultureInfo("vi-VN"))})" : detail.ClosingBalances.Value.ToString("N0", new CultureInfo("vi-VN"))) : string.Empty},
                        { "CT_SoDauNam", detail.OpeningBalance.HasValue ? (detail.OpeningBalance < 0 ? $"({Math.Abs(detail.OpeningBalance.Value).ToString("N0", new CultureInfo("vi-VN"))})" : detail.OpeningBalance.Value.ToString("N0", new CultureInfo("vi-VN"))) : string.Empty}
                    });

                }
            }


            if (!accountingBalanceSheetDetails.Where(e => e.Type == CONST.ACCOUNT_BALANCE_SHEET_TEMPLATE_TYPE.NGUON_VON).Any())
            {
                accountingBalanceSheetDetailsExportData_NV.Add(new Dictionary<string, object>
                {
                    { "NV_Name", "" },
                    { "NV_MaSo", "" },
                    { "NV_ThuyetMinh", "" },
                    { "NV_SoCuoiNam", "" },
                    { "NV_SoDauNam", "" }
                });
            }
            else
            {
                foreach (var detail in accountingBalanceSheetDetails.Where(e => e.Type == CONST.ACCOUNT_BALANCE_SHEET_TEMPLATE_TYPE.NGUON_VON))
                {
                    accountingBalanceSheetDetailsExportData_NV.Add(new Dictionary<string, object>
                    {
                        { "NV_Name", detail.IndexName + ". " + detail.Name! },
                        { "NV_MaSo", detail.MaSo! },
                        { "NV_ThuyetMinh", detail.ExplanationDetailName! },
                        { "NV_SoCuoiNam", detail.ClosingBalances.HasValue ? (detail.ClosingBalances < 0 ? $"({Math.Abs(detail.ClosingBalances.Value).ToString("N0", new CultureInfo("vi-VN"))})" : detail.ClosingBalances.Value.ToString("N0", new CultureInfo("vi-VN"))) : string.Empty},
                        { "NV_SoDauNam", detail.OpeningBalance.HasValue ? (detail.OpeningBalance < 0 ? $"({Math.Abs(detail.OpeningBalance.Value).ToString("N0", new CultureInfo("vi-VN"))})" : detail.OpeningBalance.Value.ToString("N0", new CultureInfo("vi-VN"))) : string.Empty}
                    });
                }
            }

            var exportData = new Dictionary<string, dynamic>
            {
                { "CompanyName", unit?.UnitName ?? string.Empty },
                { "CompanyAddress", string.Empty },
                { "Table_TS", accountingBalanceSheetDetailsExportData_TS },
                { "Table_NV", accountingBalanceSheetDetailsExportData_NV },
                { "Table_CT", accountingBalanceSheetDetailsExportData_CT },
                { "Day", DateTime.Now.Day },
                { "Month", DateTime.Now.Month },
                { "Year", DateTime.Now.Year },
                { "Type", "Năm " + fromDate.Year }
            };

            return exportData;
        }
        catch (Exception)
        {
            tran.Rollback();
            throw;
        }
    }


    public async Task<TemplateApi<AccountingBalanceSheetTemplateDTO>> CloneAccountingBalanceSheetTemplate(Guid id, Guid idUserCurrent, string fullName)
    {
        using IDbConnection connection = new SqlConnection(_configuration.GetConnectionString("DBConnection"));
        connection.Open();
        using var tran = connection.BeginTransaction();
        try
        {
            var findAccountingBalanceSheetTemplate = await connection.QueryFirstOrDefaultAsync<AccountingBalanceSheetTemplate>(AccountingBalanceSheetTemplatesSqlQueries.QueryGetById, new { Id = id }, transaction: tran);
            if (findAccountingBalanceSheetTemplate == null)
            {
                throw new Exception($"CANNOT_FIND_ACCOUNTING_BALANCE_SHEET_TEMPLATE");
            }

            AccountingBalanceSheetTemplate newAccountingBalanceSheetTemplate = new AccountingBalanceSheetTemplate();
            newAccountingBalanceSheetTemplate.Id = Guid.NewGuid();
            newAccountingBalanceSheetTemplate.Name = string.Format("Clone_{0}", findAccountingBalanceSheetTemplate.Name);
            newAccountingBalanceSheetTemplate.IsDefault = false;
            await _auditService.SetAuditFields(newAccountingBalanceSheetTemplate, idUserCurrent, true);


            var addArrayItem = new List<AccountingBalanceSheetTemplateDetail>();
            var addArrayItemReportFormula = new List<ReportFormula>();
            var addArrayItemAccountingBalanceSheetTemplateDetailOpeningBalanceMapping = new List<AccountingBalanceSheetTemplateDetailOpeningBalanceMapping>();
            var addArrayItemAccountingBalanceSheetTemplateDetailClosingBalanceMapping = new List<AccountingBalanceSheetTemplateDetailClosingBalanceMapping>();

            var findAccountingBalanceSheetTemplateDetail = await connection.QueryAsync<AccountingBalanceSheetTemplateDetail>(AccountingBalanceSheetTemplatesSqlQueries.QueryGetDetailsByTemplateId, new { AccountingBalanceSheetTemplateId = findAccountingBalanceSheetTemplate.Id }, transaction: tran);
            if (findAccountingBalanceSheetTemplateDetail.Any())
            {
                foreach (var item in findAccountingBalanceSheetTemplateDetail)
                {
                    Guid accountingBalanceSheetTemplateDetailId = item.Id;
                    var newItem = item;
                    newItem.Id = Guid.NewGuid();
                    newItem.AccountingBalanceSheetTemplateId = newAccountingBalanceSheetTemplate.Id;

                    await _auditService.SetAuditFields(newItem, idUserCurrent, true);



                    var accountingBalanceSheetTemplateDetailOpeningBalance = (await connection.QueryAsync<AccountingBalanceSheetTemplateDetailOpeningBalanceMapping>(AccountingBalanceSheetTemplatesSqlQueries.GetOpeningByDetailId, new { AccountingBalanceSheetTemplateDetailId = accountingBalanceSheetTemplateDetailId }, transaction: tran)).ToList();
                    var accountingBalanceSheetTemplateDetailClosingBalance = (await connection.QueryAsync<AccountingBalanceSheetTemplateDetailClosingBalanceMapping>(AccountingBalanceSheetTemplatesSqlQueries.GetClosingByDetailId, new { AccountingBalanceSheetTemplateDetailId = accountingBalanceSheetTemplateDetailId }, transaction: tran)).ToList();


                    if (accountingBalanceSheetTemplateDetailOpeningBalance != null &&
                        accountingBalanceSheetTemplateDetailOpeningBalance.Any(x => x.ReportFormulaId != Guid.Empty))
                    {

                        foreach (var itemCurrentYear in accountingBalanceSheetTemplateDetailOpeningBalance)
                        {
                            var reportFormula = await connection.QueryFirstOrDefaultAsync<ReportFormula>(ReportFormulasSqlQueries.QueryGetById, new { Id = itemCurrentYear.ReportFormulaId }, transaction: tran);
                            reportFormula.Id = Guid.NewGuid();

                            await _auditService.SetAuditFields(reportFormula, idUserCurrent, true);
                            addArrayItemReportFormula.Add(reportFormula);

                            var addItem = new AccountingBalanceSheetTemplateDetailOpeningBalanceMapping
                            {
                                Id = Guid.NewGuid(),
                                ReportFormulaId = reportFormula.Id,
                                AccountingBalanceSheetTemplateDetailId = newItem.Id
                            };

                            await _auditService.SetAuditFields(addItem, idUserCurrent, true);
                            addArrayItemAccountingBalanceSheetTemplateDetailOpeningBalanceMapping.Add(addItem);
                        }
                    }

                    if (accountingBalanceSheetTemplateDetailClosingBalance != null &&
                        accountingBalanceSheetTemplateDetailClosingBalance.Any(x => x.ReportFormulaId != Guid.Empty))
                    {

                        foreach (var itemCurrentYear in accountingBalanceSheetTemplateDetailClosingBalance)
                        {
                            var reportFormula = await connection.QueryFirstOrDefaultAsync<ReportFormula>(ReportFormulasSqlQueries.QueryGetById, new { Id = itemCurrentYear.ReportFormulaId }, transaction: tran);
                            reportFormula.Id = Guid.NewGuid();

                            await _auditService.SetAuditFields(reportFormula, idUserCurrent, true);
                            addArrayItemReportFormula.Add(reportFormula);

                            var addItem = new AccountingBalanceSheetTemplateDetailClosingBalanceMapping
                            {
                                Id = Guid.NewGuid(),
                                ReportFormulaId = reportFormula.Id,
                                AccountingBalanceSheetTemplateDetailId = newItem.Id
                            };

                            await _auditService.SetAuditFields(addItem, idUserCurrent, true);
                            addArrayItemAccountingBalanceSheetTemplateDetailClosingBalanceMapping.Add(addItem);
                        }
                    }

                    addArrayItem.Add(newItem);
                }
            }


            foreach (var item in addArrayItem)
            {
                if (!string.IsNullOrEmpty(item.InternalFormulaOpeningBalances))
                {
                    var newFormulaDTO = JsonConvert.DeserializeObject<List<ReportFormulaDTOV2>>(item.InternalFormulaOpeningBalances);
                    newFormulaDTO.OrderBy(x => x.Index);

                    foreach (var formula in newFormulaDTO)
                    {
                        var findDetail = addArrayItem.FirstOrDefault(x => x.Index == formula.Index);
                        if (findDetail != null)
                        {
                            formula.Id = findDetail.Id;
                            formula.FormulaId = findDetail.Id;
                            formula.FormulaName = findDetail.Name;
                        }
                    }

                    item.InternalFormulaOpeningBalances = JsonConvert.SerializeObject(newFormulaDTO);
                }

                if (!string.IsNullOrEmpty(item.InternalFormulaClosingBalances))
                {
                    var newFormulaDTO = JsonConvert.DeserializeObject<List<ReportFormulaDTOV2>>(item.InternalFormulaClosingBalances);
                    newFormulaDTO.OrderBy(x => x.Index);

                    foreach (var formula in newFormulaDTO)
                    {
                        var findDetail = addArrayItem.FirstOrDefault(x => x.Index == formula.Index);
                        if (findDetail != null)
                        {
                            formula.Id = findDetail.Id;
                            formula.FormulaId = findDetail.Id;
                            formula.FormulaName = findDetail.Name;
                        }
                    }

                    item.InternalFormulaClosingBalances = JsonConvert.SerializeObject(newFormulaDTO);
                }
            }

            await connection.ExecuteAsync(AccountingBalanceSheetTemplatesSqlQueries.QueryInsert, newAccountingBalanceSheetTemplate, tran);


            foreach (var item in addArrayItem)
                await connection.ExecuteAsync(AccountingBalanceSheetTemplatesSqlQueries.QueryInsertDetails, item, transaction: tran);

            foreach (var item in addArrayItemReportFormula)
                await connection.ExecuteAsync(ReportFormulasSqlQueries.QueryInsert, item, transaction: tran);

            foreach (var item in addArrayItemAccountingBalanceSheetTemplateDetailOpeningBalanceMapping)
                await connection.ExecuteAsync(AccountingBalanceSheetTemplatesSqlQueries.QueryInsertOpening, item, transaction: tran);

            foreach (var item in addArrayItemAccountingBalanceSheetTemplateDetailClosingBalanceMapping)
                await connection.ExecuteAsync(AccountingBalanceSheetTemplatesSqlQueries.QueryInsertClosing, item, transaction: tran);


            tran.Commit();
            return new TemplateApi<AccountingBalanceSheetTemplateDTO>(null, null, "Thao tác thành công!", true, 0, 0, 0, 0);
        }
        catch (Exception ex)
        {
            tran.Rollback();
            return new TemplateApi<AccountingBalanceSheetTemplateDTO>(null, null, ex.Message, false, 0, 0, 0, 0);
        }
        finally
        {
            connection.Close();
        }
    }

    public async Task<TemplateApi<AccountingBalanceSheetTemplateDTO>> SetDefaultAccountBalanceSheetTemplate(Guid id, Guid idUserCurrent, string fullName)
    {
        using IDbConnection connection = new SqlConnection(_configuration.GetConnectionString("DBConnection"));
        connection.Open();
        using var tran = connection.BeginTransaction();
        try
        {
            var findAccountBalanceSheetTemplate = await connection.QueryFirstOrDefaultAsync<AccountingBalanceSheetTemplate>(AccountingBalanceSheetTemplatesSqlQueries.QueryGetById, new { Id = id }, transaction: tran);
            if (findAccountBalanceSheetTemplate == null)
            {
                throw new Exception($"CANNOT_FIND_ACCOUNT_BALANCE_SHEET_TEMPLATE");
            }
            findAccountBalanceSheetTemplate.IsDefault = true;

            await _auditService.SetAuditFields(findAccountBalanceSheetTemplate, idUserCurrent, false);

            await connection.ExecuteAsync(AccountingBalanceSheetTemplatesSqlQueries.QueryUpdate, findAccountBalanceSheetTemplate, transaction: tran);


            var findAccountBalanceSheetTemplates = (await connection.QueryAsync<AccountingBalanceSheetTemplate>(AccountingBalanceSheetTemplatesSqlQueries.QueryGetAll, transaction: tran)).ToList();

            foreach (var item in findAccountBalanceSheetTemplates.Where(e => e.Id != id && e.IsDefault))
            {
                item.IsDefault = false;
                await _auditService.SetAuditFields(item, idUserCurrent, false);
                await connection.ExecuteAsync(AccountingBalanceSheetTemplatesSqlQueries.QueryUpdate, item, transaction: tran);
            }

            tran.Commit();
            return new TemplateApi<AccountingBalanceSheetTemplateDTO>(null, null, "Thao tác thành công!", true, 0, 0, 0, 0);
        }
        catch (Exception ex)
        {
            tran.Rollback();
            return new TemplateApi<AccountingBalanceSheetTemplateDTO>(null, null, ex.Message, false, 0, 0, 0, 0);
        }
        finally
        {
            connection.Close();
        }
    }


    public async Task<byte[]> ExportAccountingBalanceSheet(Guid id, string TEMPLATE_PATH)
    {
        using IDbConnection connection = new SqlConnection(_configuration.GetConnectionString("DBConnection"));
        connection.Open();
        using var tran = connection.BeginTransaction();

        try
        {
            var accountingBalanceSheet = await connection.QueryFirstOrDefaultAsync<AccountingBalanceSheet>(
                AccountingBalanceSheetSqlQueries.QueryGetById,
                new { Id = id },
                transaction: tran
            );

            if (accountingBalanceSheet == null)
            {
                throw new Exception("Không tìm thấy bảng cân đối kế toán.");
            }

            var unit = await connection.QueryFirstOrDefaultAsync<Unit>(
                UnitSqlQueries.GetByIdUnit,
                new { Id = accountingBalanceSheet.CompanyId },
                transaction: tran
            );

            var accountingBalanceSheetDetails = await connection.QueryAsync<AccountingBalanceSheetDetail>(
                AccountingBalanceSheetSqlQueries.QueryGetDetailsBySheetId,
                new { AccountingBalanceSheetId = accountingBalanceSheet.Id },
                transaction: tran
            );

            if (accountingBalanceSheetDetails == null || !accountingBalanceSheetDetails.Any())
            {
                throw new Exception("Không tìm thấy chi tiết bảng cân đối kế toán.");
            }

            var accountingBalanceSheetDetailsExportData_TS = new List<Dictionary<string, object>>();
            var accountingBalanceSheetDetailsExportData_NV = new List<Dictionary<string, object>>();
            var accountingBalanceSheetDetailsExportData_CT = new List<Dictionary<string, object>>();


            if (!accountingBalanceSheetDetails.Where(e => e.Type == CONST.ACCOUNT_BALANCE_SHEET_TEMPLATE_TYPE.TAI_SAN).Any())
            {
                accountingBalanceSheetDetailsExportData_TS.Add(new Dictionary<string, object>
                {
                    { "TS_Name", "" },
                    { "TS_MaSo", "" },
                    { "TS_ThuyetMinh", "" },
                    { "TS_SoCuoiNam", "" },
                    { "TS_SoDauNam", "" }
                });
            }
            else
            {
                foreach (var detail in accountingBalanceSheetDetails.Where(e => e.Type == CONST.ACCOUNT_BALANCE_SHEET_TEMPLATE_TYPE.TAI_SAN))
                {
                    accountingBalanceSheetDetailsExportData_TS.Add(new Dictionary<string, object>
                    {
                        { "TS_Name", detail.IndexName + ". " + detail.Name! },
                        { "TS_MaSo", detail.MaSo! },
                        { "TS_ThuyetMinh", detail.ExplanationDetailName! },
                        { "TS_SoCuoiNam", detail.ClosingBalances.HasValue ? (detail.ClosingBalances < 0 ? $"({Math.Abs(detail.ClosingBalances.Value).ToString("N0", new CultureInfo("vi-VN"))})" : detail.ClosingBalances.Value.ToString("N0", new CultureInfo("vi-VN"))) : string.Empty},
                        { "TS_SoDauNam", detail.OpeningBalance.HasValue ? (detail.OpeningBalance < 0 ? $"({Math.Abs(detail.OpeningBalance.Value).ToString("N0", new CultureInfo("vi-VN"))})" : detail.OpeningBalance.Value.ToString("N0", new CultureInfo("vi-VN"))) : string.Empty}
                    });
                }
            }

            if (!accountingBalanceSheetDetails.Where(e => e.Type == CONST.ACCOUNT_BALANCE_SHEET_TEMPLATE_TYPE.CHI_TIEU).Any())
            {
                accountingBalanceSheetDetailsExportData_CT.Add(new Dictionary<string, object>
                {
                    { "CT_Name", "" },
                    { "CT_MaSo", "" },
                    { "CT_ThuyetMinh", "" },
                    { "CT_SoCuoiNam", "" },
                    { "CT_SoDauNam", "" }
                });
            }
            else
            {
                foreach (var detail in accountingBalanceSheetDetails.Where(e => e.Type == CONST.ACCOUNT_BALANCE_SHEET_TEMPLATE_TYPE.CHI_TIEU))
                {
                    accountingBalanceSheetDetailsExportData_CT.Add(new Dictionary<string, object>
                    {
                        { "CT_Name", detail.IndexName + ". " + detail.Name! },
                        { "CT_MaSo", detail.MaSo! },
                        { "CT_ThuyetMinh", detail.ExplanationDetailName! },
                        { "CT_SoCuoiNam", detail.ClosingBalances.HasValue ? (detail.ClosingBalances < 0 ? $"({Math.Abs(detail.ClosingBalances.Value).ToString("N0", new CultureInfo("vi-VN"))})" : detail.ClosingBalances.Value.ToString("N0", new CultureInfo("vi-VN"))) : string.Empty},
                        { "CT_SoDauNam", detail.OpeningBalance.HasValue ? (detail.OpeningBalance < 0 ? $"({Math.Abs(detail.OpeningBalance.Value).ToString("N0", new CultureInfo("vi-VN"))})" : detail.OpeningBalance.Value.ToString("N0", new CultureInfo("vi-VN"))) : string.Empty}
                    });

                }
            }


            if (!accountingBalanceSheetDetails.Where(e => e.Type == CONST.ACCOUNT_BALANCE_SHEET_TEMPLATE_TYPE.NGUON_VON).Any())
            {
                accountingBalanceSheetDetailsExportData_NV.Add(new Dictionary<string, object>
                {
                    { "NV_Name", "" },
                    { "NV_MaSo", "" },
                    { "NV_ThuyetMinh", "" },
                    { "NV_SoCuoiNam", "" },
                    { "NV_SoDauNam", "" }
                });
            }
            else
            {
                foreach (var detail in accountingBalanceSheetDetails.Where(e => e.Type == CONST.ACCOUNT_BALANCE_SHEET_TEMPLATE_TYPE.NGUON_VON))
                {
                    accountingBalanceSheetDetailsExportData_NV.Add(new Dictionary<string, object>
                    {
                        { "NV_Name", detail.IndexName + ". " + detail.Name! },
                        { "NV_MaSo", detail.MaSo! },
                        { "NV_ThuyetMinh", detail.ExplanationDetailName! },
                        { "NV_SoCuoiNam", detail.ClosingBalances.HasValue ? (detail.ClosingBalances < 0 ? $"({Math.Abs(detail.ClosingBalances.Value).ToString("N0", new CultureInfo("vi-VN"))})" : detail.ClosingBalances.Value.ToString("N0", new CultureInfo("vi-VN"))) : string.Empty},
                        { "NV_SoDauNam", detail.OpeningBalance.HasValue ? (detail.OpeningBalance < 0 ? $"({Math.Abs(detail.OpeningBalance.Value).ToString("N0", new CultureInfo("vi-VN"))})" : detail.OpeningBalance.Value.ToString("N0", new CultureInfo("vi-VN"))) : string.Empty}
                    });
                }
            }

            var exportData = new Dictionary<string, dynamic>
            {
                { "CompanyName", unit?.UnitName ?? string.Empty },
                { "CompanyAddress", string.Empty },
                { "Table_TS", accountingBalanceSheetDetailsExportData_TS },
                { "Table_NV", accountingBalanceSheetDetailsExportData_NV },
                { "Table_CT", accountingBalanceSheetDetailsExportData_CT },
                { "Day", DateTime.Now.Day },
                { "Month", DateTime.Now.Month },
                { "Year", DateTime.Now.Year },
                { "Type", "Năm " + accountingBalanceSheet.Year }
            };

            return ExcelUtil.ExportToExcelBytes(TEMPLATE_PATH, "BaoCao_CanDoiKeToan", exportData);
        }
        catch (Exception)
        {
            tran.Rollback();
            throw;
        }
    }

    #endregion

    private async Task<List<AccountingBalanceSheetDetail>> CalculateAccountingBalanceSheetAsync(IDbConnection connection, IDbTransaction tran, DateTime fromDate, DateTime toDate, Guid accountingBalanceSheetTemplateId, Guid? departmentId = null)
    {
        var accountingBalanceSheetTemplateDetailOpeningBalanceMappingRepository =
                (await connection.QueryAsync<AccountingBalanceSheetTemplateDetailOpeningBalanceMapping>(AccountingBalanceSheetTemplatesSqlQueries.GetAllOpening, transaction: tran)).ToList();

        var accountingBalanceSheetTemplateDetailClosingBalanceMappingRepository =
            (await connection.QueryAsync<AccountingBalanceSheetTemplateDetailClosingBalanceMapping>(AccountingBalanceSheetTemplatesSqlQueries.GetAllClosing, transaction: tran)).ToList();

        var reportFormulaRepository = (await connection.QueryAsync<ReportFormula>(ReportFormulasSqlQueries.QueryGetAll, transaction: tran)).ToList();

        var foundTemplate = (await connection.QueryFirstOrDefaultAsync<AccountingBalanceSheetTemplate>(AccountingBalanceSheetTemplatesSqlQueries.QueryGetById, new { Id = accountingBalanceSheetTemplateId }, transaction: tran));

        if (foundTemplate is null)
        {
            throw new Exception("NOT_FOUND_TEMPLATE");
        }

        var accountingBalanceSheetTemplateDetails = (await connection.QueryAsync<AccountingBalanceSheetTemplateDetail>(AccountingBalanceSheetTemplatesSqlQueries.QueryGetDetailsByTemplateId, new { AccountingBalanceSheetTemplateId = accountingBalanceSheetTemplateId }, transaction: tran)).ToList();

        if (!accountingBalanceSheetTemplateDetails.Any())
        {
            throw new Exception("NOT_FOUND_TEMPLATE_DETAIL");
        }

        var listAccountingBalanceSheetDetail = new List<AccountingBalanceSheetDetail>();

        accountingBalanceSheetTemplateDetails = accountingBalanceSheetTemplateDetails.OrderBy(y => y.Index).ToList();

        foreach (var accountingBalanceSheetTemplateDetail in accountingBalanceSheetTemplateDetails.Where(e => e.IsInternalFormula == false))
        {
            decimal closingBalance = 0;
            decimal openingBalance = 0;

            #region AccountingBalanceSheetTemplateDetailOpeningBalanceMappings
            var listReportFormulasOpeningBalanceId = new List<Guid>();

            var accountingBalanceSheetTemplateDetailOpeningBalanceMappings =
                    accountingBalanceSheetTemplateDetailOpeningBalanceMappingRepository
                    .Where(x => x.AccountingBalanceSheetTemplateDetailId == accountingBalanceSheetTemplateDetail.Id).ToList();

            listReportFormulasOpeningBalanceId.AddRange(
                    accountingBalanceSheetTemplateDetailOpeningBalanceMappings.Select(e => e.ReportFormulaId));

            if (listReportFormulasOpeningBalanceId.Any())
            {
                var valueOPWithOperator = new List<Operation>();
                foreach (var reportFormulasOpeningBalanceId in listReportFormulasOpeningBalanceId)
                {
                    var reportFormula = reportFormulaRepository.FirstOrDefault(x => x.Id == reportFormulasOpeningBalanceId);

                    if (reportFormula != null)
                    {
                        var _operator = reportFormula.Operator;
                        var formulaName = reportFormula.FormulaName;
                        var financeAccountNo = reportFormula.FinanceAccountNo;
                        Guid financeAccountId = reportFormula.FinanceAccountId ?? Guid.Empty;
                        decimal value = 0;

                        switch (formulaName)
                        {
                            case CONST.FORMULA.NDK:
                                value = await _calcServices.Calc_SDDKNOAsync(connection, tran, fromDate.Date, toDate.Date, financeAccountNo, null);
                                break;
                            case CONST.FORMULA.CDK:
                                value = await _calcServices.Calc_SDDKCOAsync(connection, tran, fromDate.Date, toDate.Date, financeAccountNo, null);
                                break;
                            case CONST.FORMULA.NPS:
                                value = await _calcServices.Calc_PSNOAsync(connection, tran, fromDate.Date, toDate.Date, financeAccountNo, null);
                                break;
                            case CONST.FORMULA.CPS:
                                value = await _calcServices.Calc_PSCOAsync(connection, tran, fromDate.Date, toDate.Date, financeAccountNo, null);
                                break;
                            case CONST.FORMULA.NCK:
                                value = await _calcServices.Calc_NCKAsync(connection, tran, fromDate.Date, toDate.Date, financeAccountNo, null);
                                break;
                            case CONST.FORMULA.CCK:
                                value = await _calcServices.Calc_CCKAsync(connection, tran, fromDate.Date, toDate.Date, financeAccountNo, null);
                                break;
                            default:
                                value = 0;
                                break;
                        }

                        valueOPWithOperator.Add(new Operation(_operator, value));
                    }
                }

                openingBalance = valueOPWithOperator.Aggregate(0m, (acc, op) =>
                {
                    return op.Operator switch
                    {
                        "+" => acc + op.Value,
                        "-" => acc - op.Value,
                        _ => throw new InvalidOperationException($"Unsupported operator: {op.Operator}")
                    };
                });
            }

            #endregion

            #region AccountingBalanceSheetTemplateDetailClosingBalanceMappings

            var accountingBalanceSheetTemplateDetailClosingBalanceMappings =
                     accountingBalanceSheetTemplateDetailClosingBalanceMappingRepository
                        .Where(x =>
                            x.AccountingBalanceSheetTemplateDetailId == accountingBalanceSheetTemplateDetail.Id);

            var listReportFormulasClosingBalanceId = new List<Guid>();

            listReportFormulasClosingBalanceId.AddRange(
                   accountingBalanceSheetTemplateDetailClosingBalanceMappings.Select(e => e.ReportFormulaId));

            if (listReportFormulasClosingBalanceId.Any())
            {
                var valueCSWithOperator = new List<Operation>();
                foreach (var reportFormulasClosingBalanceId in listReportFormulasClosingBalanceId)
                {
                    var reportFormula = reportFormulaRepository.FirstOrDefault(x => x.Id == reportFormulasClosingBalanceId);
                    if (reportFormula != null)
                    {
                        var _operator = reportFormula.Operator;
                        var formulaName = reportFormula.FormulaName;
                        var financeAccountNo = reportFormula.FinanceAccountNo;
                        Guid financeAccountId = reportFormula.FinanceAccountId ?? Guid.Empty;
                        decimal value = 0;
                        switch (formulaName)
                        {
                            case CONST.FORMULA.NDK:
                                value = await _calcServices.Calc_SDDKNOAsync(connection, tran, fromDate.Date, toDate.Date, financeAccountNo, null);
                                break;
                            case CONST.FORMULA.CDK:
                                value = await _calcServices.Calc_SDDKCOAsync(connection, tran, fromDate.Date, toDate.Date, financeAccountNo, null);
                                break;
                            case CONST.FORMULA.NPS:
                                value = await _calcServices.Calc_PSNOAsync(connection, tran, fromDate.Date, toDate.Date, financeAccountNo, null);
                                break;
                            case CONST.FORMULA.CPS:
                                value = await _calcServices.Calc_PSCOAsync(connection, tran, fromDate.Date, toDate.Date, financeAccountNo, null);
                                break;
                            case CONST.FORMULA.NCK:
                                value = await _calcServices.Calc_NCKAsync(connection, tran, fromDate.Date, toDate.Date, financeAccountNo, null);
                                break;
                            case CONST.FORMULA.CCK:
                                value = await _calcServices.Calc_CCKAsync(connection, tran, fromDate.Date, toDate.Date, financeAccountNo, null);
                                break;
                            default:
                                value = 0;
                                break;
                        }

                        valueCSWithOperator.Add(new Operation(_operator, value));
                    }
                }

                closingBalance = valueCSWithOperator.Aggregate(0m, (acc, op) =>
                {
                    return op.Operator switch
                    {
                        "+" => acc + op.Value,
                        "-" => acc - op.Value,
                        _ => throw new InvalidOperationException($"Unsupported operator: {op.Operator}")
                    };
                });
            }

            #endregion

            var accountingBalanceSheetDetail = new AccountingBalanceSheetDetail()
            {
                Id = Guid.NewGuid(),
                Type = accountingBalanceSheetTemplateDetail.Type!,
                Index = accountingBalanceSheetTemplateDetail.Index,
                IndexName = accountingBalanceSheetTemplateDetail.IndexCode,
                Name = accountingBalanceSheetTemplateDetail.Name,
                AccountingBalanceSheetTemplateDetailId = accountingBalanceSheetTemplateDetail.Id,
                ClosingBalances = closingBalance,
                OpeningBalance = openingBalance,
                MaSo = accountingBalanceSheetTemplateDetail.MaSo,
                ExplanationDetailName = accountingBalanceSheetTemplateDetail.ExplanationDetailName
            };

            listAccountingBalanceSheetDetail.Add(accountingBalanceSheetDetail);
        }

        bool updated;
        var detailDict = listAccountingBalanceSheetDetail.ToDictionary(x => x.AccountingBalanceSheetTemplateDetailId!.Value);

        do
        {
            updated = false;

            foreach (var detail in accountingBalanceSheetTemplateDetails.Where(e => e.IsInternalFormula == true))
            {
                if (!string.IsNullOrEmpty(detail.InternalFormulaOpeningBalances) && detail.InternalFormulaOpeningBalances != "[]" && detail.OpeningBalance == null)
                {
                    var parseData = JsonConvert.DeserializeObject<List<ReportFormulaDTO>>(detail.InternalFormulaOpeningBalances);
                    var currentYearFormulas = parseData.OrderBy(x => x.Index).ToList();

                    if (currentYearFormulas.All(x => detailDict.TryGetValue(x.Id ?? x.FormulaId, out var d) && d.OpeningBalance != null))
                    {
                        decimal result = 0;
                        foreach (var x in currentYearFormulas)
                        {
                            var source = detailDict[x.Id ?? x.FormulaId];
                            var value = source.OpeningBalance ?? 0;

                            result += x.Operator == "-" ? -value : value;
                        }

                        detail.OpeningBalance = result;
                        updated = true;
                    }
                }
                else if (!string.IsNullOrEmpty(detail.InternalFormulaClosingBalances) && detail.InternalFormulaClosingBalances != "[]" && detail.ClosingBalances == null)
                {
                    var parseData = JsonConvert.DeserializeObject<List<ReportFormulaDTO>>(detail.InternalFormulaClosingBalances);
                    var previousYearFormulas = parseData
                        .OrderBy(x => x.Index)
                        .ToList();

                    if (previousYearFormulas.All(x => detailDict.TryGetValue(x.Id ?? x.FormulaId, out var d) && d.ClosingBalances != null))
                    {
                        decimal result = 0;
                        foreach (var x in previousYearFormulas)
                        {
                            var source = detailDict[x.Id ?? x.FormulaId];
                            var value = source.ClosingBalances ?? 0;

                            result += x.Operator == "-" ? -value : value;
                        }

                        detail.ClosingBalances = result;
                        updated = true;
                    }
                }
                else
                {
                    if (detail.OpeningBalance == null)
                    {
                        detail.OpeningBalance = 0;
                        updated = true;
                    }

                    if (detail.ClosingBalances == null)
                    {
                        detail.ClosingBalances = 0;
                        updated = true;
                    }
                }

                var keyId = detail.Id; // key là AccountingBalanceSheetTemplateDetailId

                var existing = listAccountingBalanceSheetDetail.LastOrDefault(t => t.AccountingBalanceSheetTemplateDetailId == keyId);
                if (existing != null)
                {
                    // cập nhật giá trị (upsert)
                    existing.OpeningBalance = detail.OpeningBalance;
                    existing.ClosingBalances = detail.ClosingBalances;
                }
                else
                {
                    listAccountingBalanceSheetDetail.Add(new AccountingBalanceSheetDetail()
                    {
                        Id = Guid.NewGuid(),
                        Index = detail.Index,
                        IndexName = detail.IndexCode,
                        Name = detail.Name,
                        AccountingBalanceSheetTemplateDetailId = detail.Id,
                        OpeningBalance = detail.OpeningBalance,
                        ClosingBalances = detail.ClosingBalances,
                        MaSo = detail.MaSo,
                        ExplanationDetailName = detail.ExplanationDetailName,
                        Type = detail.Type!
                    });
                }

                // SAU ĐÓ làm mới dict theo
                detailDict = listAccountingBalanceSheetDetail.GroupBy(x => x.AccountingBalanceSheetTemplateDetailId!.Value).ToDictionary(g => g.Key, g => g.Last());

            }
        } while (updated);

        //foreach (var item in listAccountingBalanceSheetDetail)
        //{
        //    if (item.OpeningBalance == null) item.OpeningBalance = 0;
        //    if (item.ClosingBalances == null) item.ClosingBalances = 0;
        //}


        listAccountingBalanceSheetDetail = listAccountingBalanceSheetDetail.OrderBy(e =>
        {
            if (e.Type == CONST.ACCOUNT_BALANCE_SHEET_TEMPLATE_TYPE.TAI_SAN)
                return 0;
            if (e.Type == CONST.ACCOUNT_BALANCE_SHEET_TEMPLATE_TYPE.CHI_TIEU)
                return 1;
            if (e.Type == CONST.ACCOUNT_BALANCE_SHEET_TEMPLATE_TYPE.NGUON_VON)
                return 2;
            return 3;
        }).ThenBy(e => e.Index).ToList();

        return listAccountingBalanceSheetDetail;
    }






    private (DateTime Start, DateTime End) GetCurrentRange(string jsonInput)
    {
        // Deserialize JSON thành đối tượng dynamic
        dynamic data = JsonConvert.DeserializeObject(jsonInput)!;

        // Lấy các giá trị từ JSON
        string type = data.Type;
        int year = data.Year != null ? (int)data.Year : 0;

        string sixMonths = data.SixMonths;
        int startMonth = data.StartMonth != null ? (int)data.StartMonth : 0;
        int endMonth = data.EndMonth != null ? (int)data.EndMonth : 0;
        string selectedQuarter = data.SelectedQuarter;

        // Parse StartDate / EndDate nếu có
        DateTime? startDate = data.StartDate != null ? DateTime.Parse(data.StartDate.ToString()) : (DateTime?)null;
        DateTime? endDate = data.EndDate != null ? DateTime.Parse(data.EndDate.ToString()) : (DateTime?)null;

        // 1. Ưu tiên StartDate & EndDate
        if (startDate.HasValue && endDate.HasValue)
        {
            if (endDate.Value < startDate.Value) throw new ArgumentException("EndDate phải >= StartDate.");
            return (startDate.Value.Date, endDate.Value.Date);
        }

        // 2. Nếu không có -> tính theo Type
        switch (type)
        {
            case FilterType.Year:
                return (new DateTime(year, 1, 1), new DateTime(year, 12, 31));

            case FilterType.SixMonths:
                if (sixMonths == HalfYear.FirstHalf)
                    return (new DateTime(year, 1, 1),
                            new DateTime(year, 6, 30));
                else
                    return (new DateTime(year, 7, 1),
                            new DateTime(year, 12, 31));

            case FilterType.Quarter:
                int q = int.Parse(selectedQuarter.Substring(1, 1)); // "Q1" -> 1
                int startM = (q - 1) * 3 + 1;
                var start = new DateTime(year, startM, 1);
                return (start, start.AddMonths(3).AddDays(-1));

            case FilterType.Month:
                return (new DateTime(year, startMonth, 1), new DateTime(year, endMonth, 1).AddMonths(1).AddDays(-1));

            default: // Day nhưng không có start/end -> lỗi
                throw new ArgumentException("Phải có StartDate và EndDate cho kiểu Day.");
        }
    }

    public async Task<TemplateApi<AccountingBalanceSheetTemplateDTO>> DeleteAccountingBalanceSheetTemplate(Guid id, Guid idUserCurrent, string fullName)
    {
        using IDbConnection connection = new SqlConnection(_configuration.GetConnectionString("DBConnection"));
        connection.Open();
        using var tran = connection.BeginTransaction();
        try
        {
            var findTemplate = await connection.QueryFirstOrDefaultAsync<AccountingBalanceSheetTemplate>(AccountingBalanceSheetTemplatesSqlQueries.QueryGetById, new { Id = id }, transaction: tran);
            if (findTemplate == null)
            {
                throw new Exception($"CANNOT_FIND_ACCOUNTING_BALANCE_SHEET_TEMPLATE");
            }
            else if (findTemplate.IsDefault == true)
            {
                throw new Exception($"CANNOT_DELETE_ACCOUNTING_BALANCE_SHEET_TEMPLATE_DEFAULT");
            }

            var find = (await connection.QueryAsync<AccountingBalanceSheet>(AccountingBalanceSheetSqlQueries.QueryGetAll, transaction: tran)).ToList();
            if (find.Any(e => e.AccountingBalanceSheetTemplateId == id))
            {
                throw new Exception("CANNOT_DELETE_ACCOUNTING_BALANCE_SHEET_TEMPLATE_USED");
            }

            var findAccountingBalanceSheetTemplateDetails = (await connection.QueryAsync<AccountingBalanceSheetTemplateDetail>(AccountingBalanceSheetTemplatesSqlQueries.QueryGetDetailsByTemplateId, new { AccountingBalanceSheetTemplateId = id }, transaction: tran)).ToList();

            foreach (var item in findAccountingBalanceSheetTemplateDetails)
            {
                var findOpenMapping = (await connection.QueryAsync<AccountingBalanceSheetTemplateDetailOpeningBalanceMapping>(AccountingBalanceSheetTemplatesSqlQueries.GetOpeningByDetailId, new { AccountingBalanceSheetTemplateDetailId = item.Id }, transaction: tran)).ToList();
                var findClosingMapping = (await connection.QueryAsync<AccountingBalanceSheetTemplateDetailClosingBalanceMapping>(AccountingBalanceSheetTemplatesSqlQueries.GetClosingByDetailId, new { AccountingBalanceSheetTemplateDetailId = item.Id }, transaction: tran)).ToList();

                foreach (var currentYear in findOpenMapping)
                {
                    await connection.ExecuteAsync(ReportFormulasSqlQueries.QueryDeleteById, new { Id = currentYear.ReportFormulaId }, transaction: tran);
                }

                foreach (var previousYear in findClosingMapping)
                {
                    await connection.ExecuteAsync(ReportFormulasSqlQueries.QueryDeleteById, new { Id = previousYear.ReportFormulaId }, transaction: tran);
                }

                await connection.ExecuteAsync(AccountingBalanceSheetTemplatesSqlQueries.QueryDeleteOpeningByDetailId, new { AccountingBalanceSheetTemplateDetailId = item.Id }, transaction: tran);
                await connection.ExecuteAsync(AccountingBalanceSheetTemplatesSqlQueries.QueryDeleteClosingByDetailId, new { AccountingBalanceSheetTemplateDetailId = item.Id }, transaction: tran);
                await connection.ExecuteAsync(AccountingBalanceSheetTemplatesSqlQueries.QueryDeleteDetailsById, new { Id = item.Id }, transaction: tran);
            }

            await connection.ExecuteAsync(AccountingBalanceSheetTemplatesSqlQueries.QueryDeleteById, new { Id = id }, transaction: tran);

            tran.Commit();
            return new TemplateApi<AccountingBalanceSheetTemplateDTO>(null, null, "Thao tác thành công!", true, 0, 0, 0, 0);
        }
        catch (Exception ex)
        {
            tran.Rollback();
            return new TemplateApi<AccountingBalanceSheetTemplateDTO>(null, null, ex.Message, false, 0, 0, 0, 0);
        }
        finally
        {
            connection.Close();
        }
    }

    public record Operation(string Operator, decimal Value);

}

