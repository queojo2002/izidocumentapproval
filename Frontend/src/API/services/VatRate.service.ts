import { axiosBaseQuery } from "@API/http/axiosBaseQuery";
import { createApi } from "@reduxjs/toolkit/query/react";
import { ListResponse, payloadResult } from "~/models/common";
import { VatRateDTO } from "~/models/VatRateDTO";

export const VatRateService = createApi({
  reducerPath: "VatRateService",
  tagTypes: ["VatRateService"],
  baseQuery: axiosBaseQuery(),
  endpoints: (builder) => ({
    GetListVatRate: builder.query<
      ListResponse<VatRateDTO>,
      { pageNumber?: number; pageSize?: number; searchTerm?: string }
    >({
      query: ({ pageNumber = 1, pageSize = 20, searchTerm = "" }) => ({
        url: `/VatRate/getListVatRate`,
        method: "GET",
        params: { pageNumber, pageSize, searchTerm }
      }),
      providesTags: (result) =>
        result && result.listPayload
          ? [
              ...result.listPayload.map(({ id }) => ({ type: "VatRateService" as const, id })),
              { type: "VatRateService" as const, id: "LIST" }
            ]
          : [{ type: "VatRateService", id: "LIST" }]
    }),
    InsertVatRate: builder.mutation<payloadResult, Partial<VatRateDTO>>({
      query: (VatRate) => ({
        url: `/VatRate/insertVatRate`,
        method: "POST",
        data: VatRate
      }),
      invalidatesTags: [{ type: "VatRateService", id: "LIST" }]
    }),
    UpdateVatRate: builder.mutation<payloadResult, { id: string; VatRate: Partial<VatRateDTO> }>({
      query: ({ id, VatRate }) => ({
        url: `/VatRate/updateVatRate/${id}`,
        method: "PUT",
        data: VatRate
      }),
      invalidatesTags: (result, error, arg) => [{ type: "VatRateService", id: arg.id }]
    }),
    DeleteVatRate: builder.mutation<payloadResult, { idsVatRate: string[] }>({
      query: ({ idsVatRate }) => ({
        url: `/VatRate/deleteVatRate`,
        method: "DELETE",
        data: idsVatRate
      }),
      invalidatesTags: [{ type: "VatRateService", id: "LIST" }]
    }),
    ActiveListVatRate: builder.mutation<payloadResult, { idsVatRate: string[] }>({
      query: ({ idsVatRate }) => ({
        url: `/VatRate/activeListVatRate`,
        method: "POST",
        data: idsVatRate
      }),
      invalidatesTags: [{ type: "VatRateService", id: "LIST" }]
    })
  })
});

export const {
  useGetListVatRateQuery,
  useInsertVatRateMutation,
  useUpdateVatRateMutation,
  useDeleteVatRateMutation,
  useActiveListVatRateMutation
} = VatRateService;
