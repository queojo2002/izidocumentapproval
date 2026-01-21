interface FinanceCode {
  no: number;
  id: string;
  code: string;
  name: string;
  note: string;
  financeAccountId: string;
  financeAccountNo: string;
  financeAccountName: string;
  fullInfo: string;
  created: string;
  modified: string;
  createdById: string;
  modifiedById: string;
  createdByFullName: string;
  modifiedByFullName: string;
}

interface FinancialCodeUpSert {
  id: string;
  code: string;
  name: string;
  note: string;
  financialAccountId: string;
}
export default FinanceCode;
export type { FinancialCodeUpSert };
