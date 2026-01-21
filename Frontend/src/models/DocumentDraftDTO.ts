export interface DocumentDraftDTO {
  id: string;
  type: number;
  referenceNumber?: string;
  name?: string;
  issueDate?: Date;
  expectedDate?: Date;
  registryId?: string;
  status?: string;
  documentTypeId?: string;
  arrivalNumber?: string;
  arrivalDate?: Date;
  isDirect?: boolean;
  isEmail?: boolean;
  isFax?: boolean;
  isPostOffice?: boolean;
  sentBy?: string;
  sendingDepartmentId?: string;
  sendingDepartmentCode?: string;
  sendingDepartmentName?: string;
  sendingOtherDepartment?: string;
  documentDate?: Date;
  securityLevelId?: string;
  urgencyLevelId?: string;
  banBo?: number;
  pageCount?: number;
  description?: string;
  profileId?: string;
  createFromDocumentId?: string;
  isDeleted?: boolean;
  created?: Date;
  modified?: Date;
  createdById?: string;
  modifiedById?: string;
  createdBy?: string;
  modifiedBy?: string;
  createdByFullName?: string;
  modifiedByFullName?: string;
  ReceivingDepartments?: string[];
  requestedUserIds?: string;
}

export interface KeyWordDTO {
  id: string;
  KeyWord: string;
}
