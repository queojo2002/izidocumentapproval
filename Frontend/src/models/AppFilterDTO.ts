export interface AppFilterDTO {
  appId: string;
  status: number | null;
  fromDate: Date | null;
  toDate: Date | null;
  year: number | null;
  type: number | null;
}
