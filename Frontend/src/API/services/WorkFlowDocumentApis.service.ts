import { axiosBaseQuery } from "@API/http/axiosBaseQuery";
import { ListResponse } from "@models/common";
import { WorkflowDocumentHistoryDTO, WorkflowDocumentHistoryStepDTO } from "@models/workflowDocumentHistoryDTO";
import { createApi } from "@reduxjs/toolkit/query/react";
import { WorkflowDocumentDTO } from "~/models/WorkflowDocumentDTO";

export const WorkFlowDocumentApisService = createApi({
  reducerPath: "WorkFlowDocumentApisService",
  tagTypes: ["WorkFlowDocumentApisService"],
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
        url: `/workFlowDocument/updateStepWorkFlow`,
        method: "PUT",
        data
      }),
      invalidatesTags: (result, error, arg) => [{ type: "WorkFlowDocumentApisService", id: arg.itemId }]
    }),
    InsertWorkFlowDocument: builder.mutation<
      ListResponse<any>,
      {
        itemId: string;
        userId?: string;
        message?: string;
        typeDocument?: string;
      }
    >({
      query: (data) => ({
        url: `/workFlowDocument/insertWorkFlowDocument`,
        method: "PUT",
        data
      }),
      invalidatesTags: (result, error, arg) => [{ type: "WorkFlowDocumentApisService", id: arg.itemId }]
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
        url: `/workFlowDocument/updateStepWorkFlowByDocumnet`,
        method: "PUT",
        data
      }),
      invalidatesTags: (result, error, arg) => [{ type: "WorkFlowDocumentApisService", id: arg.idWorkFlowInstance }]
    }),
    getListWorkflowHistoriesByIdInstance: builder.query<
      ListResponse<WorkflowDocumentHistoryDTO>,
      { idWorkFlowInstance: string }
    >({
      query: ({ idWorkFlowInstance }) => ({
        url: `/workFlowDocument/getListWorkflowHistoriesByIdInstance`,
        method: "GET",
        params: { idWorkFlowInstance }
      }),
      providesTags: (result, error, arg) => [{ type: "WorkFlowDocumentApisService", id: arg.idWorkFlowInstance }]
    }),
    GetListWorkflowHistoriesStepByIdInstance: builder.query<
      ListResponse<WorkflowDocumentHistoryStepDTO>,
      { idWorkFlowInstance: string; templateId: string }
    >({
      query: ({ idWorkFlowInstance, templateId }) => ({
        url: `/workFlowDocument/getListWorkflowHistoriesStepByIdInstance`,
        method: "GET",
        params: { idWorkFlowInstance, templateId }
      }),
      providesTags: (result, error, arg) => [{ type: "WorkFlowDocumentApisService", id: arg.idWorkFlowInstance }]
    }),
    GetValidApprovers: builder.query<ListResponse<any>, { itemId: string; typeDocument: string }>({
      query: ({ itemId, typeDocument }) => ({
        url: `/workFlowDocument/getValidApprovers`,
        method: "GET",
        params: { itemId, typeDocument }
      })
    }),
    GetWorkflowDocumentInstancesByItemId: builder.query<ListResponse<WorkflowDocumentDTO>, { itemId: string }>({
      query: ({ itemId }) => ({
        url: `/workFlowDocument/getWorkflowDocumentInstancesByItemId`,
        method: "GET",
        params: { itemId }
      })
    })
  })
});

export const {
  useUpdateStepWorkFlowMutation,
  useInsertWorkFlowDocumentMutation,
  useUpdateStepWorkFlowByDocumentMutation,
  useGetListWorkflowHistoriesByIdInstanceQuery,
  useLazyGetListWorkflowHistoriesByIdInstanceQuery,
  useGetValidApproversQuery,
  useLazyGetValidApproversQuery,
  useGetWorkflowDocumentInstancesByItemIdQuery,
  useGetListWorkflowHistoriesStepByIdInstanceQuery,
  useLazyGetListWorkflowHistoriesStepByIdInstanceQuery
} = WorkFlowDocumentApisService;
