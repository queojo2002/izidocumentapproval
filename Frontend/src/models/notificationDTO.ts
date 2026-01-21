import { DocumentDTO } from "~/models/documentDTO";
import { DocumentsInternalTextDTO } from "~/models/documentsInternalTextDTO";
import { DocumentsOutgoingTextDTO } from "~/models/documentsOutgoingTextDTO";
import TaskManagement from "~/models/taskDTO";

export interface NotificationDTO {
  id: string;
  appId?: string;
  itemId?: string;
  documentIncomingTextId?: string;
  documentInternalTextId?: string;
  documentOutgoingTextId?: string;
  taskManagementId?: string;
  workflowInstanceId?: string;
  workflowDocumentInstanceId?: string;
  userId: string;
  title: string;
  mainContent: string | null;
  senderId: string;
  url: string;
  isRead: boolean;
  status?: number;
  statusActionApp?: number;
  createdDate: Date | null;
  readDate: Date | null;
  taskManagement?: TaskManagement;
  documentsIncomingText?: DocumentDTO;
  documentsInternalText?: DocumentsInternalTextDTO;
  documentsOutgoingText?: DocumentsOutgoingTextDTO;
}
