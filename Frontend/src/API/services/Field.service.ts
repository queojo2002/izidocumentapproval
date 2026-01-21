import { createApi } from "@reduxjs/toolkit/query/react";
import { axiosBaseQuery } from "@API/http/axiosBaseQuery";
import { ListResponse, pagination, payloadResult } from "~/models/common";
import { FieldDTO } from "@models/FieldDTO";
import { globalVariable } from "~/globalVariable";

export const FieldService = createApi({
  reducerPath: "FieldService",
  tagTypes: ["FieldService"],
  baseQuery: axiosBaseQuery(),
  endpoints: (builder) => ({
    GetListField: builder.query<ListResponse<FieldDTO>, pagination>({
      query: ({ pageSize, pageNumber }): any => ({
        url: `/Field/getListField`,
        params: { pageSize, pageNumber }
      }),
      providesTags(result) {
        if (result && result.listPayload) {
          const { listPayload } = result;
          return [
            ...listPayload.map(({ id }) => ({ type: "FieldService" as const, id })),
            {
              type: "FieldService" as const,
              id: "LIST"
            }
          ];
        }
        return [{ type: "FieldService", id: "LIST" }];
      }
    }),

    GetFieldById: builder.query<ListResponse<FieldDTO>, { idField: string }>({
      query: ({ idField }): any => ({
        url: `/Field/getFieldById`,
        params: { idField }
      }),
      providesTags: (result, error, arg) => [{ type: "FieldService", id: arg.idField }]
    }),
    InsertField: builder.mutation<payloadResult, { Field: Partial<FieldDTO> }>({
      query: ({ Field }) => ({
        url: `/Field/insertField`,
        method: "POST",
        data: Field
      }),
      invalidatesTags: (result) => (result ? [{ type: "FieldService", id: "LIST" }] : [])
    }),
    UpdateField: builder.mutation<payloadResult, { Field: Partial<FieldDTO> }>({
      query: ({ Field }) => ({
        url: `/Field/updateField`,
        method: "PUT",
        data: Field
      }),
      invalidatesTags: (result, error, arg) => (result ? [{ type: "FieldService", id: arg.Field.id }] : [])
    }),
    DeleteField: builder.mutation<payloadResult, { listId: string[] }>({
      query: ({ listId }) => ({
        url: `/Field/deleteField`,
        method: "DELETE",
        data: listId
      }),
      invalidatesTags: (result) => (result ? [{ type: "FieldService", id: "LIST" }] : [])
    })
  })
});

export const getFileField = (fileNameId: string) => {
  return `${globalVariable.urlServerApi}/api/v1/Field/getFileField?fileNameId=${fileNameId}`;
};

export const {
  useGetListFieldQuery,
  useGetFieldByIdQuery,
  useInsertFieldMutation,
  useUpdateFieldMutation,
  useDeleteFieldMutation
} = FieldService;
