import { axiosBaseQuery } from "@API/http/axiosBaseQuery";
import { createApi } from "@reduxjs/toolkit/query/react";
import { ListResponse, pagination, payloadResult } from "~/models/common";
import { DocumentTypeDTO } from "~/models/DocumentTypeDTO";

export const DocumentTypeService = createApi({
  reducerPath: "DocumentTypeService",
  tagTypes: ["DocumentTypeService"],
  baseQuery: axiosBaseQuery(),
  endpoints: (builder) => ({
    GetListDocumentType: builder.query<ListResponse<DocumentTypeDTO>, pagination>({
      query: ({ pageSize, pageNumber }): any => ({
        url: `/documentType/getListDocumentType?pageNumber=${pageNumber}&pageSize=${pageSize}`
      }),
      providesTags(result) {
        if (result && result.listPayload) {
          const { listPayload } = result;
          return [
            ...listPayload.map(({ id }) => ({ type: "DocumentTypeService" as const, id })),
            {
              type: "DocumentTypeService" as const,
              id: "LIST"
            }
          ];
        }
        return [{ type: "DocumentTypeService", id: "LIST" }];
      }
    }),
    GetDocumentTypeById: builder.query<ListResponse<DocumentTypeDTO>, { id: string }>({
      query: ({ id }): any => ({
        url: `/documentType/getDocumentTypeById?id=${id}`
      }),
      providesTags: (result, error, arg) => [{ type: "DocumentTypeService", id: arg.id }]
    }),
    InsertDocumentType: builder.mutation<payloadResult, { DocumentType: Partial<DocumentTypeDTO> }>({
      query: ({ DocumentType }) => ({
        url: `/documentType/insertDocumentType`,
        method: "POST",
        data: DocumentType
      }),
      invalidatesTags: (result) => (result ? [{ type: "DocumentTypeService", id: "LIST" }] : [])
    }),
    UpdateDocumentType: builder.mutation<payloadResult, { DocumentType: Partial<DocumentTypeDTO> }>({
      query: ({ DocumentType }) => ({
        url: `/documentType/updateDocumentType`,
        method: "PUT",
        data: DocumentType
      }),
      invalidatesTags: (result, error, arg) =>
        result
          ? [
              {
                type: "DocumentTypeService",
                id: arg.DocumentType.id
              },
              { type: "DocumentTypeService", id: "L" }
            ]
          : []
    }),
    DeleteDocumentType: builder.mutation<payloadResult, { ids: string[] }>({
      query: ({ ids }) => ({
        url: `/documentType/deleteDocumentType`,
        method: "DELETE",
        data: [...ids]
      }),
      invalidatesTags: (result) => (result ? [{ type: "DocumentTypeService", id: "LIST" }] : [])
    })
  })
});

export const {
  useGetListDocumentTypeQuery,
  useGetDocumentTypeByIdQuery,
  useInsertDocumentTypeMutation,
  useUpdateDocumentTypeMutation,
  useDeleteDocumentTypeMutation
} = DocumentTypeService;
