export interface GeneralJournalTypeDTO {
  id: string;
  code?: string | null;
  name?: string | null;
  isDeleted?: boolean | null;
  created: Date;
  modified?: Date | null;
  createdById?: string | null;
  modifiedById?: string | null;
  createdBy?: string | null;
  modifiedBy?: string | null;
  createdByFullName?: string | null;
  modifiedByFullName?: string | null;
}
