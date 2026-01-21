using Dapper;
using DocumentFormat.OpenXml.Packaging;
using DPD.HR.Application.Queries.Queries;
using DPD.HumanResources.Interface.Interfaces;
using IZI.DA.Application.Dto.DTOs;
using IZI.DA.Application.Dto.DTOs.Custom;
using IZI.DA.Application.Interface.Interface.IRepositories;
using IZI.DA.Application.Interface.Interface.IServices;
using IZI.DA.Application.Queries.Queries;
using IZI.DA.Application.Utilities.Utils;
using IZI.DA.Domain.Core.Entities;
using IZI.DA.Domain.Kernel.Constans;
using IZI.DA.Domain.Kernel.Utils;
using IZI.DA.Menulication.Queries.Queries;
using Mapster;
using Microsoft.Data.SqlClient;
using Microsoft.Extensions.Configuration;
using System.Data;
using System.Dynamic;
using System.Text.Json;
using System.Text.RegularExpressions;
using System.Threading.Channels;

namespace IZI.DA.Application.Implement.Repositories;

public class AppRepository : IAppRepository
{
    #region ===[ Private Members ]=============================================================

    private readonly IConfiguration _configuration;
    private readonly Channel<EmailMessage> _channel;
    private readonly IReferenceNumberService _referenceService;
    private readonly IWorkFlowRepository _workFlowRepository;
    private readonly IAuditService _auditService;


    #endregion

    #region ===[ Constructor ]=================================================================

    public AppRepository(IConfiguration configuration, Channel<EmailMessage> channel, IReferenceNumberService referenceService, IWorkFlowRepository workFlowRepository, IAuditService auditService)
    {
        _configuration = configuration;
        _channel = channel;
        _referenceService = referenceService;
        _workFlowRepository = workFlowRepository;
        _auditService = auditService;
    }

    #endregion
    public Task<bool> ExistsAsync(Guid id)
    {
        throw new NotImplementedException();
    }

    public async Task<TemplateApi<AppDTO>> GetAllAsync(int pageNumber, int pageSize)
    {
        using IDbConnection connection = new SqlConnection(_configuration.GetConnectionString("DBConnection"));
        connection.Open();

        var App = (await connection.QueryAsync<App>(AppSqlQueries.QueryGetAllApps))
            .ToList();

        return new Pagination().HandleGetAllRespond(pageNumber, pageSize,
            App.Select(u => u.Adapt<AppDTO>()),
            App.Count);
    }
    public async Task<TemplateApi<AppDTO>> GetAllAppType(int pageNumber, int pageSize, string? searchTerm)
    {
        using IDbConnection connection = new SqlConnection(_configuration.GetConnectionString("DBConnection"));
        connection.Open();

        var App = (await connection.QueryAsync<App>(AppSqlQueries.QueryGetAppType))
            .ToList();

        return new Pagination().HandleGetAllRespond(pageNumber, pageSize,
            App.Select(u => u.Adapt<AppDTO>()),
            App.Count);
    }
    public async Task<TemplateApi<AppDTO>> GetAllAsyncAppNoMenuApp(int pageNumber, int pageSize, string? searchTerm)
    {
        using IDbConnection connection = new SqlConnection(_configuration.GetConnectionString("DBConnection"));
        connection.Open();

        var App = (await connection.QueryAsync<App>(AppSqlQueries.QueryGetAllAppNoMenuApp))
            .ToList();

        return new Pagination().HandleGetAllRespond(pageNumber, pageSize,
            App.Select(u => u.Adapt<AppDTO>()),
            App.Count);
    }
    public async Task<TemplateApi<AppDTO>> GetAllAsync(int pageNumber, int pageSize, string? searchTerm)
    {
        using IDbConnection connection = new SqlConnection(_configuration.GetConnectionString("DBConnection"));
        connection.Open();

        if (string.IsNullOrEmpty(searchTerm))
        {
            searchTerm = string.Empty;
        }

        var App = (await connection.QueryAsync<App>(AppSqlQueries.QueryGetAllAndSearchTermApps, new { searchTerm = searchTerm })).ToList();

        return new Pagination().HandleGetAllRespond(pageNumber, pageSize,
            App.Select(u => u.Adapt<AppDTO>()),
            App.Count);
    }
    public async Task<TemplateApi<AppDTO>> GetAllByTypeAsync(int pageNumber, int pageSize, short type)
    {
        using IDbConnection connection = new SqlConnection(_configuration.GetConnectionString("DBConnection"));
        connection.Open();

        var apps = (await connection.QueryAsync<App>(AppSqlQueries.QueryGetAllAppsByType, new { Type = type }))
            .ToList();

        return new Pagination().HandleGetAllRespond(pageNumber, pageSize,
            apps.Select(u => u.Adapt<AppDTO>()),
            apps.Count);
    }
    public async Task<TemplateApi<AppDTO>> GetAllAsyncCreatedBy(Guid createdBy, int pageNumber, int pageSize)
    {
        using IDbConnection connection = new SqlConnection(_configuration.GetConnectionString("DBConnection"));
        connection.Open();


        var App = (await connection.QueryAsync<App>(AppSqlQueries.QueryGetByCreatedBy, new { CreatedBy = createdBy })).ToList();

        return new Pagination().HandleGetAllRespond(pageNumber, pageSize,
            App.Select(u => u.Adapt<AppDTO>()),
            App.Count);
    }

    public Task<TemplateApi<AppDTO>> GetAllAvailable(int pageNumber, int pageSize)
    {
        throw new NotImplementedException();
    }

    public async Task<TemplateApi<AppAndDataCustom>> GetAppByAddIdAsync(Guid appId, Guid idTableNew)
    {
        using IDbConnection connection = new SqlConnection(_configuration.GetConnectionString("DBConnection"));
        connection.Open();

        AppAndDataCustom appAndDataCustom = new AppAndDataCustom();


        var app = await connection.QueryFirstOrDefaultAsync<App>(AppSqlQueries.QueryGetByIdApp, new { Id = appId });

        if (app == null)
        {
            return new TemplateApi<AppAndDataCustom>(null, null, "Không tìm thấy ứng dụng !", false, 0, 0, 0, 0);
        }

        appAndDataCustom.Data = new ExpandoObject();

        var dataDict = new ExpandoObject() as IDictionary<string, object>;

        var appFields = await connection.QueryAsync<AppFieldDTO>(AppFieldSqlQueries.QueryGetByAppId, new { AppId = app.Id });

        var table = app.AppCode;

        string selectTable = $@"SELECT * FROM [{table}] WHERE Id = @Id";

        var result = await connection.QueryFirstOrDefaultAsync<dynamic>(selectTable, new { Id = idTableNew });

        dataDict = result;

        if (result != null && app.HasWorkflowConfig)
        {
            var workflowInstances = await connection.QueryFirstOrDefaultAsync<WorkflowInstancesDTO>(WorkflowInstancesSqlQueries.QueryGetByItemId, new { ItemId = result.Id });

            appAndDataCustom.WorkflowInstances = workflowInstances;

            var workflowApp = await connection.QueryFirstOrDefaultAsync<WorkflowApp>(WorkflowAppSqlQueries.QueryGetAppId, new { AppId = app.Id });

            if (workflowApp != null)
            {
                appAndDataCustom.TemplateId = workflowApp.TemplateId;
            }
            if (workflowInstances is not null)
            {
                var listWorkflowForward = (await connection.QueryAsync<WorkflowForward>(WorkflowForwardSqlQueries.QueryGetByStepAndInstance,
                new { WorkflowStepId = workflowInstances.CurrentStepId, WorkFlowInstanceId = workflowInstances.Id })).ToList();

                if (listWorkflowForward.Any())
                {
                    appAndDataCustom.ListWorkflowForward = listWorkflowForward;
                }
            }
        }

        foreach (var appField in appFields)
        {
            appField.Field = await connection.QueryFirstOrDefaultAsync<FieldDTO>(AppFieldSqlQueries.QueryGetFieldById, new { Id = appField.FieldId });

            if (appField.Field.Type == FieldTypeDTO.Details)
            {

                var appDetails = await connection.QueryFirstOrDefaultAsync<AppDTO>(AppSqlQueries.QueryGetByIdApp, new { Id = appField.AppIdDetails });

                if (appDetails == null)
                {
                    return new TemplateApi<AppAndDataCustom>(null, null, $"Không tìm thấy ứng dụng chi tiết cho trường {appField.Name} !", false, 0, 0, 0, 0);
                }

                var resultDetails = await connection.QueryAsync<dynamic>($@"SELECT * FROM [{appDetails.AppCode}] WHERE [{appField.Key}] = @Id", new { Id = idTableNew });

                dataDict[appField.Key!] = resultDetails;
            }
            else if (appField.Field.Type == FieldTypeDTO.Lookup)
            {
                if (appField.IsMultiple == false) continue;

                var appLookup = await connection.QueryFirstOrDefaultAsync<AppDTO>(AppSqlQueries.QueryGetByIdApp, new { Id = appField.AppIdLookup });

                if (appLookup == null)
                {
                    return new TemplateApi<AppAndDataCustom>(null, null, $"Không tìm thấy ứng dụng chi tiết cho trường {appField.Name} !", false, 0, 0, 0, 0);
                }

                var resultLookups = await connection.QueryAsync<dynamic>($@"SELECT {appLookup.AppCode} as Id FROM [{appField.Key}] WHERE [{app.AppCode}] = @Id", new { Id = idTableNew });

                dataDict[appField.Key!] = resultLookups;
            }
        }

        appAndDataCustom.Data = dataDict;

        return new Pagination().HandleGetByIdRespond(appAndDataCustom);
    }
  
    public async Task<TemplateApi<AppDTO>> GetByIdAsync(Guid id)
    {
        using IDbConnection connection = new SqlConnection(_configuration.GetConnectionString("DBConnection"));
        connection.Open();

        var data = await connection.QueryFirstOrDefaultAsync<AppDTO>(AppSqlQueries.QueryGetByIdApp, new { Id = id });

        if (data != null)
        {
            List<AppFieldWithSections> appFieldWithSections = new List<AppFieldWithSections>();

            var appFieldSections = (await connection.QueryAsync<AppFieldSection>(AppFieldSectionSqlQueries.GetByAppId, new { AppId = id })).ToList();

            var appField = (await connection.QueryAsync<AppFieldDTO>(AppFieldSqlQueries.QueryGetByAppId, new { AppId = id })).ToList();

            foreach (var item in appField)
            {
                item.Field = await connection.QueryFirstOrDefaultAsync<FieldDTO>(AppFieldSqlQueries.QueryGetFieldById, new { Id = item.FieldId });

                if (item.Field.Type == FieldTypeDTO.Dropdown || item.Field.Type == FieldTypeDTO.Radio || item.Field.Type == FieldTypeDTO.Checkbox)
                {
                    var options = await connection.QueryAsync<FieldOptionDTO>(FieldOptionQueries.QueryGetFieldOptionsByAppFieldId, new { AppFieldId = item.Id });

                    item.Options = options.ToList();
                }
                else if (item.Field.Type == FieldTypeDTO.Details)
                {
                    var appDetails = await connection.QueryAsync<AppFieldDTO>(AppFieldSqlQueries.QueryGetByAppId, new { AppId = item.AppIdDetails });

                    foreach (var item1 in appDetails)
                    {
                        item1.Field = await connection.QueryFirstOrDefaultAsync<FieldDTO>(AppFieldSqlQueries.QueryGetFieldById, new { Id = item1.FieldId });

                        if (item1.Field.Type == FieldTypeDTO.Dropdown || item1.Field.Type == FieldTypeDTO.Radio || item1.Field.Type == FieldTypeDTO.Checkbox)
                        {
                            var options = await connection.QueryAsync<FieldOptionDTO>(FieldOptionQueries.QueryGetFieldOptionsByAppFieldId, new { AppFieldId = item1.Id });

                            item1.Options = options.ToList();
                        }
                    }

                    if (appDetails != null)
                    {
                        item.AppFieldsDetails = appDetails.ToList();
                    }
                }
            }

            foreach (var itemSection in appFieldSections)
            {
                List<AppFieldDTO> appFields = new List<AppFieldDTO>();

                var appFieldSectionFields = (await connection.QueryAsync<AppFieldSectionField>(AppFieldSectionFieldSqlQueries.GetByAppFieldSectionId, new { AppFieldSectionId = itemSection.Id })).ToList();

                foreach (var itemField in appFieldSectionFields)
                {
                    var appFieldData = appField.Where(e => e.Id == itemField.AppFieldId).FirstOrDefault();

                    if (appFieldData != null)
                    {
                        appFields.Add(appFieldData);
                    }
                }

                appFieldWithSections.Add(new AppFieldWithSections()
                {
                    AppFieldSection = itemSection.Adapt<AppFieldSectionDTO>(),
                    AppFields = appFields
                });
            }

            var workflowApp = await connection.QueryFirstOrDefaultAsync<WorkflowApp>(WorkflowAppSqlQueries.QueryGetAppId, new { AppId = id });

            if (workflowApp != null)
            {
                data.WorkflowTemplateId = workflowApp.TemplateId;
            }

            data.AppFields = appField;
            data.AppFieldsWithSections = appFieldWithSections;


            return new Pagination().HandleGetByIdRespond(data);
        }
        else
        {
            return new Pagination().HandleGetByIdRespond(new AppDTO());
        }
    }
    public async Task<TemplateApi<AppDTO>> GetByAllByIdAsync(Guid id)
    {
        using IDbConnection connection = new SqlConnection(_configuration.GetConnectionString("DBConnection"));
        connection.Open();

        var unit = await connection.QueryFirstOrDefaultAsync<App>(
            AppSqlQueries.QueryGetByIdApp, new { Id = id });

        return new Pagination().HandleGetByIdRespond(unit.Adapt<AppDTO>());
    }

    public async Task<TemplateApi<AppDTO>> InsertAsync(AppDTO model, Guid idUserCurrent, string fullName)
    {
        using IDbConnection connection = new SqlConnection(_configuration.GetConnectionString("DBConnection"));

        connection.Open();

        using var tran = connection.BeginTransaction();

        try
        {
            await connection.ExecuteAsync(AppSqlQueries.QueryInsertApp, model, tran);

            var tableName = model.AppCode;

            var tableExists = await connection.ExecuteScalarAsync<int>(AppSqlQueries.CheckTableQuery, new { TableName = tableName }, tran);

            if (tableExists > 0)
            {
                return new TemplateApi<AppDTO>(null, null, "Vui lòng đặt Tên ứng dụng (AppName) khác.", false, 0, 0, 0, 0);
            }

            await connection.ExecuteAsync(AppSqlQueries.QueryCreateTableApp, new { TableName = tableName }, tran);

            var diary = new Diary()
            {
                Id = Guid.NewGuid(),
                Content = $"{fullName} đã thêm mới bảng App",
                UserId = idUserCurrent,
                UserName = fullName,
                DateCreate = DateTime.Now,
                Title = "Thêm mới CSDL",
                Operation = "Create",
                Table = "App",
                IsSuccess = true,
                WithId = model.Id
            };

            await connection.ExecuteAsync(DiarySqlQueries.QuerySaveDiary, diary, tran);

            tran.Commit();
            return new TemplateApi<AppDTO>(null, null, "Thêm mới thành công !", true, 0, 0, 0, 0);
        }
        catch (Exception)
        {
            // roll the transaction back
            tran.Rollback();
            throw;
        }
    }

    public async Task<TemplateApi<InsertDataDTO>> InsertDataInAppAsync(Dictionary<string, object> result, AppDTO app, Guid idUserCurrent, string nameUserCurrent)
    {
        using IDbConnection connection = new SqlConnection(_configuration.GetConnectionString("DBConnection"));
        connection.Open();
        using var tran = connection.BeginTransaction();

        try
        {
            if (!result.ContainsKey("Title") || string.IsNullOrWhiteSpace(result["Title"]?.ToString()))
            {
                throw new Exception("Vui lòng nhập Tiêu đề cho phiếu!");
            }

            Guid itemIdInsert = Guid.NewGuid();

            int statusStep = StatusConst.WORKFLOW.DRAFT;

            if (result.ContainsKey("Status") && result["Status"] != null)
            {
                statusStep = Convert.ToInt32(result["Status"]);
            }

            Guid userIdNextStep = Guid.Empty;
            string message = string.Empty;

            if (result.ContainsKey("userId") && result["userId"] != null)
            {
                userIdNextStep = Guid.Parse(result["userId"].ToString());
            }

            if (result.ContainsKey("message") && result["message"] != null)
            {
                message = result["message"].ToString();
            }

            result.Remove("userId");
            result.Remove("message");
            result.Remove("idTableNew");

            result["Id"] = itemIdInsert;
            result["UpdatedAt"] = DateTime.Now;
            result["CreatedAt"] = DateTime.Now;
            result["CreatedBy"] = idUserCurrent;
            result["OriginalFileName"] = null!;

            if (result.ContainsKey("Attachment") && result["Attachment"] != null)
            {
                result["Attachment"] = JsonSerializer.Serialize(result["Attachment"]);
            }

            result["ReferenceCode"] = await _referenceService.GenerateAsync(connection, tran, app.AppCode!, app.Prefix!);

            var appCode = app.AppCode;
            var tableName = app.AppName;

            try
            {
                List<(string Sql, DynamicParameters Params)> insertDetailsCommands = new();
                List<(string Sql, DynamicParameters Params)> insertLookupCommands = new();


                var appFields = await connection.QueryAsync<AppFieldDTO>(AppFieldSqlQueries.QueryGetByAppId, new { AppId = app.Id }, transaction: tran);

                foreach (var appField in appFields)
                {
                    appField.Field = await connection.QueryFirstOrDefaultAsync<FieldDTO>(AppFieldSqlQueries.QueryGetFieldById, new { Id = appField.FieldId }, transaction: tran);

                    if (appField.Field == null)
                    {
                        throw new Exception($"Không thể thêm dữ liệu vào ứng dụng do không tìm thấy trường {appField.Name}.");
                    }

                    var hasValue = result.ContainsKey(appField.Key!);
                    var value = hasValue ? result[appField.Key!] : null;

                    ValidateField(appField, value);

                    if (hasValue)
                    {
                        result[appField.Key!] = ProcessField(appField, value)!;
                    }
                }

                foreach (var appFieldDetails in appFields.Where(e => e.Field != null && e.Field.Type == FieldTypeDTO.Details))
                {
                    var appDetails = await connection.QueryFirstOrDefaultAsync<AppDTO>(AppSqlQueries.QueryGetByIdApp, new { Id = appFieldDetails.AppIdDetails }, transaction: tran);

                    if (appDetails == null)
                    {
                        throw new Exception($"Không thể thêm dữ liệu do có lỗi ở trường {appFieldDetails.Name}.");
                    }

                    if (!result.ContainsKey(appFieldDetails.Key!) && !appFieldDetails.IsRequired)
                    {
                        continue;
                    }

                    var detailRows = result[appFieldDetails.Key!] as List<object>;

                    if (detailRows == null || detailRows.Count == 0)
                    {
                        result.Remove(appFieldDetails.Key!);
                        continue;
                    }

                    var appFieldDetailsList = await connection.QueryAsync<AppFieldDTO>(AppFieldSqlQueries.QueryGetByAppId, new { AppId = appDetails.Id }, transaction: tran);

                    if (appFieldDetailsList == null || appFieldDetailsList.Count() == 0)
                    {
                        throw new Exception($"Không thể thêm dữ liệu do có lỗi ở trường {appFieldDetails.Name}.");
                    }

                    foreach (var detailRowObject in detailRows)
                    {
                        if (detailRowObject is not Dictionary<string, object> detailRow)
                            continue;

                        //currentIndex++;
                        detailRow["Id"] = Guid.NewGuid();
                        detailRow["Title"] = "Phiếu chi tiết được sinh ra từ ứng dụng: " + app.AppName;
                        detailRow["ReferenceCode"] = await _referenceService.GenerateAsync(connection, tran, appDetails.AppCode!, appDetails.Prefix!);
                        detailRow["CreatedAt"] = DateTime.Now;
                        detailRow["UpdatedAt"] = DateTime.Now;
                        detailRow["CreatedBy"] = idUserCurrent;
                        detailRow["Status"] = 0;
                        detailRow["Attachment"] = null!;
                        detailRow["OriginalFileName"] = null!;
                        detailRow[appFieldDetails.Key!] = result["Id"];

                        if ((detailRow.ContainsKey("Attachment") == true && detailRow["Attachment"] != null))
                        {
                            detailRow["Attachment"] = JsonSerializer.Serialize(result["Attachment"]);
                        }



                        foreach (var appFieldDetail in appFieldDetailsList)
                        {
                            appFieldDetail.Field = await connection.QueryFirstOrDefaultAsync<FieldDTO>(AppFieldSqlQueries.QueryGetFieldById, new { Id = appFieldDetail.FieldId }, transaction: tran);

                            var hasValue = detailRow.ContainsKey(appFieldDetail.Key!);
                            var value = hasValue ? detailRow[appFieldDetail.Key!] : null;

                            ValidateField(appFieldDetail, value);

                            if (hasValue)
                            {
                                detailRow[appFieldDetail.Key!] = ProcessField(appFieldDetail, value)!;
                            }
                            else
                            {
                                detailRow[appFieldDetail.Key!] = null!;
                            }
                        }

                        var (sql, param) = BuildInsertSql(detailRow!, appDetails.AppCode!);

                        insertDetailsCommands.Add((sql, param));
                    }

                    result.Remove(appFieldDetails.Key!);
                }

                foreach (var appFieldLookup in appFields.Where(e => e.Field != null && e.Field.Type == FieldTypeDTO.Lookup))
                {
                    if (appFieldLookup.IsMultiple == false)
                    {
                        var rawValue = result[appFieldLookup.Key!]?.ToString();

                        if (appFieldLookup.IsRequired && string.IsNullOrWhiteSpace(rawValue))
                        {
                            return new TemplateApi<InsertDataDTO>(null, null, $"Trường {appFieldLookup.Name} là bắt buộc!", false, 0, 0, 0, 0);
                        }

                        if (!string.IsNullOrWhiteSpace(rawValue))
                        {
                            Guid id;

                            if (Guid.TryParse(rawValue, out id))
                            {
                                result[appFieldLookup.Key!] = id;
                            }
                            else
                            {
                                return new TemplateApi<InsertDataDTO>(null, null, $"Giá trị không hợp lệ cho trường: {appFieldLookup.Name}!", false, 0, 0, 0, 0);
                            }
                        }
                        else
                        {
                            result[appFieldLookup.Key!] = null;
                        }

                        continue;
                    }

                    var appLookup = await connection.QueryFirstOrDefaultAsync<AppDTO>(AppSqlQueries.QueryGetByIdApp, new { Id = appFieldLookup.AppIdLookup }, transaction: tran);

                    if (appLookup == null)
                    {
                        return new TemplateApi<InsertDataDTO>(null, null, $"Có lỗi khi thêm dữ liệu cho trường: {appFieldLookup.Name} !", false, 0, 0, 0, 0);
                    }
                    else if (result.ContainsKey(appFieldLookup.Key!) == false && appFieldLookup.IsRequired == false)
                    {
                        continue;
                    }

                    var rawData = result[appFieldLookup.Key!];

                    if (rawData is IEnumerable<object> list)
                    {
                        foreach (var idChildren in list)
                        {
                            var lookupData = new Dictionary<string, object?>
                            {
                                ["Id"] = Guid.NewGuid(),
                                ["CreatedAt"] = DateTime.Now,
                                ["UpdatedAt"] = DateTime.Now,
                                ["CreatedBy"] = idUserCurrent,
                                ["Status"] = 0,
                                ["Attachment"] = null,
                                ["OriginalFileName"] = null,
                                [app.AppCode!] = itemIdInsert,
                                [appLookup.AppCode!] = idChildren
                            };

                            var (sql, param) = BuildInsertSql(lookupData, appFieldLookup.Key!);
                            insertLookupCommands.Add((sql, param));
                        }
                    }

                    result.Remove(appFieldLookup.Key!);
                }

                var columnKeys = result.Keys.Where(k => k != "appId").ToList();

                var columns = string.Join(", ", columnKeys.Select(k => $"[{k}]"));

                var parameters = string.Join(", ", columnKeys.Select(k => $"@{k}"));

                var commandText = $@"INSERT INTO [{appCode}] ({columns}) VALUES ({parameters});";

                await connection.ExecuteAsync(commandText, result, transaction: tran);


                foreach (var (sql, param) in insertLookupCommands)
                {
                    await connection.ExecuteAsync(sql, param, transaction: tran);
                }

                foreach (var (sql, param) in insertDetailsCommands)
                {
                    await connection.ExecuteAsync(sql, param, transaction: tran);
                }


                await connection.QueryAsync(AppLogSqlQueries.QueryInsert, new AppLogDTO
                {
                    Id = Guid.NewGuid(),
                    AppId = app.Id,
                    ItemId = itemIdInsert,
                    ParentItemId = null,
                    ReferenceCode = result["ReferenceCode"]!.ToString(),
                    ParentReferenceCode = null,
                    UserId = idUserCurrent,
                    UserName = nameUserCurrent,
                    Action = StatusConst.AppLog.ADD_NEW,
                    Description = "Đã thêm mới dữ liệu",
                    UpdatedAt = DateTime.Now,
                    CreatedAt = DateTime.Now,
                }, transaction: tran);


                if (app.HasWorkflowConfig && result.ContainsKey("Status") == true && statusStep != StatusConst.WORKFLOW.DRAFT)
                {
                    var workflowApp = await connection.QueryFirstOrDefaultAsync<WorkflowApp>(WorkflowAppSqlQueries.QueryGetAppId, new { AppId = app.Id }, transaction: tran);

                    if (workflowApp == null)
                    {
                        return new TemplateApi<InsertDataDTO>(null, null, $"Ứng dụng này không tồn tại quy trình.", false, 0, 0, 0, 0);
                    }

                    await _workFlowRepository.InsertStepWorkFlowOfApp(connection, tran, app.Id, itemIdInsert, idUserCurrent, workflowApp.TemplateId, userIdNextStep, message);
                }


                tran.Commit();

                return new TemplateApi<InsertDataDTO>(
                    new InsertDataDTO
                    {
                        Data = new Dictionary<string, object>
                        {
                            { "Id", itemIdInsert }
                        }
                    },
                    null,
                    "Thêm mới dữ liệu vào ứng dụng thành công!",
                    true, 0, 0, 0, 0
                );
            }
            catch (SqlException ex)
            {
                if (ex.Number == 2627 || ex.Number == 2601)
                {
                    var match = Regex.Match(ex.Message, @"'UQ_(?<table>.+)_(?<column>.+)'");
                    var column = match.Success ? match.Groups["column"].Value : "một trường dữ liệu";

                    return new TemplateApi<InsertDataDTO>(null, null, $"Giá trị bị trùng. Vui lòng nhập giá trị khác.", false, 0, 0, 0, 0);
                }
                else
                    throw;
            }

        }
        catch (Exception ex)
        {
            tran.Rollback();

            return new TemplateApi<InsertDataDTO>(null, null, ex.Message, false, 0, 0, 0, 0);
        }

    }

    public async Task<TemplateApi<InsertDataDTO>> UpdateDataInAppAsync(Dictionary<string, object> result, AppDTO app, Guid idUserCurrent, string nameUserCurrent)
    {
        using IDbConnection connection = new SqlConnection(_configuration.GetConnectionString("DBConnection"));
        connection.Open();
        using var tran = connection.BeginTransaction();
        try
        {
            Guid itemIdUpdate = Guid.Parse(result["idTableNew"]!.ToString()!);
            result["UpdatedAt"] = DateTime.Now;

            if ((result.ContainsKey("Attachment") == true && result["Attachment"] != null))
            {
                result["Attachment"] = JsonSerializer.Serialize(result["Attachment"]);
            }

            bool sendApproval = false;
            Guid userIdNextStep = Guid.Empty;
            string message = string.Empty;

            if (result.ContainsKey("userId") && result["userId"] != null)
            {
                userIdNextStep = Guid.Parse(result["userId"].ToString());
            }

            if (result.ContainsKey("message") && result["message"] != null)
            {
                message = result["message"].ToString();
            }

            if (result.TryGetValue("sendApproval", out var value) && value != null)
            {
                if (bool.TryParse(value.ToString(), out var parsed))
                {
                    sendApproval = parsed;
                }
                else if (int.TryParse(value.ToString(), out var num))
                {
                    sendApproval = num == 1;
                }
            }


            result.Remove("userId");
            result.Remove("message");
            result.Remove("sendApproval");



            var appCode = app.AppCode;
            var tableName = app.AppName;

            var appFields = await connection.QueryAsync<AppFieldDTO>(AppFieldSqlQueries.QueryGetByAppId, new { AppId = app.Id }, transaction: tran);

            foreach (var appField in appFields)
            {
                appField.Field = await connection.QueryFirstOrDefaultAsync<FieldDTO>(AppFieldSqlQueries.QueryGetFieldById, new { Id = appField.FieldId }, transaction: tran);

                if (appField.Field == null)
                {
                    throw new Exception($"Không thể cập nhật dữ liệu do trường dữ liệu {appField.Name} không tồn tại.");
                }
                else if (result.ContainsKey(appField.Key!) == false && appField.IsRequired)
                {
                    throw new Exception($"Vui lòng nhập dữ liệu cho trường {appField.Name}.");
                }
                else if (result.ContainsKey(appField.Key!) && appField.Field.Type == FieldTypeDTO.Details && appField.IsRequired)
                {
                    var detailRows = result[appField.Key!] as List<object>;

                    if (detailRows == null || detailRows.Count == 0)
                    {
                        throw new Exception($"Vui lòng nhập dữ liệu cho trường {appField.Name}.");
                    }
                }
                else if (result.ContainsKey(appField.Key!) && result[appField.Key!] == null && appField.IsRequired)
                {
                    throw new Exception($"Vui lòng nhập dữ liệu cho trường {appField.Name}.");
                }

                // xử lý data
                if (
                        result.ContainsKey(appField.Key!) &&
                        (appField.Field.Type == FieldTypeDTO.ListUser && appField.IsMultiple == true) ||
                        (appField.Field.Type == FieldTypeDTO.ListUnit && appField.IsMultiple == true) ||
                        (appField.Field.Type == FieldTypeDTO.Checkbox) ||
                        (appField.Field.Type == FieldTypeDTO.Location) ||
                        (appField.Field.Type == FieldTypeDTO.File)
                    )
                {
                    result[appField.Key!] = JsonSerializer.Serialize(result[appField.Key!]);
                }
            }

            foreach (var appField in appFields.Where(e => e.Field != null && e.Field.Type == FieldTypeDTO.Details))
            {
                var appDetails = await connection.QueryFirstOrDefaultAsync<AppDTO>(AppSqlQueries.QueryGetByIdApp, new { Id = appField.AppIdDetails }, transaction: tran);

                if (appDetails == null)
                {
                    return new TemplateApi<InsertDataDTO>(null, null, $"Có lỗi khi thêm dữ liệu cho trường: {appField.Name} !", false, 0, 0, 0, 0);
                }
                else if (result.ContainsKey(appField.Key!) == false && appField.IsRequired == false)
                {
                    continue;
                }

                var detailRowsObject = result[appField.Key!] as List<object>;

                if (detailRowsObject == null || detailRowsObject.Count == 0)
                {
                    result.Remove(appField.Key!);
                    continue;
                }

                var appFieldsDetails = await connection.QueryAsync<AppFieldDTO>(AppFieldSqlQueries.QueryGetByAppId, new { AppId = appDetails.Id }, transaction: tran);

                if (appFieldsDetails == null || appFieldsDetails.Count() == 0)
                {
                    return new TemplateApi<InsertDataDTO>(null, null, $"Không tìm thấy trường chi tiết cho ứng dụng {appDetails.AppName} !", false, 0, 0, 0, 0);
                }

                List<Guid> listIdsNotDel = new List<Guid>();

                foreach (var detailRowObject in detailRowsObject)
                {
                    if (detailRowObject is not Dictionary<string, object> detailRow)
                        continue;


                    bool isUpdate = detailRow.ContainsKey("Id") && detailRow["Id"] != null && !string.IsNullOrEmpty(detailRow["Id"].ToString());

                    detailRow["CreatedAt"] = DateTime.Now;
                    detailRow["UpdatedAt"] = DateTime.Now;
                    detailRow["CreatedBy"] = idUserCurrent;
                    detailRow["Status"] = 0;
                    detailRow["Attachment"] = null!;
                    detailRow["OriginalFileName"] = null!;
                    detailRow["IsLinked"] = null!;
                    if ((detailRow.ContainsKey("Attachment") == true && detailRow["Attachment"] != null))
                    {
                        detailRow["Attachment"] = JsonSerializer.Serialize(result["Attachment"]);
                    }


                    foreach (var appFieldDetail in appFieldsDetails)
                    {
                        appFieldDetail.Field = await connection.QueryFirstOrDefaultAsync<FieldDTO>(AppFieldSqlQueries.QueryGetFieldById, new { Id = appFieldDetail.FieldId }, transaction: tran);

                        if (detailRow.ContainsKey(appFieldDetail.Key!))
                        {
                            detailRow[appFieldDetail.Key!] = HelperUtilities.ConvertJsonElementToObject(detailRow[appFieldDetail.Key!]);

                            if (
                                        detailRow.ContainsKey(appFieldDetail.Key!) &&
                                        (appFieldDetail.Field.Type == FieldTypeDTO.ListUser && appFieldDetail.IsMultiple == true) ||
                                        (appFieldDetail.Field.Type == FieldTypeDTO.ListUnit && appFieldDetail.IsMultiple == true) ||
                                        (appFieldDetail.Field.Type == FieldTypeDTO.Checkbox) ||
                                        (appFieldDetail.Field.Type == FieldTypeDTO.Location) ||
                                        (appFieldDetail.Field.Type == FieldTypeDTO.File)
                                    )
                            {
                                detailRow[appFieldDetail.Key!] = JsonSerializer.Serialize(detailRow[appFieldDetail.Key!]);
                            }
                        }
                        else
                        {
                            detailRow[appFieldDetail.Key!] = null!;
                        }
                    }


                    if (isUpdate == false)
                    {
                        detailRow["Id"] = Guid.NewGuid();
                        detailRow["ReferenceCode"] = await _referenceService.GenerateAsync(connection, tran, appDetails.AppCode!, appDetails.Prefix!);
                        detailRow["Title"] = "Phiếu chi tiết được sinh ra từ ứng dụng: " + app.AppName;
                        detailRow[appField.Key!] = itemIdUpdate;

                        await InsertDetailsAsync(connection, tran, detailRow, appDetails.AppCode!);

                        listIdsNotDel.Add(Guid.Parse(detailRow["Id"].ToString()!));
                    }
                    else
                    {
                        detailRow.Remove("CreatedAt");
                        detailRow.Remove("CreatedBy");
                        detailRow.Remove("Status");
                        detailRow.Remove("ReferenceCode");
                        detailRow.Remove("Title");
                        detailRow.Remove("IsLinked");

                        await UpdateDetailsAsync(connection, tran, detailRow, appDetails.AppCode!);

                        listIdsNotDel.Add(Guid.Parse(detailRow["Id"].ToString()!));
                    }
                }

                if (listIdsNotDel.Count() > 0) await connection.ExecuteAsync($@"DELETE FROM [{appDetails.AppCode}] WHERE Id NOT IN @Ids AND [{appField.Key!}] = @IdParent", new { Ids = listIdsNotDel, IdParent = itemIdUpdate }, transaction: tran);

                result.Remove(appField.Key!);
            }

            foreach (var appFieldLookup in appFields.Where(e => e.Field != null && e.Field.Type == FieldTypeDTO.Lookup))
            {
                if (appFieldLookup.IsMultiple == false)
                {
                    var rawValue = result[appFieldLookup.Key!]?.ToString();

                    if (appFieldLookup.IsRequired && string.IsNullOrWhiteSpace(rawValue))
                    {
                        return new TemplateApi<InsertDataDTO>(null, null, $"Trường {appFieldLookup.Name} là bắt buộc!", false, 0, 0, 0, 0);
                    }

                    if (!string.IsNullOrWhiteSpace(rawValue))
                    {
                        Guid id;
                        if (Guid.TryParse(rawValue, out id))
                        {
                            result[appFieldLookup.Key!] = id;
                        }
                        else
                        {
                            return new TemplateApi<InsertDataDTO>(null, null, $"Giá trị không hợp lệ cho trường: {appFieldLookup.Name}!", false, 0, 0, 0, 0
                            );
                        }
                    }
                    else
                    {
                        result[appFieldLookup.Key!] = null;
                    }

                    continue;
                }


                var appLookup = await connection.QueryFirstOrDefaultAsync<AppDTO>(AppSqlQueries.QueryGetByIdApp, new { Id = appFieldLookup.AppIdLookup }, transaction: tran);

                if (appLookup == null)
                {
                    return new TemplateApi<InsertDataDTO>(null, null, $"Có lỗi khi thêm dữ liệu cho trường: {appFieldLookup.Name} !", false, 0, 0, 0, 0);
                }
                else if (result.ContainsKey(appFieldLookup.Key!) == false && appFieldLookup.IsRequired == false)
                {
                    continue;
                }
                var rawData = result[appFieldLookup.Key!];

                if (rawData is IEnumerable<object> list)
                {
                    await connection.ExecuteAsync($@"DELETE FROM [{appFieldLookup.Key!}] WHERE [{app.AppCode}] = @Id", new { Id = itemIdUpdate }, transaction: tran);

                    foreach (var idChildren in list)
                    {
                        var lookupData = new Dictionary<string, object?>
                        {
                            ["Id"] = Guid.NewGuid(),
                            ["CreatedAt"] = DateTime.Now,
                            ["UpdatedAt"] = DateTime.Now,
                            ["CreatedBy"] = idUserCurrent,
                            ["Status"] = 0,
                            ["Attachment"] = null,
                            ["OriginalFileName"] = null,
                            [app.AppCode!] = itemIdUpdate,
                            [appLookup.AppCode!] = idChildren
                        };
                        await InsertLookupAsync(connection, tran, lookupData!, appFieldLookup.Key!);
                    }
                }

                result.Remove(appFieldLookup.Key!);
            }

            result.Remove("CreatedAt");
            result.Remove("CreatedBy");
            result.Remove("ReferenceCode");
            result.Remove("IsLinked");
            result.Remove("OriginalFileName");

            var columnKeys = result.Keys.Where(k => k != "appId" && k != "idTableNew").ToList();

            var setClause = string.Join(", ", columnKeys.Select(k => $"[{k}] = @{k}"));

            await connection.ExecuteAsync($"UPDATE [{appCode}] SET {setClause} WHERE Id = @idTableNew", result, transaction: tran);


            var jsonContent = JsonSerializer.Serialize(result, new JsonSerializerOptions
            {
                WriteIndented = false,
                Encoder = System.Text.Encodings.Web.JavaScriptEncoder.UnsafeRelaxedJsonEscaping
            });

            var referenceCode = await connection.QueryFirstOrDefaultAsync<string>($@"SELECT ReferenceCode FROM [{app.AppCode}] Where Id = @Id", new { Id = itemIdUpdate }, transaction: tran);

            await connection.QueryAsync(AppLogSqlQueries.QueryInsert, new AppLogDTO
            {
                Id = Guid.NewGuid(),
                AppId = app.Id,
                ItemId = itemIdUpdate,
                ParentItemId = null,
                ReferenceCode = referenceCode,
                ParentReferenceCode = null,
                UserId = idUserCurrent,
                UserName = nameUserCurrent,
                Action = StatusConst.AppLog.EDIT,
                Description = jsonContent,
                UpdatedAt = DateTime.Now,
                CreatedAt = DateTime.Now,
            }, transaction: tran);


            var workflowIntance = await connection.QueryFirstOrDefaultAsync<WorkflowInstances>(WorkflowInstancesSqlQueries.QueryGetByItemId, new { ItemId = itemIdUpdate }, tran);

            if (workflowIntance != null)
            {
                if (workflowIntance.IsTerminated || workflowIntance.IsCompleted || workflowIntance.IsAssignment)
                {
                    throw new Exception("Dữ liệu này đã hoàn tất nên không thể chỉnh sửa!");
                }
                else if (workflowIntance.IsRequestToChange == true)
                {
                    if (workflowIntance.UserId != idUserCurrent)
                    {
                        throw new Exception("Bạn không có quyền chỉnh sửa dữ liệu này!");
                    }
                    else if (sendApproval == true)
                    {
                        var workflowApp = await connection.QueryFirstOrDefaultAsync<WorkflowApp>(WorkflowAppSqlQueries.QueryGetAppId, new { AppId = app.Id }, tran);

                        if (workflowApp != null)
                        {
                            await _workFlowRepository.ResubmitWorkflowAsync(connection, tran, app.Id, itemIdUpdate, idUserCurrent, workflowApp.TemplateId, userIdNextStep, message);
                        }
                    }
                }
            }
            else
            {
                if (app.HasWorkflowConfig && sendApproval == true)
                {
                    var workflowApp = await connection.QueryFirstOrDefaultAsync<WorkflowApp>(WorkflowAppSqlQueries.QueryGetAppId, new { AppId = app.Id }, tran);

                    if (workflowApp != null)
                    {
                        await _workFlowRepository.InsertStepWorkFlowOfApp(connection, tran, app.Id, itemIdUpdate, idUserCurrent, workflowApp.TemplateId, userIdNextStep, message);
                    }

                }
            }


            tran.Commit();

            return new TemplateApi<InsertDataDTO>(null, null, "Chỉnh sửa dữ liệu thành công", true, 0, 0, 0, 0);
        }
        catch (Exception ex)
        {
            return new TemplateApi<InsertDataDTO>(null, null, "Chỉnh sửa dữ liệu trong ứng dụng không thành công. Chi tiết lỗi: " + ex.Message, false, 0, 0, 0, 0);
        }

    }


    public async Task<TemplateApi<AppDTO>> RemoveListAsync(List<Guid> ids, Guid idUserCurrent, string fullName)
    {
        using IDbConnection connection = new SqlConnection(_configuration.GetConnectionString("DBConnection"));
        connection.Open();
        using var tran = connection.BeginTransaction();

        try
        {
            foreach (var id in ids)
            {
                var appDataLink = await connection.QueryFirstOrDefaultAsync<AppDataLinkConfig>(AppDataLinkConfigQueries.QueryGetByTargetAppId, new { TargetAppId = id }, transaction: tran);

                if (appDataLink != null)
                {
                    var appSource = await connection.QueryFirstOrDefaultAsync<App>(AppSqlQueries.QueryGetByIdApp, new { Id = appDataLink.SourceAppId }, transaction: tran);

                    var appTarget = await connection.QueryFirstOrDefaultAsync<App>(AppSqlQueries.QueryGetByIdApp, new { Id = appDataLink.TargetAppId }, transaction: tran);

                    if (appSource == null || appTarget == null)
                    {
                        return new TemplateApi<AppDTO>(null, null, "Có lỗi khi xóa ứng dụng.", false, 0, 0, 0, 0);
                    }

                    return new TemplateApi<AppDTO>(null, null, $"Không thể xóa ứng dụng {appTarget.AppName} vì bạn đang sinh dữ liệu tự động ở ứng dụng {appSource.AppName}.", false, 0, 0, 0, 0);
                }

                var app = await connection.QueryFirstOrDefaultAsync<App>(AppSqlQueries.QueryGetByIdApp, new { Id = id }, transaction: tran);

                if (app == null)
                {
                    return new TemplateApi<AppDTO>(null, null, "Có ứng dụng không tồn tại trong hệ thống !", false, 0, 0, 0, 0);
                }


                var rowCount = await connection.ExecuteScalarAsync<int>($@"SELECT COUNT(*) FROM [{app.AppCode}]", transaction: tran);

                if (rowCount > 0)
                {
                    return new TemplateApi<AppDTO>(null, null, $"Không thể xóa ứng dụng {app.AppName}, do ứng dụng này đã tồn tại dữ liệu của người dùng nhập.", false, 0, 0, 0, 0);
                }

                var checkAppDetails = await connection.QueryFirstOrDefaultAsync<App>(AppSqlQueries.QueryCheckDeleteByAppIdDetails, new { AppIdDetails = id }, transaction: tran);

                var checkAppLookup = await connection.QueryFirstOrDefaultAsync<App>(AppSqlQueries.QueryCheckDeleteByAppIdLookup, new { AppIdLookup = id }, transaction: tran);

                if (checkAppDetails != null || checkAppLookup != null)
                {
                    return new TemplateApi<AppDTO>(null, null, $"Không thể xóa ứng dụng {app.AppName}, do ứng dụng này đang được sử dụng.", false, 0, 0, 0, 0);
                }

                var menuApp = await connection.QueryFirstOrDefaultAsync<MenuApp>(MenuAppSqlQueries.QueryGetByAppId, new { AppId = id }, transaction: tran);

                if (menuApp != null)
                {
                    await connection.ExecuteAsync(MenuAppSqlQueries.QueryDeleteMenuAppByMenuId, new { MenuId = menuApp.MenuId }, tran);
                    await connection.ExecuteAsync(MenusSqlQueries.QueryDeleteMenus, new { Id = menuApp.MenuId }, tran);
                    await connection.ExecuteAsync(MenusSqlQueries.QueryDeleteMenuRoleMappingByMenuId, new { MenuId = menuApp.MenuId }, tran);
                    await connection.ExecuteAsync(MenusSqlQueries.QueryDeleteMenuDepartmentMappingByMenuId, new { MenuId = menuApp.MenuId }, tran);
                    await connection.ExecuteAsync(MenusSqlQueries.QueryDeleteMenuUserMappingByMenuId, new { MenuId = menuApp.MenuId }, tran);
                    await connection.ExecuteAsync(MappingMenuQueries.QueryDeleteMappingMenuByIdMenu, new { IdMenu = menuApp.MenuId }, tran);

                }

                var analysts = (await connection.QueryAsync<Analyst>(AnalystSqlQueries.GetAnalystByAppId, new { AppId = id }, transaction: tran)).ToList();

                foreach (var item in analysts)
                {
                    var menuAnalyst = await connection.QueryFirstOrDefaultAsync<MenuAnalyst>(MenusSqlQueries.QueryGetMenuAnalystByAnalystId, new { AnalystId = item.Id }, transaction: tran);

                    if (menuAnalyst != null)
                    {
                        await connection.ExecuteAsync(MenuAppSqlQueries.QueryDeleteMenuAppByMenuId, new { MenuId = menuAnalyst.MenuId }, tran);

                        await connection.ExecuteAsync(MenusSqlQueries.QueryDeleteMenuAnalystByAnalystId, new { AnalystId = item.Id }, tran);

                        await connection.ExecuteAsync(MenusSqlQueries.QueryDeleteMenus, new { Id = menuAnalyst.MenuId }, tran);

                        await connection.ExecuteAsync(MappingMenuQueries.QueryDeleteMappingMenuByIdMenu, new { IdMenu = menuAnalyst.MenuId }, tran);
                    }
                }
            }



            await connection.ExecuteAsync(AppDataLinkConfigQueries.DeleteListBySourceAppId, new { Ids = ids }, tran);

            await connection.ExecuteAsync(AppSqlQueries.QueryUpdateDeleteApp, new { Ids = ids, UpdatedAt = DateTime.Now }, tran);

            var diaries = ids.Select(id => new Diary
            {
                Id = Guid.NewGuid(),
                Content = $"{fullName} đã xóa từ bảng App",
                UserId = idUserCurrent,
                UserName = fullName,
                DateCreate = DateTime.Now,
                Title = "Xóa từ CSDL",
                Operation = "Delete",
                Table = "App",
                IsSuccess = true,
                WithId = id
            }).ToList();

            await connection.ExecuteAsync(DiarySqlQueries.QuerySaveDiary, diaries, tran);

            tran.Commit();
            return new TemplateApi<AppDTO>(null, null, "Xóa thành công !", true, 0, 0, 0, 0);
        }
        catch (Exception)
        {
            // roll the transaction back
            tran.Rollback();
            throw;
        }
    }


    public async Task<TemplateApi<AppDTO>> RemoveListDataAsync(List<Guid> ids, Guid appId, Guid idUserCurrent, string fullName)
    {
        using IDbConnection connection = new SqlConnection(_configuration.GetConnectionString("DBConnection"));
        connection.Open();
        using var tran = connection.BeginTransaction();

        try
        {
            var app = await connection.QueryFirstOrDefaultAsync<App>(AppSqlQueries.QueryGetByIdApp, new { Id = appId }, transaction: tran);

            if (app == null)
            {
                tran.Rollback();

                return new TemplateApi<AppDTO>(null, null, "Không tìm thấy App !", false, 0, 0, 0, 0);
            }

            foreach (var id in ids)
            {
                var workflowIntance = await connection.QueryFirstOrDefaultAsync<WorkflowInstances>(WorkflowInstancesSqlQueries.QueryGetByItemId, new { ItemId = id }, tran);

                if (workflowIntance != null)
                {
                    tran.Rollback();

                    return new TemplateApi<AppDTO>(null, null, "Có dữ liệu đã tồn tại trong quy trình nên không thể xóa!", false, 0, 0, 0, 0);
                }

                var referenceCode = await connection.QueryFirstOrDefaultAsync<string>($@"SELECT ReferenceCode FROM [{app.AppCode}] Where Id = @Id", new { Id = id }, transaction: tran);

                var appLog = new AppLogDTO()
                {
                    Id = Guid.NewGuid(),
                    AppId = app.Id,
                    ItemId = id,
                    ParentItemId = null,
                    ReferenceCode = referenceCode,
                    ParentReferenceCode = null,
                    UserId = idUserCurrent,
                    UserName = fullName,
                    UpdatedAt = DateTime.Now,
                    CreatedAt = DateTime.Now,
                    Action = StatusConst.AppLog.DELETE,
                    Description = $"{fullName} đã thực hiện xóa dữ liệu"
                };

                await connection.ExecuteAsync(AppLogSqlQueries.QueryInsert, appLog, transaction: tran);
            }

            var tableName = app.AppCode;

            var appFields = await connection.QueryAsync<AppFieldDTO>(AppFieldSqlQueries.QueryGetByAppId, new { AppId = app.Id }, transaction: tran);

            foreach (var appField in appFields)
            {
                appField.Field = await connection.QueryFirstOrDefaultAsync<FieldDTO>(AppFieldSqlQueries.QueryGetFieldById, new { Id = appField.FieldId }, transaction: tran);

                if (appField.Field == null) continue;

                if (appField.Field.Type == FieldTypeDTO.Details)
                {
                    var appDetails = await connection.QueryFirstOrDefaultAsync<App>(AppSqlQueries.QueryGetByIdApp, new { Id = appField.AppIdDetails }, transaction: tran);

                    if (appDetails == null) continue;

                    await connection.ExecuteAsync($@"DELETE FROM [{appDetails.AppCode}] WHERE [{appField.Key}] IN @Ids", new { Ids = ids }, tran);
                }
                else if (appField.Field.Type == FieldTypeDTO.Lookup && appField.IsMultiple == true)
                {
                    var appLookup = await connection.QueryFirstOrDefaultAsync<App>(AppSqlQueries.QueryGetByIdApp, new { Id = appField.AppIdLookup }, transaction: tran);

                    if (appLookup == null) continue;

                    await connection.ExecuteAsync($@"DELETE FROM [{appField.Key!}] WHERE [{tableName}] IN @Ids", new { Ids = ids }, tran);
                }
            }

            await connection.ExecuteAsync($@"DELETE FROM [dbo].[{tableName}] WHERE Id IN @Ids", new { Ids = ids }, tran);

            var diaries = ids.Select(id => new Diary
            {
                Id = Guid.NewGuid(),
                Content = $"{fullName} đã xóa từ bảng {tableName}",
                UserId = idUserCurrent,
                UserName = fullName,
                DateCreate = DateTime.Now,
                Title = "Xóa từ CSDL",
                Operation = "Delete",
                Table = $"{tableName}",
                IsSuccess = true,
                WithId = id
            }).ToList();

            await connection.ExecuteAsync(DiarySqlQueries.QuerySaveDiary, diaries, tran);

            tran.Commit();

            return new TemplateApi<AppDTO>(null, null, "Xóa dữ liệu thành công !", true, 0, 0, 0, 0);
        }
        catch (Exception ex)
        {
            tran.Rollback();
            throw;
        }
    }


    public async Task<TemplateApi<AppDTO>> UpdateAsync(AppDTO model, Guid idUserCurrent, string fullName)
    {
        using IDbConnection connection = new SqlConnection(_configuration.GetConnectionString("DBConnection"));
        connection.Open();
        using var tran = connection.BeginTransaction();

        try
        {

            var app = model.Adapt<App>();

            var appData = await connection.QueryFirstOrDefaultAsync<App>(AppSqlQueries.QueryGetByIdApp, new { Id = app.Id }, transaction: tran);

            if (appData == null)
            {
                tran.Rollback();

                return new TemplateApi<AppDTO>(null, null, "Không tìm thấy App !", false, 0, 0, 0, 0);
            }

            var tableName = appData.AppCode;

            var checkDataQuery = $@"SELECT COUNT(*) FROM [{tableName}]";

            var rowCount = await connection.ExecuteScalarAsync<int>(checkDataQuery, transaction: tran);

            if (rowCount > 0)
            {
                return new TemplateApi<AppDTO>(null, null, "Không thể chỉnh sửa, do ứng dụng này đã tồn tại dữ liệu của người dùng nhập.", false, 0, 0, 0, 0);
            }


            await connection.ExecuteAsync(AppSqlQueries.QueryUpdateApp, app, tran);

            var diary = new Diary()
            {
                Id = Guid.NewGuid(),
                Content = $"{fullName} đã cập nhật bảng App",
                UserId = idUserCurrent,
                UserName = fullName,
                DateCreate = DateTime.Now,
                Title = "Cập nhật CSDL",
                Operation = "Update",
                Table = "App",
                IsSuccess = true,
                WithId = model.Id
            };

            await connection.ExecuteAsync(DiarySqlQueries.QuerySaveDiary, diary, tran);

            tran.Commit();

            return new TemplateApi<AppDTO>(null, null, "Cập nhật thành công !", true, 0, 0, 0, 0);
        }
        catch (Exception)
        {
            // roll the transaction back
            tran.Rollback();
            throw;
        }
    }


    public async Task<TemplateApi<AppDTO>> ActiveListApp(List<Guid> idsApp, Guid idUserCurrent, string fullName)
    {
        using IDbConnection connection = new SqlConnection(_configuration.GetConnectionString("DBConnection"));
        connection.Open();
        using var tran = connection.BeginTransaction();
        try
        {

            await connection.ExecuteAsync(AppSqlQueries.QueryActiveListApp, new { IdsApp = idsApp, UpdatedAt = DateTime.Now }, transaction: tran);

            var diaries = idsApp.Select(id => new Diary
            {
                Id = Guid.NewGuid(),
                Content = $"{fullName} đã kích hoạt từ bảng App",
                UserId = idUserCurrent,
                UserName = fullName,
                DateCreate = DateTime.Now,
                Title = "Xóa từ CSDL",
                Operation = "Delete",
                Table = $"App",
                IsSuccess = true,
                WithId = id
            }).ToList();

            await connection.ExecuteAsync(DiarySqlQueries.QuerySaveDiary, diaries, tran);

            tran.Commit();

            return new TemplateApi<AppDTO>(null, null, "Kích hoạt thành công !", true, 0, 0, 0, 0);
        }
        catch (Exception ex)
        {
            tran.Rollback();
            return new TemplateApi<AppDTO>(null, null, "Kích hoạt không thành công !" + ex.Message, false, 0, 0, 0, 0);
        }
    }


    public async Task<TemplateApi<AppDTO>> InsertPermissions(AppPermissions appPermissions, Guid idUserCurrent, string nameUserCurrent)
    {
        using IDbConnection connection = new SqlConnection(_configuration.GetConnectionString("DBConnection"));
        connection.Open();
        using var tran = connection.BeginTransaction();

        try
        {
            // Xóa trước
            await connection.ExecuteAsync(AppSqlQueries.QueryDeleteAppDepartmentMapping, new { AppId = appPermissions.AppId }, transaction: tran);
            await connection.ExecuteAsync(AppSqlQueries.QueryDeleteAppRoleMapping, new { AppId = appPermissions.AppId }, transaction: tran);

            // Thêm mới nếu có dữ liệu
            var hasUnits = appPermissions.UnitIds?.Any() == true;
            var hasRoles = appPermissions.RoleIds?.Any() == true;

            if (hasUnits)
            {
                foreach (var unitId in appPermissions.UnitIds!)
                {
                    var departmentMapping = new AppDepartmentMappingDTO
                    {
                        Id = Guid.NewGuid(),
                        AppId = appPermissions.AppId,
                        UnitId = unitId,
                        IsDeleted = false,
                        Created = DateTime.Now,
                        Modified = DateTime.Now,
                        CreatedById = idUserCurrent,
                        ModifiedById = idUserCurrent,
                        CreatedBy = nameUserCurrent,
                        ModifiedBy = nameUserCurrent,
                        CreatedByFullName = nameUserCurrent,
                        ModifiedByFullName = nameUserCurrent
                    };

                    await connection.ExecuteAsync(AppSqlQueries.QueryInsertAppDepartmentMapping, departmentMapping, transaction: tran);
                }
            }

            if (hasRoles)
            {
                foreach (var roleId in appPermissions.RoleIds!)
                {
                    var roleMapping = new AppRoleMappingDTO
                    {
                        Id = Guid.NewGuid(),
                        AppId = appPermissions.AppId,
                        RoleId = roleId,
                        IsDeleted = false,
                        Created = DateTimeOffset.Now,
                        Modified = DateTimeOffset.Now,
                        CreatedById = idUserCurrent,
                        ModifiedById = idUserCurrent,
                        CreatedBy = nameUserCurrent,
                        ModifiedBy = nameUserCurrent,
                        CreatedByFullName = nameUserCurrent,
                        ModifiedByFullName = nameUserCurrent
                    };

                    await connection.ExecuteAsync(AppSqlQueries.QueryInsertAppRoleMapping, roleMapping, transaction: tran);
                }
            }

            tran.Commit();

            return new TemplateApi<AppDTO>(null, null, "Thao tác cấu hình phân quyền thành công!", true, 0, 0, 0, 0);
        }
        catch (Exception ex)
        {
            tran.Rollback();
            return new TemplateApi<AppDTO>(null, null, "Kích hoạt không thành công !" + ex.Message, false, 0, 0, 0, 0);
        }
    }


    public async Task<TemplateApi<AppPermissions>> GetListRolePermissionByAppId(Guid appId)
    {
        using IDbConnection connection = new SqlConnection(_configuration.GetConnectionString("DBConnection"));
        connection.Open();

        var data = (await connection.QueryAsync<AppRoleMappingDTO>(AppSqlQueries.QueryGetAppRoleMappingByAppId, new { AppId = appId })).ToList();

        var roleIds = data?.Select(u => u.RoleId).Distinct().ToList() ?? new List<Guid>();

        AppPermissions appPermissions = new AppPermissions();

        if (roleIds != null && roleIds.Count > 0)
        {
            appPermissions.AppId = appId;
            appPermissions.RoleIds = roleIds;
        }
        ;

        return new Pagination().HandleGetByIdRespond(appPermissions);
    }


    public async Task<TemplateApi<AppPermissions>> GetListUnitPermissionByAppId(Guid appId)
    {
        using IDbConnection connection = new SqlConnection(_configuration.GetConnectionString("DBConnection"));
        connection.Open();

        var data = (await connection.QueryAsync<AppDepartmentMappingDTO>(AppSqlQueries.QueryGetAppDepartmentMappingByAppId, new { AppId = appId })).ToList();

        var unitIds = data?.Select(u => u.UnitId).Distinct().ToList() ?? new List<Guid>();

        AppPermissions appPermissions = new AppPermissions();

        if (unitIds != null && unitIds.Count > 0)
        {
            appPermissions.AppId = appId;
            appPermissions.UnitIds = unitIds;
        }
        ;

        return new Pagination().HandleGetByIdRespond(appPermissions);
    }


    public async Task<TemplateApi<AppFieldCustom>> GetDataInApp(Guid appId, int? status, DateTime? fromDate, DateTime? toDate, Guid idUserCurrent)
    {
        using IDbConnection connection = new SqlConnection(_configuration.GetConnectionString("DBConnection"));
        connection.Open();


        var app = (await connection.QueryFirstOrDefaultAsync<AppDTO>(AppSqlQueries.QueryGetByIdApp, new { Id = appId }));

        if (app == null)
        {
            return new TemplateApi<AppFieldCustom>(null, null, "Không tìm thấy ứng dụng !", false, 0, 0, 0, 0);
        }

        var user = (await connection.QueryFirstOrDefaultAsync<UserDTO>(UserSqlQueries.UserById, new { Id = idUserCurrent }));

        if (user == null)
        {
            return new TemplateApi<AppFieldCustom>(null, null, "Không tìm thấy người dùng !", false, 0, 0, 0, 0);
        }


        var roles = (await connection.QueryAsync<Role>(RoleSqlQueries.GetRoleByIdUser, new { IdUser = idUserCurrent })).ToList();

        var units = (await connection.QueryAsync<Unit>(UnitSqlQueries.QueryUnitParentAndChillNew, new { Id = user.UnitId })).ToList();


        var appField = (await connection.QueryAsync<AppFieldDTO>(AppFieldSqlQueries.QueryGetByAppId, new { AppId = app.Id })).ToList();

        foreach (var item in appField)
        {
            item.Field = await connection.QueryFirstOrDefaultAsync<FieldDTO>(AppFieldSqlQueries.QueryGetFieldById, new { Id = item.FieldId });

            if (item.Field.Type == FieldTypeDTO.Dropdown || item.Field.Type == FieldTypeDTO.Radio || item.Field.Type == FieldTypeDTO.Checkbox)
            {
                var options = await connection.QueryAsync<FieldOptionDTO>(FieldOptionQueries.QueryGetFieldOptionsByAppFieldId, new { AppFieldId = item.Id });

                item.Options = options.ToList();
            }
        }

        var parameters = new DynamicParameters();
        var conditions = new List<string>();

        // Nếu không phải Admin và không có Workflow, chỉ lấy dữ liệu của người tạo
        if (!app.HasWorkflowConfig && !roles.Exists(e => e.IsAdmin))
        {
            conditions.Add("CreatedBy = @CreatedBy");
            parameters.Add("@CreatedBy", idUserCurrent);
        }

        if (status.HasValue)
        {
            conditions.Add("Status = @Status");
            parameters.Add("@Status", status.Value);
        }

        // Lọc theo thời gian nếu có
        if (fromDate != null && toDate != null)
        {
            conditions.Add("CreatedAt BETWEEN @FromDate AND @ToDate");
            parameters.Add("@FromDate", fromDate.Value.Date); // lấy phần ngày nếu cần
            parameters.Add("@ToDate", toDate.Value.Date.AddDays(1).AddTicks(-1)); // kết thúc ngày
        }
        else if (fromDate != null)
        {
            conditions.Add("CreatedAt >= @FromDate");
            parameters.Add("@FromDate", fromDate.Value.Date);
        }
        else if (toDate != null)
        {
            conditions.Add("CreatedAt <= @ToDate");
            parameters.Add("@ToDate", toDate.Value.Date.AddDays(1).AddTicks(-1));
        }

        // Ghép điều kiện WHERE
        string whereClause = conditions.Count > 0 ? "WHERE " + string.Join(" AND ", conditions) : "";

        // Câu truy vấn cuối cùng
        string queryDynamicTable = $"SELECT * FROM [{app.AppCode}] {whereClause} ORDER BY CreatedAt DESC";

        // Thực thi
        var result = await connection.QueryAsync(queryDynamicTable, parameters);


        List<Dictionary<string, object>> dataDict = result
                                                        .Select(row => (IDictionary<string, object>)row)
                                                        .Select(dict => dict.ToDictionary(kv => kv.Key, kv => kv.Value))
                                                        .ToList();

        var dataExpando = HelperUtilities.ConvertDictListToExpando(dataDict);


        var appFieldCustom = new AppFieldCustom()
        {
            App = app,
            AppFields = appField,
            Data = HelperUtilities.ConvertDictListToDynamic(dataDict)
        };

        return new Pagination().HandleGetByIdRespond(appFieldCustom.Adapt<AppFieldCustom>());
    }


    public async Task<TemplateApi<AppFileDynamicDTO>> GetAllAppFileByAppId(int pageNumber, int pageSize, Guid appId, Guid itemId)
    {
        using IDbConnection connection = new SqlConnection(_configuration.GetConnectionString("DBConnection"));
        connection.Open();

        var appFile = (await connection.QueryAsync<AppFileDynamic>(AppFileDynamicSqlQueries.QuerySelectByAppIdAndItemId, new { AppId = appId, ItemId = itemId })).ToList();

        return new Pagination().HandleGetAllRespond(pageNumber, pageSize, appFile.Select(u => u.Adapt<AppFileDynamicDTO>()), appFile.Count);
    }


    public async Task<TemplateApi<AppFileDynamicDTO>> InsertAppFile(AppFileDynamic appFile, Guid idUserCurrent, string nameUserCurrent)
    {
        using IDbConnection connection = new SqlConnection(_configuration.GetConnectionString("DBConnection"));
        connection.Open();
        using var tran = connection.BeginTransaction();

        try
        {
            var user = await connection.QueryFirstOrDefaultAsync<User>(UserSqlQueries.UserById, new { Id = idUserCurrent }, tran);

            var roles = (await connection.QueryAsync<Role>(RoleSqlQueries.GetRoleByIdUser, new { IdUser = idUserCurrent }, tran)).ToList();

            var unit = (await connection.QueryFirstOrDefaultAsync<Unit>(UnitSqlQueries.GetByIdUnit, new { Id = user.UnitId }, tran));

            if (unit == null)
            {
                throw new Exception(@"Người dùng này chưa có phòng ban.");
            }
            else if (roles.Count() == 0)
            {
                throw new Exception(@"Người dùng này chưa được phân quyền.");
            }

            var app = await (connection.QueryFirstOrDefaultAsync<App>(AppSqlQueries.QueryGetByIdApp, new { Id = appFile.AppId }, tran));

            if (app == null)
            {
                throw new Exception("Không tìm thấy ứng dụng để thêm tệp.");
            }

            var workflowIns = await (connection.QueryFirstOrDefaultAsync<WorkflowInstances>(WorkflowInstancesSqlQueries.QueryGetByItemId, new { ItemId = appFile.ItemId }, tran));

            if (workflowIns == null)
            {
                throw new Exception("Phiếu này hiện tại đang là bản nháp nên chưa thể thêm tệp");
            }
            //else if (workflowIns.IsCompleted == true)
            //{
            //    throw new Exception("Phiếu này đã hoàn thành nên không thể thêm tệp");
            //}
            else if (workflowIns.IsTerminated == true)
            {
                throw new Exception("Phiếu này đã bị từ chối nên không thể thêm tệp");
            }
            else if (app.IsAllowAddFileWhenInWorkflow == false)
            {
                //var workflowTemplate = await connection.QueryFirstOrDefaultAsync<WorkflowTemplate>(WorkflowTemplateSqlQueries.QueryWorkflowTemplateByAppId, new { AppId = appFile.AppId }, tran);

                //if (workflowTemplate == null) throw new Exception("Không tìm thấy quy trình trong ứng dụng này.");

                //var steps = (await connection.QueryAsync<WorkflowStep>(WorkflowStepSqlQueries.QueryGetWorkflowStepByTemplateId, new { TemplateId = new List<Guid> { workflowTemplate.Id } }, tran)).ToList();

                //if (steps == null) throw new Exception("Không tìm thấy các bước trong quy trình của ứng dụng này.");

                //var lastStep = steps.LastOrDefault();

                //if (lastStep == null) throw new Exception("Không tìm thấy bước cuối cùng trong quy trình của ứng dụng này.");

                //if (!roles.Any(e => e.IsAdmin == true))
                //{
                //    if (!(
                //      (lastStep.IsDirectUnit && roles.Select(e => e.Id).Contains(lastStep.IdRoleAssign.Value)) ||
                //      (!lastStep.IsDirectUnit && roles.Select(e => e.Id).Contains(lastStep.IdRoleAssign.Value) && unit.Id == lastStep.IdUnitAssign)
                //    ))
                //    {
                //        throw new Exception("Bạn không có quyền thêm tệp.");
                //    }
                //}

            }

            await connection.ExecuteAsync(AppFileDynamicSqlQueries.QueryInsert, appFile, transaction: tran);

            tran.Commit();

            return new TemplateApi<AppFileDynamicDTO>(null, null, "Thêm mới tệp thành công!", true, 0, 0, 0, 0);
        }
        catch (Exception ex)
        {
            tran.Rollback();
            return new TemplateApi<AppFileDynamicDTO>(null, null, ex.Message, false, 0, 0, 0, 0);
        }
    }


    public async Task<TemplateApi<AppFileDynamicDTO>> DeleteListAppFile(List<Guid> ids, Guid idUserCurrent, string nameUserCurrent)
    {
        using IDbConnection connection = new SqlConnection(_configuration.GetConnectionString("DBConnection"));
        connection.Open();
        using var tran = connection.BeginTransaction();

        try
        {
            foreach (var id in ids)
            {
                var appFile = await (connection.QueryFirstOrDefaultAsync<AppFileDynamic>(AppFileDynamicSqlQueries.QueryGetById, new { Id = id }, tran));

                if (appFile == null)
                {
                    throw new Exception("Có dữ liệu đã được xóa");
                }
                else if (appFile.CreatedBy != idUserCurrent)
                {
                    throw new Exception("Bạn chỉ có thể xóa dữ liệu do chính bạn tạo.");
                }
                else
                {
                    var workflowIns = await (connection.QueryFirstOrDefaultAsync<WorkflowInstances>(WorkflowInstancesSqlQueries.QueryGetByItemId, new { ItemId = appFile.ItemId }, tran));

                    if (workflowIns == null)
                    {
                        throw new Exception("Có dữ liệu không hợp lệ");
                    }
                    else if (workflowIns.IsCompleted == true)
                    {
                        throw new Exception("Phiếu đã hoàn thành nên không thể xóa");
                    }
                    else if (workflowIns.IsTerminated == true)
                    {
                        throw new Exception("Phiếu này đã bị từ chối nên không thể xóa tệp");
                    }
                }
            }

            await connection.ExecuteAsync(AppFileDynamicSqlQueries.QueryDeleteList, new { Ids = ids }, transaction: tran);

            tran.Commit();

            return new TemplateApi<AppFileDynamicDTO>(null, null, "Thao tác xóa tệp thành công!", true, 0, 0, 0, 0);
        }
        catch (Exception ex)
        {
            tran.Rollback();
            return new TemplateApi<AppFileDynamicDTO>(null, null, ex.Message, false, 0, 0, 0, 0);
        }
    }


    public async Task InsertDetailsAsync(IDbConnection conn, IDbTransaction tran, Dictionary<string, object> row, string tableName)
    {
        try
        {
            var normalizedRow = row.ToDictionary(
                                    kvp => kvp.Key,
                                    kvp => HelperUtilities.ConvertJsonElementToObject(kvp.Value)
                                );

            var keys = normalizedRow.Keys.ToList();

            var cols = string.Join(", ", keys.Select(k => $"[{k}]"));
            var vals = string.Join(", ", keys.Select(k => $"@{k}"));

            var sql = $"INSERT INTO [{tableName}] ({cols}) VALUES ({vals})";

            await conn.ExecuteAsync(sql, normalizedRow, transaction: tran);

        }
        catch (Exception ex)
        {
            throw new Exception($"Lỗi khi chèn dữ liệu vào bảng {tableName} - Details: {ex.Message}");
        }
    }


    public async Task InsertDetailsAsync(IDbConnection conn, IDbTransaction tran, List<Dictionary<string, object>> rows, string tableName)
    {
        try
        {
            foreach (var row in rows)
            {

                var normalizedRow = row.ToDictionary(
                                        kvp => kvp.Key,
                                        kvp => HelperUtilities.ConvertJsonElementToObject(kvp.Value)
                                    );

                var keys = normalizedRow.Keys.ToList();

                var cols = string.Join(", ", keys.Select(k => $"[{k}]"));
                var vals = string.Join(", ", keys.Select(k => $"@{k}"));

                var sql = $"INSERT INTO [{tableName}] ({cols}) VALUES ({vals})";

                await conn.ExecuteAsync(sql, normalizedRow, transaction: tran);
            }
        }
        catch (Exception ex)
        {
            throw new Exception($"Lỗi khi chèn dữ liệu vào bảng {tableName} - Details: {ex.Message}");
        }
    }


    public async Task UpdateDetailsAsync(IDbConnection conn, IDbTransaction tran, List<Dictionary<string, object>> rows, string tableName)
    {
        try
        {
            foreach (var row in rows)
            {
                if (!row.ContainsKey("Id") || row["Id"] == null)
                    throw new Exception($"Không tìm thấy khóa 'Id' trong bản ghi để cập nhật dữ liệu bảng {tableName}");

                var normalizedRow = row.ToDictionary(
                    kvp => kvp.Key,
                    kvp => HelperUtilities.ConvertJsonElementToObject(kvp.Value)
                );

                var keys = normalizedRow.Keys.Where(k => k != "Id").ToList();

                var setClause = string.Join(", ", keys.Select(k => $"[{k}] = @{k}"));

                var sql = $"UPDATE [{tableName}] SET {setClause} WHERE [Id] = @Id";

                await conn.ExecuteAsync(sql, normalizedRow, transaction: tran);
            }
        }
        catch (Exception ex)
        {
            throw new Exception($"Lỗi khi cập nhật dữ liệu vào bảng {tableName} - Details: {ex.Message}");
        }
    }


    public async Task UpdateDetailsAsync(IDbConnection conn, IDbTransaction tran, Dictionary<string, object> row, string tableName)
    {
        try
        {

            if (!row.ContainsKey("Id") || row["Id"] == null)
                throw new Exception($"Không tìm thấy khóa 'Id' trong bản ghi để cập nhật dữ liệu bảng {tableName}");

            var normalizedRow = row.ToDictionary(
                kvp => kvp.Key,
                kvp => HelperUtilities.ConvertJsonElementToObject(kvp.Value)
            );

            var keys = normalizedRow.Keys.Where(k => k != "Id").ToList();

            var setClause = string.Join(", ", keys.Select(k => $"[{k}] = @{k}"));

            var sql = $"UPDATE [{tableName}] SET {setClause} WHERE [Id] = @Id";

            await conn.ExecuteAsync(sql, normalizedRow, transaction: tran);
        }
        catch (Exception ex)
        {
            throw new Exception($"Lỗi khi cập nhật dữ liệu vào bảng {tableName} - Details: {ex.Message}");
        }
    }


    public async Task InsertLookupAsync(IDbConnection conn, IDbTransaction tran, Dictionary<string, object> row, string tableName)
    {
        try
        {
            var normalizedRow = row.ToDictionary(
                                    kvp => kvp.Key,
                                    kvp => HelperUtilities.ConvertJsonElementToObject(kvp.Value)
                                );

            var keys = normalizedRow.Keys.ToList();

            var cols = string.Join(", ", keys.Select(k => $"[{k}]"));
            var vals = string.Join(", ", keys.Select(k => $"@{k}"));

            var sql = $"INSERT INTO [{tableName}] ({cols}) VALUES ({vals})";

            await conn.ExecuteAsync(sql, normalizedRow, transaction: tran);
        }
        catch (Exception ex)
        {
            tran.Rollback();

            throw new Exception($"Lỗi khi chèn dữ liệu vào bảng {tableName} - Lookup: {ex.Message}");
        }
    }


    public (string Sql, DynamicParameters Parameters) BuildInsertSql(Dictionary<string, object?> row, string tableName)
    {
        var normalizedRow = row.ToDictionary(
            kvp => kvp.Key,
            kvp => HelperUtilities.ConvertJsonElementToObject(kvp.Value)
        );

        var keys = normalizedRow.Keys.ToList();

        var cols = string.Join(", ", keys.Select(k => $"[{k}]"));
        var vals = string.Join(", ", keys.Select(k => $"@{k}"));

        var sql = $"INSERT INTO [{tableName}] ({cols}) VALUES ({vals})";

        var parameters = new DynamicParameters();
        foreach (var kvp in normalizedRow)
        {
            parameters.Add(kvp.Key, kvp.Value);
        }

        return (sql, parameters);
    }


    private void ValidateField(AppFieldDTO appField, object? value)
    {
        var name = appField.Name;

        // Bước 1: Nếu không có dữ liệu
        if (value == null || string.IsNullOrWhiteSpace(value.ToString()))
        {
            if (appField.IsRequired)
            {
                throw new Exception($"Vui lòng nhập dữ liệu cho trường {name}.");
            }
            else
            {
                return;
            }
        }
        else if (appField.Field == null)
        {
            throw new Exception($"Trường dữ liệu không tồn tại.");
        }

        switch (appField.Field.Type)
        {
            case FieldTypeDTO.Text:
            case FieldTypeDTO.TextArea:
            case FieldTypeDTO.Email:
            case FieldTypeDTO.Phone:
                if (value == null || string.IsNullOrWhiteSpace(value.ToString()))
                {
                    throw new Exception($"Vui lòng nhập dữ liệu cho trường {name}.");
                }

                if (appField.Field.Type == FieldTypeDTO.Email &&
                    !Regex.IsMatch(value.ToString()!, @"^[^@\s]+@[^@\s]+\.[^@\s]+$"))
                {
                    throw new Exception($"Định dạng email không hợp lệ cho trường {name}.");
                }

                if (appField.Field.Type == FieldTypeDTO.Phone &&
                    !Regex.IsMatch(value.ToString()!, @"^[0-9\-\+\s]{6,15}$"))
                {
                    throw new Exception($"Định dạng số điện thoại không hợp lệ cho trường {name}.");
                }
                break;

            case FieldTypeDTO.Number:
            case FieldTypeDTO.Decimal:
            case FieldTypeDTO.Currency:
            case FieldTypeDTO.Percent:
                if (value == null)
                {
                    throw new Exception($"Vui lòng nhập dữ liệu cho trường {name}.");
                }

                if (!decimal.TryParse(value.ToString(), out var number))
                {
                    throw new Exception($"Giá trị của trường {name} không hợp lệ (không phải số).");
                }

                // Nếu cần rule > 0
                // if (number <= 0) throw new Exception($"Giá trị của trường {name} phải lớn hơn 0.");
                break;

            case FieldTypeDTO.DateTime:
                if (value == null || !DateTime.TryParse(value.ToString(), out var dateValue))
                {
                    throw new Exception($"Vui lòng nhập ngày hợp lệ cho trường {name}.");
                }

                // Rule ví dụ: ngày không được nhỏ hơn hôm nay
                // if (dateValue < DateTime.Today) throw new Exception($"Ngày trong trường {name} không được nhỏ hơn hôm nay.");
                break;

            case FieldTypeDTO.Details:
                if (value is not List<object> detailRows || detailRows.Count == 0)
                {
                    throw new Exception($"Vui lòng nhập dữ liệu chi tiết cho trường {name}.");
                }
                break;

            case FieldTypeDTO.Lookup:
            case FieldTypeDTO.ListUnit:
            case FieldTypeDTO.ListUser:
                if (value == null)
                {
                    throw new Exception($"Vui lòng chọn giá trị cho trường {name}.");
                }

                if (appField.IsMultiple == true)
                {
                    if (value is not List<object> list || list.Count == 0)
                    {
                        throw new Exception($"Vui lòng chọn ít nhất một giá trị cho trường {name}.");
                    }
                }
                else
                {
                    if (string.IsNullOrWhiteSpace(value.ToString()))
                    {
                        throw new Exception($"Giá trị không hợp lệ cho trường {name}.");
                    }
                }
                break;

            case FieldTypeDTO.File:
                if (value is not List<object> files || files.Count == 0)
                {
                    throw new Exception($"Vui lòng tải lên tệp cho trường {name}.");
                }
                break;

            case FieldTypeDTO.Checkbox:
            case FieldTypeDTO.Dropdown:
            case FieldTypeDTO.Radio:
                if (value == null)
                {
                    throw new Exception($"Vui lòng chọn giá trị cho trường {name}.");
                }
                break;

            case FieldTypeDTO.Calculate:
                break;

            default:
                if (value == null || value.ToString() == "{}")
                {
                    throw new Exception($"Vui lòng nhập dữ liệu cho trường {name}.");
                }
                break;
        }
    }

    private object? ProcessField(AppFieldDTO appField, object? value)
    {
        if (appField.Field == null)
        {
            return value;
        }

        switch (appField.Field.Type)
        {
            case FieldTypeDTO.ListUser when appField.IsMultiple == true:
            case FieldTypeDTO.ListUnit when appField.IsMultiple == true:
            case FieldTypeDTO.Checkbox:
            case FieldTypeDTO.Location:
            case FieldTypeDTO.File:
                return JsonSerializer.Serialize(value);

            default:
                return value;
        }
    }

    public async Task<TemplateApi<AppTaskStatistics>> GetDatasAppsByRecordCountAsync(Guid idUserCurrent)
    {
        using IDbConnection connection = new SqlConnection(_configuration.GetConnectionString("DBConnection"));
        connection.Open();

        try
        {
            // ===== Lấy thông tin người dùng =====
            var user = await connection.QueryFirstOrDefaultAsync<UserDTO>(UserSqlQueries.UserById, new { Id = idUserCurrent });

            if (user == null)
                throw new Exception("Không tìm thấy người dùng.");

            // ===== Lấy quyền Role và Unit =====
            var roles = (await connection.QueryAsync<Role>(RoleSqlQueries.GetRoleByIdUser, new { IdUser = idUserCurrent })).ToList();

            if (!roles.Any())
                throw new Exception("Người dùng chưa có quyền.");

            var units = (await connection.QueryAsync<Unit>(UnitSqlQueries.QueryUnitParentAndChillNew, new { Id = user.UnitId })).ToList();
            if (!units.Any())
                throw new Exception("Người dùng chưa có quyền.");

            int totalCount = 0;
            int processingCount = 0;
            int completedCount = 0;
            int rejectedCount = 0;


            bool isAdmin = roles.Exists(r => r.IsAdmin);

            List<AppAndDataCustom> appAndDatas = new List<AppAndDataCustom>();

            List<dynamic> datas = new List<dynamic>();


            var workflowIntances = (await connection.QueryAsync<WorkflowInstancesDTO>(WorkflowInstancesSqlQueries.QueryGetAll)).ToList();

            totalCount = workflowIntances.Count();

            foreach (var intance in workflowIntances)
            {
                var app = await connection.QueryFirstOrDefaultAsync<AppDTO>(AppSqlQueries.QueryGetByIdApp, new { Id = intance.AppId });

                if (app == null) continue;

                var rawData = await connection.QueryFirstOrDefaultAsync<dynamic>($"SELECT * FROM [{app.AppCode}] Where Id = @Id", new { Id = intance.ItemId });

                if (rawData == null) continue;

                var workflowHistories = (await connection.QueryAsync<WorkflowHistory>(WorkflowHistorySqlQueries.QueryGetAllByIdWorkFlowInstance, new { WorkFlowInstanceId = intance.Id })).ToList();

                // Nếu phiếu này đang chờ người dùng hiện tại duyệt
                if (intance.UserId == idUserCurrent)
                {
                    processingCount += 1;
                }

                // Nếu user hiện tại đang có nằm trong history của itemId trong workflowIntance thì là đã thực hiện
                if (workflowHistories.Any(e => e.UserId == user.Id) || workflowHistories.Any(e => e.UserAssignmentId.HasValue && e.UserAssignmentId.Value == user.Id))
                {
                    completedCount += 1;
                }

                if (workflowHistories.Any(e => e.UserId == user.Id && e.IsTerminated == true) || workflowHistories.Any(e => e.UserAssignmentId.HasValue && e.UserAssignmentId.Value == user.Id && e.IsTerminated == true))
                {
                    rejectedCount += 1;
                }

                if (intance.UserId != idUserCurrent) continue;
                if (intance.IsCompleted == true) continue;
                if (intance.IsTerminated == true) continue;


                IDictionary<string, object> dict;

                if (rawData is ExpandoObject expando)
                {
                    dict = expando;
                }
                else
                {
                    dict = new ExpandoObject();

                    foreach (var prop in (IDictionary<string, object>)rawData)
                    {
                        dict[prop.Key] = prop.Value;
                    }
                }

                dict["workflowInstances"] = intance;

                datas.Add(dict);

            }

            AppTaskStatistics appTaskStatistics = new AppTaskStatistics()
            {
                TotalCount = totalCount,
                ProcessingCount = processingCount,
                CompletedCount = completedCount,
                RejectedCount = rejectedCount,
                Items = datas
            };

            return new Pagination().HandleGetByIdRespond(appTaskStatistics);
        }
        catch (Exception ex)
        {
            return new TemplateApi<AppTaskStatistics>(null, null, ex.Message, false, 0, 0, 0, 0);
        }
        finally
        {
            connection.Close();
        }
    }

    public async Task<TemplateApi<WorkflowAppDTO>> InsertWorkflowApp(WorkflowAppDTO model, Guid idUserCurrent, string nameUserCurrent)
    {
        using IDbConnection connection = new SqlConnection(_configuration.GetConnectionString("DBConnection"));
        connection.Open();
        using var tran = connection.BeginTransaction();

        try
        {
            model.Id = Guid.NewGuid();
            model.CreatedBy = idUserCurrent;
            model.CreatedAt = DateTime.Now;
            model.UpdatedAt = DateTime.Now;

            var app = await connection.QueryFirstOrDefaultAsync<App>(AppSqlQueries.QueryGetByIdApp, new { Id = model.AppId }, transaction: tran);

            if (app == null)
            {
                return new TemplateApi<WorkflowAppDTO>(null, null, "Ứng dụng không tồn tại trong hệ thống !", false, 0, 0, 0, 0);
            }

            //var getAllIdsQuery = $@"SELECT Id FROM [{app.AppCode}]";

            //var itemIds = (await connection.QueryAsync<Guid>(getAllIdsQuery, transaction: tran)).ToList();

            //if (itemIds.Count() > 0)
            //{
            //    var workflowIns = await connection.QueryAsync<WorkflowInstancesDTO>(WorkflowInstancesSqlQueries.QueryGetByItemIds, new { ItemIds = itemIds }, transaction: tran);

            //    if (workflowIns.Any())
            //    {
            //        return new TemplateApi<WorkflowAppDTO>(null, null, "Ứng dụng này đã có dữ liệu tồn tại trong quy trình nên không thể chỉnh sửa sang quy trình khác !", false, 0, 0, 0, 0);
            //    }
            //}

            await connection.ExecuteAsync(WorkflowAppSqlQueries.QueryDeleteWorkflowApp, new { AppId = model.AppId }, transaction: tran);
            await connection.ExecuteAsync(WorkflowAppSqlQueries.QueryInsertWorkflowApp, model, transaction: tran);

            tran.Commit();
            return new TemplateApi<WorkflowAppDTO>(null, null, "Thao tác cấu hình quy trình thành công!", true, 0, 0, 0, 0);
        }
        catch (Exception ex)
        {
            tran.Rollback();
            return new TemplateApi<WorkflowAppDTO>(null, null, "Thao tác cấu hình quy trình không thành công!", false, 0, 0, 0, 0);
        }
    }

    public async Task<TemplateApi<WorkflowTemplateDTO>> GetWorkFlowAppByAppId(Guid appId)
    {
        using IDbConnection connection = new SqlConnection(_configuration.GetConnectionString("DBConnection"));
        connection.Open();

        var data = await connection.QueryFirstOrDefaultAsync<WorkflowApp>(WorkflowAppSqlQueries.QueryGetAppId, new { AppId = appId });

        var result = data.Adapt<WorkflowTemplateDTO>();


        if (result is not null)
        {
            result.Id = data.TemplateId;
            result.IsSignature = data.IsSignature;
            return new Pagination().HandleGetByIdRespond(result);
        }

        return new TemplateApi<WorkflowTemplateDTO>(new WorkflowTemplateDTO(), null, null, false, 0, 0, 0, 0);
    }

    public byte[] ExportTemplate(string templatePath, Dictionary<string, string> data)
    {
        MemoryStream mem = new MemoryStream();

        using (FileStream fs = File.OpenRead(templatePath))
        {
            fs.CopyTo(mem);
        }

        using (WordprocessingDocument wordDoc = WordprocessingDocument.Open(mem, true))
        {
            string xml = wordDoc.MainDocumentPart.Document.OuterXml;

            foreach (var item in data)
            {
                xml = xml.Replace(item.Key, item.Value ?? string.Empty);
            }

            wordDoc.MainDocumentPart.Document =
                new DocumentFormat.OpenXml.Wordprocessing.Document(xml);

            wordDoc.MainDocumentPart.Document.Save();
        }

        return mem.ToArray();
    }
    public async Task<TemplateApi<PrintAttachmentMappingsDTO>> InsertPrinterFile(PrintAttachmentMappingsDTO model, Guid idUserCurrent, string fullName)
    {
        using IDbConnection connection = new SqlConnection(_configuration.GetConnectionString("DBConnection"));
        connection.Open();
        using var tran = connection.BeginTransaction();

        try
        {
            if (model.AttachmentFileIds != null && model.AttachmentFileIds.Any())
            {
                var oldAttachmentFiles = await connection.QueryAsync<PrintFile>(PrintAttachmentMappingsQueries.QueryGetByAppId, new { AppId = model.AppId }, tran);
                if (oldAttachmentFiles != null)
                {
                    foreach (var item in oldAttachmentFiles) await connection.ExecuteAsync(PrintAttachmentMappingsQueries.QueryDelete, new { Id = item.Id }, tran);
                }
                foreach (var attachmentFileId in model.AttachmentFileIds)
                {
                    var findAttachment = await connection.QueryFirstOrDefaultAsync<AttachmentFile>(AttachmentFileSqlQueries.QueryGetById, new { Id = attachmentFileId }, tran);
                    if (findAttachment != null)
                    {
                        var newDocumentAttachmentMapping = new PrintAttachmentMappingsDTO()
                        {
                            Id = Guid.NewGuid(),
                            AttachmentFileId = findAttachment.Id,
                            AppId = model.AppId,
                            Type = 1
                        };

                        await _auditService.SetAuditFields(newDocumentAttachmentMapping, idUserCurrent, true);
                        await connection.ExecuteAsync(PrintAttachmentMappingsQueries.QueryInsert, newDocumentAttachmentMapping, tran);
                    }
                }
            }


            var diary = new Diary()
            {
                Id = Guid.NewGuid(),
                Content = $"{fullName} đã thêm mới bảng PrintAttachmentMappings",
                UserId = idUserCurrent,
                UserName = fullName,
                DateCreate = DateTime.Now,
                Title = "Thêm mới CSDL",
                Operation = "Create",
                Table = "PrintAttachmentMappings",
                IsSuccess = true,
                WithId = model.Id
            };

            tran.Commit();
            return new TemplateApi<PrintAttachmentMappingsDTO>(null, null, "Thêm mới thành công !", true, 0, 0, 0, 0);
        }
        catch (Exception ex)
        {
            tran.Rollback();
            return new TemplateApi<PrintAttachmentMappingsDTO>(null, null, ex.Message, false, 0, 0, 0, 0);
        }
    }
    public async Task<TemplateApi<PrintFile>> GetByPrintFileIdAppAsync(Guid appId)
    {
        using IDbConnection connection = new SqlConnection(_configuration.GetConnectionString("DBConnection"));
        connection.Open();


        var taskAttchmentDatas = (await connection.QueryAsync<PrintFile>(PrintAttachmentMappingsQueries.QueryGetByAppId, new { AppId = appId })).ToList();
        return new Pagination().HandleGetAllRespond(0, 0, taskAttchmentDatas.Select(u => u.Adapt<PrintFile>()), taskAttchmentDatas.Count);
    }
}

