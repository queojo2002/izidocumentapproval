import { axiosBaseQuery } from "@API/http/axiosBaseQuery";
import { createApi } from "@reduxjs/toolkit/query/react";
import axios from "axios";
import { globalVariable } from "~/globalVariable";
import { BusinessPlan, BusinessPlanDetail } from "~/models/businessPlanDTO";
import { ListResponse, pagination, payloadResult } from "~/models/common";
import { getCookie } from "~/units/cookie/cookie";

export const BusinessPlanService = createApi({
  reducerPath: "BusinessPlanService",
  tagTypes: ["BusinessPlanService"],
  baseQuery: axiosBaseQuery(),
  endpoints: (builder) => ({
    GetListBusinessPlan: builder.query<ListResponse<BusinessPlan>, pagination>({
      query: (params) => ({
        url: `/businessPlan`,
        method: "GET",
        params
      }),
      providesTags(result) {
        if (result && result.listPayload) {
          const { listPayload } = result;
          return [
            ...listPayload.map(({ id }) => ({ type: "BusinessPlanService" as const, id: id || undefined })),
            {
              type: "BusinessPlanService" as const,
              id: "LIST"
            }
          ];
        }
        return [{ type: "BusinessPlanService", id: "LIST" }];
      }
    }),
    GetBusinessPlanById: builder.query<ListResponse<BusinessPlan>, { id: string }>({
      query: ({ id }) => ({
        url: `/businessPlan/${id}`,
        method: "GET"
      })
    }),
    GenerateBusinessPlan: builder.mutation<ListResponse<BusinessPlanDetail>, { BusinessPlan: Partial<any> }>({
      query: ({ BusinessPlan }) => ({
        url: `/businessPlan/generate`,
        method: "POST",
        data: BusinessPlan
      })
    }),
    SaveBusinessPlan: builder.mutation<ListResponse<BusinessPlanDetail>, { BusinessPlan: Partial<any> }>({
      query: ({ BusinessPlan }) => ({
        url: `/businessPlan/saveBusinessPlan`,
        method: "PUT",
        data: BusinessPlan
      })
    }),
    LockBusinessPlan: builder.mutation<ListResponse<BusinessPlanDetail>, { id: string }>({
      query: ({ id }) => ({
        url: `/businessPlan/lockBusinessPlan`,
        method: "GET",
        params: { id }
      })
    }),
    DeleteBusinessPlan: builder.mutation<payloadResult, { ids: string[] }>({
      query: ({ ids }) => ({
        url: `/businessPlan/delete`,
        method: "DELETE",
        data: [...ids]
      }),
      invalidatesTags: (result) => (result ? [{ type: "BusinessPlanService", id: "LIST" }] : [])
    })
  })
});

export const GetFileExcelBusinessPlanExcel = async (id: string) => {
  const url = `${globalVariable.urlServerApi}/api/v1/businessPlan/exportBusinessPlan`;
  return await axios.get(url, {
    params: { id },
    responseType: "blob",
    headers: {
      Authorization: `Bearer ${getCookie("jwt")}`
    }
  });
};

export const {
  useGetListBusinessPlanQuery,
  useGenerateBusinessPlanMutation,
  useGetBusinessPlanByIdQuery,
  useSaveBusinessPlanMutation,
  useLockBusinessPlanMutation,
  useDeleteBusinessPlanMutation
} = BusinessPlanService;
