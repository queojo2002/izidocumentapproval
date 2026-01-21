export interface WorkflowStepDTO {
  id: string;
  templateId: string;
  userAssignId: string | null;
  roleAssignId: string | null;
  unitAssignId: string | null;
  stepName: string | null;
  stepOrder: number;
  status: number;
  dueDays: number | null;
  approveButton: string | null;
  rejectButton: string | null;
  requestEditButton: string | null;
  forwardButton: string | null;
  created: Date;
  modified: Date;
  createdById: string;
  modifiedById: string;
  createdBy: string;
  modifiedBy: string;
  createdByFullName: string;
  modifiedByFullName: string;
}
