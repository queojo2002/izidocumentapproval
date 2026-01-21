import { axiosBaseQuery } from "@API/http/axiosBaseQuery";
import { createApi } from "@reduxjs/toolkit/query/react";
import { ListResponse, payloadResult } from "~/models/common";
import { StatusDTO } from "~/models/StatusDTO";

export const StatusService = createApi({
  reducerPath: "StatusService",
  tagTypes: ["StatusService"],
  baseQuery: axiosBaseQuery(),
  endpoints: (builder) => ({
    GetListStatus: builder.query<
      ListResponse<StatusDTO>,
      { pageNumber?: number; pageSize?: number; searchTerm?: string }
    >({
      query: ({ pageNumber = 1, pageSize = 20, searchTerm = "" }) => ({
        url: `/Status/getListStatus`,
        method: "GET",
        params: { pageNumber, pageSize, searchTerm }
      }),
      providesTags: (result) =>
        result && result.listPayload
          ? [
              ...result.listPayload.map(({ id }) => ({ type: "StatusService" as const, id })),
              { type: "StatusService" as const, id: "LIST" }
            ]
          : [{ type: "StatusService", id: "LIST" }]
    }),
    InsertStatus: builder.mutation<payloadResult, Partial<StatusDTO>>({
      query: (Status) => ({
        url: `/Status/insertStatus`,
        method: "POST",
        data: Status
      }),
      invalidatesTags: [{ type: "StatusService", id: "LIST" }]
    }),
    UpdateStatus: builder.mutation<payloadResult, { id: string; Status: Partial<StatusDTO> }>({
      query: ({ id, Status }) => ({
        url: `/Status/updateStatus/${id}`,
        method: "PUT",
        data: Status
      }),
      invalidatesTags: (result, error, arg) => [{ type: "StatusService", id: arg.id }]
    }),
    DeleteStatus: builder.mutation<payloadResult, { idsStatus: string[] }>({
      query: ({ idsStatus }) => ({
        url: `/Status/deleteStatus`,
        method: "DELETE",
        data: idsStatus
      }),
      invalidatesTags: [{ type: "StatusService", id: "LIST" }]
    }),
    ActiveListStatus: builder.mutation<payloadResult, { idsStatus: string[] }>({
      query: ({ idsStatus }) => ({
        url: `/Status/activeListStatus`,
        method: "POST",
        data: idsStatus
      }),
      invalidatesTags: [{ type: "StatusService", id: "LIST" }]
    })
  })
});

export const {
  useGetListStatusQuery,
  useInsertStatusMutation,
  useUpdateStatusMutation,
  useDeleteStatusMutation,
  useActiveListStatusMutation
} = StatusService;
