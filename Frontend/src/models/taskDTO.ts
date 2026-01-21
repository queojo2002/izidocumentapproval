import { DocumentsInternalTextDTO } from "./documentsInternalTextDTO";

interface TaskManagement {
  id: string;
  parentTaskId: string | null;
  name: string;
  referenceNumber: string;
  processorId: string | null;
  processorCode: string | null;
  processorName: string | null;
  mainAssigneeId: string | null;
  documentId: string;
  idDocumentInternal: string | null;
  appId: string | null;
  appCode: string | null;
  itemId: string | null;
  referenceCode: string | null;
  documentReferenceNumber: string | null;
  type: number | 1;
  criticalLevel: number;
  classifyId: string | null;
  hour: number | 0;
  percentCompleted: number;
  content: string;
  fromDate: any;
  toDate: any;
  isReportRequest: boolean | null;
  isSendMail: boolean | null;
  status: string;
  statusActionApp?: number | null;
  created: string;
  modified: string;
  createdById: string;
  modifiedById: string;
  createdBy: string;
  modifiedBy: string;
  createdByFullName: string;
  modifiedByFullName: string;
  attachmentFileIds: string[];
  taskDepartmentMappings: TaskDepartmentMapping[];
  children: TaskManagement[] | [];
  taskExtends: TaskExtendData[];
  taskAttachmentMappings: TaskAttachmentMapping[];
  documentsInternalText: DocumentsInternalTextDTO | null;
  taskRoles: string[];
  scale: number;
}

interface TaskDepartmentMapping {
  id: string;
  departmentId: string;
  departmentCode: string;
  departmentName: string;
  userId: string;
  userName: string;
  fullName: string;
  taskManagementId: string;
  isProcessed: boolean;
  isCoordinated: boolean;
  isViewed: boolean | null;
  created: string;
  modified: string;
  createdById: string;
  modifiedById: string | null;
  createdBy: string;
  modifiedBy: string | null;
  createdByFullName: string;
  modifiedByFullName: string | null;
}

interface TaskAttachmentMapping {
  id: string;
  taskManagementMappingId: string;
  attachmentFileId: string;
  fileName: string;
  fileDisplayName: string;
  fileUniqueName: string;
  size: number;
  type: string;
  extension: string;
  description: string | null;
}

interface AssignTask {
  parentTaskId: string;
  processorId: string;
  name: string | null;
  type: number | null;
  criticalLevel: number;
  taskDepartmentMappings: TaskDepartmentMapping[];
  content: string | null;
  fromDate: string | null;
  toDate: string | null;
  hour: number | null;
  classifyId: string | null;
  attachmentFileIds: string[];
}

interface ExtendTask {
  taskManagementId: string;
  toDate: string;
  note: string;
  numberOfDaysIncurred: number;
  attachmentFileIds: string[];
}

interface TaskExtendApprove {
  taskManagementId: string;
  approverExtendToDate: string;
  approverNote: string;
  isApproved: boolean;
}
interface TaskExtendData {
  id: string;
  taskManagementId: string;
  toDate: string;
  note: string;
  numberOfDaysIncurred: number;
  assignToUserId: string;
  isApproved: boolean;
  isCompleted: boolean;
  created: string;
  modified: string;
  createdById: string;
  modifiedById: string | null;
  createdBy: string;
  modifiedBy: string | null;
  createdByFullName: string;
  modifiedByFullName: string | null;
  taskExtendAttachmentMappings: TaskAttachmentMapping[];
}
interface TaskHistories {
  id: string;
  taskManagementId: string;
  type: string;
  status: string;
  extendToDate: string;
  percentCompleted: number;
  note: string | null;
  created: string;
  modified: string;
  createdById: string;
  modifiedById: string | null;
  createdBy: string;
  modifiedBy: string | null;
  createdByFullName: string;
  modifiedByFullName: string | null;
}
interface TaskUserTaskMappingsProps {
  mappings: TaskDepartmentMapping[];
  size: string;
}
export default TaskManagement;
export type {
  AssignTask,
  ExtendTask,
  TaskAttachmentMapping,
  TaskDepartmentMapping,
  TaskExtendApprove,
  TaskExtendData,
  TaskHistories,
  TaskUserTaskMappingsProps
};
