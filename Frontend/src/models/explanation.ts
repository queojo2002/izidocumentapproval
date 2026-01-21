import { ReportFormula } from "./FormulaDTO";

interface ExplanationInterface {
  id: string;
  referenceNumber: string;
  year: number;
  filter: string;
  name: string;
  status: string;
  explanationId: string;
  isDeleted: boolean;
  created: string;
  modified: string;
  createdById: string;
  modifiedById: string;
  createdBy: string;
  modifiedBy: string;
  createdByFullName: string;
  modifiedByFullName: string;
  children?: ExplanationInterface[];
}
interface ExplanationDetail {
  id: string;
  accountingBalanceSheetId: string;
  type: string;
  indexCode?: string;
  index: number;
  indexName?: string;
  name?: string;
  maSo?: string;
  isDeleted?: boolean;
  created?: string;
  modified?: string;
  createdById?: string;
  modifiedById?: string;
  createdBy?: string;
  modifiedBy?: string;
  createdByFullName?: string;
  modifiedByFullName?: string;
  totalExplAddInfMoneyStartOfYearAmount: number;
  totalExplAddInfMoneyEndOfYearAmount: number;
}

interface ExplanationTemplate {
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
}
export interface SubTableRow {
  key: string;
  [col: string]: any;
}
interface ExplanationInterfaceDetail {
  id: string;
  parentId: string;
  index: number;
  targetName: string;
  indexName: string;
  explanationId: string;
  isDeleted: boolean;
  created: string;
  modified: string;
  createdById: string;
  modifiedById: string;
  createdBy: string;
  modifiedBy: string;
  createdByFullName: string;
  modifiedByFullName: string;
  explanationTemplateDetailAdditionalInformationMoney: any[];
  explanationTemplateDetailAdditionalInformationTradingSecurity: any[];
  totalExplAddInfMoneyStartOfYearAmount: number;
  totalExplAddInfMoneyEndOfYearAmount: number;
  children: ExplanationInterfaceDetail[];
}

interface ExplanationTemplateDetail {
  id: string | null;
  idParent: string | null;
  idExplanationTemplate: string | null;
  uid: string | null;
  type: string | null;
  index: number;
  indexCode: string;
  name: string;
  description: string;
  maSo: string;
  explanationDetailName: string;
  partOf: string;
  isitali: boolean;
  isBold: boolean;
  isDefault: boolean;
  created: string;
  modified: string;
  createdById: string | null;
  modifiedById: string | null;
  createdBy: string;
  modifiedBy: string;
  createdByFullName: string;
  modifiedByFullName: string;
  rowType: string | null;
  subTable: SubTableRow[] | null;
  children?: ExplanationTemplateDetail[];
}

interface ExplanationTemplateMapping {
  id: string | null;
  idReport: string | null;
  idParent: string | null;
  idExplanationTemplate: string | null;
  uid: string | null;
  type: string | null;
  index: number;
  indexCode: string;
  name: string;
  description: string;
  maSo: string;
  explanationDetailName: string;
  partOf: string;
  isBold: boolean;
  isDefault: boolean;
  created: string;
  modified: string;
  createdById: string | null;
  modifiedById: string | null;
  createdBy: string;
  modifiedBy: string;
  createdByFullName: string;
  modifiedByFullName: string;
  rowType: string | null;
  subTable: SubTableRow[] | null;
  children?: ExplanationTemplateMapping[];
}
interface ExplanationTemplate61TienBalanceMappings {
  id: string | null;
  uid: string;
  fetemplate61TienId: string;
  reportFormulaId: string;
  index: number;
  operator: string;
  name: string;
  description: string;
  openingBalance: string;
  isDefault: boolean;
  created: string;
  modified: string;
  createdById: string;
  modifiedById: string;
  createdBy: string;
  modifiedBy: string;
  createdByFullName: string;
  modifiedByFullName: string;
  reportFormula: ReportFormula | undefined;
  formulaId: string;
  formulaName: string;
  financeAccountId: string | null;
  financeAccountNo: string;
  financeAccountName: string;
  contraAccountId: string | null;
  contraAccountNo: string;
  contraAccountName: string;
}

export default ExplanationInterface;
export type {
  ExplanationDetail,
  ExplanationInterfaceDetail,
  ExplanationTemplate,
  ExplanationTemplate61TienBalanceMappings,
  ExplanationTemplateDetail,
  ExplanationTemplateMapping
};
