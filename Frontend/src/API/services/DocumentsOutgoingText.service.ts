import { axiosBaseQuery } from "@API/http/axiosBaseQuery";
import { createApi } from "@reduxjs/toolkit/query/react";
import axios from "axios";
import { globalVariable } from "~/globalVariable";
import { AttachmentFileDTO } from "~/models/AttachmentFileDTO";
import { ListData, ListResponse, payloadResult } from "~/models/common";
import { DiscussionDTO } from "~/models/discussionDTO";
import { DocumentForwardingDTO } from "~/models/DocumentForwardingDTO";
import { DocumentHistoriesDTO } from "~/models/DocumentHistoriesDTO";
import { DocumentsOutgoingTextDTO } from "~/models/documentsOutgoingTextDTO";
import { PartnerDTO } from "~/models/PartnerDTO";
import { ReceivingDepartmentDocumentDTO } from "~/models/receivingDepartmentDocumentDTO";
import { WorkflowDocumentDTO } from "~/models/WorkflowDocumentDTO";
import { getCookie } from "~/units";
export const DocumentsOutgoingTextService = createApi({
  reducerPath: "DocumentsOutgoingTextService",
  tagTypes: ["DocumentsOutgoingTextService"],
  baseQuery: axiosBaseQuery(),
  endpoints: (builder) => ({
    GetListAllDocumentsOutgoingText: builder.query<
      ListData<DocumentsOutgoingTextDTO>,
      { pageNumber?: number; pageSize?: number }
    >({
      query: ({ pageNumber = 1, pageSize = 20 }) => ({
        url: `/documentsOutgoingText/getListAllDocumentsOutgoingText`,
        method: "GET",
        params: { pageNumber, pageSize }
      }),
      providesTags: (result) =>
        result && result.listPayload
          ? [
              ...result.listPayload.map(({ id }) => ({ type: "DocumentsOutgoingTextService" as const, id })),
              { type: "DocumentsOutgoingTextService" as const, id: "LIST" }
            ]
          : [{ type: "DocumentsOutgoingTextService", id: "LIST" }]
    }),
    GetAllListDocumentForwardingByDocumentId: builder.query<
      ListResponse<DocumentsOutgoingTextDTO>,
      { pageNumber?: number; pageSize?: number; documentId?: string }
    >({
      query: ({ pageNumber = 0, pageSize = 0, documentId }) => ({
        url: `/documentsOutgoingText/getAllListDocumentForwardingByDocumentId`,
        method: "GET",
        params: { pageNumber, pageSize, documentId }
      }),
      providesTags: (result) =>
        result && result.listPayload
          ? [
              ...result.listPayload.map(({ id }) => ({ type: "DocumentsOutgoingTextService" as const, id })),
              { type: "DocumentsOutgoingTextService" as const, id: "LIST" }
            ]
          : [{ type: "DocumentsOutgoingTextService", id: "LIST" }]
    }),
    GetAllPartnerByDocumentId: builder.query<
      ListResponse<PartnerDTO>,
      { pageNumber?: number; pageSize?: number; documentId?: string }
    >({
      query: ({ pageNumber = 0, pageSize = 0, documentId }) => ({
        url: `/documentsOutgoingText/getAllPartnerByDocumentId`,
        method: "GET",
        params: { pageNumber, pageSize, documentId }
      }),
      providesTags: (result) =>
        result && result.listPayload
          ? [
              ...result.listPayload.map(({ id }) => ({ type: "DocumentsOutgoingTextService" as const, id })),
              { type: "DocumentsOutgoingTextService" as const, id: "LIST" }
            ]
          : [{ type: "DocumentsOutgoingTextService", id: "LIST" }]
    }),
    GetListHistoryByDocumentId: builder.query<
      ListResponse<DocumentHistoriesDTO>,
      { pageNumber?: number; pageSize?: number; documentId?: string }
    >({
      query: ({ pageNumber = 0, pageSize = 0, documentId }) => ({
        url: `/documentsOutgoingText/getListHistoryByDocumentId`,
        method: "GET",
        params: { pageNumber, pageSize, documentId }
      }),
      providesTags: (result) =>
        result && result.listPayload
          ? [
              ...result.listPayload.map(({ id }) => ({ type: "DocumentsOutgoingTextService" as const, id })),
              { type: "DocumentsOutgoingTextService" as const, id: "LIST" }
            ]
          : [{ type: "DocumentsOutgoingTextService", id: "LIST" }]
    }),
    GetListDocumentOutgoingText: builder.query<
      ListResponse<DocumentsOutgoingTextDTO>,
      { pageNumber?: number; pageSize?: number }
    >({
      query: ({ pageNumber = 0, pageSize = 0 }) => ({
        url: `/documentsOutgoingText/getListDocumentsOutgoingText`,
        method: "GET",
        params: { pageNumber, pageSize }
      }),
      providesTags: (result) =>
        result && result.listPayload
          ? [
              ...result.listPayload.map(({ id }) => ({ type: "DocumentsOutgoingTextService" as const, id })),
              { type: "DocumentsOutgoingTextService" as const, id: "LIST" }
            ]
          : [{ type: "DocumentsOutgoingTextService", id: "LIST" }]
    }),
    GetAllListDocumentOutgoingText: builder.query<
      ListData<DocumentsOutgoingTextDTO>,
      { pageNumber?: number; pageSize?: number }
    >({
      query: ({ pageNumber = 0, pageSize = 0 }) => ({
        url: `/documentsOutgoingText/getAllListDocumentOutgoingText`,
        method: "GET",
        params: { pageNumber, pageSize }
      }),
      providesTags: (result) =>
        result && result.listPayload
          ? [
              ...result.listPayload.map(({ id }) => ({ type: "DocumentsOutgoingTextService" as const, id })),
              { type: "DocumentsOutgoingTextService" as const, id: "LIST" }
            ]
          : [{ type: "DocumentsOutgoingTextService", id: "LIST" }]
    }),
    GetListWorkflowDocument: builder.query<
      ListResponse<WorkflowDocumentDTO>,
      { pageNumber?: number; pageSize?: number }
    >({
      query: ({ pageNumber = 1, pageSize = 20 }) => ({
        url: `/documentsOutgoingText/getListWorkflowDocument`,
        method: "GET",
        params: { pageNumber, pageSize }
      }),
      providesTags: (result) =>
        result && result.listPayload
          ? [
              ...result.listPayload.map(({ id }) => ({ type: "DocumentsOutgoingTextService" as const, id })),
              { type: "DocumentsOutgoingTextService" as const, id: "LIST" }
            ]
          : [{ type: "DocumentsOutgoingTextService", id: "LIST" }]
    }),
    getListReceivingDepartmentDocumentsOutgoingText: builder.query<
      ListResponse<ReceivingDepartmentDocumentDTO>,
      { idDocument?: string; pageNumber?: number; pageSize?: number }
    >({
      query: ({ idDocument, pageNumber = 1, pageSize = 20 }) => ({
        url: `/documentsOutgoingText/getListReceivingDepartmentDocumentsOutgoingText`,
        method: "GET",
        params: { idDocument, pageNumber, pageSize }
      }),
      providesTags: (result) =>
        result && result.listPayload
          ? [
              ...result.listPayload.map(({ id }) => ({ type: "DocumentsOutgoingTextService" as const, id })),
              { type: "DocumentsOutgoingTextService" as const, id: "LIST" }
            ]
          : [{ type: "DocumentsOutgoingTextService", id: "LIST" }]
    }),
    GetAllAttachmentFilesByIdDocument: builder.query<
      ListResponse<AttachmentFileDTO>,
      { idDocument?: string; pageNumber?: number; pageSize?: number }
    >({
      query: ({ idDocument, pageNumber = 1, pageSize = 20 }) => ({
        url: `/documentsOutgoingText/getAttachmentFileByIdDocumentsOutgoingText`,
        method: "GET",
        params: { idDocument, pageNumber, pageSize }
      }),
      providesTags: (result) =>
        result && result.listPayload
          ? [
              ...result.listPayload.map(({ id }) => ({ type: "DocumentsOutgoingTextService" as const, id })),
              { type: "DocumentsOutgoingTextService" as const, id: "LIST" }
            ]
          : [{ type: "DocumentsOutgoingTextService", id: "LIST" }]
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
              ...result.listPayload.map(({ id }) => ({ type: "DocumentsOutgoingTextService" as const, id })),
              { type: "DocumentsOutgoingTextService" as const, id: "LIST" }
            ]
          : [{ type: "DocumentsOutgoingTextService", id: "LIST" }]
    }),
    insertDocumentOutgoingText: builder.mutation<payloadResult, DocumentsOutgoingTextDTO>({
      query: (Document) => ({
        url: `/documentsOutgoingText/insertDocumentsOutgoingText`,
        method: "POST",
        data: Document
      }),
      invalidatesTags: (result) => (result ? [{ type: "DocumentsOutgoingTextService", id: "LIST" }] : [])
    }),
    InsertDiscussion: builder.mutation<payloadResult, Partial<DiscussionDTO>>({
      query: (Discussion) => ({
        url: `/Discussion/insertDiscussion`,
        method: "POST",
        data: Discussion
      }),
      invalidatesTags: [{ type: "DocumentsOutgoingTextService", id: "LIST" }]
    }),
    InsertDocumentForwarding: builder.mutation<payloadResult, Partial<DocumentForwardingDTO>>({
      query: (Discussion) => ({
        url: `/DocumentForwarding/insertDocumentForwarding`,
        method: "POST",
        data: Discussion
      }),
      invalidatesTags: [{ type: "DocumentsOutgoingTextService", id: "LIST" }]
    }),
    UpdateDocumentsOutgoingText: builder.mutation<payloadResult, { DocumentTest: Partial<DocumentsOutgoingTextDTO> }>({
      query: (DocumentTest) => ({
        url: `/documentsOutgoingText/updateDocumentsOutgoingText`,
        method: "PUT",
        data: DocumentTest
      })
    }),
    DeleteDocumentsOutgoingText: builder.mutation<payloadResult, { idsDocument: string[] }>({
      query: ({ idsDocument }) => ({
        url: `/documentsOutgoingText/deleteDocumentsOutgoingText`,
        method: "DELETE",
        data: idsDocument
      }),
      invalidatesTags: [{ type: "DocumentsOutgoingTextService", id: "LIST" }]
    }),
    UpdateStatus: builder.mutation<payloadResult, { idDocument: string; status: string; comment?: string }>({
      query: ({ idDocument, status, comment }) => ({
        url: `/DocumentsOutgoingText/updateStatus`,
        method: "POST",
        params: { idDocument, status, comment }
      }),
      invalidatesTags: (result) => (result ? [{ type: "DocumentsOutgoingTextService", id: "LIST" }] : [])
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
export const GetFileDocumentsOutgoingText = (fileNameId: string) => {
  return `${globalVariable.urlServerApi}/api/v1/documentsOutgoingText/getFileDocumentsOutgoingText?fileId=${fileNameId}`;
};

export const GetFileDocumentsOutgoing = async (id: string, type: "word" | "pdf" | "excel") => {
  const url = `${globalVariable.urlServerApi}/api/v1/documentsOutgoingText/exportWord`;

  return await axios.get(url, {
    params: { id, type },
    responseType: "blob",
    headers: {
      Authorization: `Bearer ${getCookie("jwt")}`
    }
  });
};

export const {
  useInsertDocumentOutgoingTextMutation,
  useUpdateDocumentsOutgoingTextMutation,
  useDeleteDocumentsOutgoingTextMutation,
  useGenerateNewReferenceNumberQuery,
  useGetListReceivingDepartmentDocumentsOutgoingTextQuery,
  useGetAllAttachmentFilesByIdDocumentQuery,
  useInsertDiscussionMutation,
  useGetListDiscussionByIdDocmumentQuery,
  useInsertDocumentForwardingMutation,
  useGetListAllDocumentsOutgoingTextQuery,
  useUpdateStatusMutation,
  useGetListWorkflowDocumentQuery,
  useGetListDocumentOutgoingTextQuery,
  useGetAllListDocumentOutgoingTextQuery,
  useGetAllListDocumentForwardingByDocumentIdQuery,
  useGetAllPartnerByDocumentIdQuery,
  useGetListHistoryByDocumentIdQuery
} = DocumentsOutgoingTextService;
