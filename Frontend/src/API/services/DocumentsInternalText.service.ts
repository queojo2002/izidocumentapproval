import { axiosBaseQuery } from "@API/http/axiosBaseQuery";
import { createApi } from "@reduxjs/toolkit/query/react";
import axios from "axios";
import { globalVariable } from "~/globalVariable";
import { AttachmentFileDTO } from "~/models/AttachmentFileDTO";
import { ListData, ListResponse, payloadResult } from "~/models/common";
import { DiscussionDTO } from "~/models/discussionDTO";
import { DocumentForwardingDTO } from "~/models/DocumentForwardingDTO";
import { DocumentsInternalTextDTO } from "~/models/documentsInternalTextDTO";
import { ReceivingDepartmentDocumentDTO } from "~/models/receivingDepartmentDocumentDTO";
import { WorkflowDocumentDTO } from "~/models/WorkflowDocumentDTO";
import { getCookie } from "~/units";
export const DocumentsInternalTextService = createApi({
  reducerPath: "DocumentsInternalTextService",
  tagTypes: ["DocumentsInternalTextService"],
  baseQuery: axiosBaseQuery(),
  endpoints: (builder) => ({
    GetListAllDocumentsInternalText: builder.query<
      ListData<DocumentsInternalTextDTO>,
      { pageNumber?: number; pageSize?: number }
    >({
      query: ({ pageNumber = 1, pageSize = 20 }) => ({
        url: `/documentsInternalText/getListAllDocumentsInternalText`,
        method: "GET",
        params: { pageNumber, pageSize }
      }),
      providesTags: (result) =>
        result && result.listPayload
          ? [
              ...result.listPayload.map(({ id }) => ({ type: "DocumentsInternalTextService" as const, id })),
              { type: "DocumentsInternalTextService" as const, id: "LIST" }
            ]
          : [{ type: "DocumentsInternalTextService", id: "LIST" }]
    }),
    GetListDocumentInternalText: builder.query<
      ListResponse<DocumentsInternalTextDTO>,
      { pageNumber?: number; pageSize?: number }
    >({
      query: ({ pageNumber = 0, pageSize = 0 }) => ({
        url: `/documentsInternalText/getListDocumentInternalText`,
        method: "GET",
        params: { pageNumber, pageSize }
      }),
      providesTags: (result) =>
        result && result.listPayload
          ? [
              ...result.listPayload.map(({ id }) => ({ type: "DocumentsInternalTextService" as const, id })),
              { type: "DocumentsInternalTextService" as const, id: "LIST" }
            ]
          : [{ type: "DocumentsInternalTextService", id: "LIST" }]
    }),
    GetAllListDocumentInternalText: builder.query<
      ListData<DocumentsInternalTextDTO>,
      { pageNumber?: number; pageSize?: number }
    >({
      query: ({ pageNumber = 0, pageSize = 0 }) => ({
        url: `/documentsInternalText/getAllListDocumentInternalText`,
        method: "GET",
        params: { pageNumber, pageSize }
      }),
      providesTags: (result) =>
        result && result.listPayload
          ? [
              ...result.listPayload.map(({ id }) => ({ type: "DocumentsInternalTextService" as const, id })),
              { type: "DocumentsInternalTextService" as const, id: "LIST" }
            ]
          : [{ type: "DocumentsInternalTextService", id: "LIST" }]
    }),
    GetListWorkflowDocument: builder.query<
      ListResponse<WorkflowDocumentDTO>,
      { pageNumber?: number; pageSize?: number }
    >({
      query: ({ pageNumber = 1, pageSize = 20 }) => ({
        url: `/documentsInternalText/getListWorkflowDocument`,
        method: "GET",
        params: { pageNumber, pageSize }
      }),
      providesTags: (result) =>
        result && result.listPayload
          ? [
              ...result.listPayload.map(({ id }) => ({ type: "DocumentsInternalTextService" as const, id })),
              { type: "DocumentsInternalTextService" as const, id: "LIST" }
            ]
          : [{ type: "DocumentsInternalTextService", id: "LIST" }]
    }),
    getListReceivingDepartmentDocumentsInternalText: builder.query<
      ListResponse<ReceivingDepartmentDocumentDTO>,
      { idDocument?: string; pageNumber?: number; pageSize?: number }
    >({
      query: ({ idDocument, pageNumber = 1, pageSize = 20 }) => ({
        url: `/documentsInternalText/getListReceivingDepartmentDocumentsInternalText`,
        method: "GET",
        params: { idDocument, pageNumber, pageSize }
      }),
      providesTags: (result) =>
        result && result.listPayload
          ? [
              ...result.listPayload.map(({ id }) => ({ type: "DocumentsInternalTextService" as const, id })),
              { type: "DocumentsInternalTextService" as const, id: "LIST" }
            ]
          : [{ type: "DocumentsInternalTextService", id: "LIST" }]
    }),
    GetAllAttachmentFilesByIdDocument: builder.query<
      ListResponse<AttachmentFileDTO>,
      { idDocument?: string; pageNumber?: number; pageSize?: number }
    >({
      query: ({ idDocument, pageNumber = 1, pageSize = 20 }) => ({
        url: `/documentsInternalText/getAttachmentFileByIdDocumentsInternalText`,
        method: "GET",
        params: { idDocument, pageNumber, pageSize }
      }),
      providesTags: (result) =>
        result && result.listPayload
          ? [
              ...result.listPayload.map(({ id }) => ({ type: "DocumentsInternalTextService" as const, id })),
              { type: "DocumentsInternalTextService" as const, id: "LIST" }
            ]
          : [{ type: "DocumentsInternalTextService", id: "LIST" }]
    }),
    GetListDiscussionByIdDocmument: builder.query<
      ListResponse<DiscussionDTO>,
      { idDocument?: string; pageNumber?: number; pageSize?: number }
    >({
      query: ({ idDocument, pageNumber = 1, pageSize = 20 }) => ({
        url: `/Discussion/getListDiscussionByIdDocmument`,
        method: "GET",
        params: { idDocument, pageNumber, pageSize }
      }),
      providesTags: (result) =>
        result && result.listPayload
          ? [
              ...result.listPayload.map(({ id }) => ({ type: "DocumentsInternalTextService" as const, id })),
              { type: "DocumentsInternalTextService" as const, id: "LIST" }
            ]
          : [{ type: "DocumentsInternalTextService", id: "LIST" }]
    }),
    insertDocumentInternalText: builder.mutation<payloadResult, DocumentsInternalTextDTO>({
      query: (Document) => ({
        url: `/documentsInternalText/insertDocumentInternalText`,
        method: "POST",
        data: Document
      }),
      invalidatesTags: (result) => (result ? [{ type: "DocumentsInternalTextService", id: "LIST" }] : [])
    }),
    InsertDiscussion: builder.mutation<payloadResult, Partial<DiscussionDTO>>({
      query: (Discussion) => ({
        url: `/Discussion/insertDiscussion`,
        method: "POST",
        data: Discussion
      }),
      invalidatesTags: [{ type: "DocumentsInternalTextService", id: "LIST" }]
    }),
    InsertDocumentForwarding: builder.mutation<payloadResult, Partial<DocumentForwardingDTO>>({
      query: (Discussion) => ({
        url: `/DocumentForwarding/insertDocumentForwarding`,
        method: "POST",
        data: Discussion
      }),
      invalidatesTags: [{ type: "DocumentsInternalTextService", id: "LIST" }]
    }),
    UpdateDocumentsInternalText: builder.mutation<payloadResult, { DocumentTest: Partial<DocumentsInternalTextDTO> }>({
      query: ({ DocumentTest }) => ({
        url: `/documentsInternalText/updateDocumentsInternalText`,
        method: "PUT",
        data: DocumentTest
      })
    }),
    DeleteDocumentsInternalText: builder.mutation<payloadResult, { idsDocument: string[] }>({
      query: ({ idsDocument }) => ({
        url: `/documentsInternalText/deleteDocumentsInternalText`,
        method: "DELETE",
        data: idsDocument
      }),
      invalidatesTags: [{ type: "DocumentsInternalTextService", id: "LIST" }]
    }),
    UpdateStatus: builder.mutation<payloadResult, { idDocument: string; status: string; comment?: string }>({
      query: ({ idDocument, status, comment }) => ({
        url: `/DocumentsInternalText/updateStatus`,
        method: "POST",
        params: { idDocument, status, comment }
      }),
      invalidatesTags: (result) => (result ? [{ type: "DocumentsInternalTextService", id: "LIST" }] : [])
    }),
    GenerateNewReferenceNumber: builder.query<string, string>({
      query: (name) => ({
        url: `/Document/generateNewReferenceNumber`,
        method: "GET",
        params: { name }
      })
    })
  })
});
export const GetFileDocumentsInternalText = (fileNameId: string) => {
  return `${globalVariable.urlServerApi}/api/v1/documentsInternalText/getFileDocumentsInternalText?fileId=${fileNameId}`;
};

export const GetFileDocumentsInternal = async (id: string, type: "word" | "pdf" | "excel") => {
  const url = `${globalVariable.urlServerApi}/api/v1/documentsInternalText/exportWord`;

  return await axios.get(url, {
    params: { id, type },
    responseType: "blob",
    headers: {
      Authorization: `Bearer ${getCookie("jwt")}`
    }
  });
};

export const {
  useInsertDocumentInternalTextMutation,
  useUpdateDocumentsInternalTextMutation,
  useDeleteDocumentsInternalTextMutation,
  useGenerateNewReferenceNumberQuery,
  useGetListReceivingDepartmentDocumentsInternalTextQuery,
  useGetAllAttachmentFilesByIdDocumentQuery,
  useInsertDiscussionMutation,
  useGetListDiscussionByIdDocmumentQuery,
  useInsertDocumentForwardingMutation,
  useGetListAllDocumentsInternalTextQuery,
  useUpdateStatusMutation,
  useGetListWorkflowDocumentQuery,
  useGetListDocumentInternalTextQuery,
  useGetAllListDocumentInternalTextQuery
} = DocumentsInternalTextService;
