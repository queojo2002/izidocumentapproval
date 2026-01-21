import { axiosBaseQuery } from "@API/http/axiosBaseQuery";
import { AppDTO } from "@models/AppDTO";
import { createApi } from "@reduxjs/toolkit/query/react";
import axios from "axios";
import { globalVariable } from "~/globalVariable";
import { AppFieldCustomDTO, AppTaskStatisticsDTO } from "~/models/AppFieldCustomDTO";
import { AppFileDTO } from "~/models/AppFileDTO";
import { AppForwardingDTO } from "~/models/appForwardingDTO";
import { AppForwardingLogDTO } from "~/models/AppForwardingLogDTO";
import { AppLogDTO } from "~/models/AppLogDTO";
import { AppPermissionsDTO } from "~/models/AppPermissions";
import { ListResponse, pagination, payloadResult } from "~/models/common";
import { PrintAttachmentMappingsDTO } from "~/models/PrintAttachmentMappingsDTO";
import { PrintFileDTO } from "~/models/PrintFileDTO";
import { HandleError } from "~/package/admin/components";
import { getCookie } from "~/units";
import { AppFilterDTO } from "./../../models/AppFilterDTO";

export const AppService = createApi({
  reducerPath: "AppService",
  tagTypes: ["AppService"],
  baseQuery: axiosBaseQuery(),
  endpoints: (builder) => ({
    GetListApp: builder.query<ListResponse<AppDTO>, pagination>({
      query: ({ pageSize, pageNumber, searchText }): any => ({
        url: `/app/getListApp`,
        params: { pageSize, pageNumber, searchText }
      }),
      providesTags(result) {
        if (result && result.listPayload) {
          const { listPayload } = result;
          return [
            ...listPayload.map(({ id }) => ({ type: "AppService" as const, id })),
            {
              type: "AppService" as const,
              id: "LIST"
            }
          ];
        }
        return [{ type: "AppService", id: "LIST" }];
      }
    }),
    GetListAppType: builder.query<ListResponse<AppDTO>, pagination>({
      query: ({ pageSize, pageNumber, searchText }): any => ({
        url: `/app/getListAppType`,
        params: { pageSize, pageNumber, searchText }
      }),
      providesTags(result) {
        if (result && result.listPayload) {
          const { listPayload } = result;
          return [
            ...listPayload.map(({ id }) => ({ type: "AppService" as const, id })),
            {
              type: "AppService" as const,
              id: "LIST"
            }
          ];
        }
        return [{ type: "AppService", id: "LIST" }];
      }
    }),
    GetListAppByType: builder.query<
      ListResponse<AppDTO>,
      { pageSize: number; pageNumber: number; type: number; searchText?: string }
    >({
      query: ({ pageSize, pageNumber, type, searchText }) => ({
        url: `/app/getListAppByType`,
        method: "GET",
        params: { pageSize, pageNumber, type, searchText }
      }),
      providesTags(result) {
        if (result && result.listPayload) {
          const { listPayload } = result;
          return [
            ...listPayload.map(({ id }) => ({ type: "AppService" as const, id })),
            { type: "AppService" as const, id: "LIST" }
          ];
        }
        return [{ type: "AppService", id: "LIST" }];
      }
    }),
    GetListAppNoMenuApp: builder.query<ListResponse<AppDTO>, pagination>({
      query: ({ pageSize, pageNumber, searchText }): any => ({
        url: `/app/getListAppNoMenuApp`,
        params: { pageSize, pageNumber, searchText }
      }),
      providesTags(result) {
        if (result && result.listPayload) {
          const { listPayload } = result;
          return [
            ...listPayload.map(({ id }) => ({ type: "AppService" as const, id })),
            {
              type: "AppService" as const,
              id: "LIST"
            }
          ];
        }
        return [{ type: "AppService", id: "LIST" }];
      }
    }),
    GetListAppByCreatedBy: builder.query<ListResponse<AppDTO>, pagination>({
      query: ({ pageSize, pageNumber }): any => ({
        url: `/app/getListAppByCreatedBy`,
        params: { pageSize, pageNumber }
      }),
      providesTags(result) {
        if (result && result.listPayload) {
          const { listPayload } = result;
          return [
            ...listPayload.map(({ id }) => ({ type: "AppService" as const, id })),
            {
              type: "AppService" as const,
              id: "LIST"
            }
          ];
        }
        return [{ type: "AppService", id: "LIST" }];
      }
    }),
    GetAppById: builder.query<ListResponse<AppDTO>, { idApp: string }>({
      query: ({ idApp }): any => ({
        url: `/app/getAppById`,
        params: { idApp }
      }),
      providesTags: (result, error, arg) => [{ type: "AppService", id: arg.idApp }]
    }),
    GetPrintFileById: builder.query<ListResponse<PrintFileDTO>, { appId: string }>({
      query: ({ appId }): any => ({
        url: `/app/getListPrintFile`,
        params: { appId }
      }),
      providesTags: (result, error, arg) => [{ type: "AppService", id: arg.appId }]
    }),
    GetDataInApp: builder.query<ListResponse<AppFieldCustomDTO>, { appFilter: Partial<AppFilterDTO> }>({
      query: ({ appFilter }): any => ({
        url: `/app/getDataInApp`,
        method: "POST",
        data: appFilter
      }),
      providesTags: (result, error, arg) => [{ type: "AppService", id: arg.appFilter.appId }]
    }),
    GetStatisticsApp: builder.query<ListResponse<AppFieldCustomDTO>, { appFilter: Partial<AppFilterDTO> }>({
      query: ({ appFilter }): any => ({
        url: `/app/statisticsApp`,
        method: "POST",
        data: appFilter
      }),
      providesTags: (result, error, arg) => [{ type: "AppService", id: arg.appFilter.appId }]
    }),
    GetStatisticsAppRange: builder.query<ListResponse<AppFieldCustomDTO>, { appFilter: Partial<AppFilterDTO> }>({
      query: ({ appFilter }): any => ({
        url: `/app/statisticsAppRange`,
        method: "POST",
        data: appFilter
      }),
      providesTags: (result, error, arg) => [{ type: "AppService", id: arg.appFilter.appId }]
    }),
    GetStatisticsAppByQuarter: builder.query<ListResponse<AppFieldCustomDTO>, { appFilter: Partial<AppFilterDTO> }>({
      query: ({ appFilter }): any => ({
        url: `/app/statisticsAppQuarter`,
        method: "POST",
        data: appFilter
      })
    }),
    GetStatisticsAppByMonth: builder.query<ListResponse<AppFieldCustomDTO>, { appFilter: Partial<AppFilterDTO> }>({
      query: ({ appFilter }): any => ({
        url: `/app/statisticsAppMonth`,
        method: "POST",
        data: appFilter
      })
    }),
    GetStatisticsAppDay: builder.query<ListResponse<AppFieldCustomDTO>, { appFilter: Partial<AppFilterDTO> }>({
      query: ({ appFilter }): any => ({
        url: `/app/statisticsAppDay`,
        method: "POST",
        data: appFilter
      })
    }),
    GetListRolePermissionByAppId: builder.query<ListResponse<AppPermissionsDTO>, { appId: string }>({
      query: ({ appId }): any => ({
        url: `/app/permissions/role/${appId}`
      }),
      providesTags: (result, error, arg) => [{ type: "AppService", id: arg.appId }]
    }),
    GetListUnitPermissionByAppId: builder.query<ListResponse<AppPermissionsDTO>, { appId: string }>({
      query: ({ appId }): any => ({
        url: `/app/permissions/unit/${appId}`
      }),
      providesTags: (result, error, arg) => [{ type: "AppService", id: arg.appId }]
    }),
    GetListLog: builder.query<ListResponse<AppLogDTO>, { idApp: string }>({
      query: ({ idApp }): any => ({
        url: `/app/getListLog`,
        params: { idApp }
      }),
      providesTags: (result, error, arg) => [{ type: "AppService", id: arg.idApp }]
    }),
    GetListLogByItemId: builder.query<ListResponse<AppLogDTO>, { itemId: string }>({
      query: ({ itemId }): any => ({
        url: `/app/getListAppLogByItemId`,
        params: { itemId }
      }),
      providesTags: (result, error, arg) => [{ type: "AppService", id: arg.itemId }]
    }),

    GetAppByAppId: builder.query<any, { appId: string; idTableNew: string }>({
      query: ({ appId, idTableNew }): any => ({
        url: `/app/getAppByAppId`,
        params: { appId, idTableNew }
      }),
      providesTags: (r, e, arg) => [
        { type: "AppService", id: "LIST" },
        { type: "AppService", id: arg.appId },
        { type: "AppService", id: `${arg.appId}_${arg.idTableNew}` }
      ]
    }),
    GetAppFileByApp: builder.query<
      ListResponse<AppFileDTO>,
      { pageSize: number; pageNumber: number; appId: string; itemId: string }
    >({
      query: ({ pageSize, pageNumber, appId, itemId }): any => ({
        url: `/app/getListAppFileByApp`,
        params: { pageSize, pageNumber, appId, itemId: itemId ?? "" }
      }),
      providesTags: (result, error, arg) => [{ type: "AppService", id: arg.appId }]
    }),
    InsertApp: builder.mutation<payloadResult, { App: Partial<AppDTO> }>({
      query: ({ App }) => ({
        url: `/app/insertApp`,
        method: "POST",
        data: App
      }),
      invalidatesTags: (result) => (result ? [{ type: "AppService", id: "LIST" }] : [])
    }),
    InsertAppFile: builder.mutation<payloadResult, { AppFile: Partial<AppFileDTO> }>({
      query: ({ AppFile }) => ({
        url: `/app/insertAppFile`,
        method: "POST",
        data: AppFile
      })
    }),
    UpdateApp: builder.mutation<payloadResult, { App: Partial<AppDTO> }>({
      query: ({ App }) => ({
        url: `/app/updateApp`,
        method: "PUT",
        data: App
      }),
      invalidatesTags: (result, error, arg) => (result ? [{ type: "AppService", id: arg.App.id }] : [])
    }),
    DeleteApp: builder.mutation<payloadResult, { listId: string[] }>({
      query: ({ listId }) => ({
        url: `/app/deleteApp`,
        method: "DELETE",
        data: listId
      }),
      invalidatesTags: (result) => (result ? [{ type: "AppService", id: "LIST" }] : [])
    }),
    ActiveListApp: builder.mutation<payloadResult, { idsApp: string[] }>({
      query: ({ idsApp }) => ({
        url: `/app/activeListApp`,
        method: "POST",
        data: idsApp
      }),
      invalidatesTags: (result) => (result ? [{ type: "AppService", id: "LIST" }] : [])
    }),
    InsertPermissions: builder.mutation<payloadResult, { AppPermissions: Partial<AppPermissionsDTO> }>({
      query: ({ AppPermissions }) => ({
        url: `/app/permissions`,
        method: "POST",
        data: AppPermissions
      }),
      invalidatesTags: (result) => (result ? [{ type: "AppService", id: "LIST" }] : [])
    }),
    DeleteDataByApp: builder.mutation<payloadResult, { listIdTableNew: string[]; appId: string }>({
      query: ({ listIdTableNew, appId }) => ({
        url: `/app/deleteData`,
        method: "DELETE",
        data: { listIdTableNew, appId }
      }),
      invalidatesTags: (result) => (result ? [{ type: "AppService", id: "LIST" }] : [])
    }),
    DeleteAppFile: builder.mutation<payloadResult, { ids: string[] }>({
      query: ({ ids }) => ({
        url: `/app/deleteListAppFile`,
        method: "DELETE",
        data: ids
      })
    }),
    GetDatasAppsByRecordCountAsync: builder.query<ListResponse<AppTaskStatisticsDTO>, void>({
      query: (): any => ({
        url: `/app/getDataAppByRecordCountAsync`
      }),
      providesTags: [{ type: "AppService", id: "LIST" }]
    }),
    InsertAppForwarding: builder.mutation<payloadResult, Partial<AppForwardingDTO>>({
      query: (Discussion) => ({
        url: `/AppForwarding/insertAppForwarding`,
        method: "POST",
        data: Discussion
      }),
      invalidatesTags: [{ type: "AppService", id: "LIST" }]
    }),
    GetListAppForwardingByAppId: builder.query<
      ListResponse<AppForwardingDTO>,
      { pageSize: number; pageNumber: number; appId: string; idTableNew: string }
    >({
      query: ({ pageSize, pageNumber, appId, idTableNew }) => ({
        url: `/AppForwarding/getListAppForwardingByAppId`,
        method: "GET",
        params: { pageSize, pageNumber, appId, idTableNew }
      }),
      providesTags(result) {
        if (result && result.listPayload) {
          const { listPayload } = result;
          return [
            ...listPayload.map(({ id }) => ({ type: "AppService" as const, id })),
            { type: "AppService" as const, id: "LIST" }
          ];
        }
        return [{ type: "AppService", id: "LIST" }];
      }
    }),
    GetListAppForwardingLog: builder.query<ListResponse<AppForwardingLogDTO>, { itemId: string }>({
      query: ({ itemId }) => ({
        url: `/AppForwarding/getListAppForwardingLog`,
        method: "GET",
        params: { itemId }
      }),
      providesTags(result) {
        if (result && result.listPayload) {
          const { listPayload } = result;
          return [
            ...listPayload.map(({ id }) => ({ type: "AppService" as const, id })),
            { type: "AppService" as const, id: "LIST" }
          ];
        }
        return [{ type: "AppService", id: "LIST" }];
      }
    }),
    InsertPrintFile: builder.mutation<payloadResult, { PrintAttachmentMappings: Partial<PrintAttachmentMappingsDTO> }>({
      query: ({ PrintAttachmentMappings }) => ({
        url: `/app/insertPrintFile`,
        method: "POST",
        data: PrintAttachmentMappings
      }),
      invalidatesTags: (result) => (result ? [{ type: "AppService", id: "LIST" }] : [])
    }),
    DeleteAppForwarding: builder.mutation<payloadResult, { ids: string[] }>({
      query: ({ ids }) => ({
        url: `/AppForwarding/deleteAppForwarding`,
        method: "DELETE",
        data: ids
      }),
      invalidatesTags: [{ type: "AppService", id: "LIST" }]
    })
  })
});

export const PreviewWord = async (appId: string, idTableNew: string) => {
  const url = `${globalVariable.urlServerApi}/api/v1/app/previewWord?appId=${appId}&idTableNew=${idTableNew}`;
  try {
    return await axios.get(url, {
      responseType: "blob",
      headers: {
        Authorization: `Bearer ${getCookie("jwt")}`
      }
    });
  } catch (error: any) {
    await HandleError(error);
  }
};

export const DownloadExcelDynamic = async (appFilter: AppFilterDTO) => {
  const url = `${globalVariable.urlServerApi}/api/v1/app/exportExcelDynamic`;

  try {
    return await axios.post(url, appFilter, {
      responseType: "blob",
      headers: {
        Authorization: `Bearer ${getCookie("jwt")}`
      }
    });
  } catch (error) {
    console.error("Error fetching Word file:", error);
    throw error;
  }
};

export const DownloadWord = async (appId: string, idTableNew: string, referenceCode: string, type: string) => {
  const url = `${globalVariable.urlServerApi}/api/v1/app/exportWord?appId=${appId}&idTableNew=${idTableNew}&type=${type}`;

  try {
    const response = await axios.get(url, {
      responseType: "blob",
      headers: {
        Authorization: `Bearer ${getCookie("jwt")}`
      }
    });
    const blob = new Blob([response.data], {
      type: "application/vnd.openxmlformats-officedocument.wordprocessingml.document"
    });

    const urlBlob = window.URL.createObjectURL(blob);
    const link = document.createElement("a");

    link.href = urlBlob;
    if (type === "pdf") {
      link.setAttribute("download", `Phieu_${referenceCode}.pdf`);
    } else {
      link.setAttribute("download", `Phieu_${referenceCode}.docx`);
    }
    document.body.appendChild(link);
    link.click();
    link.remove();

    return true;
  } catch (error) {
    console.error("Error downloading Word:", error);
    throw error;
  }
};

export const DownloadExcel = async (appId: string, idTableNew: string, referenceCode: string) => {
  const url = `${globalVariable.urlServerApi}/api/v1/app/exportExcel?appId=${appId}&idTableNew=${idTableNew}`;

  try {
    const response = await axios.post(
      url,
      {},
      {
        responseType: "blob",
        headers: {
          Authorization: `Bearer ${getCookie("jwt")}`
        }
      }
    );
    const blob = new Blob([response.data], {
      type: "application/vnd.openxmlformats-officedocument.spreadsheetml.sheet"
    });

    const urlBlob = window.URL.createObjectURL(blob);
    const link = document.createElement("a");

    link.href = urlBlob;
    link.setAttribute("download", `Phieu_${referenceCode}.xlsx`);
    document.body.appendChild(link);
    link.click();
    link.remove();

    return true;
  } catch (error) {
    console.error("Error downloading Word:", error);
    throw error;
  }
};

export const {
  useGetListAppQuery,
  useGetListAppTypeQuery,
  useGetListAppNoMenuAppQuery,
  useGetListAppByCreatedByQuery,
  useGetAppByIdQuery,
  useLazyGetAppByIdQuery,
  useGetListLogQuery,
  useInsertAppMutation,
  useUpdateAppMutation,
  useDeleteAppMutation,
  useGetAppByAppIdQuery,
  useDeleteDataByAppMutation,
  useActiveListAppMutation,
  useInsertPermissionsMutation,
  useGetListRolePermissionByAppIdQuery,
  useGetListUnitPermissionByAppIdQuery,
  useLazyGetListRolePermissionByAppIdQuery,
  useLazyGetListUnitPermissionByAppIdQuery,
  useLazyGetDataInAppQuery,
  useLazyGetStatisticsAppQuery,
  useGetListAppByTypeQuery,
  useLazyGetStatisticsAppByQuarterQuery,
  useLazyGetStatisticsAppByMonthQuery,
  useLazyGetStatisticsAppDayQuery,
  useGetAppFileByAppQuery,
  useInsertAppFileMutation,
  useDeleteAppFileMutation,
  useLazyGetStatisticsAppRangeQuery,
  useGetDatasAppsByRecordCountAsyncQuery,
  useInsertAppForwardingMutation,
  useGetListAppForwardingByAppIdQuery,
  useDeleteAppForwardingMutation,
  useGetListAppForwardingLogQuery,
  useGetListLogByItemIdQuery,
  useInsertPrintFileMutation,
  useGetPrintFileByIdQuery
} = AppService;
