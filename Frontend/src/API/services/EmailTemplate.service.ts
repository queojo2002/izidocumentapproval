import { axiosBaseQuery } from "@API/http/axiosBaseQuery";
import { createApi } from "@reduxjs/toolkit/query/react";
import { ListResponse, pagination, payloadResult } from "~/models/common";
import { EmailTemplatesDTO } from "~/models/EmailTemplatesDTO";

export const EmailTemplateService = createApi({
  reducerPath: "EmailTemplateService",
  tagTypes: ["EmailTemplateService"],
  baseQuery: axiosBaseQuery(),
  endpoints: (builder) => ({
    GetListEmailTemplate: builder.query<ListResponse<EmailTemplatesDTO>, pagination>({
      query: ({ pageSize, pageNumber }): any => ({
        url: `/emailTemplate/getListEmailTemplate?pageNumber=${pageNumber}&pageSize=${pageSize}`
      }),
      providesTags(result) {
        if (result && result.listPayload) {
          const { listPayload } = result;
          return [
            ...listPayload.map(({ id }) => ({ type: "EmailTemplateService" as const, id })),
            {
              type: "EmailTemplateService" as const,
              id: "LIST"
            }
          ];
        }
        return [{ type: "EmailTemplateService", id: "LIST" }];
      }
    }),
    GetEmailTemplateById: builder.query<ListResponse<EmailTemplatesDTO>, { id: string }>({
      query: ({ id }): any => ({
        url: `/emailTemplate/getEmailTemplateById?id=${id}`
      }),
      providesTags: (result, error, arg) => [{ type: "EmailTemplateService", id: arg.id }]
    }),
    InsertEmailTemplate: builder.mutation<payloadResult, { EmailTemplate: Partial<EmailTemplatesDTO> }>({
      query: ({ EmailTemplate }) => ({
        url: `/emailTemplate/insertEmailTemplate`,
        method: "POST",
        data: EmailTemplate
      }),
      invalidatesTags: (result) => (result ? [{ type: "EmailTemplateService", id: "LIST" }] : [])
    }),
    UpdateEmailTemplate: builder.mutation<payloadResult, { EmailTemplate: Partial<EmailTemplatesDTO> }>({
      query: ({ EmailTemplate }) => ({
        url: `/emailTemplate/updateEmailTemplate`,
        method: "PUT",
        data: EmailTemplate
      }),
      invalidatesTags: (result, error, arg) =>
        result
          ? [
              {
                type: "EmailTemplateService",
                id: arg.EmailTemplate.id
              },
              { type: "EmailTemplateService", id: "L" }
            ]
          : []
    }),
    DeleteEmailTemplate: builder.mutation<payloadResult, { ids: string[] }>({
      query: ({ ids }) => ({
        url: `/emailTemplate/deleteEmailTemplate`,
        method: "DELETE",
        data: [...ids]
      }),
      invalidatesTags: (result) => (result ? [{ type: "EmailTemplateService", id: "LIST" }] : [])
    })
  })
});

export const {
  useGetListEmailTemplateQuery,
  useGetEmailTemplateByIdQuery,
  useInsertEmailTemplateMutation,
  useUpdateEmailTemplateMutation,
  useDeleteEmailTemplateMutation
} = EmailTemplateService;
