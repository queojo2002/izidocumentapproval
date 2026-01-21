import { axiosBaseQuery } from "@API/http/axiosBaseQuery";
import { createApi } from "@reduxjs/toolkit/query/react";
import { CreateCommentDTO, EditCommentDTO } from "~/models/CommentDTO";
import { CommentItemDTO } from "~/models/CommentItemDTO";
import { ListResponse, payloadResult } from "~/models/common";

export const CommentService = createApi({
  reducerPath: "CommentService",
  tagTypes: ["CommentService"],
  baseQuery: axiosBaseQuery(),
  endpoints: (builder) => ({
    GetListCommentByItemId: builder.query<ListResponse<CommentItemDTO>, { itemId: string }>({
      query: ({ itemId }) => ({
        url: `/comment/getListCommentByItemId`,
        method: "GET",
        params: { itemId }
      }),
      providesTags(result) {
        if (result && result.listPayload) {
          const { listPayload } = result;
          return [
            ...listPayload.map(({ id }) => ({ type: "CommentService" as const, id: id! })),
            {
              type: "CommentService" as const,
              id: "LIST"
            }
          ];
        }
        return [{ type: "CommentService", id: "LIST" }];
      }
    }),
    InsertComment: builder.mutation<payloadResult, { Comment: Partial<CreateCommentDTO> }>({
      query: ({ Comment }) => ({
        url: `/comment/insertComment`,
        method: "POST",
        data: Comment
      }),
      invalidatesTags: (result) => (result ? [{ type: "CommentService", id: "LIST" }] : [])
    }),
    UpdateComment: builder.mutation<payloadResult, { Comment: Partial<EditCommentDTO> }>({
      query: ({ Comment }) => ({
        url: `/comment/updateComment`,
        method: "POST",
        data: Comment
      }),
      invalidatesTags: (result) => (result ? [{ type: "CommentService", id: "LIST" }] : [])
    }),
    DeleteComment: builder.mutation<payloadResult, { id: string }>({
      query: ({ id }) => ({
        url: `/comment/deleteComment/${id}`,
        method: "DELETE",
        data: { id }
      }),
      invalidatesTags: (result) => (result ? [{ type: "CommentService", id: "LIST" }] : [])
    }),
    ToggleLike: builder.mutation<payloadResult, { commentId: string }>({
      query: ({ commentId }) => ({
        url: `/comment/toggleLike`,
        method: "GET",
        params: { commentId }
      }),
      invalidatesTags: (result) => (result ? [{ type: "CommentService", id: "LIST" }] : [])
    })
  })
});

export const {
  useGetListCommentByItemIdQuery,
  useInsertCommentMutation,
  useUpdateCommentMutation,
  useDeleteCommentMutation,
  useToggleLikeMutation
} = CommentService;
