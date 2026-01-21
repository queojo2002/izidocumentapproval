import { AppFieldDTO } from "./AppFieldDTO";

export interface AppFieldSectionDTO {
  id: string;
  appId: string;
  name: string;
  sort: number;
  description?: string;
  fields?: AppFieldDTO[];
}
