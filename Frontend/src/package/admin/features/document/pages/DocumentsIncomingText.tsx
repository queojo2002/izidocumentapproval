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
  Tag,
  Tooltip,
  Typography
} from "antd";
import dayjs from "dayjs";
import React, { useEffect, useState } from "react";
import {
  GetFileDocumentsIncoming,
  useDeleteDocumentMutation,
  useGetListDocumentIncomingTextQuery
} from "~/API/services/Document.service";
import { useGetUserQuery } from "~/API/services/UserApis.service";
import { DocumentDTO } from "~/models/documentDTO";
import { WorkflowDocumentDTO } from "~/models/WorkflowDocumentDTO";
import { HandleError, ModalContent } from "~/package/admin/components";
import { DrawerContent } from "~/package/admin/components/DrawerContent/DrawerContent";
import { WorkFlowHistory } from "~/package/admin/components/WorkFlowOverallDocument/WorkFlowHistory";
import { ACTION_ITEM } from "~/units/constants";
import WithErrorBoundaryCustom from "~/units/errorBounDary/WithErrorBoundaryCustom";
import { DocumentDetailIncoming } from "../components/DocumentDetailIncoming";
import { IncomingText } from "../components/IncomingText";
import { SearchDocument } from "../components/SearchDocument";
interface DocumentProps {
  type?: number;
}
const _DocumentsIncomingText = ({ type }: DocumentProps) => {
  const [id, setId] = useState<string | undefined>(undefined);
  const [referenceNumber, setReferenceNumber] = useState<string | undefined>(undefined);
  const [openExportModal, setOpenExportModal] = useState(false);
  const [loadingExport, setLoadingExport] = useState(false);
  const [selectedRowKeys, setSelectedRowKeys] = useState<React.Key[]>([]);
  const [isOpenAddItem, setIsOpenAddItem] = useState<boolean>(false);
  const [isOpenSearchDocument, setIsOpenSearchDocument] = useState<boolean>(false);
  const [isOpenDetail, setIsOpenDetail] = useState<boolean>(false);
  const [action, setAction] = useState<number | null>(null);
  const [openWorkflowHistory, setOpenWorkflowHistory] = useState(false);
  const [selectedWorkflow, setSelectedWorkflow] = useState<WorkflowDocumentDTO | undefined>();
  const [searchResult, setSearchResult] = useState<DocumentDTO[] | null>(null);
  const [pagination] = useState({
    current: 0,
    pageSize: 0
  });

  const { data: userCurrent } = useGetUserQuery({ fetch: false });

  const {
    data: ListDocumentIncomingText,
    isLoading: LoadingListDocumentIncomingText,
    refetch
  } = useGetListDocumentIncomingTextQuery({
    pageNumber: pagination.current,
    pageSize: pagination.pageSize
  });

  const [editingDocument, setEditingDocument] = useState<DocumentDTO | undefined>(undefined);
  const [deleteDocument, { isLoading: LoadingDeleteDocument }] = useDeleteDocumentMutation();
  const dataSource = searchResult ? searchResult : ListDocumentIncomingText?.listPayload ?? [];
  const onSelectChange = (newSelectedRowKeys: React.Key[]) => {
    setSelectedRowKeys(newSelectedRowKeys);
  };

  const rowSelection = {
    selectedRowKeys,
    onChange: onSelectChange
  };

  const handleExport = async (id: string | undefined, type: "word" | "pdf" | "excel", no: string | undefined) => {
    try {
      setLoadingExport(true);
      const res = await GetFileDocumentsIncoming(id!, type);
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
    } else if (wf?.isCompleted) {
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
            // setIsOpenAddItem(true);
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

  const columns: TableColumnsType<DocumentDTO> = [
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
              setIsOpenDetail(true);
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
      title: "Ngày đến",
      dataIndex: "arrivalDate",
      key: "arrivalDate",
      width: 120,
      align: "center",
      render: (text) => (text ? dayjs(text).format("DD-MM-YYYY") : "")
    },
    {
      title: "Trạng thái",
      dataIndex: "status",
      key: "status",
      width: "8%",
      align: "center",
      fixed: "right",
      render: (_: any, record: any) => {
        let color = "";
        let text = "";

        switch (record?.status) {
          case "1":
            color = "red";
            text = "Chưa xử lý";
            break;
          case null:
            color = "red";
            text = "Chưa xử lý";
            break;
          case "2":
            color = "orange";
            text = "Đang xử lý";
            break;
          case "3":
            color = "green";
            text = "Đã xử lý";
            break;
          default:
            color = "default";
            text = "Không xác định";
            break;
        }

        return <Tag color={color}>{text}</Tag>;
      }
    },
    {
      title: "Hiệu chỉnh",
      dataIndex: "Action",
      key: "Action",
      fixed: "right",
      width: "5%",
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

  const propsTable: TableProps<DocumentDTO> = {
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
    loading: LoadingListDocumentIncomingText,
    dataSource: dataSource,
    size: "middle",
    pagination: {
      total: searchResult ? searchResult.length : ListDocumentIncomingText?.totalElement ?? 0,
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
    <Spin spinning={LoadingListDocumentIncomingText || loadingExport}>
      <DrawerContent
        open={isOpenAddItem}
        onClose={() => setIsOpenAddItem(false)}
        title={id ? "Chỉnh sửa văn bản đến" : "Thêm mới văn bản đến"}
        width={"100%"}
        style={{ background: "#f0f2f5" }}
        bodyStyle={{
          paddingTop: 1
        }}
      >
        <IncomingText setVisible={setIsOpenAddItem} id={id} document={editingDocument} refetch={refetch} />
      </DrawerContent>

      <DrawerContent
        open={isOpenDetail}
        onClose={() => setIsOpenDetail(false)}
        title={editingDocument?.referenceNumber ?? ""}
        width={"100%"}
      >
        <DocumentDetailIncoming
          setVisible={setIsOpenDetail}
          visible={isOpenDetail}
          document={editingDocument}
          refetchIncomingText={refetch}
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
          type={0}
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
          <Typography.Title level={2}>{"Văn bản đến"}</Typography.Title>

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
export const DocumentsIncomingText = WithErrorBoundaryCustom(_DocumentsIncomingText);
