using System.Text;

namespace IZI.DA.Domain.Kernel.Utils;

public enum WorkflowEmailType
{
    Approval,        // Gửi cho người duyệt kế tiếp
    RequestChange,   // Gửi cho người tạo khi yêu cầu chỉnh sửa
    Assignment,      // Gửi khi có hành động ủy quyền
    Terminated,      // Gửi khi bị từ chối phê duyệt
    Completed,       // Gửi khi phiếu được hoàn tất
    Forward          // Gửi khi phiếu được chuyển tiếp sang bước kế tiếp
}


public class EmailTemplateHelper
{
    private static string GetTemplatePath(WorkflowEmailType type)
    {
        var webApiRoot = "C:\\IziDocumentApproval";


        return type switch
        {
            WorkflowEmailType.Approval => Path.Combine(webApiRoot, "EmailTemplates", "Approval.html"),
            WorkflowEmailType.RequestChange => Path.Combine(webApiRoot, "EmailTemplates", "RequestChange.html"),
            WorkflowEmailType.Assignment => Path.Combine(webApiRoot, "EmailTemplates", "Assignment.html"),
            WorkflowEmailType.Terminated => Path.Combine(webApiRoot, "EmailTemplates", "Terminated.html"),
            WorkflowEmailType.Completed => Path.Combine(webApiRoot, "EmailTemplates", "WorkflowCompleted.html"),
            WorkflowEmailType.Forward => Path.Combine(webApiRoot, "EmailTemplates", "WorkflowForward.html"),
            _ => throw new ArgumentException("Loại template email không hợp lệ")
        };
    }

    public static string GetEmailBody(
        WorkflowEmailType type,
        string receiverName,
        string senderName,
        string itemCode,
        string itemTitle,
        string message,
        string linkToSystem,
        string? nextApprover = null)
    {
        var path = GetTemplatePath(type);

        if (!File.Exists(path))
            throw new FileNotFoundException($"Không tìm thấy file template: {path}");

        var html = File.ReadAllText(path, Encoding.UTF8);

        html = html.Replace("{{ReceiverName}}", receiverName ?? string.Empty)
                       .Replace("{{SenderName}}", senderName ?? string.Empty)
                       .Replace("{{ItemCode}}", itemCode ?? string.Empty)
                       .Replace("{{ItemTitle}}", itemTitle ?? string.Empty)
                       .Replace("{{Message}}", message ?? string.Empty)
                       .Replace("{{LinkToSystem}}", linkToSystem ?? string.Empty)
                       .Replace("{{NextApprover}}", nextApprover ?? string.Empty);

        return html;
    }
}

