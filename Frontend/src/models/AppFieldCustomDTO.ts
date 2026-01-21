import { AppDTO } from "./AppDTO";
import { AppFieldDTO } from "./AppFieldDTO";
import { AppFieldSectionDTO } from "./AppFieldSectionDTO";

export interface AppFieldCustomDTO {
  app: AppDTO;
  appFields: AppFieldDTO[];
  appFieldsWithSections: AppFieldWithSectionDTO[];
  data: Record<string, any>[];
  listRoleAccept?: UnitAndRoleCustomDTO[];
}

export interface UnitAndRoleCustomDTO {
  unitId: string;
  roleId: string;
}

export interface AppFieldWithSectionDTO {
  appFieldSection: AppFieldSectionDTO;
  appFields: AppFieldDTO[];
}

export interface AppTaskStatisticsDTO {
  totalCount: number;
  processingCount: number;
  completedCount: number;
  rejectedCount: number;
  items: any[];
}
