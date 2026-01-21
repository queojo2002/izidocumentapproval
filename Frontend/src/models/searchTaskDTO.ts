export interface SearchTaskDTO {
  name?: string | null;
  status?: string | null;
  fromDate?: string | null;
  toDate?: string | null;
  mainAssigneeId?: string | null;
  userCoordinatedIds?: string[] | null;
  appTaskId?: string | null;
  pageNumber?: number;
  pageSize?: number;
}
