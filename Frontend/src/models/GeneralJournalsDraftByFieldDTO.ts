import { FieldType } from "./FieldTypeDTO";
export interface GeneralJournalsDraftByFieldDTO {
  id: string;
  generalJournalsDraftFieldCode: string | null;
  generalJournalsDraftName: string | null;
  type: FieldType;
}
