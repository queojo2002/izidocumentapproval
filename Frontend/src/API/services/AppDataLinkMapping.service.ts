import { axiosBaseQuery } from "@API/http/axiosBaseQuery";
import { createApi } from "@reduxjs/toolkit/query/react";
import { AppDataLinkMappingDTO } from "~/models/AppDataLinkMappingDTO";
import { ListResponse, pagination, payloadResult } from "~/models/common";

export const AppDataLinkMappingService = createApi({
  reducerPath: "AppDataLinkMappingService",
  tagTypes: ["AppDataLinkMappingService"],
  baseQuery: axiosBaseQuery(),
  endpoints: (builder) => ({
    GetListAppDataLinkMapping: builder.query<ListResponse<AppDataLinkMappingDTO>, pagination>({
      query: ({ pageSize, pageNumber, searchText }): any => ({
        url: `/appDataLinkMapping/getListAppDataLinkMapping`,
        params: { pageSize, pageNumber, searchText }
      }),
      providesTags(result) {
        if (result && result.listPayload) {
          const { listPayload } = result;
          return [
            ...listPayload.map(({ id }) => ({ type: "AppDataLinkMappingService" as const, id })),
            {
              type: "AppDataLinkMappingService" as const,
              id: "LIST"
            }
          ];
        }
        return [{ type: "AppDataLinkMappingService", id: "LIST" }];
      }
    }),
    GetAppDataLinkMappingById: builder.query<ListResponse<AppDataLinkMappingDTO>, { idAppDataLinkMapping: string }>({
      query: ({ idAppDataLinkMapping }): any => ({
        url: `/appDataLinkMapping/getAppDataLinkMappingById`,
        params: { idAppDataLinkMapping }
      }),
      providesTags: (result, error, arg) => [{ type: "AppDataLinkMappingService", id: arg.idAppDataLinkMapping }]
    }),
    GetLinkMappingByConfigAndTargetField: builder.query<
      ListResponse<AppDataLinkMappingDTO>,
      { appDataLinkConfigId: string; appFieldTargetId: string }
    >({
      query: ({ appDataLinkConfigId, appFieldTargetId }): any => ({
        url: `/appDataLinkMapping/getLinkMappingByConfigAndTarget`,
        params: { appDataLinkConfigId, appFieldTargetId }
      }),
      providesTags: (result, error, arg) => [{ type: "AppDataLinkMappingService", id: arg.appDataLinkConfigId }]
    }),
    InsertAppDataLinkMapping: builder.mutation<payloadResult, { AppDataLinkMapping: Partial<AppDataLinkMappingDTO> }>({
      query: ({ AppDataLinkMapping }) => ({
        url: `/appDataLinkMapping/insertAppDataLinkMapping`,
        method: "POST",
        data: AppDataLinkMapping
      }),
      invalidatesTags: (result) => (result ? [{ type: "AppDataLinkMappingService", id: "LIST" }] : [])
    }),
    UpdateAppDataLinkMapping: builder.mutation<payloadResult, { AppDataLinkMapping: Partial<AppDataLinkMappingDTO> }>({
      query: ({ AppDataLinkMapping }) => ({
        url: `/appDataLinkMapping/updateAppDataLinkMapping`,
        method: "PUT",
        data: AppDataLinkMapping
      }),
      invalidatesTags: (result, error, arg) =>
        result ? [{ type: "AppDataLinkMappingService", id: arg.AppDataLinkMapping.id }] : []
    }),
    DeleteAppDataLinkMapping: builder.mutation<payloadResult, { listId: string[] }>({
      query: ({ listId }) => ({
        url: `/appDataLinkMapping/deleteAppDataLinkMapping`,
        method: "DELETE",
        data: listId
      }),
      invalidatesTags: (result) => (result ? [{ type: "AppDataLinkMappingService", id: "LIST" }] : [])
    })
  })
});

// export const getFileApp = (fileNameId: string) => {
//   return `${globalVariable.urlServerApi}/api/v1/app/getFileApp?fileNameId=${fileNameId}`;
// };

export const {
  useGetListAppDataLinkMappingQuery,
  useGetAppDataLinkMappingByIdQuery,
  useInsertAppDataLinkMappingMutation,
  useUpdateAppDataLinkMappingMutation,
  useDeleteAppDataLinkMappingMutation,
  useGetLinkMappingByConfigAndTargetFieldQuery
} = AppDataLinkMappingService;
