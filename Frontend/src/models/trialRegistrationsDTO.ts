export interface TrialRegistrationsDTO {
  id: string;
  product: string;
  businessType: number; // 0 = Doanh nghiệp, 1 = HKD
  cccd?: string | null;
  taxCode?: string | null;
  tenantName?: string | null;
  firstName: string;
  lastName: string;
  email: string;
  phone: string;
  jobPosition?: string | null;
  salerCode?: string | null;
  status: number; // 0 = Pending, 1 = Approved, 2 = Rejected
  createdAt: Date;
}
