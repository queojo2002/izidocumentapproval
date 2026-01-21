export interface PLMasterDataDTO {
  id: string;
  plCode: string;
  plName: string;
  // code: string;
  // name: string;
  // khmasterData: KHMasterDataInterface[];
  created: Date | null;
  modified: Date | null;
  createdById: string | null;
  modifiedById: string | null;
  createdByFullName: string | null;
  modifiedByFullName: string | null;
}
