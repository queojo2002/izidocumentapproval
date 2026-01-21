export interface AnnouncementDTO {
  id: string;
  title: string;
  content: string;
  sort: number;
  imageUrl: string;
  isActive: boolean;
  created: Date;
  modified: Date;
  createdById: string;
  modifiedById: string;
  createdBy: string;
  modifiedBy: string;
  createdByFullName: string;
  modifiedByFullName: string;
}
