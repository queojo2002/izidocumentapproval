export interface AttachmentFileDTO {
  id: string;
  fileName?: string;
  fileDisplayName?: string;
  fileUniqueName?: string;
  size?: number;
  type?: string;
  extension?: string;
  description?: string;
  fileAttach?: Uint8Array;
  linkDownload?: string;
  nameENG?: string;
  created: Date;
  modified: Date;
  cloudinaryUrl?: string;
}
