export interface CompanyInfoDTO {
  id: string;
  departmentId: string;

  taxNo: string | null;
  companyName: string | null;
  address: string;
  wardId: string | null;
  provinceId: string | null;
  fullAddress: string | null;
  phoneNumber: string | null;
  reportingPeriod: string | null;
  reportingDate: Date;
  reportingDateInWords: string | null;
  preparedByName: string | null;
  accountantId: string | null;
  accountantName: string | null;
  ceoId: string | null;
  ceoName: string | null;
  positionName: string | null;
  businessSector: string | null;
  regulatoryAgency: string | null;
  accountingMethod: string | null;
  reportingPeriodAbbreviation: string | null;
  ownershipForm: string | null;
  totalEmployees: number | null;
  isDeleted: boolean;
  created: Date | null;
  modified: Date | null;
  createdById: string | null;
  modifiedById: string | null;
  createdBy: string | null;
  modifiedBy: string | null;
  createdByFullName: string | null;
  modifiedByFullName: string | null;
}
