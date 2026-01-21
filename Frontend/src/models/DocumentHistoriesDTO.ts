export interface DocumentHistoriesDTO {
  id: string;
  documentId?: string;
  createById?: string;
  action?: string;
  created?: Date;
  modified?: Date;
  note?: string;
}
