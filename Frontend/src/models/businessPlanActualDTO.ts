interface BusinessPlanActual {
  no: number;
  id: string;
  businessPlanTemplateId: string;
  name: string;
  referenceNumber: string;
  note: string;
  companyId: string;
  fromDate: string;
  toDate: string;
  isBlocked: boolean;
  isDeleted: boolean;
  created: string;
  modified: string;
  createdById: string;
  modifiedById: string | null;
  createdBy: string;
  modifiedBy: string | null;
  createdByFullName: string;
  modifiedByFullName: string | null;
  businessPlanActualDetails: BusinessPlanActualDetail[];
  businessPlanActualMappings: BusinessPlanActualMapping[];
}
interface BusinessPlanActualDetail {
  id: string;
  businessPlanActualId: string;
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
  businessPlanActualDetailMonthlyValues: BusinessPlanActualDetailMonthlyValues[];
}
interface BusinessPlanActualDetailMonthlyValues {
  id: string | null;
  businessPlanActualDetailId: string;
  month: string;
  year: string;
  title: string;
  value: number;
  index: number;
  created: string;
  modified: string;
}

interface BusinessPlanActualMapping {
  id: string;
  businessPlanActualId: string;
  businessPlanId: string;
}

export default BusinessPlanActual;
export type { BusinessPlanActualDetail, BusinessPlanActualMapping };
