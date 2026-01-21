import { axiosBaseQuery } from "@API/http/axiosBaseQuery";
import { createApi } from "@reduxjs/toolkit/query/react";
import axios from "axios";
import { globalVariable } from "~/globalVariable";
import { ListResponse, paginationCreatedBy, payloadResult } from "~/models/common";
import GeneralJournal, {
  GeneralJournalDetail,
  GeneralJournalRequest,
  SearchGeneralJournalDetailArgs
} from "~/models/generalJournal";
import { getCookie } from "~/units/cookie/cookie";

export const GeneralJournalsApisService = createApi({
  reducerPath: "GeneralJournalsApisService",
  tagTypes: ["GeneralJournalsApisService"],
  baseQuery: axiosBaseQuery(),
  endpoints: (builder) => ({
    GetListGeneralJournals: builder.query<ListResponse<GeneralJournal>, paginationCreatedBy>({
      query: (params) => ({
        url: `/generalJournals/getListGeneralJournals`,
        method: "GET",
        params
      }),
      providesTags(result) {
        if (result && result.listPayload) {
          const { listPayload } = result;
          return [
            ...listPayload.map(({ id }) => ({ type: "GeneralJournalsApisService" as const, id })),
            {
              type: "GeneralJournalsApisService" as const,
              id: "LIST"
            }
          ];
        }
        return [{ type: "GeneralJournalsApisService", id: "LIST" }];
      }
    }),
    GetListGeneralJournalDetails: builder.query<ListResponse<GeneralJournalDetail>, paginationCreatedBy>({
      query: (params) => ({
        url: `/generalJournals/getListGeneralJournalDetails`,
        method: "GET",
        params
      }),
      providesTags(result) {
        if (result && result.listPayload) {
          const { listPayload } = result;
          return [
            ...listPayload.map(({ id }) => ({ type: "GeneralJournalsApisService" as const, id })),
            {
              type: "GeneralJournalsApisService" as const,
              id: "LIST"
            }
          ];
        }
        return [{ type: "GeneralJournalsApisService", id: "LIST" }];
      }
    }),
    SearchGeneralJournalDetails: builder.query<ListResponse<GeneralJournalDetail>, SearchGeneralJournalDetailArgs>({
      query: (args) => ({
        url: `/generalJournals/searchGeneralJournalDetails`,
        method: "POST",
        data: args
      }),
      providesTags: (result, error, arg) => [{ type: "GeneralJournalsApisService", id: arg.documentNo || "LIST" }]
    }),
    GetGeneralJournalsById: builder.query<ListResponse<GeneralJournalRequest>, { id: string }>({
      query: ({ id }) => ({
        url: `/generalJournals/getGeneralJournalsById`,
        method: "GET",
        params: { id }
      }),
      providesTags: (result, error, arg) => [{ type: "GeneralJournalsApisService", id: arg.id }]
    }),
    GetGeneralJournalDetailById: builder.query<ListResponse<GeneralJournalDetail>, { id: string }>({
      query: ({ id }) => ({
        url: `/generalJournals/getGeneralJournalDetailById`,
        method: "GET",
        params: { id }
      })
    }),
    InsertAndUpdateGeneralJournals: builder.mutation<payloadResult, Partial<GeneralJournalRequest>>({
      query: (generalJournal) => ({
        url: `/generalJournals/insertAndUpdateGeneralJournals`,
        method: "POST",
        data: generalJournal
      }),
      invalidatesTags: (result) => (result ? [{ type: "GeneralJournalsApisService", id: "LIST" }] : [])
    }),
    ImportGeneralJournals: builder.mutation<payloadResult, File>({
      query: (file) => {
        const formData = new FormData();
        formData.append("file", file);

        return {
          url: `/generalJournals/importGeneralJournals`,
          method: "POST",
          data: formData,
          headers: {
            "Content-Type": "multipart/form-data"
          }
        };
      },
      invalidatesTags: (result) => (result ? [{ type: "GeneralJournalsApisService", id: "LIST" }] : [])
    })
  })
});

export const DownloadGeneralJournalsFile = async () => {
  const url = `${globalVariable.urlServerApi}/api/v1/generalJournals/exportGeneralJournalsDetail`;
  return await axios.get(url, {
    responseType: "blob",
    headers: {
      Authorization: `Bearer ${getCookie("jwt")}`
    }
  });
};

export const {
  useGetListGeneralJournalsQuery,
  useInsertAndUpdateGeneralJournalsMutation,
  useGetGeneralJournalsByIdQuery,
  useGetListGeneralJournalDetailsQuery,
  useGetGeneralJournalDetailByIdQuery,
  useSearchGeneralJournalDetailsQuery,
  useImportGeneralJournalsMutation
} = GeneralJournalsApisService;
