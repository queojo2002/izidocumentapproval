using System.Drawing;

namespace IZI.DA.Domain.Kernel.Constans;

public static class CONST
{
    public static readonly string _KeyCORS = "";
    public static class ROLE
    {
        public static readonly string ACCOUNTING = "Accounting";
        public static readonly Guid ACCOUNTING_ID = new Guid("e1a8f721-4092-b2e8-b3e3-f78f6c1b1d0d");
        public static readonly string RECORDSCLERK = "RecordsClerk";
        public static readonly Guid RECORDSCLERK_ID = new Guid("e2a8f726-4098-b2e7-b3e3-f77f6c1b2d9d");
        public static readonly string MEMBER = "Member";
        public static readonly Guid MEMBER_ID = new Guid("e5a8f784-5f93-b8e3-4998-f66f7c2b2d7d");
        public static readonly string HOD = "HOD";
        public static readonly Guid HOD_ID = new Guid("e2a8f726-4998-b8e7-b8e3-f77f6c1b2d9d");
    }

    public static class FINANCIAL_TEMPLATE
    {
        public static readonly Guid ACCOUNTING_BALANCE_SHEET_TEMPLATE = new Guid("e5a8f794-6f03-4998-b6e7-f96f6c2b2d7d"); // Mẫu cân đối kế toán
        public static readonly Guid ACCOUNTING_BALANCE_SHEET_TEMPLATE_NGUON_VON = new Guid("e5a8f784-6f93-4998-b6e7-f66f6c2b2d7d"); // Mẫu cân đối kế toán
        public static readonly Guid ACCOUNTING_BALANCE_SHEET_TEMPLATE_TAI_SAN = new Guid("e4a8f784-6f93-4998-b6e7-f66f6c2b2d7d"); // Mẫu cân đối kế toán
        public static readonly Guid ACCOUNTING_BALANCE_SHEET_TEMPLATE_CHI_TIEU = new Guid("e3a8f784-6f93-4998-b6e7-f66f6c2b2d7d"); // Mẫu cân đối kế toán

        public static readonly Guid TASK_PLAN_TEMPLATE_ID = new Guid("e7b8a1d2-3c4f-4b8e-9f1a-2d3e4f5b6b7c"); // Mẫu kế hoạch tài chính
        public static readonly Guid CASH_FLOW_TEMPLATE_ID = new Guid("d3b07384-d9a7-4f3b-8a1b-0c9d1b8e9f3a"); // Mẫu lưu trữ tiền tệ
        public static readonly Guid INCOM_STATEMENT_TEMPLATE_ID = new Guid("a1b2c3d4-e5f6-7a8b-9c0d-1e2f3a4b5c6d"); // Mẫu hoạt động kinh doanh
        public static readonly Guid EXPLANATION_TEMPLATE_ID = new Guid("3a4b5c6d-7e8f-9a0b-1c2d-3e4f5a6b7c8d"); // Mẫu thuyết minh
    }

    public static class ACCOUNT_BALANCE_SHEET_TEMPLATE_TYPE
    {
        public static string TAI_SAN = "TAI_SAN"; // Tài sản
        public static string NGUON_VON = "NGUON_VON"; // Nguồn vốn
        public static string CHI_TIEU = "CHI_TIEU"; // Chỉ tiêu
    }

    public enum FINANCIAL_REPORT_TYPE
    {
        ACCOUNTING_BALANCE_SHEET = 1, // Bảng cân đối kế toán
        TASK_PLAN = 2, // Kế hoạch tài chính
        CASH_FLOW = 3, // Lưu trữ tiền tệ
        INCOM_STATEMENT = 4, // Báo cáo hoạt động kinh doanh
        EXPLANATION = 5, // Thuyết minh
    }
    public enum DOCUMENT_FORWARDING
    {
        SPECIALIZED_TYPE = 1,
        FOLLOW_TYPE =2
    }
    public static class WORKFLOW
    {
        public static readonly Guid PERSONAL_APPROVAL = new Guid("e5a8f784-4998-b6e7-6f93-f66f6c2b2d7d");
    }

    public static class MODULE
    {
        public static readonly string DOCUMENT_OUT = "DocumentOut";
        public static readonly string DOCUMENT_IN = "DocumentIn";
        public static readonly string DOCUMENT_INTERNAL = "DocumentInternal";
        public static readonly string TASKMANAGEMENT = "TaskManagement";
        public static readonly string TASKFINANCIALMANAGEMENT = "TaskFinancialManagement";
        public static readonly string CASHFLOW = "CashFlow";
        public static readonly string DOCUMENTINTERNAL = "DocumentInternal";
        public static readonly string ACCRUALBALANCESHEET = "AccrualBalanceSheet";
        public static readonly string INCOMESTATEMENT = "IncomeStatement";
        public static readonly string ACCOUNTINGBALANCESHEET = "AccountingBalanceSheet";
        public static readonly string EXPLANATION = "Explanation";
    }

    public static class EXCEL
    {
        public static Color BACKGROUND_COLOR_STANDARD = Color.FromArgb(218, 238, 243);
    }


    public static class FORMULA
    {
        public const string DUNO = "DUNO";
        public const string GIUAKY = "GIUAKY";
        public const string CUOIKY = "CUOIKY";
        public const string DAUKY = "DAUKY";
        public const string SODU = "SODU";
        public const string SDDKNO = "SDDKNO";
        public const string SDDKCO = "SDDKCO";
        public const string SUM_NO_CO_NKC = "SUM_NO_CO_NKC";
        public const string NDK = "NDK";
        public const string CDK = "CDK";
        public const string NPS = "NPS";
        public const string CPS = "CPS";
        public const string NPSDU = "NPSDU";
        public const string CPSDU = "CPSDU";
        public const string NCK = "NCK";
        public const string CCK = "CCK";

    }
    public static class MENU
    {
        public const int MENU_HETHONG = 1;
        public const int MENU_UNGDUNG = 2;

    }

}

