import AccountFinance from "./accountFinance";

export interface GeneralJournalDetailDTO {
  id: string;
  generalJournalId: string;
  departmentId?: string | null;
  dateOfPeriod: Date;
  documentNo?: string | null;
  documentDate: Date;
  description?: string | null;
  debitAccountId?: string | null;
  creditAccountId?: string | null;
  amount: number;
  khId?: string | null;
  isDeleted?: boolean | null;
  created?: string | Date | null;
  modified?: string | Date | null;
  createdById?: string | null;
  modifiedById?: string | null;
  createdBy?: string | null;
  modifiedBy?: string | null;
  createdByFullName?: string | null;
  modifiedByFullName?: string | null;
  objectMasterId?: string | null;
  typeId?: string | null;
  debitAccount: AccountFinance | null;
  creditAccount: AccountFinance | null;
  isEdit: boolean;
}
