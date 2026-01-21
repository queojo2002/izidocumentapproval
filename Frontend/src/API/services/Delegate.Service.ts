import { axiosBaseQuery } from "@API/http/axiosBaseQuery";
import { createApi } from "@reduxjs/toolkit/query/react";
import { ListResponse, payloadResult } from "~/models/common";
import { DelegateDTO } from "~/models/DelegateDTO";

export const DelegateService = createApi({
  reducerPath: "DelegateService",
  tagTypes: ["DelegateService"],
  baseQuery: axiosBaseQuery(),
  endpoints: (builder) => ({
    // Lấy tất cả ủy quyền
    GetListDelegate: builder.query<ListResponse<DelegateDTO>, { pageNumber?: number; pageSize?: number }>({
      query: ({ pageNumber = 1, pageSize = 20 }) => ({
        url: `/delegate/getAll`,
        method: "GET",
        params: { pageNumber, pageSize }
      }),
      providesTags: (result) =>
        result && result.listPayload
          ? [
              ...result.listPayload.map(({ id }) => ({
                type: "DelegateService" as const,
                id
              })),
              { type: "DelegateService" as const, id: "LIST" }
            ]
          : [{ type: "DelegateService", id: "LIST" }]
    }),

    // Lấy danh sách ủy quyền theo user
    GetListDelegateByUserId: builder.query<ListResponse<DelegateDTO>, { userId: string }>({
      query: ({ userId }) => ({
        url: `/delegate/getByUserId`,
        method: "GET",
        params: { userId }
      }),
      providesTags: (result, error, arg) => [{ type: "DelegateService", id: arg.userId }]
    }),

    // Lấy chi tiết ủy quyền
    GetDelegateById: builder.query<DelegateDTO, { id: string }>({
      query: ({ id }) => ({
        url: `/delegate/getById`,
        method: "GET",
        params: { id }
      }),
      providesTags: (result, error, arg) => [{ type: "DelegateService", id: arg.id }]
    }),

    // Thêm mới ủy quyền
    InsertDelegate: builder.mutation<payloadResult, Partial<DelegateDTO>>({
      query: (delegate) => ({
        url: `/delegate/insert`,
        method: "POST",
        data: delegate
      }),
      invalidatesTags: [{ type: "DelegateService", id: "LIST" }]
    }),

    // Cập nhật ủy quyền
    UpdateDelegate: builder.mutation<payloadResult, { id: string; delegate: Partial<DelegateDTO> }>({
      query: ({ id, delegate }) => ({
        url: `/delegate/update/${id}`,
        method: "PUT",
        data: delegate
      }),
      invalidatesTags: (result, error, arg) => [{ type: "DelegateService", id: arg.id }]
    }),

    // Xóa danh sách ủy quyền
    DeleteDelegate: builder.mutation<payloadResult, { ids: string[] }>({
      query: ({ ids }) => ({
        url: `/delegate/delete`,
        method: "DELETE",
        data: ids
      }),
      invalidatesTags: [{ type: "DelegateService", id: "LIST" }]
    })
  })
});

export const {
  useGetListDelegateQuery,
  useGetListDelegateByUserIdQuery,
  useGetDelegateByIdQuery,
  useInsertDelegateMutation,
  useUpdateDelegateMutation,
  useDeleteDelegateMutation
} = DelegateService;
