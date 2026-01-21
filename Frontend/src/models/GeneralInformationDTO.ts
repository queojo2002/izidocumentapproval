export interface GeneralInformationDTO {
  id: string;
  organizationName: string;
  taxCode: string | null;
  bankAccount: string | null;
  address: string | null;
  phone: string | null;
  email: string | null;
  workingTime: string | null;
  copyright: string | null;

  /** Logo lưu varbinary → FE dùng base64 string */
  logo: string | null;
  favicon: string | null;

  created: string | null;
  modified: string | null;

  createdById: string | null;
  modifiedById: string | null;

  createdBy: string | null;
  modifiedBy: string | null;

  createdByFullName: string | null;
  modifiedByFullName: string | null;
}
