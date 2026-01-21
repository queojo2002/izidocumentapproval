import { axiosBaseQuery } from "@API/http/axiosBaseQuery";
import { createApi } from "@reduxjs/toolkit/query/react";
import { ListResponse, payloadResult } from "~/models/common";
import { CategoryItemDTO } from "~/models/CategoryItemDTO";

export const CategoryItemService = createApi({
  reducerPath: "CategoryItemService",
  tagTypes: ["CategoryItemService"],
  baseQuery: axiosBaseQuery(),
  endpoints: (builder) => ({
    GetListCategoryItem: builder.query<
      ListResponse<CategoryItemDTO>,
      { categoryId: string; pageNumber?: number; pageSize?: number }
    >({
      query: ({ categoryId, pageNumber = 1, pageSize = 20 }) => ({
        url: `/categories/${categoryId}/items/getListCategoryItem`,
        method: "GET",
        params: { pageNumber, pageSize }
      }),
      providesTags: (result) =>
        result && result.listPayload
          ? [
              ...result.listPayload.map(({ id }) => ({ type: "CategoryItemService" as const, id })),
              { type: "CategoryItemService" as const, id: "LIST" }
            ]
          : [{ type: "CategoryItemService", id: "LIST" }]
    }),
    InsertCategoryItem: builder.mutation<payloadResult, { categoryId: string; item: Partial<CategoryItemDTO> }>({
      query: ({ categoryId, item }) => ({
        url: `/categories/${categoryId}/items/insertCategoryItem`,
        method: "POST",
        data: item
      }),
      invalidatesTags: [{ type: "CategoryItemService", id: "LIST" }]
    }),
    UpdateCategoryItem: builder.mutation<
      payloadResult,
      { categoryId: string; itemId: string; item: Partial<CategoryItemDTO> }
    >({
      query: ({ categoryId, itemId, item }) => ({
        url: `/categories/${categoryId}/items/updateCategoryItem/${itemId}`,
        method: "PUT",
        data: item
      }),
      invalidatesTags: (_result, _error, arg) => [{ type: "CategoryItemService", id: arg.itemId }]
    }),
    DeleteCategoryItem: builder.mutation<payloadResult, { categoryId: string; itemId: string }>({
      query: ({ categoryId, itemId }) => ({
        url: `/categories/${categoryId}/items/deleteCategoryItem/${itemId}`,
        method: "DELETE"
      }),
      invalidatesTags: [{ type: "CategoryItemService", id: "LIST" }]
    })
  })
});

export const {
  useGetListCategoryItemQuery,
  useInsertCategoryItemMutation,
  useUpdateCategoryItemMutation,
  useDeleteCategoryItemMutation
} = CategoryItemService;
