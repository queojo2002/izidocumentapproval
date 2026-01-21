import { AttachmentFileDTO } from "./AttachmentFileDTO";

export interface DocumentTemplateDataDTO {
  id: string;
  no: number | null;
  name: string | null;
  description: string | null;
  createdBy: string | null;
  created: Date;
  modifiedBy: string | null;
  modified: Date | null;
  idAttachmentFile: string | null;
  attachmentFile: any;
  type: string | null;
  documentAttachmentMapping: AttachmentFileDTO[];
}
