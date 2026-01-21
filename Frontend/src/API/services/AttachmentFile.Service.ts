import { axiosBaseQuery } from "@API/http/axiosBaseQuery";
import { createApi } from "@reduxjs/toolkit/query/react";
import { AttachmentFileDTO } from "~/models/AttachmentFileDTO";
import { ListResponse, payloadResult } from "~/models/common";
import { UploadByFileNameDTO } from "~/models/UploadByFileNameDTO";

export const AttachmentFileService = createApi({
  reducerPath: "AttachmentFileService",
  tagTypes: ["AttachmentFileService"],
  baseQuery: axiosBaseQuery(),
  endpoints: (builder) => ({
    GetListAttachmentFile: builder.query<
      ListResponse<AttachmentFileDTO>,
      { pageNumber?: number; pageSize?: number; searchTerm?: string }
    >({
      query: ({ pageNumber = 1, pageSize = 20, searchTerm = "" }) => ({
        url: `/AttachmentFile/getListAttachmentFile`,
        method: "GET",
        params: { pageNumber, pageSize, searchTerm }
      }),
      providesTags: (result) =>
        result && result.listPayload
          ? [
              ...result.listPayload.map(({ id }) => ({ type: "AttachmentFileService" as const, id })),
              { type: "AttachmentFileService" as const, id: "LIST" }
            ]
          : [{ type: "AttachmentFileService", id: "LIST" }]
    }),
    InsertAttachmentFile: builder.mutation<payloadResult, Partial<AttachmentFileDTO>>({
      query: (AttachmentFile) => ({
        url: `/AttachmentFile/insertAttachmentFile`,
        method: "POST",
        data: AttachmentFile
      }),
      invalidatesTags: [{ type: "AttachmentFileService", id: "LIST" }]
    }),
    UpdateAttachmentFile: builder.mutation<payloadResult, { id: string; AttachmentFile: Partial<AttachmentFileDTO> }>({
      query: ({ id, AttachmentFile }) => ({
        url: `/AttachmentFile/updateAttachmentFile/${id}`,
        method: "PUT",
        data: AttachmentFile
      }),
      invalidatesTags: (result, error, arg) => [{ type: "AttachmentFileService", id: arg.id }]
    }),
    DeleteAttachmentFile: builder.mutation<payloadResult, { idsAttachmentFile: string[] }>({
      query: ({ idsAttachmentFile }) => ({
        url: `/AttachmentFile/deleteAttachmentFile`,
        method: "DELETE",
        data: idsAttachmentFile
      }),
      invalidatesTags: [{ type: "AttachmentFileService", id: "LIST" }]
    }),
    ActiveListAttachmentFile: builder.mutation<payloadResult, { idsAttachmentFile: string[] }>({
      query: ({ idsAttachmentFile }) => ({
        url: `/AttachmentFile/activeListAttachmentFile`,
        method: "POST",
        data: idsAttachmentFile
      }),
      invalidatesTags: [{ type: "AttachmentFileService", id: "LIST" }]
    }),

    UploadByFileName: builder.mutation<payloadResult, UploadByFileNameDTO>({
      query: (Products) => ({
        url: `/AttachmentFile/uploadByFileName`,
        method: "PUT",
        data: Products
      }),
      invalidatesTags: (result) => (result ? [{ type: "AttachmentFileService", id: "LIST" }] : [])
    })
  })
});

export const {
  useGetListAttachmentFileQuery,
  useInsertAttachmentFileMutation,
  useUpdateAttachmentFileMutation,
  useDeleteAttachmentFileMutation,
  useActiveListAttachmentFileMutation,
  useUploadByFileNameMutation
} = AttachmentFileService;
