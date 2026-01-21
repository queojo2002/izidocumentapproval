import { axiosBaseQuery } from "@API/http/axiosBaseQuery";
import { createApi } from "@reduxjs/toolkit/query/react";
import { ListResponse } from "~/models/common";

export const SearchApisService = createApi({
  reducerPath: "SearchApisService",
  tagTypes: ["SearchApisService"],
  baseQuery: axiosBaseQuery(),
  endpoints: (builder) => ({
    SearchByKeyword: builder.query<ListResponse<SearchItemDTO>, { keyword: string }>({
      query: ({ keyword }): any => ({
        url: `/search/query?keyword=${keyword}`
      }),
      providesTags: (result, error, arg) => [{ type: "SearchApisService", id: arg.keyword }]
    }),
    RebuildIndex: builder.mutation<{ totalIndexed: number }, void>({
      query: () => ({
        url: `/search/rebuild-index`,
        method: "POST"
      }),
      invalidatesTags: ["SearchApisService"]
    })
  })
});
export const { useRebuildIndexMutation, useLazySearchByKeywordQuery, useSearchByKeywordQuery } = SearchApisService;
