import { AppDTO } from "./AppDTO";

export interface AppDataLinkConfigDTO {
  id: string;
  sourceAppId: string;
  targetAppId: string;
  createdDate: Date;
  createdBy: string;
  updatedAt: Date;
  sourceApp: AppDTO | null;
  targetApp: AppDTO | null;
}
