import { axiosBaseQuery } from "@API/http/axiosBaseQuery";
import { createApi } from "@reduxjs/toolkit/query/react";
import { globalVariable } from "~/globalVariable";
import { AttachmentFileDTO } from "~/models/AttachmentFileDTO";
import { ListData, ListResponse, payloadResult } from "~/models/common";
import { DocumentDraftDTO } from "~/models/DocumentDraftDTO";
import { ReceivingDepartmentDocumentDTO } from "~/models/receivingDepartmentDocumentDTO";
export const DocumentDraftService = createApi({
  reducerPath: "DocumentDraftService",
  tagTypes: ["DocumentDraftService"],
  baseQuery: axiosBaseQuery(),
  endpoints: (builder) => ({
    GetListAllDocumentDraft: builder.query<ListData<DocumentDraftDTO>, { pageNumber?: number; pageSize?: number }>({
      query: ({ pageNumber = 1, pageSize = 20 }) => ({
        url: `/DocumentDraft/getListAllDocumentDraft`,
        method: "GET",
        params: { pageNumber, pageSize }
      }),
      providesTags: (result) =>
        result && result.listPayload
          ? [
              ...result.listPayload.map(({ id }) => ({ type: "DocumentDraftService" as const, id })),
              { type: "DocumentDraftService" as const, id: "LIST" }
            ]
          : [{ type: "DocumentDraftService", id: "LIST" }]
    }),
    getListReceivingDepartmentDocumentDraft: builder.query<
      ListResponse<ReceivingDepartmentDocumentDTO>,
      { idDocument?: string; pageNumber?: number; pageSize?: number }
    >({
      query: ({ idDocument, pageNumber = 1, pageSize = 20 }) => ({
        url: `/DocumentDraft/getListReceivingDepartmentDocumentDraft`,
        method: "GET",
        params: { idDocument, pageNumber, pageSize }
      }),
      providesTags: (result) =>
        result && result.listPayload
          ? [
              ...result.listPayload.map(({ id }) => ({ type: "DocumentDraftService" as const, id })),
              { type: "DocumentDraftService" as const, id: "LIST" }
            ]
          : [{ type: "DocumentDraftService", id: "LIST" }]
    }),

    GetAllAttachmentFilesByIdDocument: builder.query<
      ListResponse<AttachmentFileDTO>,
      { idDocument?: string; pageNumber?: number; pageSize?: number }
    >({
      query: ({ idDocument, pageNumber = 1, pageSize = 20 }) => ({
        url: `/DocumentDraft/getAttachmentFileByIdDocumentDraft`,
        method: "GET",
        params: { idDocument, pageNumber, pageSize }
      }),
      providesTags: (result) =>
        result && result.listPayload
          ? [
              ...result.listPayload.map(({ id }) => ({ type: "DocumentDraftService" as const, id })),
              { type: "DocumentDraftService" as const, id: "LIST" }
            ]
          : [{ type: "DocumentDraftService", id: "LIST" }]
    }),
    InsertDocumentDraft: builder.mutation<payloadResult, DocumentDraftDTO>({
      query: (Document) => ({
        url: `/DocumentDraft/insertDocumentDraft`,
        method: "POST",
        data: Document
      }),
      invalidatesTags: (result) => (result ? [{ type: "DocumentDraftService", id: "LIST" }] : [])
    }),

    UpdateDocumentDraft: builder.mutation<payloadResult, { DocumentTest: Partial<DocumentDraftDTO> }>({
      query: ({ DocumentTest }) => ({
        url: `/DocumentDraft/updateDocumentDraft`,
        method: "PUT",
        data: DocumentTest
      })
    }),
    ChangeDocument: builder.mutation<payloadResult, { id: string; type: string }>({
      query: ({ id, type }) => ({
        url: `/DocumentDraft/changeDocument?id=${id}&type=${type}`,
        method: "PUT"
      })
    }),
    DeleteDocumentDraft: builder.mutation<payloadResult, { idsDocument: string[] }>({
      query: ({ idsDocument }) => ({
        url: `/DocumentDraft/deleteDocumentDraft`,
        method: "DELETE",
        data: idsDocument
      }),
      invalidatesTags: [{ type: "DocumentDraftService", id: "LIST" }]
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
export const GetFileDocumentDraft = (fileNameId: string) => {
  return `${globalVariable.urlServerApi}/api/v1/DocumentDraft/getFileDocumentDraft?fileId=${fileNameId}`;
};
export const {
  useInsertDocumentDraftMutation,
  useUpdateDocumentDraftMutation,
  useDeleteDocumentDraftMutation,
  useGenerateNewReferenceNumberQuery,
  useGetAllAttachmentFilesByIdDocumentQuery,
  useGetListReceivingDepartmentDocumentDraftQuery,
  useGetListAllDocumentDraftQuery,
  useChangeDocumentMutation
} = DocumentDraftService;
