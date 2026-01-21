import { useGetListCategoryItemQuery } from "@API/services/CategoryItem.service";
import {
  useGetAllAttachmentFilesByIdDocumentQuery,
  useGetListAllDocumentQuery,
  useGetListDiscussionByIdDocumentQuery,
  useGetListReceivingDepartmentDocumentQuery,
  useInsertDiscussionMutation,
  useInsertDocumentForwardingMutation,
  useInsertLinkDocumentMutation
} from "@API/services/Document.service";
import { useGetListDocumentTypeQuery } from "@API/services/DocumentType.service";
import { useGetAllListDocumentInternalTextQuery } from "@API/services/DocumentsInternalText.service";
import { useGetListHistoryByDocumentIdQuery } from "@API/services/DocumentsOutgoingText.service";
import { useGetListProfileQuery } from "@API/services/Profile.service";
import { useGetListByIdDocumentInternalQuery } from "@API/services/TaskManagement.service";
import { useGetListUnitQuery } from "@API/services/UnitApis.service";
import { useGetListUserQuery, useGetUserQuery } from "@API/services/UserApis.service";
import {
  ArrowRightOutlined,
  CheckCircleOutlined,
  CheckOutlined,
  CloseOutlined,
  DownloadOutlined,
  EditOutlined,
  EnvironmentOutlined,
  EyeOutlined,
  PlusOutlined,
  ReloadOutlined,
  SaveOutlined,
  SendOutlined,
  UserAddOutlined
} from "@ant-design/icons";
import { Icon } from "@iconify/react";
import {
  Button,
  Card,
  Col,
  Divider,
  Form,
  Input,
  Pagination,
  Row,
  Select,
  Space,
  Spin,
  Table,
  TableColumnsType,
  TableProps,
  Tabs,
  Tag,
  TreeSelect,
  Typography
} from "antd";
import dayjs from "dayjs";
import React, { useCallback, useEffect, useState } from "react";
import { useTranslation } from "react-i18next";
import { useGetAppByAppIdQuery, useGetAppByIdQuery } from "~/API/services/App.service";
import { useGetListConfidentialLevelQuery } from "~/API/services/ConfidentialLevel.service";
import { useGetListUrgencyLevelQuery } from "~/API/services/UrgencyLevel.service";
import { useGetWorkflowDocumentInstancesByItemIdQuery } from "~/API/services/WorkFlowDocumentApis.service";
import { AttachmentFileDTO } from "~/models/AttachmentFileDTO";
import { DiscussionDTO } from "~/models/discussionDTO";
import { DocumentDTO } from "~/models/documentDTO";
import { DocumentsInternalTextDTO } from "~/models/documentsInternalTextDTO";
import { LinkDocumentDTO } from "~/models/linkDocumentDTO";
import TaskManagement from "~/models/taskDTO";
import { UnitDTO } from "~/models/unitDto";
import { UserDTO } from "~/models/userDto";
import { HandleError, ModalContent } from "~/package/admin/components";
import { DrawerContent } from "~/package/admin/components/DrawerContent/DrawerContent";
import { HandleActionWorkFlowDocument } from "~/package/admin/components/WorkFlowOverallDocument/HandleActionWorkFlowDocument";
import { HandleActionWorkFlowNewDocument } from "~/package/admin/components/WorkFlowOverallDocument/HandleActionWorkFlowNewDocument";
import { handlePreviewFile } from "~/units";
import { ACTION_ITEM, ACTION_WORKFLOW, TYPE_ACTION_TASK, WORKFLOW_STATUS } from "~/units/constants";
import { uuidv4 } from "~/units/helpers";
import { getProgressColor, getStatusColor, ProgressBar, TaskUserMappingsShow } from "../../task";
import { NewAndUpdateTask } from "../../task/components/NewAndUpdateTask";
import { arrayToTree } from "../../unit";
import { renderTree } from "../../unit/components/renderTree";
import { handleDownloadDocumentFile } from "./DownloadFile";
import { LinkDocument } from "./LinkDocument";
const { Title, Text, Link } = Typography;

interface IProps {
  id?: string;
  setVisible: (v: boolean) => void;
  document?: any;
  refetch: () => void;
  visible: boolean;
  action?: number | null;
}

export function DocumentDetailInternal(props: IProps) {
  const { document, id, setVisible, action, refetch } = props;
  const { t } = useTranslation();

  const [form] = Form.useForm();
  const [formComment] = Form.useForm();
  const [formLink] = Form.useForm();

  const departmentId = Form.useWatch("departmentId", formComment);
  const [comments, setComments] = useState<DiscussionDTO[]>([]);
  const [listUnitTree, setListUnitTree] = useState<UnitDTO[]>([]);
  const [filteredUsers, setFilteredUsers] = useState<UserDTO[]>([]);
  const [linkDocument, setLinkDocument] = useState(false);
  const [openWorkModal, setOpenWorkModal] = useState(false);
  const [openForwardModal, setOpenForwardModal] = useState(false);
  const [openLinkModal, setOpenLinkModal] = useState(false);
  const [selectedRowKeys, setSelectedRowKeys] = useState<React.Key[]>([]);
  const [openIndex, setOpenIndex] = useState<number | null>(null);
  const [currentPage, setCurrentPage] = useState(1);
  const message = Form.useWatch("message", form);
  const [formAction, setFormAction] = useState<string | null>(null);
  const [isOpenWorkFlow, setIsOpenWorkFlow] = useState<boolean>(false);
  const [workflowStatus, setWorkflowStatus] = useState<number | null>(null);
  const [isOpenWorkFlowProcess, setIsOpenWorkFlowProcess] = useState<boolean>(false);

  const { data: UserCurrent, isLoading: LoadingGetUserCurrent } = useGetUserQuery({ fetch: true });
  const currentUser = UserCurrent?.payload.data;

  const { data: ListProfile } = useGetListProfileQuery({ pageSize: 0, pageNumber: 0 });

  const {
    data: WorkflowDocumentInstances,
    isLoading: LoadingWorkflowDocumentInstances,
    refetch: refetchWorkflowDocumentInstances
  } = useGetWorkflowDocumentInstancesByItemIdQuery(
    { itemId: id! },
    {
      skip: !id || !id
    }
  );

  const { data: ListHistoryByDocumentId, isLoading: LoadingListHistoryByDocumentId } =
    useGetListHistoryByDocumentIdQuery({
      pageSize: 0,
      pageNumber: 0,
      documentId: id!
    });
  const {
    data: ListTask,
    isLoading: LoadingListTask,
    refetch: refetchListTask
  } = useGetListByIdDocumentInternalQuery(
    {
      pageNumber: 0,
      pageSize: 0,
      idDocumentInternal: id!
    },
    {
      skip: !id
    }
  );

  const { data: ListUser } = useGetListUserQuery({ pageSize: 0, pageNumber: 0 });
  const { data: ListUnit, isLoading: LoadingListUnit } = useGetListUnitQuery({ pageSize: 0, pageNumber: 0 });
  const { data: ListCategoryTextbook } = useGetListCategoryItemQuery({
    categoryId: "AB9E9B0F-2ED1-4B2D-87B1-9C1FD532F597"!
  });
  const { data: ListCategoryItem } = useGetListDocumentTypeQuery({
    pageNumber: 0,
    pageSize: 0
  });
  const { data: ListCategoryDensity } = useGetListConfidentialLevelQuery({
    pageSize: 0,
    pageNumber: 0
  });
  const { data: ListCategoryUrgency } = useGetListUrgencyLevelQuery({
    pageSize: 0,
    pageNumber: 0
  });
  const { data: ListGetAllAttachmentFilesByIdDocument, isLoading: LoadingGetAllAttachmentFilesByIdDocument } =
    useGetAllAttachmentFilesByIdDocumentQuery({
      pageNumber: 0,
      pageSize: 0,
      idDocument: id!
    });

  const { data: ListDiscussionByIdDocument, isLoading: LoadingListDiscussionByIdDocument } =
    useGetListDiscussionByIdDocumentQuery({
      pageNumber: 0,
      pageSize: 0,
      idDocument: id!
    });

  const { data: ListReceivingDepartmentDocument } = useGetListReceivingDepartmentDocumentQuery({
    pageNumber: 0,
    pageSize: 0,
    idDocument: id!
  });

  const { data: ListAllDocumentInternalText, isLoading: LoadingListAllDocumentInternalText } =
    useGetAllListDocumentInternalTextQuery({
      pageNumber: 0,
      pageSize: 0
    });

  const { data: ListDocument, isLoading: LoadingListDocument } = useGetListAllDocumentQuery({
    pageNumber: 0,
    pageSize: 0
  });
  const { data: AppById } = useGetAppByIdQuery(
    {
      idApp: document?.appId as string
    },
    {
      skip: !document?.appId
    }
  );
  const { data: AppFieldByAppCode, isLoading: LoadingAppFieldByAppCode } = useGetAppByAppIdQuery(
    {
      appId: document?.appId,
      idTableNew: document?.itemId
    },
    {
      skip: !document?.appId || !document?.itemId
    }
  );

  const [insertDiscussion, { isLoading: LoadingInsertDiscussion }] = useInsertDiscussionMutation();
  const [insertLinkDocument, { isLoading: LoadingInsertLinkDocument }] = useInsertLinkDocumentMutation();
  const [insertDocumentForwarding, { isLoading: LoadingInsertDocumentForwarding }] =
    useInsertDocumentForwardingMutation();

  const onSelectChange = (newSelectedRowKeys: React.Key[]) => {
    setSelectedRowKeys(newSelectedRowKeys);
  };
  const rowSelection = {
    selectedRowKeys,
    onChange: onSelectChange
  };
  const selectedUnits = ListReceivingDepartmentDocument?.listPayload?.map((x: any) => x.departmentId) || [];
  const renderButtons = useCallback(() => {
    const isDraft = workflowStatus === WORKFLOW_STATUS.DRAFT;
    const isRequestEdit = workflowStatus === WORKFLOW_STATUS.REQUEST_TO_CHANGE;
    const isInWorkflow = !isDraft;
    const isEditableUser = WorkflowDocumentInstances?.payload?.userId === UserCurrent?.payload?.data?.id;

    switch (action) {
      // Thêm mới
      case ACTION_ITEM.ADD_NEW:
        return (
          <>
            <Button
              icon={<SaveOutlined />}
              onClick={() => {
                setFormAction(ACTION_WORKFLOW.SAVE_DRAFT);

                // form.submit();
              }}
            >
              Lưu nháp
            </Button>

            <Button
              icon={<SendOutlined />}
              type="primary"
              onClick={() => {
                setFormAction(ACTION_WORKFLOW.SUBMIT);

                setIsOpenWorkFlow(true);
              }}
            >
              Gửi duyệt
            </Button>
          </>
        );

      // Xem chi tiết
      case ACTION_ITEM.SEEN_DETAIL:
        if (
          isDraft &&
          document?.createdById == UserCurrent?.payload?.data?.id &&
          document?.idWorkflowTemplate !== null
        ) {
          return (
            <Button
              icon={<SendOutlined />}
              type="primary"
              onClick={() => {
                setFormAction(ACTION_WORKFLOW.SUBMIT_DRAFT);

                setIsOpenWorkFlow(true);
                // form.submit();
              }}
            >
              Gửi duyệt
            </Button>
          );
        }

        if (isInWorkflow) {
          if (isRequestEdit && isEditableUser) {
            return (
              <Button
                type="primary"
                icon={<SendOutlined />}
                onClick={() => {
                  setFormAction(ACTION_WORKFLOW.RESUBMIT);

                  setIsOpenWorkFlow(true);
                  // form.submit();
                }}
              >
                Gửi duyệt lại
              </Button>
            );
          }

          if (isEditableUser) {
            return (
              <Space>
                <Button
                  danger
                  icon={<CloseOutlined />}
                  onClick={() => {
                    setFormAction(ACTION_WORKFLOW.REJECT);
                    setIsOpenWorkFlowProcess(true);
                    // form.submit();
                  }}
                >
                  Từ chối
                </Button>

                <Button
                  icon={<EditOutlined />}
                  onClick={() => {
                    setFormAction(ACTION_WORKFLOW.REQUEST_EDIT);
                    setIsOpenWorkFlowProcess(true);
                    // form.submit();
                  }}
                >
                  Yêu cầu chỉnh sửa
                </Button>

                <Button
                  icon={<UserAddOutlined />}
                  onClick={() => {
                    setFormAction(ACTION_WORKFLOW.DELEGATE);
                    setIsOpenWorkFlowProcess(true);
                    // form.submit();
                  }}
                >
                  Ủy quyền
                </Button>

                <Button
                  icon={<CheckOutlined />}
                  type="primary"
                  onClick={() => {
                    setFormAction(ACTION_WORKFLOW.APPROVE);
                    setIsOpenWorkFlowProcess(true);
                    // form.submit();
                  }}
                >
                  Đồng ý
                </Button>
              </Space>
            );
          }
        }
        break;

      // Chỉnh sửa
      case ACTION_ITEM.UPDATE:
        if (isDraft) {
          return (
            <>
              <Button
                icon={<SaveOutlined />}
                onClick={() => {
                  setFormAction(ACTION_WORKFLOW.UPDATE_DRAFT);

                  // form.submit();
                }}
              >
                Lưu thay đổi
              </Button>

              <Button
                type="primary"
                icon={<SendOutlined />}
                onClick={() => {
                  setFormAction(ACTION_WORKFLOW.UPDATE_SUBMIT);
                  setIsOpenWorkFlow(true);
                  // form.submit();
                }}
              >
                Gửi duyệt
              </Button>
            </>
          );
        }

        if (isRequestEdit && isEditableUser) {
          return (
            <Button
              type="primary"
              icon={<SendOutlined />}
              onClick={() => {
                setFormAction(ACTION_WORKFLOW.RESUBMIT);

                // form.submit();
              }}
            >
              Gửi duyệt lại
            </Button>
          );
        }
        break;

      default:
        return null;
    }
  }, [document, UserCurrent?.payload?.data?.id, action, workflowStatus]);

  const unitNames =
    selectedUnits
      .map((id: string) => {
        const unit = ListUnit?.listPayload?.find((u: any) => u.id === id);
        return unit?.unitName;
      })
      .filter(Boolean) || [];

  useEffect(() => {
    if (ListUnit?.listPayload) {
      setListUnitTree(arrayToTree(ListUnit.listPayload));
    }
  }, [ListUnit]);

  useEffect(() => {
    if (departmentId) {
      const users = ListUser?.listPayload?.filter((u: UserDTO) => u.unitId === departmentId);
      setFilteredUsers(users || []);
      form.setFieldsValue({ userId: undefined });
    } else {
      setFilteredUsers([]);
      form.setFieldsValue({ userId: undefined });
    }
  }, [departmentId, ListUser, form]);

  const columns: TableColumnsType<AttachmentFileDTO> = [
    { title: "Tên tệp", dataIndex: "fileName", key: "fileName" },
    { title: "Đã tạo", dataIndex: "created", key: "created", render: (text) => dayjs(text).format("DD-MM-YYYY") },
    {
      title: "Chi tiết",
      key: "action",
      render: (_: any, record) => (
        <Space>
          <Button
            type="primary"
            size="small"
            onClick={async (e) => {
              e.preventDefault();
              await handleDownloadDocumentFile(record.id, record.fileName ?? "");
            }}
            style={{ backgroundColor: "#1890ff", borderColor: "#1890ff", height: "30px" }}
            icon={<DownloadOutlined />}
          >
            Tải xuống
          </Button>
          <Button
            type="primary"
            size="small"
            onClick={async (e) => {
              e.preventDefault();
              await handlePreviewFile(record);
            }}
            icon={<EyeOutlined />}
            style={{ backgroundColor: "#13c2c2", borderColor: "#13c2c2", height: "30px" }}
          >
            Xem trước
          </Button>
        </Space>
      )
    }
  ];

  const propsTable: TableProps<AttachmentFileDTO> = {
    scroll: {
      x: "max-content"
    },
    bordered: true,
    rowKey: (record: any) => record.id,
    columns: columns.map((item) => ({
      ellipsis: true,
      width: 150,
      ...item
    })),
    rowSelection: {
      ...rowSelection,
      checkStrictly: true
    },
    loading: LoadingGetAllAttachmentFilesByIdDocument,
    dataSource: ListGetAllAttachmentFilesByIdDocument?.listPayload,
    size: "middle",
    pagination: {
      total: ListGetAllAttachmentFilesByIdDocument?.totalElement,
      pageSize: 10,
      showSizeChanger: false,
      showTotal: (total: any, range: any) => `${range[0]}-${range[1]} of ${total} items`
    }
  };

  const renderCellTask = React.useCallback(
    (task: TaskManagement, columnKey: React.Key) => {
      const cellValue = task[columnKey as keyof TaskManagement];

      switch (columnKey) {
        case "name":
          return (
            <Button
              style={{
                marginLeft: 15
              }}
              type="link"
              className="flex cursor-pointer items-center"
            >
              {task.parentTaskId == null ? (
                <Icon
                  icon="solar:suitcase-linear"
                  height={20}
                  width={20}
                  color={getProgressColor(task.modified, task.toDate, task.status, "I")}
                  className="text-gray-500"
                />
              ) : task.type === 1 ? (
                <Icon
                  icon="solar:checklist-minimalistic-outline"
                  height={20}
                  width={20}
                  color={getProgressColor(task.modified, task.toDate, task.status, "I")}
                  className="text-gray-500"
                />
              ) : (
                <Icon
                  icon="solar:clipboard-text-linear"
                  height={20}
                  width={20}
                  color={getProgressColor(task.modified, task.toDate, task.status, "I")}
                  className="text-gray-500"
                />
              )}
              <span className="ml-2">{task.name}</span>
            </Button>
          );
        case "status":
          return (
            <Button type="link" className="cursor-pointer">
              <Tag
                color={getStatusColor(task.modified, task.toDate, task.status)}
                key={task.status}
                style={{
                  textTransform: "uppercase",
                  fontWeight: "bold",
                  width: "100px",
                  textAlign: "center"
                }}
              >
                {t(`Task.${task.status}`)}
              </Tag>
            </Button>
          );
        case "range_date":
          return (
            <span>{`${dayjs(task.fromDate).format("DD/MM/YYYY")} - ${dayjs(task.toDate).format("DD/MM/YYYY")}`}</span>
          );
        case "taskDepartmentMappings":
          return <TaskUserMappingsShow mappings={task.taskDepartmentMappings} size="medium" />;
        case "percentCompleted":
          return (
            <div className="cursor-pointer">
              <ProgressBar
                progress={task.percentCompleted}
                progressText={task.percentCompleted ? task.percentCompleted.toString() + "%" : "0%"}
                color={getProgressColor(task.modified, task.toDate, task.status, "C")}
                borderColor={getProgressColor(task.modified, task.toDate, task.status, "B")}
              />
            </div>
          );
        default:
          return (
            <Button type="link" className="cursor-pointer">
              {cellValue}
            </Button>
          );
      }
    },
    [ListTask?.listPayload]
  );

  const onLoadData = async (expanded: any, record: any) => {
    if (expanded && record.children.length === 0) {
      try {
        //setTasksTest((prevTasks) => updateTreeData(prevTasks, record.id, mockData));
      } catch (error) {
        console.error("Error fetching child tasks:", error);
      }
    }
  };

  const headerColumns: TableColumnsType<TaskManagement> = [
    {
      title: t("Task.name"),
      key: "name",
      dataIndex: "name",
      width: "20%",
      align: "left",
      render: (text, record) => renderCellTask(record, "name"),
      fixed: "left"
    },
    {
      title: t("Task.status"),
      key: "status",
      dataIndex: "status",
      width: 100,
      align: "center",
      className: "text-center",
      render: (text, record) => renderCellTask(record, "status")
    },
    {
      title: t("Task.range_date"),
      key: "range_date",
      dataIndex: "range_date",
      width: 150,
      className: "text-left",
      align: "center",
      render: (text, record) => renderCellTask(record, "range_date")
    },
    {
      title: t("Task.users_intask"),
      key: "taskDepartmentMappings",
      width: 200,
      dataIndex: "taskDepartmentMappings",
      render: (text, record) => renderCellTask(record, "taskDepartmentMappings")
    },
    {
      title: t("Task.percentCompleted"),
      key: "percentCompleted",
      dataIndex: "percentCompleted",
      width: "250px",
      render: (text, record) => renderCellTask(record, "percentCompleted")
    }
  ];

  const propsTableTask: TableProps<TaskManagement> = {
    rowKey: (record) => record.id,
    scroll: { x: "max-content" },
    columns: headerColumns,
    dataSource: ListTask?.listPayload,
    expandable: {
      onExpand: (expanded, record) => onLoadData(expanded, record),
      defaultExpandedRowKeys: ["0"]
    },
    onRow: (record) => ({
      onDoubleClick: () => {
        //setIsOpenTaskDetailsModal(true);
      }
    }),
    loading: LoadingListTask,
    pagination: false,
    bordered: true,
    sticky: { offsetHeader: 0 },
    showSorterTooltip: false,
    size: "middle"
  };

  const onFinish = async (values: DiscussionDTO) => {
    values.idDocument = id ?? "";
    try {
      const result = await insertDiscussion(values as any).unwrap();
      if (result.success) {
        setComments((prev) => [...prev, { ...values, id: result.payload?.id, created: new Date() }]);
        form.resetFields();
      }
    } catch (e: any) {
      await HandleError(e);
    }
  };

  const handleForwardDocument = async (values: any) => {
    values.documentId = id ?? "";
    try {
      const res = await insertDocumentForwarding({
        ...values,
        fromUserId: "00000000-0000-0000-0000-000000000000",
        type: 1
      }).unwrap();

      if (res.success) {
        formComment.resetFields();
        setOpenForwardModal(false);
      }
    } catch (error: any) {
      await HandleError(error);
    }
  };
  const handleLinkDocument = async (values: LinkDocumentDTO) => {
    values.documentId = id ?? "";
    try {
      const res = await insertLinkDocument(values).unwrap();

      if (res.success) {
        formComment.resetFields();
        setOpenLinkModal(false);
      }
    } catch (error: any) {
      await HandleError(error);
    }
  };
  const handleViewDetail = (index: number) => {
    setOpenIndex(openIndex === index ? null : index);
  };
  const paginatedHistory = ListHistoryByDocumentId?.listPayload?.slice((currentPage - 1) * 5, currentPage * 5);

  useEffect(() => {
    if (!WorkflowDocumentInstances?.success) {
      setWorkflowStatus(WORKFLOW_STATUS.DRAFT);
    } else {
      if (WorkflowDocumentInstances?.payload.isCompleted) {
        setWorkflowStatus(WORKFLOW_STATUS.COMPLETED);
      } else if (WorkflowDocumentInstances?.payload.isRequestToChange) {
        setWorkflowStatus(WORKFLOW_STATUS.REQUEST_TO_CHANGE);
      } else if (WorkflowDocumentInstances?.payload.isTerminated) {
        setWorkflowStatus(WORKFLOW_STATUS.REJECTED);
      } else if (WorkflowDocumentInstances?.payload.isAssignment) {
        setWorkflowStatus(WORKFLOW_STATUS.ASSIGNED);
      } else {
        setWorkflowStatus(WORKFLOW_STATUS.WAITING_FOR_APPROVAL);
      }
    }
  });

  return (
    <Spin
      spinning={
        LoadingListDiscussionByIdDocument ||
        LoadingListDocument ||
        LoadingGetUserCurrent ||
        LoadingListHistoryByDocumentId ||
        LoadingAppFieldByAppCode ||
        LoadingListHistoryByDocumentId ||
        LoadingWorkflowDocumentInstances
      }
    >
      <ModalContent visible={isOpenWorkFlow} setVisible={setIsOpenWorkFlow} title={"Gửi"} width={"40%"}>
        <HandleActionWorkFlowNewDocument
          typeDocument={"2"}
          itemId={id}
          setVisible={setIsOpenWorkFlow}
          refetchListText={refetch}
          refetchWorkflowDocment={refetchWorkflowDocumentInstances}
          setVisibleDrawerMain={setVisible}
          payload={document}
          formMain={form}
          action={formAction}
          setWorkflowStatus={setWorkflowStatus}
          uuidModal={uuidv4()}
        />
      </ModalContent>

      <ModalContent
        visible={isOpenWorkFlowProcess}
        setVisible={setIsOpenWorkFlowProcess}
        title={
          formAction === ACTION_WORKFLOW.APPROVE
            ? "Đồng ý"
            : formAction === ACTION_WORKFLOW.REJECT
            ? "Từ chối"
            : formAction === ACTION_WORKFLOW.REQUEST_EDIT
            ? "Yêu cầu chỉnh sửa"
            : formAction === ACTION_WORKFLOW.DELEGATE
            ? "Xác nhận ủy quyền"
            : "Đồng ý"
        }
        width={"40%"}
      >
        <HandleActionWorkFlowDocument
          typeDocument={"2"}
          uuidModal={uuidv4()}
          itemId={id || ""}
          setVisible={setIsOpenWorkFlowProcess}
          refetchListText={refetch}
          refetchWorkflowDocment={refetchWorkflowDocumentInstances}
          setVisibleDrawerMain={setVisible}
          action={formAction}
          setWorkflowStatus={setWorkflowStatus}
        />
      </ModalContent>

      <ModalContent visible={openWorkModal} setVisible={setOpenWorkModal} title={"Tạo công việc"} width="60%">
        <NewAndUpdateTask
          documentInternalTextId={id}
          documentInternalText={document}
          setVisible={setOpenWorkModal}
          currentUser={currentUser || null}
          refetch={refetchListTask}
          type={TYPE_ACTION_TASK.ADD}
          setSelectedTask={() => {}}
          typeActionTask={TYPE_ACTION_TASK.ADD}
        />
      </ModalContent>

      <DrawerContent
        title={"Liên kết tài liệu"}
        open={linkDocument}
        onClose={() => setLinkDocument(false)}
        width={"100%"}
      >
        <LinkDocument setVisible={setLinkDocument} id={id} />
      </DrawerContent>

      <ModalContent
        visible={openForwardModal}
        setVisible={setOpenForwardModal}
        title="Chuyển tiếp tài liệu"
        width="500px"
      >
        <Form form={formComment} layout="vertical" onFinish={handleForwardDocument}>
          <Form.Item
            name="departmentId"
            label="Phòng ban"
            rules={[{ required: true, message: "Vui lòng chọn phòng ban!" }]}
          >
            <TreeSelect
              placeholder="Chọn phòng ban "
              loading={LoadingListUnit}
              showSearch
              treeNodeFilterProp="title"
              treeLine
              treeData={renderTree(listUnitTree)}
              allowClear
            />
          </Form.Item>

          <Form.Item
            name="toUserId"
            label="Người xử lý"
            rules={[{ required: true, message: "Vui lòng chọn người xử lý!" }]}
          >
            <Select placeholder="Chọn người xử lý" disabled={!departmentId}>
              {filteredUsers.map((p: UserDTO) => (
                <Select.Option key={p.id} value={p.id}>
                  {p.fullName}
                </Select.Option>
              ))}
            </Select>
          </Form.Item>

          <Form.Item style={{ textAlign: "right" }}>
            <Space>
              <Button onClick={() => setOpenForwardModal(false)} icon={<CloseOutlined />}>
                Hủy
              </Button>
              <Button
                type="primary"
                htmlType="submit"
                loading={LoadingInsertDocumentForwarding}
                icon={<ArrowRightOutlined />}
              >
                Chuyển tiếp
              </Button>
            </Space>
          </Form.Item>
        </Form>
      </ModalContent>
      <ModalContent visible={openLinkModal} setVisible={setOpenLinkModal} title="Liên kết tài liệu" width="500px">
        <Form form={formLink} layout="vertical" onFinish={handleLinkDocument}>
          <Form.Item
            name="referenceDocumentIds"
            label="Tài liệu liên kết"
            rules={[{ required: true, message: "Vui lòng chọn tài liệu liên kết!" }]}
          >
            <Select
              mode="multiple"
              placeholder="Chọn tài liệu liên kết"
              loading={LoadingListAllDocumentInternalText || LoadingListDocument}
              showSearch
              optionFilterProp="children"
              allowClear
            >
              {ListAllDocumentInternalText?.listPayload
                ?.filter((p: DocumentsInternalTextDTO) => p.id !== id)
                ?.map((p: DocumentsInternalTextDTO) => (
                  <Select.Option key={`internal-${p.id}`} value={p.id}>
                    {p.referenceNumber}
                  </Select.Option>
                ))}

              {ListDocument?.listPayload
                ?.filter((p: DocumentDTO) => p.id !== id)
                ?.map((p: DocumentDTO) => (
                  <Select.Option key={`doc-${p.id}`} value={p.id}>
                    {p.referenceNumber}
                  </Select.Option>
                ))}
            </Select>
          </Form.Item>
          <Form.Item style={{ textAlign: "right" }}>
            <Space>
              <Button onClick={() => setOpenLinkModal(false)} icon={<CloseOutlined />}>
                Hủy
              </Button>
              <Button
                type="primary"
                htmlType="submit"
                loading={LoadingInsertLinkDocument}
                icon={<CheckCircleOutlined />}
              >
                Liên kết
              </Button>
            </Space>
          </Form.Item>
        </Form>
      </ModalContent>

      <div style={{ padding: 16 }}>
        <div style={{ display: "flex", justifyContent: "space-between", marginBottom: 16 }}>
          <Title level={5} style={{ margin: 0, marginLeft: 24 }}>
            {document?.description}
          </Title>
          {WorkflowDocumentInstances?.payload?.isCompleted ? (
            <Space>
              <Button
                style={{ backgroundColor: "#52c41a", borderColor: "#52c41a" }}
                type="primary"
                onClick={() => setOpenForwardModal(true)}
                icon={<ArrowRightOutlined />}
              >
                Chuyển tiếp
              </Button>
              <Button
                style={{ backgroundColor: "#1890ff", borderColor: "#1890ff" }}
                type="primary"
                onClick={() => setOpenWorkModal(true)}
                icon={<PlusOutlined />}
              >
                Tạo công việc
              </Button>
            </Space>
          ) : (
            <div>{renderButtons()}</div>
          )}
        </div>

        <Card bordered style={{ borderRadius: 8 }}>
          <Row gutter={32}>
            {/* Cột trái */}
            <Col span={12}>
              <Space direction="vertical" size="small">
                <Text>
                  <strong>Từ:</strong> <Link>{document?.sendingDepartmentName}</Link>
                </Text>
                <Text>
                  <strong>Ngày phát hành:</strong> {dayjs(document?.expectedDate).format("DD-MM-YYYY")}
                </Text>
                <Text>
                  <strong>Số tham chiếu:</strong> {document?.referenceNumber}
                </Text>
                <Text>
                  <strong>Hạn xử lý:</strong> {dayjs(document?.processingTime).format("DD-MM-YYYY")}
                </Text>

                <Text>
                  <strong>Sổ đăng ký:</strong>{" "}
                  {ListCategoryTextbook?.listPayload?.find((x) => x.id === document?.registryId)?.name}
                </Text>
                <Text>
                  <strong>Loại văn bản:</strong>{" "}
                  {ListCategoryItem?.listPayload?.find((x) => x.id === document?.documentTypeId)?.name}
                </Text>
                <Text>
                  <strong>Hình thức văn bản:</strong> {document?.formOfReceipt || ""}
                </Text>
                {document?.appId && (
                  <Text>
                    <strong>Tạo từ ứng dụng:</strong> <Link>{AppById?.payload?.appName}</Link>
                  </Text>
                )}
                {document?.appId && (
                  <Text>
                    <strong>Có mã phiếu:</strong>{" "}
                    <Button
                      type="link"
                      size="small"
                      icon={<EyeOutlined />}
                      onClick={() => {
                        if (AppById?.payload?.id) {
                          const host = window.location.origin;
                          const url = `${host}/admin/appView/${AppById?.payload?.id}/${document?.itemId}`;
                          window.open(url, "_blank");
                        }
                      }}
                    >
                      {AppFieldByAppCode?.payload?.data?.ReferenceCode}
                    </Button>
                  </Text>
                )}
              </Space>
            </Col>

            {/* Cột phải */}
            <Col span={12}>
              <Space direction="vertical" size="small">
                <Text>
                  <strong>Hồ sơ:</strong> {ListProfile?.listPayload?.find((x) => x.id === document?.profileId)?.name}
                </Text>
                <Text>
                  <strong>Mức độ bảo mật:</strong>{" "}
                  {ListCategoryDensity?.listPayload?.find((x) => x.id === document?.securityLevelId)?.name}
                </Text>
                <Text>
                  <strong>Bản bộ:</strong> {document?.banBo}
                </Text>
                <Text>
                  <strong>Số trang:</strong> {document?.pageCount}
                </Text>
                <Text>
                  <strong>Mức độ khẩn cấp:</strong>{" "}
                  {ListCategoryUrgency?.listPayload?.find((x) => x.id === document?.urgencyLevelId)?.name}
                </Text>

                <Text>
                  <strong>Tạo bởi:</strong> {document?.createdByFullName}
                </Text>
                <Text>
                  <strong>Trạng thái:</strong>{" "}
                  {document?.status === "1" ? "Chưa xử lý" : document?.status === "2" ? "Đang xử lý" : "Đã xử lý"}
                </Text>
              </Space>
            </Col>
          </Row>

          <Divider />

          {/* Danh sách tệp đính kèm */}
          <Spin spinning={LoadingGetAllAttachmentFilesByIdDocument}>
            <Title level={5}>Tệp đính kèm</Title>
            <Table style={{ marginTop: 8 }} {...propsTable} />
          </Spin>
          <Divider />

          {/* Tabs */}
          <Tabs
            defaultActiveKey="1"
            items={[
              {
                key: "1",
                label: "Nhật ký hoạt động",
                children: (
                  <div style={{ padding: 8 }}>
                    {ListHistoryByDocumentId?.listPayload?.length ? (
                      <>
                        {paginatedHistory?.map((history: any, index: number) => {
                          const user = ListUser?.listPayload?.find((u) => u.id === history?.createById);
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
                                  {user?.fullName || "Không xác định"}
                                </div>
                                <div style={{ color: "#555" }}>
                                  {history?.action || "Thực hiện hành động"}{" "}
                                  {history?.note && (
                                    <Link onClick={() => handleViewDetail(index)} style={{ marginLeft: 4 }}>
                                      {openIndex === index ? "Thu gọn" : "Xem chi tiết"}
                                    </Link>
                                  )}
                                </div>

                                {openIndex === index && history?.note && (
                                  <div
                                    style={{
                                      background: "#f5f5f5",
                                      borderRadius: 6,
                                      padding: "8px 12px",
                                      marginTop: 6,
                                      whiteSpace: "pre-line"
                                    }}
                                    dangerouslySetInnerHTML={{
                                      __html: history.note.replace(/;/g, "<br />")
                                    }}
                                  />
                                )}
                                <div style={{ fontSize: 12, color: "#999" }}>
                                  {history?.created
                                    ? new Date(history.created).toLocaleTimeString("vi-VN", {
                                        hour: "2-digit",
                                        minute: "2-digit"
                                      }) +
                                      " " +
                                      new Date(history.created).toLocaleDateString("vi-VN")
                                    : ""}
                                </div>
                              </div>
                            </div>
                          );
                        })}

                        <Pagination
                          current={currentPage}
                          pageSize={5}
                          total={ListHistoryByDocumentId?.listPayload?.length}
                          onChange={(page: any) => setCurrentPage(page)}
                          style={{ textAlign: "center", marginTop: 16 }}
                        />
                      </>
                    ) : (
                      <div style={{ color: "#999", fontStyle: "italic" }}>Chưa có hoạt động nào</div>
                    )}
                  </div>
                )
              },
              {
                key: "2",
                label: "Đến",
                children: (
                  <>
                    <Card>
                      <div style={{ display: "flex", justifyContent: "space-between", alignItems: "center" }}>
                        <Text strong>
                          <EnvironmentOutlined style={{ color: "#1890ff", marginRight: 6 }} />
                          {unitNames.length > 0 ? unitNames.join(", ") : "Không có đơn vị"}
                        </Text>
                      </div>
                      <div style={{ textAlign: "right", marginTop: 8 }}>
                        <Text type="secondary">
                          Gửi bởi: {ListUser?.listPayload?.find((x) => x.id === document?.createdById)?.fullName} <br />
                        </Text>
                      </div>
                    </Card>
                  </>
                )
              },
              {
                key: "3",
                label: "Ý kiến",
                children: (
                  <div>
                    <div>
                      {(ListDiscussionByIdDocument?.listPayload?.length
                        ? ListDiscussionByIdDocument.listPayload
                        : comments
                      ).map((c: any, index: number) => (
                        <div
                          key={c.id ?? index}
                          style={{
                            padding: 8,
                            borderBottom: "1px solid #eee",
                            minWidth: 0
                          }}
                        >
                          <div>
                            <b>{c.createdByFullName ?? "Bạn"}</b>
                          </div>

                          <div
                            style={{
                              width: "100%",
                              whiteSpace: "pre-wrap",
                              wordBreak: "break-word",
                              overflowWrap: "anywhere"
                            }}
                          >
                            {String(c.message)}
                          </div>

                          <div style={{ fontSize: "12px", color: "#888" }}>{dayjs(c.created).format("DD-MM-YYYY")}</div>
                        </div>
                      ))}
                    </div>
                    <Form form={form} onFinish={onFinish}>
                      <Form.Item name="message">
                        <Input.TextArea rows={3} placeholder="Viết một ý kiến" />
                      </Form.Item>
                      <Form.Item>
                        <Button
                          type="primary"
                          htmlType="submit"
                          disabled={!message || !message.trim()}
                          loading={LoadingInsertDiscussion}
                        >
                          Đăng bình luận
                        </Button>
                      </Form.Item>
                    </Form>
                  </div>
                )
              },
              {
                key: "4",
                label: "Công việc",
                children: (
                  <div>
                    <Button icon={<ReloadOutlined />} style={{ marginBottom: 12 }} onClick={() => refetchListTask()}>
                      Tải lại
                    </Button>
                    <Table {...propsTableTask} />
                  </div>
                )
              }
            ]}
          />
        </Card>
      </div>
    </Spin>
  );
}
