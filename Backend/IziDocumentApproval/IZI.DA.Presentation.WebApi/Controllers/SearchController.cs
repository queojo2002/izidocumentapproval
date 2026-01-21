using Dapper;
using IZI.DA.Application.Dto.DTOs;
using IZI.DA.Application.Implement.Services;
using IZI.DA.Application.Interface;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Data.SqlClient;
using System.Data;


namespace IZI.DA.Presentation.WebApi.Controllers;

[ApiController]
[Route("api/v1/search")]
public class SearchController : Controller
{
    #region ===[ Private Members ]=============================================================


    private readonly IUnitOfWork _unitOfWork;
    private readonly ILogger<RoleController> _logger;
    private readonly string _indexPath = "lucene-index";
    private readonly SearchIndexService _searchIndexService;
    private readonly IConfiguration _configuration;


    #endregion

    #region ===[ Constructor ]=================================================================

    public SearchController(IUnitOfWork unitOfWork, ILogger<RoleController> logger, SearchIndexService searchIndexService, IConfiguration configuration)
    {
        _unitOfWork = unitOfWork;
        _logger = logger;
        _searchIndexService = searchIndexService;
        _configuration = configuration;
    }

    #endregion

    #region ===[ RoleController ]=================================================================

    [HttpPost("rebuild-index")]
    public async Task<IActionResult> RebuildIndex()
    {
        using IDbConnection connection = new SqlConnection(_configuration.GetConnectionString("DBConnection"));

        connection.Open();
        var idUserCurrent = (Guid)Request.HttpContext.Items["UserId"]!;
        var nameUserCurrent = (string)Request.HttpContext.Items["UserName"]!;
        var list = new List<SearchIndexItemDTO>();

        // ======== Tài liệu mẫu ========
        var documentTemplateData = await _unitOfWork.DocumentTemplateData.GetAllAsync(0, 0);
        list.AddRange(documentTemplateData.ListPayload.Select(u => new SearchIndexItemDTO
        {
            Id = u.Id,
            Module = "Tài liệu mẫu",
            Title = u.Name ?? "",
            Contents = u.Description,
            Extra = "",
            Path = $"/admin/QUAN_LY_TAI_LIEU_MAU"
        }));

        // ======== công việc ========
        var taskManagement = await _unitOfWork.TaskManagement.GetAllAsync(0, 0, idUserCurrent);
        list.AddRange(taskManagement.ListPayload.Select(u => new SearchIndexItemDTO
        {
            Id = u.Id,
            Module = "Công việc",
            Title = u.Name ?? "",
            Contents = u.Content,
            Extra = "",
            Path = $"/admin/QUAN_LY_CONG_VIEC_HE_THONG"
        }));

        #region ===[ Quản lý văn bản ]=============================================================

        // ======== Văn bản đến ========
        var incoming = await _unitOfWork.DocumentsIncomingText.GetAllAsync(0, 0);
        foreach (var doc in incoming.ListPayload)
        {
            list.Add(new SearchIndexItemDTO
            {
                Id = doc.Id,
                Module = "Văn bản đến",
                Title = doc.Name ?? "",
                Contents = doc.Description ?? "",
                Extra = doc.ReferenceNumber ?? "",
                Path = $"/admin/QUAN_LY_VAN_BAN_DEN"
            });
        }

        // ======== Văn bản đi ========
        var outgoing = await _unitOfWork.DocumentsOutgoingText.GetAllAsync(0, 0);
        foreach (var doc in outgoing.ListPayload)
        {
            list.Add(new SearchIndexItemDTO
            {
                Id = doc.Id,
                Module = "Văn bản đi",
                Title = doc.Name ?? "",
                Contents = doc.Description ?? "",
                Extra = doc.ReferenceNumber ?? "",
                Path = $"/admin/QUAN_LY_VAN_BAN_DI"
            });
        }

        // ======== Văn nội bộ ========
        var documentsInternalText = await _unitOfWork.DocumentsInternalText.GetAllAsync(0, 0);
        foreach (var doc in documentsInternalText.ListPayload)
        {
            list.Add(new SearchIndexItemDTO
            {
                Id = doc.Id,
                Module = "Văn nội bộ",
                Title = doc.Name ?? "",
                Contents = doc.Description ?? "",
                Extra = doc.ReferenceNumber ?? "",
                Path = $"/admin/QUAN_LY_VAN_BAN_NOI_BO"
            });
        }

        #endregion

        #region ===[ Quản trị văn bản ]=============================================================

        // ======== Loại văn bản ========
        var DocumentType = await _unitOfWork.DocumentType.GetAllAsync(0, 0);
        foreach (var doc in DocumentType.ListPayload)
        {
            list.Add(new SearchIndexItemDTO
            {
                Id = doc.Id,
                Module = "Loại văn bản",
                Title = doc.Name ?? "",
                Contents = doc.Description ?? "",
                Extra = "",
                Path = $"/admin/QUAN_TRI_LOAI_VAN_BAN"
            });
        }

        // ======== Mức độ mật ========
        var confidentialLevel = await _unitOfWork.ConfidentialLevel.GetAllAsync(0, 0);
        foreach (var doc in confidentialLevel.ListPayload)
        {
            list.Add(new SearchIndexItemDTO
            {
                Id = doc.Id,
                Module = "Mức độ mật",
                Title = doc.Name ?? "",
                Contents = doc.Description ?? "",
                Extra = "",
                Path = $"/admin/QUAN_TRI_MUC_DO_MAT"
            });
        }

        // ======== Mức độ khẩn ========
        var urgencyLevel = await _unitOfWork.UrgencyLevel.GetAllAsync(0, 0);
        foreach (var doc in urgencyLevel.ListPayload)
        {
            list.Add(new SearchIndexItemDTO
            {
                Id = doc.Id,
                Module = "Mức độ khẩn",
                Title = doc.Name ?? "",
                Contents = doc.Description ?? "",
                Extra = "",
                Path = $"/admin/QUAN_TRI_MUC_DO_KHAN"
            });
        }

        // ======== Đối tác ========
        var partner = await _unitOfWork.Partner.GetAllAsync(0, 0);
        foreach (var doc in partner.ListPayload)
        {
            list.Add(new SearchIndexItemDTO
            {
                Id = doc.Id,
                Module = "Mức độ khẩn",
                Title = doc.Name ?? "",
                Contents = doc.Email ?? "",
                Extra = "",
                Path = $"/admin/QUAN_TRI_DOI_TAC"
            });
        }

        #endregion

        #region ===[ Quản lý hệ thống ]=============================================================

        // ======== Người dùng ========
        var users = await _unitOfWork.User.GetAllAsync(0, 0);
        list.AddRange(users.ListPayload.Select(u => new SearchIndexItemDTO
        {
            Id = u.Id,
            Module = "Người dùng",
            Title = u.FullName ?? "",
            Contents = $"{u.Email} {u.Phone}",
            Extra = "",
            Path = $"/admin/MENU_NGUOI_DUNG"
        }));

        // ======== Đơn vị ========
        var units = await _unitOfWork.Unit.GetAllAsync(0, 0);
        list.AddRange(units.ListPayload.Select(u => new SearchIndexItemDTO
        {
            Id = u.Id,
            Module = "Đơn vị",
            Title = u.UnitName ?? "",
            Contents = u.UnitCode ?? "",
            Extra = "",
            Path = $"/admin/MENU_DON_VI_PHONG_BAN"
        }));

        // ======== Quyền người dùng ========
        var role = await _unitOfWork.Role.GetAllAsync(0, 0);
        list.AddRange(role.ListPayload.Select(u => new SearchIndexItemDTO
        {
            Id = u.Id,
            Module = "Quyền người dùng",
            Title = u.RoleName ?? "",
            Contents = u.RoleCode ?? "",
            Extra = "",
            Path = $"/admin/MENU_QUYEN_NGUOI_DUNG"
        }));

        // ======== Loại người dùng ========
        var userType = await _unitOfWork.UserType.GetAllAsync(0, 0);
        list.AddRange(userType.ListPayload.Select(u => new SearchIndexItemDTO
        {
            Id = u.Id,
            Module = "Loại người dùng",
            Title = u.TypeName ?? "",
            Contents = u.TypeCode ?? "",
            Extra = "",
            Path = $"/admin/MENU_LOAI_NGUOI_DUNG"
        }));

        // ======== Trạng thái ========
        var Status = await _unitOfWork.Status.GetAllAsync(0, 0);
        list.AddRange(Status.ListPayload.Select(u => new SearchIndexItemDTO
        {
            Id = u.Id,
            Module = "Trạng thái",
            Title = u.Name ?? "",
            Contents = u.Code ?? "",
            Extra = "",
            Path = $"/admin/QUAN_LY_TRANG_THAI"
        }));

        // ======== Thoong tin dùng thử ========
        var TrialRegistration = await _unitOfWork.TrialRegistration.GetAllAsync(0, 0);
        list.AddRange(TrialRegistration.ListPayload.Select(u => new SearchIndexItemDTO
        {
            Id = u.Id,
            Module = "Thông tin dùng thử",
            Title = u.TenantName ?? "",
            Contents = u.LastName ?? "",
            Extra = "",
            Path = $"/admin/DANH_SACH_DUNG_THU"
        }));

        // ======== HỒ SƠ ========
        var Profile = await _unitOfWork.Profile.GetAllAsync(0, 0);
        list.AddRange(Profile.ListPayload.Select(u => new SearchIndexItemDTO
        {
            Id = u.Id,
            Module = "Hồ sơ",
            Title = u.Name ?? "",
            Contents = u.Description ?? "",
            Extra = "",
            Path = $"/admin/QUAN_LY_HO_SO"
        }));

        // ======== Coont ty ========
        var CompanyInfo = await _unitOfWork.CompanyInfo.GetAllAsync(0, 0);
        list.AddRange(CompanyInfo.ListPayload.Select(u => new SearchIndexItemDTO
        {
            Id = u.Id,
            Module = "Công ty",
            Title = u.CompanyName ?? "",
            Contents = u.CeoName ?? "",
            Extra = "",
            Path = $"/admin/QUAN_LY_CONG_TY"
        }));

        // ======== TÀI KHOẢN KẾ TOÁN ========
        var FinancialAccount = await _unitOfWork.FinancialAccount.GetAllAsync(0, 0);
        list.AddRange(FinancialAccount.ListPayload.Select(u => new SearchIndexItemDTO
        {
            Id = u.Id,
            Module = "Tài khoản kế toán",
            Title = u.AccountName ?? "",
            Contents = u.AccountNo ?? "",
            Extra = "",
            Path = $"/admin/QUAN_LY_TAI_KHOAN_KE_TOAN"
        }));

        // ======== KH ========
        var KHMasterData = await _unitOfWork.KHMasterData.GetAllAsync(0, 0);
        list.AddRange(KHMasterData.ListPayload.Select(u => new SearchIndexItemDTO
        {
            Id = u.Id,
            Module = "KH",
            Title = u.Name ?? "",
            Contents = u.Name ?? "",
            Extra = "",
            Path = $"/admin/QUAN_LY_KH"
        }));

        // ======== PL ========
        var PLMasterData = await _unitOfWork.PLMasterData.GetAllAsync(0, 0);
        list.AddRange(PLMasterData.ListPayload.Select(u => new SearchIndexItemDTO
        {
            Id = u.Id,
            Module = "PL",
            Title = u.PlName ?? "",
            Contents = u.PlCode ?? "",
            Extra = "",
            Path = $"/admin/QUAN_LY_PL"
        }));

        // ======== Công thức ========
        var Formula = await _unitOfWork.Formula.GetAllAsync(0, 0);
        list.AddRange(Formula.ListPayload.Select(u => new SearchIndexItemDTO
        {
            Id = u.Id,
            Module = "Công thức",
            Title = u.Name ?? "",
            Contents = u.Name ?? "",
            Extra = "",
            Path = $"/admin/QUAN_LY_CONG_THUC"
        }));

        // ======== Đối tượng ========
        var ObjectMaster = await _unitOfWork.ObjectMaster.GetAllAsync(0, 0);
        list.AddRange(ObjectMaster.ListPayload.Select(u => new SearchIndexItemDTO
        {
            Id = u.Id,
            Module = "Đối tượng",
            Title = u.Name ?? "",
            Contents = u.Name ?? "",
            Extra = "",
            Path = $"/admin/QUAN_LY_CONG_THUC"
        }));

        // ======== Phân loại ========
        var GeneralJournalType = await _unitOfWork.GeneralJournalType.GetAllAsync(0, 0);
        list.AddRange(GeneralJournalType.ListPayload.Select(u => new SearchIndexItemDTO
        {
            Id = u.Id,
            Module = "Phân loại",
            Title = u.Name ?? "",
            Contents = u.Name ?? "",
            Extra = "",
            Path = $"/admin/QUAN_LY_PHAN_LOAI"
        }));

        // ======== Thuế VAT ========
        var VatRate = await _unitOfWork.VatRate.GetAllAsync(0, 0);
        list.AddRange(VatRate.ListPayload.Select(u => new SearchIndexItemDTO
        {
            Id = u.Id,
            Module = "Thuế VAT",
            Title = u.Code ?? "",
            Contents = u.Description ?? "",
            Extra = "",
            Path = $"/admin/QUAN_LY_THUE_VAT"
        }));

        // ======== Kỳ kế toán ========
        var TermLock = await _unitOfWork.TermLock.GetAllAsync(0, 0);
        list.AddRange(TermLock.ListPayload.Select(u => new SearchIndexItemDTO
        {
            Id = u.Id,
            Module = "Kỳ kế toán",
            Title = u.Name ?? "",
            Contents = u.Name ?? "",
            Extra = "",
            Path = $"/admin/QUAN_LY_KY_KE_TOAN"
        }));

        // ======== Đơn vị tính ========
        var UnitOfMeasure = await _unitOfWork.UnitOfMeasure.GetAllAsync(0, 0);
        list.AddRange(UnitOfMeasure.ListPayload.Select(u => new SearchIndexItemDTO
        {
            Id = u.Id,
            Module = "Đơn vị tính",
            Title = u.Name ?? "",
            Contents = u.Name ?? "",
            Extra = "",
            Path = $"/admin/QUAN_LY_DON_VI_TINH"
        }));

        #endregion

        #region ===[ Quản lý ứng dụng ]=============================================================

        // ======== Danh mục ========
        var category = await _unitOfWork.Category.GetAllAsync(0, 0);
        list.AddRange(category.ListPayload.Select(u => new SearchIndexItemDTO
        {
            Id = u.Id,
            Module = "Danh mục",
            Title = u.CategoryName ?? "",
            Contents = u.Description,
            Extra = "",
            Path = $"/admin/QUAN_LY_CATEGORY"
        }));

        // ======== Ứng dụng ========
        var app = await _unitOfWork.App.GetAllByTypeAsync(0, 0, 1);
        list.AddRange(app.ListPayload.Select(u => new SearchIndexItemDTO
        {
            Id = u.Id,
            Module = "Ứng dụng",
            Title = u.AppName ?? "",
            Contents = u.Description,
            Extra = "",
            Path = $"/admin/QUAN_LY_APP"
        }));

        // ======== Ứng dụng chi tiết ========
        var appDetail = await _unitOfWork.App.GetAllByTypeAsync(0, 0, 2);
        list.AddRange(appDetail.ListPayload.Select(u => new SearchIndexItemDTO
        {
            Id = u.Id,
            Module = "Ứng dụng chi tiết",
            Title = u.AppName ?? "",
            Contents = u.Description,
            Extra = "",
            Path = $"/admin/QUAN_LY_UNG_DUNG_CHI_TIET"
        }));

        // ======== Menu ========
        var menu = await _unitOfWork.Menu.GetAllAsync(0, 0);
        list.AddRange(menu.ListPayload.Select(u => new SearchIndexItemDTO
        {
            Id = u.Id,
            Module = "Quản lý Menu",
            Title = u.Name ?? "",
            Contents = "",
            Extra = "",
            Path = $"/admin/QUAN_LY_MENU_DONG"
        }));

        // ======== báo cáo ========
        var analyst = await _unitOfWork.Analyst.GetAllAsync(0, 0);
        list.AddRange(analyst.ListPayload.Select(u => new SearchIndexItemDTO
        {
            Id = u.Id,
            Module = "Báo cáo",
            Title = u.AnalystName ?? "",
            Contents = u.Description,
            Extra = "",
            Path = $"/admin/QUAN_LY_BAO_CAO"
        }));

        // ======== Quy trình ========
        var workflowTemplate = await _unitOfWork.WorkflowTemplate.GetAllAsync(0, 0);
        list.AddRange(workflowTemplate.ListPayload.Select(u => new SearchIndexItemDTO
        {
            Id = u.Id,
            Module = "Quy trình",
            Title = u.WorkflowName ?? "",
            Contents = u.WorkflowCode,
            Extra = "",
            Path = $"/admin/QUAN_LY_QUY_TRINH"
        }));

        #endregion

        #region ===[ kế toán ]=============================================================

        // ======== Nhật ký chung ========
        var generalJournal = await _unitOfWork.GeneralJournal.GetAllAsync(0, 0);
        list.AddRange(generalJournal.ListPayload.Select(u => new SearchIndexItemDTO
        {
            Id = u.Id,
            Module = "Nhật ký chung",
            Title = u.DocumentNo ?? "",
            Contents = u.Description,
            Extra = "",
            Path = $"/admin/QUAN_LY_NHAT_KY_CHUNG"
        }));

        // ======== Cân đối phát sinh ========
        var accrualBalanceSheet = await _unitOfWork.AccrualBalanceSheet.GetAllAsync(0, 0);
        list.AddRange(accrualBalanceSheet.ListPayload.Select(u => new SearchIndexItemDTO
        {
            Id = u.Id,
            Module = "Cân đối phát sinh",
            Title = u.Name ?? "",
            Contents = u.ReferenceNumber,
            Extra = "",
            Path = $"/admin/QUAN_LY_CAN_DOI_PHAT_SINH"
        }));

        // ======== Cân đối kế toán ========
        var accountingBalanceSheet = await _unitOfWork.AccountingBalanceSheet.GetAllAsync(0, 0);
        list.AddRange(accountingBalanceSheet.ListPayload.Select(u => new SearchIndexItemDTO
        {
            Id = u.Id,
            Module = "Cân đối kế toán",
            Title = u.Name ?? "",
            Contents = u.ReferenceNumber,
            Extra = "",
            Path = $"/admin/QUAN_LY_CAN_DOI_KE_TOAN"
        }));

        // ======== Lưu chuyển tiền tệ ========
        var cashFlow = await _unitOfWork.CashFlow.GetAllAsync(0, 0);
        list.AddRange(cashFlow.ListPayload.Select(u => new SearchIndexItemDTO
        {
            Id = u.Id,
            Module = "Lưu chuyển tiền tệ",
            Title = u.Name ?? "",
            Contents = u.ReferenceNumber,
            Extra = "",
            Path = $"/admin/BAO_CAO_LCTT"
        }));

        // ======== Kết quả kinh doanh ========
        var businessActivityResult = await _unitOfWork.BusinessActivityResult.GetAllAsync(0, 0);
        list.AddRange(businessActivityResult.ListPayload.Select(u => new SearchIndexItemDTO
        {
            Id = u.Id,
            Module = "Kết quả kinh doanh",
            Title = u.Name ?? "",
            Contents = u.ReferenceNumber,
            Extra = "",
            Path = $"/admin/BAO_CAO_KQKD"
        }));

        // ======== Thuyết minh ========
        var explanation = await _unitOfWork.Explanation.GetListExplanationTemplate(0, 0);
        list.AddRange(explanation.ListPayload.Select(u => new SearchIndexItemDTO
        {
            Id = u.Id,
            Module = "Thuyết minh",
            Title = u.Name ?? "",
            Contents = "",
            Extra = "",
            Path = $"/admin/BAO_CAO_TM"
        }));

        // ======== Kế hoạch kinh doanh ========
        var businessPlan = await _unitOfWork.BusinessPlan.GetAllAsync(0, 0);
        list.AddRange(businessPlan.ListPayload.Select(u => new SearchIndexItemDTO
        {
            Id = u.Id,
            Module = "Kế hoạch kinh doanh",
            Title = u.Name ?? "",
            Contents = u.ReferenceNumber,
            Extra = "",
            Path = $"/admin/BAO_CAO_KHKD"
        }));
        #endregion

        #region ===[ Bảng động ]=============================================================

        var apps = await _unitOfWork.App.GetAllByTypeAsync(0, 0, 1);

        foreach (var appItem in apps.ListPayload)
        {
            var tableName = appItem.AppCode;
            var sqls = @"
                SELECT 
                    A.Id    AS AppId,
                    A.AppName,
                    A.AppCode,
                    MM.Url
                FROM App A
                INNER JOIN MenuApp MA 
                    ON A.Id = MA.AppId
                INNER JOIN MappingMenu MM
                    ON MA.MenuId = MM.IdMenu
                WHERE A.Id = @AppId;
            ";

            var menuInfo = await connection.QueryFirstOrDefaultAsync<dynamic>(sqls, new { AppId = appItem.Id });

            if (menuInfo == null || string.IsNullOrWhiteSpace(menuInfo.Url))
                continue;

            var sql = $"SELECT Id, Title, ReferenceCode FROM {tableName}";

            var rows = await connection.QueryAsync<dynamic>(sql);

            foreach (var row in rows)
            {
                list.Add(new SearchIndexItemDTO
                {
                    Id = row.Id,
                    Module = appItem.AppName,
                    Title = row.Title ?? "",
                    Contents = row.ReferenceCode ?? "",
                    Extra = "",
                    Path = $"/admin/app/{menuInfo.Url}"
                });
            }
        }


        var Analyst = await _unitOfWork.Analyst.GetAllAsync(0, 0);

        foreach (var analystItem in Analyst.ListPayload)
        {
            var sql = @"
                SELECT 
                    A.Id    AS AnalystId,
                    A.AnalystName,
                    A.AnalystCode,
                    MM.Url
                FROM Analyst A
                INNER JOIN MenuAnalyst MA 
                    ON A.Id = MA.AnalystId
                INNER JOIN MappingMenu MM
                    ON MA.MenuId = MM.IdMenu
                WHERE A.Id = @AnalystId;
            ";

            var menuInfo = await connection.QueryFirstOrDefaultAsync<dynamic>(sql, new { AnalystId = analystItem.Id });

            if (menuInfo == null || string.IsNullOrWhiteSpace(menuInfo.Url))
                continue;

            list.Add(new SearchIndexItemDTO
            {
                Id = analystItem.Id,
                Module = "Báo cáo trong menu",
                Title = analystItem.AnalystName,
                Contents = analystItem.AnalystCode,
                Extra = "",
                Path = $"/admin/analyst/{menuInfo.Url}"
            });

        }
        #endregion




        // ======== Build Index ========
        foreach (var i in list)
        {
            var search = new SearchIndexDTO
            {
                Id = Guid.NewGuid(),
                IdSearch = i.Id,
                Module = i.Module,
                Title = i.Title,
                Contents = i.Contents,
                Extra = i.Extra,
                Path = i.Path
            };
            await _unitOfWork.SearchIndex.InsertAsync(search, Guid.Empty, null);
        }
        //_searchIndexService.BuildIndex(list);

        return Ok(new { TotalIndexed = list.Count });
    }

    [HttpGet("query")]
    public async Task<IEnumerable<SearchIndexItemDTO>> Query(string keyword)
    {
        using IDbConnection connection = new SqlConnection(_configuration.GetConnectionString("DBConnection"));

        connection.Open();
        if (string.IsNullOrEmpty(keyword))
        {
            var sql = "SELECT * FROM SearchIndex ORDER BY Title";
            return await connection.QueryAsync<SearchIndexItemDTO>(sql);
        }

        var query = @"
            SELECT * FROM SearchIndex
            WHERE Title LIKE @kw 
            ORDER BY Title";
        var resutl = await connection.QueryAsync<SearchIndexItemDTO>(query, new { kw = $"%{keyword}%" });
        return resutl;
    }


    // GET: api/Role/getListRole
    //[HttpGet("query")]
    //public List<SearchResult> Query(string keyword)
    //{
    //    if (!Directory.Exists(_indexPath))
    //    {
    //        Directory.CreateDirectory(_indexPath);
    //    }

    //    var dir = FSDirectory.Open(new DirectoryInfo(_indexPath));
    //    var reader = DirectoryReader.Open(dir);
    //    var searcher = new IndexSearcher(reader);

    //    var analyzer = new StandardAnalyzer(LuceneVersion.LUCENE_48);

    //    var parser = new MultiFieldQueryParser(
    //        LuceneVersion.LUCENE_48,
    //        new[] { "title", "content", "extra", "module", "path" },
    //        analyzer
    //    );

    //    keyword = QueryParser.Escape(keyword);

    //    var query = parser.Parse(keyword + "*");

    //    var hits = searcher.Search(query, 20).ScoreDocs;

    //    return hits.Select(hit =>
    //    {
    //        var doc = searcher.Doc(hit.Doc);
    //        return new SearchResult
    //        {
    //            Id = doc.Get("id"),
    //            Title = doc.Get("title"),
    //            Contents = doc.Get("content"),
    //            Extra = doc.Get("extra"),
    //            Module = doc.Get("module"),
    //            Score = hit.Score,
    //            Path = doc.Get("path")
    //        };
    //    }).ToList();
    //}



    #endregion
}
public class SearchResult
{
    public string Id { get; set; }
    public string Module { get; set; }
    public string Title { get; set; }
    public string Content { get; set; }
    public string Extra { get; set; }
    public float Score { get; set; }
    public string Path { get; set; }

}


