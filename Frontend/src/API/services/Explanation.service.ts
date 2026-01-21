import { axiosBaseQuery } from "@API/http/axiosBaseQuery";
import { createApi } from "@reduxjs/toolkit/query/react";
import axios from "axios";
import { globalVariable } from "~/globalVariable";
import { ListResponse, paginationCreatedBy, payloadResult } from "~/models/common";
import Explanation, { ExplanationTemplate, ExplanationTemplateDetail } from "~/models/explanation";
import { getCookie } from "~/units";

export const ExplanationService = createApi({
  reducerPath: "ExplanationService",
  tagTypes: ["ExplanationService"],
  baseQuery: axiosBaseQuery(),
  endpoints: (builder) => ({
    GetListExplanation: builder.query<ListResponse<Explanation>, paginationCreatedBy>({
      query: (params) => ({
        url: `/Explanation/getListExplanation`,
        method: "GET",
        params
      }),
      providesTags(result) {
        if (result && result.listPayload) {
          const { listPayload } = result;
          return [
            ...listPayload.map(({ id }) => ({ type: "ExplanationService" as const, id })),
            {
              type: "ExplanationService" as const,
              id: "LIST"
            }
          ];
        }
        return [{ type: "ExplanationService", id: "LIST" }];
      }
    }),
    GetListExplanationTemplate: builder.query<ListResponse<ExplanationTemplate>, paginationCreatedBy>({
      query: (params) => ({
        url: `/Explanation/getListExplanationTemplate`,
        method: "GET",
        params
      }),
      providesTags: (result) => {
        if (result?.listPayload) {
          return [
            ...result.listPayload
              .filter((item) => !!item.id) // loại bỏ null
              .map((item) => ({
                type: "ExplanationService" as const,
                id: item.id as string
              })),
            { type: "ExplanationService" as const, id: "LIST" }
          ];
        }
        return [{ type: "ExplanationService" as const, id: "LIST" }];
      }
    }),
    GetListTabExplanationTemplateDetailByTemplate: builder.query<
      ListResponse<ExplanationTemplateDetail>,
      { idExplanationTemplate: string }
    >({
      query: ({ idExplanationTemplate }) => ({
        url: `/Explanation/getListTabExplanationTemplate`,
        method: "GET",
        params: { idExplanationTemplate }
      }),
      providesTags: (result, error, arg) => [{ type: "ExplanationService", id: `${arg.idExplanationTemplate}` }]
    }),
    // GetListExplanationDetails: builder.query<
    //   ListResponse<ExplanationDetail>,
    //   paginationCreatedBy
    // >({
    //   query: (params) => ({
    //     url: `/Explanation/getListExplanationDetails`,
    //     method: "GET",
    //     params
    //   }),
    //   providesTags(result) {
    //     if (result && result.listPayload) {
    //       const { listPayload } = result;
    //       return [
    //         ...listPayload.map(({ id }) => ({ type: "ExplanationService" as const, id })),
    //         {
    //           type: "ExplanationService" as const,
    //           id: "LIST"
    //         }
    //       ];
    //     }
    //     return [{ type: "ExplanationService", id: "LIST" }];
    //   }
    // }),
    //${arg.ExplanationId}-${arg.type}
    GetListExplanationTemplateDetailByType: builder.query<
      ListResponse<ExplanationTemplateDetail>,
      { idExplanationTemplate: string; idParent: string }
    >({
      query: ({ idExplanationTemplate, idParent }) => ({
        url: `/Explanation/getListExplanationTemplateByType`,
        method: "GET",
        params: { idExplanationTemplate, idParent }
      }),
      providesTags: (result, error, arg) => [
        { type: "ExplanationService", id: `${arg.idExplanationTemplate}-${arg.idParent}` }
      ]
    }),
    GetListExplanationTemplateDetailsByExplanationTemplateId: builder.query<
      ListResponse<ExplanationTemplateDetail>,
      { ExplanationId: string }
    >({
      query: ({ ExplanationId }) => ({
        url: `/Explanation/getTemplateDetailsByTemplateId`,
        method: "GET",
        params: { ExplanationId }
      }),
      providesTags: (result, error, arg) => [{ type: "ExplanationService", id: arg.ExplanationId }]
    }),
    GetExplanationById: builder.query<ListResponse<Explanation>, { id: string }>({
      query: ({ id }) => ({
        url: `/Explanation/getExplanationById`,
        method: "GET",
        params: { id }
      }),
      providesTags: (result, error, arg) => [{ type: "ExplanationService", id: arg.id }]
    }),
    GetExplanationTemplateById: builder.query<ListResponse<ExplanationTemplate>, { id: string }>({
      query: ({ id }) => ({
        url: `/Explanation/getExplanationTemplateById`,
        method: "GET",
        params: { id }
      }),
      providesTags: (result, error, arg) => [{ type: "ExplanationService", id: arg.id }]
    }),

    // GetExplanationDetailById: builder.query<ListResponse<ExplanationDetail>, { id: string }>({
    //   query: ({ id }) => ({
    //     url: `/Explanation/getExplanationDetailById`,
    //     method: "GET",
    //     params: { id }
    //   })
    // }),
    UpSertExplanationTemplateDetail: builder.mutation<payloadResult, Partial<ExplanationTemplateDetail>>({
      query: (model) => ({
        url: `/Explanation/upSertExplanationTemplate`,
        method: "POST",
        data: model
      }),
      invalidatesTags: (result) => (result ? [{ type: "ExplanationService", id: "LIST" }] : [])
    }),
    InsertAndUpdateExplanation: builder.mutation<payloadResult, Partial<Explanation>>({
      query: (Explanation) => ({
        url: `/Explanation/insertAndUpdateExplanation`,
        method: "POST",
        data: Explanation
      }),
      invalidatesTags: (result) => (result ? [{ type: "ExplanationService", id: "LIST" }] : [])
    }),
    DeleteExplanationTemplateDetailById: builder.mutation<payloadResult, { id: string }>({
      query: ({ id }) => ({
        url: `/Explanation/deleteExplanationTemplateById`,
        method: "DELETE",
        params: { id }
      })
    }),
    CloneExplanationTemplate: builder.mutation<payloadResult, { id: string }>({
      query: ({ id }) => ({
        url: `/Explanation/cloneExplanationTemplate`,
        method: "GET",
        params: { id }
      }),
      invalidatesTags: (result) => (result ? [{ type: "ExplanationService", id: "LIST" }] : [])
    }),
    GenerateExplanation: builder.mutation<payloadResult, { Explanation: Partial<ExplanationTemplateDetail> }>({
      query: ({ Explanation }) => ({
        url: `/Explanation/generateExplanation`,
        method: "POST",
        data: Explanation
      }),
      invalidatesTags: (result) => (result ? [{ type: "ExplanationService", id: "LIST" }] : [])
    }),
    getListExplanationByIdParent: builder.query<ListResponse<Explanation>, { idParent: string }>({
      query: ({ idParent }): any => ({
        url: `/Explanation/getListExplanationByIdParent`,
        method: "GET",
        params: { idParent }
      }),
      providesTags: () => [{ type: "ExplanationService", id: "L" }]
    }),
    SetDefaultExplanationTemplate: builder.mutation<payloadResult, { id: string }>({
      query: ({ id }) => ({
        url: `/Explanation/setDefaultExplanationTemplate`,
        method: "GET",
        params: { id }
      }),
      invalidatesTags: (result) => (result ? [{ type: "ExplanationService", id: "LIST" }] : [])
    })
  })
});
export const GetFileExcelExplanationTemplateExcel = async (id: string) => {
  const url = `${globalVariable.urlServerApi}/api/v1/Explanation/exportExplanation`;
  return await axios.get(url, {
    params: { id },
    responseType: "blob",
    headers: {
      Authorization: `Bearer ${getCookie("jwt")}`
    }
  });
};

export const {
  useGetListExplanationQuery,
  useGetListExplanationTemplateQuery,
  useGetListTabExplanationTemplateDetailByTemplateQuery,
  useGetListExplanationByIdParentQuery,
  useInsertAndUpdateExplanationMutation,
  useGetExplanationByIdQuery,
  useGetExplanationTemplateByIdQuery,
  useGetListExplanationTemplateDetailByTypeQuery,
  useLazyGetListExplanationTemplateDetailByTypeQuery,
  useGetListExplanationTemplateDetailsByExplanationTemplateIdQuery,
  useUpSertExplanationTemplateDetailMutation,
  useDeleteExplanationTemplateDetailByIdMutation,
  useGenerateExplanationMutation,
  useCloneExplanationTemplateMutation,
  useSetDefaultExplanationTemplateMutation
} = ExplanationService;
