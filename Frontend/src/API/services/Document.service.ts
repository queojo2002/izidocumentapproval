import { axiosBaseQuery } from "@API/http/axiosBaseQuery";
import { createApi } from "@reduxjs/toolkit/query/react";
import axios from "axios";
import { globalVariable } from "~/globalVariable";
import { AttachmentFileDTO } from "~/models/AttachmentFileDTO";
import { ListData, ListResponse, payloadResult } from "~/models/common";
import { DiscussionDTO } from "~/models/discussionDTO";
import { DocumentDTO } from "~/models/documentDTO";
import { DocumentForwardingDTO } from "~/models/DocumentForwardingDTO";
import { LinkDocumentDTO } from "~/models/linkDocumentDTO";
import { PartnerDTO } from "~/models/PartnerDTO";
import { ReceivingDepartmentDocumentDTO } from "~/models/receivingDepartmentDocumentDTO";
import { SearchDocumentRequest } from "~/models/SearchDocumentRequest";
import { WorkflowInstancesDTO } from "~/models/workflowInstancesDTO";
import { WorkflowRequestDTO } from "~/models/WorkflowRequestDTO";
import { getCookie } from "~/units";
export const DocumentService = createApi({
  reducerPath: "DocumentService",
  tagTypes: ["DocumentService"],
  baseQuery: axiosBaseQuery(),
  endpoints: (builder) => ({
    GetListDocumentIncomingText: builder.query<ListData<DocumentDTO>, { pageNumber?: number; pageSize?: number }>({
      query: ({ pageNumber = 0, pageSize = 0 }) => ({
        url: `/Document/getListDocumentIncomingText`,
        method: "GET",
        params: { pageNumber, pageSize }
      }),
      providesTags: (result) =>
        result && result.listPayload
          ? [
              ...result.listPayload.map(({ id }) => ({ type: "DocumentService" as const, id })),
              { type: "DocumentService" as const, id: "LIST" }
            ]
          : [{ type: "DocumentService", id: "LIST" }]
    }),
    GetAllPartnerByDocumentId: builder.query<
      ListResponse<PartnerDTO>,
      { pageNumber?: number; pageSize?: number; documentId?: string }
    >({
      query: ({ pageNumber = 0, pageSize = 0, documentId }) => ({
        url: `/Document/getAllPartnerByDocumentId`,
        method: "GET",
        params: { pageNumber, pageSize, documentId }
      }),
      providesTags: (result) =>
        result && result.listPayload
          ? [
              ...result.listPayload.map(({ id }) => ({ type: "DocumentService" as const, id })),
              { type: "DocumentService" as const, id: "LIST" }
            ]
          : [{ type: "DocumentService", id: "LIST" }]
    }),
    GetAllHandleByDocumentId: builder.query<
      ListResponse<PartnerDTO>,
      { pageNumber?: number; pageSize?: number; documentId?: string }
    >({
      query: ({ pageNumber = 0, pageSize = 0, documentId }) => ({
        url: `/Document/getAllHandleByDocumentId`,
        method: "GET",
        params: { pageNumber, pageSize, documentId }
      }),
      providesTags: (result) =>
        result && result.listPayload
          ? [
              ...result.listPayload.map(({ id }) => ({ type: "DocumentService" as const, id })),
              { type: "DocumentService" as const, id: "LIST" }
            ]
          : [{ type: "DocumentService", id: "LIST" }]
    }),
    GetListLinkDocument: builder.query<
      ListData<LinkDocumentDTO>,
      { pageNumber?: number; pageSize?: number; idDocument: string }
    >({
      query: ({ pageNumber = 1, pageSize = 20, idDocument }) => ({
        url: `/Document/getListLinkDocumentByIdDocument`,
        method: "GET",
        params: { pageNumber, pageSize, idDocument }
      }),
      providesTags: (result) =>
        result && result.listPayload
          ? [
              ...result.listPayload.map(({ id }) => ({ type: "DocumentService" as const, id })),
              { type: "DocumentService" as const, id: "LIST" }
            ]
          : [{ type: "DocumentService", id: "LIST" }]
    }),
    GetListAllDocument: builder.query<ListData<DocumentDTO>, { pageNumber?: number; pageSize?: number }>({
      query: ({ pageNumber = 1, pageSize = 20 }) => ({
        url: `/Document/getListAllDocument`,
        method: "GET",
        params: { pageNumber, pageSize }
      }),
      providesTags: (result) =>
        result && result.listPayload
          ? [
              ...result.listPayload.map(({ id }) => ({ type: "DocumentService" as const, id })),
              { type: "DocumentService" as const, id: "LIST" }
            ]
          : [{ type: "DocumentService", id: "LIST" }]
    }),
    SearchDocument: builder.mutation<ListResponse<DocumentDTO>, SearchDocumentRequest>({
      query: (payload) => {
        return {
          url: `/Document/searchDocument`,
          method: "POST",
          data: payload
        };
      },
      invalidatesTags: [{ type: "DocumentService", id: "LIST" }]
    }),

    GetListAllWorkflowInstances: builder.query<
      ListResponse<WorkflowInstancesDTO>,
      { pageNumber?: number; pageSize?: number }
    >({
      query: ({ pageNumber = 1, pageSize = 20 }) => ({
        url: `/Document/getListAllWorkflowInstances`,
        method: "GET",
        params: { pageNumber, pageSize }
      }),
      providesTags: (result) =>
        result && result.listPayload
          ? [
              ...result.listPayload.map(({ id }) => ({ type: "DocumentService" as const, id })),
              { type: "DocumentService" as const, id: "LIST" }
            ]
          : [{ type: "DocumentService", id: "LIST" }]
    }),
    GetListReceivingDepartmentDocument: builder.query<
      ListResponse<ReceivingDepartmentDocumentDTO>,
      { idDocument?: string; pageNumber?: number; pageSize?: number }
    >({
      query: ({ idDocument, pageNumber = 1, pageSize = 20 }) => ({
        url: `/Document/getListReceivingDepartmentDocument`,
        method: "GET",
        params: { idDocument, pageNumber, pageSize }
      }),
      providesTags: (result) =>
        result && result.listPayload
          ? [
              ...result.listPayload.map(({ id }) => ({ type: "DocumentService" as const, id })),
              { type: "DocumentService" as const, id: "LIST" }
            ]
          : [{ type: "DocumentService", id: "LIST" }]
    }),
    GetAllAttachmentFilesByIdDocument: builder.query<
      ListResponse<AttachmentFileDTO>,
      { idDocument?: string; pageNumber?: number; pageSize?: number }
    >({
      query: ({ idDocument, pageNumber = 1, pageSize = 20 }) => ({
        url: `/Document/getAttachmentFileByIdDocument`,
        method: "GET",
        params: { idDocument, pageNumber, pageSize }
      }),
      providesTags: (result) =>
        result && result.listPayload
          ? [
              ...result.listPayload.map(({ id }) => ({ type: "DocumentService" as const, id })),
              { type: "DocumentService" as const, id: "LIST" }
            ]
          : [{ type: "DocumentService", id: "LIST" }]
    }),
    GetListDiscussionByIdDocument: builder.query<
      ListResponse<DiscussionDTO>,
      { idDocument?: string; pageNumber?: number; pageSize?: number }
    >({
      query: ({ idDocument, pageNumber = 1, pageSize = 20 }) => ({
        url: `/Discussion/getListDiscussionByIdDocument`,
        method: "GET",
        params: { idDocument, pageNumber, pageSize }
      }),
      providesTags: (result) =>
        result && result.listPayload
          ? [
              ...result.listPayload.map(({ id }) => ({ type: "DocumentService" as const, id })),
              { type: "DocumentService" as const, id: "LIST" }
            ]
          : [{ type: "DocumentService", id: "LIST" }]
    }),
    GetDocumentById: builder.query<ListResponse<DocumentDTO>, { id: string }>({
      query: ({ id }) => ({
        url: `/Document/getDocumentById`,
        method: "GET",
        params: { id }
      }),
      providesTags: (result, error, arg) => [{ type: "DocumentService", id: arg.id }]
    }),

    InsertDocumentIncomingText: builder.mutation<payloadResult, DocumentDTO>({
      query: (Document) => ({
        url: `/Document/insertDocumentIncomingText`,
        method: "POST",
        data: Document
      }),
      invalidatesTags: (result) => (result ? [{ type: "DocumentService", id: "LIST" }] : [])
    }),

    InsertLinkDocument: builder.mutation<payloadResult, LinkDocumentDTO>({
      query: (Document) => ({
        url: `/Document/insertLinkDocument`,
        method: "POST",
        data: Document
      }),
      invalidatesTags: (result) => (result ? [{ type: "DocumentService", id: "LIST" }] : [])
    }),
    InsertWorkFlow: builder.mutation<payloadResult, WorkflowRequestDTO>({
      query: (body) => ({
        url: `/Document/insertWorkFlow`,
        method: "POST",
        data: body
      }),
      invalidatesTags: (result) => (result ? [{ type: "DocumentService", id: "LIST" }] : [])
    }),
    InsertDiscussion: builder.mutation<payloadResult, Partial<DiscussionDTO>>({
      query: (Discussion) => ({
        url: `/Discussion/insertDiscussion`,
        method: "POST",
        data: Discussion
      }),
      invalidatesTags: [{ type: "DocumentService", id: "LIST" }]
    }),
    InsertDocumentForwarding: builder.mutation<payloadResult, Partial<DocumentForwardingDTO>>({
      query: (Discussion) => ({
        url: `/DocumentForwarding/insertDocumentForwarding`,
        method: "POST",
        data: Discussion
      }),
      invalidatesTags: [{ type: "DocumentService", id: "LIST" }]
    }),
    UpdateDocument: builder.mutation<payloadResult, { documentModel: Partial<DocumentDTO> }>({
      query: ({ documentModel }) => ({
        url: `/Document/updateDocumentIncomingText`,
        method: "PUT",
        data: documentModel
      })
    }),
    DeleteDocument: builder.mutation<payloadResult, { idsDocument: string[] }>({
      query: ({ idsDocument }) => ({
        url: `/Document/deleteDocument`,
        method: "DELETE",
        data: idsDocument
      }),
      invalidatesTags: [{ type: "DocumentService", id: "LIST" }]
    }),
    UpdateStatus: builder.mutation<payloadResult, { idDocument: string; status: string; comment?: string }>({
      query: ({ idDocument, status, comment }) => ({
        url: `/Document/updateStatus`,
        method: "POST",
        params: { idDocument, status, comment }
      }),
      invalidatesTags: (result) => (result ? [{ type: "DocumentService", id: "LIST" }] : [])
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
export const GetFileDocument = (fileNameId: string) => {
  return `${globalVariable.urlServerApi}/api/v1/Document/getFileDocument?fileId=${fileNameId}`;
};

export const GetFileDocumentsIncoming = async (id: string, type: "word" | "pdf" | "excel") => {
  const url = `${globalVariable.urlServerApi}/api/v1/Document/exportWord`;

  return await axios.get(url, {
    params: { id, type },
    responseType: "blob",
    headers: {
      Authorization: `Bearer ${getCookie("jwt")}`
    }
  });
};

export const {
  useUpdateDocumentMutation,
  useDeleteDocumentMutation,
  useGenerateNewReferenceNumberQuery,
  useGetListReceivingDepartmentDocumentQuery,
  useGetAllAttachmentFilesByIdDocumentQuery,
  useInsertDiscussionMutation,
  useGetListDiscussionByIdDocumentQuery,
  useInsertDocumentForwardingMutation,
  useGetListAllDocumentQuery,
  useInsertWorkFlowMutation,
  useGetListAllWorkflowInstancesQuery,
  useUpdateStatusMutation,
  useInsertLinkDocumentMutation,
  useGetListLinkDocumentQuery,
  useGetDocumentByIdQuery,
  useLazyGetDocumentByIdQuery,
  useSearchDocumentMutation,
  useGetListDocumentIncomingTextQuery,
  useInsertDocumentIncomingTextMutation,
  useGetAllPartnerByDocumentIdQuery,
  useGetAllHandleByDocumentIdQuery
} = DocumentService;
