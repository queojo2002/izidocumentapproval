using IZI.DA.Domain.Core.Entities;
using System.Data;
using System.Dynamic;
using System.Globalization;
using System.Text;
using System.Text.Json;
using System.Text.RegularExpressions;
namespace IZI.DA.Domain.Kernel.Utils;

public class HelperUtilities
{
    public static double BytesToGB(long bytes)
    {
        return Math.Round(bytes / 1024d / 1024d / 1024d, 2);
    }

    public static string GetDocumentTypeFromExtension(string extension)
    {
        if (string.IsNullOrWhiteSpace(extension))
            return "other";

        extension = extension.Trim().ToLower().Replace(".", "");

        var imageExt = new[] { "jpg", "jpeg", "png", "gif", "bmp", "webp", "svg" };
        var documentExt = new[] { "pdf", "doc", "docx", "xls", "xlsx", "ppt", "pptx", "txt", "rtf" };
        var audioExt = new[] { "mp3", "wav", "aac", "ogg", "flac" };
        var videoExt = new[] { "mp4", "avi", "mov", "mkv", "wmv" };
        var archiveExt = new[] { "zip", "rar", "7z", "tar", "gz" };

        if (imageExt.Contains(extension)) return "image";
        if (documentExt.Contains(extension)) return "document";
        if (audioExt.Contains(extension)) return "audio";
        if (videoExt.Contains(extension)) return "video";
        if (archiveExt.Contains(extension)) return "archive";

        return "other";
    }


    public static bool ValidateEmail(string email)
    {
        string pattern = @"^[a-zA-Z0-9_.+-]+@[a-zA-Z0-9-]+\.[a-zA-Z0-9-.]+$";
        return Regex.IsMatch(email, pattern);
    }

    public static bool ValidatePhoneNumber(string phoneNumber)
    {
        string pattern = @"^\+?[1-9]\d{1,14}$";
        return Regex.IsMatch(phoneNumber, pattern);
    }

    public static DateTime UnixTimeStampToDateTime(double unixTimeStamp)
    {
        var dateTime = new DateTime(1970, 1, 1, 0, 0, 0, 0, DateTimeKind.Utc);
        dateTime = dateTime.AddSeconds(unixTimeStamp).ToLocalTime();
        return dateTime;
    }
    public static string NormalizeAppCode(string appCode)
    {
        if (string.IsNullOrWhiteSpace(appCode))
            return string.Empty;

        // Bỏ khoảng trắng đầu cuối
        appCode = appCode.Trim();

        // Chuyển thành chữ thường
        appCode = appCode.ToLowerInvariant();

        // Xóa dấu tiếng Việt
        var normalizedString = appCode.Normalize(NormalizationForm.FormD);
        var stringBuilder = new StringBuilder();

        foreach (var c in normalizedString)
        {
            var unicodeCategory = CharUnicodeInfo.GetUnicodeCategory(c);
            if (unicodeCategory != UnicodeCategory.NonSpacingMark)
            {
                stringBuilder.Append(c);
            }
        }

        var noAccentString = stringBuilder.ToString().Normalize(NormalizationForm.FormC);

        // Xóa toàn bộ khoảng trắng (space, tab, newline)
        var finalString = Regex.Replace(noAccentString, @"\s+", "");

        return finalString;
    }

    public static string RemoveDiacritics(string text)
    {
        if (string.IsNullOrWhiteSpace(text))
            return text;

        // Thay Đ, đ riêng biệt
        text = text.Replace("Đ", "D").Replace("đ", "d");

        string normalizedString = text.Normalize(NormalizationForm.FormD);

        var stringBuilder = new System.Text.StringBuilder();

        foreach (char c in normalizedString)
        {
            var unicodeCategory = CharUnicodeInfo.GetUnicodeCategory(c);
            if (unicodeCategory != UnicodeCategory.NonSpacingMark)
            {
                stringBuilder.Append(c);
            }
        }

        return stringBuilder.ToString().Normalize(NormalizationForm.FormC);
    }


    public static string? ValidateUrl(string? url)
    {
        // Cho phép null hoặc chuỗi rỗng (user không nhập gì)
        if (url == null || url == "")
            return null;

        // Nếu chỉ chứa khoảng trắng → báo lỗi
        if (url.Trim().Length == 0)
            return "Đường dẫn URL không được chỉ chứa khoảng trắng.";

        if (url.Length > 50)
            return "Đường dẫn URL không được vượt quá 50 ký tự.";

        var cleaned = url.Trim().ToUpperInvariant();

        if (!Regex.IsMatch(cleaned, @"^[A-Z0-9_]+$"))
        {
            return "Đường dẫn URL chỉ được chứa chữ in hoa (A–Z), số (0–9) và dấu gạch dưới (_), không được chứa khoảng trắng hoặc ký tự đặc biệt.";
        }

        return null;
    }


    public static string NormalizeUrl(string input)
    {
        var normalized = input.ToUpperInvariant()
                              .Replace(" ", "_")
                              .Replace("-", "_")
                              .Replace(".", "")
                              .Replace("/", "");
        // Giữ lại chỉ A-Z, 0-9, _
        return new string(normalized.Where(c => char.IsLetterOrDigit(c) || c == '_').ToArray());
    }

    public static string GenerateUrlFromName(string name)
    {
        var noDiacritics = RemoveDiacritics(name);

        var normalized = noDiacritics.ToUpperInvariant()
                                     .Replace(" ", "_")
                                     .Replace("-", "_")
                                     .Replace("/", "_")
                                     .Replace("\\", "_")
                                     .Replace(".", "_");

        // Chỉ giữ A–Z, 0–9 và _
        return new string(normalized.Where(c => (c >= 'A' && c <= 'Z') || char.IsDigit(c) || c == '_').ToArray());
    }

    public static string GenerateSqlTableName(string name, string prefix = "TB_")
    {
        var noDiacritics = RemoveDiacritics(name);

        var normalized = noDiacritics.ToUpperInvariant()
                                     .Replace(" ", "_")
                                     .Replace("-", "_")
                                     .Replace("/", "_")
                                     .Replace("\\", "_")
                                     .Replace(".", "_");

        var cleaned = new string(normalized.Where(c => (c >= 'A' && c <= 'Z') || char.IsDigit(c) || c == '_').ToArray());

        while (cleaned.Contains("__"))
        {
            cleaned = cleaned.Replace("__", "_");
        }

        cleaned = cleaned.Trim('_');

        var timestamp = DateTimeOffset.Now.ToUnixTimeSeconds().ToString();

        return $"{prefix}{cleaned}_{timestamp}";
    }

    public static string GenerateSqlColumnName(string name)
    {
        var noDiacritics = RemoveDiacritics(name);

        var normalized = noDiacritics.ToUpperInvariant()
                                     .Replace(" ", "_")
                                     .Replace("-", "_")
                                     .Replace("/", "_")
                                     .Replace("\\", "_")
                                     .Replace(".", "_");

        // Giữ lại ký tự hợp lệ: A–Z, 0–9, _
        var cleaned = new string(normalized.Where(c => (c >= 'A' && c <= 'Z') || char.IsDigit(c) || c == '_').ToArray());

        // Xóa dấu _ dư thừa (liên tiếp hoặc ở đầu/cuối)
        while (cleaned.Contains("__"))
        {
            cleaned = cleaned.Replace("__", "_");
        }

        cleaned = cleaned.Trim('_');

        var timestamp = DateTimeOffset.Now.ToUnixTimeSeconds().ToString();

        return $"COLUMN_{cleaned}_{timestamp}";
    }


    public static bool IsValidString(string input)
    {
        if (string.IsNullOrWhiteSpace(input))
            return false;

        // Chỉ cho phép chữ cái (mọi ngôn ngữ), số và khoảng trắng
        return Regex.IsMatch(input, @"^[\p{L}0-9 ]+$");
    }

    public static List<ExpandoObject> ConvertDictListToExpando(List<Dictionary<string, object>> dictList)
    {
        var expandoList = new List<ExpandoObject>();

        foreach (var dict in dictList)
        {
            IDictionary<string, object> expando = new ExpandoObject();
            foreach (var kvp in dict)
            {
                expando[kvp.Key] = kvp.Value;
            }

            expandoList.Add((ExpandoObject)expando);
        }

        return expandoList;
    }

    public static List<dynamic> ConvertDictListToDynamic(List<Dictionary<string, object>> dictList)
    {
        var dynamicList = new List<dynamic>();

        foreach (var dict in dictList)
        {
            IDictionary<string, object> expando = new ExpandoObject();
            foreach (var kvp in dict)
            {
                expando[kvp.Key] = kvp.Value;
            }

            dynamicList.Add((ExpandoObject)expando);
        }

        return dynamicList;
    }


    public static (bool IsValid, List<string> Columns) ParseFormula(string formula)
    {
        try
        {
            // 1. Tìm tất cả [COLUMN_x] → danh sách column
            var matches = Regex.Matches(formula, @"\[(.*?)\]");
            var columns = matches
                .Cast<Match>()
                .Select(m => m.Groups[1].Value)
                .Distinct()
                .ToList();

            // 2. Thay [COLUMN_x] → số giả định (ví dụ 1)
            var testFormula = formula;
            foreach (var col in columns)
            {
                testFormula = testFormula.Replace($"[{col}]", "1");
            }

            // 3. Kiểm tra syntax bằng DataTable.Compute
            var dt = new DataTable();
            var result = dt.Compute(testFormula, null); // Nếu lỗi sẽ throw

            return (true, columns);
        }
        catch
        {
            return (false, new List<string>());
        }
    }



    public static decimal EvaluateFormulaWithDataTable(string formula, Dictionary<string, decimal> data)
    {
        // 1. Tìm tất cả các biến [COLUMN_x]
        var matches = Regex.Matches(formula, @"\[(.*?)\]");
        var columnKeys = matches
            .Cast<Match>()
            .Select(m => m.Groups[1].Value)
            .Distinct()
            .ToList();

        // 2. Thay [COLUMN_x] thành giá trị thực
        foreach (var key in columnKeys)
        {
            if (!data.TryGetValue(key, out var value))
            {
                throw new Exception($"Thiếu dữ liệu cho cột '{key}'");
            }

            // Dùng ToString(CultureInfo.InvariantCulture) để tránh lỗi dấu chấm phẩy
            formula = formula.Replace($"[{key}]", value.ToString(CultureInfo.InvariantCulture));
        }

        // 3. Tính toán bằng DataTable
        var dt = new DataTable();
        var result = dt.Compute(formula, null);

        return Convert.ToDecimal(result);
    }

    public static object ConvertJsonElementToObject(object value)
    {
        if (value is JsonElement jsonElement)
        {
            switch (jsonElement.ValueKind)
            {
                case JsonValueKind.String:
                    var str = jsonElement.GetString();
                    return string.IsNullOrEmpty(str) ? null! : str;

                case JsonValueKind.Number:
                    if (jsonElement.TryGetInt32(out int i)) return i;
                    if (jsonElement.TryGetInt64(out long l)) return l;
                    if (jsonElement.TryGetDecimal(out decimal d)) return d;
                    return jsonElement.GetDouble();

                case JsonValueKind.True:
                case JsonValueKind.False:
                    return jsonElement.GetBoolean();

                case JsonValueKind.Null:
                    return null!;

                case JsonValueKind.Array:
                    var list = new List<object?>();
                    foreach (var item in jsonElement.EnumerateArray())
                    {
                        list.Add(ConvertJsonElementToObject(item));
                    }
                    return list;

                case JsonValueKind.Object:
                    var dict = new Dictionary<string, object?>();
                    foreach (var prop in jsonElement.EnumerateObject())
                    {
                        dict[prop.Name] = ConvertJsonElementToObject(prop.Value);
                    }
                    return dict;
                default:
                    return null!;
            }
        }

        return value == null! ? null! : value;
    }




    public static string GenerateInsertQuery<T>(string tableName)
    {
        var type = typeof(T);
        var properties = type.GetProperties()
                             .Where(p => p.CanRead)
                             .ToList();

        var columnNames = string.Join(",\n    ", properties.Select(p => $"[{p.Name}]"));
        var paramNames = string.Join(", ", properties.Select(p => $"@{p.Name}"));

        string query = $@"INSERT INTO [dbo].[{tableName}]
    (
        {columnNames}
    )
    VALUES
        ({paramNames});";

        return query;
    }

    public static string FormatCurrencyVND(decimal? amount)
    {
        if (amount == null) return string.Empty;

        // "C0" = Currency, 0 chữ số thập phân
        return amount.Value.ToString("C0", new CultureInfo("vi-VN"));
    }


    public static decimal CalculateGroupAccountBalance(IEnumerable<FinancialAccount> allFinanceAccounts, IEnumerable<GeneralJournalDetail> allGeneralJournalDetails, string financeGroupAccountNo, string contraGroupAccountNo)
    {
        // Parse chuỗi CSV "111,112" thành mảng ["111","112"]
        var finPrefixes = ParsePrefixes(financeGroupAccountNo);
        var conPrefixes = ParsePrefixes(contraGroupAccountNo);

        var hasFin = finPrefixes.Length > 0;
        var hasCon = conPrefixes.Length > 0;
        if (!hasFin && !hasCon) return 0m;

        HashSet<Guid>? finIds = null, conIds = null;

        if (hasFin)
        {
            finIds = allFinanceAccounts
                .Where(a => a?.AccountNo != null && StartsWithAny(a.AccountNo, finPrefixes))
                .Select(a => a.Id)
                .ToHashSet();
        }

        if (hasCon)
        {
            conIds = allFinanceAccounts
                .Where(a => a?.AccountNo != null && StartsWithAny(a.AccountNo, conPrefixes))
                .Select(a => a.Id)
                .ToHashSet();
        }

        var filtered = allGeneralJournalDetails.Where(d =>
            (!hasFin || (d.DebitAccountId.HasValue && finIds!.Contains(d.DebitAccountId.Value))) &&
            (!hasCon || (d.CreditAccountId.HasValue && conIds!.Contains(d.CreditAccountId.Value)))
        );

        return filtered.Sum(x => x.Amount);
    }

    // Nợ phát sinh dư (NPSDU)
    public static decimal CalculateGroupAccountBalance_DebitSurplus(IEnumerable<FinancialAccount> allFinanceAccounts, IEnumerable<GeneralJournalDetail> allGeneralJournalDetails, string financeGroupAccountNo, string contraGroupAccountNo)
    {
        var finPrefixes = ParsePrefixes(financeGroupAccountNo);
        var conPrefixes = ParsePrefixes(contraGroupAccountNo);
        var hasFin = finPrefixes.Length > 0 && financeGroupAccountNo != "?";
        var hasCon = conPrefixes.Length > 0 && contraGroupAccountNo != "?";
        if (!hasFin && !hasCon) return 0m;

        HashSet<Guid>? finIds = null, conIds = null;

        if (hasFin)
            finIds = allFinanceAccounts
                .Where(a => a?.AccountNo != null && StartsWithAny(a.AccountNo, finPrefixes))
                .Select(a => a.Id).ToHashSet();

        if (hasCon)
            conIds = allFinanceAccounts
                .Where(a => a?.AccountNo != null && StartsWithAny(a.AccountNo, conPrefixes))
                .Select(a => a.Id).ToHashSet();

        // Tổng phát sinh Nợ (Finance ở Debit)
        var debitSum = allGeneralJournalDetails
            .Where(d =>
                (!hasFin || (d.DebitAccountId.HasValue && finIds!.Contains(d.DebitAccountId.Value))) &&
                (!hasCon || (d.CreditAccountId.HasValue && conIds!.Contains(d.CreditAccountId.Value))))
            .Sum(d => d.Amount);

        // Tổng phát sinh Có (Finance ở Credit)
        var creditSum = allGeneralJournalDetails
            .Where(d =>
                (!hasFin || (d.CreditAccountId.HasValue && finIds!.Contains(d.CreditAccountId.Value))) &&
                (!hasCon || (d.DebitAccountId.HasValue && conIds!.Contains(d.DebitAccountId.Value))))
            .Sum(d => d.Amount);

        // Nợ phát sinh dư = max(Nợ – Có, 0)
        var net = debitSum - creditSum;
        return net > 0 ? net : 0m;
    }


    // Có phát sinh dư (CPSDU)
    public static decimal CalculateGroupAccountBalance_CreditSurplus(IEnumerable<FinancialAccount> allFinanceAccounts, IEnumerable<GeneralJournalDetail> allGeneralJournalDetails, string financeGroupAccountNo, string contraGroupAccountNo)
    {
        var finPrefixes = ParsePrefixes(financeGroupAccountNo);
        var conPrefixes = ParsePrefixes(contraGroupAccountNo);
        var hasFin = finPrefixes.Length > 0 && financeGroupAccountNo != "?";
        var hasCon = conPrefixes.Length > 0 && contraGroupAccountNo != "?";
        if (!hasFin && !hasCon) return 0m;

        HashSet<Guid>? finIds = null, conIds = null;

        if (hasFin)
            finIds = allFinanceAccounts
                .Where(a => a?.AccountNo != null && StartsWithAny(a.AccountNo, finPrefixes))
                .Select(a => a.Id).ToHashSet();

        if (hasCon)
            conIds = allFinanceAccounts
                .Where(a => a?.AccountNo != null && StartsWithAny(a.AccountNo, conPrefixes))
                .Select(a => a.Id).ToHashSet();

        // Tổng phát sinh Có (Finance ở Credit)
        var creditSum = allGeneralJournalDetails
            .Where(d =>
                (!hasFin || (d.CreditAccountId.HasValue && finIds!.Contains(d.CreditAccountId.Value))) &&
                (!hasCon || (d.DebitAccountId.HasValue && conIds!.Contains(d.DebitAccountId.Value))))
            .Sum(d => d.Amount);

        // Tổng phát sinh Nợ (Finance ở Debit)
        var debitSum = allGeneralJournalDetails
            .Where(d =>
                (!hasFin || (d.DebitAccountId.HasValue && finIds!.Contains(d.DebitAccountId.Value))) &&
                (!hasCon || (d.CreditAccountId.HasValue && conIds!.Contains(d.CreditAccountId.Value))))
            .Sum(d => d.Amount);

        // Có phát sinh dư = max(Có – Nợ, 0)
        var net = creditSum - debitSum;
        return net > 0 ? net : 0m;
    }




    private static string[] ParsePrefixes(string? csv)
    {
        if (string.IsNullOrWhiteSpace(csv)) return Array.Empty<string>();
        return csv.Split(',')
                  .Select(x => x.Trim())
                  .Where(x => !string.IsNullOrEmpty(x))
                  .ToArray();
    }

    private static bool StartsWithAny(string accountNo, string[] prefixes)
    {
        foreach (var p in prefixes)
            if (accountNo.StartsWith(p, StringComparison.Ordinal))
                return true;
        return false;
    }

}

