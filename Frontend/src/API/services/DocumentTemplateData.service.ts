import { axiosBaseQuery } from "@API/http/axiosBaseQuery";
import { createApi } from "@reduxjs/toolkit/query/react";
import { notification } from "antd";
import axios from "axios";
import { globalVariable } from "~/globalVariable";
import { AttachmentFileDTO } from "~/models/AttachmentFileDTO";
import { ListResponse, payloadResult } from "~/models/common";
import { DocumentTemplateDataDTO } from "~/models/documentTemplateDataDTO";
import { HandleError } from "~/package/admin/components";
import { getCookie } from "~/package/admin/components/utils/cookie/cookie";

export const DocumentTemplateDataService = createApi({
  reducerPath: "DocumentTemplateDataService",
  tagTypes: ["DocumentTemplateDataService"],
  baseQuery: axiosBaseQuery(),
  endpoints: (builder) => ({
    GetListDocumentTemplateData: builder.query<
      ListResponse<DocumentTemplateDataDTO>,
      { pageNumber?: number; pageSize?: number }
    >({
      query: ({ pageNumber = 1, pageSize = 20 }) => ({
        url: `/DocumentTemplateData/getListDocumentTemplateData`,
        method: "GET",
        params: { pageNumber, pageSize }
      }),
      providesTags: (result) =>
        result && result.listPayload
          ? [
              ...result.listPayload.map(({ id }) => ({ type: "DocumentTemplateDataService" as const, id })),
              { type: "DocumentTemplateDataService" as const, id: "LIST" }
            ]
          : [{ type: "DocumentTemplateDataService", id: "LIST" }]
    }),
    GetDocumentStorageStatistics: builder.query<ListResponse<any>, void>({
      query: () => ({
        url: `/DocumentTemplateData/getDocumentStorageStatistics`,
        method: "GET"
      })
    }),
    GetDocumentTemplateDataById: builder.query<ListResponse<DocumentTemplateDataDTO>, { id: string }>({
      query: ({ id }): any => ({
        url: `/DocumentTemplateData/getDocumentTemplateDataById`,
        params: { id }
      }),
      providesTags: (result, error, arg) => [{ type: "DocumentTemplateDataService", id: arg.id }]
    }),
    GetByIdAttachmentFile: builder.query<ListResponse<AttachmentFileDTO>, { id: string }>({
      query: ({ id }): any => ({
        url: `/DocumentTemplateData/getByIdAttachmentFile`,
        params: { id }
      }),
      providesTags: (result, error, arg) => [{ type: "DocumentTemplateDataService", id: arg.id }]
    }),
    InsertDocumentTemplateData: builder.mutation<payloadResult, DocumentTemplateDataDTO>({
      query: (DocumentTemplateData) => ({
        url: `/DocumentTemplateData/insertDocumentTemplateData`,
        method: "POST",
        data: DocumentTemplateData
      }),
      invalidatesTags: [{ type: "DocumentTemplateDataService", id: "LIST" }]
    }),
    DeleteDocumentTemplateData: builder.mutation<payloadResult, { ids: string[] }>({
      query: ({ ids }) => ({
        url: `/DocumentTemplateData/deleteDocumentTemplateData`,
        method: "DELETE",
        data: ids
      }),
      invalidatesTags: [{ type: "DocumentTemplateDataService", id: "LIST" }]
    }),
    UpdateDocumentTemplateData: builder.mutation<payloadResult, DocumentTemplateDataDTO>({
      query: (DocumentTemplateData) => ({
        url: `/DocumentTemplateData/updateDocumentTemplateData`,
        method: "PUT",
        data: DocumentTemplateData
      }),
      invalidatesTags: (result) => (result ? [{ type: "DocumentTemplateDataService", id: "LIST" }] : [])
    })
  })
});

export const getCloudinaryUrlFromServer = async (file: AttachmentFileDTO) => {
  const url = `${globalVariable.urlServerApi}/api/v1/AttachmentsApi/UploadCloudinaryFromServer`;
  try {
    const res = await axios.get(url, {
      params: { fileUniqueName: file.fileUniqueName },
      headers: { Authorization: `Bearer ${getCookie("jwt")}` }
    });

    if (res.data?.success && res.data?.url) {
      return res.data.url as string;
    }
    if (!res.data?.success) {
      notification.warning({
        message: "Cảnh báo",
        description: res.data?.message
      });
    }
    return null;
  } catch (error: any) {
    await HandleError(error);
  }
};

export const {
  useGetListDocumentTemplateDataQuery,
  useInsertDocumentTemplateDataMutation,
  useUpdateDocumentTemplateDataMutation,
  useDeleteDocumentTemplateDataMutation,
  useGetDocumentTemplateDataByIdQuery,
  useGetByIdAttachmentFileQuery,
  useGetDocumentStorageStatisticsQuery
} = DocumentTemplateDataService;
