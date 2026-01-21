import { axiosBaseQuery } from "@API/http/axiosBaseQuery";
import { createApi } from "@reduxjs/toolkit/query/react";
import axios from "axios";
import { globalVariable } from "~/globalVariable";
import AccountingBalanceSheet, {
  AccountingBalanceSheetDetail,
  AccountingBalanceSheetTemplate,
  AccountingBalanceSheetTemplateDetail
} from "~/models/AccountingBalanceSheet";
import { ListResponse, paginationCreatedBy, payloadResult } from "~/models/common";
import { getCookie } from "~/units/cookie/cookie";

export const AccountingBalanceSheetService = createApi({
  reducerPath: "AccountingBalanceSheetService",
  tagTypes: ["AccountingBalanceSheetService"],
  baseQuery: axiosBaseQuery(),
  endpoints: (builder) => ({
    GetListAccountingBalanceSheet: builder.query<ListResponse<AccountingBalanceSheet>, paginationCreatedBy>({
      query: (params) => ({
        url: `/AccountingBalanceSheet/getListAccountingBalanceSheet`,
        method: "GET",
        params
      }),
      providesTags(result) {
        if (result && result.listPayload) {
          const { listPayload } = result;
          return [
            ...listPayload.map(({ id }) => ({ type: "AccountingBalanceSheetService" as const, id })),
            {
              type: "AccountingBalanceSheetService" as const,
              id: "LIST"
            }
          ];
        }
        return [{ type: "AccountingBalanceSheetService", id: "LIST" }];
      }
    }),
    GetListAccountingBalanceSheetTemplate: builder.query<
      ListResponse<AccountingBalanceSheetTemplate>,
      paginationCreatedBy
    >({
      query: (params) => ({
        url: `/AccountingBalanceSheet/getListAccountingBalanceSheetTemplate`,
        method: "GET",
        params
      }),
      providesTags(result) {
        if (result && result.listPayload) {
          const { listPayload } = result;
          return [
            ...listPayload.map(({ id }) => ({ type: "AccountingBalanceSheetService" as const, id })),
            {
              type: "AccountingBalanceSheetService" as const,
              id: "LIST"
            }
          ];
        }
        return [{ type: "AccountingBalanceSheetService", id: "LIST" }];
      }
    }),
    GetListAccountingBalanceSheetDetails: builder.query<
      ListResponse<AccountingBalanceSheetDetail>,
      paginationCreatedBy
    >({
      query: (params) => ({
        url: `/AccountingBalanceSheet/getListAccountingBalanceSheetDetails`,
        method: "GET",
        params
      }),
      providesTags(result) {
        if (result && result.listPayload) {
          const { listPayload } = result;
          return [
            ...listPayload.map(({ id }) => ({ type: "AccountingBalanceSheetService" as const, id })),
            {
              type: "AccountingBalanceSheetService" as const,
              id: "LIST"
            }
          ];
        }
        return [{ type: "AccountingBalanceSheetService", id: "LIST" }];
      }
    }),
    GetListAccountingBalanceSheetTemplateDetailByType: builder.query<
      ListResponse<AccountingBalanceSheetTemplateDetail>,
      { accountingBalanceSheetId: string; type: string }
    >({
      query: ({ accountingBalanceSheetId, type }) => ({
        url: `/accountingBalanceSheet/getListAccountingBalanceSheetTemplateDetailByType`,
        method: "GET",
        params: { accountingBalanceSheetId, type }
      }),
      providesTags: (result, error, arg) => [
        { type: "AccountingBalanceSheetService", id: `${arg.accountingBalanceSheetId}-${arg.type}` }
      ]
    }),
    GetListAccountingBalanceSheetTemplateDetailsByAccountingBalanceSheetTemplateId: builder.query<
      ListResponse<AccountingBalanceSheetTemplateDetail>,
      { accountingBalanceSheetId: string }
    >({
      query: ({ accountingBalanceSheetId }) => ({
        url: `/accountingBalanceSheet/getTemplateDetailsByTemplateId`,
        method: "GET",
        params: { accountingBalanceSheetId }
      }),
      providesTags: (result, error, arg) => [
        { type: "AccountingBalanceSheetService", id: arg.accountingBalanceSheetId }
      ]
    }),
    GetAccountingBalanceSheetById: builder.query<ListResponse<AccountingBalanceSheet>, { id: string }>({
      query: ({ id }) => ({
        url: `/AccountingBalanceSheet/getAccountingBalanceSheetById`,
        method: "GET",
        params: { id }
      }),
      providesTags: (result, error, arg) => [{ type: "AccountingBalanceSheetService", id: arg.id }]
    }),
    GetAccountingBalanceSheetTemplateById: builder.query<ListResponse<AccountingBalanceSheetTemplate>, { id: string }>({
      query: ({ id }) => ({
        url: `/AccountingBalanceSheet/getAccountingBalanceSheetTemplateById`,
        method: "GET",
        params: { id }
      }),
      providesTags: (result, error, arg) => [{ type: "AccountingBalanceSheetService", id: arg.id }]
    }),
    GetFormulaClosingBalanceByAccountingBalanceSheetTemplateDetailId: builder.query<
      ListResponse<AccountingBalanceSheetTemplateDetail>,
      { accountingBalanceSheetTemplateDetailId: string }
    >({
      query: ({ accountingBalanceSheetTemplateDetailId }) => ({
        url: `/AccountingBalanceSheet/getFormulaClosingBalanceByAccountingBalanceSheetTemplateDetailId`,
        method: "GET",
        params: { accountingBalanceSheetTemplateDetailId }
      }),
      providesTags: (result, error, arg) => [
        { type: "AccountingBalanceSheetService", id: arg.accountingBalanceSheetTemplateDetailId }
      ]
    }),
    GetFormulaOpeningBalanceByAccountingBalanceSheetTemplateDetailId: builder.query<
      ListResponse<AccountingBalanceSheetTemplateDetail>,
      { accountingBalanceSheetTemplateDetailId: string }
    >({
      query: ({ accountingBalanceSheetTemplateDetailId }) => ({
        url: `/AccountingBalanceSheet/getFormulaOpeningBalanceByAccountingBalanceSheetTemplateDetailId`,
        method: "GET",
        params: { accountingBalanceSheetTemplateDetailId }
      }),
      providesTags: (result, error, arg) => [
        { type: "AccountingBalanceSheetService", id: arg.accountingBalanceSheetTemplateDetailId }
      ]
    }),
    GetAccountingBalanceSheetDetailById: builder.query<ListResponse<AccountingBalanceSheetDetail>, { id: string }>({
      query: ({ id }) => ({
        url: `/AccountingBalanceSheet/getAccountingBalanceSheetDetailById`,
        method: "GET",
        params: { id }
      })
    }),
    UpSertFormulaClosingBalance: builder.mutation<payloadResult, Partial<AccountingBalanceSheetTemplateDetail>>({
      query: (model) => ({
        url: `/AccountingBalanceSheet/UpSertFormulaClosingBalance`,
        method: "POST",
        data: model
      }),
      invalidatesTags: (result) => (result ? [{ type: "AccountingBalanceSheetService", id: "LIST" }] : [])
    }),
    UpSertFormulaOpeningBalance: builder.mutation<payloadResult, Partial<AccountingBalanceSheetTemplateDetail>>({
      query: (model) => ({
        url: `/AccountingBalanceSheet/upSertFormulaOpeningBalance`,
        method: "POST",
        data: model
      }),
      invalidatesTags: (result) => (result ? [{ type: "AccountingBalanceSheetService", id: "LIST" }] : [])
    }),
    UpSertAccountingBalanceSheetTemplate: builder.mutation<payloadResult, Partial<AccountingBalanceSheetTemplate>>({
      query: (model) => ({
        url: `/AccountingBalanceSheet/upSertAccountingBalanceSheetTemplate`,
        method: "POST",
        data: model
      }),
      invalidatesTags: (result) => (result ? [{ type: "AccountingBalanceSheetService", id: "LIST" }] : [])
    }),
    InsertAndUpdateAccountingBalanceSheet: builder.mutation<payloadResult, Partial<AccountingBalanceSheet>>({
      query: (AccountingBalanceSheet) => ({
        url: `/AccountingBalanceSheet/insertAndUpdateAccountingBalanceSheet`,
        method: "POST",
        data: AccountingBalanceSheet
      }),
      invalidatesTags: (result) => (result ? [{ type: "AccountingBalanceSheetService", id: "LIST" }] : [])
    }),
    DeleteAccountingBalanceSheetTemplateById: builder.mutation<payloadResult, { id: string }>({
      query: ({ id }) => ({
        url: `/AccountingBalanceSheet/deleteAccountingBalanceSheetTemplateById`,
        method: "DELETE",
        params: { id }
      })
    }),
    GenerateAccountingBalanceSheet: builder.mutation<
      payloadResult,
      { AccountingBalanceSheet: Partial<AccountingBalanceSheet> }
    >({
      query: ({ AccountingBalanceSheet }) => ({
        url: `/accountingBalanceSheet/generateAccountingBalanceSheet`,
        method: "POST",
        data: AccountingBalanceSheet
      }),
      invalidatesTags: (result) => (result ? [{ type: "AccountingBalanceSheetService", id: "LIST" }] : [])
    }),
    CloneAccountingBalanceSheetTemplate: builder.mutation<payloadResult, { id: string }>({
      query: ({ id }) => ({
        url: `/AccountingBalanceSheet/cloneAccountingBalanceSheetTemplate`,
        method: "GET",
        params: { id }
      }),
      invalidatesTags: (result) => (result ? [{ type: "AccountingBalanceSheetService", id: "LIST" }] : [])
    }),
    SetDefaultAccountBalanceSheetTemplate: builder.mutation<payloadResult, { id: string }>({
      query: ({ id }) => ({
        url: `/AccountingBalanceSheet/setDefaultAccountBalanceSheetTemplate`,
        method: "GET",
        params: { id }
      }),
      invalidatesTags: (result) => (result ? [{ type: "AccountingBalanceSheetService", id: "LIST" }] : [])
    }),
    DeleteAccountingBalanceSheetTemplate: builder.mutation<payloadResult, { id: string }>({
      query: ({ id }) => ({
        url: `/AccountingBalanceSheet/deleteAccountingBalanceSheetTemplate`,
        method: "DELETE",
        params: { id }
      })
    }),
    DeleteAccountingBalanceSheet: builder.mutation<payloadResult, { ids: string[] }>({
      query: ({ ids }) => ({
        url: `/AccountingBalanceSheet/deleteAccountingBalanceSheet`,
        method: "DELETE",
        data: [...ids]
      }),
      invalidatesTags: (result) => (result ? [{ type: "AccountingBalanceSheetService", id: "LIST" }] : [])
    })
  })
});

export const GetFileExcelAccountingBalanceSheetExcel = async (id: string) => {
  const url = `${globalVariable.urlServerApi}/api/v1/AccountingBalanceSheet/exportAccountingBalanceSheet`;
  return await axios.get(url, {
    params: { id },
    responseType: "blob",
    headers: {
      Authorization: `Bearer ${getCookie("jwt")}`
    }
  });
};

export const {
  useGetListAccountingBalanceSheetQuery,
  useGetListAccountingBalanceSheetTemplateQuery,
  useInsertAndUpdateAccountingBalanceSheetMutation,
  useGetAccountingBalanceSheetByIdQuery,
  useGetAccountingBalanceSheetTemplateByIdQuery,
  useGetListAccountingBalanceSheetTemplateDetailByTypeQuery,
  useLazyGetListAccountingBalanceSheetTemplateDetailByTypeQuery,
  useGetListAccountingBalanceSheetDetailsQuery,
  useGetAccountingBalanceSheetDetailByIdQuery,
  useUpSertFormulaClosingBalanceMutation,
  useUpSertFormulaOpeningBalanceMutation,
  useGetFormulaClosingBalanceByAccountingBalanceSheetTemplateDetailIdQuery,
  useGetFormulaOpeningBalanceByAccountingBalanceSheetTemplateDetailIdQuery,
  useGetListAccountingBalanceSheetTemplateDetailsByAccountingBalanceSheetTemplateIdQuery,
  useUpSertAccountingBalanceSheetTemplateMutation,
  useDeleteAccountingBalanceSheetTemplateByIdMutation,
  useGenerateAccountingBalanceSheetMutation,
  useCloneAccountingBalanceSheetTemplateMutation,
  useSetDefaultAccountBalanceSheetTemplateMutation,
  useDeleteAccountingBalanceSheetTemplateMutation,
  useDeleteAccountingBalanceSheetMutation
} = AccountingBalanceSheetService;
