import { RoleDto } from "@models/roleDTO";
import { UserRoleDTO } from "~/models/userRoleDto";

export interface UserDTO {
  id: string;
  fullName: string;
  birthDay: string;
  description: string;
  password: string;
  email: string;
  phone: string;
  userTypeId?: string;
  address: string;
  status: number;
  createdDate: Date;
  userCode: string;
  userName: string;
  isLocked: boolean;
  isDeleted: boolean;
  unitId: string;
  isActive: boolean;
  createdBy: string;
  activeCode: string;
  avatar: string;
  refreshToken: string;
  positions: string;
  workflowMessage: string;
  roles: RoleDto[];

  roleList: RoleDto[] | null;
  userTypeList: string[] | null;
  userUnitList: string[] | null;
}
export interface userUnitList {
  id: string;
  unitName: string;
  parentId: string | null;
  unitCode?: string;
  isHeadCount?: boolean;
}

export interface UserResponse {
  data: UserDTO;
  roleList: UserRoleDTO[];
  isAdmin: boolean;
}
