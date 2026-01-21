import AccountFinance from "./accountFinance";

interface GeneralJournalDetail {
  no: number;
  id: string;
  uid: string;
  generalJournalId: string;
  dateOfPeriod: string;
  documentNo: string;
  documentDate: string;
  description: string;
  debitAccountId: string;
  creditAccountId: string;
  amount: number;
  created: string;
  modified: string;
  createdById: string;
  modifiedById: string;
  createdBy: string;
  modifiedBy: string;
  createdByFullName: string;
  modifiedByFullName: string;
  debitAccount: AccountFinance | null;
  creditAccount: AccountFinance | null;
  isEdit: boolean;
}

interface GeneralJournalDetailRequest {
  no: number;
  id: string | null;
  uid: string | null;
  documentNo: string;
  generalJournalId: string;
  documentDate: string;
  dateOfPeriod: string;
  description: string;
  debitAccountId: string;
  creditAccountId: string;
  amount: number;
  isEdit: boolean;
}

interface GeneralJournal {
  id: string;
  companyId: string;
  KhId: string;
  companyName: string;
  year: string;
  dateOfPeriod: string;
  documentNo: string;
  documentDate: string;
  description: string;
  totalAmount: number;
  vatpercent: number;
  created: string;
  modified: string;
  createdById: string;
  modifiedById: string;
  createdBy: string;
  modifiedBy: string;
  createdByFullName: string;
  modifiedByFullName: string;
  generalJournalDetails: GeneralJournalDetail[];
}

interface GeneralJournalRequest {
  id: string | null;
  khId: string;
  year: string;
  dateOfPeriod: string | null;
  documentNo: string;
  documentDate: string | null;
  description: string;
  totalAmount: number;
  vatpercent: number;
  generalJournalDetails: GeneralJournalDetailRequest[];
  isEdit: boolean;
}

interface SearchGeneralJournalDetailArgs {
  pageSize: number;
  pageNumber: number;
  departmentId: string | null;
  objectMasterId: string | null;
  fromDateOfPeriod: string | null;
  toDateOfPeriod: string | null;
  fromDocumentDate: string | null;
  toDocumentDate: string | null;
  documentNo: string | null;
  debitAccounts: string | null;
  creditAccounts: string | null;
}

export default GeneralJournal;
export type {
  GeneralJournalDetail,
  GeneralJournalDetailRequest,
  GeneralJournalRequest,
  SearchGeneralJournalDetailArgs
};
