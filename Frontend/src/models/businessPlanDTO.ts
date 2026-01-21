interface BusinessPlanTemplate {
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
  businessPlanTemplateDetails: BusinessPlanTemplateDetail[];
}
interface BusinessPlanTemplateDetail {
  id: string;
  uid: string;
  khId: string | null;
  uomId: string | null;
  vatRateId: string | null;
  businessPlanTemplateId: string;
  isInternalFormula: boolean;
  index: number;
  indexCode: string;
  name: string;
  partOf: string | null;
  isBold: boolean;
  isTitle: boolean;
  isUseKh: boolean;
  isDefault: boolean;
  created: string | null;
  modified: string | null;
  createdById: string | null;
  modifiedById: string | null;
  createdBy: string | null;
  modifiedBy: string | null;
  createdByFullName: string | null;
  modifiedByFullName: string | null;
  internalFormula: BusinessPlanTemplateDetailFormulaMappings[];
  internalFormulaDTO: BusinessPlanTemplateDetailFormulaMappings[];
}
interface BusinessPlanTemplateDetailFormulaMappings {
  id: string | null;
  index: number;
  uid: string;
  businessPlanTemplateDetailId: string;
  reportFormulaId: string | null;
  reportType: number;
  operator: string;
  formulaId: string | null;
  formulaName: string | null;
  financeAccountId: string | null;
  financeAccountNo: string | null;
  financeAccountName: string | null;
  contraAccountId: string | null;
  contraAccountNo: string | null;
  contraAccountName: string | null;
  isDefault: boolean;
  created: string | null;
  modified: string | null;
  createdById: string | null;
  modifiedById: string | null;
  createdBy: string | null;
  modifiedBy: string | null;
  createdByFullName: string | null;
  modifiedByFullName: string | null;
}

interface BusinessPlan {
  no: number;
  id: string;
  businessPlanTemplateId: string;
  referenceNumber: string;
  name: string | null;
  note: string | null;
  fromDate: string | null;
  toDate: string | null;
  isBlocked: boolean | null;
  created: string | null;
  modified: string | null;
  createdById: string | null;
  modifiedById: string | null;
  createdBy: string | null;
  modifiedBy: string | null;
  createdByFullName: string | null;
  modifiedByFullName: string | null;
  businessPlanDetails: BusinessPlanDetail[];
}
interface BusinessPlanDetail {
  id: string;
  businessPlanId: string;
  businessPlanTemplateDetailId: string;
  khId: string | null;
  uomId: string | null;
  vatRateId: string | null;
  index: number;
  indexCode: string;
  name: string;
  partOf: string | null;
  isBold: boolean;
  isTitle: boolean;
  isUseKh: boolean;
  uom: string | null;
  percent: string | null;
  total: number | null;
  average: number | null;
  description: string | null;
  sddk: number | null;
  totalPlan: number | null;
  created: string;
  modified: string;
  createdById: string;
  modifiedById: string | null;
  createdBy: string;
  modifiedBy: string | null;
  createdByFullName: string;
  modifiedByFullName: string | null;
  businessPlanDetailMonthlyValues: BusinessPlanDetailMonthly[];
  internalFormulaDTO: BusinessPlanTemplateDetailFormulaMappings[];
  modifyLineIds: string[];
}
interface BusinessPlanDetailMonthly {
  id: string;
  businessPlanDetailId: string;
  month: string;
  year: string;
  value: number;
  created: string;
  modified: string;
}
export default BusinessPlanTemplate;
export type {
  BusinessPlan,
  BusinessPlanDetail,
  BusinessPlanDetailMonthly,
  BusinessPlanTemplateDetail,
  BusinessPlanTemplateDetailFormulaMappings
};
