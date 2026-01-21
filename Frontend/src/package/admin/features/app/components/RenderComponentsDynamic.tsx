import {
  DeleteOutlined,
  EditOutlined,
  ExportOutlined,
  EyeOutlined,
  FileAddOutlined,
  HistoryOutlined,
  InfoCircleOutlined,
  PlusCircleOutlined,
  ReloadOutlined,
  SearchOutlined,
  SettingOutlined,
  TableOutlined,
  UserOutlined
} from "@ant-design/icons";
import {
  Button,
  Card,
  Col,
  Descriptions,
  Divider,
  Dropdown,
  Input,
  Menu,
  message,
  Popconfirm,
  Row,
  Space,
  Spin,
  Table,
  Tabs,
  Tag,
  Tooltip,
  Typography
} from "antd";
import Alert from "antd/es/alert/Alert";
import { TableProps } from "antd/es/table";
import { ColumnType } from "antd/lib/table";
import dayjs from "dayjs";
import { useEffect, useState } from "react";
import { useParams } from "react-router-dom";
import { useDeleteDataByAppMutation, useGetListAppQuery, useGetListLogQuery } from "~/API/services/App.service";
import { useLazyGetAppFieldByAppCodeQuery } from "~/API/services/AppField.service";
import { useGetAppIdByMenusUrlQuery } from "~/API/services/Menu.service";
import { useGetListUserQuery, useGetUserQuery } from "~/API/services/UserApis.service";
import TaskManagement from "~/models/taskDTO";
import { WorkflowInstancesDTO } from "~/models/workflowInstancesDTO";
import { ModalContent, WorkFlowHistory } from "~/package/admin/components";
import { DrawerContent } from "~/package/admin/components/DrawerContent/DrawerContent";
import { NewAndUpdateDataInApp } from "~/package/admin/features/app/components/NewAndUpdateDataInApp";
import { ACTION_ITEM, TYPE_GET } from "~/units/constants";
import WithErrorBoundaryCustom from "~/units/errorBounDary/WithErrorBoundaryCustom";
import { InternalText } from "../../document";
import { NewAndUpdateTask } from "../../task/components/NewAndUpdateTask";
import { AppFileDynamic } from "./AppFileDynamic";
import { AppForwarding } from "./AppForwarding";
import PreviewWordContent from "./PreviewWordContent";

function _RenderComponentsDynamic() {
  const { menusUrl } = useParams();

  const [appCode, setAppCode] = useState<string>("");

  const [selectedRowKeys, setSelectedRowKeys] = useState<React.Key[]>([]);
  const [isOpenAddData, setIsOpenAddData] = useState<boolean>(false);
  const [isOpenTask, setIsOpenTask] = useState<boolean>(false);
  const [isOpenDocument, setIsOpenDocument] = useState<boolean>(false);
  const [idTableNew, setIdTableNew] = useState<string>("");
  const [appId, setAppId] = useState<string>("");
  const [blockPage, setBlockPage] = useState<boolean>(true);
  const [activeTab, setActiveTab] = useState<number>(TYPE_GET.TYPE_GET_ALL);
  const [loading, setLoading] = useState<boolean>(false);
  const [isOpenModalAddFile, setIsOpenModalAddFile] = useState<boolean>(false);
  const [isOpenDetailApp, setIsOpenDetailApp] = useState<boolean>(false);

  const [openWorkflowHistory, setOpenWorkflowHistory] = useState(false);
  const [openAppForwarding, setOpenAppForwarding] = useState(false);
  const [selectedWorkflow, setSelectedWorkflow] = useState<WorkflowInstancesDTO | undefined>();
  const [, setSelectedTask] = useState<TaskManagement | null>(null);
  const [action, setAction] = useState<number | null>(null);
  const [openExportModal, setOpenExportModal] = useState(false);

  const [mountAddData, setMountAddData] = useState(false);

  const { data: userCurrent } = useGetUserQuery({ fetch: false });

  const { data: AppIdByMenusUrl, isLoading: LoadingAppIdByMenusUrl } = useGetAppIdByMenusUrlQuery(
    {
      menusUrl: menusUrl!
    },
    {
      skip: !menusUrl
    }
  );

  const { data: ListApp, isLoading: LoadingListApp } = useGetListAppQuery({
    pageSize: 0,
    pageNumber: 0
  });

  const [deleteDataByApp, { isLoading: isLoadingDeleteDataByApp }] = useDeleteDataByAppMutation();

  const [
    getAppFieldByAppCode,
    { data: AppFieldByAppCode, isLoading: LoadingAppFieldByAppCode, isFetching: FetchingAppFieldByAppCode }
  ] = useLazyGetAppFieldByAppCodeQuery();

  const refetchAppFieldByAppCode = () => getAppFieldByAppCode({ appCode: appCode!, typeGet: activeTab });
  const {
    data: ListAppLog,
    isLoading: LoadingListAppLog,
    refetch: refetchListAppLog
  } = useGetListLogQuery(
    {
      idApp: appId!
    },
    {
      skip: !appId
    }
  );
  const currentUser = userCurrent?.payload.data;
  const { data: ListUser, isLoading: LoadingListUser } = useGetListUserQuery({
    pageSize: 0,
    pageNumber: 0
  });

  const onSelectChange = (newSelectedRowKeys: React.Key[]) => {
    setSelectedRowKeys(newSelectedRowKeys);
  };
  const rowSelection = {
    selectedRowKeys,
    onChange: onSelectChange
  };

  const openDrawer = () => {
    setMountAddData(true);
    setIsOpenAddData(true);
  };

  const closeDrawer = () => {
    setIsOpenAddData(false);
  };

  const menuAction = (record: any) => {
    let isDisabled = false;

    if (AppFieldByAppCode?.payload?.app?.hasWorkflowConfig) {
      if (record.workflowInstances === null || record.workflowInstances === undefined) {
        if (record?.CreatedBy === userCurrent?.payload?.data?.id) {
          isDisabled = false;
        } else {
          isDisabled = true;
        }
      } else if (record?.workflowInstances?.isRequestToChange) {
        if (record?.workflowInstances?.userId === userCurrent?.payload?.data?.id) {
          isDisabled = false;
        } else {
          isDisabled = true;
        }
      } else {
        isDisabled = true;
      }
    }

    return (
      <Menu>
        <Menu.Item
          disabled={isDisabled}
          key="1"
          icon={<EditOutlined />}
          onClick={() => {
            setIdTableNew(record.Id);
            openDrawer();
            setAction(ACTION_ITEM.UPDATE);
          }}
        >
          Chỉnh sửa
        </Menu.Item>
        <Menu.Item
          key="2"
          icon={<HistoryOutlined />}
          onClick={() => {
            setIdTableNew(record.Id);
            setSelectedWorkflow(record.workflowInstances);
            setOpenWorkflowHistory(true);
          }}
        >
          Nhật ký hoạt động
        </Menu.Item>

        <Menu.Item
          key="3"
          icon={<PlusCircleOutlined />}
          onClick={() => {
            setIdTableNew(record.Id);
            setIsOpenModalAddFile(true);
          }}
        >
          Thêm mô tả và tệp đính kèm
        </Menu.Item>
        <Menu.Item
          key="4"
          icon={<UserOutlined />}
          onClick={() => {
            setIdTableNew(record.Id);
            setOpenAppForwarding(true);
          }}
        >
          Thêm người theo dõi
        </Menu.Item>
        {record?.workflowInstances?.isCompleted === true && (
          <Menu.Item
            key="5"
            icon={<TableOutlined />}
            onClick={() => {
              if (record.Id) {
                setIdTableNew(record.Id);
                setIsOpenTask(true);
              } else {
                message.error("Không thể tạo công việc");
                return;
              }
            }}
          >
            Tạo công việc
          </Menu.Item>
        )}
        {record?.workflowInstances?.isCompleted === true && (
          <Menu.Item
            key="6"
            icon={<FileAddOutlined />}
            onClick={() => {
              setIdTableNew(record.Id);
              setIsOpenDocument(true);
            }}
          >
            Tạo văn bản nội bộ
          </Menu.Item>
        )}

        <Menu.Item
          key="7"
          icon={<ExportOutlined />}
          onClick={() => {
            setIdTableNew(record.Id);
            setOpenExportModal(true);
          }}
        >
          Mẫu in
        </Menu.Item>
      </Menu>
    );
  };

  const dynamicColumns: ColumnType<any>[] = [
    {
      title: "Mã phiếu",
      dataIndex: "ReferenceCode",
      key: "ReferenceCode",
      width: "15%",
      render: (referenceCode: any, record: any) => (
        <div
          style={{
            whiteSpace: "break-spaces",
            width: "100%",
            display: "flex",
            alignItems: "left",
            justifyContent: "left"
          }}
        >
          <Button
            type="link"
            size="small"
            icon={<EyeOutlined />}
            onClick={() => {
              setIdTableNew(record.Id);
              openDrawer();
              setAction(ACTION_ITEM.SEEN_DETAIL);
            }}
          >
            {referenceCode ? (referenceCode.length > 25 ? referenceCode.slice(0, 25) + "..." : referenceCode) : ""}
          </Button>
        </div>
      )
    },
    {
      title: "Tiêu đề phiếu",
      dataIndex: "Title",
      key: "Title",
      width: "25%",
      render: (title: any) => (
        <Tooltip title={title}>
          <span>{title ? (title.length > 80 ? title.slice(0, 80) + "..." : title) : ""}</span>
        </Tooltip>
      )
    },
    {
      title: "Người tạo dữ liệu",
      dataIndex: "createdBy",
      key: "createdBy",
      filters: ListUser?.listPayload?.map((x) => ({ text: x.fullName, value: x.id })),
      onFilter: (value, record) => record.CreatedBy === value,
      render: (_: any, record: any) => (
        <div style={{ whiteSpace: "break-spaces", width: "100%" }}>
          {ListUser?.listPayload?.find((x) => x.id === record.CreatedBy)?.fullName}
        </div>
      )
    },
    {
      title: "Ngày tạo dữ liệu",
      dataIndex: "CreatedAt",
      key: "CreatedAt",
      render: (createdAt: any) => (
        <div style={{ whiteSpace: "break-spaces", width: "100%" }}>
          {createdAt && dayjs(createdAt).format("DD-MM-YYYY HH:mm:ss")}
        </div>
      )
    },
    ...(AppFieldByAppCode?.payload?.app?.hasAttachment
      ? [
          {
            title: "Tệp đính kèm",
            dataIndex: "Attachment",
            key: "Attachment",
            width: 150,
            render: (attachment: any) => {
              const listFile = JSON.parse(attachment);
              return listFile?.length > 0 ? <Tag color="blue">Có {listFile.length} tệp</Tag> : "Không có tệp";
            }
          }
        ]
      : [])
  ];

  const columns: ColumnType<any>[] = [...dynamicColumns];

  if (AppFieldByAppCode?.payload?.data && AppFieldByAppCode?.payload?.data.length > 0) {
    if (AppFieldByAppCode?.payload?.app?.hasWorkflowConfig) {
      columns.push({
        title: "Trạng thái",
        dataIndex: "status",
        key: "status",
        width: "13%",
        align: "center",
        render: (_: any, record: any) => {
          const instance = record?.workflowInstances;

          let color = "default";
          let text = "Bản nháp";

          if (instance) {
            text = instance.instancesName || "Đang xử lý";

            if (instance?.isCompleted) {
              color = "green-inverse";
            } else if (instance?.isRequestToChange) {
              color = "gold";
            } else if (instance?.isTerminated) {
              color = "red";
            } else {
              color = "blue";
            }
          }
          if (!record?.workflowInstances) {
            return (
              <Tag style={{ fontSize: 13, width: "100%", textAlign: "center" }} color="default">
                Bản nháp
              </Tag>
            );
          } else {
            return (
              <Tag style={{ fontSize: 13, width: "100%", textAlign: "center" }} color={color}>
                {text}
              </Tag>
            );
          }
        }
      });
    }

    columns.push({
      title: "Hiệu chỉnh",
      dataIndex: "Action",
      key: "Action",
      align: "center",
      render: (_: any, record: any) => (
        <Dropdown overlay={menuAction(record)} trigger={["click"]} placement={"bottomCenter"}>
          <SettingOutlined style={{ fontSize: 20, paddingRight: 8 }} />
        </Dropdown>
      ),
      width: "8%"
    });
  }

  const columnsHistory: ColumnType<any>[] = [
    {
      title: "Mã phiếu",
      dataIndex: "referenceCode",
      key: "referenceCode",
      width: "5%"
    },
    {
      title: "Ngày thực hiện",
      dataIndex: "createdAt",
      key: "createdAt",
      width: "5%",
      render: (createdAt: string) => (createdAt ? dayjs(createdAt).format("DD/MM/YYYY HH:mm:ss") : "")
    },
    {
      title: "Người thực hiện",
      dataIndex: "userName",
      key: "userName",
      width: "5%"
    },
    {
      title: "Hành động",
      dataIndex: "action",
      key: "action",
      width: "5%"
    },
    {
      title: "Mô tả",
      dataIndex: "description",
      key: "description",
      width: "20%",
      filterDropdown: ({ setSelectedKeys, selectedKeys, confirm, clearFilters }: any) => (
        <div style={{ padding: 8 }}>
          <Input
            placeholder="Nhập từ khóa..."
            value={selectedKeys[0]}
            onChange={(e) => setSelectedKeys(e.target.value ? [e.target.value] : [])}
            onPressEnter={() => confirm()}
            style={{ width: 188, marginBottom: 8, display: "block" }}
          />
          <Space>
            <Button
              type="primary"
              onClick={() => confirm()}
              icon={<SearchOutlined />}
              size="small"
              style={{ width: 90 }}
            >
              Tìm
            </Button>
            <Button onClick={() => clearFilters()} size="small" style={{ width: 90 }}>
              Xóa
            </Button>
          </Space>
        </div>
      ),
      onFilter: (value: any, record: any) =>
        record.description
          ?.toString()
          .toLowerCase()
          .includes((value as string).toLowerCase()),
      filterIcon: (filtered: boolean) => <SearchOutlined style={{ color: filtered ? "#1677ff" : undefined }} />,
      render: (description: string) => (
        <div style={{ whiteSpace: "break-spaces", width: "100%" }}>
          {description ? (description.length > 200 ? description.slice(0, 200) + "..." : description) : ""}
        </div>
      )
    },
    {
      title: "Được tạo từ ứng dụng",
      dataIndex: "parentAppId",
      key: "parentAppId",
      width: "5%",
      render: (parentAppId: any) => {
        const app = ListApp?.listPayload?.find((x: any) => x.id === parentAppId);
        return app ? app.appName : "";
      }
    },
    {
      title: "Id phiếu cha",
      dataIndex: "parentItemId",
      key: "parentItemId",
      width: "5%"
    },
    {
      title: "Mã phiếu cha",
      dataIndex: "parentReferenceCode",
      key: "parentReferenceCode",
      width: "5%"
    },
    {
      title: "Id của phiếu",
      dataIndex: "itemId",
      key: "itemId",
      width: "10%"
    },
    {
      title: "Id",
      dataIndex: "id",
      key: "id",
      width: "5%"
    }
  ];

  const isLoading =
    LoadingListUser ||
    LoadingAppFieldByAppCode ||
    isLoadingDeleteDataByApp ||
    LoadingListAppLog ||
    LoadingAppIdByMenusUrl ||
    LoadingListApp;

  const propsTable: TableProps<any> = {
    scroll: {
      x: "max-content"
    },
    rowSelection: {
      ...rowSelection,
      checkStrictly: true
    },
    bordered: true,
    rowKey: (record: any) => record.Id,
    columns: columns.map((item) => ({
      ellipsis: true,
      align: "left",
      ...item
    })),
    dataSource: AppFieldByAppCode?.payload?.data,
    loading: isLoading || FetchingAppFieldByAppCode,
    size: "small",
    pagination: {
      pageSize: 10,
      showSizeChanger: true,
      showTotal: (total, range) => `${range[0]}-${range[1]} of ${total} items`
    }
  };

  const propsTableHistory: TableProps<any> = {
    scroll: {
      x: "max-content"
    },
    bordered: true,
    rowKey: (record: any) => record.id,
    columns: columnsHistory.map((item) => ({
      ellipsis: true,
      align: "left",
      ...item
    })),
    dataSource: ListAppLog?.listPayload,
    loading: LoadingListAppLog,
    size: "small",
    pagination: {
      pageSize: 10,
      showSizeChanger: true,
      showTotal: (total, range) => `${range[0]}-${range[1]} of ${total} items`
    }
  };

  const createdByUser = ListUser?.listPayload?.find(
    (x) => x.id === AppFieldByAppCode?.payload?.app?.createdBy
  )?.fullName;

  const updatedAt = AppFieldByAppCode?.payload?.app?.updatedAt
    ? dayjs(AppFieldByAppCode.payload?.app.updatedAt).format("DD/MM/YYYY hh:mm:ss")
    : "";

  useEffect(() => {
    if (appCode) {
      setActiveTab(TYPE_GET.TYPE_GET_ALL);
      setSelectedRowKeys([]);
      setIdTableNew("");
      setAction(null);
    }
  }, [appCode]);

  useEffect(() => {
    if (appCode) {
      setLoading(true);
      getAppFieldByAppCode({ appCode: appCode!, typeGet: activeTab });
    }
  }, [appCode, getAppFieldByAppCode, activeTab]);

  useEffect(() => {
    const app = AppFieldByAppCode?.payload?.app;

    if (app) {
      const { id = "", isBlockPage = false } = app;
      setAppId(id);
      setBlockPage(isBlockPage);
      setLoading(false);
    } else {
      setAppId("");
      setBlockPage(false);
      setLoading(false);
    }
  }, [AppFieldByAppCode]);

  useEffect(() => {
    if (AppIdByMenusUrl?.payload) {
      setAppCode(AppIdByMenusUrl?.payload?.app?.appCode);
    }
  }, [AppIdByMenusUrl]);

  return (
    <>
      {loading ? (
        <Spin spinning={loading} size="large" />
      ) : blockPage ? (
        <Alert
          type="error"
          message={
            !AppIdByMenusUrl?.success
              ? AppIdByMenusUrl?.message
              : "Ứng dụng này bạn không có quyền truy cập hoặc đã bị khóa"
          }
          style={{ marginBottom: 16 }}
        />
      ) : (
        <Spin spinning={isLoading}>
          {mountAddData && (
            <NewAndUpdateDataInApp
              appId={appId}
              idTableNew={idTableNew}
              visible={isOpenAddData}
              setVisible={closeDrawer}
              onAfterClose={() => setMountAddData(false)}
              refetchAppFieldByAppCode={refetchAppFieldByAppCode}
              action={action}
            />
          )}

          <ModalContent title="Nhật ký hoạt động" visible={openWorkflowHistory} setVisible={setOpenWorkflowHistory}>
            <WorkFlowHistory workFlowInstance={selectedWorkflow} itemId={idTableNew} />
          </ModalContent>
          <ModalContent
            visible={openAppForwarding}
            setVisible={setOpenAppForwarding}
            title="Thêm mới người theo dõi"
            width="800px"
          >
            <AppForwarding
              setVisible={setOpenAppForwarding}
              appId={appId}
              itemId={idTableNew}
              reload={refetchAppFieldByAppCode}
            />
          </ModalContent>
          <ModalContent visible={isOpenTask} setVisible={setIsOpenTask} title="Thêm mới công việc" width="60%">
            <NewAndUpdateTask
              setVisible={setIsOpenTask}
              id={"A0B71BEE-E450-416B-9845-556F007B3283"}
              currentUser={currentUser || null}
              type={"assignTask"}
              setSelectedTask={setSelectedTask}
              refetch={refetchAppFieldByAppCode}
              typeActionTask={"assignTask"}
              appId={appId}
              itemId={idTableNew}
            />
          </ModalContent>
          <DrawerContent
            destroyOnClose={true}
            open={isOpenDocument}
            onClose={() => setIsOpenDocument(false)}
            title={"Thêm mới văn bản nội bộ"}
            width={"100%"}
            style={{ background: "#f0f2f5" }}
            bodyStyle={{
              paddingTop: 1
            }}
          >
            <InternalText
              setVisible={setIsOpenDocument}
              id={""}
              document={""}
              refetch={refetchAppFieldByAppCode}
              appId={appId}
              itemId={idTableNew}
            />
          </DrawerContent>
          <ModalContent
            visible={isOpenModalAddFile}
            setVisible={setIsOpenModalAddFile}
            title="Thêm mô tả và tệp đính kèm"
            width={"1400px"}
          >
            <AppFileDynamic setVisible={setIsOpenModalAddFile} appId={appId} itemId={idTableNew} />
          </ModalContent>

          <DrawerContent open={openExportModal} onClose={() => setOpenExportModal(false)} title={"Mẫu in"} width="100%">
            <PreviewWordContent appId={appId} idTableNew={idTableNew} />
          </DrawerContent>
          <DrawerContent
            title="Thông tin ứng dụng"
            visible={isOpenDetailApp}
            onClose={() => setIsOpenDetailApp(false)}
            width={500}
          >
            <Descriptions bordered column={1} size="small">
              <Descriptions.Item label="Tên ứng dụng">{AppFieldByAppCode?.payload?.app?.appName}</Descriptions.Item>
              <Descriptions.Item label="Mã ứng dụng">{AppFieldByAppCode?.payload?.app?.appCode}</Descriptions.Item>
              <Descriptions.Item label="Mô tả ứng dụng">
                {AppFieldByAppCode?.payload?.app?.description ?? ""}
              </Descriptions.Item>
              <Descriptions.Item label="Người tạo">{createdByUser}</Descriptions.Item>
              <Descriptions.Item label="Ngày cập nhật gần nhất">{updatedAt}</Descriptions.Item>
              <Descriptions.Item label="Có áp dụng file đính kèm">
                {AppFieldByAppCode?.payload?.app?.hasAttachment ? "Có" : "Không"}
              </Descriptions.Item>
            </Descriptions>
          </DrawerContent>

          <Row align="middle" justify="space-between" style={{ marginBottom: 16, width: "100%" }}>
            <Col>
              <Typography.Title level={2} style={{ margin: 0, display: "inline-flex", alignItems: "center" }}>
                {AppFieldByAppCode?.payload?.app?.appName}
              </Typography.Title>
            </Col>
            <Col>
              <Tooltip title="Xem chi tiết ứng dụng">
                <Button
                  type="text"
                  shape="round"
                  onClick={() => setIsOpenDetailApp(true)}
                  icon={
                    <InfoCircleOutlined
                      style={{
                        fontSize: 20,
                        color: "#0958d9",
                        marginTop: 10,
                        marginLeft: -6
                      }}
                    />
                  }
                  style={{
                    width: 40,
                    height: 40,
                    color: "#1677ff",
                    boxShadow: "0 2px 8px rgba(0,0,0,0.15)",
                    border: "none",
                    display: "flex"
                  }}
                />
              </Tooltip>
            </Col>
          </Row>
          <Divider />

          <Tabs
            defaultActiveKey={TYPE_GET.TYPE_GET_ALL.toString()}
            activeKey={activeTab.toString()}
            onChange={(key) => setActiveTab(Number(key))}
          >
            <Tabs.TabPane
              tab="Tất cả"
              key={TYPE_GET.TYPE_GET_ALL.toString()}
              disabled={!AppFieldByAppCode?.payload?.app?.hasWorkflowConfig}
            >
              <Row gutter={[16, 16]}>
                <Col span={24}>
                  <Space
                    style={{
                      marginBottom: 8,
                      marginTop: 16
                    }}
                    wrap
                  >
                    <Button
                      onClick={() => {
                        if (
                          (AppFieldByAppCode?.payload?.appFields &&
                            AppFieldByAppCode?.payload?.appFields?.length === 0) ||
                          AppFieldByAppCode?.payload?.appFields === null
                        ) {
                          message.warning("Vui lòng cấu hình trường dữ liệu trước khi thêm dữ liệu");
                        } else if (!AppFieldByAppCode?.payload?.app) {
                          message.warning("Không thể xác định thông tin ứng dụng. Vui lòng kiểm tra cấu hình.");
                        } else if (
                          AppFieldByAppCode?.payload?.app?.isWorkflowConfigured === false &&
                          AppFieldByAppCode?.payload?.app?.hasWorkflowConfig === true
                        ) {
                          message.warning("Vui lòng cấu hình quy trình trước khi thêm dữ liệu");
                        } else {
                          setIdTableNew("");
                          openDrawer();
                          setAction(ACTION_ITEM.ADD_NEW);
                        }
                      }}
                      icon={<PlusCircleOutlined />}
                      type="primary"
                    >
                      Thêm mới dữ liệu
                    </Button>

                    <Popconfirm
                      title="Bạn có chắc chắn không ?"
                      okText="Có"
                      cancelText="Không"
                      disabled={!(selectedRowKeys.length > 0)}
                      onConfirm={async () => {
                        try {
                          const result = await deleteDataByApp({
                            listIdTableNew: selectedRowKeys as string[],
                            appId: AppFieldByAppCode?.payload?.app?.id ?? ""!
                          }).unwrap();
                          if (result.success) {
                            await refetchAppFieldByAppCode();
                            setSelectedRowKeys([]);
                          }
                        } catch (e: any) {
                          console.log(e);
                        }
                      }}
                    >
                      <Button
                        danger
                        type="primary"
                        disabled={!(selectedRowKeys.length > 0)}
                        loading={isLoadingDeleteDataByApp}
                        icon={<DeleteOutlined />}
                      >
                        Xóa {selectedRowKeys.length} mục
                      </Button>
                    </Popconfirm>
                    <Tooltip title="Khi vừa thêm mới Trường dữ liệu, bạn cần làm mới để hiển thị lại dữ liệu">
                      <Button
                        loading={isLoading}
                        type="default"
                        icon={<ReloadOutlined />}
                        onClick={async () => {
                          setIdTableNew("");
                          setSelectedRowKeys([]);
                          if (appCode) {
                            await refetchAppFieldByAppCode();
                          }
                        }}
                      >
                        Làm mới
                      </Button>
                    </Tooltip>
                  </Space>
                </Col>
                <Col span={12}>
                  <Input.Search
                    placeholder="Tìm kiếm dữ liệu ..."
                    enterButton={<Button icon={<SearchOutlined />} />}
                    onSearch={(value) => console.log(value)}
                    style={{ marginBottom: 8 }}
                    size="middle"
                  />
                </Col>
                <Col span={24}>
                  <Card>
                    <Table {...propsTable} />
                  </Card>
                </Col>
              </Row>
            </Tabs.TabPane>
            <Tabs.TabPane tab="Cần thực hiện" key={TYPE_GET.TYPE_GET_TODO.toString()}>
              <Row gutter={[16, 16]}>
                <Col span={24}>
                  <Space
                    style={{
                      marginBottom: 8,
                      marginTop: 16
                    }}
                    wrap
                  >
                    <Button
                      onClick={() => {
                        if (
                          (AppFieldByAppCode?.payload?.appFields &&
                            AppFieldByAppCode?.payload?.appFields?.length === 0) ||
                          AppFieldByAppCode?.payload?.appFields === null
                        ) {
                          message.warning("Vui lòng cấu hình trường dữ liệu trước khi thêm dữ liệu");
                        } else if (!AppFieldByAppCode?.payload?.app) {
                          message.warning("Không thể xác định thông tin ứng dụng. Vui lòng kiểm tra cấu hình.");
                        } else if (
                          AppFieldByAppCode?.payload?.app?.isWorkflowConfigured === false &&
                          AppFieldByAppCode?.payload?.app?.hasWorkflowConfig === true
                        ) {
                          message.warning("Vui lòng cấu hình quy trình trước khi thêm dữ liệu");
                        } else {
                          setIdTableNew("");
                          openDrawer();
                          setAction(ACTION_ITEM.ADD_NEW);
                        }
                      }}
                      icon={<PlusCircleOutlined />}
                      type="primary"
                    >
                      Thêm mới dữ liệu
                    </Button>

                    <Popconfirm
                      title="Bạn có chắc chắn không ?"
                      okText="Có"
                      cancelText="Không"
                      disabled={!(selectedRowKeys.length > 0)}
                      onConfirm={async () => {
                        try {
                          const result = await deleteDataByApp({
                            listIdTableNew: selectedRowKeys as string[],
                            appId: AppFieldByAppCode?.payload?.app?.id ?? ""!
                          }).unwrap();
                          if (result.success) {
                            await refetchAppFieldByAppCode();
                            setSelectedRowKeys([]);
                          }
                        } catch (e: any) {
                          console.log(e);
                        }
                      }}
                    >
                      <Button
                        danger
                        type="primary"
                        disabled={!(selectedRowKeys.length > 0)}
                        loading={isLoadingDeleteDataByApp}
                        icon={<DeleteOutlined />}
                      >
                        Xóa {selectedRowKeys.length} mục
                      </Button>
                    </Popconfirm>
                    <Tooltip title="Khi vừa thêm mới Trường dữ liệu, bạn cần làm mới để hiển thị lại dữ liệu">
                      <Button
                        loading={isLoading}
                        type="default"
                        icon={<ReloadOutlined />}
                        onClick={async () => {
                          await refetchAppFieldByAppCode();
                          setIdTableNew("");
                          setSelectedRowKeys([]);
                        }}
                      >
                        Làm mới
                      </Button>
                    </Tooltip>
                  </Space>
                </Col>
                <Col span={12}>
                  <Input.Search
                    placeholder="Tìm kiếm dữ liệu ..."
                    enterButton={<Button icon={<SearchOutlined />} />}
                    onSearch={(value) => console.log(value)}
                    style={{ marginBottom: 8 }}
                    size="middle"
                  />
                </Col>
                <Col span={24}>
                  <Card>
                    <Table {...propsTable} />
                  </Card>
                </Col>
              </Row>
            </Tabs.TabPane>

            <Tabs.TabPane
              tab="Đã thực hiện"
              key={TYPE_GET.TYPE_GET_DONE.toString()}
              disabled={!AppFieldByAppCode?.payload?.app?.hasWorkflowConfig}
            >
              <Row gutter={[16, 16]}>
                <Col span={24}>
                  <Space
                    style={{
                      marginBottom: 8,
                      marginTop: 16
                    }}
                    wrap
                  >
                    <Button
                      onClick={() => {
                        if (
                          (AppFieldByAppCode?.payload?.appFields &&
                            AppFieldByAppCode?.payload?.appFields?.length === 0) ||
                          AppFieldByAppCode?.payload?.appFields === null
                        ) {
                          message.warning("Vui lòng cấu hình trường dữ liệu trước khi thêm dữ liệu");
                        } else if (!AppFieldByAppCode?.payload?.app) {
                          message.warning("Không thể xác định thông tin ứng dụng. Vui lòng kiểm tra cấu hình.");
                        } else if (
                          AppFieldByAppCode?.payload?.app?.isWorkflowConfigured === false &&
                          AppFieldByAppCode?.payload?.app?.hasWorkflowConfig === true
                        ) {
                          message.warning("Vui lòng cấu hình quy trình trước khi thêm dữ liệu");
                        } else {
                          setIdTableNew("");
                          openDrawer();
                          setAction(ACTION_ITEM.ADD_NEW);
                        }
                      }}
                      icon={<PlusCircleOutlined />}
                      type="primary"
                    >
                      Thêm mới dữ liệu
                    </Button>

                    <Popconfirm
                      title="Bạn có chắc chắn không ?"
                      okText="Có"
                      cancelText="Không"
                      disabled={!(selectedRowKeys.length > 0)}
                      onConfirm={async () => {
                        try {
                          const result = await deleteDataByApp({
                            listIdTableNew: selectedRowKeys as string[],
                            appId: AppFieldByAppCode?.payload?.app?.id ?? ""!
                          }).unwrap();
                          if (result.success) {
                            await refetchAppFieldByAppCode();
                            setSelectedRowKeys([]);
                          }
                        } catch (e: any) {
                          console.log(e);
                        }
                      }}
                    >
                      <Button
                        danger
                        type="primary"
                        disabled={!(selectedRowKeys.length > 0)}
                        loading={isLoadingDeleteDataByApp}
                        icon={<DeleteOutlined />}
                      >
                        Xóa {selectedRowKeys.length} mục
                      </Button>
                    </Popconfirm>
                    <Tooltip title="Khi vừa thêm mới Trường dữ liệu, bạn cần làm mới để hiển thị lại dữ liệu">
                      <Button
                        loading={isLoading}
                        type="default"
                        icon={<ReloadOutlined />}
                        onClick={async () => {
                          await refetchAppFieldByAppCode();
                          setIdTableNew("");
                          setSelectedRowKeys([]);
                        }}
                      >
                        Làm mới
                      </Button>
                    </Tooltip>
                  </Space>
                </Col>
                <Col span={12}>
                  <Input.Search
                    placeholder="Tìm kiếm dữ liệu ..."
                    enterButton={<Button icon={<SearchOutlined />} />}
                    onSearch={(value) => console.log(value)}
                    style={{ marginBottom: 8 }}
                    size="middle"
                  />
                </Col>
                <Col span={24}>
                  <Card>
                    <Table {...propsTable} />
                  </Card>
                </Col>
              </Row>
            </Tabs.TabPane>

            <Tabs.TabPane
              tab="Nháp"
              key={TYPE_GET.TYPE_GET_DRAFT.toString()}
              disabled={!AppFieldByAppCode?.payload?.app?.hasWorkflowConfig}
            >
              <Row gutter={[16, 16]}>
                <Col span={24}>
                  <Space
                    style={{
                      marginBottom: 8,
                      marginTop: 16
                    }}
                    wrap
                  >
                    <Button
                      onClick={() => {
                        if (
                          (AppFieldByAppCode?.payload?.appFields &&
                            AppFieldByAppCode?.payload?.appFields?.length === 0) ||
                          AppFieldByAppCode?.payload?.appFields === null
                        ) {
                          message.warning("Vui lòng cấu hình trường dữ liệu trước khi thêm dữ liệu");
                        } else if (!AppFieldByAppCode?.payload?.app) {
                          message.warning("Không thể xác định thông tin ứng dụng. Vui lòng kiểm tra cấu hình.");
                        } else if (
                          AppFieldByAppCode?.payload?.app?.isWorkflowConfigured === false &&
                          AppFieldByAppCode?.payload?.app?.hasWorkflowConfig === true
                        ) {
                          message.warning("Vui lòng cấu hình quy trình trước khi thêm dữ liệu");
                        } else {
                          setIdTableNew("");
                          openDrawer();
                          setAction(ACTION_ITEM.ADD_NEW);
                        }
                      }}
                      icon={<PlusCircleOutlined />}
                      type="primary"
                    >
                      Thêm mới dữ liệu
                    </Button>

                    <Popconfirm
                      title="Bạn có chắc chắn không ?"
                      okText="Có"
                      cancelText="Không"
                      disabled={!(selectedRowKeys.length > 0)}
                      onConfirm={async () => {
                        try {
                          const result = await deleteDataByApp({
                            listIdTableNew: selectedRowKeys as string[],
                            appId: AppFieldByAppCode?.payload?.app?.id ?? ""!
                          }).unwrap();
                          if (result.success) {
                            await refetchAppFieldByAppCode();
                            setSelectedRowKeys([]);
                          }
                        } catch (e: any) {
                          console.log(e);
                        }
                      }}
                    >
                      <Button
                        danger
                        type="primary"
                        disabled={!(selectedRowKeys.length > 0)}
                        loading={isLoadingDeleteDataByApp}
                        icon={<DeleteOutlined />}
                      >
                        Xóa {selectedRowKeys.length} mục
                      </Button>
                    </Popconfirm>
                    <Tooltip title="Khi vừa thêm mới Trường dữ liệu, bạn cần làm mới để hiển thị lại dữ liệu">
                      <Button
                        loading={isLoading}
                        type="default"
                        icon={<ReloadOutlined />}
                        onClick={async () => {
                          if (appCode) {
                            await refetchAppFieldByAppCode();
                          }
                          setIdTableNew("");
                          setSelectedRowKeys([]);
                        }}
                      >
                        Làm mới
                      </Button>
                    </Tooltip>
                  </Space>
                </Col>
                <Col span={12}>
                  <Input.Search
                    placeholder="Tìm kiếm dữ liệu ..."
                    enterButton={<Button icon={<SearchOutlined />} />}
                    onSearch={(value) => console.log(value)}
                    style={{ marginBottom: 8 }}
                    size="middle"
                  />
                </Col>
                <Col span={24}>
                  <Card>
                    <Table {...propsTable} />
                  </Card>
                </Col>
              </Row>
            </Tabs.TabPane>

            {userCurrent?.payload?.isAdmin && (
              <Tabs.TabPane tab="Nhật ký hoạt động" key={TYPE_GET.TYPE_GET_LOG.toString()}>
                <Row gutter={[16, 16]}>
                  <Col span={24}>
                    <Card>
                      <Space direction="vertical" style={{ width: "100%" }} size="large">
                        <Button type="default" icon={<ReloadOutlined />} onClick={() => refetchListAppLog()}>
                          Làm mới
                        </Button>

                        <Table {...propsTableHistory} />
                      </Space>
                    </Card>
                  </Col>
                </Row>
              </Tabs.TabPane>
            )}
          </Tabs>
        </Spin>
      )}
    </>
  );
}

export const RenderComponentsDynamic = WithErrorBoundaryCustom(_RenderComponentsDynamic);
