export interface FinancialAccountDTO {
  no: number;
  id: string;
  parentFinanceAccountId: string | null;
  accountNo: string;
  accountName: string;
  description: string | null;
  created: Date | null;
  modified: Date | null;
  createdById: string | null;
  modifiedById: string | null;
  createdBy: string | null;
  modifiedBy: string | null;
  createdByFullName: string | null;
  modifiedByFullName: string | null;
  children?: FinancialAccountDTO[];
}
