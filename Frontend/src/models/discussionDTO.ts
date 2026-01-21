export interface DiscussionDTO {
  id: string;
  parentDiscussionId: string | null;
  message: string | null;
  created: Date | null;
  modified: Date | null;
  createdById: string | null;
  modifiedById: string | null;
  createdBy: string | null;
  modifiedBy: string | null;
  createdByFullName: string | null;
  modifiedByFullName: string | null;
  idDocument: string | null;
}
