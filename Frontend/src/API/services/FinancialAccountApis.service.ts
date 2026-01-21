import { axiosBaseQuery } from "@API/http/axiosBaseQuery";
import { FinancialAccountDTO } from "@models/FinancialAccountDTO";
import { createApi } from "@reduxjs/toolkit/query/react";
import axios from "axios";
import { globalVariable } from "~/globalVariable";
import { ListResponse, pagination, payloadResult } from "~/models/common";
import { getCookie } from "~/units";

export const FinancialAccountService = createApi({
  reducerPath: "FinancialAccountService",
  tagTypes: ["FinancialAccountService"],
  baseQuery: axiosBaseQuery(),
  endpoints: (builder) => ({
    GetListFinancialAccount: builder.query<ListResponse<FinancialAccountDTO>, pagination>({
      query: ({ pageSize, pageNumber }): any => ({
        url: `/FinancialAccount/getListFinancialAccount?pageNumber=${pageNumber}&pageSize=${pageSize}`
      }),
      providesTags(result) {
        if (result && result.listPayload) {
          const { listPayload } = result;
          return [
            ...listPayload.map(({ id }) => ({ type: "FinancialAccountService" as const, id })),
            {
              type: "FinancialAccountService" as const,
              id: "LIST"
            }
          ];
        }
        return [{ type: "FinancialAccountService", id: "LIST" }];
      }
    }),
    GetListFinancialAccountLeaf: builder.query<ListResponse<FinancialAccountDTO>, pagination>({
      query: ({ pageSize, pageNumber }): any => ({
        url: `/FinancialAccount/getListFinancialAccountLeaf?pageNumber=${pageNumber}&pageSize=${pageSize}`
      }),
      providesTags(result) {
        if (result && result.listPayload) {
          const { listPayload } = result;
          return [
            ...listPayload.map(({ id }) => ({ type: "FinancialAccountService" as const, id })),
            {
              type: "FinancialAccountService" as const,
              id: "LIST"
            }
          ];
        }
        return [{ type: "FinancialAccountService", id: "LIST" }];
      }
    }),
    GetFinancialAccountById: builder.query<ListResponse<FinancialAccountDTO>, { id: string }>({
      query: ({ id }): any => ({
        url: `/FinancialAccount/getFinancialAccountById?idFinancialAccount=${id}`
      }),
      providesTags: (result, error, arg) => [{ type: "FinancialAccountService", id: arg.id }]
    }),
    GetListFinancialAccountAvailable: builder.query<ListResponse<FinancialAccountDTO>, pagination>({
      query: ({ pageSize, pageNumber }): any => ({
        url: `/FinancialAccount/getListFinancialAccountAvailable?pageNumber=${pageNumber}&pageSize=${pageSize}`
      }),
      providesTags(result) {
        if (result && result.listPayload) {
          const { listPayload } = result;
          return [
            ...listPayload.map(({ id }) => ({ type: "FinancialAccountService" as const, id })),
            {
              type: "FinancialAccountService" as const,
              id: "LIST"
            }
          ];
        }
        return [{ type: "FinancialAccountService", id: "LIST" }];
      }
    }),
    InsertFinancialAccount: builder.mutation<payloadResult, { FinancialAccount: Partial<FinancialAccountDTO> }>({
      query: ({ FinancialAccount }) => ({
        url: `/FinancialAccount/insertFinancialAccount`,
        method: "POST",
        data: FinancialAccount
      }),
      invalidatesTags: (result) => (result ? [{ type: "FinancialAccountService", id: "LIST" }] : [])
    }),
    InsertListFinancialAccount: builder.mutation<payloadResult, { FinancialAccount: Partial<FinancialAccountDTO> }>({
      query: ({ FinancialAccount }) => ({
        url: `/FinancialAccount/insertListFinancialAccount`,
        method: "POST",
        data: FinancialAccount
      }),
      invalidatesTags: (result) => (result ? [{ type: "FinancialAccountService", id: "LIST" }] : [])
    }),
    ImportFinancialAccountWithExcel: builder.mutation<payloadResult, { file?: File }>({
      query: ({ file }) => {
        const formData = new FormData();
        if (file) {
          formData.append("file", file);
        }
        return {
          url: `/FinancialAccount/importFinancialAccountWithExcel`,
          method: "POST",
          data: formData,
          headers: {
            "Content-Type": "multipart/form-data"
          }
        };
      },
      invalidatesTags: (result) => (result ? [{ type: "FinancialAccountService" }] : [])
    }),
    UpdateFinancialAccount: builder.mutation<payloadResult, { FinancialAccount: Partial<FinancialAccountDTO> }>({
      query: ({ FinancialAccount }) => ({
        url: `/FinancialAccount/updateFinancialAccount`,
        method: "PUT",
        data: FinancialAccount
      }),
      invalidatesTags: (result, error, arg) =>
        result
          ? [
              {
                type: "FinancialAccountService",
                id: arg.FinancialAccount.id
              },
              { type: "FinancialAccountService", id: "L" }
            ]
          : []
    }),
    DeleteFinancialAccount: builder.mutation<payloadResult, { idFinancialAccount: string[] }>({
      query: ({ idFinancialAccount }) => ({
        url: `/FinancialAccount/deleteFinancialAccount`,
        method: "DELETE",
        data: [...idFinancialAccount]
      }),
      invalidatesTags: (result) => (result ? [{ type: "FinancialAccountService", id: "LIST" }] : [])
    }),
    HideFinancialAccount: builder.mutation<payloadResult, { idFinancialAccount: string[]; isHide: boolean }>({
      query: ({ idFinancialAccount, isHide }) => ({
        url: `/FinancialAccount/hideFinancialAccount?isHide=${isHide}`,
        method: "PUT",
        data: [...idFinancialAccount]
      }),
      invalidatesTags: (result) => (result ? [{ type: "FinancialAccountService", id: "LIST" }] : [])
    }),
    getListFinancialAccountByIdParent: builder.query<ListResponse<FinancialAccountDTO>, { idParent: string }>({
      query: ({ idParent }): any => ({
        url: `/FinancialAccount/getListFinancialAccountByIdParent`,
        method: "GET",
        params: { idParent }
      }),
      providesTags: () => [{ type: "FinancialAccountService", id: "L" }]
    })
  })
});

export const getExampleImportFinancialAccountExcel = async () => {
  const url = `${globalVariable.urlServerApi}/api/v1/FinancialAccount/getExampleExcelImport`;

  try {
    return await axios.get(url, {
      responseType: "blob",
      headers: {
        Authorization: `Bearer ${getCookie("jwt")}`
      }
    });
  } catch (error) {
    console.error("Error fetching Excel file:", error);
    throw error;
  }
};

export const {
  useGetListFinancialAccountQuery,
  useGetListFinancialAccountLeafQuery,
  useGetFinancialAccountByIdQuery,
  useGetListFinancialAccountAvailableQuery,
  useInsertFinancialAccountMutation,
  useUpdateFinancialAccountMutation,
  useDeleteFinancialAccountMutation,
  useHideFinancialAccountMutation,
  useGetListFinancialAccountByIdParentQuery,
  useInsertListFinancialAccountMutation,
  useImportFinancialAccountWithExcelMutation
} = FinancialAccountService;
