import { Upload, UploadFile, message, notification } from "antd";
import axios from "axios";
import { useState } from "react";
import { getCookie } from "~/units";
import { globalVariable } from "./../globalVariable";

export const useAttachmentActions = (maxSizeMB = 100, multiple = false) => {
  const [attachments, setAttachments] = useState<UploadFile<any>[]>([]);

  const handleUploadChange = ({ fileList }: { fileList: UploadFile<any>[] }) => {
    const maxSize = maxSizeMB * 1024 * 1024;

    let validFiles = fileList
      .map((file) => {
        const size = file.size ?? file.originFileObj?.size;

        if (file.status === "error") return null;

        if (size && size > maxSize) {
          message.error(`File ${file.name} quá lớn. Giới hạn ${maxSizeMB}MB`);
          return null;
        }

        return file;
      })
      .filter(Boolean) as UploadFile<any>[];

    if (!multiple && validFiles.length > 1) {
      validFiles = [validFiles[validFiles.length - 1]];
    }

    setAttachments((prev) => {
      let merged: UploadFile<any>[];
      if (!multiple) {
        merged = validFiles;
      } else {
        merged = [...prev];

        validFiles.forEach((f) => {
          const exists = merged.find((x) => x.uid === f.uid);
          if (exists) {
            Object.assign(exists, f);
          } else {
            merged.push(f);
          }
        });
        merged = merged.filter((m) => validFiles.find((v) => v.uid === m.uid));
      }
      return merged;
    });
  };

  const handleRemove = (file: UploadFile) => {
    setAttachments((prev) => prev.filter((item) => item.uid !== file.uid).map((f) => ({ ...f })));
  };

  const beforeUpload = (file: File) => {
    const isLtMax = file.size / 1024 / 1024 < maxSizeMB;
    if (!isLtMax) {
      message.error(`File ${file.name} quá lớn. Giới hạn ${maxSizeMB}MB`);
      return Upload.LIST_IGNORE;
    }
    // Support single file: clear attachments if not multiple
    if (!multiple) {
      setAttachments([]);
    }
    return false;
  };

  const handleDownload = async (file: UploadFile<any>) => {
    try {
      const url = `${globalVariable.urlServerApi}/api/v1/attachmentFile/downloadAttachmentById`;
      const res = await axios.get(url, {
        params: { id: file.uid },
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
      a.download = file.name;
      a.click();
    } catch (error: any) {
      console.log("error", error);
    }
  };
  const handlePrintDownload = async (file: UploadFile<any>) => {
    try {
      const url = `${globalVariable.urlServerApi}/api/v1/attachmentFile/downloadPrintAttachmentById`;
      const res = await axios.get(url, {
        params: { id: file.uid },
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
      a.download = file.name;
      a.click();
    } catch (error: any) {
      console.log("error", error);
    }
  };

  const handlePreview = async (file: UploadFile<any>) => {
    try {
      const url = `${globalVariable.urlServerApi}/api/v1/attachmentFile/downloadAttachmentById`;
      const res = await axios.get(url, {
        params: { id: file.uid },
        responseType: "blob",
        headers: { Authorization: `Bearer ${getCookie("jwt")}` }
      });

      if (res.data.type === "application/json") {
        notification.error({
          message: "Lỗi",
          description: "Tệp tin đã bị xóa hoặc không tồn tại trong hệ thống"
        });
        return;
      }

      const blob = new Blob([res.data], {
        type: file.type || "application/octet-stream"
      });
      const fileUrl = URL.createObjectURL(blob);

      if (file.name.endsWith(".docx") || file.name.endsWith(".xlsx") || file.name.endsWith(".pptx")) {
        const officeViewerUrl = `https://view.officeapps.live.com/op/view.aspx?src=${encodeURIComponent(fileUrl)}`;
        window.open(officeViewerUrl, "_blank");
      } else if (file.name.endsWith(".pdf")) {
        window.open(fileUrl, "_blank");
      } else if (file.type?.startsWith("image/")) {
        window.open(fileUrl, "_blank");
      } else {
        const a = document.createElement("a");
        a.href = fileUrl;
        a.download = file.name;
        a.click();
      }
    } catch (error: any) {
      console.log("error", error);
    }
  };
  const handlePrintPreview = async (file: UploadFile<any>) => {
    try {
      const url = `${globalVariable.urlServerApi}/api/v1/attachmentFile/downloadPrintAttachmentById`;
      const res = await axios.get(url, {
        params: { id: file.uid },
        responseType: "blob",
        headers: { Authorization: `Bearer ${getCookie("jwt")}` }
      });

      if (res.data.type === "application/json") {
        notification.error({
          message: "Lỗi",
          description: "Tệp tin đã bị xóa hoặc không tồn tại trong hệ thống"
        });
        return;
      }

      const blob = new Blob([res.data], {
        type: file.type || "application/octet-stream"
      });
      const fileUrl = URL.createObjectURL(blob);

      if (file.name.endsWith(".docx") || file.name.endsWith(".xlsx") || file.name.endsWith(".pptx")) {
        const officeViewerUrl = `https://view.officeapps.live.com/op/view.aspx?src=${encodeURIComponent(fileUrl)}`;
        window.open(officeViewerUrl, "_blank");
      } else if (file.name.endsWith(".pdf")) {
        window.open(fileUrl, "_blank");
      } else if (file.type?.startsWith("image/")) {
        window.open(fileUrl, "_blank");
      } else {
        const a = document.createElement("a");
        a.href = fileUrl;
        a.download = file.name;
        a.click();
      }
    } catch (error: any) {
      console.log("error", error);
    }
  };

  return {
    attachments,
    setAttachments,
    handleUploadChange,
    handleRemove,
    beforeUpload,
    handleDownload,
    handlePreview,
    handlePrintPreview,
    handlePrintDownload
  };
};
