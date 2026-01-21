export interface PrintAttachmentMappingsDTO {
  id: string;
  attachmentFileId: string | null;
  appId: string;
  created: string | null;
  modified: string | null;
  createdById: string | null;
  modifiedById: string | null;
  createdByFullName: string | null;
  modifiedByFullName: string | null;
  attachmentFileIds: string[];
}
