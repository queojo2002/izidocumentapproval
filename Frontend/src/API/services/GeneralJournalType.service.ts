import { axiosBaseQuery } from "@API/http/axiosBaseQuery";
import { createApi } from "@reduxjs/toolkit/query/react";
import { ListResponse, payloadResult } from "~/models/common";
import { GeneralJournalTypeDTO } from "~/models/GeneralJournalTypeDTO";

export const GeneralJournalTypeService = createApi({
  reducerPath: "GeneralJournalTypeService",
  tagTypes: ["GeneralJournalTypeService"],
  baseQuery: axiosBaseQuery(),
  endpoints: (builder) => ({
    GetListGeneralJournalType: builder.query<
      ListResponse<GeneralJournalTypeDTO>,
      { pageNumber?: number; pageSize?: number; searchTerm?: string }
    >({
      query: ({ pageNumber = 1, pageSize = 20, searchTerm = "" }) => ({
        url: `/GeneralJournalType/getListGeneralJournalType`,
        method: "GET",
        params: { pageNumber, pageSize, searchTerm }
      }),
      providesTags: (result) =>
        result && result.listPayload
          ? [
              ...result.listPayload.map(({ id }) => ({ type: "GeneralJournalTypeService" as const, id })),
              { type: "GeneralJournalTypeService" as const, id: "LIST" }
            ]
          : [{ type: "GeneralJournalTypeService", id: "LIST" }]
    }),
    InsertGeneralJournalType: builder.mutation<payloadResult, Partial<GeneralJournalTypeDTO>>({
      query: (GeneralJournalType) => ({
        url: `/GeneralJournalType/insertGeneralJournalType`,
        method: "POST",
        data: GeneralJournalType
      }),
      invalidatesTags: [{ type: "GeneralJournalTypeService", id: "LIST" }]
    }),
    UpdateGeneralJournalType: builder.mutation<
      payloadResult,
      { id: string; GeneralJournalType: Partial<GeneralJournalTypeDTO> }
    >({
      query: ({ id, GeneralJournalType }) => ({
        url: `/GeneralJournalType/updateGeneralJournalType/${id}`,
        method: "PUT",
        data: GeneralJournalType
      }),
      invalidatesTags: (result, error, arg) => [{ type: "GeneralJournalTypeService", id: arg.id }]
    }),
    DeleteGeneralJournalType: builder.mutation<payloadResult, { idsGeneralJournalType: string[] }>({
      query: ({ idsGeneralJournalType }) => ({
        url: `/GeneralJournalType/deleteGeneralJournalType`,
        method: "DELETE",
        data: idsGeneralJournalType
      }),
      invalidatesTags: [{ type: "GeneralJournalTypeService", id: "LIST" }]
    }),
    ActiveListGeneralJournalType: builder.mutation<payloadResult, { idsGeneralJournalType: string[] }>({
      query: ({ idsGeneralJournalType }) => ({
        url: `/GeneralJournalType/activeListGeneralJournalType`,
        method: "POST",
        data: idsGeneralJournalType
      }),
      invalidatesTags: [{ type: "GeneralJournalTypeService", id: "LIST" }]
    })
  })
});

export const {
  useGetListGeneralJournalTypeQuery,
  useInsertGeneralJournalTypeMutation,
  useUpdateGeneralJournalTypeMutation,
  useDeleteGeneralJournalTypeMutation,
  useActiveListGeneralJournalTypeMutation
} = GeneralJournalTypeService;
