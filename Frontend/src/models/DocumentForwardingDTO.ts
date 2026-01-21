export interface DocumentForwardingDTO {
  id: string;
  documentId: string;
  type?: number;
  isSeen?: boolean;
  processorId?: string;
  processorCode?: string;
  processorName?: string;
  action: number;
  departmentId?: string;
  departmentCode?: string;
  departmentName?: string;
  created?: Date;
  modified?: Date;
  createdById?: string;
  modifiedById?: string;
  createdBy?: string;
  modifiedBy?: string;
  createdByFullName?: string;
  modifiedByFullName?: string;
}
