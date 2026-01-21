export interface AppForwardingLogDTO {
  id: string;
  appId: string;
  createdAt: Date;
  updatedAt: Date;
  action: string;
  userName: string;
  description: string;
  userId: string;
}
