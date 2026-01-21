// interface cover responses data
export interface ListResponse<T> {
  payload: T;
  listPayload?: T[];
  message: string;
  success: boolean;
  fail: boolean;
  pageNumber: number;
  pageSize: number;
  totalElement: number;
  totalPages: number;
  loading: boolean;
}
export interface ListData<T> {
  payload: T;
  listPayload?: T[];
  message: string;
  success: boolean;
  fail: boolean;
  pageNumber: number;
  pageSize: number;
  totalElement: number;
  totalPages: number;
  loading: boolean;
  requestedUserIds?: string;
  data?: T[];
}
export interface ListResponseFormData {
  data: {
    message: string;
    success: boolean;
  };
}

export type MergeTypes<A, B> = {
  [key in keyof A]: key extends keyof B ? B[key] : A[key];
} & B;

export interface ResponseStatus {
  message: string;
  success: boolean;
  fail: boolean;
}

export interface ResponseStatusWithToken extends ResponseStatus {
  token: string;
}

export interface payloadResult {
  message: string;
  success: boolean;
  listPayload?: FileToSign[];
  payload?: any;
}

export interface pagination {
  pageSize: number;
  pageNumber: number;
  searchText?: string | null;
}
export interface paginationCreatedBy {
  pageSize: number;
  pageNumber: number;
}

export interface paginationwithkeyword {
  pageSize: number;
  pageNumber: number;
  keyword: string;
}

export interface Suggestion {
  value: string;
  label: string;
}

export interface FileToSign {
  FileName: string;
  Contents: Uint8Array;
  Ext: string;
}

export interface SignByUsbTokenParams {
  ListFile: FileToSign[] | undefined;
  UsbType: number;
  EvaluationId: string | null | undefined;
}
