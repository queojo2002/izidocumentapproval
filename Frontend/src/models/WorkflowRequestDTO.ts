export interface WorkflowRequestDTO {
  idWorkflowTemplate?: string;
  idDocument: string;
  type: number;
  approverId?: string;
  comment: string;
}
