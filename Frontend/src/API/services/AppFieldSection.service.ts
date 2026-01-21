import { axiosBaseQuery } from "@API/http/axiosBaseQuery";
import { createApi } from "@reduxjs/toolkit/query/react";
import { AppFieldDTO } from "~/models/AppFieldDTO";
import { AppFieldSectionDTO } from "~/models/AppFieldSectionDTO";
import { ListResponse, payloadResult } from "~/models/common";

export const AppFieldSectionService = createApi({
  reducerPath: "AppFieldSectionService",
  tagTypes: ["AppFieldSection"],
  baseQuery: axiosBaseQuery(),
  endpoints: (builder) => ({
    getListAppFieldSectionByAppId: builder.query<ListResponse<AppFieldSectionDTO>, { appId: string }>({
      query: ({ appId }) => ({
        method: "GET",
        url: `/appFieldSections/getListAppFieldSectionByAppId`,
        params: { appId }
      }),
      providesTags: (result) =>
        result?.listPayload
          ? [
              ...result.listPayload.map(({ id }) => ({
                type: "AppFieldSection" as const,
                id
              })),
              { type: "AppFieldSection" as const, id: "LIST" }
            ]
          : [{ type: "AppFieldSection", id: "LIST" }]
    }),
    InsertAppFieldSection: builder.mutation<payloadResult, { AppFieldSection: Partial<AppFieldSectionDTO> }>({
      query: ({ AppFieldSection }) => ({
        url: `/appFieldSections/insertAppFieldSection`,
        method: "POST",
        data: AppFieldSection
      }),
      invalidatesTags: [{ type: "AppFieldSection", id: "LIST" }]
    }),
    UpdateAppFieldSection: builder.mutation<payloadResult, { AppFieldSection: Partial<AppFieldSectionDTO> }>({
      query: ({ AppFieldSection }) => ({
        url: `/appFieldSections/updateAppFieldSection`,
        method: "PUT",
        data: AppFieldSection
      }),
      invalidatesTags: (result, error, arg) => [{ type: "AppFieldSection", id: arg.AppFieldSection.id }]
    }),
    DeleteAppFieldSection: builder.mutation<payloadResult, { ids: string[] }>({
      query: ({ ids }) => ({
        url: `/appFieldSections/deleteAppFieldSection`,
        method: "DELETE",
        data: ids
      }),
      invalidatesTags: [{ type: "AppFieldSection", id: "LIST" }]
    }),
    UpdateFieldsInSection: builder.mutation<payloadResult, { appFieldSectionId: string; appFieldIds: string[] }>({
      query: ({ appFieldSectionId, appFieldIds }) => ({
        url: `/appFieldSectionField/updateAppFieldSectionField`,
        method: "PUT",
        data: { appFieldSectionId, appFieldIds }
      })
    }),
    UpdateSortAppFieldSectionField: builder.mutation<payloadResult, { appFieldSectionFieldId: string; sort: number }>({
      query: ({ appFieldSectionFieldId, sort }) => ({
        url: `/appFieldSectionField/updateSortAppFieldSectionField`,
        method: "PUT",
        data: { appFieldSectionFieldId, sort }
      })
    }),
    GetListAppFieldSectionFieldsUsed: builder.query<ListResponse<AppFieldDTO>, { appFieldSectionId: string }>({
      query: ({ appFieldSectionId }) => ({
        url: `/appFieldSectionField/getListAppFieldSectionFieldUsed`,
        method: "GET",
        params: { appFieldSectionId }
      })
    }),
    GetListAppFieldSectionFieldsUnused: builder.query<ListResponse<AppFieldDTO>, { appId: string }>({
      query: ({ appId }) => ({
        url: `/appFieldSectionField/getListAppFieldSectionFieldUnused`,
        method: "GET",
        params: { appId }
      })
    }),
    RemoveFieldsInSection: builder.mutation<payloadResult, { appFieldSectionId: string; appFieldIds: string[] }>({
      query: ({ appFieldSectionId, appFieldIds }) => ({
        url: `/appFieldSectionField/removeFieldsInSection`,
        method: "DELETE",
        data: { appFieldSectionId, appFieldIds }
      })
    })
  })
});

export const {
  useGetListAppFieldSectionByAppIdQuery,
  useInsertAppFieldSectionMutation,
  useUpdateAppFieldSectionMutation,
  useDeleteAppFieldSectionMutation,
  useUpdateFieldsInSectionMutation,
  useGetListAppFieldSectionFieldsUsedQuery,
  useGetListAppFieldSectionFieldsUnusedQuery,
  useRemoveFieldsInSectionMutation,
  useUpdateSortAppFieldSectionFieldMutation
} = AppFieldSectionService;
