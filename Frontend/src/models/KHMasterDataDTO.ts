export interface KHMasterDataDTO {
  id: string;
  plId?: string | null;
  code?: string | null;
  name?: string | null;
  description?: string | null;
  created?: Date | null;
  modified?: Date | null;
  createdById?: string | null;
  modifiedById?: string | null;
  createdBy?: string | null;
  modifiedBy?: string | null;
  createdByFullName?: string | null;
  modifiedByFullName?: string | null;
}
