import { axiosBaseQuery } from "@API/http/axiosBaseQuery";
import { createApi } from "@reduxjs/toolkit/query/react";
import axios from "axios";
import { globalVariable } from "~/globalVariable";
import BusinessActivityResultTemplate, {
  BusinessActivityResult,
  BusinessActivityResultTemplateDetail
} from "~/models/businessActivityResultDTO";
import { ListResponse, paginationCreatedBy, payloadResult } from "~/models/common";
import { getCookie } from "~/units/cookie/cookie";

export const BusinessActivityResultService = createApi({
  reducerPath: "BusinessActivityResultService",
  tagTypes: ["BusinessActivityResultService"],
  baseQuery: axiosBaseQuery(),
  endpoints: (builder) => ({
    GetListBusinessActivityResult: builder.query<ListResponse<BusinessActivityResult>, paginationCreatedBy>({
      query: (params) => ({
        url: `/businessActivityResult/getListBusinessActivityResult`,
        method: "GET",
        params
      }),
      providesTags(result) {
        if (result && result.listPayload) {
          const { listPayload } = result;
          return [
            ...listPayload.map(({ id }) => ({ type: "BusinessActivityResultService" as const, id: id! })),
            {
              type: "BusinessActivityResultService" as const,
              id: "LIST"
            }
          ];
        }
        return [{ type: "BusinessActivityResultService", id: "LIST" }];
      }
    }),
    GetBusinessActivityResultById: builder.query<ListResponse<BusinessActivityResult>, { id: string }>({
      query: ({ id }) => ({
        url: `/businessActivityResult/getBusinessActivityResultById`,
        method: "GET",
        params: { id }
      }),
      providesTags: (result, error, arg) => [{ type: "BusinessActivityResultService", id: `${arg.id}` }]
    }),
    GetListBusinessActivityResultTemplate: builder.query<
      ListResponse<BusinessActivityResultTemplate>,
      paginationCreatedBy
    >({
      query: (params) => ({
        url: `/businessActivityResult/getListBusinessActivityResultTemplate`,
        method: "GET",
        params
      }),
      providesTags(result) {
        if (result && result.listPayload) {
          const { listPayload } = result;
          return [
            ...listPayload.map(({ id }) => ({ type: "BusinessActivityResultService" as const, id: id! })),
            {
              type: "BusinessActivityResultService" as const,
              id: "LIST"
            }
          ];
        }
        return [{ type: "BusinessActivityResultService", id: "LIST" }];
      }
    }),
    getBusinessActivityResultTemplateById: builder.query<ListResponse<BusinessActivityResultTemplate>, { id: string }>({
      query: ({ id }) => ({
        url: `/businessActivityResult/getBusinessActivityResultTemplateById`,
        method: "GET",
        params: { id }
      }),
      providesTags: (result, error, arg) => [{ type: "BusinessActivityResultService", id: `${arg.id}` }]
    }),
    GetListBusinessActivityResultTemplateDetailByBusinessActivityResultTemplateId: builder.query<
      ListResponse<BusinessActivityResultTemplateDetail>,
      { businessActivityResultTemplateId: string }
    >({
      query: ({ businessActivityResultTemplateId }) => ({
        url: `/businessActivityResult/getListBusinessActivityResultTemplateDetailByBusinessActivityResultTemplateId`,
        method: "GET",
        params: { businessActivityResultTemplateId }
      }),
      providesTags: (result, error, arg) => [
        { type: "BusinessActivityResultService", id: `${arg.businessActivityResultTemplateId}` }
      ]
    }),
    UpSertBusinessActivityResultTemplate: builder.mutation<
      ListResponse<BusinessActivityResultTemplate>,
      BusinessActivityResultTemplate
    >({
      query: (payload) => ({
        url: `/businessActivityResult/upSertBusinessActivityResultTemplate`,
        method: "POST",
        data: payload
      })
    }),
    DeleteBusinessActivityResultTemplateDetailById: builder.mutation<
      ListResponse<BusinessActivityResultTemplateDetail>,
      { id: string }
    >({
      query: ({ id }) => ({
        url: `/businessActivityResult/deleteBusinessActivityResultTemplateDetailById`,
        method: "DELETE",
        params: { id }
      })
    }),
    SetDefaultBusinessActivityResultTemplate: builder.mutation<
      ListResponse<BusinessActivityResultTemplate>,
      { id: string }
    >({
      query: ({ id }) => ({
        url: `/businessActivityResult/setDefaultBusinessActivityResultTemplate`,
        method: "GET",
        params: { id }
      })
    }),
    UpSertFormulaOpeningBalance: builder.mutation<payloadResult, Partial<BusinessActivityResultTemplateDetail>>({
      query: (model) => ({
        url: `/businessActivityResult/upSertFormulaOpeningBalance`,
        method: "POST",
        data: model
      }),
      invalidatesTags: (result) => (result ? [{ type: "BusinessActivityResultService", id: "LIST" }] : [])
    }),
    UpSertFormulaClosingBalance: builder.mutation<payloadResult, Partial<BusinessActivityResultTemplateDetail>>({
      query: (model) => ({
        url: `/businessActivityResult/upSertFormulaClosingBalance`,
        method: "POST",
        data: model
      }),
      invalidatesTags: (result) => (result ? [{ type: "BusinessActivityResultService", id: "LIST" }] : [])
    }),
    GetFormulaOpeningBalanceByBusinessActivityResultTemplateDetailId: builder.query<
      ListResponse<BusinessActivityResultTemplateDetail>,
      { businessActivityResultTemplateDetailId: string }
    >({
      query: ({ businessActivityResultTemplateDetailId }) => ({
        url: `/businessActivityResult/getFormulaOpeningBalanceByBusinessActivityResultTemplateDetailId`,
        method: "GET",
        params: { businessActivityResultTemplateDetailId }
      })
    }),
    GetFormulaClosingBalanceByBusinessActivityResultTemplateDetailId: builder.query<
      ListResponse<BusinessActivityResultTemplateDetail>,
      { businessActivityResultTemplateDetailId: string }
    >({
      query: ({ businessActivityResultTemplateDetailId }) => ({
        url: `/businessActivityResult/getFormulaClosingBalanceByBusinessActivityResultTemplateDetailId`,
        method: "GET",
        params: { businessActivityResultTemplateDetailId }
      })
    }),
    GenerateBusinessActivityResult: builder.mutation<
      payloadResult,
      { BusinessActivityResult: Partial<BusinessActivityResult> }
    >({
      query: ({ BusinessActivityResult }) => ({
        url: `/businessActivityResult/generateBusinessActivityResult`,
        method: "POST",
        data: BusinessActivityResult
      }),
      invalidatesTags: (result) => (result ? [{ type: "BusinessActivityResultService", id: "LIST" }] : [])
    }),
    InsertAndUpdateBusinessActivityResult: builder.mutation<payloadResult, Partial<BusinessActivityResult>>({
      query: (BusinessActivityResult) => ({
        url: `/businessActivityResult/insertAndUpdateBusinessActivityResult`,
        method: "POST",
        data: BusinessActivityResult
      }),
      invalidatesTags: (result) => (result ? [{ type: "BusinessActivityResultService", id: "LIST" }] : [])
    }),
    CloneBusinessActivityResultTemplate: builder.mutation<payloadResult, { id: string }>({
      query: ({ id }) => ({
        url: `/businessActivityResult/cloneBusinessActivityResultTemplate`,
        method: "GET",
        params: { id }
      })
    }),
    DeleteBusinessActivityResultTemplate: builder.mutation<payloadResult, { id: string }>({
      query: ({ id }) => ({
        url: `/businessActivityResult/deleteBusinessActivityResultTemplate`,
        method: "DELETE",
        params: { id }
      })
    }),
    DeleteBusinessActivityResult: builder.mutation<payloadResult, { ids: string[] }>({
      query: ({ ids }) => ({
        url: `/businessActivityResult/deleteBusinessActivityResult`,
        method: "DELETE",
        data: [...ids]
      }),
      invalidatesTags: (result) => (result ? [{ type: "BusinessActivityResultService", id: "LIST" }] : [])
    })
  })
});

export const GetFileExcelBusinessActivityResultExcel = async (id: string) => {
  const url = `${globalVariable.urlServerApi}/api/v1/BusinessActivityResult/exportBusinessActivityResult`;
  return await axios.get(url, {
    params: { id },
    responseType: "blob",
    headers: {
      Authorization: `Bearer ${getCookie("jwt")}`
    }
  });
};

export const {
  useGetListBusinessActivityResultQuery,
  useGetBusinessActivityResultByIdQuery,
  useGetListBusinessActivityResultTemplateQuery,
  useGetBusinessActivityResultTemplateByIdQuery,
  useGetListBusinessActivityResultTemplateDetailByBusinessActivityResultTemplateIdQuery,
  useUpSertBusinessActivityResultTemplateMutation,
  useDeleteBusinessActivityResultTemplateDetailByIdMutation,
  useSetDefaultBusinessActivityResultTemplateMutation,
  useUpSertFormulaOpeningBalanceMutation,
  useUpSertFormulaClosingBalanceMutation,
  useGetFormulaOpeningBalanceByBusinessActivityResultTemplateDetailIdQuery,
  useGetFormulaClosingBalanceByBusinessActivityResultTemplateDetailIdQuery,
  useGenerateBusinessActivityResultMutation,
  useInsertAndUpdateBusinessActivityResultMutation,
  useCloneBusinessActivityResultTemplateMutation,
  useDeleteBusinessActivityResultTemplateMutation,
  useDeleteBusinessActivityResultMutation
} = BusinessActivityResultService;
