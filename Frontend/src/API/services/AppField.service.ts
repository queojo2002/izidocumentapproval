import { axiosBaseQuery } from "@API/http/axiosBaseQuery";
import { AppFieldDTO } from "@models/AppFieldDTO";
import { createApi } from "@reduxjs/toolkit/query/react";
import { globalVariable } from "~/globalVariable";
import { AppFieldCustomDTO } from "~/models/AppFieldCustomDTO";
import { ListResponse, pagination, payloadResult } from "~/models/common";
import { UserDTO } from "~/models/userDto";

export const AppFieldService = createApi({
  reducerPath: "AppFieldService",
  tagTypes: ["AppFieldService"],
  baseQuery: axiosBaseQuery(),
  endpoints: (builder) => ({
    GetListAppField: builder.query<ListResponse<AppFieldDTO>, pagination>({
      query: ({ pageSize, pageNumber }): any => ({
        url: `/AppField/getListAppField`,
        params: { pageSize, pageNumber }
      }),
      providesTags(result) {
        if (result && result.listPayload) {
          const { listPayload } = result;
          return [
            ...listPayload.map(({ id }) => ({ type: "AppFieldService" as const, id })),
            {
              type: "AppFieldService" as const,
              id: "LIST"
            }
          ];
        }
        return [{ type: "AppFieldService", id: "LIST" }];
      }
    }),
    GetAppFieldByAppId: builder.query<ListResponse<AppFieldDTO>, { appId: string }>({
      query: ({ appId }): any => ({
        url: `/AppField/getAppFieldByAppId`,
        params: { appId }
      }),
      providesTags(result) {
        if (result && result.listPayload) {
          const { listPayload } = result;
          return [
            ...listPayload.map(({ id }) => ({ type: "AppFieldService" as const, id })),
            {
              type: "AppFieldService" as const,
              id: "LIST"
            }
          ];
        }
        return [{ type: "AppFieldService", id: "LIST" }];
      }
    }),
    GetAppFieldByAppCode: builder.query<ListResponse<AppFieldCustomDTO>, { appCode: string; typeGet: number }>({
      query: ({ appCode, typeGet }): any => ({
        url: `/AppField/getAppFieldByAppCode`,
        params: { appCode, typeGet }
      }),
      providesTags: (result, error, arg) => [{ type: "AppFieldService", id: arg.appCode }]
    }),

    GetAppFieldByAppCodeHistory: builder.query<ListResponse<AppFieldCustomDTO>, { appCode: string }>({
      query: ({ appCode }): any => ({
        url: `/AppField/getAppFieldByAppCodeHistory`,
        params: { appCode }
      }),
      providesTags: (result, error, arg) => [{ type: "AppFieldService", id: arg.appCode }]
    }),

    GetAppFieldById: builder.query<ListResponse<AppFieldDTO>, { idAppField: string }>({
      query: ({ idAppField }): any => ({
        url: `/AppField/getAppFieldById`,
        params: { idAppField }
      }),
      providesTags: (result, error, arg) => [{ type: "AppFieldService", id: arg.idAppField }]
    }),
    GetCustomAppFieldByAppId: builder.query<ListResponse<AppFieldCustomDTO>, { appId: string }>({
      query: ({ appId }): any => ({
        url: `/AppField/getCustomAppFieldByAppId`,
        params: { appId }
      }),
      providesTags: (result, error, arg) => [{ type: "AppFieldService", id: arg.appId }]
    }),
    InsertAppField: builder.mutation<payloadResult, { AppField: Partial<AppFieldDTO> }>({
      query: ({ AppField }) => ({
        url: `/AppField/insertAppField`,
        method: "POST",
        data: AppField
      }),
      invalidatesTags: (result) => (result ? [{ type: "AppFieldService", id: "LIST" }] : [])
    }),
    InsertDynamicData: builder.mutation<payloadResult, { data: Record<string, any> }>({
      query: (rawData) => {
        return {
          url: `/AppField/insertData`,
          method: "POST",
          data: rawData
        };
      },
      invalidatesTags: (result) => (result ? [{ type: "AppFieldService", id: "LIST" }] : [])
    }),

    UpdateDynamicData: builder.mutation<payloadResult, { data: Record<string, any> }>({
      query: (rawData) => {
        return {
          url: `/AppField/updateData`,
          method: "POST",
          data: rawData
        };
      },
      invalidatesTags: (result) => (result ? [{ type: "AppFieldService", id: "LIST" }] : [])
    }),

    // UpdateDynamicData: builder.mutation<payloadResult, { data: Record<string, any> }>({
    //   query: ({ data }) => ({
    //     url: `/AppField/updateData`,
    //     method: "POST",
    //     data: {
    //       data
    //     }
    //   }),
    //   invalidatesTags: (result) => (result ? [{ type: "AppFieldService", id: "LIST" }] : [])
    // }),

    UpdateAppField: builder.mutation<payloadResult, { AppField: Partial<AppFieldDTO> }>({
      query: ({ AppField }) => ({
        url: `/AppField/updateAppField`,
        method: "PUT",
        data: AppField
      }),
      invalidatesTags: (result, error, arg) => (result ? [{ type: "AppFieldService", id: arg.AppField.id }] : [])
    }),
    GetAllProvincesWithWards: builder.query<any, void>({
      query: () => ({
        url: "/AppField/GetAllProvincesWithWards",
        method: "GET"
      })
    }),
    DeleteAppField: builder.mutation<payloadResult, { listId: string[] }>({
      query: ({ listId }) => ({
        url: `/AppField/deleteAppField`,
        method: "DELETE",
        data: listId
      }),
      invalidatesTags: (result) => (result ? [{ type: "AppFieldService", id: "LIST" }] : [])
    }),
    GetAllUsers: builder.query<{ listPayload: UserDTO[] }, void>({
      query: () => ({
        url: "/AppField/getAllUsers",
        method: "GET"
      })
    })
  })
});

export const GetFileByAppField = (fileNameId: string, fileName: string) => {
  return `${globalVariable.urlServerApi}/api/v1/AppField/getFileByAppField?fileNameId=${fileNameId}&fileName=${fileName}`;
};

export const {
  useGetListAppFieldQuery,
  useGetAppFieldByIdQuery,
  useInsertAppFieldMutation,
  useUpdateAppFieldMutation,
  useDeleteAppFieldMutation,
  useGetAppFieldByAppIdQuery,
  useLazyGetAppFieldByAppIdQuery,
  useLazyGetAppFieldByIdQuery,
  useInsertDynamicDataMutation,
  useGetCustomAppFieldByAppIdQuery,
  useUpdateDynamicDataMutation,
  useGetAppFieldByAppCodeQuery,
  useLazyGetAppFieldByAppCodeQuery,
  useGetAppFieldByAppCodeHistoryQuery,
  useLazyGetAppFieldByAppCodeHistoryQuery,
  useGetAllProvincesWithWardsQuery,
  useGetAllUsersQuery
} = AppFieldService;
