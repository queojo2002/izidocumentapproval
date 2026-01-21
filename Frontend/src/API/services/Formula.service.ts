import { axiosBaseQuery } from "@API/http/axiosBaseQuery";
import { createApi } from "@reduxjs/toolkit/query/react";
import { ListResponse, paginationCreatedBy, payloadResult } from "~/models/common";
import type { default as FormulaDTO, InternalFormula } from "~/models/FormulaDTO";

export const FormulaService = createApi({
  reducerPath: "FormulaService",
  tagTypes: ["FormulaService"],
  baseQuery: axiosBaseQuery(),
  endpoints: (builder) => ({
    GetListFormula: builder.query<
      ListResponse<FormulaDTO>,
      { pageNumber?: number; pageSize?: number; searchTerm?: string }
    >({
      query: ({ pageNumber = 1, pageSize = 20, searchTerm = "" }) => ({
        url: `/formula/getListFormula`,
        method: "GET",
        params: { pageNumber, pageSize, searchTerm }
      }),
      providesTags: (result) =>
        result && result.listPayload
          ? [
              ...result.listPayload.map(({ id }) => ({ type: "FormulaService" as const, id })),
              { type: "FormulaService" as const, id: "LIST" }
            ]
          : [{ type: "FormulaService", id: "LIST" }]
    }),
    GetListInternalFormula: builder.query<ListResponse<InternalFormula>, paginationCreatedBy>({
      query: (params) => ({
        url: `/AccountingBalanceSheet/getListInternalFormula`,
        method: "GET",
        params
      }),
      providesTags(result) {
        if (result && result.listPayload) {
          const { listPayload } = result;
          return [
            ...listPayload.map(({ id }) => ({ type: "FormulaService" as const, id })),
            {
              type: "FormulaService" as const,
              id: "LIST"
            }
          ];
        }
        return [{ type: "FormulaService", id: "LIST" }];
      }
    }),
    InsertFormula: builder.mutation<payloadResult, Partial<FormulaDTO>>({
      query: (Formula) => ({
        url: `/formula/insertFormula`,
        method: "POST",
        data: Formula
      }),
      invalidatesTags: [{ type: "FormulaService", id: "LIST" }]
    }),
    UpdateFormula: builder.mutation<payloadResult, { id: string; Formula: Partial<FormulaDTO> }>({
      query: ({ id, Formula }) => ({
        url: `/formula/updateFormula/${id}`,
        method: "PUT",
        data: Formula
      }),
      invalidatesTags: (result, error, arg) => [{ type: "FormulaService", id: arg.id }]
    }),
    DeleteFormula: builder.mutation<payloadResult, { idsFormula: string[] }>({
      query: ({ idsFormula }) => ({
        url: `/formula/deleteFormula`,
        method: "DELETE",
        data: idsFormula
      }),
      invalidatesTags: [{ type: "FormulaService", id: "LIST" }]
    }),
    ActiveListFormula: builder.mutation<payloadResult, { idsFormula: string[] }>({
      query: ({ idsFormula }) => ({
        url: `/formula/activeListFormula`,
        method: "POST",
        data: idsFormula
      }),
      invalidatesTags: [{ type: "FormulaService", id: "LIST" }]
    })
  })
});

export const {
  useGetListFormulaQuery,
  useGetListInternalFormulaQuery,
  useInsertFormulaMutation,
  useUpdateFormulaMutation,
  useDeleteFormulaMutation,
  useActiveListFormulaMutation
} = FormulaService;
