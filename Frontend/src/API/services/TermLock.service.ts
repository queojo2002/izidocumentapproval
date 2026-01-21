import { axiosBaseQuery } from "@API/http/axiosBaseQuery";
import { createApi } from "@reduxjs/toolkit/query/react";
import { ListResponse, payloadResult } from "~/models/common";
import { TermLockDTO } from "~/models/TermLockDTO";

export const TermLockService = createApi({
  reducerPath: "TermLockService",
  tagTypes: ["TermLockService"],
  baseQuery: axiosBaseQuery(),
  endpoints: (builder) => ({
    GetListTermLock: builder.query<
      ListResponse<TermLockDTO>,
      { pageNumber?: number; pageSize?: number; searchTerm?: string }
    >({
      query: ({ pageNumber = 1, pageSize = 20, searchTerm = "" }) => ({
        url: `/TermLock/getListTermLock`,
        method: "GET",
        params: { pageNumber, pageSize, searchTerm }
      }),
      providesTags: (result) =>
        result && result.listPayload
          ? [
              ...result.listPayload.map(({ id }) => ({ type: "TermLockService" as const, id })),
              { type: "TermLockService" as const, id: "LIST" }
            ]
          : [{ type: "TermLockService", id: "LIST" }]
    }),
    InsertTermLock: builder.mutation<payloadResult, Partial<TermLockDTO>>({
      query: (TermLock) => ({
        url: `/TermLock/insertTermLock`,
        method: "POST",
        data: TermLock
      }),
      invalidatesTags: [{ type: "TermLockService", id: "LIST" }]
    }),
    UpdateTermLock: builder.mutation<payloadResult, { id: string; TermLock: Partial<TermLockDTO> }>({
      query: ({ id, TermLock }) => ({
        url: `/TermLock/updateTermLock/${id}`,
        method: "PUT",
        data: TermLock
      }),
      invalidatesTags: (result, error, arg) => [{ type: "TermLockService", id: arg.id }]
    }),
    DeleteTermLock: builder.mutation<payloadResult, { idsTermLock: string[] }>({
      query: ({ idsTermLock }) => ({
        url: `/TermLock/deleteTermLock`,
        method: "DELETE",
        data: idsTermLock
      }),
      invalidatesTags: [{ type: "TermLockService", id: "LIST" }]
    }),
    ActiveListTermLock: builder.mutation<payloadResult, { idsTermLock: string[] }>({
      query: ({ idsTermLock }) => ({
        url: `/TermLock/activeListTermLock`,
        method: "POST",
        data: idsTermLock
      }),
      invalidatesTags: [{ type: "TermLockService", id: "LIST" }]
    })
  })
});

export const {
  useGetListTermLockQuery,
  useInsertTermLockMutation,
  useUpdateTermLockMutation,
  useDeleteTermLockMutation,
  useActiveListTermLockMutation
} = TermLockService;
