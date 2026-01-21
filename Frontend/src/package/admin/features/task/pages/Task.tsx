import {
  AuditOutlined,
  CheckSquareOutlined,
  CloseOutlined,
  DeleteOutlined,
  DownOutlined,
  EditOutlined,
  FileExcelOutlined,
  FileWordOutlined,
  FormOutlined,
  PlusCircleOutlined,
  PlusSquareOutlined,
  ReloadOutlined,
  SearchOutlined,
  SplitCellsOutlined
} from "@ant-design/icons";
import { Icon } from "@iconify/react";
import WithErrorBoundaryCustom from "@units/errorBounDary/WithErrorBoundaryCustom";
import {
  Avatar,
  Button,
  Card,
  Col,
  Divider,
  Popconfirm,
  Row,
  Select,
  Space,
  Spin,
  Table,
  TableColumnsType,
  Tag,
  Tooltip,
  Typography
} from "antd";
import { TableProps } from "antd/lib";
import dayjs from "dayjs";
import React, { useEffect, useState } from "react";
import { useTranslation } from "react-i18next";
import { useLazyGetAppFieldByAppCodeQuery } from "~/API/services/AppField.service";
import {
  downloadExcelTaskManagement,
  useDeleteTaskManagementMutation,
  useGetListTaskManagementQuery,
  useLazySearchTaskManagementQuery
} from "~/API/services/TaskManagement.service";
import { useGetListUserQuery, useGetUserQuery } from "~/API/services/UserApis.service";
import { DocumentsInternalTextDTO } from "~/models/documentsInternalTextDTO";
import { SearchTaskDTO } from "~/models/searchTaskDTO";
import TaskManagement from "~/models/taskDTO";
import { UserDTO } from "~/models/userDto";
import { HandleError } from "~/package/admin/components";
import { DrawerContent } from "~/package/admin/components/DrawerContent/DrawerContent";
import { ModalContent } from "~/package/admin/components/ModalContent/ModalContent";
import { ACTION_ITEM, TASK_STATUS, TYPE_ACTION_TASK, TYPE_GET, WORKFLOW_STATUS } from "~/units/constants";
import { NewAndUpdateDataInApp } from "../../app";
import { DocumentDetailInternal } from "../../document";
import { ApproveExtendTask } from "../components/ApproveExtendTask";
import { KanbanBoard } from "../components/KanbanBoard";
import { NewAndUpdateTask } from "../components/NewAndUpdateTask";
import { ProgressBar, getProgressColor, getStatusColor } from "../components/ProgressBar";
import { SearchTask } from "../components/SearchTask";
import { TaskDetails } from "../components/TaskDetails";
import { TaskProcess } from "../components/TaskProcess";

type Task = {
  id: string;
  content: string;
  time: Date;
};

const _Task: React.FC = () => {
  const { t } = useTranslation();
  const [typeView, setTypeView] = useState<string>("1");
  const [tasks, setTasks] = useState<TaskManagement[]>([]);
  const [selectedTask, setSelectedTask] = useState<TaskManagement | null>(null);
  const [isOpenAddTaskModal, setIsOpenAddTaskModal] = useState(false);
  const [isOpenTaskDetailsModal, setIsOpenTaskDetailsModal] = useState(false);
  const [isOpenTaskProcessModal, setIsOpenTaskProcessModal] = useState(false);
  const [isOpenApproveExtendTaskModal, setIsOpenApproveExtendTaskModal] = useState(false);
  const [typeActionTask, setTypeActionTask] = useState<string>(TYPE_ACTION_TASK.ADD);
  const [selectedRowKeys, setSelectedRowKeys] = useState<React.Key[]>([]);
  const [isOpenSearchTask, setIsOpenSearchTask] = useState(false);
  const [searchTask, setSearchTask] = useState<SearchTaskDTO>({});
  const [loadingExportExcel, setLoadingExportExcel] = useState(false);
  const [loadingExportWord, setLoadingExportWord] = useState(false);
  const [isOpenDetail, setIsOpenDetail] = useState<boolean>(false);
  const [editingDocument, setEditingDocument] = useState<DocumentsInternalTextDTO | undefined>(undefined);
  const [appId, setAppId] = useState<string | undefined>(undefined);
  const [idTableNew, setIdTableNew] = useState<string | undefined>(undefined);
  const [isOpenAddData, setIsOpenAddData] = useState<boolean>(false);
  const [action, setAction] = useState<number | null>(null);
  const [mountAddData, setMountAddData] = useState(false);

  const {
    data: ListTask,
    isLoading: LoadingGetListTask,
    refetch: refetchListTask,
    isFetching: isFetchingListTask
  } = useGetListTaskManagementQuery({
    pageSize: 0,
    pageNumber: 0
  });

  const [AppFieldByAppCode, { isLoading: LoadingAppFieldByAppCode, isFetching: FetchingAppFieldByAppCode }] =
    useLazyGetAppFieldByAppCodeQuery();

  const [searchTaskManagement, { isLoading: LoadingSearchTaskManagement }] = useLazySearchTaskManagementQuery();
  const [deleteTaskManagement, { isLoading: isLoadingDeleteTaskManagement }] = useDeleteTaskManagementMutation();

  const onSelectChange = (newSelectedRowKeys: React.Key[]) => {
    setSelectedRowKeys(newSelectedRowKeys);
  };
  const rowSelection = {
    selectedRowKeys,
    onChange: onSelectChange
  };

  const { data: UserCurrent, isLoading: LoadingGetUserCurrent } = useGetUserQuery({ fetch: true });
  const { data: ListUser, isLoading: LoadingGetListUser } = useGetListUserQuery({ pageSize: 0, pageNumber: 0 });

  const currentUser = UserCurrent?.payload.data;

  const renderCellTask = React.useCallback(
    (task: TaskManagement, columnKey: React.Key) => {
      const cellValue = task[columnKey as keyof TaskManagement];

      const handleClick = () => {
        setSelectedTask(task);
      };

      const handleDoubleClick = () => {
        //taskActions.onEdit(task);
      };

      switch (columnKey) {
        case "name":
          return (
            <div
              onClick={handleClick}
              onDoubleClick={handleDoubleClick}
              style={{
                overflow: "hidden",
                wordBreak: "break-word",
                whiteSpace: "normal"
              }}
            >
              <Button
                // style={{
                //   marginLeft: 15
                // }}
                type="link"
                onClick={handleClick}
                onDoubleClick={handleDoubleClick}
              >
                {task.parentTaskId == null ? (
                  <>
                    <Icon
                      icon="solar:suitcase-linear"
                      height={20}
                      width={20}
                      color={getProgressColor(task.modified, task.toDate, task.status, "I")}
                      className="text-gray-500"
                    />
                  </>
                ) : task.appId !== null && task.itemId === null ? (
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
                <Tooltip title={task.name}>
                  {task?.children && task?.children.length > 0 ? `(${task?.children.length})` : ""}{" "}
                  {task.name.length > 50 ? task.name.slice(0, 50) + "..." : task.name}
                </Tooltip>
              </Button>
            </div>
          );
        case "status":
          return (
            <div
              style={{
                width: "100%",
                overflow: "hidden",
                display: "flex",
                justifyContent: "center"
              }}
            >
              <Tag
                color={getStatusColor(task.modified, task.toDate, task.status)}
                style={{
                  whiteSpace: "nowrap",
                  textOverflow: "ellipsis",
                  overflow: "hidden",
                  textAlign: "center"
                }}
              >
                {t(`Task.${task.status}`)}
              </Tag>
            </div>
          );
        case "range_date":
          return (
            <span>{`${dayjs(task.fromDate).format("DD/MM/YYYY")} - ${dayjs(task.toDate).format("DD/MM/YYYY")}`}</span>
          );
        case "taskDepartmentMappings":
          return (
            <Avatar.Group maxCount={5}>
              {task.taskDepartmentMappings.map((mapping) => (
                <Tooltip
                  title={ListUser?.listPayload?.find((user: UserDTO) => user.id === mapping.userId)?.fullName}
                  key={mapping.id}
                >
                  <Avatar
                    alt={ListUser?.listPayload?.find((user: UserDTO) => user.id === mapping.userId)?.fullName}
                    style={{
                      backgroundColor: "rgb(254 202 202)",
                      color: "#000"
                    }}
                  >
                    {ListUser?.listPayload
                      ?.find((user: UserDTO) => user.id === mapping.userId)
                      ?.fullName.charAt(0)
                      .toUpperCase()}
                  </Avatar>
                </Tooltip>
              ))}
            </Avatar.Group>
          );
        case "percentCompleted":
          return (
            <div onClick={handleClick} onDoubleClick={handleDoubleClick}>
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
            <Button type="link" className="cursor-pointer" onClick={handleClick} onDoubleClick={handleDoubleClick}>
              {cellValue}
            </Button>
          );
      }
    },
    [tasks, ListUser]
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

  const openDrawer = () => {
    setMountAddData(true);
    setIsOpenAddData(true);
  };

  const closeDrawer = () => {
    setIsOpenAddData(false);
  };

  const updateTreeData = (list: any, key: any, children: any) => {
    return list.map((node: any) => {
      if (node.id === key) {
        return { ...node, children };
      }
      if (node.children) {
        return {
          ...node,
          children: updateTreeData(node.children, key, children)
        };
      }
      return node;
    });
  };

  const handleSearchTask = async (payload: SearchTaskDTO) => {
    const result = await searchTaskManagement({ searchTask: payload });
    if (result.data?.listPayload) {
      setTasks(result.data.listPayload || []);
    }
  };

  const handleExportWord = async () => {
    try {
      setLoadingExportWord(true);
      await downloadExcelTaskManagement(searchTask);
    } catch (e: any) {
      await HandleError(e);
    } finally {
      setLoadingExportWord(false);
    }
  };

  const handleExportExcel = async () => {
    try {
      setLoadingExportExcel(true);
      await downloadExcelTaskManagement(searchTask);
    } catch (e: any) {
      await HandleError(e);
    } finally {
      setLoadingExportExcel(false);
    }
  };

  const refetchAllData = async () => {
    await refetchListTask();
    if (selectedTask?.appCode) {
      await AppFieldByAppCode({ appCode: selectedTask.appCode, typeGet: TYPE_GET.TYPE_GET_ALL });
    }
  };

  const headerColumns: TableColumnsType<TaskManagement> = [
    {
      title: t("Task.name"),
      key: "name",
      dataIndex: "name",
      align: "left",
      fixed: "left",
      width: "25%",
      render: (text, record) => renderCellTask(record, "name")
    },

    {
      title: t("Task.status"),
      key: "status",
      dataIndex: "status",
      width: "10%",
      align: "center",
      render: (text, record) => renderCellTask(record, "status")
    },
    {
      title: t("Task.range_date"),
      key: "range_date",
      dataIndex: "range_date",
      width: "13%",
      align: "center",
      render: (text, record) => renderCellTask(record, "range_date")
    },
    {
      title: t("Task.users_intask"),
      key: "taskDepartmentMappings",
      width: "15%",
      dataIndex: "taskDepartmentMappings",
      render: (text, record) => renderCellTask(record, "taskDepartmentMappings")
    },
    {
      title: t("Task.percentCompleted"),
      key: "percentCompleted",
      dataIndex: "percentCompleted",
      width: "25%",
      align: "center",
      render: (text, record) => renderCellTask(record, "percentCompleted")
    },
    {
      title: t("Task.referenceNumberApp"),
      key: "referenceCode",
      dataIndex: "referenceCode",
      align: "center",
      width: "15%",
      render: (text, record) => {
        if (!record.referenceCode) return null;

        return (
          <Button
            type="link"
            size="small"
            style={{ marginLeft: -10 }}
            onClick={() => {
              setAppId(record?.appId ?? "");
              setIdTableNew(record?.itemId ?? "");
              openDrawer();
              setAction(
                record?.statusActionApp === WORKFLOW_STATUS.DRAFT ? ACTION_ITEM.UPDATE : ACTION_ITEM.SEEN_DETAIL
              );
            }}
          >
            {record.referenceCode}
          </Button>
        );
      }
    },
    {
      title: t("Task.referenceText"),
      key: "documentsInternalText",
      dataIndex: "documentsInternalText",
      align: "center",
      width: "15%",
      render: (text, record) => {
        if (record.documentsInternalText == null) return null;

        return (
          <Button
            type="link"
            size="small"
            style={{ marginLeft: -10 }}
            onClick={() => {
              setEditingDocument(record.documentsInternalText!);
              setIsOpenDetail(true);
            }}
          >
            {record.documentsInternalText?.referenceNumber}
          </Button>
        );
      }
    }
  ];

  const propsTable: TableProps<TaskManagement> = {
    rowKey: (record) => record.id,
    scroll: { x: 1500, y: 400 },
    virtual: true,
    columns: headerColumns,
    dataSource: tasks,
    expandable: {
      onExpand: (expanded, record) => onLoadData(expanded, record),
      defaultExpandedRowKeys: ["0"]
    },
    rowSelection: {
      ...rowSelection,
      columnWidth: "4%",
      checkStrictly: true
    },
    rowClassName: (record) => (selectedTask?.id === record.id ? "ant-table-row-selected" : ""),
    onRow: (record) => ({
      onClick: () => setSelectedTask(record),
      onDoubleClick: () => {
        setIsOpenTaskDetailsModal(true);
      },
      style: {
        cursor: "pointer",
        backgroundColor: selectedTask?.id === record.id ? "#bae7ff" : "transparent",
        border: selectedTask?.id === record.id ? "1px solid #1890ff" : "none",
        marginBottom: 10
      }
    }),
    loading:
      LoadingGetListTask ||
      LoadingGetListUser ||
      isFetchingListTask ||
      LoadingAppFieldByAppCode ||
      FetchingAppFieldByAppCode,
    pagination: false,
    bordered: true,
    showSorterTooltip: false,
    size: "middle"
    // title: () => (
    //   <Collapse bordered={false} style={{ background: "transparent" }}>
    //     <Collapse.Panel header="Ý nghĩa màu sắc tiến độ" key="1">
    //       <Alert
    //         type="info"
    //         showIcon
    //         message="Thông tin màu trạng thái"
    //         description={
    //           <ul style={{ paddingLeft: "20px", marginBottom: 0 }}>
    //             <li style={{ marginBottom: 6, display: "flex", alignItems: "center", gap: 8 }}>
    //               <Tag color="#52c41a">Hoàn thành</Tag>
    //               <span>Hoàn thành đúng hạn</span>
    //             </li>
    //             <li style={{ marginBottom: 6, display: "flex", alignItems: "center", gap: 8 }}>
    //               <Tag color="#1890ff">Đang xử lý</Tag>
    //               <span>Đang thực hiện / báo cáo tiến độ</span>
    //             </li>
    //             <li style={{ marginBottom: 6, display: "flex", alignItems: "center", gap: 8 }}>
    //               <Tag color="#8c8c8c">Mới / Đã xem</Tag>
    //               <span>Chưa thực hiện</span>
    //             </li>
    //             <li style={{ marginBottom: 0, display: "flex", alignItems: "center", gap: 8 }}>
    //               <Tag color="#ff4d4f">Trễ hạn</Tag>
    //               <span>Quá hạn nhưng chưa hoàn thành</span>
    //             </li>
    //           </ul>
    //         }
    //       />
    //     </Collapse.Panel>
    //   </Collapse>
    // )
  };

  useEffect(() => {
    if (ListTask) {
      setTasks(ListTask.listPayload || []);
    }
  }, [ListTask]);

  return (
    <Spin
      spinning={
        LoadingGetUserCurrent ||
        LoadingGetListTask ||
        LoadingSearchTaskManagement ||
        LoadingGetListUser ||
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
          action={action}
          onAfterClose={() => setMountAddData(false)}
        />
      )}
      <ModalContent
        visible={isOpenAddTaskModal}
        setVisible={setIsOpenAddTaskModal}
        title={
          typeActionTask === TYPE_ACTION_TASK.ADD
            ? "Thêm mới dự án"
            : typeActionTask === TYPE_ACTION_TASK.EDIT_TASK
            ? "Chỉnh sửa công việc"
            : typeActionTask === TYPE_ACTION_TASK.EDIT_PROJECT
            ? "Chỉnh sửa dự án"
            : "Giao công việc"
        }
        width="60%"
      >
        <NewAndUpdateTask
          setVisible={setIsOpenAddTaskModal}
          id={selectedTask?.id}
          currentUser={currentUser || null}
          refetch={refetchAllData}
          type={typeActionTask}
          setSelectedTask={setSelectedTask}
          typeActionTask={typeActionTask}
        />
      </ModalContent>
      <ModalContent
        visible={isOpenTaskProcessModal}
        setVisible={setIsOpenTaskProcessModal}
        title="Xử lý công việc"
        width="40%"
      >
        <TaskProcess
          id={selectedTask?.id || ""}
          setSelectedTask={setSelectedTask}
          setVisible={setIsOpenTaskProcessModal}
          refetch={refetchAllData}
          typeActionTask={typeActionTask}
        />
      </ModalContent>
      <ModalContent
        visible={isOpenApproveExtendTaskModal}
        setVisible={setIsOpenApproveExtendTaskModal}
        title="Duyệt gia hạn"
        width="40%"
      >
        <ApproveExtendTask
          task={selectedTask || ({} as TaskManagement)}
          refetch={refetchListTask}
          currentUser={currentUser || ({} as UserDTO)}
          setVisible={setIsOpenApproveExtendTaskModal}
          setSelectedTask={setSelectedTask}
        />
      </ModalContent>
      <ModalContent
        visible={isOpenTaskDetailsModal}
        setVisible={setIsOpenTaskDetailsModal}
        title="Chi tiết công việc"
        width="80%"
      >
        <TaskDetails
          task={selectedTask || ({} as TaskManagement)}
          refetch={refetchListTask}
          setTask={setSelectedTask}
        />
      </ModalContent>

      <DrawerContent
        destroyOnClose={false}
        visible={isOpenSearchTask}
        placement={"right"}
        title={<Typography.Text>{t("Task.searchTask")}</Typography.Text>}
        width={"800px"}
        onClose={() => {
          setIsOpenSearchTask(false);
        }}
      >
        <SearchTask
          setVisible={setIsOpenSearchTask}
          setSearchTask={setSearchTask}
          handleSearchTask={(payload: SearchTaskDTO) => handleSearchTask(payload)}
        />
      </DrawerContent>

      <DrawerContent
        open={isOpenDetail}
        onClose={() => setIsOpenDetail(false)}
        title={editingDocument?.referenceNumber ?? ""}
        width={"100%"}
      >
        <DocumentDetailInternal
          setVisible={setIsOpenDetail}
          visible={isOpenDetail}
          document={editingDocument}
          id={editingDocument?.id}
          refetch={refetchAllData}
          action={ACTION_ITEM.SEEN_DETAIL}
        />
      </DrawerContent>

      <Row gutter={[24, 0]}>
        <Col xs={24} sm={24} md={24} lg={24} xl={24} className="mb-24">
          <Typography.Title level={2}> Danh sách công việc </Typography.Title>
          <Divider />

          <Space wrap>
            <Select
              menuItemSelectedIcon={<SplitCellsOutlined />}
              suffixIcon={<DownOutlined style={{ fontSize: 13 }} />}
              defaultValue={typeView}
              style={{ width: 120, height: 40 }}
              options={[
                { value: "1", label: "GRANTT" },
                { value: "2", label: "KANBAN" }
              ]}
              onChange={(value: string) => {
                setSelectedTask(null);
                setTypeView(value);
              }}
            />

            {selectedTask != null && (
              <Button
                danger
                type="primary"
                icon={<CloseOutlined />}
                onClick={() => {
                  setSelectedTask(null);
                }}
              >
                Hủy
              </Button>
            )}

            <Button
              type="primary"
              icon={<ReloadOutlined />}
              loading={isFetchingListTask}
              onClick={() => {
                refetchListTask();
              }}
            >
              Làm mới
            </Button>

            {selectedTask != null &&
              selectedTask.status !== TASK_STATUS.COMPLETED &&
              ((selectedTask.taskExtends.length > 0 &&
                selectedTask.taskExtends[0].assignToUserId === currentUser?.id) ||
                selectedTask.createdById === currentUser?.id ||
                selectedTask.taskDepartmentMappings.some((mapping) => mapping.userId === currentUser?.id)) && (
                <>
                  <Button
                    type="primary"
                    icon={<PlusCircleOutlined />}
                    onClick={() => {
                      setIsOpenAddTaskModal(true);
                      setTypeActionTask(TYPE_ACTION_TASK.ASSIGN_TASK);
                    }}
                  >
                    Giao công việc
                  </Button>

                  {selectedTask.parentTaskId != null &&
                    (selectedTask.taskExtends.length <= 0 ||
                      (selectedTask.taskExtends.length > 0 && selectedTask.taskExtends[0].isCompleted)) && (
                      <Button
                        type="primary"
                        icon={<EditOutlined />}
                        onClick={() => {
                          setIsOpenAddTaskModal(true);
                          setTypeActionTask(TYPE_ACTION_TASK.EDIT_TASK);
                        }}
                      >
                        Chỉnh sửa công việc
                      </Button>
                    )}

                  {selectedTask.parentTaskId == null && (
                    <Button
                      type="primary"
                      icon={<FormOutlined />}
                      onClick={() => {
                        setIsOpenAddTaskModal(true);
                        setTypeActionTask(TYPE_ACTION_TASK.EDIT_PROJECT);
                      }}
                    >
                      Chỉnh sửa dự án
                    </Button>
                  )}

                  {(selectedTask.appId !== null && selectedTask.itemId === null) ||
                    (selectedTask.status !== TASK_STATUS.COMPLETED &&
                      (selectedTask.createdById === currentUser?.id ||
                        selectedTask.taskDepartmentMappings.some((mapping) => mapping.userId === currentUser?.id)) && (
                        <Button
                          type="primary"
                          icon={<CheckSquareOutlined />}
                          onClick={() => setIsOpenTaskProcessModal(true)}
                        >
                          Xử lý
                        </Button>
                      ))}
                </>
              )}

            {selectedTask != null &&
              selectedTask.status !== TASK_STATUS.COMPLETED &&
              selectedTask.taskExtends.length > 0 &&
              !selectedTask.taskExtends[0].isCompleted &&
              !selectedTask.taskExtends[0].isApproved &&
              selectedTask.createdById === currentUser?.id && (
                <Button
                  type="primary"
                  icon={<AuditOutlined />}
                  onClick={() => {
                    setIsOpenApproveExtendTaskModal(true);
                  }}
                >
                  Duyệt gia hạn
                </Button>
              )}

            {selectedTask?.status !== "viewonly" && (
              <>
                <Button
                  type="primary"
                  icon={<PlusSquareOutlined />}
                  onClick={() => {
                    setSelectedTask(null);
                    setIsOpenAddTaskModal(true);
                    setTypeActionTask(TYPE_ACTION_TASK.ADD);
                  }}
                >
                  Thêm dự án
                </Button>
                {!true && (
                  <>
                    <Button
                      loading={loadingExportWord}
                      style={{
                        backgroundColor: "#2B579A",
                        color: "#fff",
                        border: "1px solid #2B579A"
                      }}
                      type="primary"
                      icon={<FileWordOutlined />}
                      onClick={() => {
                        handleExportWord();
                      }}
                    >
                      {t("Task.exportWord")}
                    </Button>
                  </>
                )}
                <Button
                  loading={loadingExportExcel}
                  style={{
                    backgroundColor: "#52c41a",
                    color: "#fff",
                    border: "1px solid #52c41a"
                  }}
                  type="primary"
                  icon={<FileExcelOutlined />}
                  onClick={() => {
                    handleExportExcel();
                  }}
                >
                  {t("Task.exportExcel")}
                </Button>
                <Button
                  type="default"
                  icon={<SearchOutlined />}
                  onClick={() => {
                    setSelectedTask(null);
                    setSelectedRowKeys([]);
                    setIsOpenSearchTask(true);
                  }}
                >
                  {t("Task.search")}
                </Button>
                <Popconfirm
                  title="Bạn có chắc chắn không ?"
                  okText="Có"
                  cancelText="Không"
                  disabled={!(selectedRowKeys.length > 0)}
                  onConfirm={async () => {
                    try {
                      const result = await deleteTaskManagement({ listId: selectedRowKeys as string[] }).unwrap();
                      if (result.success) return setSelectedRowKeys([]);
                    } catch (e: any) {
                      await HandleError(e);
                    }
                  }}
                >
                  <Button
                    danger
                    type="primary"
                    loading={isLoadingDeleteTaskManagement}
                    disabled={!(selectedRowKeys.length > 0)}
                    icon={<DeleteOutlined />}
                  >
                    Xóa {selectedRowKeys.length} mục
                  </Button>
                </Popconfirm>
              </>
            )}
          </Space>
        </Col>

        {typeView === "1" ? (
          <Col xs={24} sm={24} md={24} lg={24} xl={24} className="mb-24">
            <Card bordered={false} className="criclebox">
              <div
                style={{
                  overflowX: "auto"
                }}
              >
                {/* <Tabs type="card" size="large" activeKey={activeTab} onChange={setActiveTab} items={TABS} /> */}

                <Table {...propsTable} />
              </div>
            </Card>
          </Col>
        ) : (
          <Col xs={24} sm={24} md={24} lg={24} xl={24} className="mb-24">
            <KanbanBoard
              selectedTask={selectedTask}
              currentUser={currentUser || ({} as UserDTO)}
              onSelect={(task) => {
                setSelectedTask(task);
              }}
              onDropTask={(task) => {
                setSelectedTask(task);
                setIsOpenTaskProcessModal(true);
              }}
              onShowDetail={() => {
                //setDetailModalOpen(true);
              }}
              onShowMore={() => {
                //showmoreKanban(userId, page);
              }}
            />
          </Col>
        )}
      </Row>
    </Spin>
  );
};

export const Task = WithErrorBoundaryCustom(_Task);
