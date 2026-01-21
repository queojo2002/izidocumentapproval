import { axiosBaseQuery } from "@API/http/axiosBaseQuery";
import { createApi } from "@reduxjs/toolkit/query/react";
import { ListResponse, pagination, payloadResult } from "~/models/common";
import { ConfidentialLevelDTO } from "~/models/ConfidentialLevelDTO";

export const ConfidentialLevelService = createApi({
  reducerPath: "ConfidentialLevelService",
  tagTypes: ["ConfidentialLevelService"],
  baseQuery: axiosBaseQuery(),
  endpoints: (builder) => ({
    GetListConfidentialLevel: builder.query<ListResponse<ConfidentialLevelDTO>, pagination>({
      query: ({ pageSize, pageNumber }): any => ({
        url: `/confidentialLevel/getListConfidentialLevel?pageNumber=${pageNumber}&pageSize=${pageSize}`
      }),
      providesTags(result) {
        if (result && result.listPayload) {
          const { listPayload } = result;
          return [
            ...listPayload.map(({ id }) => ({ type: "ConfidentialLevelService" as const, id })),
            {
              type: "ConfidentialLevelService" as const,
              id: "LIST"
            }
          ];
        }
        return [{ type: "ConfidentialLevelService", id: "LIST" }];
      }
    }),
    GetConfidentialLevelById: builder.query<ListResponse<ConfidentialLevelDTO>, { id: string }>({
      query: ({ id }): any => ({
        url: `/confidentialLevel/getConfidentialLevelById?id=${id}`
      }),
      providesTags: (result, error, arg) => [{ type: "ConfidentialLevelService", id: arg.id }]
    }),
    InsertConfidentialLevel: builder.mutation<payloadResult, { ConfidentialLevel: Partial<ConfidentialLevelDTO> }>({
      query: ({ ConfidentialLevel }) => ({
        url: `/confidentialLevel/insertConfidentialLevel`,
        method: "POST",
        data: ConfidentialLevel
      }),
      invalidatesTags: (result) => (result ? [{ type: "ConfidentialLevelService", id: "LIST" }] : [])
    }),
    UpdateConfidentialLevel: builder.mutation<payloadResult, { ConfidentialLevel: Partial<ConfidentialLevelDTO> }>({
      query: ({ ConfidentialLevel }) => ({
        url: `/confidentialLevel/updateConfidentialLevel`,
        method: "PUT",
        data: ConfidentialLevel
      }),
      invalidatesTags: (result, error, arg) =>
        result
          ? [
              {
                type: "ConfidentialLevelService",
                id: arg.ConfidentialLevel.id
              },
              { type: "ConfidentialLevelService", id: "L" }
            ]
          : []
    }),
    DeleteConfidentialLevel: builder.mutation<payloadResult, { ids: string[] }>({
      query: ({ ids }) => ({
        url: `/confidentialLevel/deleteConfidentialLevel`,
        method: "DELETE",
        data: [...ids]
      }),
      invalidatesTags: (result) => (result ? [{ type: "ConfidentialLevelService", id: "LIST" }] : [])
    })
  })
});

export const {
  useGetListConfidentialLevelQuery,
  useGetConfidentialLevelByIdQuery,
  useInsertConfidentialLevelMutation,
  useUpdateConfidentialLevelMutation,
  useDeleteConfidentialLevelMutation
} = ConfidentialLevelService;
