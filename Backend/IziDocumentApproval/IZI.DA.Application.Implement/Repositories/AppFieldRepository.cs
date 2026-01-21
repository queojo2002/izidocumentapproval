using Dapper;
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
using Mapster;
using Microsoft.Data.SqlClient;
using Microsoft.Extensions.Configuration;
using System.Data;
using System.Threading.Channels;

namespace IZI.DA.AppFieldlication.Implement.Repositories
{
    public class AppFieldRepository : IAppFieldRepository
    {
        #region ===[ Private Members ]=============================================================

        private readonly IConfiguration _configuration;
        private readonly Channel<EmailMessage> _channel;
        private readonly IReferenceNumberService _referenceService;
        private readonly IAuditService _auditService;
        private readonly IWorkFlowRepository _workFlowRepository;

        #endregion

        #region ===[ Constructor ]=================================================================

        public AppFieldRepository(IConfiguration configuration, Channel<EmailMessage> channel, IReferenceNumberService referenceService, IAuditService auditService, IWorkFlowRepository workFlowRepository)
        {
            _configuration = configuration;
            _channel = channel;
            _referenceService = referenceService;
            _auditService = auditService;
            _workFlowRepository = workFlowRepository;
        }

        #endregion
        public Task<bool> ExistsAsync(Guid id)
        {
            throw new NotImplementedException();
        }

        public async Task<TemplateApi<AppFieldDTO>> GetAllAsync(int pageNumber, int pageSize)
        {
            try
            {
                using IDbConnection connection = new SqlConnection(_configuration.GetConnectionString("DBConnection"));
                connection.Open();

                var appFields = (await connection.QueryAsync<AppField>(AppFieldSqlQueries.QueryGetAllAppFields)).ToList();

                if (appFields != null)
                {
                    foreach (var item in appFields)
                    {
                        item.Field = await connection.QueryFirstOrDefaultAsync<Field>(AppFieldSqlQueries.QueryGetFieldById, new { Id = item.FieldId });

                        if (item.Field.Type == FieldType.Dropdown || item.Field.Type == FieldType.Radio || item.Field.Type == FieldType.Checkbox)
                        {
                            var options = await connection.QueryAsync<FieldOption>(FieldOptionQueries.QueryGetFieldOptionsByAppFieldId, new { AppFieldId = item.Id });

                            item.Options = options.ToList();
                        }
                        else if (item.Field.Type == FieldType.Details)
                        {
                            var appDetails = await connection.QueryAsync<AppField>(AppFieldSqlQueries.QueryGetByAppId, new { AppId = item.AppIdDetails });

                            foreach (var item1 in appDetails)
                            {
                                item1.Field = await connection.QueryFirstOrDefaultAsync<Field>(AppFieldSqlQueries.QueryGetFieldById, new { Id = item1.FieldId });

                                if (item1.Field.Type == FieldType.Dropdown || item1.Field.Type == FieldType.Radio || item1.Field.Type == FieldType.Checkbox)
                                {
                                    var options = await connection.QueryAsync<FieldOption>(FieldOptionQueries.QueryGetFieldOptionsByAppFieldId, new { AppFieldId = item1.Id });

                                    item1.Options = options.ToList();
                                }
                            }
                            if (appDetails != null)
                            {
                                item.AppFieldsDetails = appDetails.ToList();
                            }
                        }
                    }
                    return new Pagination().HandleGetAllRespond(pageNumber, pageSize, appFields.Select(u => u.Adapt<AppFieldDTO>()), appFields.Count);
                }
                else
                {
                    return new Pagination().HandleGetAllRespond(0, 0, new List<AppFieldDTO>(), 0);
                }
            }
            catch (Exception)
            {
                throw;
            }
        }

        public Task<TemplateApi<AppFieldDTO>> GetAllAvailable(int pageNumber, int pageSize)
        {
            throw new NotImplementedException();
        }

        public async Task<TemplateApi<AppFieldCustom>> GetAppFieldByAppCode(string? appCode, Guid idUserCurrent, int typeGet = StatusConst.App.TYPE_GET_DRAFT)
        {
            using IDbConnection connection = new SqlConnection(_configuration.GetConnectionString("DBConnection"));
            connection.Open();


            var app = (await connection.QueryFirstOrDefaultAsync<AppDTO>(AppSqlQueries.QueryGetByAppCode, new { AppCode = appCode }));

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

            List<AppFieldWithSections> appFieldWithSections = new List<AppFieldWithSections>();

            var appFieldSections = (await connection.QueryAsync<AppFieldSection>(AppFieldSectionSqlQueries.GetByAppId, new { AppId = app.Id })).ToList();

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



            string queryDynamicTable = $"SELECT * FROM [{app.AppCode}] order by CreatedAt DESC";


            if (app.HasWorkflowConfig == false && !roles.Exists(e => e.IsAdmin))
            {
                queryDynamicTable = $@"
                                    SELECT * 
                                    FROM [{app.AppCode}] 
                                    WHERE 
                                        CreatedBy = @UserId
                                        OR Id IN (
                                            SELECT IdTableNew 
                                            FROM AppForwarding 
                                            WHERE ToUserId = @UserId
                                        )
                                    ORDER BY CreatedAt DESC";
            }

            string queryForwardedForms = $@"
                                    SELECT * 
                                    FROM [{app.AppCode}] 
                                    WHERE 
                                        Id IN (
                                            SELECT IdTableNew 
                                            FROM AppForwarding 
                                            WHERE ToUserId = @UserId
                                        )
                                    ORDER BY CreatedAt DESC";

            var result = await connection.QueryAsync(queryDynamicTable, !app.HasWorkflowConfig ? new { UserId = idUserCurrent } : null);

            var forwardedFormList = await connection.QueryAsync(queryForwardedForms, new { UserId = idUserCurrent });

            List<Dictionary<string, object>> dataDict = result
                                                     .Select(row => (IDictionary<string, object>)row)
                                                     .Select(dict => dict.ToDictionary(kv => kv.Key, kv => kv.Value))
                                                     .ToList();

            var dataExpando = HelperUtilities.ConvertDictListToDynamic(dataDict);

            app.IsBlockPage = false;

            var appRoleMapping = (await connection.QueryAsync<AppRoleMappingDTO>(AppSqlQueries.QueryGetAppRoleMappingByAppId, new { AppId = app.Id })).ToList();

            var appDepartmentMapping = (await connection.QueryAsync<AppDepartmentMappingDTO>(AppSqlQueries.QueryGetAppDepartmentMappingByAppId, new { AppId = app.Id })).ToList();

            if (appRoleMapping.Count == 0 && appDepartmentMapping.Count == 0)
            {
                app.IsBlockPage = false;
            }
            else
            {
                var roleIds = roles.Select(r => r.Id).ToList();

                var unitIds = units.Select(u => u.Id).ToList();

                if (appRoleMapping.Count > 0 && appDepartmentMapping.Count > 0)
                {
                    app.IsBlockPage = !(appRoleMapping.Any(e => roleIds.Contains(e.RoleId)) &&
                                      appDepartmentMapping.Any(e => unitIds.Contains(e.UnitId)));
                }
                else if (appRoleMapping.Count > 0)
                {
                    app.IsBlockPage = !appRoleMapping.Any(e => roleIds.Contains(e.RoleId));
                }
                else if (appDepartmentMapping.Count > 0)
                {
                    app.IsBlockPage = !appDepartmentMapping.Any(e => unitIds.Contains(e.UnitId));
                }
            }


            if (app.HasWorkflowConfig == true)
            {
                var workflowApp = await connection.QueryFirstOrDefaultAsync<WorkflowApp>(WorkflowAppSqlQueries.QueryGetAppId, new { AppId = app.Id });


                if (workflowApp == null)
                {
                    return new TemplateApi<AppFieldCustom>(null, null, "Không tìm thấy quy trình trong ứng dụng này !", false, 0, 0, 0, 0);
                }
                var template = await connection.QueryFirstOrDefaultAsync<WorkflowTemplate>(WorkflowTemplateSqlQueries.QueryGetById, new { Id = workflowApp.TemplateId });

                var workflowStep = await connection.QueryAsync<WorkflowStep>(WorkflowStepSqlQueries.QueryGetByTemplateId, new { TemplateId = workflowApp.TemplateId });

                if (!template.Freedom)
                {
                    if (workflowStep == null || workflowStep.Count() == 0)
                    {
                        return new TemplateApi<AppFieldCustom>(null, null, "Không tìm thấy các bước trong quy trình của ứng dụng này !", false, 0, 0, 0, 0);
                    }
                }


                app.WorkflowTemplateId = workflowApp.TemplateId;
                app.IsWorkflowConfigured = true;

                bool isAdminOrUserRequest = roles.Exists(e => e.IsAdmin);

                List<dynamic> filteredData = new List<dynamic>();

                if (typeGet == StatusConst.App.TYPE_GET_TODO)
                {
                    filteredData = await _workFlowRepository.FilterAndSortItemData(
                            connection,
                            dataExpando,
                            idUserCurrent,
                            isAdminOrUserRequest,
                            StatusConst.App.TYPE_GET_TODO
                        );
                }
                else if (typeGet == StatusConst.App.TYPE_GET_DRAFT)
                {
                    foreach (var item in dataExpando)
                    {
                        var dict = (IDictionary<string, object>)item;
                        var workflowInstances = await connection.QueryFirstOrDefaultAsync<WorkflowInstancesDTO>(WorkflowInstancesSqlQueries.QueryGetByItemId, new { ItemId = dict["Id"] });

                        if ((workflowInstances == null && Guid.Parse(dict["CreatedBy"].ToString()) == idUserCurrent))
                            filteredData.Add(dict);
                    }
                }
                else if (typeGet == StatusConst.App.TYPE_GET_DONE)
                {
                    filteredData = await _workFlowRepository.FilterAndSortItemData(
                            connection,
                            dataExpando,
                            idUserCurrent,
                            isAdminOrUserRequest,
                            StatusConst.App.TYPE_GET_DONE
                        );
                }
                else if (typeGet == StatusConst.App.TYPE_GET_ALL)
                {
                    var filteredDataToDo = await _workFlowRepository.FilterAndSortItemData(
                              connection,
                              dataExpando,
                              idUserCurrent,
                              isAdminOrUserRequest,
                              StatusConst.App.TYPE_GET_TODO
                          );

                    var filteredDataDone = await _workFlowRepository.FilterAndSortItemData(
                         connection,
                         dataExpando,
                         idUserCurrent,
                         isAdminOrUserRequest,
                         StatusConst.App.TYPE_GET_DONE);

                    var forwardedIds = forwardedFormList.Select(x => (Guid)(x.Id)).ToHashSet();

                    foreach (var item in dataExpando)
                    {
                        var dict = (IDictionary<string, object>)item;
                        var itemId = Guid.Parse(dict["Id"].ToString());
                        var workflowInstances = await connection.QueryFirstOrDefaultAsync<WorkflowInstancesDTO>(WorkflowInstancesSqlQueries.QueryGetByItemId, new { ItemId = dict["Id"] });

                        if (
                            (workflowInstances == null && Guid.Parse(dict["CreatedBy"].ToString()) == idUserCurrent) ||
                            forwardedIds.Contains(itemId) || isAdminOrUserRequest
                            )
                        {
                            filteredData.Add(dict);
                        }
                    }

                    var mergedData = new List<IDictionary<string, object>>();

                    if (filteredDataToDo != null)
                        mergedData.AddRange(filteredDataToDo.Select(e => (IDictionary<string, object>)e));

                    if (filteredDataDone != null)
                        mergedData.AddRange(filteredDataDone.Select(e => (IDictionary<string, object>)e));

                    if (filteredData != null && filteredData.Count > 0)
                    {
                        mergedData.AddRange(filteredData.Select(e => (IDictionary<string, object>)e));
                    }

                    filteredData = mergedData.GroupBy(d => d["Id"].ToString()).Select(g => (dynamic)g.First()).OrderByDescending(d =>
                    {
                        var dict = (IDictionary<string, object>)d;
                        return Convert.ToDateTime(dict["CreatedAt"]);
                    }).ToList();

                }

                AppFieldCustom appFieldCustomWorkflow = new AppFieldCustom()
                {
                    App = app,
                    AppFields = !app.IsBlockPage ? appField : null,
                    Data = !app.IsBlockPage ? filteredData : null,
                    AppFieldsWithSections = appFieldWithSections,
                    ListRoleAccept = null
                };

                return new Pagination().HandleGetByIdRespond(appFieldCustomWorkflow.Adapt<AppFieldCustom>());

            }

            var appFieldCustom = new AppFieldCustom()
            {
                App = app,
                AppFields = appField,
                AppFieldsWithSections = appFieldWithSections,
                Data = HelperUtilities.ConvertDictListToDynamic(dataDict)
            };

            return new Pagination().HandleGetByIdRespond(appFieldCustom.Adapt<AppFieldCustom>());
        }

        public async Task<TemplateApi<AppFieldCustom>> GetAppFieldByAppCodeHistory(string? appCode, Guid idUserCurrent)
        {
            using IDbConnection connection = new SqlConnection(_configuration.GetConnectionString("DBConnection"));
            connection.Open();


            var app = (await connection.QueryFirstOrDefaultAsync<AppDTO>(AppSqlQueries.QueryGetByAppCode, new { AppCode = appCode }));

            if (app == null)
            {
                return new TemplateApi<AppFieldCustom>(null, null, "Không tìm thấy ứng dụng !", false, 0, 0, 0, 0);
            }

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
            string queryDynamicTable = $"SELECT * FROM [{app.AppCode}]";

            var result = await connection.QueryAsync(queryDynamicTable);

            List<Dictionary<string, object>> dataDict = result
                                                            .Select(row => (IDictionary<string, object>)row)
                                                            .Select(dict => dict.ToDictionary(kv => kv.Key, kv => kv.Value))
                                                            .ToList();

            var dataExpando = HelperUtilities.ConvertDictListToExpando(dataDict);


            if (app.HasWorkflowConfig == true)
            {
                //var workflowTemplate = await connection.QueryFirstOrDefaultAsync<WorkflowTemplate>(WorkflowTemplateSqlQueries.QueryWorkflowTemplateByTemplateId, new { AppId = app.Id });

                //if (workflowTemplate == null)
                //{
                //    return new TemplateApi<AppFieldCustom>(null, null, "Không tìm thấy quy trình !", false, 0, 0, 0, 0);
                //}

                //var workflowStep = await connection.QueryFirstOrDefaultAsync<WorkflowStep>(WorkflowStepSqlQueries.QueryGetWorkflowStepByTemplateIdNew, new { TemplateId = workflowTemplate.Id });

                //if (workflowStep == null)
                //{
                //    return new TemplateApi<AppFieldCustom>(null, null, "Không tìm thấy các bước trong quy trình !", false, 0, 0, 0, 0);
                //}

                var roles = (await connection.QueryAsync<Role>(RoleSqlQueries.GetRoleByIdUser, new { IdUser = idUserCurrent })).ToList();

                var checkHaveAnyByCreateBy = dataExpando
                                                        .Any(e =>
                                                        {
                                                            var dict = (IDictionary<string, object>)e!;
                                                            return dict.ContainsKey("CreatedBy") && dict["CreatedBy"] is Guid createdBy && createdBy == idUserCurrent;
                                                        }) && !roles.Exists(e => e.IsAdmin);

                if (checkHaveAnyByCreateBy)
                {
                    dataExpando = dataExpando
                        .Where(e =>
                        {
                            var dict = (IDictionary<string, object>)e!;
                            return dict.ContainsKey("CreatedBy") && dict["CreatedBy"] is Guid createdBy && createdBy == idUserCurrent;
                        })
                        .ToList();
                }

                //var filteredData = await new WorkFlowRepository(_configuration, _channel, _referenceService).FilterAndSortItemDataHistories(
                //        connection,
                //        dataExpando,
                //        idUserCurrent,
                //        workflowTemplate.Id
                //    );

                //app.WorkflowTemplateId = workflowTemplate.Id;

                //if (workflowStep == null)
                //{
                //    app.IsWorkflowConfigured = false;
                //}
                //else
                //{
                //    app.IsWorkflowConfigured = true;
                //}

                AppFieldCustom appFieldCustomWorkflow = new AppFieldCustom()
                {
                    App = app,
                    AppFields = appField,
                    Data = null
                };

                return new Pagination().HandleGetByIdRespond(appFieldCustomWorkflow.Adapt<AppFieldCustom>());
            }

            var appFieldCustom = new AppFieldCustom()
            {
                App = app,
                AppFields = appField,
                Data = HelperUtilities.ConvertDictListToDynamic(dataDict)
            };

            return new Pagination().HandleGetByIdRespond(appFieldCustom.Adapt<AppFieldCustom>());
        }

        public async Task<TemplateApi<AppFieldDTO>> GetByAppIdAsync(Guid appId)
        {
            try
            {
                using IDbConnection connection = new SqlConnection(_configuration.GetConnectionString("DBConnection"));
                connection.Open();

                var appFields = (await connection.QueryAsync<AppField>(AppFieldSqlQueries.QueryGetByAppId, new { AppId = appId })).ToList();

                if (appFields != null)
                {
                    foreach (var item in appFields)
                    {
                        item.Field = await connection.QueryFirstOrDefaultAsync<Field>(AppFieldSqlQueries.QueryGetFieldById, new { Id = item.FieldId });

                        if (item.Field.Type == FieldType.Dropdown || item.Field.Type == FieldType.Radio || item.Field.Type == FieldType.Checkbox)
                        {
                            var options = await connection.QueryAsync<FieldOption>(FieldOptionQueries.QueryGetFieldOptionsByAppFieldId, new { AppFieldId = item.Id });

                            item.Options = options.ToList();
                        }
                        else if (item.Field.Type == FieldType.Details)
                        {
                            var appDetails = await connection.QueryAsync<AppField>(AppFieldSqlQueries.QueryGetByAppId, new { AppId = item.AppIdDetails });

                            foreach (var item1 in appDetails)
                            {
                                item1.Field = await connection.QueryFirstOrDefaultAsync<Field>(AppFieldSqlQueries.QueryGetFieldById, new { Id = item1.FieldId });

                                if (item1.Field.Type == FieldType.Dropdown || item1.Field.Type == FieldType.Radio || item1.Field.Type == FieldType.Checkbox)
                                {
                                    var options = await connection.QueryAsync<FieldOption>(FieldOptionQueries.QueryGetFieldOptionsByAppFieldId, new { AppFieldId = item1.Id });

                                    item1.Options = options.ToList();
                                }
                            }
                            if (appDetails != null)
                            {
                                item.AppFieldsDetails = appDetails.ToList();
                            }
                        }
                    }
                    return new Pagination().HandleGetAllRespond(0, 0, appFields.Select(u => u.Adapt<AppFieldDTO>()), appFields.Count);
                }
                else
                {
                    return new Pagination().HandleGetAllRespond(0, 0, new List<AppFieldDTO>(), 0);
                }
            }
            catch (Exception)
            {
                throw;
            }
            //using IDbConnection connection = new SqlConnection(_configuration.GetConnectionString("DBConnection"));
            //connection.Open();

            //var appFields = (await connection.QueryAsync<AppField>(AppFieldSqlQueries.QueryGetByAppId, new { AppId = appId })).ToList();

            //foreach (var data in appFields)
            //{
            //    var field = await connection.QueryFirstOrDefaultAsync<Field>(FieldQueries.QueryGetByIdField, new { Id = data.FieldId });
            //    if (field.Type == FieldType.Details)
            //    {
            //        var appFieldsDetail = (await connection.QueryAsync<AppField>(AppFieldSqlQueries.QueryGetByAppId, new { AppId = data.AppIdDetails })).ToList();
            //        data.AppFieldsDetails = appFieldsDetail;
            //    }
            //    data.Field = field;

            //    var options = await connection.QueryAsync<FieldOption>(FieldOptionQueries.QueryGetFieldOptionsByAppFieldId, new { AppFieldId = data.Id });

            //    if (options != null && options.Any())
            //    {
            //        data.Options = options.ToList();
            //    }
            //}

            //return new Pagination().HandleGetAllRespond(0, 0, appFields.Select(u => u.Adapt<AppFieldDTO>()), appFields.Count);
        }

        public async Task<TemplateApi<AppFieldDTO>> GetAllAppFieldByCategoryIdAsync(Guid categoryId)
        {
            using IDbConnection connection = new SqlConnection(_configuration.GetConnectionString("DBConnection"));
            connection.Open();

            var appFields = (await connection.QueryAsync<AppField>("SELECT * FROM AppField WHERE CategoryId = @CategoryId", new { CategoryId = categoryId })).ToList();

            foreach (var item in appFields)
            {
                item.Field = await connection.QueryFirstOrDefaultAsync<Field>(
                    AppFieldSqlQueries.QueryGetFieldById, new { Id = item.FieldId });
            }

            return new Pagination().HandleGetAllRespond(0, 0, appFields.Select(u => u.Adapt<AppFieldDTO>()), appFields.Count);
        }

        public async Task<TemplateApi<AppFieldDTO>> GetByIdAsync(Guid id)
        {
            using IDbConnection connection = new SqlConnection(_configuration.GetConnectionString("DBConnection"));
            connection.Open();

            var data = await connection.QueryFirstOrDefaultAsync<AppField>(AppFieldSqlQueries.QueryGetByIdAppField, new { Id = id });

            if (data != null)
            {
                var field = await connection.QueryFirstOrDefaultAsync<Field>(FieldQueries.QueryGetByIdField, new { Id = data.FieldId });

                data.Field = field;

                var options = await connection.QueryAsync<FieldOption>(FieldOptionQueries.QueryGetFieldOptionsByAppFieldId, new { AppFieldId = data.Id });

                if (options != null && options.Any())
                {
                    data.Options = options.ToList();
                }
            }

            return new Pagination().HandleGetByIdRespond(data.Adapt<AppFieldDTO>());
        }

        public async Task<TemplateApi<AppFieldCustom>> GetCustomAppFieldByAppIdAsync(Guid appId)
        {
            using IDbConnection connection = new SqlConnection(_configuration.GetConnectionString("DBConnection"));
            var connection1 = _configuration.GetConnectionString("DBConnection");
            connection.Open();

            var app = await connection.QueryFirstOrDefaultAsync<AppDTO>(AppSqlQueries.QueryGetByIdApp, new { Id = appId });

            AppFieldCustom appFieldCustom = new AppFieldCustom()
            {
                App = app,
                //AppFields = appField,
                //Data = data
            };
            return new Pagination().HandleGetByIdRespond(appFieldCustom.Adapt<AppFieldCustom>());
        }

        public async Task<TemplateApi<AppFieldDTO>> InsertAsync(AppFieldDTO model, Guid idUserCurrent, string fullName)
        {
            using IDbConnection connection = new SqlConnection(_configuration.GetConnectionString("DBConnection"));
            connection.Open();
            using var tran = connection.BeginTransaction();

            try
            {
                var app = await connection.QueryFirstOrDefaultAsync<App>(AppSqlQueries.QueryGetByIdApp, new { Id = model.AppId }, transaction: tran);
                var field = await connection.QueryFirstOrDefaultAsync<Field>(FieldQueries.QueryGetByIdField, new { Id = model.FieldId }, transaction: tran);
                var tableName = app.AppCode;
                var newColumnName = model.Key;
                var maxLength = 0;
                var characterName = "";
                var idCharacterName = "";
                var check = "NULL";



                if (!System.Text.RegularExpressions.Regex.IsMatch(newColumnName, @"^[a-zA-Z0-9_]+$"))
                {
                    return new TemplateApi<AppFieldDTO>(null, null, "Tên cột không hợp lệ !", false, 0, 0, 0, 0);
                }

                var checkDataQuery = $@"SELECT COUNT(*) FROM [{tableName}]";

                var rowCount = await connection.ExecuteScalarAsync<int>(checkDataQuery, transaction: tran);

                if (rowCount > 0)
                {
                    return new TemplateApi<AppFieldDTO>(null, null, "Không thể thêm cột vào bảng vì đang có dữ liệu.", false, 0, 0, 0, 0);
                }
                var checkColumn = await connection.ExecuteScalarAsync<int>(AppFieldSqlQueries.checkColumnQuery, new { TableName = tableName, ColumnName = newColumnName }, tran);

                if (checkColumn > 0)
                {
                    return new TemplateApi<AppFieldDTO>(null, null, "Vui lòng nhập Tên hiển thị khác !", false, 0, 0, 0, 0);
                }

                bool flagCheckInsert = false;

                if (field.Type == FieldType.Email)
                {
                    characterName = $"nvarchar(250)";
                }
                else if (field.Type == FieldType.Phone)
                {
                    characterName = $"nvarchar(20)";
                }
                else if (field.Type == FieldType.Text)
                {
                    maxLength = model.MaxLength ?? 0;
                    characterName = $"nvarchar({maxLength})";
                }
                else if (field.Type == FieldType.TextArea)
                {
                    characterName = $"nvarchar(MAX)";
                }
                else if (field.Type == FieldType.Number)
                {
                    characterName = "int";
                }
                else if (field.Type == FieldType.Radio || field.Type == FieldType.Checkbox || field.Type == FieldType.Dropdown)
                {
                    characterName = $"nvarchar(MAX)";
                }
                else if (field.Type == FieldType.DateTime)
                {
                    characterName = "datetime";
                }
                else if (field.Type == FieldType.File)
                {
                    characterName = "nvarchar(MAX)";
                }
                else if (field.Type == FieldType.Percent)
                {
                    characterName = "decimal(5,2)";
                }
                else if (field.Type == FieldType.Currency)
                {
                    characterName = "decimal(17,2)";
                }
                else if (field.Type == FieldType.Calculate)
                {
                    characterName = "decimal(18,2)";
                }
                else if (field.Type == FieldType.Decimal)
                {
                    int precision = model.Precision ?? 18;
                    int scale = model.Scale ?? 2;

                    characterName = $"decimal({precision},{scale})";
                }
                else if (field.Type == FieldType.Details)
                {
                    characterName = "uniqueidentifier";

                    var appDetails = await connection.QueryFirstOrDefaultAsync<App>(AppSqlQueries.QueryGetByIdApp, new { Id = model.AppIdDetails }, transaction: tran);

                    if (appDetails == null)
                    {
                        return new TemplateApi<AppFieldDTO>(null, null, "Không tìm thấy ứng dụng chi tiết !", false, 0, 0, 0, 0);
                    }

                    await connection.ExecuteAsync($"ALTER TABLE [{appDetails.AppCode}] ADD [{newColumnName}] {characterName} NULL", null, tran);

                    flagCheckInsert = true;
                }
                else if (field.Type == FieldType.Location)
                {
                    characterName = "nvarchar(MAX)";
                }
                else if (field.Type == FieldType.Lookup)
                {
                    var appLookup = await connection.QueryFirstOrDefaultAsync<App>(AppSqlQueries.QueryGetByIdApp, new { Id = model.AppIdLookup }, transaction: tran);

                    if (appLookup == null)
                    {
                        return new TemplateApi<AppFieldDTO>(null, null, "Không tìm thấy ứng dụng đích !", false, 0, 0, 0, 0);
                    }

                    if (model.IsMultiple == false)
                    {
                        characterName = "uniqueidentifier";

                        string fkName = $"FK_{tableName}_{newColumnName}_{appLookup.AppCode}";

                        await connection.ExecuteAsync($"ALTER TABLE [{tableName}] ADD [{newColumnName}] {characterName} {check}", transaction: tran);

                        await connection.ExecuteAsync($@"ALTER TABLE [{tableName}] ADD CONSTRAINT [{fkName}] FOREIGN KEY ([{newColumnName}]) REFERENCES [{appLookup.AppCode}]([Id]) ON DELETE NO ACTION", transaction: tran);

                        flagCheckInsert = true;
                    }

                    else
                    {
                        string tableNameLink = model.Key!;
                        string columnSourceName = app.AppCode!;
                        string columnTargetName = appLookup.AppCode!;


                        await connection.ExecuteAsync(AppSqlQueries.QueryCreateTableApp, new { TableName = tableNameLink }, tran);

                        var tableExists = await connection.QueryFirstOrDefaultAsync<int>(AppSqlQueries.CheckTableQuery, new { TableName = tableNameLink }, tran);

                        if (tableExists == 1)
                        {
                            await connection.ExecuteAsync($"ALTER TABLE [{tableNameLink}] ADD [{columnSourceName}] UNIQUEIDENTIFIER NULL", null, tran);
                            await connection.ExecuteAsync($"ALTER TABLE [{tableNameLink}] ADD [{columnTargetName}] UNIQUEIDENTIFIER NULL", null, tran);
                            await connection.ExecuteAsync($@"
                                                            ALTER TABLE [{tableNameLink}]
                                                            ADD CONSTRAINT FK_{tableNameLink}_{columnSourceName}
                                                            FOREIGN KEY ([{columnSourceName}]) REFERENCES [{columnSourceName}]([Id]) ON DELETE NO ACTION", transaction: tran);
                            await connection.ExecuteAsync($@"
                                                            ALTER TABLE [{tableNameLink}]
                                                            ADD CONSTRAINT FK_{tableNameLink}_{columnTargetName}
                                                            FOREIGN KEY ([{columnTargetName}]) REFERENCES [{columnTargetName}]([Id]) ON DELETE NO ACTION", transaction: tran);

                            flagCheckInsert = true;
                        }
                        else
                        {
                            tran.Rollback();
                            return new TemplateApi<AppFieldDTO>(null, null, "Có lỗi khi thêm trường dữ liệu Lookup !", false, 0, 0, 0, 0);
                        }
                    }
                }
                else if (field.Type == FieldType.ListUser)
                {
                    characterName = "nvarchar(MAX)";
                }
                else if (field.Type == FieldType.ListUnit)
                {
                    characterName = "nvarchar(MAX)";
                }
                else if (field.Type == FieldType.Category)
                {
                    characterName = "nvarchar(MAX)";

                    await connection.ExecuteAsync($"ALTER TABLE [{tableName}] ADD [{newColumnName}] {characterName} {check}", transaction: tran);

                    flagCheckInsert = true;
                }
                else
                {
                    return new TemplateApi<AppFieldDTO>(null, null, "Loại trường không hợp lệ !", false, 0, 0, 0, 0);
                }



                if (flagCheckInsert == false) // Nếu khác dạng Details thì thêm cột vào bảng chính
                {
                    await connection.ExecuteAsync($"ALTER TABLE [{tableName}] ADD [{newColumnName}] {characterName} {check}", model, tran);
                }

                await connection.ExecuteAsync(AppFieldSqlQueries.QueryInsertAppField, model, tran);



                var diary = new Diary()
                {
                    Id = Guid.NewGuid(),
                    Content = $"{fullName} đã thêm mới bảng AppField",
                    UserId = idUserCurrent,
                    UserName = fullName,
                    DateCreate = DateTime.Now,
                    Title = "Thêm mới CSDL",
                    Operation = "Create",
                    Table = "AppField",
                    IsSuccess = true,
                    WithId = model.Id
                };

                await connection.ExecuteAsync(DiarySqlQueries.QuerySaveDiary, diary, tran);

                tran.Commit();

                return new TemplateApi<AppFieldDTO>(null, null, "Thêm mới thành công !", true, 0, 0, 0, 0);
            }
            catch (Exception)
            {
                // roll the transaction back
                tran.Rollback();
                throw;
            }
        }

        public async Task<TemplateApi<AppFieldDTO>> UpdateAsync(AppFieldDTO model, Guid idUserCurrent, string fullName)
        {
            using IDbConnection connection = new SqlConnection(_configuration.GetConnectionString("DBConnection"));
            connection.Open();
            using var tran = connection.BeginTransaction();

            try
            {
                var app = await connection.QueryFirstOrDefaultAsync<App>(AppSqlQueries.QueryGetByIdApp, new { Id = model.AppId }, transaction: tran);

                if (app == null)
                {
                    return new TemplateApi<AppFieldDTO>(null, null, "Không tìm thấy ứng dụng !", false, 0, 0, 0, 0);
                }

                var tableName = app.AppCode;

                var rowCount = await connection.ExecuteScalarAsync<int>($@"SELECT COUNT(*) FROM [{tableName}]", transaction: tran);

                if (rowCount > 0)
                {
                    return new TemplateApi<AppFieldDTO>(null, null, "Không thể chỉnh sửa cột trong bảng vì đang có dữ liệu.", false, 0, 0, 0, 0);
                }

                var appField = await connection.QueryFirstOrDefaultAsync<AppField>(AppFieldSqlQueries.QueryGetByIdAppField, new { Id = model.Id }, transaction: tran);

                if (appField == null)
                {
                    return new TemplateApi<AppFieldDTO>(null, null, "Không tìm thấy trường dữ liệu !", false, 0, 0, 0, 0);
                }

                var field = await connection.QueryFirstOrDefaultAsync<Field>(FieldQueries.QueryGetByIdField, new { Id = appField.FieldId }, transaction: tran);

                if (field == null)
                {
                    return new TemplateApi<AppFieldDTO>(null, null, "Không tìm thấy trường này !", false, 0, 0, 0, 0);
                }


                var appFieldModel = model.Adapt<AppField>();

                var appFields = await connection.QueryAsync<AppField>(AppFieldSqlQueries.QueryGetByAppId, new { AppId = model.AppId }, transaction: tran);


                if (appFieldModel.Sort == 0)
                {
                    if (appFields == null)
                    {
                        appFieldModel.Sort = 1;
                    }
                    else
                    {
                        appFieldModel.Sort = appFields.Max(e => e.Sort) + 1;
                    }
                }

                List<Guid> appFieldIds = new List<Guid> { appFieldModel.Id };


                if (field.Type == FieldType.Dropdown || field.Type == FieldType.Radio || field.Type == FieldType.Checkbox)
                {
                    if (appFieldModel.Options == null || !appFieldModel.Options.Any())
                    {
                        return new TemplateApi<AppFieldDTO>(null, null, "Vui lòng nhập ít nhất một tùy chọn !", false, 0, 0, 0, 0);
                    }

                    await connection.ExecuteAsync(FieldOptionQueries.QueryDeleteFieldOption, new { AppFieldId = appFieldIds }, tran);

                    foreach (var opt in appFieldModel.Options)
                    {
                        var fieldOption = new FieldOptionDTO
                        {
                            Id = Guid.NewGuid(),
                            AppFieldId = appFieldModel.Id,
                            Label = opt.Label,
                            Value = opt.Value,
                            SortOrder = opt.SortOrder,
                            UpdatedAt = DateTime.Now,
                            CreatedAt = DateTime.Now
                        };

                        await connection.ExecuteAsync(FieldOptionQueries.QueryInsertFieldOption, fieldOption, tran);
                    }

                    if (appFields != null && appFields.Any())
                    {
                        // Bỏ chính model ra khỏi danh sách để tránh trùng
                        var otherItems = appFields
                            .Where(x => x.Id != appFieldModel.Id)
                            .OrderBy(x => x.Sort)
                            .ToList();

                        // Tính vị trí index trong danh sách mới
                        int insertIndex = appFieldModel.Sort - 1;
                        if (insertIndex < 0) insertIndex = 0;
                        if (insertIndex > otherItems.Count) insertIndex = otherItems.Count;

                        // Chèn model vào đúng vị trí mong muốn
                        otherItems.Insert(insertIndex, appFieldModel);

                        // Gán lại Sort từ 1 trở đi
                        for (int i = 0; i < otherItems.Count; i++)
                        {
                            var item = otherItems[i];
                            item.Sort = i + 1;

                            await connection.ExecuteAsync(AppFieldSqlQueries.QueryUpdateSortAppField, item, tran);
                        }
                    }

                    var alterTableQuery = $"ALTER TABLE [{tableName}] ALTER COLUMN [{appField.Key}] NVARCHAR(MAX) NULL";

                    await connection.ExecuteAsync(alterTableQuery, transaction: tran);
                }
                else if (field.Type == FieldType.Text)
                {
                    if (appFieldModel.MaxLength <= 0)
                    {
                        return new TemplateApi<AppFieldDTO>(null, null, "Vui lòng nhập độ dài tối đa !", false, 0, 0, 0, 0);
                    }

                    var alterTableQuery = $"ALTER TABLE [{tableName}] ALTER COLUMN [{appField.Key}] NVARCHAR({appFieldModel.MaxLength}) NULL";

                    await connection.ExecuteAsync(alterTableQuery, transaction: tran);
                }
                else if (field.Type == FieldType.TextArea)
                {
                    var alterTableQuery = $"ALTER TABLE [{tableName}] ALTER COLUMN [{appField.Key}] NVARCHAR(MAX) NULL";

                    await connection.ExecuteAsync(alterTableQuery, transaction: tran);
                }
                else if (field.Type == FieldType.Number)
                {
                    var alterTableQuery = $"ALTER TABLE [{tableName}] ALTER COLUMN [{appField.Key}] INT NULL";

                    await connection.ExecuteAsync(alterTableQuery, transaction: tran);
                }
                else if (field.Type == FieldType.DateTime)
                {
                    var alterTableQuery = $"ALTER TABLE [{tableName}] ALTER COLUMN [{appField.Key}] DATETIME NULL";

                    await connection.ExecuteAsync(alterTableQuery, transaction: tran);
                }
                else if (field.Type == FieldType.File)
                {
                    var alterTableQuery = $"ALTER TABLE [{tableName}] ALTER COLUMN [{appField.Key}] NVARCHAR(MAX) NULL";

                    await connection.ExecuteAsync(alterTableQuery, transaction: tran);
                }
                else if (field.Type == FieldType.Percent)
                {
                    var alterTableQuery = $"ALTER TABLE [{tableName}] ALTER COLUMN [{appField.Key}] DECIMAL(5,2) NULL";

                    await connection.ExecuteAsync(alterTableQuery, transaction: tran);
                }
                else if (field.Type == FieldType.Currency)
                {
                    var alterTableQuery = $"ALTER TABLE [{tableName}] ALTER COLUMN [{appField.Key}] DECIMAL(17,2) NULL";

                    await connection.ExecuteAsync(alterTableQuery, transaction: tran);
                }
                else if (field.Type == FieldType.Decimal)
                {
                    var alterTableQuery = $"ALTER TABLE [{tableName}] ALTER COLUMN [{appField.Key}] DECIMAL({appFieldModel.Precision},{appFieldModel.Scale}) NULL";

                    await connection.ExecuteAsync(alterTableQuery, transaction: tran);
                }
                else if (field.Type == FieldType.Email)
                {
                    var alterTableQuery = $"ALTER TABLE [{tableName}] ALTER COLUMN [{appField.Key}] NVARCHAR(250) NULL";

                    await connection.ExecuteAsync(alterTableQuery, transaction: tran);
                }
                else if (field.Type == FieldType.Phone)
                {
                    var alterTableQuery = $"ALTER TABLE [{tableName}] ALTER COLUMN [{appField.Key}] NVARCHAR(20) NULL";

                    await connection.ExecuteAsync(alterTableQuery, transaction: tran);
                }
                else if (field.Type == FieldType.Calculate)
                {
                    var alterTableQuery = $"ALTER TABLE [{tableName}] ALTER COLUMN [{appField.Key}] DECIMAL(18,2) NULL";

                    await connection.ExecuteAsync(alterTableQuery, transaction: tran);
                }
                else if (field.Type == FieldType.Lookup)
                {

                    #region Xóa bảng lookup trung gian cũ nếu có
                    var appLookupOld = await connection.QueryFirstOrDefaultAsync<App>(AppSqlQueries.QueryGetByIdApp, new { Id = appField.AppIdLookup }, transaction: tran);

                    if (appLookupOld == null)
                    {
                        return new TemplateApi<AppFieldDTO>(null, null, "Không tìm thấy ứng dụng đích !", false, 0, 0, 0, 0);
                    }

                    var tableDropExists = await connection.QueryFirstOrDefaultAsync<int>(AppSqlQueries.CheckTableQuery, new { TableName = appField.Key! }, tran);

                    if (tableDropExists == 1) await connection.ExecuteAsync($"DROP TABLE [{appField.Key!}]", transaction: tran);

                    string fkNameOld = $"FK_{tableName}_{appField.Key}_{appLookupOld.AppCode}";

                    var fkExists = await connection.ExecuteScalarAsync<int>(@"SELECT COUNT(*) FROM sys.foreign_keys WHERE name = @FkName", new { FkName = fkNameOld }, transaction: tran);

                    if (fkExists > 0)
                    {
                        await connection.ExecuteAsync($"ALTER TABLE [{tableName}] DROP CONSTRAINT [{fkNameOld}]", transaction: tran);
                    }

                    var columnExists = await connection.ExecuteScalarAsync<int>(@$"SELECT COUNT(*) FROM INFORMATION_SCHEMA.COLUMNS WHERE TABLE_NAME = @tableName AND COLUMN_NAME = @columnName",
                            new { tableName, columnName = appField.Key },
                            transaction: tran
                        );

                    if (columnExists > 0)
                    {
                        await connection.ExecuteAsync($"ALTER TABLE [{tableName}] DROP COLUMN [{appField.Key}]", transaction: tran);
                    }


                    #endregion

                    #region Lookup mới
                    var appLookupNew = await connection.QueryFirstOrDefaultAsync<App>(AppSqlQueries.QueryGetByIdApp, new { Id = appFieldModel.AppIdLookup }, transaction: tran);

                    if (appLookupNew == null)
                    {
                        return new TemplateApi<AppFieldDTO>(null, null, "Không tìm thấy ứng dụng đích !", false, 0, 0, 0, 0);
                    }

                    string fkName = $"FK_{tableName}_{appField.Key}_{appLookupNew.AppCode}";
                    #endregion


                    if (appFieldModel.IsMultiple == false)
                    {

                        await connection.ExecuteAsync($@"ALTER TABLE [{tableName}] 
                                                               ADD [{appField.Key}] UNIQUEIDENTIFIER NULL", transaction: tran);

                        await connection.ExecuteAsync($@"ALTER TABLE [{tableName}] 
                                                               ADD CONSTRAINT [{fkName}]
                                                               FOREIGN KEY ([{appField.Key}]) 
                                                               REFERENCES [{appLookupNew.AppCode}]([Id]) 
                                                               ON DELETE NO ACTION", transaction: tran);
                    }
                    else
                    {
                        string tableNameLink = appField.Key!;
                        string columnSourceName = app.AppCode!;
                        string columnTargetName = appLookupNew.AppCode!;

                        await connection.ExecuteAsync(AppSqlQueries.QueryCreateTableApp, new { TableName = tableNameLink }, tran);

                        var tableExists = await connection.QueryFirstOrDefaultAsync<int>(AppSqlQueries.CheckTableQuery, new { TableName = tableNameLink }, tran);

                        if (tableExists == 1)
                        {
                            await connection.ExecuteAsync($"ALTER TABLE [{tableNameLink}] ADD [{columnSourceName}] UNIQUEIDENTIFIER NULL", null, tran);
                            await connection.ExecuteAsync($"ALTER TABLE [{tableNameLink}] ADD [{columnTargetName}] UNIQUEIDENTIFIER NULL", null, tran);
                            await connection.ExecuteAsync($@"
                                                            ALTER TABLE [{tableNameLink}]
                                                            ADD CONSTRAINT FK_{tableNameLink}_{columnSourceName}
                                                            FOREIGN KEY ([{columnSourceName}]) REFERENCES [{columnSourceName}]([Id]) ON DELETE NO ACTION", transaction: tran);
                            await connection.ExecuteAsync($@"
                                                            ALTER TABLE [{tableNameLink}]
                                                            ADD CONSTRAINT FK_{tableNameLink}_{columnTargetName}
                                                            FOREIGN KEY ([{columnTargetName}]) REFERENCES [{columnTargetName}]([Id]) ON DELETE NO ACTION", transaction: tran);
                        }
                        else
                        {
                            tran.Rollback();
                            return new TemplateApi<AppFieldDTO>(null, null, "Có lỗi khi thêm trường dữ liệu Lookup !", false, 0, 0, 0, 0);
                        }
                    }
                }
                else if (field.Type == FieldType.Location)
                {
                    var alterTableQuery = $"ALTER TABLE [{tableName}] ALTER COLUMN [{appField.Key}] NVARCHAR(MAX) NULL";

                    await connection.ExecuteAsync(alterTableQuery, transaction: tran);
                }
                else if (field.Type == FieldType.Lookup)
                {
                    var alterTableQuery = $"ALTER TABLE [{tableName}] ALTER COLUMN [{appField.Key}] NVARCHAR(MAX) NULL";

                    await connection.ExecuteAsync(alterTableQuery, transaction: tran);
                }
                else if (field.Type == FieldType.ListUser)
                {
                    var alterTableQuery = $"ALTER TABLE [{tableName}] ALTER COLUMN [{appField.Key}] NVARCHAR(MAX) NULL";
                    await connection.ExecuteAsync(alterTableQuery, transaction: tran);
                }
                else if (field.Type == FieldType.ListUnit)
                {
                    var alterTableQuery = $"ALTER TABLE [{tableName}] ALTER COLUMN [{appField.Key}] NVARCHAR(MAX) NULL";
                    await connection.ExecuteAsync(alterTableQuery, transaction: tran);
                }
                else if (field.Type == FieldType.Category)
                {
                    var alterTableQuery = $"ALTER TABLE [{tableName}] ALTER COLUMN [{appField.Key}] NVARCHAR(MAX) NULL";
                    await connection.ExecuteAsync(alterTableQuery, transaction: tran);
                }
                else if (field.Type == FieldType.Details)
                {
                    var appDetailsNew = await connection.QueryFirstOrDefaultAsync<App>(AppSqlQueries.QueryGetByIdApp, new { Id = appFieldModel.AppIdDetails }, transaction: tran);

                    if (appDetailsNew == null)
                    {
                        return new TemplateApi<AppFieldDTO>(null, null, "Không tìm thấy ứng dụng chi tiết !", false, 0, 0, 0, 0);
                    }

                    var appDetailsOld = await connection.QueryFirstOrDefaultAsync<App>(AppSqlQueries.QueryGetByIdApp, new { Id = appField.AppIdDetails }, transaction: tran);

                    if (appDetailsOld == null)
                    {
                        return new TemplateApi<AppFieldDTO>(null, null, "Không tìm thấy ứng dụng chi tiết cũ !", false, 0, 0, 0, 0);
                    }

                    await connection.ExecuteAsync($"ALTER TABLE [{appDetailsOld.AppCode}] DROP COLUMN [{appField.Key}]", transaction: tran);

                    await connection.ExecuteAsync($"ALTER TABLE [{appDetailsNew.AppCode}] ADD [{appField.Key}] UNIQUEIDENTIFIER NULL", null, tran);

                    await connection.ExecuteAsync($"ALTER TABLE [{appDetailsNew.AppCode}] ALTER COLUMN [{appField.Key}] UNIQUEIDENTIFIER NULL", transaction: tran);
                }
                else
                {
                    return new TemplateApi<AppFieldDTO>(null, null, "Loại trường không hợp lệ !", false, 0, 0, 0, 0);
                }


                await connection.ExecuteAsync(AppFieldSqlQueries.QueryUpdateAppField, appFieldModel, tran);


                var diary = new Diary()
                {
                    Id = Guid.NewGuid(),
                    Content = $"{fullName} đã cập nhật bảng AppField",
                    UserId = idUserCurrent,
                    UserName = fullName,
                    DateCreate = DateTime.Now,
                    Title = "Cập nhật CSDL",
                    Operation = "Update",
                    Table = "AppField",
                    IsSuccess = true,
                    WithId = model.Id
                };

                await connection.ExecuteAsync(DiarySqlQueries.QuerySaveDiary, diary, tran);

                tran.Commit();

                return new TemplateApi<AppFieldDTO>(null, null, "Cập nhật thành công !", true, 0, 0, 0, 0);
            }
            catch (Exception)
            {
                // roll the transaction back
                tran.Rollback();
                throw;
            }
        }

        public async Task<TemplateApi<AppFieldDTO>> RemoveListAsync(List<Guid> ids, Guid idUserCurrent, string fullName)
        {
            using IDbConnection connection = new SqlConnection(_configuration.GetConnectionString("DBConnection"));
            connection.Open();
            using var tran = connection.BeginTransaction();

            try
            {
                var af = await connection.QueryFirstOrDefaultAsync<AppField>(AppFieldSqlQueries.QueryGetByIdAppField, new { Id = ids.Count > 0 ? ids[0] : Guid.Empty }, transaction: tran);

                if (af == null) return new TemplateApi<AppFieldDTO>(null, null, "Có trường dữ liệu không tồn tại !", false, 0, 0, 0, 0);


                var app = await connection.QueryFirstOrDefaultAsync<App>(AppSqlQueries.QueryGetByIdApp, new { Id = af.AppId }, transaction: tran);

                if (app == null) return new TemplateApi<AppFieldDTO>(null, null, "Không tìm thấy ứng dụng !", false, 0, 0, 0, 0);

                var tableName = app.AppCode;

                var rowCount = await connection.ExecuteScalarAsync<int>($@"SELECT COUNT(*) FROM [{tableName}]", transaction: tran);

                if (rowCount > 0) return new TemplateApi<AppFieldDTO>(null, null, "Không thể xóa cột trong bảng vì đang có dữ liệu.", false, 0, 0, 0, 0);



                foreach (var id in ids)
                {
                    var appField = await connection.QueryFirstOrDefaultAsync<AppField>(AppFieldSqlQueries.QueryGetByIdAppField, new { Id = id }, transaction: tran);

                    if (appField == null)
                    {
                        tran.Rollback();

                        return new TemplateApi<AppFieldDTO>(null, null, "Không tìm thấy trường dữ liệu !", false, 0, 0, 0, 0);
                    }

                    var field = await connection.QueryFirstOrDefaultAsync<Field>(FieldQueries.QueryGetByIdField, new { Id = appField.FieldId }, transaction: tran);

                    if (field == null)
                    {
                        tran.Rollback();

                        return new TemplateApi<AppFieldDTO>(null, null, "Không tìm thấy trường này !", false, 0, 0, 0, 0);
                    }

                    var columnName = appField.Key;

                    if (field.Type == FieldType.Text ||
                            field.Type == FieldType.TextArea ||
                            field.Type == FieldType.Number ||
                            field.Type == FieldType.DateTime ||
                            field.Type == FieldType.File ||
                            field.Type == FieldType.Percent ||
                            field.Type == FieldType.Currency ||
                            field.Type == FieldType.Decimal ||
                            field.Type == FieldType.Email ||
                            field.Type == FieldType.Phone ||
                            field.Type == FieldType.Location ||
                            field.Type == FieldType.ListUser ||
                            field.Type == FieldType.ListUnit ||
                            field.Type == FieldType.Category
                            )
                    {
                        columnName = appField.Key;
                    }
                    else if (field.Type == FieldType.Dropdown || field.Type == FieldType.Radio || field.Type == FieldType.Checkbox)
                    {
                        await connection.ExecuteAsync(FieldOptionQueries.QueryDeleteFieldOptionOne, new { AppFieldId = id }, transaction: tran);

                        columnName = appField.Key;
                    }
                    else if (field.Type == FieldType.Calculate)
                    {

                    }
                    else if (field.Type == FieldType.Lookup)
                    {

                        if (appField.IsMultiple == true)
                        {
                            var appLookup = await connection.QueryFirstOrDefaultAsync<App>(AppSqlQueries.QueryGetByIdApp, new { Id = appField.AppIdLookup }, transaction: tran);

                            if (appLookup == null)
                            {
                                tran.Rollback();

                                return new TemplateApi<AppFieldDTO>(null, null, "Không tìm thấy ứng dụng đích !", false, 0, 0, 0, 0);
                            }

                            var tableExists = await connection.QueryFirstOrDefaultAsync<int>(AppSqlQueries.CheckTableQuery, new { TableName = appLookup.AppCode }, tran);

                            if (tableExists == 1) await connection.ExecuteAsync($"DROP TABLE [{appField.Key}]", transaction: tran);

                            await connection.ExecuteAsync(AppFieldSqlQueries.QueryDeleteAppFieldOne, new { Id = id }, tran);

                            continue;
                        }
                        else
                        {
                            columnName = appField.Key;
                        }


                    }
                    else if (field.Type == FieldType.Details)
                    {
                        var appDetails = await connection.QueryFirstOrDefaultAsync<App>(AppSqlQueries.QueryGetByIdApp, new { Id = appField.AppIdDetails }, transaction: tran);

                        if (appDetails == null)
                        {
                            tran.Rollback();

                            return new TemplateApi<AppFieldDTO>(null, null, "Không tìm thấy ứng dụng chi tiết !", false, 0, 0, 0, 0);
                        }

                        await connection.ExecuteAsync($"ALTER TABLE [{appDetails.AppCode}] DROP COLUMN [{columnName}]", transaction: tran);

                        await connection.ExecuteAsync(AppFieldSqlQueries.QueryDeleteAppFieldOne, new { Id = id }, tran);

                        continue;
                    }
                    else
                    {
                        tran.Rollback();

                        return new TemplateApi<AppFieldDTO>(null, null, "Có loại trường không hợp lệ !", false, 0, 0, 0, 0);
                    }

                    await connection.ExecuteAsync($"ALTER TABLE [{tableName}] DROP COLUMN [{columnName}]", transaction: tran);

                    await connection.ExecuteAsync(AppFieldSqlQueries.QueryDeleteAppFieldOne, new { Id = id }, tran);
                }



                var diaries = ids.Select(id => new Diary
                {
                    Id = Guid.NewGuid(),
                    Content = $"{fullName} đã xóa từ bảng AppField",
                    UserId = idUserCurrent,
                    UserName = fullName,
                    DateCreate = DateTime.Now,
                    Title = "Xóa từ CSDL",
                    Operation = "Delete",
                    Table = "AppField",
                    IsSuccess = true,
                    WithId = id
                }).ToList();

                await connection.ExecuteAsync(DiarySqlQueries.QuerySaveDiary, diaries, tran);

                tran.Commit();

                return new TemplateApi<AppFieldDTO>(null, null, "Xóa dữ liệu thành công !", true, 0, 0, 0, 0);
            }
            catch (Exception)
            {
                tran.Rollback();
                throw;
            }
        }

        public async Task<bool> IsCalculableFieldAsync(string key)
        {
            using IDbConnection connection = new SqlConnection(_configuration.GetConnectionString("DBConnection"));
            connection.Open();

            var data = (await connection.QueryFirstOrDefaultAsync<FieldDTO>(AppFieldSqlQueries.QueryGetFieldByKey, new { Key = key }));

            if (data == null)
            {
                return false;
            }
            else if (data.Type == FieldTypeDTO.Number || data.Type == FieldTypeDTO.Percent || data.Type == FieldTypeDTO.Currency || data.Type == FieldTypeDTO.Decimal || data.Type == FieldTypeDTO.Calculate || data.Type == FieldTypeDTO.Dropdown || data.Type == FieldTypeDTO.Category || data.Type == FieldTypeDTO.DateTime)
            {
                return true;
            }

            return false;
        }

        public async Task<TemplateApi<ProvinceWithWardsDTO>> GetAllProvincesWithWardsAsync()
        {
            using IDbConnection connection = new SqlConnection(_configuration.GetConnectionString("DBConnection"));
            connection.Open();

            var provinces = (await connection.QueryAsync<Province>("SELECT * FROM Provinces")).ToList();
            var wards = (await connection.QueryAsync<Ward>("SELECT * FROM Wards")).ToList();

            var result = provinces.Select(p => new ProvinceWithWards
            {
                Id = p.Id,
                Type = p.Type,
                NameProvince = p.NameProvince,
                Wards = wards.Where(w => w.ProvinceId == p.Id).ToList()
            }).ToList();

            return new Pagination().HandleGetAllRespond(0, 0, result.Select(r => r.Adapt<ProvinceWithWardsDTO>()), result.Count);

        }

        public async Task<TemplateApi<AppFieldCustom>> GetDataInApp(Guid appId)
        {
            using IDbConnection connection = new SqlConnection(_configuration.GetConnectionString("DBConnection"));
            connection.Open();


            var app = (await connection.QueryFirstOrDefaultAsync<AppDTO>(AppSqlQueries.QueryGetByIdApp, new { Id = appId }));

            if (app == null)
            {
                return new TemplateApi<AppFieldCustom>(null, null, "Không tìm thấy ứng dụng !", false, 0, 0, 0, 0);
            }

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


            string queryDynamicTable = $"SELECT * FROM [{app.AppCode}] ORDER BY CreatedAt DESC";

            var result = await connection.QueryAsync(queryDynamicTable);

            var filteredResult = new List<dynamic>();

            foreach (var item in result)
            {
                var dict = (IDictionary<string, object>)item;

                if (!dict.ContainsKey("Id")) continue;

                var id = dict["Id"] as Guid?;

                if (app.HasWorkflowConfig)
                {
                    var workflowInstances = await connection.QueryFirstOrDefaultAsync<WorkflowInstances>(WorkflowInstancesSqlQueries.QueryGetByItemId, new { ItemId = id });

                    if (workflowInstances != null && workflowInstances.IsCompleted)
                    {
                        filteredResult.Add(item);
                    }
                }
                else
                {
                    filteredResult.Add(item);
                }
            }

            List<Dictionary<string, object>> dataDict = filteredResult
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

        public async Task<TemplateApi<AppFieldDTO>> GetByIdCategoryAsync(Guid idCategory)
        {
            using IDbConnection connection = new SqlConnection(_configuration.GetConnectionString("DBConnection"));
            connection.Open();

            var data = await connection.QueryFirstOrDefaultAsync<AppField>(AppFieldSqlQueries.QueryGetByIdCategory, new { CategoryId = idCategory });
            return new Pagination().HandleGetByIdRespond(data.Adapt<AppFieldDTO>());
        }
    }



}
