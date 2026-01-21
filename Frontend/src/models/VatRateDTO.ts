export interface VatRateDTO {
  id: string;
  code?: string | null;
  rate?: number | null;
  description?: string | null;
  isDeleted?: boolean | null;
  created: Date;
  modified?: Date | null;
  createdById?: string | null;
  modifiedById?: string | null;
  createdBy?: string | null;
  modifiedBy?: string | null;
  createdByFullName?: string | null;
  modifiedByFullName?: string | null;
}
