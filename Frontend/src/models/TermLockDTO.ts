export interface TermLockDTO {
  id: string;
  name?: string | null;
  description?: string | null;
  fromDate: Date;
  toDate: Date;
  fillter?: string | null;
  isLock?: boolean | null;
  isDelete?: boolean | null;
  created: Date;
  modified: Date;
  createdById?: string | null;
  modifiedById?: string | null;
  createdBy?: string | null;
  modifiedBy?: string | null;
  createdByFullName?: string | null;
  modifiedByFullName?: string | null;
}
