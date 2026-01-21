export interface AppForwardingDTO {
  id: string;
  appId: string;
  type?: number;
  fromUserId?: string;
  toUserId?: string;
  idTableNew?: string;
  created?: Date;
  modified?: Date;
  createdById?: string;
  modifiedById?: string;
  createdBy?: string;
  modifiedBy?: string;
  createdByFullName?: string;
  modifiedByFullName?: string;
}
