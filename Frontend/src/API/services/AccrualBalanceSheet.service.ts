import { axiosBaseQuery } from "@API/http/axiosBaseQuery";
import { AccrualBalanceSheetDTO } from "@models/AccrualBalanceSheetDTO";
import { createApi } from "@reduxjs/toolkit/query/react";
import axios from "axios";
import { globalVariable } from "~/globalVariable";
import { ListResponse, pagination, payloadResult } from "~/models/common";
import { getCookie } from "~/units";

export const AccrualBalanceSheetService = createApi({
  reducerPath: "AccrualBalanceSheetService",
  tagTypes: ["AccrualBalanceSheetService"],
  baseQuery: axiosBaseQuery(),
  endpoints: (builder) => ({
    GetListAccrualBalanceSheet: builder.query<ListResponse<AccrualBalanceSheetDTO>, pagination>({
      query: ({ pageSize, pageNumber }): any => ({
        url: `/accrualBalanceSheet/getListAccrualBalanceSheet?pageNumber=${pageNumber}&pageSize=${pageSize}`
      }),
      providesTags(result) {
        if (result && result.listPayload) {
          const { listPayload } = result;
          return [
            ...listPayload.map(({ id }) => ({ type: "AccrualBalanceSheetService" as const, id })),
            {
              type: "AccrualBalanceSheetService" as const,
              id: "LIST"
            }
          ];
        }
        return [{ type: "AccrualBalanceSheetService", id: "LIST" }];
      }
    }),
    GetAccrualBalanceSheetById: builder.query<ListResponse<AccrualBalanceSheetDTO>, { id: string }>({
      query: ({ id }): any => ({
        url: `/accrualBalanceSheet/getAccrualBalanceSheetById`,
        method: "GET",
        params: { id }
      }),
      providesTags: (result, error, arg) => [{ type: "AccrualBalanceSheetService", id: arg.id }]
    }),
    GetListAccrualBalanceSheetAvailable: builder.query<ListResponse<AccrualBalanceSheetDTO>, pagination>({
      query: ({ pageSize, pageNumber }): any => ({
        url: `/accrualBalanceSheet/getListAccrualBalanceSheetAvailable?pageNumber=${pageNumber}&pageSize=${pageSize}`
      }),
      providesTags(result) {
        if (result && result.listPayload) {
          const { listPayload } = result;
          return [
            ...listPayload.map(({ id }) => ({ type: "AccrualBalanceSheetService" as const, id })),
            {
              type: "AccrualBalanceSheetService" as const,
              id: "LIST"
            }
          ];
        }
        return [{ type: "AccrualBalanceSheetService", id: "LIST" }];
      }
    }),
    GenerateAccrualBalanceSheet: builder.mutation<
      payloadResult,
      { AccrualBalanceSheet: Partial<AccrualBalanceSheetDTO> }
    >({
      query: ({ AccrualBalanceSheet }) => ({
        url: `/accrualBalanceSheet/generateAccrualBalanceSheet`,
        method: "POST",
        data: AccrualBalanceSheet
      }),
      invalidatesTags: (result) => (result ? [{ type: "AccrualBalanceSheetService", id: "LIST" }] : [])
    }),
    ExportAccrualBalanceSheet: builder.mutation<payloadResult, { id: string }>({
      query: ({ id }) => ({
        url: `/accrualBalanceSheet/exportAccrualBalanceSheet`,
        method: "GET",
        params: { id }
      }),
      invalidatesTags: (result) => (result ? [{ type: "AccrualBalanceSheetService", id: "LIST" }] : [])
    }),
    InsertAccrualBalanceSheet: builder.mutation<
      payloadResult,
      { AccrualBalanceSheet: Partial<AccrualBalanceSheetDTO> }
    >({
      query: ({ AccrualBalanceSheet }) => ({
        url: `/accrualBalanceSheet/insertAccrualBalanceSheet`,
        method: "POST",
        data: AccrualBalanceSheet
      }),
      invalidatesTags: (result) => (result ? [{ type: "AccrualBalanceSheetService", id: "LIST" }] : [])
    }),
    ImportAccrualBalanceSheetWithExcel: builder.mutation<payloadResult, { file?: File }>({
      query: ({ file }) => {
        const formData = new FormData();
        if (file) {
          formData.append("file", file);
        }
        return {
          url: `/accrualBalanceSheet/importAccrualBalanceSheetWithExcel`,
          method: "POST",
          data: formData,
          headers: {
            "Content-Type": "multipart/form-data"
          }
        };
      },
      invalidatesTags: (result) => (result ? [{ type: "AccrualBalanceSheetService" }] : [])
    }),
    UpdateAccrualBalanceSheet: builder.mutation<
      payloadResult,
      { AccrualBalanceSheet: Partial<AccrualBalanceSheetDTO> }
    >({
      query: ({ AccrualBalanceSheet }) => ({
        url: `/accrualBalanceSheet/updateAccrualBalanceSheet`,
        method: "PUT",
        data: AccrualBalanceSheet
      }),
      invalidatesTags: (result, error, arg) =>
        result
          ? [
              {
                type: "AccrualBalanceSheetService",
                id: arg.AccrualBalanceSheet.id
              },
              { type: "AccrualBalanceSheetService", id: "L" }
            ]
          : []
    }),
    DeleteAccrualBalanceSheet: builder.mutation<payloadResult, { ids: string[] }>({
      query: ({ ids }) => ({
        url: `/accrualBalanceSheet/deleteAccrualBalanceSheet`,
        method: "DELETE",
        data: [...ids]
      }),
      invalidatesTags: (result) => (result ? [{ type: "AccrualBalanceSheetService", id: "LIST" }] : [])
    }),
    HideAccrualBalanceSheet: builder.mutation<payloadResult, { idAccrualBalanceSheet: string[]; isHide: boolean }>({
      query: ({ idAccrualBalanceSheet, isHide }) => ({
        url: `/accrualBalanceSheet/hideAccrualBalanceSheet?isHide=${isHide}`,
        method: "PUT",
        data: [...idAccrualBalanceSheet]
      }),
      invalidatesTags: (result) => (result ? [{ type: "AccrualBalanceSheetService", id: "LIST" }] : [])
    }),
    GetUrlExcelAccrualBalanceSheetExcel: builder.query<payloadResult, { id: string; accountNos?: string[] }>({
      query: ({ id, accountNos }) => ({
        url: `/accrualBalanceSheet/getUrlExcelAccrualBalanceSheetExcel`,
        method: "GET",
        params: { id, accountNos: accountNos && accountNos.length ? accountNos : undefined }
      }),
      providesTags: () => [{ type: "AccrualBalanceSheetService", id: "LIST" }]
    }),
    getListAccrualBalanceSheetByIdParent: builder.query<ListResponse<AccrualBalanceSheetDTO>, { idParent: string }>({
      query: ({ idParent }): any => ({
        url: `/accrualBalanceSheet/getListAccrualBalanceSheetByIdParent`,
        method: "GET",
        params: { idParent }
      }),
      providesTags: () => [{ type: "AccrualBalanceSheetService", id: "L" }]
    })
  })
});

export const getExampleImportAccrualBalanceSheetExcel = async () => {
  const url = `${globalVariable.urlServerApi}/api/v1/AccrualBalanceSheet/getExampleExcelImport`;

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

export const DownloadAccrualBalanceSheetFile = async (fileName: string) => {
  const url = `${globalVariable.urlServerApi}/api/v1/AccrualBalanceSheet/downloadReport`;
  return await axios.get(url, {
    params: { fileName },
    responseType: "blob",
    headers: {
      Authorization: `Bearer ${getCookie("jwt")}`
    }
  });
};

export const GetFileExcelAccrualBalanceSheetExcelAll = async ({
  id,
  AccountNos,
  AccrualBalanceSheet
}: {
  id: string;
  AccountNos?: string[];
  AccrualBalanceSheet: Partial<AccrualBalanceSheetDTO>;
}) => {
  const url = `${globalVariable.urlServerApi}/api/v1/AccrualBalanceSheet/exportAccrualBalanceSheetAll?id=${id}`;
  return await axios.post(
    url,
    {
      AccountNos: AccountNos && AccountNos.length ? AccountNos : null,
      AccrualBalanceSheet
    },
    {
      responseType: "blob",
      headers: {
        Authorization: `Bearer ${getCookie("jwt")}`,
        "Content-Type": "application/json"
      }
    }
  );
};

export const {
  useGetListAccrualBalanceSheetQuery,
  useGetAccrualBalanceSheetByIdQuery,
  useGetListAccrualBalanceSheetAvailableQuery,
  useInsertAccrualBalanceSheetMutation,
  useUpdateAccrualBalanceSheetMutation,
  useDeleteAccrualBalanceSheetMutation,
  useHideAccrualBalanceSheetMutation,
  useGetListAccrualBalanceSheetByIdParentQuery,
  useImportAccrualBalanceSheetWithExcelMutation,
  useGenerateAccrualBalanceSheetMutation,
  useExportAccrualBalanceSheetMutation,
  useLazyGetUrlExcelAccrualBalanceSheetExcelQuery
} = AccrualBalanceSheetService;
