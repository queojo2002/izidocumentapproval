import { axiosBaseQuery } from "@API/http/axiosBaseQuery";
import { ListResponse } from "@models/common";
import { WorkflowHistoryDTO, WorkflowHistoryStepDTO } from "@models/workflowHistoryDTO";
import { createApi } from "@reduxjs/toolkit/query/react";
import { WorkflowInstancesDTO } from "~/models/workflowInstancesDTO";

export const WorkFlowApisService = createApi({
  reducerPath: "WorkFlowApisService",
  tagTypes: ["WorkFlowApisService"],
  baseQuery: axiosBaseQuery(),
  endpoints: (builder) => ({
    updateStepWorkFlow: builder.mutation<
      ListResponse<any>,
      {
        itemId: string;
        userIdApprove?: string;
        isTerminated: boolean;
        isRequestToChange: boolean;
        isAssignment: boolean;
        message?: string;
        appId?: string;
      }
    >({
      query: (data) => ({
        url: `/workFlow/updateStepWorkFlow`,
        method: "PUT",
        data
      }),
      invalidatesTags: (result, error, arg) => [{ type: "WorkFlowApisService", id: arg.itemId }]
    }),
    SendWorkflowOpinion: builder.mutation<
      ListResponse<any>,
      {
        itemId: string;
        message: string;
        appId: string;
      }
    >({
      query: (data) => ({
        url: `/workFlow/sendWorkflowOpinion`,
        method: "PUT",
        data
      }),
      invalidatesTags: (result, error, arg) => [{ type: "WorkFlowApisService", id: arg.itemId }]
    }),
    WorkflowForward: builder.mutation<
      ListResponse<any>,
      {
        itemId: string;
        userIdApprove?: string;
        isTerminated: boolean;
        isRequestToChange: boolean;
        isAssignment: boolean;
        message?: string;
        appId?: string;
      }
    >({
      query: (data) => ({
        url: `/workFlow/workflowForward`,
        method: "PUT",
        data
      }),
      invalidatesTags: (result, error, arg) => [{ type: "WorkFlowApisService", id: arg.itemId }]
    }),
    UpdateStepWorkFlowByDocument: builder.mutation<
      ListResponse<any>,
      {
        idWorkFlowInstance: string;
        isTerminated: boolean;
        isRequestToChange: boolean;
        message: string;
        idDocument: string;
      }
    >({
      query: (data) => ({
        url: `/workFlow/updateStepWorkFlowByDocumnet`,
        method: "PUT",
        data
      }),
      invalidatesTags: (result, error, arg) => [{ type: "WorkFlowApisService", id: arg.idWorkFlowInstance }]
    }),
    GetListOpinionsByInstanceAndStep: builder.query<
      ListResponse<any>,
      { idWorkFlowInstance: string; currentStepId: string }
    >({
      query: ({ idWorkFlowInstance, currentStepId }) => ({
        url: `/workFlow/getListOpinionsByInstanceAndStep`,
        method: "GET",
        params: { idWorkFlowInstance, currentStepId }
      }),
      providesTags: (result, error, arg) => [{ type: "WorkFlowApisService", id: arg.idWorkFlowInstance }]
    }),
    getListWorkflowHistoriesByIdInstance: builder.query<
      ListResponse<WorkflowHistoryDTO>,
      { idWorkFlowInstance: string }
    >({
      query: ({ idWorkFlowInstance }) => ({
        url: `/workFlow/getListWorkflowHistoriesByIdInstance`,
        method: "GET",
        params: { idWorkFlowInstance }
      }),
      providesTags: (result, error, arg) => [{ type: "WorkFlowApisService", id: arg.idWorkFlowInstance }]
    }),
    GetListWorkflowHistoriesStepByIdInstance: builder.query<
      ListResponse<WorkflowHistoryStepDTO>,
      { idWorkFlowInstance: string; templateId: string }
    >({
      query: ({ idWorkFlowInstance, templateId }) => ({
        url: `/workFlow/getListWorkflowHistoriesStepByIdInstance`,
        method: "GET",
        params: { idWorkFlowInstance, templateId }
      }),
      providesTags: (result, error, arg) => [{ type: "WorkFlowApisService", id: arg.idWorkFlowInstance }]
    }),
    GetValidApprovers: builder.query<ListResponse<any>, { itemId: string; appId: string }>({
      query: ({ itemId, appId }) => ({
        url: `/workflowApp/getValidApprovers`,
        method: "GET",
        params: { itemId, appId }
      })
    }),
    GetWorkflowInstancesById: builder.query<ListResponse<WorkflowInstancesDTO>, { itemId: string }>({
      query: ({ itemId }) => ({
        url: `/workFlow/getWorkflowInstancesById`,
        method: "Get",
        params: { itemId }
      }),
      providesTags: (result, error, arg) => [{ type: "WorkFlowApisService", id: arg.itemId }]
    })
  })
});

export const {
  useUpdateStepWorkFlowMutation,
  useSendWorkflowOpinionMutation,
  useWorkflowForwardMutation,
  useUpdateStepWorkFlowByDocumentMutation,
  useGetListOpinionsByInstanceAndStepQuery,
  useGetListWorkflowHistoriesByIdInstanceQuery,
  useLazyGetListWorkflowHistoriesByIdInstanceQuery,
  useGetValidApproversQuery,
  useLazyGetValidApproversQuery,
  useGetListWorkflowHistoriesStepByIdInstanceQuery,
  useLazyGetListWorkflowHistoriesStepByIdInstanceQuery,
  useGetWorkflowInstancesByIdQuery
} = WorkFlowApisService;
