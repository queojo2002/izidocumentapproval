import { axiosBaseQuery } from "@API/http/axiosBaseQuery";
import { AnalystDTO } from "~/models/AnalystDTO";
import { createApi } from "@reduxjs/toolkit/query/react";
import { ListResponse, pagination, payloadResult } from "~/models/common";

export const AnalystService = createApi({
  reducerPath: "AnalystService",
  tagTypes: ["AnalystService"],
  baseQuery: axiosBaseQuery(),
  endpoints: (builder) => ({
    GetListAnalyst: builder.query<ListResponse<AnalystDTO>, pagination>({
      query: ({ pageSize, pageNumber, searchText }): any => ({
        url: `/analyst/getListAnalyst`,
        params: { pageSize, pageNumber, searchText }
      }),
      providesTags(result) {
        if (result && result.listPayload) {
          const { listPayload } = result;
          return [
            ...listPayload.map(({ id }) => ({ type: "AnalystService" as const, id })),
            {
              type: "AnalystService" as const,
              id: "LIST"
            }
          ];
        }
        return [{ type: "AnalystService", id: "LIST" }];
      }
    }),
    GetAnalystById: builder.query<ListResponse<AnalystDTO>, { idAnalyst: string }>({
      query: ({ idAnalyst }): any => ({
        url: `/analyst/getAnalystById`,
        params: { idAnalyst }
      }),
      providesTags: (result, error, arg) => [{ type: "AnalystService", id: arg.idAnalyst }]
    }),
    InsertAnalyst: builder.mutation<payloadResult, { Analyst: Partial<AnalystDTO> }>({
      query: ({ Analyst }) => ({
        url: `/analyst/insertAnalyst`,
        method: "POST",
        data: Analyst
      }),
      invalidatesTags: (result) => (result ? [{ type: "AnalystService", id: "LIST" }] : [])
    }),
    UpdateAnalyst: builder.mutation<payloadResult, { Analyst: Partial<AnalystDTO> }>({
      query: ({ Analyst }) => ({
        url: `/analyst/updateAnalyst`,
        method: "PUT",
        data: Analyst
      }),
      invalidatesTags: (result, error, arg) => (result ? [{ type: "AnalystService", id: arg.Analyst.id }] : [])
    }),
    DeleteAnalyst: builder.mutation<payloadResult, { listId: string[] }>({
      query: ({ listId }) => ({
        url: `/analyst/deleteAnalyst`,
        method: "DELETE",
        data: listId
      }),
      invalidatesTags: (result) => (result ? [{ type: "AnalystService", id: "LIST" }] : [])
    })
  })
});

// export const getFileApp = (fileNameId: string) => {
//   return `${globalVariable.urlServerApi}/api/v1/app/getFileApp?fileNameId=${fileNameId}`;
// };

export const {
  useGetListAnalystQuery,
  useGetAnalystByIdQuery,
  useInsertAnalystMutation,
  useUpdateAnalystMutation,
  useDeleteAnalystMutation
} = AnalystService;
