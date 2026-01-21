import { axiosBaseQuery } from "@API/http/axiosBaseQuery";
import { createApi } from "@reduxjs/toolkit/query/react";
import axios from "axios";
import { globalVariable } from "~/globalVariable";
import BusinessPlanTemplate, { BusinessPlanTemplateDetail } from "~/models/businessPlanDTO";
import { ListResponse, pagination } from "~/models/common";
import { getCookie } from "~/units/cookie/cookie";

export const BusinessPlanTemplateService = createApi({
  reducerPath: "BusinessPlanTemplateService",
  tagTypes: ["BusinessPlanTemplateService"],
  baseQuery: axiosBaseQuery(),
  endpoints: (builder) => ({
    GetListBusinessPlanTemplate: builder.query<ListResponse<BusinessPlanTemplate>, pagination>({
      query: (params) => ({
        url: `/businessPlanTemplates`,
        method: "GET",
        params
      }),
      providesTags(result) {
        if (result && result.listPayload) {
          const { listPayload } = result;
          return [
            ...listPayload.map(({ id }) => ({ type: "BusinessPlanTemplateService" as const, id: id || undefined })),
            {
              type: "BusinessPlanTemplateService" as const,
              id: "LIST"
            }
          ];
        }
        return [{ type: "BusinessPlanTemplateService", id: "LIST" }];
      }
    }),
    GetBusinessPlanTemplateById: builder.query<ListResponse<BusinessPlanTemplate>, { id: string }>({
      query: ({ id }) => ({
        url: `/businessPlanTemplates/${id}`,
        method: "GET"
      })
    }),
    GetListBusinessPlanTemplateDetailByBusinessPlanTemplateId: builder.query<
      ListResponse<BusinessPlanTemplateDetail>,
      { businessPlanTemplateId: string }
    >({
      query: ({ businessPlanTemplateId }) => ({
        url: `/businessPlanTemplates/${businessPlanTemplateId}/details`,
        method: "GET"
      })
    }),
    GetFormulaByBusinessPlanTemplateDetailId: builder.query<
      ListResponse<BusinessPlanTemplateDetail>,
      { businessPlanTemplateId: string; businessPlanTemplateDetailId: string }
    >({
      query: ({ businessPlanTemplateId, businessPlanTemplateDetailId }) => ({
        url: `/businessPlanTemplates/${businessPlanTemplateId}/details/${businessPlanTemplateDetailId}/formula`,
        method: "GET"
      })
    }),
    UpsertFormulaBusinessPlanTemplateDetail: builder.mutation<
      ListResponse<BusinessPlanTemplateDetail>,
      { businessPlanTemplateId: string; businessPlanTemplateDetailId: string; data: any }
    >({
      query: ({ businessPlanTemplateId, businessPlanTemplateDetailId, data }) => ({
        url: `/businessPlanTemplates/${businessPlanTemplateId}/details/${businessPlanTemplateDetailId}/formula`,
        method: "PUT",
        data
      }),
      invalidatesTags: (result) => (result ? [{ type: "BusinessPlanTemplateService", id: "LIST" }] : [])
    }),
    UpSertBusinessPlanTemplate: builder.mutation<
      ListResponse<BusinessPlanTemplate>,
      { businessPlanTemplateId: string; data: any }
    >({
      query: ({ businessPlanTemplateId, data }) => ({
        url: `/businessPlanTemplates/${businessPlanTemplateId}/details`,
        method: "PUT",
        data
      }),
      invalidatesTags: (result) => (result ? [{ type: "BusinessPlanTemplateService", id: "LIST" }] : [])
    }),
    CloneBusinessPlanTemplate: builder.mutation<ListResponse<BusinessPlanTemplate>, { businessPlanTemplateId: string }>(
      {
        query: ({ businessPlanTemplateId }) => ({
          url: `/businessPlanTemplates/${businessPlanTemplateId}/clone`,
          method: "POST"
        }),
        invalidatesTags: (result) => (result ? [{ type: "BusinessPlanTemplateService", id: "LIST" }] : [])
      }
    ),
    DeleteBusinessPlanTemplate: builder.mutation<
      ListResponse<BusinessPlanTemplate>,
      { businessPlanTemplateId: string }
    >({
      query: ({ businessPlanTemplateId }) => ({
        url: `/businessPlanTemplates/${businessPlanTemplateId}`,
        method: "DELETE"
      }),
      invalidatesTags: (result) => (result ? [{ type: "BusinessPlanTemplateService", id: "LIST" }] : [])
    }),
    SetDefaultBusinessPlanTemplate: builder.mutation<
      ListResponse<BusinessPlanTemplate>,
      { businessPlanTemplateId: string }
    >({
      query: ({ businessPlanTemplateId }) => ({
        url: `/businessPlanTemplates/${businessPlanTemplateId}/default`,
        method: "PUT"
      }),
      invalidatesTags: (result) => (result ? [{ type: "BusinessPlanTemplateService", id: "LIST" }] : [])
    }),
    DeleteBusinessPlanTemplateDetail: builder.mutation<
      ListResponse<BusinessPlanTemplateDetail>,
      { businessPlanTemplateId: string; businessPlanTemplateDetailId: string }
    >({
      query: ({ businessPlanTemplateId, businessPlanTemplateDetailId }) => ({
        url: `/businessPlanTemplates/${businessPlanTemplateId}/details/${businessPlanTemplateDetailId}`,
        method: "DELETE"
      }),
      invalidatesTags: (result) => (result ? [{ type: "BusinessPlanTemplateService", id: "LIST" }] : [])
    })
  })
});

export const GetFileExcelBusinessPlanTemplateExcel = async (id: string) => {
  const url = `${globalVariable.urlServerApi}/api/v1/businessPlanTemplates/exportBusinessPlanTemplate`;
  return await axios.get(url, {
    params: { id },
    responseType: "blob",
    headers: {
      Authorization: `Bearer ${getCookie("jwt")}`
    }
  });
};

export const {
  useGetListBusinessPlanTemplateQuery,
  useGetBusinessPlanTemplateByIdQuery,
  useGetListBusinessPlanTemplateDetailByBusinessPlanTemplateIdQuery,
  useGetFormulaByBusinessPlanTemplateDetailIdQuery,
  useUpsertFormulaBusinessPlanTemplateDetailMutation,
  useUpSertBusinessPlanTemplateMutation,
  useCloneBusinessPlanTemplateMutation,
  useDeleteBusinessPlanTemplateMutation,
  useSetDefaultBusinessPlanTemplateMutation,
  useDeleteBusinessPlanTemplateDetailMutation
} = BusinessPlanTemplateService;
