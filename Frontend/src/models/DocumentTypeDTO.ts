export interface DocumentTypeDTO {
  id: string;
  name: string;
  shortName: string;
  description: string;
  status: boolean;
  created: Date;
  modified: Date;
  createdById: string;
  modifiedById: string;
  createdBy: string;
  modifiedBy: string;
  createdByFullName: string;
  modifiedByFullName: string;
}
