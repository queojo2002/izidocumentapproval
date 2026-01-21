import { axiosBaseQuery } from "@API/http/axiosBaseQuery";
import { createApi } from "@reduxjs/toolkit/query/react";
import { ListResponse, payloadResult } from "~/models/common";
import { UnitOfMeasureDTO } from "~/models/UnitOfMeasureDTO";

export const UnitOfMeasureService = createApi({
  reducerPath: "UnitOfMeasureService",
  tagTypes: ["UnitOfMeasureService"],
  baseQuery: axiosBaseQuery(),
  endpoints: (builder) => ({
    GetListUnitOfMeasure: builder.query<
      ListResponse<UnitOfMeasureDTO>,
      { pageNumber?: number; pageSize?: number; searchTerm?: string }
    >({
      query: ({ pageNumber = 1, pageSize = 20, searchTerm = "" }) => ({
        url: `/UnitOfMeasure/getListUnitOfMeasure`,
        method: "GET",
        params: { pageNumber, pageSize, searchTerm }
      }),
      providesTags: (result) =>
        result && result.listPayload
          ? [
              ...result.listPayload.map(({ id }) => ({ type: "UnitOfMeasureService" as const, id })),
              { type: "UnitOfMeasureService" as const, id: "LIST" }
            ]
          : [{ type: "UnitOfMeasureService", id: "LIST" }]
    }),
    InsertUnitOfMeasure: builder.mutation<payloadResult, Partial<UnitOfMeasureDTO>>({
      query: (UnitOfMeasure) => ({
        url: `/UnitOfMeasure/insertUnitOfMeasure`,
        method: "POST",
        data: UnitOfMeasure
      }),
      invalidatesTags: [{ type: "UnitOfMeasureService", id: "LIST" }]
    }),
    UpdateUnitOfMeasure: builder.mutation<payloadResult, { id: string; UnitOfMeasure: Partial<UnitOfMeasureDTO> }>({
      query: ({ id, UnitOfMeasure }) => ({
        url: `/UnitOfMeasure/updateUnitOfMeasure/${id}`,
        method: "PUT",
        data: UnitOfMeasure
      }),
      invalidatesTags: (result, error, arg) => [{ type: "UnitOfMeasureService", id: arg.id }]
    }),
    DeleteUnitOfMeasure: builder.mutation<payloadResult, { idsUnitOfMeasure: string[] }>({
      query: ({ idsUnitOfMeasure }) => ({
        url: `/UnitOfMeasure/deleteUnitOfMeasure`,
        method: "DELETE",
        data: idsUnitOfMeasure
      }),
      invalidatesTags: [{ type: "UnitOfMeasureService", id: "LIST" }]
    }),
    ActiveListUnitOfMeasure: builder.mutation<payloadResult, { idsUnitOfMeasure: string[] }>({
      query: ({ idsUnitOfMeasure }) => ({
        url: `/UnitOfMeasure/activeListUnitOfMeasure`,
        method: "POST",
        data: idsUnitOfMeasure
      }),
      invalidatesTags: [{ type: "UnitOfMeasureService", id: "LIST" }]
    })
  })
});

export const {
  useGetListUnitOfMeasureQuery,
  useInsertUnitOfMeasureMutation,
  useUpdateUnitOfMeasureMutation,
  useDeleteUnitOfMeasureMutation,
  useActiveListUnitOfMeasureMutation
} = UnitOfMeasureService;
