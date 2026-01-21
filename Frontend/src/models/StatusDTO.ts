export interface StatusDTO {
  id: string;
  code: string;
  name: string;
  isDefault: boolean;
  isWorkflow: boolean;
  type: number;
  isActive: boolean;
  created: string;
  modified: string;
  createdById: string;
  modifiedById: string;
  createdBy: string;
  modifiedBy: string;
  createdByFullName: string;
  modifiedByFullName: string;
}
