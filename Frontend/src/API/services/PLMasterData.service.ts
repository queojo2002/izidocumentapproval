import { axiosBaseQuery } from "@API/http/axiosBaseQuery";
import { createApi } from "@reduxjs/toolkit/query/react";
import { ListResponse, payloadResult } from "~/models/common";
import { PLMasterDataDTO } from "~/models/PLMasterDataDTO";

export const PLMasterDataService = createApi({
  reducerPath: "PLMasterDataService",
  tagTypes: ["PLMasterDataService"],
  baseQuery: axiosBaseQuery(),
  endpoints: (builder) => ({
    GetListPLMasterData: builder.query<
      ListResponse<PLMasterDataDTO>,
      { pageNumber?: number; pageSize?: number; searchTerm?: string }
    >({
      query: ({ pageNumber = 1, pageSize = 20, searchTerm = "" }) => ({
        url: `/pLMasterData/getListPLMasterData`,
        method: "GET",
        params: { pageNumber, pageSize, searchTerm }
      }),
      providesTags: (result) =>
        result && result.listPayload
          ? [
              ...result.listPayload.map(({ id }) => ({ type: "PLMasterDataService" as const, id })),
              { type: "PLMasterDataService" as const, id: "LIST" }
            ]
          : [{ type: "PLMasterDataService", id: "LIST" }]
    }),
    InsertPLMasterData: builder.mutation<payloadResult, Partial<PLMasterDataDTO>>({
      query: (PLMasterData) => ({
        url: `/pLMasterData/insertPLMasterData`,
        method: "POST",
        data: PLMasterData
      }),
      invalidatesTags: [{ type: "PLMasterDataService", id: "LIST" }]
    }),
    UpdatePLMasterData: builder.mutation<payloadResult, { id: string; PLMasterData: Partial<PLMasterDataDTO> }>({
      query: ({ id, PLMasterData }) => ({
        url: `/pLMasterData/updatePLMasterData/${id}`,
        method: "PUT",
        data: PLMasterData
      }),
      invalidatesTags: (result, error, arg) => [{ type: "PLMasterDataService", id: arg.id }]
    }),
    DeletePLMasterData: builder.mutation<payloadResult, { idsPLMasterData: string[] }>({
      query: ({ idsPLMasterData }) => ({
        url: `/pLMasterData/deletePLMasterData`,
        method: "DELETE",
        data: idsPLMasterData
      }),
      invalidatesTags: [{ type: "PLMasterDataService", id: "LIST" }]
    }),
    ActiveListPLMasterData: builder.mutation<payloadResult, { idsPLMasterData: string[] }>({
      query: ({ idsPLMasterData }) => ({
        url: `/pLMasterData/activeListPLMasterData`,
        method: "POST",
        data: idsPLMasterData
      }),
      invalidatesTags: [{ type: "PLMasterDataService", id: "LIST" }]
    })
  })
});

export const {
  useGetListPLMasterDataQuery,
  useInsertPLMasterDataMutation,
  useUpdatePLMasterDataMutation,
  useDeletePLMasterDataMutation,
  useActiveListPLMasterDataMutation
} = PLMasterDataService;
