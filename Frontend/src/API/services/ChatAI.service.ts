import { axiosBaseQuery } from "@API/http/axiosBaseQuery";
import { createApi } from "@reduxjs/toolkit/query/react";

export const ChatAIService = createApi({
  reducerPath: "ChatAIService",
  tagTypes: ["ChatAIService"],
  baseQuery: axiosBaseQuery(),
  endpoints: (builder) => ({
    ChatAI: builder.mutation<{ answer: string }, { question: string }>({
      query: ({ question }) => ({
        url: "/chatbot/chatAI", // trùng với route backend
        method: "POST",
        data: { question }
      }),
      invalidatesTags: [{ type: "ChatAIService", id: "AI" }]
    })
  })
});

export const { useChatAIMutation } = ChatAIService;
