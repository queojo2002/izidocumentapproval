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
  Spin,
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
import {
  useActiveListCategoryMutation,
  useDeleteCategoryMutation,
  useGetListCategoriesQuery
} from "~/API/services/Category.service";
import { CategoryDTO } from "~/models/CategoryDTO";
import { HandleError, ModalContent } from "~/package/admin/components";
import WithErrorBoundaryCustom from "~/units/errorBounDary/WithErrorBoundaryCustom";
import { NewAndUpdateCategory } from "../components/NewAndUpdateCategory";
import { NewAndUpdateCategoryItem } from "../components/NewAndUpdateCategoryItem";

const _Category = () => {
  const [id, setId] = useState<string | undefined>(undefined);
  const [search] = useState<string>("");
  const [selectedRowKeys, setSelectedRowKeys] = useState<React.Key[]>([]);
  const [isOpenAddItem, setIsOpenAddItem] = useState<boolean>(false);
  const [isOpenCategoryItem, setIsOpenCategoryItem] = useState<boolean>(false);
  const [, setFilteredItems] = useState<CategoryDTO[]>([]);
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

  // Lấy danh sách Category
  const { data: ListCategory, isLoading: LoadingListCategory } = useGetListCategoriesQuery({
    pageNumber: pagination.current,
    pageSize: pagination.pageSize,
    searchTerm: search
  });

  const [editingCategory, setEditingCategory] = useState<CategoryDTO | undefined>(undefined);
  const [deleteCategory, { isLoading: LoadingDeleteCategory }] = useDeleteCategoryMutation();
  const [activeListCategory, { isLoading: LoadingActiveListCategory }] = useActiveListCategoryMutation();

  const getColumnSearchProps = (dataIndex: string, placeholder: string): ColumnType<CategoryDTO> => ({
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

  const menuAction = (record: CategoryDTO) => (
    <Menu>
      <Menu.Item
        key="1"
        icon={<EditOutlined />}
        onClick={() => {
          setIsOpenAddItem(true);
          setId(record.id);
          setEditingCategory(record);
        }}
      >
        Chỉnh sửa
      </Menu.Item>
      <Menu.Item
        key="2"
        icon={<SettingOutlined />}
        onClick={() => {
          setIsOpenCategoryItem(true);
          setId(record.id);
        }}
      >
        Quản lý dữ liệu
      </Menu.Item>
    </Menu>
  );

  const columns: TableColumnsType<CategoryDTO> = [
    {
      title: "Tên danh mục",
      dataIndex: "categoryName",
      key: "categoryName",
      width: 300,
      ...getColumnSearchProps("categoryName", "Tìm danh mục"),
      render: (text) => (
        <Tooltip title={text}>
          <span>{text ? (text.length > 50 ? text.slice(0, 50) + "..." : text) : ""}</span>
        </Tooltip>
      )
    },
    {
      title: "Mã danh mục",
      dataIndex: "categoryCode",
      key: "categoryCode",
      width: 200,
      ...getColumnSearchProps("categoryCode", "Tìm mã danh mục"),
      render: (text) => (
        <Tooltip title={text}>
          <span>{text ? (text.length > 30 ? text.slice(0, 30) + "..." : text) : ""}</span>
        </Tooltip>
      )
    },
    {
      title: "Mô tả",
      dataIndex: "description",
      key: "description",
      width: 200,
      render: (text) => (
        <Tooltip title={text}>
          <span>{text ? (text.length > 30 ? text.slice(0, 30) + "..." : text) : ""}</span>
        </Tooltip>
      )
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
      width: 120,
      align: "center",
      render: (text) => dayjs(text).format("DD-MM-YYYY | HH:mm:ss")
    },
    {
      title: "Ngày tạo",
      dataIndex: "createdAt",
      key: "createdAt",
      width: 120,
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

  const propsTable: TableProps<CategoryDTO> = {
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
    loading: LoadingListCategory || LoadingActiveListCategory || LoadingDeleteCategory || LoadingDeleteCategory,
    dataSource: ListCategory?.listPayload ?? [],
    size: "middle",
    pagination: {
      current: pagination.current,
      pageSize: pagination.pageSize,
      total: ListCategory?.totalElement || 0,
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
      showTotal: (total, range) => `${range[0]}-${range[1]} of ${total} categories`
    }
  };

  useEffect(() => {
    if (!LoadingListCategory && ListCategory) {
      setFilteredItems(ListCategory?.listPayload ?? []);
    }
  }, [LoadingListCategory, ListCategory, search]);

  return (
    <Spin spinning={LoadingListCategory || LoadingActiveListCategory || LoadingDeleteCategory || LoadingDeleteCategory}>
      <ModalContent
        visible={isOpenAddItem}
        setVisible={setIsOpenAddItem}
        title={id ? "Chỉnh sửa danh mục" : "Thêm mới danh mục"}
        width={"1000px"}
      >
        <NewAndUpdateCategory setVisible={setIsOpenAddItem} id={id} category={editingCategory} />
      </ModalContent>

      <ModalContent
        visible={isOpenCategoryItem}
        setVisible={setIsOpenCategoryItem}
        title={"Quản lý dữ liệu"}
        width={"1400px"}
      >
        <NewAndUpdateCategoryItem setVisible={setIsOpenCategoryItem} categoryId={id} visible={isOpenCategoryItem} />
      </ModalContent>

      <Row gutter={[24, 0]}>
        <Col xs={24} sm={24} md={24} lg={24} xl={24} className="mb-24">
          <Typography.Title level={2}> Quản lý danh mục </Typography.Title>
          <Divider />
          <Space
            style={{
              marginBottom: 16
            }}
            wrap
          >
            <Button
              onClick={() => {
                setIsOpenAddItem(true);
                setId(undefined);
                setEditingCategory(undefined);
              }}
              icon={<PlusCircleOutlined />}
              type="primary"
            >
              Thêm mới
            </Button>

            <Popconfirm
              title="Bạn có chắc chắn muốn kích hoạt các mục đã chọn?"
              okText="Có"
              cancelText="Không"
              disabled={!(selectedRowKeys.length > 0)}
              onConfirm={async () => {
                try {
                  const result = await activeListCategory({ idsCategory: selectedRowKeys as string[] }).unwrap();
                  if (result.success) return setSelectedRowKeys([]);
                } catch (e: any) {
                  await HandleError(e);
                }
              }}
            >
              <Button
                type="default"
                loading={LoadingActiveListCategory}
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

            <Popconfirm
              title="Bạn có chắc chắn muốn xóa các mục đã chọn?"
              okText="Có"
              cancelText="Không"
              disabled={!(selectedRowKeys.length > 0)}
              onConfirm={async () => {
                try {
                  const result = await deleteCategory({ idsCategory: selectedRowKeys as string[] }).unwrap();
                  if (result.success) return setSelectedRowKeys([]);
                } catch (e: any) {
                  await HandleError(e);
                }
              }}
            >
              <Button
                danger
                type="primary"
                loading={LoadingDeleteCategory}
                disabled={!(selectedRowKeys.length > 0)}
                icon={<DeleteOutlined />}
              >
                Xóa {selectedRowKeys.length} mục
              </Button>
            </Popconfirm>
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
    </Spin>
  );
};
export const Category = WithErrorBoundaryCustom(_Category);
