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
using OfficeOpenXml;
using OfficeOpenXml.Style;
using System.Data;
using System.Text.Json;
using System.Threading.Channels;

namespace IZI.DA.Application.Implement.Repositories
{
    public class ExplanationRepository : IExplanationRepository
    {
        #region ===[ Private Members ]=============================================================

        private readonly IConfiguration _configuration;
        private readonly Channel<EmailMessage> _channel;
        private readonly IReferenceNumberService _referenceService;
        private readonly IAuditService _auditService;

        #endregion

        #region ===[ Constructor ]=================================================================

        public ExplanationRepository(IConfiguration configuration, Channel<EmailMessage> channel, IReferenceNumberService referenceService, IAuditService auditService)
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

        public async Task<TemplateApi<ExplanationDTO>> GetAllAsync(int pageNumber, int pageSize)
        {
            using IDbConnection connection = new SqlConnection(_configuration.GetConnectionString("DBConnection"));
            connection.Open();

            var datas = (await connection.QueryAsync<Explanation>(ExplanationSqlQueries.GetAllExplanation)).ToList();

            return new Pagination().HandleGetAllRespond(pageNumber, pageSize, datas.Select(u => u.Adapt<ExplanationDTO>()), datas.Count);

        }
        public async Task<TemplateApi<ExplanationDTO>> GetAllExplanationByIdParent(Guid idExplanationParent, int pageNumber, int pageSize)
        {
            using IDbConnection connection = new SqlConnection(_configuration.GetConnectionString("DBConnection"));
            connection.Open();

            var units = (await connection.QueryAsync<Explanation>(ExplanationSqlQueries.GetExplanationByParent,
                new { ParentFinanceAccountId = idExplanationParent })).ToList();

            return new Pagination().HandleGetAllRespond(pageNumber, pageSize, units.Select(u => u.Adapt<ExplanationDTO>()),
                units.Count);
        }
        public async Task<TemplateApi<ExplanationDTO>> GetByIdAsync(Guid id)
        {
            using IDbConnection connection = new SqlConnection(_configuration.GetConnectionString("DBConnection"));
            connection.Open();

            var data = await connection.QueryFirstOrDefaultAsync<Explanation>(ExplanationSqlQueries.QueryGetById, new { Id = id });

            return new Pagination().HandleGetByIdRespond(data.Adapt<ExplanationDTO>());
        }

        public async Task<TemplateApi<ExplanationTemplateDTO>> GetExplanationTemplateById(Guid id)
        {
            using IDbConnection connection = new SqlConnection(_configuration.GetConnectionString("DBConnection"));
            connection.Open();

            var data = await connection.QueryFirstOrDefaultAsync<ExplanationTemplate>(ExplanationTemplatesSqlQueries.QueryGetById, new { Id = id });

            return new Pagination().HandleGetByIdRespond(data.Adapt<ExplanationTemplateDTO>());
        }
        public async Task<TemplateApi<ExplanationTemplateDTO>> GetListExplanationTemplate(int pageNumber, int pageSize)
        {
            using IDbConnection connection = new SqlConnection(_configuration.GetConnectionString("DBConnection"));
            connection.Open();

            var datas = (await connection.QueryAsync<ExplanationTemplate>(ExplanationTemplatesSqlQueries.GetAllExplanationTemplates)).ToList();


            return new Pagination().HandleGetAllRespond(pageNumber, pageSize, datas.Select(u => u.Adapt<ExplanationTemplateDTO>()), datas.Count);
        }
        public async Task<TemplateApi<ExplanationTemplateDetailDTO>> GetListTabExplanationTemplate(Guid idExplanationTemplate)
        {
            using IDbConnection connection = new SqlConnection(_configuration.GetConnectionString("DBConnection"));
            connection.Open();

            var datas = (await connection.QueryAsync<ExplanationTemplateDetail>(ExplanationTemplateDetailsSqlQueries.GetAllTabExplanationTemplateDetails, new { IdExplanationTemplate = idExplanationTemplate })).ToList();


            return new Pagination().HandleGetAllRespond(0, 0, datas.Select(u => u.Adapt<ExplanationTemplateDetailDTO>()), datas.Count);
        }
        public async Task<TemplateApi<ExplanationDTO>> InsertAsync(ExplanationDTO model, Guid idUserCurrent, string fullName)
        {
            using IDbConnection connection = new SqlConnection(_configuration.GetConnectionString("DBConnection"));
            connection.Open();
            using var tran = connection.BeginTransaction();

            try
            {
                await _auditService.SetAuditFields(model, idUserCurrent, true);

                //(DateTime curStart, DateTime curEnd) = GetCurrentRange(model.Filter!);

                //List<ExplanationDetail> ExplanationDetails = await CalculateAccountingBalanceSheeAsync(connection, tran, curStart, curEnd, model.ExplanationTemplateId.HasValue ? model.ExplanationTemplateId.Value : Guid.Empty, model.CompanyId);

                var ExplanationDetails = new ExplanationDTO();

                if (model.Id == Guid.Empty)
                {
                    model.Id = Guid.NewGuid();
                    //model.ReferenceNumber = await _referenceService.GenerateAsync(connection, tran, "Explanations", "ACCBS");
                    //model.Status = "Manual";
                    model.IsDeleted = false;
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
                        return new TemplateApi<ExplanationDTO>(null, null, "Dữ liệu không tồn tại !", false, 0, 0, 0, 0);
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

                return new TemplateApi<ExplanationDTO>(null, null, "Thao tác thành công !", true, 0, 0, 0, 0);
            }
            catch (Exception)
            {
                tran.Rollback();
                throw;
            }
        }

        public async Task<TemplateApi<ExplanationTemplateDetailDTO>> GetListExplanationTemplateByType(Guid idParent)
        {
            using IDbConnection connection = new SqlConnection(_configuration.GetConnectionString("DBConnection"));
            connection.Open();

            var datas = (await connection.QueryAsync<ExplanationTemplateDetail>(ExplanationTemplateDetailsSqlQueries.QueryExplanationTemplateParentAndChill, new { TabId = idParent })).ToList();


            return new Pagination().HandleGetAllRespond(0, 0, datas.Select(u => u.Adapt<ExplanationTemplateDetailDTO>()), datas.Count);
        }
        public async Task<TemplateApi<ExplanationTemplateDTO>> UpSertExplanationTemplate(ExplanationTemplateDetailV1 args, Guid idUserCurrent, string fullName)
        {
            using IDbConnection connection = new SqlConnection(_configuration.GetConnectionString("DBConnection"));
            connection.Open();
            using var tran = connection.BeginTransaction();

            try
            {
                var findExplanationTemplate = (await connection.QueryFirstOrDefaultAsync<ExplanationTemplate>(ExplanationTemplatesSqlQueries.QueryGetById, new { Id = args.Id }, transaction: tran));

                if (findExplanationTemplate == null)
                {
                    throw new Exception("CANNOT_FIND_ACCOUNT_BALANCE_SHEET_TEMPLATE");
                }
                //else if (findExplanationTemplate.IsDefault)
                //{
                //    throw new Exception("CANNOT_UPSERT_BALANCE_SHEET_TEMPLATE_DEFAULT");
                //}
                else if (!string.IsNullOrEmpty(args.Name))
                {
                    findExplanationTemplate.Name = args.Name;

                    await _auditService.SetAuditFields(findExplanationTemplate, idUserCurrent, false);

                    await connection.ExecuteAsync(ExplanationTemplatesSqlQueries.QueryUpdate, findExplanationTemplate, transaction: tran);
                }


                foreach (var item in args.ExplanationTemplateDetails)
                {
                    var findTemplate = await connection.QueryFirstOrDefaultAsync<ExplanationTemplateDetail>(
                        ExplanationTemplateDetailsSqlQueries.QueryGetById,
                        new { Id = item.Id },
                        transaction: tran);

                    if (findTemplate == null || item.Id == Guid.Empty)
                    {
                        // Insert
                        var newItem = new ExplanationTemplateDetail
                        {
                            Id = Guid.NewGuid(),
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
                            Isitali = item.Isitali,
                            IsBold = item.IsBold,
                            RowType = item.RowType,
                            SubTable = item.SubTable
                        };

                        await _auditService.SetAuditFields(newItem, idUserCurrent, true);
                        await connection.ExecuteAsync(ExplanationTemplateDetailsSqlQueries.QueryInsertExplanationTemplateDetails, newItem, transaction: tran);
                    }
                    else
                    {
                        // Update
                        findTemplate.Type = args.Type;
                        findTemplate.IdParent = item.IdParent;
                        findTemplate.Index = item.Index;
                        findTemplate.IndexCode = item.IndexCode;
                        findTemplate.Name = item.Name;
                        findTemplate.Description = item.Description;
                        findTemplate.MaSo = item.MaSo;
                        findTemplate.ExplanationDetailName = item.ExplanationDetailName;
                        findTemplate.PartOf = item.PartOf;
                        findTemplate.Isitali = item.Isitali;
                        findTemplate.IsBold = item.IsBold;
                        findTemplate.RowType = item.RowType;
                        findTemplate.SubTable = item.SubTable;

                        await _auditService.SetAuditFields(findTemplate, idUserCurrent, false);
                        await connection.ExecuteAsync(ExplanationTemplateDetailsSqlQueries.QueryUpdateExplanationTemplateDetails, findTemplate, transaction: tran);
                    }
                }

                tran.Commit();
                return new TemplateApi<ExplanationTemplateDTO>(null, null, "Thao tác thành công!", true, 0, 0, 0, 0);
            }
            catch (Exception ex)
            {
                tran.Rollback();
                return new TemplateApi<ExplanationTemplateDTO>(null, null, ex.Message, false, 0, 0, 0, 0);
            }
            finally
            {
                connection.Close();
            }
        }

        public async Task<TemplateApi<ExplanationTemplateDTO>> CloneExplanationTemplate(Guid id, Guid idUserCurrent, string fullName)
        {
            using IDbConnection connection = new SqlConnection(_configuration.GetConnectionString("DBConnection"));
            connection.Open();
            using var tran = connection.BeginTransaction();
            try
            {
                var user = await connection.QueryFirstOrDefaultAsync<User>(UserSqlQueries.UserById, new { Id = idUserCurrent }, transaction: tran);
                var findExplanationTemplate = await connection.QueryFirstOrDefaultAsync<ExplanationTemplate>(ExplanationTemplatesSqlQueries.QueryGetById, new { Id = id }, transaction: tran);
                if (findExplanationTemplate == null)
                {
                    throw new Exception($"CANNOT_FIND_ACCOUNTING_BALANCE_SHEET_TEMPLATE");
                }

                ExplanationTemplate newExplanationTemplate = new ExplanationTemplate();
                newExplanationTemplate.Id = Guid.NewGuid();
                newExplanationTemplate.Name = string.Format("Clone_{0}", findExplanationTemplate.Name);
                newExplanationTemplate.IsDefault = false;
                newExplanationTemplate.Created = DateTime.Now;
                newExplanationTemplate.CreatedByFullName = fullName;
                _auditService.ApplyAuditFieldsFromUser(newExplanationTemplate, user, true);


                var addArrayItem = new List<ExplanationTemplateDetail>();
                var idMapping = new Dictionary<Guid, Guid>();


                var findExplanationTemplateDetail = await connection.QueryAsync<ExplanationTemplateDetail>(ExplanationTemplatesSqlQueries.QueryGetDetailsByTemplateId, new { IdExplanationTemplate = findExplanationTemplate.Id }, transaction: tran);
                if (findExplanationTemplateDetail.Any())
                {
                    foreach (var item in findExplanationTemplateDetail)
                    {
                        var newId = Guid.NewGuid();
                        idMapping[item.Id] = newId;

                        var newItem = new ExplanationTemplateDetail
                        {
                            Id = newId,
                            IdExplanationTemplate = newExplanationTemplate.Id,
                            IdParent = item.IdParent,
                            Name = item.Name,
                            Type = item.Type,
                            Index = item.Index,
                            Description = item.Description,
                            IndexCode = item.IndexCode,
                            MaSo = item.MaSo,
                            ExplanationDetailName = item.ExplanationDetailName,
                            PartOf = item.PartOf,
                            Isitali = item.Isitali,
                            IsBold = item.IsBold,
                            RowType = item.RowType,
                            SubTable = item.SubTable

                        };

                        await _auditService.SetAuditFields(newItem, idUserCurrent, true);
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




                await connection.ExecuteAsync(ExplanationTemplatesSqlQueries.QueryInsert, newExplanationTemplate, tran);


                foreach (var item in addArrayItem)
                    await connection.ExecuteAsync(ExplanationTemplateDetailsSqlQueries.QueryInsertExplanationTemplateDetails, item, transaction: tran);

                //foreach (var item in addArrayItemReportFormula)
                //    await connection.ExecuteAsync(ReportFormulasSqlQueries.QueryInsert, item, transaction: tran);

                //foreach (var item in addArrayItemExplanationTemplateDetailOpeningBalanceMapping)
                //    await connection.ExecuteAsync(ExplanationTemplatesSqlQueries.QueryInsertOpening, item, transaction: tran);

                //foreach (var item in addArrayItemExplanationTemplateDetailClosingBalanceMapping)
                //    await connection.ExecuteAsync(ExplanationTemplatesSqlQueries.QueryInsertClosing, item, transaction: tran);


                tran.Commit();
                return new TemplateApi<ExplanationTemplateDTO>(null, null, "Thao tác thành công!", true, 0, 0, 0, 0);
            }
            catch (Exception ex)
            {
                tran.Rollback();
                return new TemplateApi<ExplanationTemplateDTO>(null, null, ex.Message, false, 0, 0, 0, 0);
            }
            finally
            {
                connection.Close();
            }
        }

        public async Task<TemplateApi<ExplanationTemplateDTO>> DeleteExplanationTemplateById(Guid id)
        {
            using IDbConnection connection = new SqlConnection(_configuration.GetConnectionString("DBConnection"));
            connection.Open();
            using var tran = connection.BeginTransaction();

            try
            {
                await connection.ExecuteAsync(ExplanationTemplateDetailsSqlQueries.QueryDeleteById, new { Id = id }, transaction: tran);

                tran.Commit();

                return new TemplateApi<ExplanationTemplateDTO>(null, null, "Thao tác thành công!", true, 0, 0, 0, 0);
            }
            catch (Exception ex)
            {
                tran.Rollback();
                return new TemplateApi<ExplanationTemplateDTO>(null, null, ex.Message, false, 0, 0, 0, 0);
            }
        }

        public async Task<TemplateApi<ExplanationTemplateDTO>> SetDefaultExplanationTemplate(Guid id, Guid idUserCurrent, string fullName)
        {
            using IDbConnection connection = new SqlConnection(_configuration.GetConnectionString("DBConnection"));
            connection.Open();
            using var tran = connection.BeginTransaction();
            try
            {
                var findExplanationTemplate = await connection.QueryFirstOrDefaultAsync<ExplanationTemplate>(ExplanationTemplatesSqlQueries.QueryGetById, new { Id = id }, transaction: tran);
                if (findExplanationTemplate == null)
                {
                    throw new Exception($"CANNOT_FIND_EXPLANATION_TEMPLATE");
                }
                findExplanationTemplate.IsDefault = true;

                await _auditService.SetAuditFields(findExplanationTemplate, idUserCurrent, false);

                await connection.ExecuteAsync(ExplanationTemplatesSqlQueries.QueryUpdate, findExplanationTemplate, transaction: tran);


                var findExplanationTemplates = (await connection.QueryAsync<ExplanationTemplate>(ExplanationTemplatesSqlQueries.GetAllExplanationTemplates, transaction: tran)).ToList();

                foreach (var item in findExplanationTemplates.Where(e => e.Id != id && e.IsDefault))
                {
                    item.IsDefault = false;
                    await _auditService.SetAuditFields(item, idUserCurrent, false);
                    await connection.ExecuteAsync(ExplanationTemplatesSqlQueries.QueryUpdate, item, transaction: tran);
                }

                tran.Commit();
                return new TemplateApi<ExplanationTemplateDTO>(null, null, "Thao tác thành công!", true, 0, 0, 0, 0);
            }
            catch (Exception ex)
            {
                tran.Rollback();
                return new TemplateApi<ExplanationTemplateDTO>(null, null, ex.Message, false, 0, 0, 0, 0);
            }
            finally
            {
                connection.Close();
            }
        }

        //ExportExplanation(string TEMPLATE_PATH)

        public async Task<byte[]> ExportExplanation(string TEMPLATE_PATH, Guid idUserCurrent, Guid id)
        {
            OfficeOpenXml.ExcelPackage.LicenseContext = OfficeOpenXml.LicenseContext.NonCommercial;

            using var package = new ExcelPackage(new FileInfo(TEMPLATE_PATH));
            var worksheet = package.Workbook.Worksheets[0];
            worksheet.Cells.Style.Font.Name = "Times New Roman";

            using IDbConnection connection = new SqlConnection(_configuration.GetConnectionString("DBConnection"));
            connection.Open();

            var details = (await connection.QueryAsync<ExplanationTemplateDetail>(
                ExplanationTemplateDetailsSqlQueries.GetAllExplanationTemplateDetailByTeamplate, new { IdExplanationTemplate = id }
            )).OrderBy(x => x.Index).ToList();

            var user = await connection.QueryFirstOrDefaultAsync<User>(UserSqlQueries.UserById, new { Id = idUserCurrent });
            var unit = await connection.QueryFirstOrDefaultAsync<Unit>(UnitSqlQueries.GetByIdUnit, new { Id = user.UnitId });
            worksheet.Cells[1, 1].Value = unit.UnitName;
            worksheet.Cells[1, 1].Style.Font.Bold = true;


            string dateText = $"..., Ngày ... tháng ... năm ...";

            //  lấy ô bắt đầu á 
            int startRow = 6;
            int col = 1;
            int maxTableCols = 1;
            foreach (var d in details.Where(d => d.RowType == "table" && !string.IsNullOrEmpty(d.SubTable)))
            {
                try
                {
                    using var doc = JsonDocument.Parse(d.SubTable);

                    if (doc.RootElement.TryGetProperty("data", out var data) &&
                        data.ValueKind == JsonValueKind.Array &&
                        data.GetArrayLength() > 0)
                    {

                        var firstRow = data[0];
                        if (firstRow.ValueKind == JsonValueKind.Object)
                        {
                            int count = firstRow.EnumerateObject().Count();
                            if (count > maxTableCols) maxTableCols = count;
                        }
                    }
                }
                catch
                {

                }
            }


            int rowIndex = startRow;
            var tabOrder = (await connection.QueryAsync<ExplanationTemplateDetail>(
                ExplanationTemplateDetailsSqlQueries.GetAllTabExplanationTemplateDetails, new { IdExplanationTemplate = id }
            )).OrderBy(x => x.Index).ToList();



            foreach (var tab in tabOrder)
            {
                var typeDetails = (await connection.QueryAsync<ExplanationTemplateDetail>(
                ExplanationTemplateDetailsSqlQueries.QueryExplanationTemplateParentAndChillExport, new { TabId = tab.Id }
            )).ToList();

                if (typeDetails.Count == 0) continue;


                var rangeName = worksheet.Cells[rowIndex, 1, rowIndex, 1 + maxTableCols - 2];
                rangeName.Merge = true;
                rangeName.Value = tab.Name;
                rangeName.Style.Font.Bold = true;
                rangeName.Style.HorizontalAlignment = OfficeOpenXml.Style.ExcelHorizontalAlignment.Left;
                rangeName.Style.VerticalAlignment = OfficeOpenXml.Style.ExcelVerticalAlignment.Top;

                rowIndex++;

                foreach (var detail in typeDetails)
                {
                    if (detail.RowType == "table" && !string.IsNullOrEmpty(detail.SubTable))
                    {
                        using var doc = JsonDocument.Parse(detail.SubTable);
                        var root = doc.RootElement;

                        var schema = root.GetProperty("schema");
                        var columns = schema.GetProperty("columns").EnumerateArray().ToList();
                        var data = root.GetProperty("data").EnumerateArray().ToList();

                        int tableStartRow = rowIndex;
                        int headerRow1 = rowIndex;
                        int headerRow2 = rowIndex + 1;
                        int currentCol = col;

                        // Duyệt columns á
                        foreach (var colDef in columns)
                        {
                            string title = colDef.GetProperty("title").GetString();

                            if (colDef.TryGetProperty("children", out var children))
                            {
                                int childCount = children.GetArrayLength();


                                worksheet.Cells[headerRow1, currentCol, headerRow1, currentCol + childCount - 1].Merge = true;
                                worksheet.Cells[headerRow1, currentCol].Value = title;
                                worksheet.Cells[headerRow1, currentCol, headerRow1, currentCol + childCount - 1].Style.HorizontalAlignment =
                                    OfficeOpenXml.Style.ExcelHorizontalAlignment.Center;
                                worksheet.Cells[headerRow1, currentCol, headerRow1, currentCol + childCount - 1].Style.Font.Bold = true;


                                foreach (var child in children.EnumerateArray())
                                {
                                    string childTitle = child.GetProperty("title").GetString();
                                    worksheet.Cells[headerRow2, currentCol].Value = childTitle;
                                    worksheet.Cells[headerRow2, currentCol].Style.HorizontalAlignment =
                                        OfficeOpenXml.Style.ExcelHorizontalAlignment.Center;
                                    worksheet.Cells[headerRow2, currentCol].Style.Font.Bold = true;
                                    currentCol++;
                                }
                            }
                            else
                            {
                                worksheet.Cells[headerRow1, currentCol, headerRow2, currentCol].Merge = true;
                                worksheet.Cells[headerRow1, currentCol].Value = title;
                                worksheet.Cells[headerRow1, currentCol].Style.HorizontalAlignment =
                                    OfficeOpenXml.Style.ExcelHorizontalAlignment.Center;
                                worksheet.Cells[headerRow1, currentCol].Style.VerticalAlignment =
                                    OfficeOpenXml.Style.ExcelVerticalAlignment.Center;
                                worksheet.Cells[headerRow1, currentCol].Style.Font.Bold = true;
                                currentCol++;
                            }
                        }

                        // render row
                        rowIndex = headerRow2 + 1;
                        foreach (var row in data)
                        {
                            currentCol = col;
                            bool isBoldRow = false;
                            foreach (var colDef in columns)
                            {
                                if (colDef.TryGetProperty("children", out var children))
                                {
                                    foreach (var child in children.EnumerateArray())
                                    {
                                        string key = child.GetProperty("key").GetString();
                                        var val = row.TryGetProperty(key, out var v) ? v.ToString() : "";

                                        // gán giá trị vào ô
                                        worksheet.Cells[rowIndex, currentCol].Value = val;

                                        // check: nếu ô có chứa "Cộng" (không phân biệt hoa thường) -> đánh dấu in đậm cả dòng
                                        if (!string.IsNullOrWhiteSpace(val) &&
                                            val.IndexOf("Cộng", StringComparison.OrdinalIgnoreCase) >= 0)
                                        {
                                            isBoldRow = true;
                                            var cell = worksheet.Cells[rowIndex, currentCol];
                                            cell.Style.HorizontalAlignment = OfficeOpenXml.Style.ExcelHorizontalAlignment.Center;
                                            cell.Style.VerticalAlignment = OfficeOpenXml.Style.ExcelVerticalAlignment.Center;
                                        }

                                        currentCol++;
                                    }
                                }
                                else
                                {
                                    string key = colDef.GetProperty("key").GetString();
                                    var val = row.TryGetProperty(key, out var v) ? v.ToString() : "";

                                    worksheet.Cells[rowIndex, currentCol].Value = val;

                                    if (!string.IsNullOrWhiteSpace(val) &&
                                        val.IndexOf("Cộng", StringComparison.OrdinalIgnoreCase) >= 0)
                                    {
                                        isBoldRow = true;
                                        var cell = worksheet.Cells[rowIndex, currentCol];
                                        cell.Style.HorizontalAlignment = OfficeOpenXml.Style.ExcelHorizontalAlignment.Center;
                                        cell.Style.VerticalAlignment = OfficeOpenXml.Style.ExcelVerticalAlignment.Center;
                                    }
                                    currentCol++;
                                }
                            }
                            if (isBoldRow)
                            {
                                worksheet.Cells[rowIndex, col, rowIndex, currentCol - 1].Style.Font.Bold = true;
                            }
                            rowIndex++;
                        }

                        // làm khung cho bảng
                        int lastRow = rowIndex - 1;
                        for (int r = tableStartRow; r <= lastRow; r++)
                        {
                            for (int c = col; c < currentCol; c++)
                            {
                                var cell = worksheet.Cells[r, c];
                                cell.Style.Border.Top.Style = OfficeOpenXml.Style.ExcelBorderStyle.Thin;
                                cell.Style.Border.Bottom.Style = OfficeOpenXml.Style.ExcelBorderStyle.Thin;
                                cell.Style.Border.Left.Style = OfficeOpenXml.Style.ExcelBorderStyle.Thin;
                                cell.Style.Border.Right.Style = OfficeOpenXml.Style.ExcelBorderStyle.Thin;
                            }
                        }
                        for (int c = col; c < currentCol; c++)
                        {
                            int maxLen = 0;
                            for (int r = tableStartRow; r <= lastRow; r++)
                            {
                                var val = worksheet.Cells[r, c].Value?.ToString();
                                if (!string.IsNullOrEmpty(val) && val.Length > maxLen)
                                    maxLen = val.Length;
                            }

                            worksheet.Column(c).Width = Math.Min(50, 20);
                            worksheet.Column(c).Style.WrapText = true;
                        }
                        worksheet.Column(col).Width = 50;


                        rowIndex++;
                    }

                    else
                    {
                        string s1 = detail.Name.Trim();
                        string s2 = detail.Description.Trim();

                        var range = worksheet.Cells[rowIndex, col, rowIndex, col + maxTableCols - 2];
                        range.Merge = true;
                        range.Value = s1 + " " + s2 ?? "";

                        range.Style.WrapText = true;


                        range.Style.VerticalAlignment = OfficeOpenXml.Style.ExcelVerticalAlignment.Top;
                        range.Style.HorizontalAlignment = OfficeOpenXml.Style.ExcelHorizontalAlignment.Left;
                        if (detail.IsBold)
                        {
                            range.Style.Font.Bold = true;
                        }
                        if (detail.Isitali)
                        {
                            range.Style.Font.Italic = true;
                        }
                        string text = (s1 + " " + s2).Trim();
                        int lines = (int)Math.Ceiling((double)text.Length / 310);
                        if (lines < 1) lines = 1;

                        worksheet.Row(rowIndex).Height = lines * 15;

                        rowIndex++;
                    }
                }
            }
            rowIndex += 2;
            worksheet.Cells[rowIndex + 1, col + 1].Value = "Kế toán";
            var ranges4 = worksheet.Cells[rowIndex + 1, col + 1, rowIndex + 1, col + 1];
            ranges4.Style.Font.Bold = true;
            ranges4.Style.HorizontalAlignment = ExcelHorizontalAlignment.Center;
            ranges4.Style.VerticalAlignment = ExcelVerticalAlignment.Center;
            worksheet.Cells[rowIndex + 2, col + 1].Value = "(Ký, họ tên)";
            worksheet.Cells[rowIndex + 2, col + 1].Style.HorizontalAlignment = ExcelHorizontalAlignment.Center;
            worksheet.Cells[rowIndex + 2, col + 1].Style.VerticalAlignment = ExcelVerticalAlignment.Center;

            worksheet.Cells[rowIndex, col + 5].Value = dateText;
            worksheet.Cells[rowIndex + 1, col + 5].Value = "Tổng Giám đốc";
            worksheet.Cells[rowIndex + 2, col + 5].Value = "(Ký, họ tên)";
            var ranges = worksheet.Cells[rowIndex, col + 5, rowIndex, col + 7];
            ranges.Merge = true;
            ranges.Style.HorizontalAlignment = OfficeOpenXml.Style.ExcelHorizontalAlignment.Center;
            ranges.Style.VerticalAlignment = OfficeOpenXml.Style.ExcelVerticalAlignment.Center;
            var range1 = worksheet.Cells[rowIndex + 1, col + 5, rowIndex + 1, col + 7];
            range1.Merge = true;
            range1.Style.Font.Bold = true;
            range1.Style.HorizontalAlignment = OfficeOpenXml.Style.ExcelHorizontalAlignment.Center;
            range1.Style.VerticalAlignment = OfficeOpenXml.Style.ExcelVerticalAlignment.Center;
            var range2 = worksheet.Cells[rowIndex + 2, col + 5, rowIndex + 2, col + 7];
            range2.Merge = true;
            range2.Style.HorizontalAlignment = OfficeOpenXml.Style.ExcelHorizontalAlignment.Center;
            range2.Style.VerticalAlignment = OfficeOpenXml.Style.ExcelVerticalAlignment.Center;

            return package.GetAsByteArray();
        }


        public async Task<byte[]> ExportExplanations(Guid id, byte[] fileBytes, Guid idUserCurrent)
        {
            using IDbConnection connection = new SqlConnection(_configuration.GetConnectionString("DBConnection"));
            connection.Open();
            OfficeOpenXml.ExcelPackage.LicenseContext = OfficeOpenXml.LicenseContext.NonCommercial;

            using var ms = new MemoryStream(fileBytes);
            using var package = new ExcelPackage(ms);

            var worksheet = package.Workbook.Worksheets["TM"];
            if (worksheet == null)
                throw new Exception("Không tìm thấy Sheet TM");
            worksheet.Cells.Style.Font.Name = "Times New Roman";

            var templateDefaul = await connection.QueryFirstOrDefaultAsync<ExplanationTemplateDetail>(ExplanationTemplateDetailsSqlQueries.GetAllExplanationTemplateDetailDefaul);


            var details = (await connection.QueryAsync<ExplanationTemplateMapping>(
                ExplanationTemplateMappingSqlQueries.GetAllExplanationTemplateMappingByTeamplate, new { IdReport = id }
            )).OrderBy(x => x.Index).ToList();

            var detailss = new List<ExplanationTemplateMapping>();
            if (details.Count == 0)
            {
                detailss = (await connection.QueryAsync<ExplanationTemplateMapping>(
                ExplanationTemplateDetailsSqlQueries.GetAllExplanationTemplateDetailByTeamplate, new { IdExplanationTemplate = templateDefaul.Id }
                )).ToList();
            }
            else
            {
                detailss = (await connection.QueryAsync<ExplanationTemplateMapping>(
                ExplanationTemplateMappingSqlQueries.GetAllExplanationTemplateMappingByTeamplate, new { IdReport = id }
            )).ToList();
            }

            var user = await connection.QueryFirstOrDefaultAsync<User>(UserSqlQueries.UserById, new { Id = idUserCurrent });
            var unit = await connection.QueryFirstOrDefaultAsync<Unit>(UnitSqlQueries.GetByIdUnit, new { Id = user.UnitId });
            worksheet.Cells[1, 2].Value = unit.UnitName;

            string dateText = $"..., Ngày ... tháng ... năm ...";

            int startRow = 6;
            int col = 1;
            int maxTableCols = 1;

            foreach (var d in detailss.Where(d => d.RowType == "table" && !string.IsNullOrEmpty(d.SubTable)))
            {
                try
                {
                    using var doc = JsonDocument.Parse(d.SubTable);
                    if (doc.RootElement.TryGetProperty("data", out var data) &&
                        data.ValueKind == JsonValueKind.Array &&
                        data.GetArrayLength() > 0)
                    {
                        var firstRow = data[0];
                        if (firstRow.ValueKind == JsonValueKind.Object)
                        {
                            int count = firstRow.EnumerateObject().Count();
                            if (count > maxTableCols) maxTableCols = count;
                        }
                    }
                }
                catch { }
            }

            int rowIndex = startRow;
            var tabOrder = new List<ExplanationTemplateMapping>();
            if (details.Count == 0)
            {
                tabOrder = (await connection.QueryAsync<ExplanationTemplateMapping>(
                ExplanationTemplateDetailsSqlQueries.GetAllTabExplanationTemplateDetails, new { IdExplanationTemplate = templateDefaul.Id }
            )).OrderBy(x => x.Index).ToList();
            }
            else
            {
                tabOrder = (await connection.QueryAsync<ExplanationTemplateMapping>(
                ExplanationTemplateMappingSqlQueries.GetAllTabExplanationTemplateMapping, new { IdReport = id }
            )).OrderBy(x => x.Index).ToList();
            }


            foreach (var tab in tabOrder)
            {
                var typeDetails = new List<ExplanationTemplateMapping>();
                if (details.Count == 0)
                {
                    typeDetails = (await connection.QueryAsync<ExplanationTemplateMapping>(
                        ExplanationTemplateDetailsSqlQueries.QueryExplanationTemplateParentAndChillExport, new { TabId = tab.Id }
                    )).ToList();
                }
                else
                {
                    typeDetails = (await connection.QueryAsync<ExplanationTemplateMapping>(
                    ExplanationTemplateMappingSqlQueries.QueryExplanationTemplateParentAndChillExport, new { TabId = tab.Id }
                )).ToList();
                }


                if (typeDetails.Count == 0) continue;


                var rangeName = worksheet.Cells[rowIndex, 1, rowIndex, 1 + maxTableCols - 2];
                rangeName.Merge = true;
                rangeName.Value = tab.Name;
                rangeName.Style.Font.Bold = true;
                rangeName.Style.HorizontalAlignment = OfficeOpenXml.Style.ExcelHorizontalAlignment.Left;
                rangeName.Style.VerticalAlignment = OfficeOpenXml.Style.ExcelVerticalAlignment.Top;

                rowIndex++;

                foreach (var detail in typeDetails)
                {
                    if (detail.RowType == "table" && !string.IsNullOrEmpty(detail.SubTable))
                    {
                        using var doc = JsonDocument.Parse(detail.SubTable);
                        var root = doc.RootElement;

                        var schema = root.GetProperty("schema");
                        var columns = schema.GetProperty("columns").EnumerateArray().ToList();
                        var data = root.GetProperty("data").EnumerateArray().ToList();

                        int tableStartRow = rowIndex;
                        int headerRow1 = rowIndex;
                        int headerRow2 = rowIndex + 1;
                        int currentCol = col;

                        // lấy tiều đề bảng
                        foreach (var colDef in columns)
                        {
                            string title = colDef.GetProperty("title").GetString();
                            if (colDef.TryGetProperty("children", out var children))
                            {
                                int childCount = children.GetArrayLength();
                                worksheet.Cells[headerRow1, currentCol, headerRow1, currentCol + childCount - 1].Merge = true;
                                worksheet.Cells[headerRow1, currentCol].Value = title;
                                worksheet.Cells[headerRow1, currentCol, headerRow1, currentCol + childCount - 1].Style.HorizontalAlignment = ExcelHorizontalAlignment.Center;
                                worksheet.Cells[headerRow1, currentCol, headerRow1, currentCol + childCount - 1].Style.Font.Bold = true;

                                foreach (var child in children.EnumerateArray())
                                {
                                    string childTitle = child.GetProperty("title").GetString();
                                    worksheet.Cells[headerRow2, currentCol].Value = childTitle;
                                    worksheet.Cells[headerRow2, currentCol].Style.HorizontalAlignment = ExcelHorizontalAlignment.Center;
                                    worksheet.Cells[headerRow2, currentCol].Style.Font.Bold = true;
                                    currentCol++;
                                }
                            }
                            else
                            {
                                worksheet.Cells[headerRow1, currentCol, headerRow2, currentCol].Merge = true;
                                worksheet.Cells[headerRow1, currentCol].Value = title;
                                worksheet.Cells[headerRow1, currentCol].Style.HorizontalAlignment = ExcelHorizontalAlignment.Center;
                                worksheet.Cells[headerRow1, currentCol].Style.VerticalAlignment = ExcelVerticalAlignment.Center;
                                worksheet.Cells[headerRow1, currentCol].Style.Font.Bold = true;
                                currentCol++;
                            }
                        }

                        // Render rows
                        rowIndex = headerRow2 + 1;
                        foreach (var row in data)
                        {
                            currentCol = col;
                            foreach (var colDef in columns)
                            {
                                if (colDef.TryGetProperty("children", out var children))
                                {
                                    foreach (var child in children.EnumerateArray())
                                    {
                                        string key = child.GetProperty("key").GetString();
                                        worksheet.Cells[rowIndex, currentCol].Value = row.TryGetProperty(key, out var val) ? val.ToString() : "";
                                        currentCol++;
                                    }
                                }
                                else
                                {
                                    string key = colDef.GetProperty("key").GetString();
                                    worksheet.Cells[rowIndex, currentCol].Value = row.TryGetProperty(key, out var val) ? val.ToString() : "";
                                    currentCol++;
                                }
                            }
                            rowIndex++;
                        }

                        // đóng khung
                        int lastRow = rowIndex - 1;
                        for (int r = tableStartRow; r <= lastRow; r++)
                        {
                            for (int c = col; c < currentCol; c++)
                            {
                                var cell = worksheet.Cells[r, c];
                                cell.Style.Border.Top.Style = ExcelBorderStyle.Thin;
                                cell.Style.Border.Bottom.Style = ExcelBorderStyle.Thin;
                                cell.Style.Border.Left.Style = ExcelBorderStyle.Thin;
                                cell.Style.Border.Right.Style = ExcelBorderStyle.Thin;
                            }
                        }


                        for (int c = col; c < currentCol; c++)
                        {
                            worksheet.Column(c).Width = Math.Min(50, 18);
                            worksheet.Column(c).Style.WrapText = true;
                        }

                        rowIndex++;
                    }
                    else
                    {
                        string s1 = detail.Name.Trim();
                        string s2 = detail.Description.Trim();

                        var range = worksheet.Cells[rowIndex, col, rowIndex, col + maxTableCols - 2];
                        range.Merge = true;
                        range.Value = s1 + " " + s2 ?? "";

                        range.Style.WrapText = true;

                        range.Style.VerticalAlignment = OfficeOpenXml.Style.ExcelVerticalAlignment.Top;
                        range.Style.HorizontalAlignment = OfficeOpenXml.Style.ExcelHorizontalAlignment.Left;
                        if (detail.IsBold)
                        {
                            range.Style.Font.Bold = true;
                        }
                        rowIndex++;
                    }
                }
            }

            // Footer ký tên
            rowIndex += 2;
            worksheet.Cells[rowIndex + 1, col + 1].Value = "Kế toán";
            worksheet.Cells[rowIndex + 1, col + 1].Style.Font.Bold = true;
            worksheet.Cells[rowIndex + 1, col + 1].Style.HorizontalAlignment = ExcelHorizontalAlignment.Center;
            worksheet.Cells[rowIndex + 1, col + 1].Style.VerticalAlignment = ExcelVerticalAlignment.Center;
            worksheet.Cells[rowIndex + 2, col + 1].Value = "(Ký, họ tên)";
            worksheet.Cells[rowIndex + 2, col + 1].Style.HorizontalAlignment = ExcelHorizontalAlignment.Center;
            worksheet.Cells[rowIndex + 2, col + 1].Style.VerticalAlignment = ExcelVerticalAlignment.Center;

            worksheet.Cells[rowIndex, col + 5].Value = dateText;
            worksheet.Cells[rowIndex + 1, col + 5].Value = "Tổng Giám đốc";
            worksheet.Cells[rowIndex + 2, col + 5].Value = "(Ký, họ tên)";

            var ranges = worksheet.Cells[rowIndex, col + 5, rowIndex, col + 7];
            ranges.Merge = true;
            ranges.Style.HorizontalAlignment = ExcelHorizontalAlignment.Center;
            ranges.Style.VerticalAlignment = ExcelVerticalAlignment.Center;

            var range1 = worksheet.Cells[rowIndex + 1, col + 5, rowIndex + 1, col + 7];
            range1.Merge = true;
            range1.Style.Font.Bold = true;
            range1.Style.HorizontalAlignment = ExcelHorizontalAlignment.Center;
            range1.Style.VerticalAlignment = ExcelVerticalAlignment.Center;

            var range2 = worksheet.Cells[rowIndex + 2, col + 5, rowIndex + 2, col + 7];
            range2.Merge = true;
            range2.Style.HorizontalAlignment = ExcelHorizontalAlignment.Center;
            range2.Style.VerticalAlignment = ExcelVerticalAlignment.Center;

            return package.GetAsByteArray();
        }

        public Task<TemplateApi<ExplanationDTO>> GetAllAvailable(int pageNumber, int pageSize)
        {
            throw new NotImplementedException();
        }




        public Task<TemplateApi<ExplanationDTO>> RemoveListAsync(List<Guid> ids, Guid idUserCurrent, string fullName)
        {
            throw new NotImplementedException();
        }

        public Task<TemplateApi<ExplanationDTO>> UpdateAsync(ExplanationDTO model, Guid idUserCurrent, string fullName)
        {
            throw new NotImplementedException();
        }

        #endregion
    }
}
