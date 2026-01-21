export interface EvaluationsConsolidationAndTransfer {
  id: string;
  idUser: string | null;
  nameEvaluationsConsolidationAndTransfer: string | null;
  createdDate: Date | null;
  status: number | null;
}

export interface EvaluationsConsolidationAndTransferCustom extends EvaluationsConsolidationAndTransfer {
  listIdEvaluations: string[] | null;
}
