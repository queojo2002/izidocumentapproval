import { FieldOptionDTO } from "../../models/FieldOptionDTO";
import { axiosBaseQuery } from "@API/http/axiosBaseQuery";
import { createApi } from "@reduxjs/toolkit/query/react";
import { globalVariable } from "~/globalVariable";
import { ListResponse, pagination, payloadResult } from "~/models/common";

export const FieldOptionService = createApi({
  reducerPath: "FieldOptionService",
  tagTypes: ["FieldOptionService"],
  baseQuery: axiosBaseQuery(),
  endpoints: (builder) => ({
    GetListFieldOption: builder.query<ListResponse<FieldOptionDTO>, pagination>({
      query: ({ pageSize, pageNumber }): any => ({
        url: `/FieldOption/getListFieldOption`,
        params: { pageSize, pageNumber }
      }),
      providesTags(result) {
        if (result && result.listPayload) {
          const { listPayload } = result;
          return [
            ...listPayload.map(({ id }) => ({ type: "FieldOptionService" as const, id })),
            {
              type: "FieldOptionService" as const,
              id: "LIST"
            }
          ];
        }
        return [{ type: "FieldOptionService", id: "LIST" }];
      }
    }),

    GetFieldOptionById: builder.query<ListResponse<FieldOptionDTO>, { idField: string }>({
      query: ({ idField }): any => ({
        url: `/FieldOption/getFieldOptionsByIdField`,
        params: { idField }
      }),
      providesTags: (result, error, arg) => [{ type: "FieldOptionService", id: arg.idField }]
    }),
    InsertFieldOption: builder.mutation<payloadResult, { FieldOption: Partial<FieldOptionDTO> }>({
      query: ({ FieldOption }) => ({
        url: `/FieldOption/insertFieldOption`,
        method: "POST",
        data: FieldOption
      }),
      invalidatesTags: (result) => (result ? [{ type: "FieldOptionService", id: "LIST" }] : [])
    }),
    UpdateFieldOption: builder.mutation<payloadResult, { FieldOption: Partial<FieldOptionDTO> }>({
      query: ({ FieldOption }) => ({
        url: `/FieldOption/updateFieldOption`,
        method: "PUT",
        data: FieldOption
      }),
      invalidatesTags: (result, error, arg) => (result ? [{ type: "FieldOptionService", id: arg.FieldOption.id }] : [])
    }),
    DeleteFieldOption: builder.mutation<payloadResult, { listId: string[] }>({
      query: ({ listId }) => ({
        url: `/FieldOption/deleteFieldOption`,
        method: "DELETE",
        data: listId
      }),
      invalidatesTags: (result) => (result ? [{ type: "FieldOptionService", id: "LIST" }] : [])
    })
  })
});

export const getFileFieldOption = (fileNameId: string) => {
  return `${globalVariable.urlServerApi}/api/v1/FieldOption/getFileFieldOption?fileNameId=${fileNameId}`;
};
export const {
  useGetListFieldOptionQuery,
  useGetFieldOptionByIdQuery,
  useInsertFieldOptionMutation,
  useUpdateFieldOptionMutation,
  useDeleteFieldOptionMutation
} = FieldOptionService;
