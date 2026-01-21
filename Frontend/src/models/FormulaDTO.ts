interface FormulaDTO {
  id: string;
  name?: string | null;
  reportType?: string | null;
  description?: string | null;
  created: Date;
  modified: Date;
}
interface CreateUpdateFormula {
  id?: string;
  name: string;
  reportType: number;
  description: string;
}
interface ReportFormula {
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
interface InternalFormula {
  id?: string;
  accountingBalanceSheetTemplateId: string;
  type: number;
  index: number;
  indexCode: string;
  fullFormula: string;
}
export default FormulaDTO;
export type { CreateUpdateFormula, InternalFormula, ReportFormula };
