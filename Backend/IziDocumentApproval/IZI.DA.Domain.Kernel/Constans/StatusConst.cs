namespace IZI.DA.Domain.Kernel.Constans
{
    public static class StatusConst
    {
        public static readonly string NEW = "New";
        public static readonly string COMPLETED = "Completed";
        public static readonly string REJECTED = "Rejected";
        public static readonly string REQUEST_TO_CHANGE = "Request To Change";
        public static readonly string CANCELLED = "Cancelled";

        public static class App
        {
            public static int ACTION_ITEM_UPDATE = 1;
            public static int ACTION_ITEM_SEEN_DETAIL = 2;
            public static int APP = 1;
            public static int DETAIL = 2;
            public const int TYPE_GET_DRAFT = 0;          // Dữ liệu ở trạng thái nháp
            public const int TYPE_GET_TODO = 1;           // Cần thực hiện (phiếu chờ người dùng xử lý)
            public const int TYPE_GET_DONE = 2;           // Đã thực hiện (phiếu người dùng đã xử lý)
            public const int TYPE_GET_ALL = 3;            // Tất cả dữ liệu
            public const string TEMPLATE_CODE_APPROVAL = "Approval";        // Gửi cho người duyệt kế tiếp
            public const string TEMPLATE_CODE_REQUESTCHANGE = "RequestChange";   // Gửi cho người tạo khi yêu cầu chỉnh sửa
            public const string TEMPLATE_CODE_ASSIGNMENT = "Assignment";      // Gửi khi có hành động ủy quyền
            public const string TEMPLATE_CODE_TERMINATED = "Terminated";      // Gửi khi bị từ chối phê duyệt
            public const string TEMPLATE_CODE_COMPLETED = "Completed";       // Gửi khi phiếu được hoàn tất
            public const string TEMPLATE_CODE_FORWARD = "Forward";         // Gửi khi phiếu được chuyển tiếp bước kế tiếp
        }

        public static class AppLog
        {
            public static string ADD_NEW = "Thêm mới";
            public static string EDIT = "Chỉnh sửa";
            public static string DELETE = "Xóa";
            public static string WORKFLOW = "Thực hiện quy trình";
            public static string OTHER = "Khác";
        }

        public static class Document
        {
            public static string NEW = "New";
            public static string EDIT = "EDIT";
            public static string FINAL = "Final";
            public static int DOCUMENT_IN = 0;
            public static int DOCUMENT_OUT = 1;
            public static int DOCUMENT_INTERNAL = 2;

            public static class ReceivingDepartmentDocumentStatus
            {
                public static string NEW = "New";
                public static string VIEWED = "Viewed";
            }
        }
        public static class Task
        {
            public static string NEW = "New";
            public static string VIEWED = "Viewed";
            public static string IN_PROCESS = "In Process";
            public static string REPORTING = "Reporting";
            public static string COMPLETED = "Completed";
            public static string TASKTYPE_ROOTTASK = "RootTask";
            public static string TASKTYPE_ROOTTASKWORKFLOW = "RootTaskWorkflow";
            public static string TASKTYPE_TASKINWORKFLOW = "TaskInWorkflow";
            public static string TASKTYPE_TASKDRAFT = "Draft";
            public const string TASK_TAB_ALL = "1";
            public const string TASK_TAB_MY_TASK = "2";
            public const string TASK_TAB_ASSIGNED_BY_ME = "3";
            public const string TASK_TAB_COLLABORATE = "4";
            public const string TASK_TAB_NOT_COMPLETED = "5";
            public const string TASK_TAB_DONE_ON_TIME = "6";
            public const string TASK_TAB_DONE_EARLY = "7";
            public const string TASK_TAB_DONE_LATE = "8";
            public const string TASK_TAB_MY_DEPARTMENT_TASK = "9";
        }

        public static class WORKFLOW
        {
            public static string WAITING_FOR_SUBMIT = "Waiting for submit";
            public static readonly string STEPNAME = "Gửi duyệt";
            public static readonly string STEPNAME_APPROVED = "Phê duyệt";
            public static readonly string WAITING_FOR_APPROVAL = "Chờ phê duyệt";
            public static readonly string APPROVED = "Đã phê duyệt";
            public static readonly string REJECTED = "Từ chối";
            public static readonly string REQUESTED_FOR_CHANGE = "Yêu cầu chỉnh sửa";
            public static int DRAFT = 0;
            public static int FIRST_STEP = 1;
        }
        public static class WORKFLOWFORWARD
        {
            public static readonly string WAITING = "Waiting";
            public static readonly string COMMENTED = "Commented";
        }

        public static class WORKFLOWSTEP
        {
            public const int ALL_USER = 1;
            public const int UNIT = 2;
            public const int ROLE = 3;
            public const int USER = 4;
            public const int UNIT_AND_ROLE = 5;
        }

        public static class WORKFLOWTEMPLATE
        {
            public static int HIDDEN = 1;
        }

        public static string SetStatus(string status)
        {
            return !string.IsNullOrEmpty(status) ? string.Format("Wating for {0} approval", status) : string.Format("Wating for approval");
        }
    }
}
