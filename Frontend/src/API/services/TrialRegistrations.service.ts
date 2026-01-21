import { axiosBaseQuery } from "@API/http/axiosBaseQuery";
import { createApi } from "@reduxjs/toolkit/query/react";
import { ListResponse, payloadResult } from "~/models/common";
import { TermLockDTO } from "~/models/TermLockDTO";
import { TrialRegistrationsDTO } from "~/models/trialRegistrationsDTO";

export const TrialRegistrationsService = createApi({
  reducerPath: "TrialRegistrationsService",
  tagTypes: ["TrialRegistrationsService"],
  baseQuery: axiosBaseQuery(),
  endpoints: (builder) => ({
    GetAllListTrialRegistrations: builder.query<
      ListResponse<TrialRegistrationsDTO>,
      { pageNumber?: number; pageSize?: number }
    >({
      query: ({ pageNumber = 1, pageSize = 20 }) => ({
        url: `/trialRegistrations/getAllListTrialRegistrations`,
        method: "GET",
        params: { pageNumber, pageSize }
      }),
      providesTags: (result) =>
        result && result.listPayload
          ? [
              ...result.listPayload.map(({ id }) => ({ type: "TrialRegistrationsService" as const, id })),
              { type: "TrialRegistrationsService" as const, id: "LIST" }
            ]
          : [{ type: "TrialRegistrationsService", id: "LIST" }]
    }),
    GetAllListTrialRegistrationsById: builder.query<ListResponse<TrialRegistrationsDTO>, { id: string }>({
      query: ({ id }): any => ({
        url: `/trialRegistrations/getAllListTrialRegistrationsById?id=${id}`
      }),
      providesTags: (result, error, arg) => [{ type: "TrialRegistrationsService", id: arg.id }]
    }),

    UpdateTermLock: builder.mutation<payloadResult, { id: string; TermLock: Partial<TermLockDTO> }>({
      query: ({ id, TermLock }) => ({
        url: `/TermLock/updateTermLock/${id}`,
        method: "PUT",
        data: TermLock
      }),
      invalidatesTags: (result, error, arg) => [{ type: "TrialRegistrationsService", id: arg.id }]
    }),
    DeleteTermLock: builder.mutation<payloadResult, { idsTermLock: string[] }>({
      query: ({ idsTermLock }) => ({
        url: `/TermLock/deleteTermLock`,
        method: "DELETE",
        data: idsTermLock
      }),
      invalidatesTags: [{ type: "TrialRegistrationsService", id: "LIST" }]
    }),
    ActiveListTermLock: builder.mutation<payloadResult, { idsTermLock: string[] }>({
      query: ({ idsTermLock }) => ({
        url: `/TermLock/activeListTermLock`,
        method: "POST",
        data: idsTermLock
      }),
      invalidatesTags: [{ type: "TrialRegistrationsService", id: "LIST" }]
    })
  })
});

export const {
  useUpdateTermLockMutation,
  useDeleteTermLockMutation,
  useActiveListTermLockMutation,
  useGetAllListTrialRegistrationsByIdQuery,
  useGetAllListTrialRegistrationsQuery
} = TrialRegistrationsService;
