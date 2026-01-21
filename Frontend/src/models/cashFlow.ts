export interface CashFlowTemplate {
  no: number;
  id: string;
  name: string;
  note: string;
  isDefault: boolean;
  created: string;
  modified: string;
  createdById: string;
  modifiedById: string | null;
  createdBy: string;
  modifiedBy: string | null;
  createdByFullName: string;
  modifiedByFullName: string | null;
  cashFlowTemplateDetails: CashFlowTemplateDetail[];
}
export interface CashFlowTemplateDetail {
  id: string;
  uid: string;
  cashFlowTemplateId: string;
  index: number;
  indexCode: string;
  name: string;
  maSo: string;
  partOf: string | null;
  explanationDetailName: string | null;
  currentYearBalance: number | null;
  previousYearBalance: number | null;
  isInternalFormula: boolean | null;
  isBold: boolean;
  created: string;
  modified: string;
  createdById: string | null;
  modifiedById: string | null;
  createdBy: string | null;
  modifiedBy: string | null;
  createdByFullName: string | null;
  modifiedByFullName: string | null;
  cashFlowTemplateDetailCurrentYearBalanceMappings: CashFlowTemplateDetailBalanceMappings[] | null;
  cashFlowTemplateDetailPreviousYearBalanceMappings: CashFlowTemplateDetailBalanceMappings[] | null;
  internalFormulaCurrentYearBalances: CashFlowTemplateDetailBalanceMappings[] | null;
  internalFormulaPreviousYearBalances: CashFlowTemplateDetailBalanceMappings[] | null;
}
export interface CashFlowTemplateDetailBalanceMappings {
  id: string | null;
  uid: string | null;
  cashFlowTemplateDetailId: string;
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
  financeGroupAccountNo: string;
  contraGroupAccountNo: string;
  isDefault: boolean;
  created: string;
  modified: string;
  createdById: string;
  modifiedById: string | null;
  createdBy: string;
  modifiedBy: string | null;
  createdByFullName: string;
  modifiedByFullName: string | null;
  reportFormula: ReportCashFlowFormula | null;
}
export interface ReportCashFlowFormula {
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
  financeGroupAccountNo: string;
  contraGroupAccountNo: string;
  isEdit: boolean;
}
export interface CashFlow {
  no: number;
  id: string;
  referenceNumber: string;
  year: number;
  status: string;
  filter: string;
  companyId: string;
  name: string;
  note: string;
  cashFlowTemplateId: string;
  fromDate: string;
  toDate: string;
  created: string;
  modified: string;
  createdById: string;
  modifiedById: string | null;
  createdBy: string;
  modifiedBy: string | null;
  createdByFullName: string;
  modifiedByFullName: string | null;
  fileName: string;
  cashFlowDetails: CashFlowDetail[];
}
export interface CashFlowDetail {
  id: string;
  cashFlowId: string;
  cashFlowTemplateDetailId: string | null;
  index: number;
  indexCode: string;
  name: string;
  partOf: string | null;
  isBold: boolean;
  uom: string | null;
  percent: string | null;
  total: string | null;
  average: string | null;
  description: string | null;
  sddk: string | null;
  totalPlan: string | null;
  created: string;
  modified: string;
  createdById: string;
  modifiedById: string | null;
  createdBy: string;
  modifiedBy: string | null;
  createdByFullName: string;
  modifiedByFullName: string | null;
  cashFlowDetailMonthlyValues: CashFlowDetailMonthly[];
}

export interface CashFlowDetailMonthly {
  id: string;
  cashFlowDetailId: string;
  month: string;
  year: string;
  value: number;
  created: string;
  modified: string;
}
