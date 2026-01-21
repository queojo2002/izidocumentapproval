import { createApi } from "@reduxjs/toolkit/query/react";
import { axiosBaseQuery } from "@API/http/axiosBaseQuery";
import { ListResponse, pagination, payloadResult } from "~/models/common";
import { MenusDTO } from "@models/MenusDTO";

export const MenusService = createApi({
  reducerPath: "MenusService",
  tagTypes: ["MenusService"],
  baseQuery: axiosBaseQuery(),
  endpoints: (builder) => ({
    GetListMenus: builder.query<ListResponse<MenusDTO>, pagination>({
      query: ({ pageSize, pageNumber }): any => ({
        url: `/Menus/getListMenus`,
        params: { pageSize, pageNumber }
      }),
      providesTags(result) {
        if (result && result.listPayload) {
          const { listPayload } = result;
          return [
            ...listPayload.map(({ id }) => ({ type: "MenusService" as const, id })),
            {
              type: "MenusService" as const,
              id: "LIST"
            }
          ];
        }
        return [{ type: "MenusService", id: "LIST" }];
      }
    }),
    InsertListMenus: builder.mutation<payloadResult, { unit: Partial<MenusDTO> }>({
      query: ({ unit }) => ({
        url: `/Menus/insertListMenus`,
        method: "POST",
        data: unit
      }),
      invalidatesTags: (result) => (result ? [{ type: "MenusService", id: "LIST" }] : [])
    })
  })
});

export const { useGetListMenusQuery, useInsertListMenusMutation } = MenusService;
