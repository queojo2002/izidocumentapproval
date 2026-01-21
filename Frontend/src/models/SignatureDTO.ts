export interface SignatureDTO {
  id: string;
  userId: string;
  signatureName: string | null;
  imageFile: string | null;
  typeSignature: number | null;
  created: string | null;
  modified: string | null;
  createdById: string | null;
  modifiedById: string | null;
  createdBy: string | null;
  modifiedBy: string | null;
  createdByFullName: string | null;
  modifiedByFullName: string | null;
  isActive: boolean;
}
