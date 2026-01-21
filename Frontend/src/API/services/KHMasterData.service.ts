import { axiosBaseQuery } from "@API/http/axiosBaseQuery";
import { createApi } from "@reduxjs/toolkit/query/react";
import { ListResponse, payloadResult } from "~/models/common";
import { KHMasterDataDTO } from "~/models/KHMasterDataDTO";

export const KHMasterDataService = createApi({
  reducerPath: "KHMasterDataService",
  tagTypes: ["KHMasterDataService"],
  baseQuery: axiosBaseQuery(),
  endpoints: (builder) => ({
    GetListKHMasterData: builder.query<
      ListResponse<KHMasterDataDTO>,
      { pageNumber?: number; pageSize?: number; searchTerm?: string }
    >({
      query: ({ pageNumber = 1, pageSize = 20, searchTerm = "" }) => ({
        url: `/kHMasterData/getListKHMasterData`,
        method: "GET",
        params: { pageNumber, pageSize, searchTerm }
      }),
      providesTags: (result) =>
        result && result.listPayload
          ? [
              ...result.listPayload.map(({ id }) => ({ type: "KHMasterDataService" as const, id })),
              { type: "KHMasterDataService" as const, id: "LIST" }
            ]
          : [{ type: "KHMasterDataService", id: "LIST" }]
    }),
    InsertKHMasterData: builder.mutation<payloadResult, Partial<KHMasterDataDTO>>({
      query: (KHMasterData) => ({
        url: `/kHMasterData/insertKHMasterData`,
        method: "POST",
        data: KHMasterData
      }),
      invalidatesTags: [{ type: "KHMasterDataService", id: "LIST" }]
    }),
    UpdateKHMasterData: builder.mutation<payloadResult, { id: string; KHMasterData: Partial<KHMasterDataDTO> }>({
      query: ({ id, KHMasterData }) => ({
        url: `/kHMasterData/updateKHMasterData/${id}`,
        method: "PUT",
        data: KHMasterData
      }),
      invalidatesTags: (result, error, arg) => [{ type: "KHMasterDataService", id: arg.id }]
    }),
    DeleteKHMasterData: builder.mutation<payloadResult, { idsKHMasterData: string[] }>({
      query: ({ idsKHMasterData }) => ({
        url: `/kHMasterData/deleteKHMasterData`,
        method: "DELETE",
        data: idsKHMasterData
      }),
      invalidatesTags: [{ type: "KHMasterDataService", id: "LIST" }]
    }),
    ActiveListKHMasterData: builder.mutation<payloadResult, { idsKHMasterData: string[] }>({
      query: ({ idsKHMasterData }) => ({
        url: `/kHMasterData/activeListKHMasterData`,
        method: "POST",
        data: idsKHMasterData
      }),
      invalidatesTags: [{ type: "KHMasterDataService", id: "LIST" }]
    })
  })
});

export const {
  useGetListKHMasterDataQuery,
  useInsertKHMasterDataMutation,
  useUpdateKHMasterDataMutation,
  useDeleteKHMasterDataMutation,
  useActiveListKHMasterDataMutation
} = KHMasterDataService;
