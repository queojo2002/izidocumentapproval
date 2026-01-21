import { axiosBaseQuery } from "@API/http/axiosBaseQuery";
import { createApi } from "@reduxjs/toolkit/query/react";
import axios from "axios";
import { globalVariable } from "~/globalVariable";
import { CashFlow, CashFlowTemplate, CashFlowTemplateDetail } from "~/models/cashFlow";
import { ListResponse, paginationCreatedBy, payloadResult } from "~/models/common";
import { getCookie } from "~/units/cookie/cookie";

export const CashFlowService = createApi({
  reducerPath: "CashFlowService",
  tagTypes: ["CashFlowService"],
  baseQuery: axiosBaseQuery(),
  endpoints: (builder) => ({
    GetListCashFlow: builder.query<ListResponse<CashFlow>, paginationCreatedBy>({
      query: (params) => ({
        url: `/cashFlow/getListCashFlow`,
        method: "GET",
        params
      }),
      providesTags(result) {
        if (result && result.listPayload) {
          const { listPayload } = result;
          return [
            ...listPayload.map(({ id }) => ({ type: "CashFlowService" as const, id: id! })),
            {
              type: "CashFlowService" as const,
              id: "LIST"
            }
          ];
        }
        return [{ type: "CashFlowService", id: "LIST" }];
      }
    }),
    GetCashFlowById: builder.query<ListResponse<CashFlow>, { id: string }>({
      query: ({ id }) => ({
        url: `/cashFlow/getCashFlowById`,
        method: "GET",
        params: { id }
      }),
      providesTags: (result, error, arg) => [{ type: "CashFlowService", id: `${arg.id}` }]
    }),
    GetListCashFlowTemplate: builder.query<ListResponse<CashFlowTemplate>, paginationCreatedBy>({
      query: (params) => ({
        url: `/cashFlow/getListCashFlowTemplate`,
        method: "GET",
        params
      }),
      providesTags(result) {
        if (result && result.listPayload) {
          const { listPayload } = result;
          return [
            ...listPayload.map(({ id }) => ({ type: "CashFlowService" as const, id: id! })),
            {
              type: "CashFlowService" as const,
              id: "LIST"
            }
          ];
        }
        return [{ type: "CashFlowService", id: "LIST" }];
      }
    }),
    GetCashFlowTemplateById: builder.query<ListResponse<CashFlowTemplate>, { id: string }>({
      query: ({ id }) => ({
        url: `/cashFlow/getCashFlowTemplateById`,
        method: "GET",
        params: { id }
      }),
      providesTags: (result, error, arg) => [{ type: "CashFlowService", id: `${arg.id}` }]
    }),
    GetListCashFlowTemplateDetailByCashFlowTemplateId: builder.query<
      ListResponse<CashFlowTemplateDetail>,
      { cashFlowTemplateId: string }
    >({
      query: ({ cashFlowTemplateId }) => ({
        url: `/cashFlow/getListCashFlowTemplateDetailByCashFlowTemplateId`,
        method: "GET",
        params: { cashFlowTemplateId }
      }),
      providesTags: (result, error, arg) => [{ type: "CashFlowService", id: `${arg.cashFlowTemplateId}` }]
    }),
    UpSertCashFlowTemplate: builder.mutation<ListResponse<CashFlowTemplate>, CashFlowTemplate>({
      query: (payload) => ({
        url: `/cashFlow/upSertCashFlowTemplate`,
        method: "POST",
        data: payload
      })
    }),
    DeleteCashFlowTemplateDetailById: builder.mutation<ListResponse<CashFlowTemplateDetail>, { id: string }>({
      query: ({ id }) => ({
        url: `/cashFlow/deleteCashFlowTemplateDetailById`,
        method: "DELETE",
        params: { id }
      })
    }),
    SetDefaultCashFlowTemplate: builder.mutation<ListResponse<CashFlowTemplate>, { id: string }>({
      query: ({ id }) => ({
        url: `/cashFlow/setDefaultCashFlowTemplate`,
        method: "GET",
        params: { id }
      })
    }),
    UpSertFormulaCurrentYear: builder.mutation<payloadResult, Partial<CashFlowTemplateDetail>>({
      query: (model) => ({
        url: `/cashFlow/upSertFormulaCurrentYear`,
        method: "POST",
        data: model
      }),
      invalidatesTags: (result) => (result ? [{ type: "CashFlowService", id: "LIST" }] : [])
    }),
    UpSertFormulaPreviousYear: builder.mutation<payloadResult, Partial<CashFlowTemplateDetail>>({
      query: (model) => ({
        url: `/cashFlow/upSertFormulaPreviousYear`,
        method: "POST",
        data: model
      }),
      invalidatesTags: (result) => (result ? [{ type: "CashFlowService", id: "LIST" }] : [])
    }),
    GetFormulaCurrentYearByCashFlowTemplateDetailId: builder.query<
      ListResponse<CashFlowTemplateDetail>,
      { cashFlowTemplateDetailId: string }
    >({
      query: ({ cashFlowTemplateDetailId }) => ({
        url: `/cashFlow/getFormulaCurrentYearByCashFlowTemplateDetailId`,
        method: "GET",
        params: { cashFlowTemplateDetailId }
      })
    }),
    GetFormulaPreviousYearByCashFlowTemplateDetailId: builder.query<
      ListResponse<CashFlowTemplateDetail>,
      { cashFlowTemplateDetailId: string }
    >({
      query: ({ cashFlowTemplateDetailId }) => ({
        url: `/cashFlow/getFormulaPreviousYearByCashFlowTemplateDetailId`,
        method: "GET",
        params: { cashFlowTemplateDetailId }
      })
    }),
    GenerateCashFlow: builder.mutation<payloadResult, { CashFlow: Partial<CashFlow> }>({
      query: ({ CashFlow }) => ({
        url: `/cashFlow/generateCashFlow`,
        method: "POST",
        data: CashFlow
      }),
      invalidatesTags: (result) => (result ? [{ type: "CashFlowService", id: "LIST" }] : [])
    }),
    InsertAndUpdateCashFlow: builder.mutation<payloadResult, Partial<CashFlow>>({
      query: (CashFlow) => ({
        url: `/cashFlow/insertAndUpdateCashFlow`,
        method: "POST",
        data: CashFlow
      }),
      invalidatesTags: (result) => (result ? [{ type: "CashFlowService", id: "LIST" }] : [])
    }),
    CloneCashFlowTemplate: builder.mutation<payloadResult, { id: string }>({
      query: ({ id }) => ({
        url: `/cashFlow/cloneCashFlowTemplate`,
        method: "GET",
        params: { id }
      })
    }),
    DeleteCashFlowTemplate: builder.mutation<payloadResult, { id: string }>({
      query: ({ id }) => ({
        url: `/cashFlow/deleteCashFlowTemplate`,
        method: "DELETE",
        params: { id }
      })
    }),
    DeleteCashFlow: builder.mutation<payloadResult, { ids: string[] }>({
      query: ({ ids }) => ({
        url: `/cashFlow/deleteCashFlow`,
        method: "DELETE",
        data: [...ids]
      }),
      invalidatesTags: (result) => (result ? [{ type: "CashFlowService", id: "LIST" }] : [])
    })
  })
});

export const GetFileExcelCashFlowExcel = async (id: string) => {
  const url = `${globalVariable.urlServerApi}/api/v1/CashFlow/exportCashFlow`;
  return await axios.get(url, {
    params: { id },
    responseType: "blob",
    headers: {
      Authorization: `Bearer ${getCookie("jwt")}`
    }
  });
};

export const {
  useGetListCashFlowQuery,
  useGetListCashFlowTemplateQuery,
  useGetListCashFlowTemplateDetailByCashFlowTemplateIdQuery,
  useGetCashFlowTemplateByIdQuery,
  useUpSertCashFlowTemplateMutation,
  useDeleteCashFlowTemplateDetailByIdMutation,
  useSetDefaultCashFlowTemplateMutation,
  useUpSertFormulaCurrentYearMutation,
  useUpSertFormulaPreviousYearMutation,
  useGetFormulaCurrentYearByCashFlowTemplateDetailIdQuery,
  useGetFormulaPreviousYearByCashFlowTemplateDetailIdQuery,
  useGetCashFlowByIdQuery,
  useGenerateCashFlowMutation,
  useInsertAndUpdateCashFlowMutation,
  useCloneCashFlowTemplateMutation,
  useDeleteCashFlowTemplateMutation,
  useDeleteCashFlowMutation
} = CashFlowService;
