import { AnalystDTO } from "./AnalystDTO";
import { WorkflowStepDTO } from "./workflowStepDTO";

export interface AppDTO {
  id: string;
  appName: string;
  appCode: string;
  prefix: string;
  description: string;
  status: number;
  hasAttachment: boolean;
  hasWorkflowConfig: boolean;
  isAllowSelectDataWhenLinked: boolean;
  isAllowAddFileWhenInWorkflow: boolean;
  type: number; // 1: App, 2: Category, 3: Detail
  createdBy: string;
  createdDate: Date;
  updatedAt: Date;
  isDeleted: boolean;
  workflowTemplateId: string | null;
  isWorkflowConfigured: boolean | null;
  isBlockPage: boolean;
  isMapping: boolean;
  url: string;
}

export interface AppCustomDTO {
  app: AppDTO;
  analyst: AnalystDTO;
  workflowStep: WorkflowStepDTO[];
}
