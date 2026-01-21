import { axiosBaseQuery } from "@API/http/axiosBaseQuery";
import { createApi } from "@reduxjs/toolkit/query/react";
import { ListResponse, payloadResult } from "~/models/common";
import { ProfileDTO } from "~/models/ProfileDTO";

export const ProfileService = createApi({
  reducerPath: "ProfileService",
  tagTypes: ["ProfileService"],
  baseQuery: axiosBaseQuery(),
  endpoints: (builder) => ({
    GetListProfile: builder.query<
      ListResponse<ProfileDTO>,
      { pageNumber?: number; pageSize?: number; searchTerm?: string }
    >({
      query: ({ pageNumber = 1, pageSize = 20, searchTerm = "" }) => ({
        url: `/profile/getListProfile`,
        method: "GET",
        params: { pageNumber, pageSize, searchTerm }
      }),
      providesTags: (result) =>
        result && result.listPayload
          ? [
              ...result.listPayload.map(({ id }) => ({ type: "ProfileService" as const, id })),
              { type: "ProfileService" as const, id: "LIST" }
            ]
          : [{ type: "ProfileService", id: "LIST" }]
    }),
    InsertProfile: builder.mutation<payloadResult, Partial<ProfileDTO>>({
      query: (Profile) => ({
        url: `/profile/insertProfile`,
        method: "POST",
        data: Profile
      }),
      invalidatesTags: [{ type: "ProfileService", id: "LIST" }]
    }),
    UpdateProfile: builder.mutation<payloadResult, { id: string; Profile: Partial<ProfileDTO> }>({
      query: ({ id, Profile }) => ({
        url: `/profile/updateProfile/${id}`,
        method: "PUT",
        data: Profile
      }),
      invalidatesTags: (result, error, arg) => [{ type: "ProfileService", id: arg.id }]
    }),
    DeleteProfile: builder.mutation<payloadResult, { idsProfile: string[] }>({
      query: ({ idsProfile }) => ({
        url: `/profile/deleteProfile`,
        method: "DELETE",
        data: idsProfile
      }),
      invalidatesTags: [{ type: "ProfileService", id: "LIST" }]
    }),
    ActiveListProfile: builder.mutation<payloadResult, { idsProfile: string[] }>({
      query: ({ idsProfile }) => ({
        url: `/profile/activeListProfile`,
        method: "POST",
        data: idsProfile
      }),
      invalidatesTags: [{ type: "ProfileService", id: "LIST" }]
    })
  })
});

export const {
  useGetListProfileQuery,
  useInsertProfileMutation,
  useUpdateProfileMutation,
  useDeleteProfileMutation,
  useActiveListProfileMutation
} = ProfileService;
