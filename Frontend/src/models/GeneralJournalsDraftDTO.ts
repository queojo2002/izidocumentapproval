import { GeneralJournalDraftDetailDTO } from "./GeneralJournalDraftDetailDTO";

export interface GeneralJournalsDraftDTO {
  id: string;
  departmentId?: string;
  dateOfPeriod: string;
  documentNo: string;
  documentDate: string;
  description: string;
  totalAmount: number;
  vatPercent: number;
  khId: string;
  isDeleted: boolean;
  created: string;
  modified: string;
  createdById: string;
  modifiedById: string;
  createdBy: string;
  modifiedBy: string;
  createdByFullName: string;
  modifiedByFullName: string;
  appId?: string | null;
  status?: number | null;
  generalJournalDraftrDetails: GeneralJournalDraftDetailDTO[];
}
export interface GeneralJournalDraftRequest {
  id: string | null;
  khId: string;
  year: string;
  dateOfPeriod: string | null;
  documentNo: string;
  documentDate: string | null;
  description: string;
  totalAmount: number;
  vatpercent: number;
  generalJournalDraftrDetails: GeneralJournalDraftDetailRequest[];
  isEdit: boolean;
}

export interface GeneralJournalDraftDetailRequest {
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
  interfaceType?: string | null;
  isEdit: boolean;
}
