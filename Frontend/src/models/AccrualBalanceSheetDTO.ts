export interface AccrualBalanceSheetDTO {
  id: string;
  no: number;
  referenceNumber: string;
  name: string;
  year: number;
  companyId: string | null;
  companyName: string | null;
  status: string;
  filter: string;
  totalOpeningDebitBalance: number | null;
  totalOpeningCreditBalance: number | null;
  totalDebitBalanceDuringPeriod: number | null;
  totalCreditBalanceDuringPeriod: number | null;
  totalClosingDebitBalance: number | null;
  totalClosingCreditBalance: number | null;
  created: string;
  modified: string;
  createdById: string;
  modifiedById: string | null;
  createdBy: string;
  modifiedBy: string | null;
  createdByFullName: string;
  modifiedByFullName: string | null;
  fileName: string;
  accrualBalanceSheetDetails: AccrualBalanceSheetDetail[];
}
export interface AccrualBalanceSheetDetail {
  id: string;
  financeAccountId: string;
  parentFinanceAccountId: string | null;
  accountNo: string;
  accountName: string;
  description: string | null;
  openingDebitBalance: number | null;
  openingCreditBalance: number | null;
  debitBalanceDuringPeriod: number | null;
  creditBalanceDuringPeriod: number | null;
  closingDebitBalance: number | null;
  closingCreditBalance: number | null;
}
