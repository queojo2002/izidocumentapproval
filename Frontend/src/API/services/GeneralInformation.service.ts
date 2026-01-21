import { axiosBaseQuery } from "@API/http/axiosBaseQuery";
import { createApi } from "@reduxjs/toolkit/query/react";
import { ListResponse, payloadResult } from "~/models/common";
import { GeneralInformationDTO } from "~/models/GeneralInformationDTO";

export const GeneralInformationService = createApi({
  reducerPath: "GeneralInformationService",
  tagTypes: ["GeneralInformationService"],
  baseQuery: axiosBaseQuery(),
  endpoints: (builder) => ({
    GetGeneralInformationById: builder.query<ListResponse<GeneralInformationDTO>, void>({
      query: () => ({
        url: `/generalInformation/getGeneralInformationById`,
        method: "GET"
      }),
      providesTags: ["GeneralInformationService"]
    }),
    UpdateGeneralInformation: builder.mutation<
      payloadResult,
      { id: string; generalInformation: Partial<GeneralInformationDTO> }
    >({
      query: ({ id, generalInformation }) => ({
        url: `/generalInformation/updateGeneralInformation/${id}`,
        method: "PUT",
        data: generalInformation
      }),
      invalidatesTags: ["GeneralInformationService"]
    })
  })
});

export const { useGetGeneralInformationByIdQuery, useUpdateGeneralInformationMutation } = GeneralInformationService;
