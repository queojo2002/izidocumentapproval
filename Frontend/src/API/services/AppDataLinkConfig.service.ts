import { axiosBaseQuery } from "@API/http/axiosBaseQuery";
import { createApi } from "@reduxjs/toolkit/query/react";
import { AppDataLinkConfigDTO } from "~/models/AppDataLinkConfigDTO";
import { ListResponse, pagination, payloadResult } from "~/models/common";

export const AppDataLinkConfigService = createApi({
  reducerPath: "AppDataLinkConfigService",
  tagTypes: ["AppDataLinkConfigService"],
  baseQuery: axiosBaseQuery(),
  endpoints: (builder) => ({
    GetListAppDataLinkConfig: builder.query<ListResponse<AppDataLinkConfigDTO>, pagination>({
      query: ({ pageSize, pageNumber, searchText }): any => ({
        url: `/appDataLinkConfig/getListAppDataLinkConfig`,
        params: { pageSize, pageNumber, searchText }
      }),
      providesTags(result) {
        if (result && result.listPayload) {
          const { listPayload } = result;
          return [
            ...listPayload.map(({ id }) => ({ type: "AppDataLinkConfigService" as const, id })),
            {
              type: "AppDataLinkConfigService" as const,
              id: "LIST"
            }
          ];
        }
        return [{ type: "AppDataLinkConfigService", id: "LIST" }];
      }
    }),
    GetListAppDataLinkConfigBySourceAppId: builder.query<ListResponse<AppDataLinkConfigDTO>, { sourceAppId: string }>({
      query: ({ sourceAppId }): any => ({
        url: `/appDataLinkConfig/getListAppDataLinkConfigBySourceAppId`,
        params: { sourceAppId }
      }),
      providesTags: (result, error, arg) => [{ type: "AppDataLinkConfigService", id: arg.sourceAppId }]
    }),
    GetAppDataLinkConfigById: builder.query<ListResponse<AppDataLinkConfigDTO>, { idAppDataLinkConfig: string }>({
      query: ({ idAppDataLinkConfig }): any => ({
        url: `/appDataLinkConfig/getAppDataLinkConfigById`,
        params: { idAppDataLinkConfig }
      }),
      providesTags: (result, error, arg) => [{ type: "AppDataLinkConfigService", id: arg.idAppDataLinkConfig }]
    }),
    InsertAppDataLinkConfig: builder.mutation<payloadResult, { AppDataLinkConfig: Partial<AppDataLinkConfigDTO> }>({
      query: ({ AppDataLinkConfig }) => ({
        url: `/appDataLinkConfig/insertAppDataLinkConfig`,
        method: "POST",
        data: AppDataLinkConfig
      }),
      invalidatesTags: (result) => (result ? [{ type: "AppDataLinkConfigService", id: "LIST" }] : [])
    }),
    UpdateAppDataLinkConfig: builder.mutation<payloadResult, { AppDataLinkConfig: Partial<AppDataLinkConfigDTO> }>({
      query: ({ AppDataLinkConfig }) => ({
        url: `/appDataLinkConfig/updateAppDataLinkConfig`,
        method: "PUT",
        data: AppDataLinkConfig
      }),
      invalidatesTags: (result, error, arg) =>
        result ? [{ type: "AppDataLinkConfigService", id: arg.AppDataLinkConfig.id }] : []
    }),
    DeleteAppDataLinkConfig: builder.mutation<payloadResult, { ids: string[] }>({
      query: ({ ids }) => ({
        url: `/appDataLinkConfig/deleteAppDataLinkConfig`,
        method: "DELETE",
        data: ids
      }),
      invalidatesTags: (result) => (result ? [{ type: "AppDataLinkConfigService", id: "LIST" }] : [])
    })
  })
});

// export const getFileApp = (fileNameId: string) => {
//   return `${globalVariable.urlServerApi}/api/v1/app/getFileApp?fileNameId=${fileNameId}`;
// };

export const {
  useGetListAppDataLinkConfigQuery,
  useGetListAppDataLinkConfigBySourceAppIdQuery,
  useGetAppDataLinkConfigByIdQuery,
  useInsertAppDataLinkConfigMutation,
  useUpdateAppDataLinkConfigMutation,
  useDeleteAppDataLinkConfigMutation
} = AppDataLinkConfigService;
