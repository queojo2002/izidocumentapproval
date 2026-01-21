import { axiosBaseQuery } from "@API/http/axiosBaseQuery";
import { createApi } from "@reduxjs/toolkit/query/react";
import { ListResponse, payloadResult } from "~/models/common";
import { SignatureDTO } from "~/models/SignatureDTO";

export const SignatureService = createApi({
  reducerPath: "SignatureService",
  tagTypes: ["SignatureService"],
  baseQuery: axiosBaseQuery(),
  endpoints: (builder) => ({
    GetListSignature: builder.query<
      ListResponse<SignatureDTO>,
      { pageNumber?: number; pageSize?: number; searchTerm?: string }
    >({
      query: ({ pageNumber = 1, pageSize = 20, searchTerm = "" }) => ({
        url: `/Signature/getListSignature`,
        method: "GET",
        params: { pageNumber, pageSize, searchTerm }
      }),
      providesTags: (result) =>
        result && result.listPayload
          ? [
              ...result.listPayload.map(({ id }) => ({ type: "SignatureService" as const, id })),
              { type: "SignatureService" as const, id: "LIST" }
            ]
          : [{ type: "SignatureService", id: "LIST" }]
    }),
    GetListSignatureActive: builder.query<
      ListResponse<SignatureDTO>,
      { pageNumber?: number; pageSize?: number; searchTerm?: string }
    >({
      query: ({ pageNumber = 1, pageSize = 20, searchTerm = "" }) => ({
        url: `/Signature/getListSignatureActive`,
        method: "GET",
        params: { pageNumber, pageSize, searchTerm }
      }),
      providesTags: (result) =>
        result && result.listPayload
          ? [
              ...result.listPayload.map(({ id }) => ({ type: "SignatureService" as const, id })),
              { type: "SignatureService" as const, id: "LIST" }
            ]
          : [{ type: "SignatureService", id: "LIST" }]
    }),
    GetListSignatureByUserId: builder.query<ListResponse<SignatureDTO>, { userId: string }>({
      query: ({ userId }) => ({
        url: `/Signature/getListSignatureByUserId`,
        method: "GET",
        params: { userId }
      }),
      providesTags: (result, error, arg) => [{ type: "SignatureService", id: `${arg.userId}` }]
    }),
    InsertSignature: builder.mutation<payloadResult, Partial<SignatureDTO>>({
      query: (Signature) => ({
        url: `/Signature/insertSignature`,
        method: "POST",
        data: Signature
      }),
      invalidatesTags: [{ type: "SignatureService", id: "LIST" }]
    }),
    UpdateSignature: builder.mutation<payloadResult, { id: string; Signature: Partial<SignatureDTO> }>({
      query: ({ id, Signature }) => ({
        url: `/Signature/updateSignature/${id}`,
        method: "PUT",
        data: Signature
      }),
      invalidatesTags: (result, error, arg) => [{ type: "SignatureService", id: arg.id }]
    }),
    DeleteSignature: builder.mutation<payloadResult, { idSignature: string[] }>({
      query: ({ idSignature }) => ({
        url: `/Signature/deleteSignature`,
        method: "DELETE",
        data: idSignature
      }),
      invalidatesTags: [{ type: "SignatureService", id: "LIST" }]
    }),
    DeleteSignatureByUserId: builder.mutation<payloadResult, { userIds: string[] }>({
      query: ({ userIds }) => ({
        url: `/Signature/deleteSignatureByUserId`,
        method: "DELETE",
        data: userIds
      }),
      invalidatesTags: [{ type: "SignatureService", id: "LIST" }]
    }),
    SetDefaultSignatureTemplate: builder.mutation<payloadResult, { id: string }>({
      query: ({ id }) => ({
        url: `/Signature/setDefaultSignature`,
        method: "GET",
        params: { id }
      }),
      invalidatesTags: (result) => (result ? [{ type: "SignatureService", id: "LIST" }] : [])
    })
  })
});

export const {
  useGetListSignatureQuery,
  useGetListSignatureActiveQuery,
  useGetListSignatureByUserIdQuery,
  useInsertSignatureMutation,
  useUpdateSignatureMutation,
  useDeleteSignatureMutation,
  useDeleteSignatureByUserIdMutation,
  useSetDefaultSignatureTemplateMutation
} = SignatureService;
