import { axiosBaseQuery } from "@API/http/axiosBaseQuery";
import { createApi } from "@reduxjs/toolkit/query/react";
import { AppLogDTO } from "~/models/AppLogDTO";
import { ListResponse, pagination } from "~/models/common";

export const AppLogService = createApi({
  reducerPath: "AppLogService",
  tagTypes: ["AppLogService"],
  baseQuery: axiosBaseQuery(),
  endpoints: (builder) => ({
    GetListAppLog: builder.query<ListResponse<AppLogDTO>, pagination>({
      query: ({ pageSize, pageNumber }): any => ({
        url: `/AppLog/getListAppLog`,
        params: { pageSize, pageNumber }
      }),
      providesTags(result) {
        if (result && result.listPayload) {
          const { listPayload } = result;
          return [
            ...listPayload.map(({ id }) => ({ type: "AppLogService" as const, id })),
            {
              type: "AppLogService" as const,
              id: "LIST"
            }
          ];
        }
        return [{ type: "AppLogService", id: "LIST" }];
      }
    })
  })
});

// export const GetFileByAppField = (fileNameId: string) => {
//   return `${globalVariable.urlServerApi}/api/v1/AppField/getFileByAppField?fileNameId=${fileNameId}`;
// };

export const { useGetListAppLogQuery } = AppLogService;
