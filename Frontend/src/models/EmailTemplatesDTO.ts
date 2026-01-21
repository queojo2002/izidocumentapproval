export interface EmailTemplatesDTO {
  id: string;
  templateCode: string;
  templateName: string;
  templateDescription: string;
  subject: string;
  bodyHTML: string;
  isDeleted: boolean;
  isHidden: boolean;
  created: Date;
  modified: Date;
  createdById: string;
  modifiedById: string;
  createdBy: string;
  modifiedBy: string;
  createdByFullName: string;
  modifiedByFullName: string;
}
