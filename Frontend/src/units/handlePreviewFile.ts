import { AttachmentFileDTO } from "~/models/AttachmentFileDTO";
import { HandleError } from "~/package/admin/components";

export const handlePreviewFile = async (file: AttachmentFileDTO) => {
  const ext = file.fileUniqueName?.split(".").pop()?.toLowerCase() ?? "";
  try {
    if (["doc", "docx", "xls", "xlsx"].includes(ext) && file?.linkDownload) {
      window.open(
        `https://view.officeapps.live.com/op/view.aspx?src=${encodeURIComponent(file?.linkDownload ?? "")}`,
        "_blank"
      );
    } else {
      window.open(file?.linkDownload ?? "", "_blank");
    }
  } catch (error: any) {
    await HandleError(error);
  }
};
