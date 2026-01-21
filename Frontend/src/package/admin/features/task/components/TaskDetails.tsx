"use client";

import {
  ClockCircleOutlined,
  CommentOutlined,
  DeleteOutlined,
  DownloadOutlined,
  ExclamationCircleOutlined,
  EyeOutlined,
  FireOutlined,
  HighlightOutlined,
  StarOutlined
} from "@ant-design/icons";
import { Icon } from "@iconify/react";
import * as signalR from "@microsoft/signalr";
import {
  Button,
  Col,
  Divider,
  Form,
  Pagination,
  Popconfirm,
  Row,
  Space,
  Spin,
  TableColumnsType,
  Tabs,
  Tag,
  Timeline,
  Tooltip
} from "antd";
import TabPane from "antd/es/tabs/TabPane";
import { TableProps } from "antd/lib";
import dayjs from "dayjs";
import React, { useEffect, useState } from "react";
import { useTranslation } from "react-i18next";
import { useGetAppByIdQuery } from "~/API/services/App.service";
import { useLazyGetAppFieldByAppCodeQuery } from "~/API/services/AppField.service";
import { useGetListCategoryItemQuery } from "~/API/services/CategoryItem.service";
import {
  useDeleteCommentMutation,
  useGetListCommentByItemIdQuery,
  useInsertCommentMutation,
  useToggleLikeMutation,
  useUpdateCommentMutation
} from "~/API/services/Comment.service";
import {
  useDeleteTaskAttachmentMutation,
  useGetAllByTaskIdQuery,
  useGetHistoryTaskManagementQuery
} from "~/API/services/TaskManagement.service";
import { useGetListUserQuery, useGetUserQuery } from "~/API/services/UserApis.service";
import { globalVariable } from "~/globalVariable";
import { CommentItemDTO } from "~/models/CommentItemDTO";
import TaskManagement, { TaskAttachmentMapping } from "~/models/taskDTO";
import DragDropTable from "~/package/admin/components/DragAndDropTable/DragAndDropTable";
import { HandleError } from "~/package/admin/components/HandleError/HandleError";
import { getCookie, handlePreviewFile } from "~/units";
import CONSTANTS, { ACTION_ITEM, TASK_STATUS, TYPE_GET, WORKFLOW_STATUS } from "~/units/constants";
import WithErrorBoundaryCustom from "~/units/errorBounDary/WithErrorBoundaryCustom";
import { NewAndUpdateDataInApp } from "../../app";
import { handleDownloadDocumentFile } from "../../document/components/DownloadFile";
import CommentTaskComponent from "./CommentTaskComponent";
import { ProgressBar, getProgressColor } from "./ProgressBar";
import TaskRating from "./TaskRating";
interface TaskDetailsProps {
  task: TaskManagement;
  setTask: (task: TaskManagement) => void;
  refetch: () => void;
}

const _TaskDetails: React.FC<TaskDetailsProps> = (props) => {
  const { task, refetch, setTask } = props;
  const { t } = useTranslation();
  const [form] = Form.useForm();
  const [comments, setComments] = useState<CommentItemDTO[]>([]);
  const [currentPage, setCurrentPage] = useState(1);
  const [appId, setAppId] = useState<string | undefined>(undefined);
  const [idTableNew, setIdTableNew] = useState<string | undefined>(undefined);
  const [isOpenAddData, setIsOpenAddData] = useState<boolean>(false);
  const [mountAddData, setMountAddData] = useState(false);

  const jwt = getCookie("jwt");

  const { data: userCurrent, isLoading: LoadingUserCurrent } = useGetUserQuery({ fetch: false });

  const [insertCommentMutation, { isLoading: isLoadingInsertComment }] = useInsertCommentMutation();
  const [updateCommentMutation, { isLoading: isLoadingUpdateComment }] = useUpdateCommentMutation();
  const [deleteCommentMutation, { isLoading: isLoadingDeleteComment }] = useDeleteCommentMutation();
  const [toggleLikeMutation, { isLoading: isLoadingToggleLike }] = useToggleLikeMutation();
  const [deleteTaskAttachmentMutation, { isLoading: isLoadingDeleteTaskAttachment }] =
    useDeleteTaskAttachmentMutation();

  const [AppFieldByAppCode, { isLoading: LoadingAppFieldByAppCode, isFetching: FetchingAppFieldByAppCode }] =
    useLazyGetAppFieldByAppCodeQuery();

  const { data: TaskHistories, isLoading: LoadingTaskHistories } = useGetHistoryTaskManagementQuery(
    {
      id: task?.id,
      pageSize: 0,
      pageNumber: 0
    },
    {
      skip: !task?.id
    }
  );

  const { data: ListCategoryItems, isLoading: LoadingListCategoryItems } = useGetListCategoryItemQuery({
    categoryId: "d3041759-1018-45bd-b6ea-28e8e15d2452",
    pageNumber: 0,
    pageSize: 0
  });

  const {
    data: ListComment,
    isLoading: LoadingListComment,
    refetch: refetchListComment,
    isFetching: isFetchingListComment
  } = useGetListCommentByItemIdQuery(
    {
      itemId: task?.id
    },
    {
      skip: !task?.id
    }
  );

  const {
    data: AllByTaskId,
    isLoading: LoadingAllByTaskId,
    refetch: LoadingTaskLog
  } = useGetAllByTaskIdQuery(
    {
      taskId: task?.id,
      pageSize: 0,
      pageNumber: 0
    },
    {
      skip: !task?.id
    }
  );
  const { data: ListUser, isLoading: LoadingUser } = useGetListUserQuery({
    pageSize: 0,
    pageNumber: 0
  });

  const { data: AppById, isLoading: LoadingAppById } = useGetAppByIdQuery(
    {
      idApp: task?.appId as string
    },
    {
      skip: !task?.appId
    }
  );

  const addComment = async (content: string) => {
    try {
      const response = await insertCommentMutation({
        Comment: {
          itemId: task?.id as string,
          content,
          parentId: null
        }
      }).unwrap();

      if (response.success) {
        refetchListComment();
      }
    } catch (error: any) {
      await HandleError(error);
    }
  };

  const openDrawer = () => {
    setMountAddData(true);
    setIsOpenAddData(true);
  };

  const closeDrawer = () => {
    setIsOpenAddData(false);
  };

  const refetchAllData = async () => {
    if (task?.appCode) {
      await AppFieldByAppCode({ appCode: task?.appCode, typeGet: TYPE_GET.TYPE_GET_ALL });
      await refetch();
    }
  };

  const handleCommentAdded = (comment: CommentItemDTO) => {
    setComments((prev) => {
      const list = Array.isArray(prev) ? prev : [];
      const copied = list.map((item) => ({ ...item, replies: [...(item.replies || [])] }));
      const result = [...copied, { ...comment, replies: [] }];
      result.sort((a, b) => new Date(b.createdAt).getTime() - new Date(a.createdAt).getTime());
      return result;
    });
  };

  const replyComment = async (parentId: string, content: string) => {
    try {
      const response = await insertCommentMutation({
        Comment: {
          itemId: task?.id as string,
          content,
          parentId: parentId
        }
      }).unwrap();
      if (response.success) {
        refetchListComment();
      }
    } catch (error: any) {
      await HandleError(error);
    }
  };

  const handleReplyAdded = (reply: CommentItemDTO) => {
    setComments((prev) => {
      const list = Array.isArray(prev) ? prev : [];

      const addReplyRecursive = (items: CommentItemDTO[]): CommentItemDTO[] => {
        return items.map((item) => {
          if (item.id === reply.parentId) {
            const newReplies = [...(item.replies || []), reply];
            newReplies.sort((a, b) => new Date(b.createdAt).getTime() - new Date(a.createdAt).getTime());
            return {
              ...item,
              replies: newReplies
            };
          }
          return {
            ...item,
            replies: addReplyRecursive(item.replies || [])
          };
        });
      };

      const updated = addReplyRecursive(list);

      return updated;
    });
  };

  const editComment = async (id: string, content: string) => {
    try {
      const response = await updateCommentMutation({
        Comment: {
          content,
          id: id
        }
      }).unwrap();
      if (response.success) {
        refetchListComment();
      }
    } catch (error: any) {
      await HandleError(error);
    }
  };

  const handleCommentUpdated = (updatedComment: CommentItemDTO) => {
    setComments((prev = []) => {
      const updateRecursive = (list: CommentItemDTO[]): CommentItemDTO[] => {
        return list.map((item) => {
          if (item.id === updatedComment.id) {
            return {
              ...item,
              content: updatedComment.content
            };
          }

          return {
            ...item,
            replies: item.replies ? updateRecursive(item.replies) : []
          };
        });
      };

      return updateRecursive(prev);
    });
  };

  const deleteComment = async (id: string) => {
    try {
      const response = await deleteCommentMutation({
        id: id
      }).unwrap();
      if (response.success) {
        refetchListComment();
      }
    } catch (error: any) {
      await HandleError(error);
    }
  };

  const handleCommentDeleted = (deletedCommentId: string) => {
    setComments((prev) => prev.filter((x) => x.id !== deletedCommentId));
  };

  const likeComment = async (id: string) => {
    try {
      const response = await toggleLikeMutation({
        commentId: id
      }).unwrap();
      if (response.success) {
        refetchListComment();
      }
    } catch (error: any) {
      await HandleError(error);
    }
  };

  const handleCommentLiked = ({ commentId, likeCount }: { commentId: string; likeCount: number }) => {
    setComments((prev = []) => {
      const updateLikeRecursive = (list: CommentItemDTO[]): CommentItemDTO[] => {
        return list.map((item) => {
          if (item.id === commentId) {
            return {
              ...item,
              likes: likeCount
            };
          }

          return {
            ...item,
            replies: item.replies ? updateLikeRecursive(item.replies) : []
          };
        });
      };

      return updateLikeRecursive(prev);
    });
  };

  const handleDeleteTaskAttachment = async (id: string) => {
    try {
      const response = await deleteTaskAttachmentMutation({ id }).unwrap();
      if (response.success) {
        const newTask = { ...task };
        newTask.taskAttachmentMappings = newTask.taskAttachmentMappings?.filter(
          (x: TaskAttachmentMapping) => x.id !== id
        );
        setTask(newTask);
        refetch();
      }
    } catch (error: any) {
      await HandleError(error);
    }
  };

  const renderCriticalLevel = (level: number) => {
    switch (level) {
      case 1:
        return <Tag color="blue">Bình thường</Tag>;
      case 2:
        return (
          <Tag color="orange" icon={<ExclamationCircleOutlined />}>
            Quan trọng
          </Tag>
        );
      case 3:
        return (
          <Tag color="red" icon={<FireOutlined />}>
            Rất quan trọng
          </Tag>
        );
      case 4:
        return (
          <Tag color="default" icon={<ClockCircleOutlined />}>
            Không quan trọng
          </Tag>
        );
      case 5:
        return (
          <Tag color="purple" icon={<StarOutlined />}>
            Thiết yếu
          </Tag>
        );
      default:
        return "-";
    }
  };

  const paginatedHistory = AllByTaskId?.listPayload?.slice((currentPage - 1) * 5, currentPage * 5);
  const extendNote = TaskHistories?.listPayload?.find((x) => x.type === "EXTEND_TO_DATE")?.note;
  const approveNote = TaskHistories?.listPayload?.find((x) => x.type === "APPROVE_EXTEND_TO_DATE")?.note;

  const columns: TableColumnsType<any> = [
    {
      title: "Tên tệp",
      dataIndex: "fileName",
      key: "fileName",
      width: "25%",
      fixed: "left",
      align: "center",
      render: (fileName: string) => (
        <Tooltip title={fileName}>
          <span>{fileName ? (fileName.length > 50 ? fileName.slice(0, 50) + "..." : fileName) : ""}</span>
        </Tooltip>
      )
    },
    {
      title: <Tooltip title="Mô tả">Mô tả</Tooltip>,
      dataIndex: "description",
      key: "description",
      width: "15%",
      align: "center",
      render: (description: string) => (
        <Tooltip title={description}>
          <span>{description ? (description.length > 50 ? description.slice(0, 50) + "..." : description) : ""}</span>
        </Tooltip>
      )
    },
    {
      title: <Tooltip title="Đuôi mở rộng">Đuôi mở rộng</Tooltip>,
      dataIndex: "extension",
      key: "extension",
      width: "10%",
      align: "center",
      render: (extension: string) => (
        <Tooltip title={extension}>
          <span>{extension ? (extension.length > 50 ? extension.slice(0, 50) + "..." : extension) : ""}</span>
        </Tooltip>
      )
    },
    {
      title: <Tooltip title="Kích thước">Kích thước</Tooltip>,
      dataIndex: "size",
      key: "size",
      width: "15%",
      align: "center",
      render: (fileSize: number) => (
        <Tooltip title={`${fileSize} KB`}>
          <span>{fileSize} KB</span>
        </Tooltip>
      )
    },
    {
      title: <Tooltip title="Hành động">Hành động</Tooltip>,
      dataIndex: "Action",
      key: "Action",
      fixed: "right",
      width: "25%",
      align: "center",
      render: (_, record) => (
        <Space size="middle">
          <Button
            type="default"
            size="small"
            onClick={async (e) => {
              e.preventDefault();
              await handlePreviewFile(record);
            }}
            icon={<EyeOutlined />}
          >
            Xem trước
          </Button>
          <Button
            icon={<DownloadOutlined />}
            type="primary"
            size="small"
            onClick={() => handleDownloadDocumentFile(record.attachmentFileId, record.fileName ?? "")}
          >
            Tải xuống
          </Button>
          <Popconfirm
            title="Bạn có chắc chắn muốn xóa tệp này không?"
            onConfirm={() => handleDeleteTaskAttachment(record.id)}
          >
            <Button
              icon={<DeleteOutlined />}
              danger
              type="default"
              size="small"
              loading={isLoadingDeleteTaskAttachment}
            >
              Xóa
            </Button>
          </Popconfirm>
        </Space>
      )
    }
  ];

  const propsTable: TableProps<any> = {
    scroll: {
      x: 1000,
      y: 600
    },
    virtual: true,
    bordered: true,
    rowKey: (record) => record.id,
    columns: columns.map((item) => ({
      ellipsis: true,
      width: 150,
      align: "left",
      ...item
    })),
    loading: LoadingAllByTaskId || LoadingAppFieldByAppCode || FetchingAppFieldByAppCode,
    dataSource: task?.taskAttachmentMappings,
    size: "middle"
  };

  useEffect(() => {
    if (TaskHistories) {
      refetch();
    }
    if (AllByTaskId) {
      LoadingTaskLog();
    }
  }, [TaskHistories, AllByTaskId]);

  useEffect(() => {
    if (ListComment) {
      setComments(ListComment?.listPayload ?? []);
    }
  }, [ListComment]);

  useEffect(() => {
    if (task?.id) {
      const connection = new signalR.HubConnectionBuilder()
        .withUrl(`${globalVariable.urlServerApi}/hubs/comment`, {
          accessTokenFactory: () => jwt,
          transport: signalR.HttpTransportType.WebSockets
        })
        .withAutomaticReconnect()
        .build();

      connection
        .start()
        .then(() => {
          connection.invoke("JoinWork", task?.id);
        })
        .catch((err) => {
          connection.stop();
        });

      connection.on("CommentAdded", ({ workId, comment }: { workId: string; comment: CommentItemDTO }) => {
        if (workId === task?.id) {
          handleCommentAdded(comment);
        }
      });

      connection.on("ReplyAdded", ({ workId, reply }: { workId: string; reply: CommentItemDTO }) => {
        if (workId === task?.id) {
          handleReplyAdded(reply);
        }
      });

      connection.on(
        "CommentLiked",
        ({ workId, commentId, likeCount }: { workId: string; commentId: string; likeCount: number }) => {
          if (workId === task?.id) {
            handleCommentLiked({ commentId, likeCount });
          }
        }
      );

      connection.on("CommentUpdated", ({ workId, comment }: { workId: string; comment: CommentItemDTO }) => {
        if (workId === task?.id) {
          handleCommentUpdated(comment);
        }
      });
      connection.on("CommentDeleted", ({ workId, commentId }: { workId: string; commentId: string }) => {
        if (workId === task?.id) {
          handleCommentDeleted(commentId);
        }
      });

      return () => {
        connection.invoke("LeaveWork", task?.id);
        connection.stop();
      };
    }
  }, [task?.id]);

  return (
    <Spin
      spinning={
        LoadingListCategoryItems ||
        LoadingTaskHistories ||
        LoadingAppById ||
        LoadingAppFieldByAppCode ||
        LoadingAllByTaskId ||
        LoadingUser ||
        LoadingUserCurrent ||
        LoadingAppFieldByAppCode ||
        FetchingAppFieldByAppCode
      }
    >
      {mountAddData && (
        <NewAndUpdateDataInApp
          appId={appId}
          idTableNew={idTableNew}
          setVisible={closeDrawer}
          visible={isOpenAddData}
          refetchAppFieldByAppCode={refetchAllData}
          action={task?.statusActionApp === WORKFLOW_STATUS.DRAFT ? ACTION_ITEM.UPDATE : ACTION_ITEM.SEEN_DETAIL}
          onAfterClose={() => setMountAddData(false)}
        />
      )}
      <Form form={form} initialValues={task}>
        <Row gutter={[16, 16]} style={{ marginBottom: 16 }}>
          <Col span={24}>
            <ProgressBar
              progress={task?.percentCompleted}
              progressText={
                t(task?.status) + " - " + (task?.percentCompleted ? task?.percentCompleted.toString() + "%" : "0" + "%")
              }
              color={getProgressColor(task?.fromDate, task?.toDate, task?.status, "C")}
              borderColor={getProgressColor(task?.fromDate, task?.toDate, task?.status, "B")}
            />
          </Col>
        </Row>
        <Row gutter={[16, 0]}>
          <Col span={12}>
            <Form.Item label={t("Task.task_name")} style={{ marginBottom: 0 }}>
              <b>{task?.name}</b>
            </Form.Item>
          </Col>

          <Col span={12}>
            <Form.Item label={"Số tham chiếu"} style={{ marginBottom: 0 }}>
              <b>{task?.referenceNumber || "-"}</b>
            </Form.Item>
          </Col>

          <Col span={12}>
            <Form.Item label={"Người tạo"} style={{ marginBottom: 0 }}>
              <b>{task?.createdByFullName || "-"}</b>
            </Form.Item>
          </Col>

          <Col span={12}>
            <Form.Item label={"Ngày tạo công việc"} style={{ marginBottom: 0 }}>
              <b>{dayjs(task?.created).format(CONSTANTS.DATE_FORMAT)}</b>
            </Form.Item>
          </Col>

          <Col span={12}>
            <Form.Item label={"Người thực hiện chính"} style={{ marginBottom: 0 }}>
              <b>{ListUser?.listPayload?.find((x) => x.id === task?.mainAssigneeId)?.fullName || "-"}</b>
            </Form.Item>
          </Col>

          <Col span={12}>
            <Form.Item label={"Trạng thái"} style={{ marginBottom: 0 }}>
              <b> {t(`Task.${task.status}`)}</b>
            </Form.Item>
          </Col>

          <Col span={12}>
            <Form.Item label={t("Task.execution_time")} style={{ marginBottom: 0 }}>
              <b>
                {dayjs(task?.fromDate).format(CONSTANTS.DATE_FORMAT)} →{" "}
                {dayjs(task?.toDate).format(CONSTANTS.DATE_FORMAT)}
              </b>
            </Form.Item>
          </Col>
          <Col span={12}>
            <Form.Item label={"Số giờ"} style={{ marginBottom: 0 }}>
              <b>
                {task?.hour && task?.hour !== 0
                  ? task.hour
                  : (() => {
                      if (!task?.fromDate || !task?.toDate) return 0;

                      const start = new Date(task.fromDate);
                      const end = new Date(task.toDate);

                      const diffDays = Math.floor((end.getTime() - start.getTime()) / (1000 * 60 * 60 * 24)) + 1;

                      return diffDays * 8;
                    })()}
              </b>
            </Form.Item>
          </Col>
          <Col span={12}>
            <Form.Item label={"Phân loại"} style={{ marginBottom: 0 }}>
              <b>
                {ListCategoryItems?.listPayload?.find((x) => x.id === task?.classifyId)?.name || (
                  <i style={{ color: "#999" }}>(Không có)</i>
                )}
              </b>
            </Form.Item>
          </Col>
          <Col span={12}>
            <Form.Item label={"Mức độ quan trọng"} style={{ marginBottom: 0 }}>
              <b>{renderCriticalLevel(task.criticalLevel)}</b>
            </Form.Item>
          </Col>
          <Col span={24}>
            <Form.Item label={"Nội dung công việc"} style={{ marginBottom: 0 }}>
              <b>{task?.content ? task.content : "-"}</b>
            </Form.Item>
          </Col>
          {task?.appId && (
            <Col span={24}>
              <Form.Item label={"Tạo công việc dữ liệu từ ứng dụng: "} style={{ marginBottom: 0 }}>
                <b>{AppById?.payload.appName}</b>
              </Form.Item>
              {task.itemId && (
                <Form.Item label={"Công việc được sinh ra từ phiếu: "} style={{ marginBottom: 0 }}>
                  <Button
                    style={{ padding: 0 }}
                    type="link"
                    size="small"
                    onClick={() => {
                      if (task.itemId) {
                        setAppId(task.appId ?? "");
                        setIdTableNew(task.itemId ?? "");
                        openDrawer();
                      }
                    }}
                  >
                    {task.referenceCode}
                  </Button>
                </Form.Item>
              )}
            </Col>
          )}

          {task?.documentsInternalText?.referenceNumber && (
            <Col span={12}>
              <Form.Item label={"Tạo ra từ văn bản nội bộ: "} style={{ marginBottom: 0 }}>
                <b>{task?.documentsInternalText?.referenceNumber}</b>
              </Form.Item>
            </Col>
          )}

          <Col span={24}>
            <Form.Item label="Người hỗ trợ" style={{ marginBottom: 0 }}>
              {task?.taskDepartmentMappings?.filter((u: any) => u.userId !== task.mainAssigneeId).length > 0 ? (
                <b>
                  {task.taskDepartmentMappings
                    .filter((u: any) => u.userId !== task.mainAssigneeId)
                    .map((u: any, idx: number, arr: any[]) => {
                      const user = ListUser?.listPayload?.find((x) => x.id === u.userId);
                      const isLast = idx === arr.length - 1;
                      return (
                        <span key={u.userId || idx}>
                          {user?.fullName}
                          {!isLast && ", "}
                        </span>
                      );
                    })}
                </b>
              ) : (
                <b>
                  <i style={{ color: "#999" }}>(Không có)</i>
                </b>
              )}
            </Form.Item>
          </Col>

          {task.status === TASK_STATUS.COMPLETED && (
            <Col span={24}>
              <Form.Item label={"Đánh giá thang điểm công việc"} name={"scale"}>
                <TaskRating taskId={task.id as string} initialRating={task?.scale} />
              </Form.Item>
            </Col>
          )}
        </Row>

        <Row gutter={[16, 16]} style={{ marginTop: 16 }}>
          <Col span={24}>
            <Tabs type="card">
              <TabPane
                tab={
                  <div className="flex items-center space-x-2">
                    <span style={{ paddingRight: 5 }}>
                      {t("Task.tab_task_child")} ({task?.children?.length ?? 0})
                    </span>
                    <Icon icon="solar:suitcase-linear" />
                  </div>
                }
                key="tab_task_child"
              >
                <div className="timeline_container">
                  <Timeline mode="left">
                    {task?.children?.map((child, index) => (
                      <Timeline.Item key={index} label={dayjs(child.fromDate).format(CONSTANTS.DATE_FORMAT)}>
                        <div style={{ textAlign: "left" }}>
                          {index + 1}. <b>{child.name}</b> <br />
                          {t("Task.assign_by")}: <b>{child.createdByFullName}</b> <br />
                          {t("Task.approve_by")}: <b>{child.modifiedByFullName}</b>
                        </div>
                        <div style={{ marginTop: 10, width: "100%", maxWidth: "500px" }}>
                          <ProgressBar
                            progress={child?.percentCompleted}
                            progressText={
                              t(child?.status) +
                              " - " +
                              (child?.percentCompleted ? child?.percentCompleted.toString() + "%" : "0%")
                            }
                            color={getProgressColor(child?.fromDate, child?.toDate, child?.status, "C")}
                            borderColor={getProgressColor(child?.fromDate, child?.toDate, child?.status, "B")}
                          />
                        </div>
                      </Timeline.Item>
                    ))}
                  </Timeline>
                </div>
              </TabPane>
              <TabPane
                tab={
                  <div className="flex items-center space-x-2">
                    <span style={{ paddingRight: 5 }}>
                      {t("Task.tab_history")} ({TaskHistories?.listPayload?.length})
                    </span>{" "}
                    <Icon icon="lucide:history" />
                  </div>
                }
                key="tab_history"
              >
                <div className="timeline_container">
                  <Timeline
                    mode="left"
                    items={TaskHistories?.listPayload?.map((task) => ({
                      label: `${dayjs(task.created).format(CONSTANTS.DATE_FORMAT)} `,
                      children: (
                        <div>
                          <div>
                            {task.type == "ASSIGN_TASK" ? t("Task.assign_by") : t("Task.approve_by")}:{" "}
                            <b>{task.createdByFullName}</b> <br />
                            {t("Task.percentCompleted")}: <b>{task.percentCompleted ?? 0}%</b> <br />
                            {t("Task.status")}: <b>{t("Task." + task.status)}</b>
                            <br />
                            {t("Task.task_action")}:{" "}
                            <b>
                              {t("Task." + task.type.toLowerCase())}
                              {(task.type === "APPROVE_EXTEND_TO_DATE" ||
                                task.type === "REJECT_EXTEND_TO_DATE" ||
                                task.type === "EXTEND_TO_DATE") &&
                              task.extendToDate
                                ? ` ${dayjs(task.extendToDate).format("DD/MM/YYYY")}`
                                : ""}
                            </b>{" "}
                            <br />
                            {task.type === "REJECT_EXTEND_TO_DATE" || task.type === "EXTEND_TO_DATE" ? (
                              <p>
                                {t("Task.task_action_content")}: <b>{extendNote}</b>
                              </p>
                            ) : task.type === "APPROVE_EXTEND_TO_DATE" ? (
                              <p>
                                {t("Task.task_action_content")}: <b>{approveNote}</b>
                              </p>
                            ) : (
                              <p>
                                {t("Task.description")}: <b>{task.note ? task.note : "-"}</b>
                              </p>
                            )}
                          </div>
                        </div>
                      )
                    }))}
                  />
                </div>
              </TabPane>
              <TabPane
                tab={
                  <div className="flex items-center space-x-2">
                    <span style={{ paddingRight: 5 }}>
                      {t("Task.tab_document")} ({task?.taskAttachmentMappings?.length})
                    </span>
                    <Icon icon="mingcute:send-fill" />
                  </div>
                }
                key="tab_document"
              >
                <DragDropTable {...propsTable} />
              </TabPane>
              <TabPane
                tab={
                  <div className="flex items-center space-x-2">
                    <span>Nhật ký hoạt động ({AllByTaskId?.listPayload?.length}) </span>
                    <HighlightOutlined />
                  </div>
                }
                key="tab_log"
              >
                <div style={{ padding: 8 }}>
                  {AllByTaskId?.listPayload?.length ? (
                    <>
                      {paginatedHistory?.map((history: any, index: number) => {
                        const user = ListUser?.listPayload?.find((u) => u.id === history?.createBy);
                        const initials =
                          user?.fullName
                            ?.split(" ")
                            .slice(-2)
                            .map((n: string) => n[0])
                            .join("")
                            .toUpperCase() || "U";

                        return (
                          <div
                            key={index}
                            style={{
                              display: "flex",
                              alignItems: "flex-start",
                              gap: 8,
                              marginBottom: 12
                            }}
                          >
                            <div
                              style={{
                                width: 40,
                                height: 40,
                                borderRadius: "50%",
                                backgroundColor: "#F56A00",
                                color: "#fff",
                                fontWeight: "bold",
                                display: "flex",
                                alignItems: "center",
                                justifyContent: "center",
                                flexShrink: 0
                              }}
                            >
                              {initials}
                            </div>

                            <div style={{ flex: 1 }}>
                              <div style={{ fontWeight: 600, color: "#333" }}>
                                {ListUser?.listPayload?.find((u) => u.id === history?.createBy)?.fullName ||
                                  "Không xác định"}
                              </div>
                              <div style={{ fontSize: 12, color: "#999" }}>
                                {history?.createDate
                                  ? new Date(history.createDate).toLocaleTimeString("vi-VN", {
                                      hour: "2-digit",
                                      minute: "2-digit"
                                    }) +
                                    " " +
                                    new Date(history.createDate).toLocaleDateString("vi-VN")
                                  : ""}
                              </div>
                              <div
                                style={{
                                  background: "#f5f5f5",
                                  borderRadius: 6,
                                  marginTop: 6,
                                  whiteSpace: "pre-line"
                                }}
                                dangerouslySetInnerHTML={{ __html: history.action }}
                              />
                            </div>
                          </div>
                        );
                      })}

                      <Pagination
                        current={currentPage}
                        pageSize={5}
                        total={AllByTaskId?.listPayload?.length}
                        onChange={(page: any) => setCurrentPage(page)}
                        style={{ textAlign: "center", marginTop: 16 }}
                      />
                    </>
                  ) : (
                    <div style={{ color: "#999", fontStyle: "italic" }}>Chưa có hoạt động nào</div>
                  )}
                </div>
              </TabPane>
              <TabPane
                tab={
                  <div className="flex items-center space-x-2">
                    <span>Thảo luận ({comments?.length}) </span>
                    <CommentOutlined />
                  </div>
                }
                key="tab_discussion"
              >
                <CommentTaskComponent
                  comments={comments}
                  onAdd={addComment}
                  onReply={replyComment}
                  onEdit={editComment}
                  onDelete={deleteComment}
                  onLike={likeComment}
                  loading={
                    isLoadingInsertComment ||
                    isLoadingUpdateComment ||
                    isLoadingDeleteComment ||
                    isLoadingToggleLike ||
                    LoadingListComment ||
                    isFetchingListComment ||
                    LoadingUser
                  }
                  currentUserId={userCurrent?.payload.data?.id || ""}
                />
              </TabPane>
            </Tabs>
          </Col>
        </Row>

        <Divider />
      </Form>
    </Spin>
  );
};

export const TaskDetails = WithErrorBoundaryCustom(_TaskDetails);
