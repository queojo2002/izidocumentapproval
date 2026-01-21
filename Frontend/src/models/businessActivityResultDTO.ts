interface BusinessActivityResultTemplate {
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
  BusinessActivityResultTemplateDetails: BusinessActivityResultTemplateDetail[];
}
interface BusinessActivityResultTemplateDetail {
  id: string | null;
  uid: string;
  businessActivityResultTemplateId: string;
  index: number;
  indexCode: string;
  name: string;
  maSo: string;
  partOf: string | null;
  explanationDetailName: string | null;
  openingBalance: number;
  closingBalances: number;
  isInternalFormula: boolean;
  isBold: boolean;
  created: string;
  modified: string;
  createdById: string | null;
  modifiedById: string | null;
  createdBy: string | null;
  modifiedBy: string | null;
  createdByFullName: string | null;
  modifiedByFullName: string | null;
  businessActivityResultTemplateDetailOpeningBalanceMappings:
    | BusinessActivityResultTemplateDetailBalanceMappings[]
    | null;

  businessActivityResultTemplateDetailClosingBalanceMappings:
    | BusinessActivityResultTemplateDetailBalanceMappings[]
    | null;
  internalFormulaOpeningBalances: BusinessActivityResultTemplateDetailBalanceMappings[] | null;

  internalFormulaClosingBalances: BusinessActivityResultTemplateDetailBalanceMappings[] | null;
}
interface BusinessActivityResultTemplateDetailBalanceMappings {
  id: string | null;
  uid: string | null;
  businessActivityResultTemplateDetailId: string;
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
  reportFormula: ReportBusinessActivityResultFormula | null;
}
interface ReportBusinessActivityResultFormula {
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
interface BusinessActivityResult {
  no: number;
  id: string;
  name: string;
  note: string;
  businessActivityResultTemplateId: string;
  referenceNumber: string;
  status: string;
  filter: string;
  year: number;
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
  businessActivityResultDetails: BusinessActivityResultDetail[];
}
interface BusinessActivityResultDetail {
  id: string | null;
  BusinessActivityResultId: string;
  BusinessActivityResultTemplateDetailId: string | null;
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
  BusinessActivityResultDetailMonthlyValues: BusinessActivityResultDetailMonthly[];
}

interface BusinessActivityResultDetailMonthly {
  id: string | null;
  BusinessActivityResultDetailId: string;
  month: string;
  year: string;
  value: number;
  created: string;
  modified: string;
}
export default BusinessActivityResultTemplate;
export type {
  BusinessActivityResult,
  BusinessActivityResultDetail,
  BusinessActivityResultDetailMonthly,
  BusinessActivityResultTemplateDetail,
  BusinessActivityResultTemplateDetailBalanceMappings,
  ReportBusinessActivityResultFormula
};
