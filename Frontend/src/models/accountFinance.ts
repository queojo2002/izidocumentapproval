interface AccountFinance {
  isEdit: any;
  no: number;
  id: string | null;
  parentFinanceAccountId: string | null;
  accountNo: string;
  accountName: string;
  description: string | null;
  created: string | null;
  modified: string | null;
  createdById: string;
  modifiedById: string;
  createdBy: string;
  modifiedBy: string;
  createdByFullName: string;
  modifiedByFullName: string;
  children: AccountFinance[];
}

export default AccountFinance;
