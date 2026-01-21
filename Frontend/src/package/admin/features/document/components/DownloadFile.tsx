import { notification } from "antd";
import axios from "axios";
import { globalVariable } from "~/globalVariable";
import { HandleError } from "~/package/admin/components/HandleError/HandleError";
import { getCookie } from "~/units";

export const handleDownloadDocumentFile = async (fileId: string, fileName: string) => {
  try {
    const url = `${globalVariable.urlServerApi}/api/v1/attachmentFile/downloadAttachmentById`;
    const res = await axios.get(url, {
      params: { id: fileId },
      responseType: "blob",
      headers: {
        Authorization: `Bearer ${getCookie("jwt")}`
      }
    });

    if (res.data.type === "application/json") {
      notification.error({
        message: "Lỗi",
        description: "Tệp tin đã bị xóa hoặc không tồn tại trong hệ thống"
      });
      return;
    }

    const data = res?.data as Blob;

    const fileBlob = new Blob([data]);
    const a = document.createElement("a");
    a.href = window.URL.createObjectURL(fileBlob);
    a.download = fileName;
    a.click();
  } catch (error: any) {
    await HandleError(error);
  }
};
