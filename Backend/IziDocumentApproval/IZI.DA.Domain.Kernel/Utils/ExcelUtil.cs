using ClosedXML.Excel;

namespace IZI.DA.Domain.Kernel.Utils;

public class ExcelUtil
{
    //private const string OUTPUT_PATH = "C:\\inetpub\\ExcelExport\\";
    /// <summary>
    /// Excel utility support export to Excel file with existing template
    /// </summary>
    /// <param name="templatePath">The path of template</param>
    /// <param name="fileName">The name of export file</param>
    /// <param name="data">The data with {key-value} format</param>
    /// <returns>The path of exported file</returns>
    //public static string ExportToExcel(string templatePath, string fileName, Dictionary<string, dynamic> data)
    //{
    //    var exportFileName = fileName + "_" + DateTime.Now.ToString("yyyyMMddHHmmss") + ".xlsx";

    //    // Đường dẫn lưu file
    //    var exportDirectory = "C:\\IziDocumentApproval\\ExportFiles";

    //    // Đảm bảo thư mục tồn tại, nếu không thì tạo mới
    //    if (!Directory.Exists(exportDirectory))
    //    {
    //        Directory.CreateDirectory(exportDirectory);
    //    }

    //    using (var workbook = new XLWorkbook(templatePath))
    //    {
    //        var worksheet = workbook.Worksheet(1);

    //        foreach (var key in data.Keys)
    //        {
    //            if (data[key] is IEnumerable<Dictionary<string, object>> tableData)
    //            {
    //                var table = worksheet.Tables.FirstOrDefault(t => t.Name == key);
    //                if (table != null)
    //                {
    //                    FillTableWithData(table, tableData);
    //                }
    //                else
    //                {
    //                    throw new Exception($"Table '{key}' không được tìm thấy trong worksheet.");
    //                }
    //            }
    //            else
    //            {
    //                foreach (var cell in worksheet.CellsUsed())
    //                {
    //                    string cellValue = cell.Value.ToString();
    //                    if (cellValue.Contains($"{{{key}}}"))
    //                    {
    //                        cell.Value = cellValue.Replace($"{{{key}}}", data[key]?.ToString() ?? "");
    //                    }
    //                }
    //            }
    //        }

    //        // Đường dẫn đầy đủ của file xuất
    //        var exportFilePath = Path.Combine(exportDirectory, exportFileName);

    //        // Lưu file vào thư mục đã chỉ định
    //        workbook.SaveAs(exportFilePath);
    //    }

    //    return exportFileName;
    //}

    public static byte[] ExportToExcelBytes(string templatePath, string fileName, Dictionary<string, dynamic> data)
    {
        using (var workbook = new XLWorkbook(templatePath))
        {
            var worksheet = workbook.Worksheet(1);

            foreach (var key in data.Keys)
            {
                if (data[key] is IEnumerable<Dictionary<string, object>> tableData)
                {
                    var table = worksheet.Tables.FirstOrDefault(t => t.Name == key);
                    if (table != null)
                    {
                        FillTableWithData(table, tableData);
                    }
                    else
                    {
                        throw new Exception($"Table '{key}' không được tìm thấy trong worksheet.");
                    }
                }
                else
                {
                    foreach (var cell in worksheet.CellsUsed())
                    {
                        string cellValue = cell.Value.ToString();
                        if (cellValue.Contains($"{{{key}}}"))
                        {
                            cell.Value = cellValue.Replace($"{{{key}}}", data[key]?.ToString() ?? "");
                        }
                    }
                }
            }

            using (var ms = new MemoryStream())
            {
                workbook.SaveAs(ms);
                return ms.ToArray();
            }
        }
    }

    public static byte[] ExportToExcelBytesWithMultipleSheets(string templatePath, Dictionary<string, Dictionary<string, dynamic>> sheetsData, string? activeSheetName = null)
    {
        using (var workbook = new XLWorkbook(templatePath))
        {
            foreach (var sheetEntry in sheetsData)
            {
                var sheetName = sheetEntry.Key;
                var data = sheetEntry.Value;

                var worksheet = workbook.Worksheets.FirstOrDefault(ws => ws.Name == sheetName) ?? workbook.AddWorksheet(sheetName);

                foreach (var key in data.Keys)
                {
                    if (data[key] is IEnumerable<Dictionary<string, object>> tableData)
                    {
                        // Tìm table trong sheet
                        var table = worksheet.Tables.FirstOrDefault(t => t.Name == key);
                        if (table != null)
                        {
                            FillTableWithData(table, tableData);
                        }
                        else
                        {
                            throw new Exception($"Table '{key}' không được tìm thấy trong worksheet '{sheetName}'.");
                        }
                    }
                    else
                    {
                        foreach (var cell in worksheet.CellsUsed())
                        {
                            var cellValue = cell.Value.ToString();
                            if (!string.IsNullOrEmpty(cellValue) && cellValue.Contains($"{{{key}}}"))
                            {
                                cell.Value = cellValue.Replace($"{{{key}}}", data[key]?.ToString() ?? "");
                            }
                        }
                    }
                }
            }

            if (!string.IsNullOrEmpty(activeSheetName))
            {
                foreach (var ws in workbook.Worksheets.Where(e => e.Name != activeSheetName))
                {
                    ws.TabSelected = false;
                }

                var active = workbook.Worksheets.FirstOrDefault(ws => ws.Name == activeSheetName);
                active?.SetTabActive();
            }

            using (var ms = new MemoryStream())
            {
                workbook.SaveAs(ms);
                return ms.ToArray();
            }
        }
    }



    private static void FillTableWithData(IXLTable table, IEnumerable<Dictionary<string, object>> tableData)
    {
        table.DataRange.Clear();

        var currentRow = table.DataRange.FirstRow();

        foreach (var rowData in tableData)
        {
            var newRow = table.DataRange.LastRow().InsertRowsBelow(1).First();

            int currentColumn = 1;

            foreach (var key in rowData.Keys)
            {
                if (currentColumn <= table.DataRange.ColumnCount())
                {
                    var cell = newRow.Cell(currentColumn);
                    var value = rowData[key];

                    if (value == null)
                    {
                        cell.Value = "";
                    }
                    else if (value is int || value is long || value is decimal || value is double)
                    {
                        cell.Value = Convert.ToDecimal(value);
                        cell.Style.NumberFormat.Format = "#,##0.00";
                    }
                    else if (value is DateTime dateValue)
                    {
                        cell.Value = dateValue;
                        cell.Style.DateFormat.Format = "dd/MM/yyyy";
                    }
                    else
                    {
                        cell.Value = value.ToString();
                    }

                    currentColumn++;
                }
            }
        }

        currentRow.Delete();
    }


}

