import { axiosBaseQuery } from "@API/http/axiosBaseQuery";
import { createApi } from "@reduxjs/toolkit/query/react";
import { ListResponse, payloadResult } from "~/models/common";
import { ObjectMasterDTO } from "~/models/ObjectMasterDTO";

export const ObjectMasterService = createApi({
  reducerPath: "ObjectMasterService",
  tagTypes: ["ObjectMasterService"],
  baseQuery: axiosBaseQuery(),
  endpoints: (builder) => ({
    GetListObjectMaster: builder.query<
      ListResponse<ObjectMasterDTO>,
      { pageNumber?: number; pageSize?: number; searchTerm?: string }
    >({
      query: ({ pageNumber = 1, pageSize = 20, searchTerm = "" }) => ({
        url: `/ObjectMaster/getListObjectMaster`,
        method: "GET",
        params: { pageNumber, pageSize, searchTerm }
      }),
      providesTags: (result) =>
        result && result.listPayload
          ? [
              ...result.listPayload.map(({ id }) => ({ type: "ObjectMasterService" as const, id })),
              { type: "ObjectMasterService" as const, id: "LIST" }
            ]
          : [{ type: "ObjectMasterService", id: "LIST" }]
    }),
    InsertObjectMaster: builder.mutation<payloadResult, Partial<ObjectMasterDTO>>({
      query: (ObjectMaster) => ({
        url: `/ObjectMaster/insertObjectMaster`,
        method: "POST",
        data: ObjectMaster
      }),
      invalidatesTags: [{ type: "ObjectMasterService", id: "LIST" }]
    }),
    UpdateObjectMaster: builder.mutation<payloadResult, { id: string; ObjectMaster: Partial<ObjectMasterDTO> }>({
      query: ({ id, ObjectMaster }) => ({
        url: `/ObjectMaster/updateObjectMaster/${id}`,
        method: "PUT",
        data: ObjectMaster
      }),
      invalidatesTags: (result, error, arg) => [{ type: "ObjectMasterService", id: arg.id }]
    }),
    DeleteObjectMaster: builder.mutation<payloadResult, { idsObjectMaster: string[] }>({
      query: ({ idsObjectMaster }) => ({
        url: `/ObjectMaster/deleteObjectMaster`,
        method: "DELETE",
        data: idsObjectMaster
      }),
      invalidatesTags: [{ type: "ObjectMasterService", id: "LIST" }]
    }),
    ActiveListObjectMaster: builder.mutation<payloadResult, { idsObjectMaster: string[] }>({
      query: ({ idsObjectMaster }) => ({
        url: `/ObjectMaster/activeListObjectMaster`,
        method: "POST",
        data: idsObjectMaster
      }),
      invalidatesTags: [{ type: "ObjectMasterService", id: "LIST" }]
    })
  })
});

export const {
  useGetListObjectMasterQuery,
  useInsertObjectMasterMutation,
  useUpdateObjectMasterMutation,
  useDeleteObjectMasterMutation,
  useActiveListObjectMasterMutation
} = ObjectMasterService;
