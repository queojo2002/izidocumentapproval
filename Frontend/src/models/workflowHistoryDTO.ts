export interface WorkflowHistoryDTO {
  id: string;
  currentStepId: string;
  workFlowInstanceId: string;
  userAssignmentId: string | null;
  userId: string | null;
  action: string | null;
  note: string | null;
  message: string | null;
  round: number;
  isCompleted: boolean;
  isTerminated: boolean;
  isRequestToChange: boolean;
  isAssignment: boolean;
  IsSendForward: boolean;
  created: Date;
  modified: Date;
  createdById: string;
  modifiedById: string;
  createdBy: string;
  modifiedBy: string;
  createdByFullName: string;
  modifiedByFullName: string;
}

export interface WorkflowHistoryStepDTO {
  id: string;
  round: number;
  stepId: string;
  action: string;
  createdDate: Date;
  approvedAt: Date;
  userId: number;
  isCompleted: boolean;
  isTerminated: boolean;
  isRequestToChange: boolean;
  isAssignment: boolean;
  userAssignmentId: string;
}
