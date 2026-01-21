import { axiosBaseQuery } from "@API/http/axiosBaseQuery";
import { createApi } from "@reduxjs/toolkit/query/react";
import { globalVariable } from "~/globalVariable";
import { ListResponse, pagination, payloadResult } from "~/models/common";
import { CompanyInfoDTO } from "~/models/CompanyInfoDTO";

export const CompanyInfoApisService = createApi({
  reducerPath: "CompanyInfoApisService",
  tagTypes: ["CompanyInfoApisService"],
  baseQuery: axiosBaseQuery(),
  endpoints: (builder) => ({
    GetListCompanyInfo: builder.query<ListResponse<CompanyInfoDTO>, pagination>({
      query: (pagination) => ({
        url: `/CompanyInfo/getListCompanyInfo`,
        params: pagination,
        method: "GET"
      }),
      providesTags(result) {
        if (result && result.listPayload) {
          const { listPayload } = result;
          return [
            ...listPayload.map(({ id }) => ({ type: "CompanyInfoApisService" as const, id })),
            {
              type: "CompanyInfoApisService" as const,
              id: "LIST"
            }
          ];
        }
        return [{ type: "CompanyInfoApisService", id: "LIST" }];
      }
    }),

    GetCompanyInfoById: builder.query<ListResponse<CompanyInfoDTO>, { idCompanyInfo: string }>({
      query: ({ idCompanyInfo }) => ({
        url: `/CompanyInfo/getCompanyInfoById`,
        params: { idCompanyInfo },
        method: "GET"
      }),
      providesTags: (result, error, arg) => [{ type: "CompanyInfoApisService", id: arg.idCompanyInfo }]
    }),

    UpdateCompanyInfo: builder.mutation<payloadResult, { id: string; CompanyInfo: Partial<CompanyInfoDTO> }>({
      query: ({ id, CompanyInfo }) => ({
        url: `/companyInfo/updateCompanyInfo/${id}`,
        method: "PUT",
        data: CompanyInfo
      }),
      invalidatesTags: (result, error, arg) => [{ type: "CompanyInfoApisService", id: arg.id }]
    }),

    InsertCompanyInfo: builder.mutation<payloadResult, CompanyInfoDTO>({
      query: (CompanyInfo) => ({
        url: `/companyInfo/insertCompanyInfo`,
        method: "POST",
        data: CompanyInfo
      }),
      invalidatesTags: (result) => (result ? [{ type: "CompanyInfoApisService", id: "LIST" }] : [])
    }),
    DeleteCompanyInfo: builder.mutation<payloadResult, { idsCompanyInfo: string[] }>({
      query: ({ idsCompanyInfo }) => ({
        url: `/companyInfo/deleteCompanyInfo`,
        method: "DELETE",
        data: idsCompanyInfo
      }),
      invalidatesTags: [{ type: "CompanyInfoApisService", id: "LIST" }]
    })
  })
});

export const getFileImageCompanyInfo = (fileNameId: string) => {
  return `${globalVariable.urlServerApi}/api/v1/CompanyInfo/getFileImage?fileNameId=${fileNameId}`;
};
export const {
  useGetListCompanyInfoQuery,
  useGetCompanyInfoByIdQuery,
  useUpdateCompanyInfoMutation,
  useInsertCompanyInfoMutation,
  useDeleteCompanyInfoMutation
} = CompanyInfoApisService;
