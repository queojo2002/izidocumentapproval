import { UserLoginRequest, UserLoginResponse } from "@models/userAuth";
import { createApi } from "@reduxjs/toolkit/query/react";
import { ListResponse, payloadResult } from "~/models/common";
import { axiosBaseQuery } from "../http/axiosBaseQuery";

export const AuthApisService = createApi({
  reducerPath: "AuthApisService",
  baseQuery: axiosBaseQuery(),
  endpoints: (builder) => ({
    Login: builder.mutation<ListResponse<UserLoginResponse>, { user: Partial<UserLoginRequest> }>({
      query: ({ user }) => ({
        url: `/user/Login`,
        method: "POST",
        data: user
      })
    }),
    LoginWithToken: builder.mutation<ListResponse<UserLoginResponse>, { token: string }>({
      query: ({ token }) => ({
        url: `/user/loginWithToken`,
        method: "POST",
        data: { token }
      })
    }),
    Register: builder.mutation<payloadResult, { user: Partial<UserLoginRequest> }>({
      query: ({ user }) => ({
        url: `/user/Register`,
        method: "POST",
        data: user
      })
    })
  })
});
export const { useLoginMutation, useRegisterMutation, useLoginWithTokenMutation } = AuthApisService;
