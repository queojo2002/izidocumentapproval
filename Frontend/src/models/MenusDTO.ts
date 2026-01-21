export interface MenusDTO {
  id: string;
  Code: string;
  name?: string;
  ParentId: string;
  IsDeleted: boolean;
  Created: Date;
  Modified: Date;
  CreatedById: string;
  ModifiedById: string;
  CreatedBy: string;
  ModifiedBy: string;
  CreatedByFullName: string;
  ModifiedByFullName: string;
  Location: number;
  GroupId: string;
  Url: string;
  IconUrl: string;
  Vn_Name: string;
  IsActivated: boolean;
}
