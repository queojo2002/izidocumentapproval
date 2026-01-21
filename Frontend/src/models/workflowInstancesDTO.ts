export interface WorkflowInstancesDTO {
  id: string;
  currentStepId: string;
  templateId: string;
  itemId: string;
  userId: string;
  appId: string | null;
  instancesName: string | null;
  instancesCode: string | null;
  message: string | null;
  status: number;
  isCompleted: boolean;
  isTerminated: boolean;
  isRequestToChange: boolean;
  isAssignment: boolean;
  approvalDate: Date;
  created: Date;
  modified: Date;
  createdById: string;
  modifiedById: string;
  createdBy: string;
  modifiedBy: string;
  createdByFullName: string;
  modifiedByFullName: string;
}
