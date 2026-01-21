export interface SearchDocumentRequest {
  registryId?: string | null;
  referenceNumber?: string | null;
  arrivalNumber?: string | null;
  documentTypeId?: string | null;
  profileId?: string | null;
  securityLevelId?: string | null;
  urgencyLevelId?: string | null;
  banBo?: number | null | undefined;
  arrivalDateFrom?: Date | null;
  arrivalDateTo?: Date | null;
  type?: number;
  receivingDepartments?: string[] | null;
}
