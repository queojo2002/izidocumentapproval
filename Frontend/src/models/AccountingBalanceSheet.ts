import FinanceCode from "./finance-code";

interface AccountingBalanceSheet {
  id: string;
  uid: string;
  referenceNumber: string;
  year: number;
  filter: string;
  companyId: string;
  name: string;
  templateNo: string;
  currencyUnit: string;
  status: string;
  accountingBalanceSheetTemplateId: string;
  isDeleted: boolean;
  created: string;
  modified: string;
  createdById: string;
  modifiedById: string;
  createdBy: string;
  modifiedBy: string;
  createdByFullName: string;
  modifiedByFullName: string;
  accountingBalanceSheetDetails: AccountingBalanceSheetDetail[];
  accountingBalanceSheetTemplate: AccountingBalanceSheetTemplate;
  templateId: string | null;
  fileName: string;
}
interface AccountingBalanceSheetDetail {
  id: string;
  accountingBalanceSheetId: string;
  accountingBalanceSheetDetailParentId: string;
  index: number;
  type: string;
  indexName: string;
  asset: string;
  explanationDetailName: string;
  maso: string;
  financialCodeId: string;
  financialCodeName: string;
  explanationDetailId: string;
  endOfYearAmount: number;
  beginOfYearAmount: number;
  isDeleted: boolean;
  created: string;
  modified: string;
  createdById: string;
  modifiedById: string;
  createdBy: string;
  modifiedBy: string;
  createdByFullName: string;
  modifiedByFullName: string;
  accountingBalanceSheetDetailParent: AccountingBalanceSheetDetail;
  explanationDetail: AccountingBalanceSheetDetail;
  financialCode: FinanceCode;
}
interface AccountingBalanceSheetTemplate {
  no: number;
  id: string;
  currencyUnit: string;
  name: string;
  isDefault: boolean;
  created: string;
  modified: string;
  createdById: string;
  modifiedById: string | null;
  createdBy: string;
  modifiedBy: string | null;
  createdByFullName: string;
  modifiedByFullName: string | null;
  accountingBalanceSheetTemplateDetails: AccountingBalanceSheetTemplateDetail[] | null;
  formula: ReportAccountingBalanceSheetFormula[] | null;
}
interface AccountingBalanceSheetTemplateDetail {
  id: string | null;
  uid: string | null;
  accountingBalanceSheetTemplateId: string;
  type: string;
  index: number;
  indexCode: string;
  openingBalance: string;
  closingBalances: string;
  name: string;
  maSo: string;
  explanationDetailName: string;
  partOf: string;
  isBold: boolean;
  isDefault: boolean;
  isInternalFormula: boolean;
  created: string;
  modified: string;
  createdById: string;
  modifiedById: string | null;
  createdBy: string;
  modifiedBy: string | null;
  createdByFullName: string;
  modifiedByFullName: string | null;
  accountingBalanceSheetTemplateDetailClosingBalanceMappings:
    | AccountingBalanceSheetTemplateDetailBalanceMappings[]
    | null;
  accountingBalanceSheetTemplateDetailOpeningBalanceMappings:
    | AccountingBalanceSheetTemplateDetailBalanceMappings[]
    | null;
}
interface AccountingBalanceSheetTemplateDetailBalanceMappings {
  id: string | null;
  uid: string | null;
  accountingBalanceSheetTemplateDetailId: string;
  reportFormulaId: string | null;
  reportType: number;
  operator: string;
  formulaId: string | null;
  index: number;
  formulaName: string;
  description: string;
  financeAccountId: string | null;
  financeAccountNo: string;
  financeAccountName: string;
  contraAccountId: string | null;
  contraAccountNo: string;
  contraAccountName: string;
  isDefault: boolean;
  created: string;
  modified: string;
  createdById: string;
  modifiedById: string | null;
  createdBy: string;
  modifiedBy: string | null;
  createdByFullName: string;
  modifiedByFullName: string | null;
  reportFormula: ReportAccountingBalanceSheetFormula | null;
}
interface ReportAccountingBalanceSheetFormula {
  accountingBalanceSheetTemplateDetailId: string;
  id: string;
  uid: string;
  name: string;
  index: number;
  reportType: number;
  operator: string;
  description: string;
  formulaId: string;
  financeAccountId: string;
  financeAccountNo: string;
  financeAccountName: string;
  contraAccountId: string;
  contraAccountNo: string;
  contraAccountName: string;
  isEdit: boolean;
}

export default AccountingBalanceSheet;
export type {
  AccountingBalanceSheet,
  AccountingBalanceSheetDetail,
  AccountingBalanceSheetTemplate,
  AccountingBalanceSheetTemplateDetail,
  AccountingBalanceSheetTemplateDetailBalanceMappings,
  ReportAccountingBalanceSheetFormula
};
