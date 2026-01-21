import { FieldType } from "./FieldTypeDTO";

// export interface FieldDTO {
//   id: string;
//   name: string;
//   description: string;
//   key: string;
//   type: string; // text, number, radio, checkbox, date
//   maxLength?: number | null;
//   min?: number | null;
//   max?: number | null;
//   status: number; // 1: active, 0: inactive
//   options: FieldOptionDTO[];
// }
export interface FieldDTO {
  id: string;
  name?: string;
  description?: string;
  status: number;
  type: FieldType;
  createdAt: string;
  updatedAt: string;
}
