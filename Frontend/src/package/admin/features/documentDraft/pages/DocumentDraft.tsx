import { DeleteOutlined, EditOutlined, PlusCircleOutlined, SearchOutlined, SettingOutlined } from "@ant-design/icons";
import {
  Button,
  Card,
  Col,
  Divider,
  Dropdown,
  Menu,
  Modal,
  Popconfirm,
  Row,
  Select,
  Space,
  Spin,
  Table,
  TableColumnsType,
  TableProps,
  Tag,
  Tooltip,
  Typography
} from "antd";
import dayjs from "dayjs";
import React, { useState } from "react";
import {
  useChangeDocumentMutation,
  useDeleteDocumentDraftMutation,
  useGetListAllDocumentDraftQuery
} from "~/API/services/DocumentDraft.service";
import { DocumentDraftDTO } from "~/models/DocumentDraftDTO";
import { HandleError } from "~/package/admin/components";
import { DrawerContent } from "~/package/admin/components/DrawerContent/DrawerContent";
import WithErrorBoundaryCustom from "~/units/errorBounDary/WithErrorBoundaryCustom";
import { UpdateDocumentDraft } from "../components/UpdateDocumentDraft";

const _DocumentDraft = () => {
  const [id, setId] = useState<string | undefined>(undefined);
  const [searchResult] = useState<DocumentDraftDTO[] | null>(null);
  const [selectedRowKeys, setSelectedRowKeys] = useState<React.Key[]>([]);
  const [isOpenAddItem, setIsOpenAddItem] = useState<boolean>(false);
  const [, setIsOpenSearchDocument] = useState<boolean>(false);
  const [isOpenDetail, setIsOpenDetall] = useState<boolean>(false);
  const [isOpenChangeDocument, setIsOpenChangeDocument] = useState<boolean>(false);
  const [type, setType] = useState<string | undefined>(undefined);
  const [pagination, setPagination] = useState({
    current: 1,
    pageSize: 10
  });

  const [ChangeDocument, { isLoading: LoadingChangeDocument }] = useChangeDocumentMutation();

  const onSelectChange = (newSelectedRowKeys: React.Key[]) => {
    setSelectedRowKeys(newSelectedRowKeys);
  };

  const rowSelection = {
    selectedRowKeys,
    onChange: onSelectChange
  };

  // Lấy danh sách Document
  const {
    data: ListDocument,
    isLoading: LoadingListDocument,
    refetch: refetchListDocument
  } = useGetListAllDocumentDraftQuery({
    pageNumber: pagination.current,
    pageSize: pagination.pageSize
  });
  const dataSource = searchResult ? searchResult : ListDocument?.listPayload ?? [];
  const [editingDocument, setEditingDocument] = useState<DocumentDraftDTO | undefined>(undefined);
  const [deleteDocument, { isLoading: LoadingDeleteDocument }] = useDeleteDocumentDraftMutation();
  const menuAction = (record: DocumentDraftDTO) => (
    <Menu>
      <Menu.Item
        key="1"
        icon={<EditOutlined />}
        onClick={() => {
          setIsOpenAddItem(true);
          setId(record.id);
          setEditingDocument(record);
        }}
      >
        Chỉnh sửa
      </Menu.Item>
      <Menu.Item
        key="2"
        icon={<EditOutlined />}
        onClick={() => {
          setIsOpenChangeDocument(true);
          setId(record.id);
        }}
      >
        Chuyển tài liệu
      </Menu.Item>
    </Menu>
  );
  const handleChangeDocument = async (value: string) => {
    try {
      await ChangeDocument({ id: id!, type: value }).unwrap();
    } catch (error: any) {
      await HandleError(error);
    } finally {
      refetchListDocument();
      setIsOpenChangeDocument(false);
    }
  };

  const columns: TableColumnsType<DocumentDraftDTO> = [
    {
      title: "Số tham chiếu",
      dataIndex: "referenceNumber",
      key: "referenceNumber",
      width: 200,
      render: (_, record) => (
        <div
          style={{
            whiteSpace: "break-spaces",
            width: "100%"
          }}
        >
          <Typography.Link
            strong
            style={{ color: "#1677ff" }}
            onClick={() => {
              setId(record.id);
              setIsOpenDetall(true);
              setEditingDocument(record);
            }}
          >
            {record.referenceNumber}
          </Typography.Link>
        </div>
      )
    },
    {
      title: "Tên",
      dataIndex: "name",
      key: "name",
      width: 200,
      render: (text) => (
        <Tooltip title={text}>
          <span>{text ? (text.length > 30 ? text.slice(0, 30) + "..." : text) : ""}</span>
        </Tooltip>
      )
    },
    {
      title: "Ngày văn bản",
      dataIndex: "documentDate",
      key: "documentDate",
      width: 120,
      align: "center",
      render: (text) => dayjs(text).format("DD-MM-YYYY")
    },
    {
      title: "Ngày đến",
      dataIndex: "arrivalDate",
      key: "arrivalDate",
      width: 120,
      align: "center",
      render: (text) => dayjs(text).format("DD-MM-YYYY")
    },
    {
      title: "Trạng thái",
      dataIndex: "status",
      key: "status",
      width: 100,
      render: (status: string) => {
        let color = "default";

        switch (status) {
          case "Completed":
            color = "green";
            break;
          case "Final":
            color = "green";
            break;
          case "Rejected":
            color = "red";
            break;
          case "Request To Change":
            color = "orange";
            break;
          case "New":
            color = "blue";
            break;
          default:
            color = "yellow";
            break;
        }

        return <Tag color={color}>{status}</Tag>;
      }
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

  const propsTable: TableProps<DocumentDraftDTO> = {
    scroll: {
      x: "max-content"
    },
    bordered: true,
    rowKey: (record) => record.id,
    columns: columns.map((item) => ({
      ellipsis: true,
      width: 150,
      ...item
    })),
    rowSelection: {
      ...rowSelection,
      checkStrictly: true
    },
    loading: LoadingListDocument,
    dataSource: dataSource,
    size: "middle",
    pagination: {
      current: pagination.current,
      pageSize: pagination.pageSize,
      total: searchResult ? searchResult.length : ListDocument?.totalElement ?? 0,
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
      showTotal: (total, range) => `${range[0]}-${range[1]} of ${total} Văn bản`
    }
  };

  return (
    <Spin spinning={LoadingListDocument || LoadingChangeDocument || LoadingDeleteDocument}>
      <DrawerContent
        open={isOpenAddItem}
        onClose={() => setIsOpenAddItem(false)}
        title={id ? "Chỉnh sửa văn bản" : "Thêm mới văn bản"}
        width={"1400px"}
      >
        <UpdateDocumentDraft
          setVisible={setIsOpenAddItem}
          id={id}
          document={editingDocument}
          refetch={refetchListDocument}
        />
      </DrawerContent>
      <Modal
        title="Chọn loại văn bản"
        open={isOpenChangeDocument}
        onOk={() => {
          if (!type) return;
          handleChangeDocument(type);
        }}
        onCancel={() => setIsOpenChangeDocument(false)}
        okText="Xác nhận"
        cancelText="Hủy"
      >
        <Select
          value={type}
          style={{ width: "100%" }}
          placeholder="Chọn loại văn bản"
          onChange={(value) => setType(value)}
          options={[
            { label: "Văn bản đi", value: "VanBanDi" },
            { label: "Văn bản đến", value: "VanBanDen" },
            { label: "Văn bản nội bộ", value: "VanBanNoiBo" }
          ]}
        />
      </Modal>

      <DrawerContent
        open={isOpenDetail}
        onClose={() => setIsOpenDetall(false)}
        title={editingDocument?.referenceNumber ?? ""}
        width={"1400px"}
      >
        {/* <DocumentDetailInternal
          setVisible={setIsOpenDetall}
          document={editingDocument}
          id={id}
          requestedUserIds={editingDocument?.requestedUserIds ?? ""}
        /> */}
      </DrawerContent>
      {/* <ModalContent
        visible={isOpenSearchDocument}
        setVisible={setIsOpenSearchDocument}
        title={"Tìm kiếm văn bản"}
        width={"700px"}
      >
        <SearchDocument
          setVisible={setIsOpenSearchDocument}
          onSearchResult={(res) => setSearchResult(res.payload)}
          type={2}
        />
      </ModalContent> */}
      <Row gutter={[24, 0]}>
        <Col xs={24} sm={24} md={24} lg={24} xl={24} className="mb-24">
          <Typography.Title level={2}>{"Tiếp nhận văn bản"}</Typography.Title>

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
                setEditingDocument(undefined);
              }}
              icon={<PlusCircleOutlined />}
              type="primary"
            >
              Thêm mới
            </Button>

            <Popconfirm
              title="Bạn có chắc chắn muốn xóa các mục đã chọn?"
              okText="Có"
              cancelText="Không"
              disabled={!(selectedRowKeys.length > 0)}
              onConfirm={async () => {
                try {
                  const result = await deleteDocument({ idsDocument: selectedRowKeys as string[] }).unwrap();
                  if (result.success) return setSelectedRowKeys([]);
                } catch (e: any) {
                  await HandleError(e);
                }
              }}
            >
              <Button
                danger
                type="primary"
                loading={LoadingDeleteDocument}
                disabled={!(selectedRowKeys.length > 0)}
                icon={<DeleteOutlined />}
              >
                Xóa {selectedRowKeys.length} mục
              </Button>
            </Popconfirm>
            <Button
              onClick={() => {
                setIsOpenSearchDocument(true);
              }}
              icon={<SearchOutlined />}
              type="primary"
            >
              Tìm kiếm
            </Button>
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
export const DocumentDraft = WithErrorBoundaryCustom(_DocumentDraft);
