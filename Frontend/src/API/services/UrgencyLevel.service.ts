import { axiosBaseQuery } from "@API/http/axiosBaseQuery";
import { createApi } from "@reduxjs/toolkit/query/react";
import { ListResponse, pagination, payloadResult } from "~/models/common";
import { UrgencyLevelDTO } from "~/models/UrgencyLevelDTO";

export const UrgencyLevelService = createApi({
  reducerPath: "UrgencyLevelService",
  tagTypes: ["UrgencyLevelService"],
  baseQuery: axiosBaseQuery(),
  endpoints: (builder) => ({
    GetListUrgencyLevel: builder.query<ListResponse<UrgencyLevelDTO>, pagination>({
      query: ({ pageSize, pageNumber }): any => ({
        url: `/urgencyLevel/getListUrgencyLevel?pageNumber=${pageNumber}&pageSize=${pageSize}`
      }),
      providesTags(result) {
        if (result && result.listPayload) {
          const { listPayload } = result;
          return [
            ...listPayload.map(({ id }) => ({ type: "UrgencyLevelService" as const, id })),
            {
              type: "UrgencyLevelService" as const,
              id: "LIST"
            }
          ];
        }
        return [{ type: "UrgencyLevelService", id: "LIST" }];
      }
    }),
    GetUrgencyLevelById: builder.query<ListResponse<UrgencyLevelDTO>, { id: string }>({
      query: ({ id }): any => ({
        url: `/urgencyLevel/getUrgencyLevelById?id=${id}`
      }),
      providesTags: (result, error, arg) => [{ type: "UrgencyLevelService", id: arg.id }]
    }),
    InsertUrgencyLevel: builder.mutation<payloadResult, { UrgencyLevel: Partial<UrgencyLevelDTO> }>({
      query: ({ UrgencyLevel }) => ({
        url: `/urgencyLevel/insertUrgencyLevel`,
        method: "POST",
        data: UrgencyLevel
      }),
      invalidatesTags: (result) => (result ? [{ type: "UrgencyLevelService", id: "LIST" }] : [])
    }),
    UpdateUrgencyLevel: builder.mutation<payloadResult, { UrgencyLevel: Partial<UrgencyLevelDTO> }>({
      query: ({ UrgencyLevel }) => ({
        url: `/urgencyLevel/updateUrgencyLevel`,
        method: "PUT",
        data: UrgencyLevel
      }),
      invalidatesTags: (result, error, arg) =>
        result
          ? [
              {
                type: "UrgencyLevelService",
                id: arg.UrgencyLevel.id
              },
              { type: "UrgencyLevelService", id: "L" }
            ]
          : []
    }),
    DeleteUrgencyLevel: builder.mutation<payloadResult, { ids: string[] }>({
      query: ({ ids }) => ({
        url: `/urgencyLevel/deleteUrgencyLevel`,
        method: "DELETE",
        data: [...ids]
      }),
      invalidatesTags: (result) => (result ? [{ type: "UrgencyLevelService", id: "LIST" }] : [])
    })
  })
});

export const {
  useGetListUrgencyLevelQuery,
  useGetUrgencyLevelByIdQuery,
  useInsertUrgencyLevelMutation,
  useUpdateUrgencyLevelMutation,
  useDeleteUrgencyLevelMutation
} = UrgencyLevelService;
