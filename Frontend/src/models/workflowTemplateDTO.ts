export interface WorkflowTemplateDTO {
  id: string;
  workflowName: string | null;
  workflowCode: string;
  order: number;
  status: number | null;
  freedom: boolean;
  startButton: string;
  finalButton: string;
  created: Date;
  modified: Date;
  createdById: string;
  modifiedById: string;
  createdBy: string;
  modifiedBy: string;
  createdByFullName: string;
  modifiedByFullName: string;
}
