import { axiosBaseQuery } from "@API/http/axiosBaseQuery";
import { NotificationDTO } from "@models/notificationDTO";
import { createApi } from "@reduxjs/toolkit/query/react";
import { ListResponse, payloadResult } from "~/models/common";

export const NotificationService = createApi({
  reducerPath: "NotificationService",
  tagTypes: ["NotificationService"],
  baseQuery: axiosBaseQuery(),
  endpoints: (builder) => ({
    GetListNotification: builder.query<ListResponse<NotificationDTO>, { pageSize: number; pageNumber: number }>({
      query: ({ pageSize, pageNumber }: { pageSize: number; pageNumber: number }) => ({
        url: `/Notification/GetListNotification`,
        method: "GET",
        params: { pageSize, pageNumber }
      }),
      keepUnusedDataFor: 60 * 60
    }),
    GetListNotificationAvailable: builder.query<
      ListResponse<NotificationDTO>,
      {
        pageSize: number;
        pageNumber: number;
      }
    >({
      query: ({ pageSize, pageNumber }: { pageSize: number; pageNumber: number }) => ({
        url: `/Notification/getListNotificationAvailable`,
        method: "GET",
        params: { pageSize, pageNumber }
      }),
      keepUnusedDataFor: 60 * 60
    }),
    GetNotificationById: builder.query<
      ListResponse<NotificationDTO>,
      { userId: string; pageSize: number; pageNumber: number }
    >({
      query: ({ userId, pageSize, pageNumber }) => ({
        url: `/Notification/GetListNotificationByUserId`,
        method: "GET",
        params: { pageNumber, pageSize, userId }
      }),
      keepUnusedDataFor: 0
    }),
    GetAppById: builder.query<ListResponse<NotificationDTO>, { id: string }>({
      query: ({ id }): any => ({
        url: `/Notification/GetNotificationById`,
        params: { id }
      }),
      providesTags: (result, error, arg) => [{ type: "NotificationService", id: arg.id }]
    }),
    // GetListUserByIdUnit: builder.query<ListResponse<UserDTO>, { idUnit: string; pageSize: number; pageNumber: number }>(
    //   {
    //     query: ({ idUnit, pageSize, pageNumber }): any => ({
    //       url: `/User/getListUserByIdUnit`,
    //       params: {
    //         pageNumber,
    //         pageSize,
    //         idUnit
    //       }
    //     }),
    //     providesTags(result) {
    //       if (result && result.listPayload) {
    //         const { listPayload } = result;
    //         return [
    //           ...listPayload.map(({ id }) => ({ type: "UserApisService" as const, id })),
    //           {
    //             type: "UserApisService" as const,
    //             id: "LIST"
    //           }
    //         ];
    //       }
    //       return [{ type: "UserApisService", id: "LIST" }];
    //     }
    //   }
    // ),
    InsertNotification: builder.mutation<payloadResult, { Notification: Partial<NotificationDTO> }>({
      query: ({ Notification }) => ({
        url: `/Notification/insertNotification`,
        method: "POST",
        data: Notification
      }),
      invalidatesTags: (result) => (result ? [{ type: "NotificationService", id: "LIST" }] : [])
    }),
    UpdateNotification: builder.mutation<payloadResult, Partial<NotificationDTO>>({
      query: (notification) => ({
        url: `/Notification/updateNotification`,
        method: "PUT",
        data: notification, // không bọc trong { notification: ... }
        headers: {
          "Content-Type": "application/json"
        }
      }),
      invalidatesTags: (result) => (result ? [{ type: "NotificationService", id: "LIST" }] : [])
    }),
    RemoveListNotification: builder.mutation<payloadResult, { ids: string[] }>({
      query: ({ ids }) => ({
        url: `/Notification/removeListNotification`,
        method: "DELETE",
        data: ids
      }),
      invalidatesTags: (result) => (result ? [{ type: "NotificationService", id: "LIST" }] : [])
    }),
    RemoveAllNotification: builder.mutation<payloadResult, void>({
      query: () => ({
        url: `/Notification/removeAllNotification`,
        method: "DELETE"
      }),
      invalidatesTags: (result) => (result ? [{ type: "NotificationService", id: "LIST" }] : [])
    }),

    ReadAllNotification: builder.mutation<payloadResult, void>({
      query: () => ({
        url: `/Notification/readAllNotification`,
        method: "PUT"
      }),
      invalidatesTags: (result) => (result ? [{ type: "NotificationService", id: "LIST" }] : [])
    })
  })
});

export const {
  useGetListNotificationQuery,
  useGetNotificationByIdQuery,
  useGetAppByIdQuery,
  useGetListNotificationAvailableQuery,
  useInsertNotificationMutation,
  useUpdateNotificationMutation,
  useRemoveListNotificationMutation,
  useRemoveAllNotificationMutation,
  useReadAllNotificationMutation
} = NotificationService;
