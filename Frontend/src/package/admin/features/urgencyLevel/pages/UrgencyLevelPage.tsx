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
import { useDeleteUrgencyLevelMutation, useGetListUrgencyLevelQuery } from "~/API/services/UrgencyLevel.service";
import { useAuditColumns } from "~/hooks/useAuditColumns";
import { UrgencyLevelDTO } from "~/models/UrgencyLevelDTO";
import { NewAndUpdateUrgencyLevel } from "~/package/admin/features/urgencyLevel";
import WithErrorBoundaryCustom from "~/units/errorBounDary/WithErrorBoundaryCustom";

const _UrgencyLevelPage = () => {
  const [isOpenModal, setIsOpenModal] = useState<boolean>(false);
  const [id, setId] = useState<string | undefined>(undefined);
  const [filteredInfo, setFilteredInfo] = useState<Record<string, FilterValue | null>>({});
  const [selectedRowKeys, setSelectedRowKeys] = useState<React.Key[]>([]);

  const {
    data: ListUrgencyLevel,
    isLoading: LoadingListUrgencyLevel,
    refetch: RefetchListUrgencyLevel
  } = useGetListUrgencyLevelQuery({
    pageSize: 0,
    pageNumber: 0
  });

  const [deleteListUrgencyLevel, { isLoading: LoadingDeleteListUrgencyLevel }] = useDeleteUrgencyLevelMutation();

  const handleChange: TableProps<UrgencyLevelDTO>["onChange"] = (pagination, filters) => {
    setFilteredInfo(filters);
  };

  const onSelectChange = (newSelectedRowKeys: React.Key[]) => {
    setSelectedRowKeys(newSelectedRowKeys);
  };
  const rowSelection = {
    selectedRowKeys,
    onChange: onSelectChange
  };
  const menuAction = (record: UrgencyLevelDTO) => {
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

  const auditColumns = useAuditColumns(ListUrgencyLevel?.listPayload || [], filteredInfo);

  const columns: ColumnsType<UrgencyLevelDTO> = [
    {
      title: "Tên mức độ khẩn",
      dataIndex: "name",
      key: "name",
      render: (text) => (
        <Tooltip title={text}>
          <span>{text ? (text.length > 50 ? text.slice(0, 50) + "..." : text) : ""}</span>
        </Tooltip>
      )
    },
    {
      title: "Ký hiệu",
      dataIndex: "code",
      key: "code",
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
      render: (active: boolean) =>
        active ? <Tag color="green">Hoạt động</Tag> : <Tag color="red">Ngừng hoạt động</Tag>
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

  const propsTable: TableProps<UrgencyLevelDTO> = {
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
    dataSource: ListUrgencyLevel?.listPayload,
    loading: LoadingListUrgencyLevel,
    pagination: {
      total: ListUrgencyLevel?.totalElement,
      pageSize: 10,
      showSizeChanger: false,
      showTotal: (total, range) => `${range[0]}-${range[1]} of ${total} items`
    },
    size: "middle"
  };

  return (
    <Spin spinning={LoadingListUrgencyLevel || LoadingDeleteListUrgencyLevel}>
      <ModalContent
        visible={isOpenModal}
        setVisible={setIsOpenModal}
        title={id ? "Chỉnh sửa mức độ khẩn" : "Thêm mới mức độ khẩn"}
        width={"600px"}
      >
        <NewAndUpdateUrgencyLevel
          setVisible={setIsOpenModal}
          id={id}
          refetchListUrgencyLevel={RefetchListUrgencyLevel}
        />
      </ModalContent>
      <Row gutter={[24, 0]}>
        <Col xs={24} sm={24} md={24} lg={24} xl={24} className="mb-24">
          <Typography.Title level={2}>Mức độ khẩn</Typography.Title>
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
                  const result = await deleteListUrgencyLevel({
                    ids: selectedRowKeys as string[]
                  }).unwrap();
                  if (result.success) return setSelectedRowKeys([]);
                } catch (e: any) {
                  await HandleError(e);
                } finally {
                  RefetchListUrgencyLevel();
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
export const UrgencyLevelPage = WithErrorBoundaryCustom(_UrgencyLevelPage);
