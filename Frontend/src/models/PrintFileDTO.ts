export interface PrintFileDTO {
  id: string;
  appId: string;
  attachmentFileId: string;
  fileName?: string;
  fileDisplayName?: string;
  fileUniqueName?: string;
  size?: number;
  type?: string;
  extension?: string;
}
