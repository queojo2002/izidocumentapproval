import {
  CheckOutlined,
  DeleteOutlined,
  EditOutlined,
  PlusCircleOutlined,
  SearchOutlined,
  SettingOutlined
} from "@ant-design/icons";
import {
  Button,
  Card,
  Col,
  Divider,
  Dropdown,
  Input,
  Menu,
  Popconfirm,
  Row,
  Space,
  Table,
  TableColumnsType,
  TableProps,
  Tag,
  Tooltip,
  Typography
} from "antd";
import { ColumnType } from "antd/es/table";
import { FilterDropdownProps } from "antd/es/table/interface";
import dayjs from "dayjs";
import React, { useEffect, useState } from "react";
import { useGetListAnalystQuery } from "~/API/services/Analyst.service";
import { useActiveListAppMutation, useDeleteAppMutation, useGetListAppByTypeQuery } from "~/API/services/App.service";
import { useGetListMenuByUserQuery } from "~/API/services/Menu.service";
import { globalVariable } from "~/globalVariable";
import { AppDTO } from "~/models/AppDTO";
import { AppFieldTypeDTO } from "~/models/AppFieldTypeDTO";
import { HandleError, ModalContent } from "~/package/admin/components";
import { DrawerContent } from "~/package/admin/components/DrawerContent/DrawerContent";
import WithErrorBoundaryCustom from "~/units/errorBounDary/WithErrorBoundaryCustom";
import { MappingConfig } from "../components/MappingConfig";
import { NewAndUpdateApp } from "../components/NewAndUpdateApp";
import { NewAndUpdateAppField } from "../components/NewAndUpdateAppField";

const _AppDetails = () => {
  const [id, setId] = useState<string | undefined>(undefined);
  const [search] = useState<string>("");
  const [selectedRowKeys, setSelectedRowKeys] = useState<React.Key[]>([]);
  const [isOpenAddField, setIsOpenAddField] = useState<boolean>(false);
  const [isOpenAppField, setIsOpenAppField] = useState<boolean>(false);
  const [isOpenMappingConfig, setIsOpenMappingConfig] = useState<boolean>(false);
  const [app, setApp] = useState<AppDTO | undefined>(undefined);
  const [filteredFields, setFilteredFields] = useState<AppDTO[]>([]);
  const showCreate = globalVariable.buttonShowCreate;
  const showDelete = globalVariable.buttonShowDelete;
  const [pagination, setPagination] = useState({
    current: 1,
    pageSize: 10
  });

  const onSelectChange = (newSelectedRowKeys: React.Key[]) => {
    setSelectedRowKeys(newSelectedRowKeys);
  };

  const rowSelection = {
    selectedRowKeys,
    onChange: onSelectChange
  };

  const { data: ListApp, isLoading: LoadingListApp } = useGetListAppByTypeQuery({
    pageSize: 0,
    pageNumber: 0,
    searchText: search,
    type: AppFieldTypeDTO.Details
  });

  const { refetch: refetchListAnalyst } = useGetListAnalystQuery({
    pageSize: 0,
    pageNumber: 0
  });

  const { refetch: refetchListMenuByUser } = useGetListMenuByUserQuery({
    pageSize: 0,
    pageNumber: 0
  });

  const [deleteApp, { isLoading: LoadingDeleteApp }] = useDeleteAppMutation();
  const [activeListApp, { isLoading: LoadingActiveListApp }] = useActiveListAppMutation();

  const getColumnSearchProps = (dataIndex: string, placeholder: string): ColumnType<AppDTO> => ({
    filterDropdown: ({ setSelectedKeys, selectedKeys, confirm, clearFilters }: FilterDropdownProps) => (
      <div style={{ padding: 8 }}>
        <Input
          placeholder={placeholder}
          value={selectedKeys[0]}
          onChange={(e) => setSelectedKeys(e.target.value ? [e.target.value] : [])}
          onPressEnter={() => confirm()}
          style={{ width: 188, marginBottom: 8, display: "block" }}
        />
        <Space>
          <Button type="primary" onClick={() => confirm()} icon={<SearchOutlined />} size="small" style={{ width: 90 }}>
            Tìm
          </Button>
          <Button
            onClick={() => {
              clearFilters?.();
              confirm();
            }}
            size="small"
            style={{ width: 90 }}
          >
            Xóa
          </Button>
        </Space>
      </div>
    ),
    filterIcon: (filtered) => <SearchOutlined style={{ color: filtered ? "#1890ff" : undefined }} />,
    onFilter: (value: any, record: any) =>
      record[dataIndex]
        ?.toString()
        .toLowerCase()
        .includes((value as string).toLowerCase())
  });

  const menuAction = (record: AppDTO) => {
    return (
      <Menu>
        <Menu.Item
          key="1"
          icon={<EditOutlined />}
          onClick={() => {
            setIsOpenAddField(true);
            setId(record.id);
          }}
        >
          Chỉnh sửa ứng dụng chi tiết
        </Menu.Item>
        <Menu.Item
          key="2"
          icon={<SettingOutlined />}
          onClick={() => {
            setIsOpenAppField(true);
            setId(record.id);
            setApp(record);
          }}
        >
          Cấu hình ứng dụng chi tiết
        </Menu.Item>
      </Menu>
    );
  };

  const columns: TableColumnsType<AppDTO> = [
    {
      title: "Tên ứng dụng (AppName)  ",
      dataIndex: "appName",
      key: "appName",
      width: 300,
      ...getColumnSearchProps("appName", "Tìm ứng dụng"),
      render: (text) => (
        <Tooltip title={text}>
          <span>{text ? (text.length > 50 ? text.slice(0, 50) + "..." : text) : ""}</span>
        </Tooltip>
      )
    },
    {
      title: "Mã ứng dụng (AppCode)",
      dataIndex: "appCode",
      key: "appCode",
      width: 200,
      ...getColumnSearchProps("appCode", "Tìm mã ứng dụng"),
      render: (text) => (
        <Tooltip title={text}>
          <span>{text ? (text.length > 30 ? text.slice(0, 30) + "..." : text) : ""}</span>
        </Tooltip>
      )
    },
    {
      title: "Tiền tố Mã phiếu (Prefix)",
      dataIndex: "prefix",
      key: "prefix",
      width: 200,
      render: (text) => (
        <Tooltip title={text}>
          <span>{text ? (text.length > 30 ? text.slice(0, 30) + "..." : text) : ""}</span>
        </Tooltip>
      )
    },
    {
      title: "Ghi vào sổ nhật ký",
      dataIndex: "isMapping",
      key: "isMapping",
      width: 100,
      render: (text) => (text ? <Tag color={"success"}>Có</Tag> : <Tag color={"error"}>Không</Tag>)
    },
    {
      title: "Trạng thái",
      dataIndex: "status",
      key: "status",
      width: 100,
      filters: [
        { text: "Hoạt động", value: 1 },
        { text: "Khóa", value: 0 }
      ],
      onFilter: (value, record) => record.status === value,
      render: (text) => (!text ? <Tag color={"error"}>Khóa</Tag> : <Tag color={"success"}>Hoạt động</Tag>)
    },
    {
      title: "Ngày cập nhật gần nhất",
      dataIndex: "updatedAt",
      key: "updatedAt",
      width: 50,
      align: "center",
      render: (text) => dayjs(text).format("DD-MM-YYYY | HH:mm:ss")
    },
    {
      title: "Ngày tạo",
      dataIndex: "createdDate",
      key: "createdDate",
      width: 50,
      align: "center",
      render: (text) => dayjs(text).format("DD-MM-YYYY | HH:mm:ss")
    },
    {
      title: "Hiệu chỉnh",
      dataIndex: "Action",
      key: "Action",
      fixed: "right",
      width: "8%",
      align: "center",
      render: (_, record) => (
        <Space size="middle">
          <Dropdown overlay={menuAction(record)} trigger={["click"]} placement={"bottomCenter"}>
            <SettingOutlined style={{ fontSize: 20 }} />
          </Dropdown>
        </Space>
      )
    }
  ];

  const propsTable: TableProps<AppDTO> = {
    scroll: {
      x: "max-content"
    },
    bordered: true,
    rowKey: (record) => record.id,
    columns: columns.map((item) => ({
      ellipsis: true,
      width: 150,
      align: "left",
      ...item
    })),
    rowSelection: {
      ...rowSelection,
      checkStrictly: true
    },
    loading: LoadingListApp || LoadingActiveListApp,
    dataSource: filteredFields,
    size: "middle",
    pagination: {
      current: pagination.current,
      pageSize: pagination.pageSize,
      total: filteredFields?.length,
      showSizeChanger: true,
      onChange: (current, pageSize) => {
        setPagination({
          current,
          pageSize
        });
      },
      onShowSizeChange: (current, pageSize) => {
        setPagination({
          current,
          pageSize
        });
      },
      showTotal: (total, range) => `${range[0]}-${range[1]} of ${total} apps`
    }
  };

  useEffect(() => {
    if (!LoadingListApp && ListApp) {
      setFilteredFields(ListApp?.listPayload ?? []);
    }
  }, [LoadingListApp, ListApp, search]);

  return (
    <div className={"app"}>
      <ModalContent
        visible={isOpenAddField}
        setVisible={setIsOpenAddField}
        title={id ? "Chỉnh sửa ứng dụng chi tiết" : "Thêm mới ứng dụng chi tiết"}
        width={"1000px"}
      >
        <NewAndUpdateApp setVisible={setIsOpenAddField} id={id} isDetail={true} />
      </ModalContent>

      <DrawerContent
        visible={isOpenAppField}
        onClose={() => setIsOpenAppField(false)}
        title={"Quản lý trường dữ liệu"}
        width={"100%"}
      >
        <NewAndUpdateAppField setVisible={setIsOpenAppField} appId={id} appData={app!} type={AppFieldTypeDTO.Details} />
      </DrawerContent>

      <DrawerContent
        visible={isOpenMappingConfig}
        onClose={() => setIsOpenMappingConfig(false)}
        title={"Cấu hình ánh xạ dữ liệu"}
        width={"100%"}
      >
        <MappingConfig appId={id} />
      </DrawerContent>

      <Row gutter={[24, 0]}>
        <Col xs={24} sm={24} md={24} lg={24} xl={24} className="mb-24">
          <Typography.Title level={2}> Quản lý ứng dụng chi tiết </Typography.Title>
          <Divider />
          <Space
            style={{
              marginBottom: 16
            }}
            wrap
          >
            {showCreate && (
              <Button
                onClick={() => {
                  setIsOpenAddField(true);
                  setId(undefined);
                }}
                icon={<PlusCircleOutlined />}
                type="primary"
              >
                Thêm mới
              </Button>
            )}

            <Popconfirm
              title="Bạn có chắc chắn không ?"
              okText="Có"
              cancelText="Không"
              disabled={!(selectedRowKeys.length > 0)}
              onConfirm={async () => {
                try {
                  const result = await activeListApp({ idsApp: selectedRowKeys as string[] }).unwrap();
                  if (result.success) return setSelectedRowKeys([]);
                } catch (e: any) {
                  await HandleError(e);
                } finally {
                  refetchListAnalyst();
                  refetchListMenuByUser();
                }
              }}
            >
              <Button
                type="default"
                loading={LoadingDeleteApp}
                disabled={selectedRowKeys.length === 0}
                icon={<CheckOutlined />}
                style={{
                  backgroundColor: selectedRowKeys.length === 0 ? "rgba(0, 0, 0, 0.04)" : "#52c41a",
                  borderColor: selectedRowKeys.length === 0 ? "#d9d9d9" : "#52c41a",
                  color: selectedRowKeys.length === 0 ? "rgba(0, 0, 0, 0.25)" : "#fff",
                  boxShadow: selectedRowKeys.length === 0 ? "none" : "0 0 0 2px rgba(82, 196, 26, 0.2)",
                  cursor: selectedRowKeys.length === 0 ? "not-allowed" : "pointer"
                }}
              >
                Kích hoạt {selectedRowKeys.length} mục
              </Button>
            </Popconfirm>
            {showDelete && (
              <Popconfirm
                title="Bạn có chắc chắn không ?"
                okText="Có"
                cancelText="Không"
                disabled={!(selectedRowKeys.length > 0)}
                onConfirm={async () => {
                  try {
                    const result = await deleteApp({ listId: selectedRowKeys as string[] }).unwrap();
                    if (result.success) return setSelectedRowKeys([]);
                  } catch (e: any) {
                    await HandleError(e);
                  } finally {
                    refetchListAnalyst();
                    refetchListMenuByUser();
                  }
                }}
              >
                <Button
                  danger
                  type="primary"
                  loading={LoadingDeleteApp}
                  disabled={!(selectedRowKeys.length > 0)}
                  icon={<DeleteOutlined />}
                >
                  Xóa {selectedRowKeys.length} mục
                </Button>
              </Popconfirm>
            )}
          </Space>
          <Card bordered={false} className="criclebox">
            {/* <Input.Search
              allowClear
              enterButton="Tìm kiếm"
              style={{
                marginBottom: 16
              }}
              onSearch={(value) => {
                setSearch(value);
              }}
            /> */}
            <Table {...propsTable} />
          </Card>
        </Col>
      </Row>
    </div>
  );
};
export const AppDetails = WithErrorBoundaryCustom(_AppDetails);
