import { axiosBaseQuery } from "@API/http/axiosBaseQuery";
import { createApi } from "@reduxjs/toolkit/query/react";
import axios from "axios";
import { globalVariable } from "~/globalVariable";
import BusinessPlanActual from "~/models/businessPlanActualDTO";
import { ListResponse, pagination, payloadResult } from "~/models/common";
import { getCookie } from "~/units/cookie/cookie";

export const BusinessPlanActualService = createApi({
  reducerPath: "BusinessPlanActualService",
  tagTypes: ["BusinessPlanActualService"],
  baseQuery: axiosBaseQuery(),
  endpoints: (builder) => ({
    GetListBusinessPlanActual: builder.query<ListResponse<BusinessPlanActual>, pagination>({
      query: (params) => ({
        url: `/businessPlanActual`,
        method: "GET",
        params
      }),
      providesTags(result) {
        if (result && result.listPayload) {
          const { listPayload } = result;
          return [
            ...listPayload.map(({ id }) => ({ type: "BusinessPlanActualService" as const, id: id || undefined })),
            {
              type: "BusinessPlanActualService" as const,
              id: "LIST"
            }
          ];
        }
        return [{ type: "BusinessPlanActualService", id: "LIST" }];
      }
    }),
    GetBusinessPlanActualById: builder.query<ListResponse<BusinessPlanActual>, { id: string }>({
      query: ({ id }) => ({
        url: `/businessPlanActual/${id}`,
        method: "GET"
      })
    }),
    GenerateBusinessPlanActual: builder.mutation<
      ListResponse<BusinessPlanActual>,
      { businessPlanIds: string[]; businessPlanTemplateId: string; name: string }
    >({
      query: ({ businessPlanIds, businessPlanTemplateId, name }) => ({
        url: `/businessPlanActual/generate`,
        method: "POST",
        data: { businessPlanIds, businessPlanTemplateId, name }
      })
    }),
    SaveBusinessPlanActual: builder.mutation<ListResponse<BusinessPlanActual>, { BusinessPlanActual: Partial<any> }>({
      query: ({ BusinessPlanActual }) => ({
        url: `/businessPlanActual/saveBusinessPlanActual`,
        method: "PUT",
        data: BusinessPlanActual
      })
    }),
    LockBusinessPlanActual: builder.mutation<ListResponse<BusinessPlanActual>, { id: string }>({
      query: ({ id }) => ({
        url: `/businessPlanActual/lockBusinessPlanActual`,
        method: "GET",
        params: { id }
      })
    }),
    DeleteBusinessPlanActual: builder.mutation<payloadResult, { ids: string[] }>({
      query: ({ ids }) => ({
        url: `/businessPlanActual/delete`,
        method: "DELETE",
        data: [...ids]
      }),
      invalidatesTags: (result) => (result ? [{ type: "BusinessPlanActualService", id: "LIST" }] : [])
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
  useGetListBusinessPlanActualQuery,
  useGenerateBusinessPlanActualMutation,
  useSaveBusinessPlanActualMutation,
  useLockBusinessPlanActualMutation,
  useGetBusinessPlanActualByIdQuery,
  useDeleteBusinessPlanActualMutation
} = BusinessPlanActualService;
