export interface ReceivingDepartmentDocumentDTO {
  id: string;
  departmentId: string;
  documentId: string;
  status?: string;
  created: Date | null;
  modified: Date | null;
}
