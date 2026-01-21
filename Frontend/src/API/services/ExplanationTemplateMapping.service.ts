import { axiosBaseQuery } from "@API/http/axiosBaseQuery";
import { createApi } from "@reduxjs/toolkit/query/react";
import axios from "axios";
import { globalVariable } from "~/globalVariable";
import { ListResponse, payloadResult } from "~/models/common";
import { ExplanationTemplateMapping } from "~/models/explanation";
import { getCookie } from "~/units";

export const ExplanationTemplateMappingService = createApi({
  reducerPath: "ExplanationTemplateMappingService",
  tagTypes: ["ExplanationTemplateMappingService"],
  baseQuery: axiosBaseQuery(),
  endpoints: (builder) => ({
    GetListTabExplanationTemplateMappingByTemplate: builder.query<
      ListResponse<ExplanationTemplateMapping>,
      { idReport: string }
    >({
      query: ({ idReport }) => ({
        url: `/ExplanationTemplateMapping/getListTabExplanationTemplateMapping`,
        method: "GET",
        params: { idReport }
      }),
      providesTags: (result, error, arg) => [{ type: "ExplanationTemplateMappingService", id: `${arg.idReport}` }]
    }),
    GetTabByIndexCode: builder.query<ListResponse<ExplanationTemplateMapping>, { idReport: string; indexCode: string }>(
      {
        query: ({ idReport, indexCode }) => ({
          url: `/ExplanationTemplateMapping/getTabByIndexCode`,
          method: "GET",
          params: { idReport, indexCode }
        }),
        providesTags: (result, error, arg) => [
          { type: "ExplanationTemplateMappingService", id: `${arg.idReport}-${arg.indexCode}` }
        ]
      }
    ),
    GetListExplanationTemplateMappingByType: builder.query<
      ListResponse<ExplanationTemplateMapping>,
      { idReport: string; idParent: string }
    >({
      query: ({ idReport, idParent }) => ({
        url: `/ExplanationTemplateMapping/getListExplanationTemplateMappingByType`,
        method: "GET",
        params: { idReport, idParent }
      }),
      providesTags: (result, error, arg) => [
        { type: "ExplanationTemplateMappingService", id: `${arg.idReport}-${arg.idParent}` }
      ]
    }),
    GetListTabAndData: builder.query<ListResponse<ExplanationTemplateMapping>, { idReport: string; indexCode: string }>(
      {
        query: ({ idReport, indexCode }) => ({
          url: `/ExplanationTemplateMapping/getListTabAndData`,
          method: "GET",
          params: { idReport, indexCode }
        }),
        providesTags: (result, error, arg) => [
          { type: "ExplanationTemplateMappingService", id: `${arg.idReport}-${arg.indexCode}` }
        ]
      }
    ),
    GetListExplanationTemplateMappingsByExplanationTemplateMappingTemplateId: builder.query<
      ListResponse<ExplanationTemplateMapping>,
      { ExplanationTemplateMappingId: string }
    >({
      query: ({ ExplanationTemplateMappingId }) => ({
        url: `/ExplanationTemplateMapping/getsByTemplateId`,
        method: "GET",
        params: { ExplanationTemplateMappingId }
      }),
      providesTags: (result, error, arg) => [
        { type: "ExplanationTemplateMappingService", id: arg.ExplanationTemplateMappingId }
      ]
    }),

    GetExplanationTemplateMappingTemplateById: builder.query<ListResponse<ExplanationTemplateMapping>, { id: string }>({
      query: ({ id }) => ({
        url: `/ExplanationTemplateMapping/getExplanationTemplateMappingById`,
        method: "GET",
        params: { id }
      }),
      providesTags: (result, error, arg) => [{ type: "ExplanationTemplateMappingService", id: arg.id }]
    }),

    UpSertExplanationTemplateMapping: builder.mutation<payloadResult, Partial<ExplanationTemplateMapping>>({
      query: (model) => ({
        url: `/ExplanationTemplateMapping/upSertExplanationTemplateMapping`,
        method: "POST",
        data: model
      }),
      invalidatesTags: (result) => (result ? [{ type: "ExplanationTemplateMappingService", id: "LIST" }] : [])
    }),
    DeleteExplanationTemplateMappingById: builder.mutation<payloadResult, { id: string }>({
      query: ({ id }) => ({
        url: `/ExplanationTemplateMapping/deleteExplanationTemplateMappingById`,
        method: "DELETE",
        params: { id }
      })
    }),
    CloneExplanationTemplateMappingTemplate: builder.mutation<payloadResult, { id: string }>({
      query: ({ id }) => ({
        url: `/ExplanationTemplateMapping/cloneExplanationTemplateMapping`,
        method: "GET",
        params: { id }
      }),
      invalidatesTags: (result) => (result ? [{ type: "ExplanationTemplateMappingService", id: "LIST" }] : [])
    })
  })
});
export const GetFileExcelExplanationTemplateMappingTemplateExcel = async (id: string) => {
  const url = `${globalVariable.urlServerApi}/api/v1/ExplanationTemplateMapping/exportExplanationTemplateMapping`;
  return await axios.get(url, {
    params: { id },
    responseType: "blob",
    headers: {
      Authorization: `Bearer ${getCookie("jwt")}`
    }
  });
};

export const {
  useGetListTabExplanationTemplateMappingByTemplateQuery,
  useGetExplanationTemplateMappingTemplateByIdQuery,
  useGetListExplanationTemplateMappingByTypeQuery,
  useLazyGetListExplanationTemplateMappingByTypeQuery,
  useGetListExplanationTemplateMappingsByExplanationTemplateMappingTemplateIdQuery,
  useUpSertExplanationTemplateMappingMutation,
  useDeleteExplanationTemplateMappingByIdMutation,
  useCloneExplanationTemplateMappingTemplateMutation,
  useGetListTabAndDataQuery,
  useGetTabByIndexCodeQuery,
  useLazyGetTabByIndexCodeQuery
} = ExplanationTemplateMappingService;
