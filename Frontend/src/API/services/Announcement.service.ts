import { axiosBaseQuery } from "@API/http/axiosBaseQuery";
import { createApi } from "@reduxjs/toolkit/query/react";
import { AnnouncementDTO } from "~/models/AnnouncementDTO";
import { ListResponse, pagination, payloadResult } from "~/models/common";

export const AnnouncementService = createApi({
  reducerPath: "AnnouncementService",
  tagTypes: ["AnnouncementService"],
  baseQuery: axiosBaseQuery(),
  endpoints: (builder) => ({
    GetListAnnouncement: builder.query<ListResponse<AnnouncementDTO>, pagination>({
      query: ({ pageSize, pageNumber }): any => ({
        url: `/announcement/getListAnnouncement?pageNumber=${pageNumber}&pageSize=${pageSize}`
      }),
      providesTags(result) {
        if (result && result.listPayload) {
          const { listPayload } = result;
          return [
            ...listPayload.map(({ id }) => ({ type: "AnnouncementService" as const, id })),
            {
              type: "AnnouncementService" as const,
              id: "LIST"
            }
          ];
        }
        return [{ type: "AnnouncementService", id: "LIST" }];
      }
    }),
    GetAnnouncementById: builder.query<ListResponse<AnnouncementDTO>, { id: string }>({
      query: ({ id }): any => ({
        url: `/announcement/getAnnouncementById?id=${id}`
      }),
      providesTags: (result, error, arg) => [{ type: "AnnouncementService", id: arg.id }]
    }),
    InsertAnnouncement: builder.mutation<payloadResult, { Announcement: Partial<AnnouncementDTO> }>({
      query: ({ Announcement }) => ({
        url: `/announcement/insertAnnouncement`,
        method: "POST",
        data: Announcement
      }),
      invalidatesTags: (result) => (result ? [{ type: "AnnouncementService", id: "LIST" }] : [])
    }),
    UpdateAnnouncement: builder.mutation<payloadResult, { Announcement: Partial<AnnouncementDTO> }>({
      query: ({ Announcement }) => ({
        url: `/announcement/updateAnnouncement`,
        method: "PUT",
        data: Announcement
      }),
      invalidatesTags: (result, error, arg) =>
        result
          ? [
              {
                type: "AnnouncementService",
                id: arg.Announcement.id
              },
              { type: "AnnouncementService", id: "L" }
            ]
          : []
    }),
    DeleteAnnouncement: builder.mutation<payloadResult, { ids: string[] }>({
      query: ({ ids }) => ({
        url: `/announcement/deleteAnnouncement`,
        method: "DELETE",
        data: [...ids]
      }),
      invalidatesTags: (result) => (result ? [{ type: "AnnouncementService", id: "LIST" }] : [])
    })
  })
});

export const {
  useGetListAnnouncementQuery,
  useGetAnnouncementByIdQuery,
  useInsertAnnouncementMutation,
  useUpdateAnnouncementMutation,
  useDeleteAnnouncementMutation
} = AnnouncementService;
