export interface MenuDTO {
  id: string;
  appId: string | null;
  analystId: string | null;
  menuName: string;
  name: string;
  code: string;
  parentId: string | null;
  isDeleted: boolean | null;
  created: Date;
  modified: Date;
  createdBy: string;
  modifiedBy: string;
  createdById: string;
  modifiedById: string;
  createdByFullName: string;
  modifiedByFullName: string;
  location: string | null;
  groupId: string | null;
  url: string;
  iconUrl: string | null;
  vn_Name: string | null;
  isActivated: number;
  children: MenuDTO[];
}
