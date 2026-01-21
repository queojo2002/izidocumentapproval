import { UploadFile } from "antd/es/upload/interface";

export interface UploadByFileNameDTO {
  fileName: string;
  fileUniqueName?: string;
  documentId?: string;
  attachmentId?: string;
  Files: UploadFile[];
}
