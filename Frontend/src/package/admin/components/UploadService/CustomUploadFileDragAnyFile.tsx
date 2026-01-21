import { CloudUploadOutlined } from "@ant-design/icons";
import { message, Progress, Upload } from "antd";
import type { UploadChangeParam } from "antd/es/upload";
import type { UploadFile } from "antd/lib/upload/interface";
import { saveAs } from "file-saver";
import { FC } from "react";
import { uploadToCloudinary } from "./UploadToCloudinary";

interface CustomUploadFileDragAnyFileProps {
  content?: string;
  fileList?: UploadFile[];
  showUploadList?: boolean;
  onChange?: (info: UploadChangeParam<UploadFile<any>>) => void;
  multiple?: boolean;
  accept?: string;
  maxCount?: number;
  onDownload?: (file: UploadFile) => void;
}

const MAX_FILE_SIZE_MB = 100;

const _CustomUploadFileDragAnyFile: FC<CustomUploadFileDragAnyFileProps> = ({
  content = "Nhấp hoặc kéo tệp vào khu vực này để tải lên",
  fileList = [],
  showUploadList = true,
  onChange,
  multiple = false,
  accept,
  maxCount = 1,
  onDownload
}) => {
  const handleDownloadOrPreview = async (file: UploadFile) => {
    if (!file.url) return;

    try {
      const res = await fetch(file.url, { method: "GET" });
      const blob = await res.blob();
      saveAs(blob, file.name);
    } catch (error) {
      console.error("Download error:", error);
    }
  };

  const beforeUpload = (file: File) => {
    const isLtLimit = file.size / 1024 / 1024 < MAX_FILE_SIZE_MB;
    if (!isLtLimit) {
      message.error(`Tệp "${file.name}" vượt quá ${MAX_FILE_SIZE_MB}MB`);
      return Upload.LIST_IGNORE;
    }
    return true;
  };

  return (
    <Upload.Dragger
      fileList={fileList}
      customRequest={uploadToCloudinary}
      onChange={onChange}
      multiple={multiple}
      accept={accept}
      showUploadList={showUploadList}
      listType="picture"
      maxCount={maxCount}
      onDownload={onDownload}
      beforeUpload={beforeUpload}
      itemRender={(originNode, file) => {
        return (
          <>
            <button
              type="button"
              onClick={() => handleDownloadOrPreview(file)}
              style={{
                all: "unset",
                color: "#1677ff",
                cursor: "pointer",
                flex: 1
              }}
            >
              {file.name}
            </button>
            {file.status === "uploading" && (
              <Progress percent={file.percent} size="small" strokeColor="#1677ff" showInfo={false} />
            )}
          </>
        );
      }}
    >
      <p className="ant-upload-drag-icon">
        <CloudUploadOutlined />
      </p>
      <p className="ant-upload-text">{content}</p>
      <p className="ant-upload-hint">
        Hỗ trợ tải lên một lần hoặc hàng loạt. Nghiêm cấm tải lên dữ liệu độc hại hoặc các tệp bị cấm khác.
      </p>
    </Upload.Dragger>
  );
};

export const CustomUploadFileDragAnyFile = _CustomUploadFileDragAnyFile;
