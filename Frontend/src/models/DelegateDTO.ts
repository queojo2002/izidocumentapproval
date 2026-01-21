export interface DelegateDTO {
  id: string;
  appId: string | null;

  fromUserId: string;
  toUserId: string;

  fromDate: string | null;
  toDate: string | null;

  created: string | null;
  modified: string | null;

  createdById: string | null;
  modifiedById: string | null;

  createdBy: string | null;
  modifiedBy: string | null;

  createdByFullName: string | null;
  modifiedByFullName: string | null;
}
