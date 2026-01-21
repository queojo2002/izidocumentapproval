import { axiosBaseQuery } from "@API/http/axiosBaseQuery";
import { createApi } from "@reduxjs/toolkit/query/react";
import { ListResponse, payloadResult } from "~/models/common";
import { CategoryDTO } from "~/models/CategoryDTO";

export const CategoryService = createApi({
  reducerPath: "CategoryService",
  tagTypes: ["CategoryService"],
  baseQuery: axiosBaseQuery(),
  endpoints: (builder) => ({
    GetListCategories: builder.query<
      ListResponse<CategoryDTO>,
      { pageNumber?: number; pageSize?: number; searchTerm?: string }
    >({
      query: ({ pageNumber = 1, pageSize = 20, searchTerm = "" }) => ({
        url: `/categories/getListCategories`,
        method: "GET",
        params: { pageNumber, pageSize, searchTerm }
      }),
      providesTags: (result) =>
        result && result.listPayload
          ? [
              ...result.listPayload.map(({ id }) => ({ type: "CategoryService" as const, id })),
              { type: "CategoryService" as const, id: "LIST" }
            ]
          : [{ type: "CategoryService", id: "LIST" }]
    }),
    InsertCategory: builder.mutation<payloadResult, Partial<CategoryDTO>>({
      query: (category) => ({
        url: `/categories/insertCategory`,
        method: "POST",
        data: category
      }),
      invalidatesTags: [{ type: "CategoryService", id: "LIST" }]
    }),
    UpdateCategory: builder.mutation<payloadResult, { id: string; category: Partial<CategoryDTO> }>({
      query: ({ id, category }) => ({
        url: `/categories/updateCategory/${id}`,
        method: "PUT",
        data: category
      }),
      invalidatesTags: (result, error, arg) => [{ type: "CategoryService", id: arg.id }]
    }),
    DeleteCategory: builder.mutation<payloadResult, { idsCategory: string[] }>({
      query: ({ idsCategory }) => ({
        url: `/categories/deleteCategory`,
        method: "DELETE",
        data: idsCategory
      }),
      invalidatesTags: [{ type: "CategoryService", id: "LIST" }]
    }),
    ActiveListCategory: builder.mutation<payloadResult, { idsCategory: string[] }>({
      query: ({ idsCategory }) => ({
        url: `/categories/activeListCategory`,
        method: "POST",
        data: idsCategory
      }),
      invalidatesTags: [{ type: "CategoryService", id: "LIST" }]
    })
  })
});

export const {
  useGetListCategoriesQuery,
  useInsertCategoryMutation,
  useUpdateCategoryMutation,
  useDeleteCategoryMutation,
  useActiveListCategoryMutation
} = CategoryService;
