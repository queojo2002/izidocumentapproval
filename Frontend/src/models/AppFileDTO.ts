export interface AppFileDTO {
  id: string;
  appId: string;
  itemId: string;
  fileAttachments: string;
  note: string;
  createdBy: string;
  createdDate: Date | null;
  updatedAt: Date | null;
}
