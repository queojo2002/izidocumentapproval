import { axiosBaseQuery } from "@API/http/axiosBaseQuery";
import { createApi } from "@reduxjs/toolkit/query/react";
import axios from "axios";
import { globalVariable } from "~/globalVariable";
import { ListResponse, pagination, payloadResult } from "~/models/common";
import { SearchTaskDTO } from "~/models/searchTaskDTO";
import TaskManagement, { TaskExtendApprove, TaskHistories } from "~/models/taskDTO";
import { TaskManagementLog } from "~/models/TaskManagementLogDTO";
import { WorkScheduleDTO } from "~/models/WorkScheduleDTO";
import { HandleError } from "~/package/admin/components/HandleError/HandleError";
import { getCookie } from "~/units";
import { convertByteArrayToUint8Array } from "~/units/helpers";

export const TaskManagementService = createApi({
  reducerPath: "TaskManagementService",
  tagTypes: ["TaskManagementService"],
  baseQuery: axiosBaseQuery(),
  endpoints: (builder) => ({
    GetListTaskManagement: builder.query<ListResponse<TaskManagement>, pagination>({
      query: ({ pageSize, pageNumber }): any => ({
        url: `/taskManagement/getListTaskManagement`,
        params: { pageSize, pageNumber }
      }),
      providesTags(result) {
        if (result && result.listPayload) {
          const { listPayload } = result;
          return [
            ...listPayload.map(({ id }) => ({ type: "TaskManagementService" as const, id })),
            {
              type: "TaskManagementService" as const,
              id: "LIST"
            }
          ];
        }
        return [{ type: "TaskManagementService", id: "LIST" }];
      }
    }),
    SearchTaskManagement: builder.query<ListResponse<TaskManagement>, { searchTask: SearchTaskDTO }>({
      query: ({ searchTask }): any => ({
        url: `/taskManagement/searchTask`,
        data: { ...searchTask },
        method: "POST"
      }),
      providesTags(result) {
        if (result && result.listPayload) {
          const { listPayload } = result;
          return [
            ...listPayload.map(({ id }) => ({ type: "TaskManagementService" as const, id })),
            {
              type: "TaskManagementService" as const,
              id: "LIST"
            }
          ];
        }
        return [{ type: "TaskManagementService", id: "LIST" }];
      }
    }),
    GetListTaskManagementByWorkSchedule: builder.query<ListResponse<TaskManagement>, pagination>({
      query: ({ pageSize, pageNumber }): any => ({
        url: `/taskManagement/getListTaskManagementByWorkSchedule`,
        params: { pageSize, pageNumber }
      }),
      providesTags(result) {
        if (result && result.listPayload) {
          const { listPayload } = result;
          return [
            ...listPayload.map(({ id }) => ({ type: "TaskManagementService" as const, id })),
            {
              type: "TaskManagementService" as const,
              id: "LIST"
            }
          ];
        }
        return [{ type: "TaskManagementService", id: "LIST" }];
      }
    }),
    GetTaskManagementById: builder.query<ListResponse<TaskManagement>, { id: string }>({
      query: ({ id }): any => ({
        url: `/taskManagement/getTaskManagementById`,
        params: { id }
      }),
      providesTags: (result, error, arg) => [{ type: "TaskManagementService", id: arg.id }]
    }),
    GetHistoryTaskManagement: builder.query<
      ListResponse<TaskHistories>,
      { id: string; pageSize: number; pageNumber: number }
    >({
      query: ({ id, pageSize, pageNumber }): any => ({
        url: `/taskManagement/getHistoryTaskManagement`,
        params: { id, pageSize, pageNumber }
      }),
      providesTags: (result, error, arg) => [{ type: "TaskManagementService", id: arg.id }]
    }),
    GetListByIdDocumentInternal: builder.query<
      ListResponse<TaskManagement>,
      { idDocumentInternal: string; pageSize: number; pageNumber: number }
    >({
      query: ({ idDocumentInternal, pageSize, pageNumber }): any => ({
        url: `/taskManagement/getListByIdDocumentInternal`,
        params: { idDocumentInternal, pageSize, pageNumber }
      }),
      providesTags: (result, error, arg) => [{ type: "TaskManagementService", id: arg.idDocumentInternal }]
    }),
    InsertTaskManagement: builder.mutation<payloadResult, { TaskManagement: Partial<TaskManagement> }>({
      query: ({ TaskManagement }) => ({
        url: `/taskManagement/insertTaskManagement`,
        method: "POST",
        data: TaskManagement
      }),
      invalidatesTags: (result) => (result ? [{ type: "TaskManagementService", id: "LIST" }] : [])
    }),

    InsertWorkSchedule: builder.mutation<payloadResult, { WorkSchedule: Partial<WorkScheduleDTO> }>({
      query: ({ WorkSchedule }) => ({
        url: `/WorkSchedule/insertWorkSchedule`,
        method: "POST",
        data: WorkSchedule
      }),
      invalidatesTags: (result) => (result ? [{ type: "TaskManagementService", id: "LIST" }] : [])
    }),
    AssignTaskManagement: builder.mutation<payloadResult, { TaskManagement: Partial<TaskManagement> }>({
      query: ({ TaskManagement }) => ({
        url: `/taskManagement/assignTaskManagement`,
        method: "POST",
        data: TaskManagement
      }),
      invalidatesTags: (result) => (result ? [{ type: "TaskManagementService", id: "LIST" }] : [])
    }),
    UpdateTaskManagement: builder.mutation<payloadResult, { TaskManagement: Partial<TaskManagement> }>({
      query: ({ TaskManagement }) => ({
        url: `/taskManagement/updateTaskManagement`,
        method: "PUT",
        data: TaskManagement
      }),
      invalidatesTags: (result, error, arg) =>
        result ? [{ type: "TaskManagementService", id: arg.TaskManagement.id }] : []
    }),
    UpdateTaskManagementStatus: builder.mutation<payloadResult, { TaskManagement: Partial<TaskManagement> }>({
      query: ({ TaskManagement }) => ({
        url: `/taskManagement/updateTaskManagementStatus`,
        method: "PUT",
        data: TaskManagement
      })
    }),
    UpdateTaskManagementScale: builder.mutation<payloadResult, { TaskManagement: Partial<TaskManagement> }>({
      query: ({ TaskManagement }) => ({
        url: `/taskManagement/updateTaskManagementScale`,
        method: "PUT",
        data: TaskManagement
      })
    }),
    ProcessTaskManagement: builder.mutation<payloadResult, { TaskManagement: Partial<TaskManagement> }>({
      query: ({ TaskManagement }) => ({
        url: `/taskManagement/processTaskManagement`,
        method: "POST",
        data: TaskManagement
      })
    }),
    ExtendTaskManagement: builder.mutation<payloadResult, { TaskManagement: Partial<TaskManagement> }>({
      query: ({ TaskManagement }) => ({
        url: `/taskManagement/extendTaskManagement`,
        method: "POST",
        data: TaskManagement
      })
    }),
    ApproveExtendTaskManagement: builder.mutation<payloadResult, { TaskExtendApprove: Partial<TaskExtendApprove> }>({
      query: ({ TaskExtendApprove }) => ({
        url: `/taskManagement/approveExtendTaskManagement`,
        method: "POST",
        data: TaskExtendApprove
      })
    }),
    DeleteTaskManagement: builder.mutation<payloadResult, { listId: string[] }>({
      query: ({ listId }) => ({
        url: `/taskManagement/deleteTaskManagement`,
        method: "DELETE",
        data: listId
      }),
      invalidatesTags: (result) => (result ? [{ type: "TaskManagementService", id: "LIST" }] : [])
    }),
    DeleteTaskAttachment: builder.mutation<payloadResult, { id: string }>({
      query: ({ id }) => ({
        url: `/taskManagement/deleteTaskAttachmentMapping`,
        method: "DELETE",
        params: { id }
      }),
      invalidatesTags: (result) => (result ? [{ type: "TaskManagementService", id: "LIST" }] : [])
    }),
    GetAllByTaskId: builder.query<
      ListResponse<TaskManagementLog>,
      { pageNumber?: number; pageSize?: number; taskId?: string }
    >({
      query: ({ pageNumber = 0, pageSize = 0, taskId }) => ({
        url: `/taskManagement/getAllByTaskId`,
        method: "GET",
        params: { pageNumber, pageSize, taskId }
      }),
      providesTags: (result) =>
        result && result.listPayload
          ? [
              ...result.listPayload.map(({ id }) => ({ type: "TaskManagementService" as const, id })),
              { type: "TaskManagementService" as const, id: "LIST" }
            ]
          : [{ type: "TaskManagementService", id: "LIST" }]
    })
  })
});

export const downloadAttachmentById = async (id: string) => {
  try {
    const response = await axios.get(
      `${globalVariable.urlServerApi}/api/v1/attachmentFile/DownloadAttachmentById?id=${id}`
    );

    if (response?.data?.isSuccess) {
      const res = response.data.object;

      const blob = new Blob([convertByteArrayToUint8Array(res.content)], {
        type: res.type
      });

      const url = window.URL.createObjectURL(blob);

      const a = document.createElement("a");
      a.href = url;
      a.download = res.fileName;
      document.body.appendChild(a);
      a.click();

      a.remove();
      window.URL.revokeObjectURL(url);
    }
  } catch (error) {
    return Promise.reject(error);
  }
};

export const uploadAttachment = async (files: FormData) => {
  try {
    const response = await axios.post(`${globalVariable.urlServerApi}/api/v1/attachmentFile/uploadFiles`, files, {
      headers: {
        "Content-Type": "multipart/form-data",
        Authorization: `Bearer ${getCookie("jwt")}`
      }
    });

    return response.data;
  } catch (error) {
    return Promise.reject(error);
  }
};
export const uploadPrintApp = async (files: FormData) => {
  try {
    const response = await axios.post(
      `${globalVariable.urlServerApi}/api/v1/attachmentFile/uploadFilesPrinter`,
      files,
      {
        headers: {
          "Content-Type": "multipart/form-data",
          Authorization: `Bearer ${getCookie("jwt")}`
        }
      }
    );

    return response.data;
  } catch (error) {
    return Promise.reject(error);
  }
};
export const getAttachmentById = async (id: string) => {
  try {
    const response = await axios.get(`${globalVariable.urlServerApi}/api/v1/attachmentFile/getAttachmentById/${id}`);

    return response.data;
  } catch (error) {
    return Promise.reject(error);
  }
};

export const downloadExcelTaskManagement = async (payload: any) => {
  const url = `${globalVariable.urlServerApi}/api/v1/taskManagement/exportPersonalTaskReport`;

  try {
    const response = await axios.post(url, payload, {
      responseType: "blob",
      headers: {
        Authorization: `Bearer ${getCookie("jwt")}`
      }
    });
    const blob = new Blob([response.data], {
      type: "application/vnd.openxmlformats-officedocument.spreadsheetml.sheet"
    });

    const urlBlob = window.URL.createObjectURL(blob);
    const link = document.createElement("a");

    link.href = urlBlob;
    link.setAttribute("download", `BaoCao_CongViec_${Date.now()}.xlsx`);
    document.body.appendChild(link);
    link.click();
    link.remove();
  } catch (error: any) {
    await HandleError(error);
  }
};

export const {
  useGetListTaskManagementQuery,
  useGetTaskManagementByIdQuery,
  useInsertTaskManagementMutation,
  useUpdateTaskManagementMutation,
  useDeleteTaskManagementMutation,
  useAssignTaskManagementMutation,
  useProcessTaskManagementMutation,
  useExtendTaskManagementMutation,
  useApproveExtendTaskManagementMutation,
  useUpdateTaskManagementStatusMutation,
  useGetHistoryTaskManagementQuery,
  useLazyGetHistoryTaskManagementQuery,
  useGetListByIdDocumentInternalQuery,
  useGetAllByTaskIdQuery,
  useUpdateTaskManagementScaleMutation,
  useInsertWorkScheduleMutation,
  useGetListTaskManagementByWorkScheduleQuery,
  useSearchTaskManagementQuery,
  useLazySearchTaskManagementQuery,
  useDeleteTaskAttachmentMutation
} = TaskManagementService;
