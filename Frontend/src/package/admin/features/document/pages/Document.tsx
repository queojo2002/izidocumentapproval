import {
  DeleteOutlined,
  EditOutlined,
  FileExcelOutlined,
  FilePdfOutlined,
  FileWordOutlined,
  HistoryOutlined,
  PlusCircleOutlined,
  SettingOutlined
} from "@ant-design/icons";
import { Icon } from "@iconify/react";
import {
  Button,
  Card,
  Col,
  Divider,
  Dropdown,
  Menu,
  Popconfirm,
  Row,
  Space,
  Spin,
  Table,
  TableColumnsType,
  TableProps,
  Tooltip,
  Typography
} from "antd";
import dayjs from "dayjs";
import React, { useEffect, useState } from "react";
import {
  GetFileDocumentsOutgoing,
  useDeleteDocumentsOutgoingTextMutation,
  useGetListDocumentOutgoingTextQuery
} from "~/API/services/DocumentsOutgoingText.service";
import { useGetUserQuery } from "~/API/services/UserApis.service";
import { DocumentsOutgoingTextDTO } from "~/models/documentsOutgoingTextDTO";
import { WorkflowDocumentDTO } from "~/models/WorkflowDocumentDTO";
import { HandleError, ModalContent } from "~/package/admin/components";
import { DrawerContent } from "~/package/admin/components/DrawerContent/DrawerContent";
import { WorkFlowHistory } from "~/package/admin/components/WorkFlowOverallDocument/WorkFlowHistory";
import { ACTION_ITEM } from "~/units/constants";
import WithErrorBoundaryCustom from "~/units/errorBounDary/WithErrorBoundaryCustom";
import { DocumentDetail } from "../components/DocumentDetail";
import { OutgoingText } from "../components/OutgoingText";
import { SearchDocument } from "../components/SearchDocument";
interface DocumentProps {
  type?: number;
}
const _Document = ({ type }: DocumentProps) => {
  const [id, setId] = useState<string | undefined>(undefined);
  const [referenceNumber, setReferenceNumber] = useState<string | undefined>(undefined);
  const [openExportModal, setOpenExportModal] = useState(false);
  const [loadingExport, setLoadingExport] = useState(false);
  const [selectedRowKeys, setSelectedRowKeys] = useState<React.Key[]>([]);
  const [isOpenAddItem, setIsOpenAddItem] = useState<boolean>(false);
  const [isOpenSearchDocument, setIsOpenSearchDocument] = useState<boolean>(false);
  const [isOpenDetail, setIsOpenDetall] = useState<boolean>(false);
  const [searchResult, setSearchResult] = useState<DocumentsOutgoingTextDTO[] | null>(null);
  const [action, setAction] = useState<number | null>(null);
  const [openWorkflowHistory, setOpenWorkflowHistory] = useState(false);
  const [selectedWorkflow, setSelectedWorkflow] = useState<WorkflowDocumentDTO | undefined>();
  const onSelectChange = (newSelectedRowKeys: React.Key[]) => {
    setSelectedRowKeys(newSelectedRowKeys);
  };

  const rowSelection = {
    selectedRowKeys,
    onChange: onSelectChange
  };
  const { data: userCurrent } = useGetUserQuery({ fetch: false });

  const {
    data: ListDocumentOutgoingText,
    isLoading: LoadingListDocumentOutgoingText,
    refetch
  } = useGetListDocumentOutgoingTextQuery({
    pageNumber: 0,
    pageSize: 0
  });

  const [editingDocument, setEditingDocument] = useState<DocumentsOutgoingTextDTO | undefined>(undefined);
  const [deleteDocument, { isLoading: LoadingDeleteDocument }] = useDeleteDocumentsOutgoingTextMutation();
  const dataSource = searchResult ? searchResult : ListDocumentOutgoingText?.listPayload ?? [];

  const handleExport = async (id: string | undefined, type: "word" | "pdf" | "excel", no: string | undefined) => {
    try {
      setLoadingExport(true);
      const res = await GetFileDocumentsOutgoing(id!, type);
      const data = res?.data as Blob;
      const file = new Blob([data]);
      const a = document.createElement("a");
      a.href = window.URL.createObjectURL(file);
      if (type == "pdf") a.download = `${no}.pdf`;
      else a.download = `${no}.docx`;
      a.click();
    } catch (error: any) {
      await HandleError(error);
    } finally {
      setLoadingExport(false);
    }
  };

  const menuAction = (record: any) => {
    let isDisabled = false;

    const currentUserId = userCurrent?.payload?.data?.id;
    const isAdmin = userCurrent?.payload?.isAdmin;
    const wf = record.workflowDocumentInstances;

    if (!wf) {
      isDisabled = !(record.createdById === currentUserId || isAdmin);
    } else if (wf?.isRequestToChange) {
      isDisabled = wf?.userId !== currentUserId;
    } else if (wf?.isCompleted === true) {
      isDisabled = !(record.createdById === currentUserId || isAdmin);
    } else {
      isDisabled = true;
    }
    return (
      <Menu>
        <Menu.Item
          disabled={isDisabled}
          key="1"
          icon={<EditOutlined />}
          // disabled={record.status !== "New" && record.status !== "Request To Change"}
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
          icon={<HistoryOutlined />}
          onClick={() => {
            setId(record.id);
            // setEditingDocument(record);
            setSelectedWorkflow(record.workflowDocumentInstances);
            setOpenWorkflowHistory(true);
          }}
        >
          Lịch sử
        </Menu.Item>

        <Menu.Item
          onClick={() => {
            setId(record.id);
            setReferenceNumber(record.referenceNumber);
            setOpenExportModal(true);
          }}
          icon={<FileExcelOutlined />}
        >
          Xuất dữ liệu
        </Menu.Item>
      </Menu>
    );
  };

  const columns: TableColumnsType<DocumentsOutgoingTextDTO> = [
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
              setAction(ACTION_ITEM.SEEN_DETAIL);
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
      render: (text) => (text ? dayjs(text).format("DD-MM-YYYY") : "")
    },
    {
      title: "Ngày phát hành",
      dataIndex: "arrivalDate",
      key: "arrivalDate",
      width: 120,
      align: "center",
      render: (text) => dayjs(text).format("DD-MM-YYYY")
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

  const propsTable: TableProps<DocumentsOutgoingTextDTO> = {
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
    loading: LoadingListDocumentOutgoingText,
    dataSource: dataSource,
    size: "middle",
    pagination: {
      total: searchResult ? searchResult?.length : ListDocumentOutgoingText?.totalElement ?? 0,
      pageSize: 10,
      showSizeChanger: false,
      showTotal: (total, range) => `${range[0]}-${range[1]} of ${total} items`
    }
  };

  useEffect(() => {
    setSearchResult(null);
    setSelectedRowKeys([]);
  }, [type]);

  return (
    <Spin spinning={LoadingListDocumentOutgoingText || LoadingDeleteDocument || loadingExport}>
      <DrawerContent
        open={isOpenAddItem}
        onClose={() => setIsOpenAddItem(false)}
        title={id ? "Chỉnh sửa văn bản đi" : "Thêm mới văn bản đi"}
        width={"100%"}
        style={{ background: "#f0f2f5" }}
        bodyStyle={{
          paddingTop: 1
        }}
      >
        <OutgoingText setVisible={setIsOpenAddItem} id={id} document={editingDocument} refetch={refetch} />
      </DrawerContent>

      <DrawerContent
        open={isOpenDetail}
        onClose={() => setIsOpenDetall(false)}
        title={editingDocument?.referenceNumber ?? ""}
        width={"100%"}
      >
        <DocumentDetail
          visible={isOpenDetail}
          setVisible={setIsOpenDetall}
          document={editingDocument}
          id={id}
          refetch={refetch}
          action={action}
        />
      </DrawerContent>

      <DrawerContent
        visible={isOpenSearchDocument}
        onClose={() => {
          setIsOpenSearchDocument(false);
        }}
        title={"Tìm kiếm văn bản"}
        width={"700px"}
      >
        <SearchDocument
          setVisible={setIsOpenSearchDocument}
          onSearchResult={(res) => {
            setSearchResult(res.listPayload);
          }}
          type={1}
        />
      </DrawerContent>
      <ModalContent
        title="Chọn định dạng xuất"
        visible={openExportModal}
        setVisible={setOpenExportModal}
        width={"300px"}
      >
        <div style={{ display: "flex", flexDirection: "column", gap: 10 }}>
          <Button
            icon={<FileWordOutlined />}
            onClick={() => {
              handleExport(id, "word", referenceNumber);
            }}
          >
            Xuất Word
          </Button>

          <Button icon={<FilePdfOutlined />} onClick={() => handleExport(id, "pdf", referenceNumber)} danger>
            Xuất PDF
          </Button>
        </div>
      </ModalContent>

      <ModalContent title="Nhật ký hoạt động" visible={openWorkflowHistory} setVisible={setOpenWorkflowHistory}>
        <WorkFlowHistory workFlowInstance={selectedWorkflow} itemId={id!} />
      </ModalContent>
      <Row gutter={[24, 0]}>
        <Col xs={24} sm={24} md={24} lg={24} xl={24} className="mb-24">
          <Typography.Title level={2}>
            {type === 2 ? "Văn bản nội bộ" : type === 1 ? "Văn bản đi" : "Văn bản đến"}
          </Typography.Title>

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
            <Button
              onClick={() => {
                setIsOpenSearchDocument(true);
              }}
              type="default"
              icon={<Icon icon="mdi:magnify" />}
            >
              Tìm kiếm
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
          </Space>
          <Card bordered={false} className="criclebox">
            <Table {...propsTable} />
          </Card>
        </Col>
      </Row>
    </Spin>
  );
};

export const Document = WithErrorBoundaryCustom(_Document);
