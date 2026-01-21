import { axiosBaseQuery } from "@API/http/axiosBaseQuery";
import { createApi } from "@reduxjs/toolkit/query/react";
import { ListResponse, pagination, payloadResult } from "~/models/common";
import { PartnerDTO } from "~/models/PartnerDTO";

export const PartnerService = createApi({
  reducerPath: "PartnerService",
  tagTypes: ["PartnerService"],
  baseQuery: axiosBaseQuery(),
  endpoints: (builder) => ({
    GetListPartner: builder.query<ListResponse<PartnerDTO>, pagination>({
      query: ({ pageSize, pageNumber }): any => ({
        url: `/partner/getListPartner?pageNumber=${pageNumber}&pageSize=${pageSize}`
      }),
      providesTags(result) {
        if (result && result.listPayload) {
          const { listPayload } = result;
          return [
            ...listPayload.map(({ id }) => ({ type: "PartnerService" as const, id })),
            {
              type: "PartnerService" as const,
              id: "LIST"
            }
          ];
        }
        return [{ type: "PartnerService", id: "LIST" }];
      }
    }),
    GetPartnerById: builder.query<ListResponse<PartnerDTO>, { id: string }>({
      query: ({ id }): any => ({
        url: `/partner/getPartnerById?id=${id}`
      }),
      providesTags: (result, error, arg) => [{ type: "PartnerService", id: arg.id }]
    }),
    InsertPartner: builder.mutation<payloadResult, { Partner: Partial<PartnerDTO> }>({
      query: ({ Partner }) => ({
        url: `/partner/insertPartner`,
        method: "POST",
        data: Partner
      }),
      invalidatesTags: (result) => (result ? [{ type: "PartnerService", id: "LIST" }] : [])
    }),
    UpdatePartner: builder.mutation<payloadResult, { Partner: Partial<PartnerDTO> }>({
      query: ({ Partner }) => ({
        url: `/partner/updatePartner`,
        method: "PUT",
        data: Partner
      }),
      invalidatesTags: (result, error, arg) =>
        result
          ? [
              {
                type: "PartnerService",
                id: arg.Partner.id
              },
              { type: "PartnerService", id: "L" }
            ]
          : []
    }),
    DeletePartner: builder.mutation<payloadResult, { ids: string[] }>({
      query: ({ ids }) => ({
        url: `/partner/deletePartner`,
        method: "DELETE",
        data: [...ids]
      }),
      invalidatesTags: (result) => (result ? [{ type: "PartnerService", id: "LIST" }] : [])
    })
  })
});

export const {
  useGetListPartnerQuery,
  useGetPartnerByIdQuery,
  useInsertPartnerMutation,
  useUpdatePartnerMutation,
  useDeletePartnerMutation
} = PartnerService;
