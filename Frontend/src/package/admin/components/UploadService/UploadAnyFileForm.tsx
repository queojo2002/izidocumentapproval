import { CloudUploadOutlined } from "@ant-design/icons";
import { Button, Spin, Upload } from "antd";
import type { UploadChangeParam } from "antd/es/upload";
import type { UploadFile } from "antd/lib/upload/interface";
import { FC, useState } from "react";
import { HandleError } from "~/package/admin/components/HandleError/HandleError";
import { uploadToCloudinary } from "./UploadToCloudinary";

interface UploadAnyFileFormProps {
  fileList?: UploadFile[];
  showUploadList?: boolean;
  onChange?: (info: UploadChangeParam<UploadFile<any>>) => void;
  multiple?: boolean;
  accept?: string;
}

const _UploadAnyFileForm: FC<UploadAnyFileFormProps> = ({
  fileList = [],
  showUploadList = true,
  onChange,
  multiple = false,
  accept
}) => {
  const [loading, setLoading] = useState(false);

  return (
    <Spin spinning={loading}>
      <Upload
        fileList={fileList}
        customRequest={uploadToCloudinary}
        onChange={onChange}
        multiple={multiple}
        accept={accept}
        showUploadList={showUploadList}
        listType="text"
        onPreview={async (file: any) => {
          try {
            setLoading(true);
            const response = await fetch(file.url);
            const blob = await response.blob();

            const blobUrl = window.URL.createObjectURL(blob);
            const a = document.createElement("a");
            a.href = blobUrl;
            a.download = file.originalFileName ?? file.name;

            document.body.appendChild(a);
            a.click();
            document.body.removeChild(a);

            URL.revokeObjectURL(blobUrl);
          } catch (error: any) {
            await HandleError(error);
          } finally {
            setLoading(false);
          }
        }}
      >
        <Button icon={<CloudUploadOutlined />}>Nhấp để tải lên</Button>
      </Upload>
    </Spin>
  );
};

export const UploadAnyFileForm = _UploadAnyFileForm;
