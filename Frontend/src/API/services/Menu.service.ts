import { axiosBaseQuery } from "@API/http/axiosBaseQuery";
import { createApi } from "@reduxjs/toolkit/query/react";
import { AppCustomDTO } from "~/models/AppDTO";
import { ListResponse, pagination, payloadResult } from "~/models/common";
import { MappingMenuDTO } from "~/models/MappingMenuDTO";
import { MenuDTO } from "~/models/MenuDTO";
import { MenuPermissionsDTO } from "~/models/MenuPermissionsDTO";

export const MenuService = createApi({
  reducerPath: "MenuService",
  tagTypes: ["MenuService"],
  baseQuery: axiosBaseQuery(),
  endpoints: (builder) => ({
    GetListMenu: builder.query<ListResponse<MenuDTO>, pagination>({
      query: ({ pageSize, pageNumber, searchText }): any => ({
        url: `/menu/getListMenu`,
        params: { pageSize, pageNumber, searchText }
      }),
      providesTags(result) {
        if (result && result.listPayload) {
          const { listPayload } = result;
          return [
            ...listPayload.map(({ id }) => ({ type: "MenuService" as const, id })),
            { type: "MenuService" as const, id: "LIST" }
          ];
        }
        return [{ type: "MenuService", id: "LIST" }];
      }
    }),
    GetListMenuByUser: builder.query<ListResponse<MenuDTO>, pagination>({
      query: ({ pageSize, pageNumber }): any => ({
        url: `/menu/getListMenuByUser`,
        params: { pageSize, pageNumber }
      }),
      providesTags(result) {
        if (result && result.listPayload) {
          const { listPayload } = result;
          return [
            ...listPayload.map(({ id }) => ({ type: "MenuService" as const, id })),
            { type: "MenuService" as const, id: "LIST" }
          ];
        }
        return [{ type: "MenuService", id: "LIST" }];
      }
    }),
    GetListMenuParent: builder.query<ListResponse<MenuDTO>, pagination>({
      query: ({ pageSize, pageNumber, searchText }): any => ({
        url: `/menu/getListMenuParent`,
        params: { pageSize, pageNumber, searchText }
      }),
      providesTags(result) {
        if (result && result.listPayload) {
          const { listPayload } = result;
          return [
            ...listPayload.map(({ id }) => ({ type: "MenuService" as const, id })),
            { type: "MenuService" as const, id: "LIST" }
          ];
        }
        return [{ type: "MenuService", id: "LIST" }];
      }
    }),
    GetListMenuHaveApp: builder.query<ListResponse<MenuDTO>, pagination>({
      query: ({ pageSize, pageNumber, searchText }): any => ({
        url: `/menu/getListMenuHaveApp`,
        params: { pageSize, pageNumber, searchText }
      }),
      providesTags(result) {
        if (result && result.listPayload) {
          const { listPayload } = result;
          return [
            ...listPayload.map(({ id }) => ({ type: "MenuService" as const, id })),
            { type: "MenuService" as const, id: "LIST" }
          ];
        }
        return [{ type: "MenuService", id: "LIST" }];
      }
    }),
    GetMenuById: builder.query<ListResponse<MenuDTO>, { idMenu: string }>({
      query: ({ idMenu }): any => ({
        url: `/menu/getMenuById`,
        params: { idMenu }
      }),
      providesTags: (result, error, arg) => [{ type: "MenuService", id: arg.idMenu }]
    }),
    GetMappingMenuById: builder.query<ListResponse<MappingMenuDTO>, { idMenu: string }>({
      query: ({ idMenu }): any => ({
        url: `/menu/getMappingMenuById`,
        params: { idMenu }
      }),
      providesTags: (result, error, arg) => [{ type: "MenuService", id: arg.idMenu }]
    }),
    GetMenuAppById: builder.query<ListResponse<MenuDTO>, { idMenu: string }>({
      query: ({ idMenu }): any => ({
        url: `/menu/getMenuAppById`,
        params: { idMenu }
      }),
      providesTags: (result, error, arg) => [{ type: "MenuService", id: arg.idMenu }]
    }),
    GetMenuByAppTd: builder.query<ListResponse<MenuDTO>, { appId: string }>({
      query: ({ appId }): any => ({
        url: `/menu/getMenuByAppTd`,
        params: { appId: appId }
      }),
      providesTags: (result, error, arg) => [{ type: "MenuService", id: arg.appId }]
    }),
    GetMenuNoIsParen: builder.query<ListResponse<MenuDTO>, { idMenu: string }>({
      query: ({ idMenu }): any => ({
        url: `/menu/getMenuNoIsParen`,
        params: { idMenu }
      }),
      providesTags: (result, error, arg) => [{ type: "MenuService", id: arg.idMenu }]
    }),
    GetAppIdByMenusUrl: builder.query<ListResponse<AppCustomDTO>, { menusUrl: string }>({
      query: ({ menusUrl }): any => ({
        url: `/menu/getAppIdByMenusUrl`,
        params: { menusUrl }
      })
    }),
    InsertMenu: builder.mutation<payloadResult, { Menu: Partial<MenuDTO> }>({
      query: ({ Menu }) => ({
        url: `/menu/insertMenu`,
        method: "POST",
        data: Menu
      }),
      invalidatesTags: (result) => (result ? [{ type: "MenuService", id: "LIST" }] : [])
    }),
    UpdateMenu: builder.mutation<payloadResult, { Menu: Partial<MenuDTO> }>({
      query: ({ Menu }) => ({
        url: `/menu/updateMenu`,
        method: "PUT",
        data: Menu
      }),
      invalidatesTags: (result, error, arg) => (result ? [{ type: "MenuService", id: arg.Menu.id }] : [])
    }),
    UpdateMappingMenu: builder.mutation<payloadResult, { Menu: Partial<MappingMenuDTO> }>({
      query: ({ Menu }) => ({
        url: `/menu/updateMappingMenu`,
        method: "PUT",
        data: Menu
      }),
      invalidatesTags: (result, error, arg) => (result ? [{ type: "MenuService", id: arg.Menu.id }] : [])
    }),
    SortMenu: builder.mutation<payloadResult, { Menu: Partial<MenuDTO>[] }>({
      query: ({ Menu }) => ({
        url: `/menu/sortMenu`,
        method: "POST",
        data: Menu
      }),
      invalidatesTags: (result) => (result ? [{ type: "MenuService", id: "LIST" }] : [])
    }),
    SortMappingMenu: builder.mutation<payloadResult, { Menu: Partial<MenuDTO>[] }>({
      query: ({ Menu }) => ({
        url: `/menu/sortMappingMenu`,
        method: "POST",
        data: Menu
      }),
      invalidatesTags: (result) => (result ? [{ type: "MenuService", id: "LIST" }] : [])
    }),
    DeleteMenu: builder.mutation<payloadResult, { listId: string[] }>({
      query: ({ listId }) => ({
        url: `/menu/deleteMenu`,
        method: "DELETE",
        data: listId
      }),
      invalidatesTags: (result) => (result ? [{ type: "MenuService", id: "LIST" }] : [])
    }),
    ActiveListMenu: builder.mutation<payloadResult, { idsMenu: string[] }>({
      query: ({ idsMenu }) => ({
        url: `/menu/activeListMenu`,
        method: "POST",
        data: idsMenu
      }),
      invalidatesTags: (result) => (result ? [{ type: "MenuService", id: "LIST" }] : [])
    }),
    InsertPermissions: builder.mutation<payloadResult, { MenuPermissions: Partial<MenuPermissionsDTO> }>({
      query: ({ MenuPermissions }) => ({
        url: `/menu/permissions`,
        method: "POST",
        data: MenuPermissions
      }),
      invalidatesTags: (result) => (result ? [{ type: "MenuService", id: "LIST" }] : [])
    }),
    GetListUserPermissionByMenuId: builder.query<ListResponse<MenuPermissionsDTO>, { menuId: string }>({
      query: ({ menuId }): any => ({
        url: `/menu/permissions/user/${menuId}`
      }),
      providesTags: (result, error, arg) => [{ type: "MenuService", id: arg.menuId }]
    }),
    GetListRolePermissionByMenuId: builder.query<ListResponse<MenuPermissionsDTO>, { menuId: string }>({
      query: ({ menuId }): any => ({
        url: `/menu/permissions/role/${menuId}`
      }),
      providesTags: (result, error, arg) => [{ type: "MenuService", id: arg.menuId }]
    }),
    GetListUnitPermissionByMenuId: builder.query<ListResponse<MenuPermissionsDTO>, { menuId: string }>({
      query: ({ menuId }): any => ({
        url: `/menu/permissions/unit/${menuId}`
      }),
      providesTags: (result, error, arg) => [{ type: "MenuService", id: arg.menuId }]
    })
  })
});

export const {
  useGetListMenuQuery,
  useGetListMenuParentQuery,
  useGetMenuByIdQuery,
  useGetListMenuHaveAppQuery,
  useGetMenuNoIsParenQuery,
  useInsertMenuMutation,
  useUpdateMenuMutation,
  useDeleteMenuMutation,
  useActiveListMenuMutation,
  useGetMenuAppByIdQuery,
  useGetMenuByAppTdQuery,
  useGetAppIdByMenusUrlQuery,
  useGetListMenuByUserQuery,
  useGetListUserPermissionByMenuIdQuery,
  useGetListRolePermissionByMenuIdQuery,
  useGetListUnitPermissionByMenuIdQuery,
  useInsertPermissionsMutation,
  useSortMenuMutation,
  useSortMappingMenuMutation,
  useGetMappingMenuByIdQuery,
  useUpdateMappingMenuMutation
} = MenuService;
