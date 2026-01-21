import { HandleError, ModalContent } from "@admin/components";
import DragAndDropTable from "@admin/components/DragAndDropTable/DragAndDropTable";
import { DeleteOutlined, EditOutlined, PlusCircleOutlined, SettingOutlined } from "@ant-design/icons";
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
  TableProps,
  Tag,
  Tooltip,
  Typography
} from "antd";
import { ColumnsType, FilterValue } from "antd/lib/table/interface";
import React, { useState } from "react";
import { useDeleteDocumentTypeMutation, useGetListDocumentTypeQuery } from "~/API/services/DocumentType.service";
import { useAuditColumns } from "~/hooks/useAuditColumns";
import { DocumentTypeDTO } from "~/models/DocumentTypeDTO";
import WithErrorBoundaryCustom from "~/units/errorBounDary/WithErrorBoundaryCustom";
import { NewAndUpdateDocumentType } from "../components/NewAndUpdateDocumentType";

const _DocumentTypePage = () => {
  const [isOpenModal, setIsOpenModal] = useState<boolean>(false);
  const [id, setId] = useState<string | undefined>(undefined);
  const [filteredInfo, setFilteredInfo] = useState<Record<string, FilterValue | null>>({});
  const [selectedRowKeys, setSelectedRowKeys] = useState<React.Key[]>([]);

  const {
    data: ListDocumentType,
    isLoading: LoadingListDocumentType,
    refetch: RefetchListDocumentType
  } = useGetListDocumentTypeQuery({
    pageSize: 0,
    pageNumber: 0
  });

  const [deleteListDocumentType, { isLoading: LoadingDeleteListDocumentType }] = useDeleteDocumentTypeMutation();

  const handleChange: TableProps<DocumentTypeDTO>["onChange"] = (pagination, filters) => {
    setFilteredInfo(filters);
  };

  const onSelectChange = (newSelectedRowKeys: React.Key[]) => {
    setSelectedRowKeys(newSelectedRowKeys);
  };
  const rowSelection = {
    selectedRowKeys,
    onChange: onSelectChange
  };
  const menuAction = (record: DocumentTypeDTO) => {
    return (
      <Menu>
        <Menu.Item
          key="1"
          icon={<EditOutlined />}
          onClick={() => {
            setId(record.id);
            setIsOpenModal(true);
          }}
        >
          Chỉnh sửa
        </Menu.Item>
      </Menu>
    );
  };

  const auditColumns = useAuditColumns(ListDocumentType?.listPayload || [], filteredInfo);

  const columns: ColumnsType<DocumentTypeDTO> = [
    {
      title: "Tên loại văn bản",
      dataIndex: "name",
      key: "name",
      render: (text) => (
        <Tooltip title={text}>
          <span>{text ? (text.length > 50 ? text.slice(0, 50) + "..." : text) : ""}</span>
        </Tooltip>
      )
    },
    {
      title: "Tên viết tắt",
      dataIndex: "shortName",
      key: "shortName",
      render: (text) => (
        <Tooltip title={text}>
          <span>{text ? (text.length > 50 ? text.slice(0, 50) + "..." : text) : ""}</span>
        </Tooltip>
      )
    },
    {
      title: "Mô tả",
      dataIndex: "description",
      key: "description",
      render: (text) => (
        <Tooltip title={text}>
          <span>{text ? (text.length > 50 ? text.slice(0, 50) + "..." : text) : ""}</span>
        </Tooltip>
      )
    },
    {
      title: "Trạng thái",
      dataIndex: "status",
      key: "status",
      render: (active: boolean) => (
        <span>
          <span>
            {active ? (
              <Tag color="green" style={{ fontWeight: 500 }}>
                Hoạt động
              </Tag>
            ) : (
              <Tag color="red" style={{ fontWeight: 500 }}>
                Ngừng hoạt động
              </Tag>
            )}
          </span>
        </span>
      )
    },
    ...auditColumns,
    {
      title: "Hiệu chỉnh",
      dataIndex: "Action",
      key: "Action",
      fixed: "right",
      render: (_, record) => (
        <Dropdown overlay={menuAction(record)} trigger={["click"]} placement={"bottomCenter"}>
          <SettingOutlined style={{ fontSize: 20 }} />
        </Dropdown>
      ),
      width: "8%"
    }
  ];

  const propsTable: TableProps<DocumentTypeDTO> = {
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
    rowSelection: rowSelection,
    onChange: handleChange,
    dataSource: ListDocumentType?.listPayload,
    loading: LoadingListDocumentType,
    pagination: {
      total: ListDocumentType?.totalElement,
      pageSize: 10,
      showSizeChanger: false,
      showTotal: (total, range) => `${range[0]}-${range[1]} of ${total} items`
    },
    size: "middle"
  };

  return (
    <Spin spinning={LoadingListDocumentType || LoadingDeleteListDocumentType}>
      <ModalContent
        visible={isOpenModal}
        setVisible={setIsOpenModal}
        title={id ? "Chỉnh sửa loại văn bản" : "Thêm mới loại văn bản"}
        width={"600px"}
      >
        <NewAndUpdateDocumentType
          setVisible={setIsOpenModal}
          id={id}
          refetchListDocumentType={RefetchListDocumentType}
        />
      </ModalContent>
      <Row gutter={[24, 0]}>
        <Col xs={24} sm={24} md={24} lg={24} xl={24} className="mb-24">
          <Typography.Title level={2}>Loại văn bản</Typography.Title>
          <Divider />
          <Space
            style={{
              marginBottom: 16
            }}
            wrap
          >
            <Button
              onClick={() => {
                setId(undefined);
                setIsOpenModal(true);
              }}
              icon={<PlusCircleOutlined />}
              type="primary"
            >
              Thêm mới
            </Button>
            <Popconfirm
              title="Bạn có chắc chắn không ?"
              okText="Có"
              cancelText="Không"
              disabled={!(selectedRowKeys.length > 0)}
              onConfirm={async () => {
                try {
                  const result = await deleteListDocumentType({
                    ids: selectedRowKeys as string[]
                  }).unwrap();
                  if (result.success) return setSelectedRowKeys([]);
                } catch (e: any) {
                  await HandleError(e);
                }
              }}
            >
              <Button danger type="primary" disabled={!(selectedRowKeys.length > 0)} icon={<DeleteOutlined />}>
                Xóa {selectedRowKeys.length} mục
              </Button>
            </Popconfirm>
          </Space>
          <Card bordered={false} className="criclebox">
            <DragAndDropTable {...propsTable} />
          </Card>
        </Col>
      </Row>
    </Spin>
  );
};
export const DocumentTypePage = WithErrorBoundaryCustom(_DocumentTypePage);
