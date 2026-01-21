import { FieldDTO } from "./FieldDTO";
import { FieldOptionDTO } from "./FieldOptionDTO";

export interface AppFieldDTO {
  id: string;
  appId: string;
  appIdDetails?: string | null;
  appIdLookup?: string | null;
  categoryId?: string | null;
  isMultiple?: boolean | null;
  fieldId: string;
  isRequired: boolean;
  sort: number;
  updateAt: Date;
  createAt: Date;
  maxLength?: number | null;
  min?: number | null;
  max?: number | null;
  precision?: number | null;
  scale?: number | null;
  picker?: string | null;
  expression?: string | null;
  key: string;
  name: string;
  isLinked: boolean;
  isDelete: number;
  isDuplicate: boolean | null;
  options: FieldOptionDTO[];
  field: FieldDTO;
  appFieldsDetails?: AppFieldDTO[];
  defaultValue?: string | null;
}
