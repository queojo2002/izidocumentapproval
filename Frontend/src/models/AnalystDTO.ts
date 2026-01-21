export interface AnalystDTO {
  id: string;
  appId: string;
  analystName: string;
  analystCode: string;
  description: string;
  type: AnalystType;
  status: number;
  createdBy: string;
  updatedBy: string;
  createdDate: Date;
  updatedAt: Date;
}

export enum AnalystType {
  REPORT = 1,
  DASHBOARD = 2
}
