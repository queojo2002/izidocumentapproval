import { axiosBaseQuery } from "@API/http/axiosBaseQuery";
import { createApi } from "@reduxjs/toolkit/query/react";
import { ListResponse, paginationCreatedBy, payloadResult } from "~/models/common";
import { FinancialAccountsDTO } from "~/models/FinancialAccountsDTO";
import { GeneralJournalDraftDetailDTO } from "~/models/GeneralJournalDraftDetailDTO";
import { GeneralJournalsDraftByFieldDTO } from "~/models/GeneralJournalsDraftByFieldDTO";
import { GeneralJournalDraftRequest, GeneralJournalsDraftDTO } from "~/models/GeneralJournalsDraftDTO";
import { GeneralJournalsDraftMappingDTO } from "~/models/GeneralJournalsDraftMappingDTO";
import { GeneralJournalTypeDTO } from "~/models/GeneralJournalTypeDTO";
import { KHMasterDataDTO } from "~/models/KHMasterDataDTO";
import { MappingColumnDTO } from "~/models/MappingColumnDTO";
import { ObjectMasterDTO } from "~/models/ObjectMasterDTO";

export const GeneralJournalsDraftApisService = createApi({
  reducerPath: "GeneralJournalsDraftApisService",
  tagTypes: ["GeneralJournalsDraftApisService"],
  baseQuery: axiosBaseQuery(),
  endpoints: (builder) => ({
    GetListGeneralJournalsDraft: builder.query<ListResponse<GeneralJournalsDraftDTO>, paginationCreatedBy>({
      query: (params) => ({
        url: `/generalJournalsDraftr/getListGeneralJournalsDraft`,
        method: "GET",
        params
      }),
      providesTags(result) {
        if (result && result.listPayload) {
          const { listPayload } = result;
          return [
            ...listPayload.map(({ id }) => ({ type: "GeneralJournalsDraftApisService" as const, id })),
            {
              type: "GeneralJournalsDraftApisService" as const,
              id: "LIST"
            }
          ];
        }
        return [{ type: "GeneralJournalsDraftApisService", id: "LIST" }];
      }
    }),
    GetListKHMasterData: builder.query<ListResponse<KHMasterDataDTO>, paginationCreatedBy>({
      query: (params) => ({
        url: `/generalJournalsDraftr/getAllKHMasterDatas`,
        method: "GET",
        params
      }),
      providesTags(result) {
        if (result && result.listPayload) {
          const { listPayload } = result;
          return [
            ...listPayload.map(({ id }) => ({ type: "GeneralJournalsDraftApisService" as const, id })),
            {
              type: "GeneralJournalsDraftApisService" as const,
              id: "LIST"
            }
          ];
        }
        return [{ type: "GeneralJournalsDraftApisService", id: "LIST" }];
      }
    }),
    GetAllObjectMaster: builder.query<ListResponse<ObjectMasterDTO>, paginationCreatedBy>({
      query: (params) => ({
        url: `/generalJournalsDraftr/getAllObjectMaster`,
        method: "GET",
        params
      }),
      providesTags(result) {
        if (result && result.listPayload) {
          const { listPayload } = result;
          return [
            ...listPayload.map(({ id }) => ({ type: "GeneralJournalsDraftApisService" as const, id })),
            {
              type: "GeneralJournalsDraftApisService" as const,
              id: "LIST"
            }
          ];
        }
        return [{ type: "GeneralJournalsDraftApisService", id: "LIST" }];
      }
    }),
    GetListGeneralJournalType: builder.query<ListResponse<GeneralJournalTypeDTO>, paginationCreatedBy>({
      query: (params) => ({
        url: `/generalJournalsDraftr/getAllGeneralJournalType`,
        method: "GET",
        params
      }),
      providesTags(result) {
        if (result && result.listPayload) {
          const { listPayload } = result;
          return [
            ...listPayload.map(({ id }) => ({ type: "GeneralJournalsDraftApisService" as const, id })),
            {
              type: "GeneralJournalsDraftApisService" as const,
              id: "LIST"
            }
          ];
        }
        return [{ type: "GeneralJournalsDraftApisService", id: "LIST" }];
      }
    }),
    GetAllFinancialAccounts: builder.query<ListResponse<FinancialAccountsDTO>, paginationCreatedBy>({
      query: (params) => ({
        url: `/generalJournalsDraftr/getAllFinancialAccounts`,
        method: "GET",
        params
      }),
      providesTags(result) {
        if (result && result.listPayload) {
          const { listPayload } = result;
          return [
            ...listPayload.map(({ id }) => ({ type: "GeneralJournalsDraftApisService" as const, id })),
            {
              type: "GeneralJournalsDraftApisService" as const,
              id: "LIST"
            }
          ];
        }
        return [{ type: "GeneralJournalsDraftApisService", id: "LIST" }];
      }
    }),
    GetListGeneralJournalsDraftByField: builder.query<
      ListResponse<GeneralJournalsDraftByFieldDTO>,
      paginationCreatedBy
    >({
      query: (params) => ({
        url: `/generalJournalsDraftr/getListGeneralJournalsDraftByField`,
        method: "GET",
        params
      }),
      providesTags(result) {
        if (result && result.listPayload) {
          const { listPayload } = result;
          return [
            ...listPayload.map(({ id }) => ({ type: "GeneralJournalsDraftApisService" as const, id })),
            {
              type: "GeneralJournalsDraftApisService" as const,
              id: "LIST"
            }
          ];
        }
        return [{ type: "GeneralJournalsDraftApisService", id: "LIST" }];
      }
    }),
    GetGeneralJournalsDraftById: builder.query<ListResponse<GeneralJournalDraftRequest>, { id: string }>({
      query: ({ id }) => ({
        url: `/generalJournalsDraftr/getListGeneralJournalsDraftById`,
        method: "GET",
        params: { id }
      }),
      providesTags: (result, error, arg) => [{ type: "GeneralJournalsDraftApisService", id: arg.id }]
    }),
    GetListGeneralJournalDraftDetailById: builder.query<ListResponse<GeneralJournalDraftDetailDTO>, { id: string }>({
      query: ({ id }) => ({
        url: `/generalJournalsDraftr/getListGeneralJournalDraftDetailById`,
        method: "GET",
        params: { id }
      }),
      providesTags: (result, error, arg) => [{ type: "GeneralJournalsDraftApisService", id: arg.id }]
    }),
    GetByIdGeneralJournalId: builder.query<ListResponse<GeneralJournalDraftDetailDTO>, { id: string }>({
      query: ({ id }) => ({
        url: `/generalJournalsDraftr/getByIdGeneralJournalId`,
        method: "GET",
        params: { id }
      }),
      providesTags: (result, error, arg) => [{ type: "GeneralJournalsDraftApisService", id: arg.id }]
    }),
    GetListMappingColumnByAppId: builder.query<ListResponse<MappingColumnDTO>, { appId: string }>({
      query: ({ appId }) => ({
        url: `/generalJournalsDraftr/getListMappingColumnByAppId`,
        method: "GET",
        params: { appId }
      }),
      providesTags: (result, error, arg) => [{ type: "GeneralJournalsDraftApisService", id: arg.appId }]
    }),
    GetGeneralJournalsDraftByAppId: builder.query<ListResponse<GeneralJournalsDraftDTO>, { appId: string }>({
      query: ({ appId }) => ({
        url: `/generalJournalsDraftr/getGeneralJournalsDraftByAppId`,
        method: "GET",
        params: { appId }
      }),
      providesTags: (result, error, arg) => [{ type: "GeneralJournalsDraftApisService", id: arg.appId }]
    }),
    UpdateGeneralJournalsDraftMapping: builder.mutation<
      payloadResult,
      { GeneralJournalsDraftMapping: Partial<GeneralJournalsDraftMappingDTO> }
    >({
      query: ({ GeneralJournalsDraftMapping }) => ({
        url: `/generalJournalsDraftr/updateGeneralJournalsDraftMapping`,
        method: "PUT",
        data: GeneralJournalsDraftMapping
      }),
      invalidatesTags: (result, error, arg) =>
        result ? [{ type: "GeneralJournalsDraftApisService", id: arg.GeneralJournalsDraftMapping.id }] : []
    }),
    UpdateGeneralJournalsDraft: builder.mutation<
      payloadResult,
      { GeneralJournalsDraft: Partial<GeneralJournalsDraftDTO> }
    >({
      query: ({ GeneralJournalsDraft }) => ({
        url: `/generalJournalsDraftr/updateGeneralJournalsDraft`,
        method: "PUT",
        data: GeneralJournalsDraft
      }),
      invalidatesTags: (result, error, arg) =>
        result ? [{ type: "GeneralJournalsDraftApisService", id: arg.GeneralJournalsDraft.id }] : []
    }),
    UpdateGeneralJournalDraftDetail: builder.mutation<
      payloadResult,
      { GeneralJournalDraftDetail: Partial<GeneralJournalDraftDetailDTO> }
    >({
      query: ({ GeneralJournalDraftDetail }) => ({
        url: `/generalJournalsDraftr/updateGeneralJournalDraftDetail`,
        method: "PUT",
        data: GeneralJournalDraftDetail
      }),
      invalidatesTags: (result, error, arg) =>
        result ? [{ type: "GeneralJournalsDraftApisService", id: arg.GeneralJournalDraftDetail.id }] : []
    }),
    InsertGeneralJournalsDraft: builder.mutation<
      payloadResult,
      { GeneralJournalsDraft: Partial<GeneralJournalsDraftDTO> }
    >({
      query: ({ GeneralJournalsDraft }) => ({
        url: `/generalJournalsDraftr/insertGeneralJournalsDraft`,
        method: "POST",
        data: GeneralJournalsDraft
      }),
      invalidatesTags: (result) => (result ? [{ type: "GeneralJournalsDraftApisService", id: "LIST" }] : [])
    }),
    DeleteGeneralJournalsDraft: builder.mutation<payloadResult, { idGeneralJournalsDraft: string[] }>({
      query: ({ idGeneralJournalsDraft }) => ({
        url: `/generalJournalsDraftr/deleteGeneralJournalsDraft`,
        method: "DELETE",
        data: idGeneralJournalsDraft
      }),
      invalidatesTags: (result) => (result ? [{ type: "GeneralJournalsDraftApisService", id: "LIST" }] : [])
    }),
    DeleteMappingColumn: builder.mutation<payloadResult, { ids: string[] }>({
      query: ({ ids }) => ({
        url: `/generalJournalsDraftr/deleteMappingColumn`,
        method: "DELETE",
        data: ids
      }),
      invalidatesTags: (result) => (result ? [{ type: "GeneralJournalsDraftApisService", id: "LIST" }] : [])
    }),
    InsertGeneralJournalsDraftMapping: builder.mutation<
      payloadResult,
      { GeneralJournalsDraftMapping: Partial<GeneralJournalsDraftMappingDTO> }
    >({
      query: ({ GeneralJournalsDraftMapping }) => ({
        url: `/generalJournalsDraftr/insertGeneralJournalsDraftMapping`,
        method: "POST",
        data: GeneralJournalsDraftMapping
      }),
      invalidatesTags: (result) => (result ? [{ type: "GeneralJournalsDraftApisService", id: "LIST" }] : [])
    }),
    InsertMappingColumn: builder.mutation<payloadResult, { MappingColumn: Partial<MappingColumnDTO> }>({
      query: ({ MappingColumn }) => ({
        url: `/generalJournalsDraftr/insertMappingColumn`,
        method: "POST",
        data: MappingColumn
      }),
      invalidatesTags: (result) => (result ? [{ type: "GeneralJournalsDraftApisService", id: "LIST" }] : [])
    }),
    GetLinkMappingByGeneralJournalsDraft: builder.query<
      ListResponse<GeneralJournalsDraftMappingDTO>,
      { appDataLinkConfigId: string; appFieldTargetId: string }
    >({
      query: ({ appDataLinkConfigId, appFieldTargetId }): any => ({
        url: `/generalJournalsDraftr/getLinkMappingByGeneralJournalsDraft`,
        params: { appDataLinkConfigId, appFieldTargetId }
      }),
      providesTags: (result, error, arg) => [{ type: "GeneralJournalsDraftApisService", id: arg.appDataLinkConfigId }]
    }),
    InsertMappingData: builder.mutation<payloadResult, { id: string }>({
      query: ({ id }) => ({
        url: `/generalJournalsDraftr/insertMappingData`,
        method: "POST",
        params: { id }
      }),
      invalidatesTags: (result) => (result ? [{ type: "GeneralJournalsDraftApisService", id: "LIST" }] : [])
    }),
    InsertAndUpdateGeneralJournalsDraft: builder.mutation<payloadResult, Partial<GeneralJournalDraftRequest>>({
      query: (generalJournal) => ({
        url: `/generalJournalsDraftr/insertAndUpdateGeneralJournalsDraft`,
        method: "POST",
        data: generalJournal
      }),
      invalidatesTags: (result) => (result ? [{ type: "GeneralJournalsDraftApisService", id: "LIST" }] : [])
    })
  })
});

export const {
  useGetListGeneralJournalsDraftQuery,
  useGetGeneralJournalsDraftByIdQuery,
  useGetGeneralJournalsDraftByAppIdQuery,
  useUpdateGeneralJournalsDraftMappingMutation,
  useInsertGeneralJournalsDraftMutation,
  useDeleteGeneralJournalsDraftMutation,
  useGetListGeneralJournalsDraftByFieldQuery,
  useInsertGeneralJournalsDraftMappingMutation,
  useInsertMappingColumnMutation,
  useGetListMappingColumnByAppIdQuery,
  useGetLinkMappingByGeneralJournalsDraftQuery,
  useGetListKHMasterDataQuery,
  useGetAllFinancialAccountsQuery,
  useGetListGeneralJournalTypeQuery,
  useGetAllObjectMasterQuery,
  useGetByIdGeneralJournalIdQuery,
  useUpdateGeneralJournalsDraftMutation,
  useUpdateGeneralJournalDraftDetailMutation,
  useGetListGeneralJournalDraftDetailByIdQuery,
  useInsertMappingDataMutation,
  useDeleteMappingColumnMutation,
  useInsertAndUpdateGeneralJournalsDraftMutation
} = GeneralJournalsDraftApisService;
