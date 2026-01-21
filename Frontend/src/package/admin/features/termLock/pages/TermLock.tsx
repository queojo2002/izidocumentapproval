import { HandleError, ModalContent } from "@admin/components";
import DragAndDropTable from "@admin/components/DragAndDropTable/DragAndDropTable";
import { DeleteOutlined, EditOutlined, PlusCircleOutlined, SettingOutlined } from "@ant-design/icons";
import { useDeleteTermLockMutation, useGetListTermLockQuery } from "@API/services/TermLock.service";
import { TermLockDTO } from "@models/TermLockDTO";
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
  TableProps,
  Tooltip,
  Typography
} from "antd";
import { ColumnsType, FilterValue } from "antd/lib/table/interface";
import dayjs from "dayjs";
import React, { useState } from "react";
import { useAuditColumns } from "~/hooks/useAuditColumns";
import WithErrorBoundaryCustom from "~/units/errorBounDary/WithErrorBoundaryCustom";
import { NewAndUpdateTermLock } from "../components/NewAndUpdateTermLock";

const _TermLock = () => {
  const [isOpenModal, setIsOpenModal] = useState<boolean>(false);
  const [id, setId] = useState<string | undefined>(undefined);
  const [editingTermLock, setEditingTermLock] = useState<TermLockDTO | undefined>(undefined);
  const [selectedRowKeys, setSelectedRowKeys] = useState<React.Key[]>([]);
  const [filteredInfo, setFilteredInfo] = useState<Record<string, FilterValue | null>>({});

  const { data: ListTermLock, isLoading: LoadingListTermLock } = useGetListTermLockQuery({
    pageSize: 0,
    pageNumber: 0
  });
  const [deleteListTermLock, { isLoading: isLoadingDeleteListTermLock }] = useDeleteTermLockMutation();

  const handleChange: TableProps<TermLockDTO>["onChange"] = (pagination, filters) => {
    setFilteredInfo(filters);
  };
  const onSelectChange = (newSelectedRowKeys: React.Key[]) => {
    setSelectedRowKeys(newSelectedRowKeys);
  };
  const rowSelection = {
    selectedRowKeys,
    onChange: onSelectChange
  };
  const menuAction = (record: TermLockDTO) => {
    return (
      <Menu>
        <Menu.Item
          key="1"
          icon={<EditOutlined />}
          onClick={() => {
            setId(record.id);
            setIsOpenModal(true);
            setEditingTermLock(record);
          }}
        >
          Chỉnh sửa
        </Menu.Item>
      </Menu>
    );
  };

  const auditColumns = useAuditColumns(ListTermLock?.listPayload || [], filteredInfo);

  const columns: ColumnsType<TermLockDTO> = [
    {
      title: "Tên",
      dataIndex: "name",
      key: "name",
      render: (text) => (
        <Tooltip title={text}>
          <span>{text ? (text.length > 50 ? text.slice(0, 50) + "..." : text) : ""}</span>
        </Tooltip>
      )
    },
    {
      title: "Mô tả",
      dataIndex: "description",
      key: "description"
    },
    {
      title: "Ngày giờ bắt đầu",
      dataIndex: "fromDate",
      key: "fromDate",
      filters: ListTermLock?.listPayload?.map((item) => ({
        text: dayjs(item.fromDate).format("DD-MM-YYYY HH:mm"),
        value: dayjs(item.fromDate).format("DD-MM-YYYY HH:mm")
      })),
      filteredValue: filteredInfo?.fromDate || null,
      filterSearch: true,
      onFilter: (value: any, record) => record.fromDate.toString().startsWith(value),
      render: (text) => dayjs(text).format("DD-MM-YYYY HH:mm")
    },
    {
      title: "Ngày giờ kết thúc",
      dataIndex: "toDate",
      key: "toDate",
      filters: ListTermLock?.listPayload?.map((item) => ({
        text: dayjs(item.toDate).format("DD-MM-YYYY HH:mm"),
        value: dayjs(item.toDate).format("DD-MM-YYYY HH:mm")
      })),
      filteredValue: filteredInfo?.toDate || null,
      filterSearch: true,
      onFilter: (value: any, record) => record.toDate.toString().startsWith(value),
      render: (text) => dayjs(text).format("DD-MM-YYYY HH:mm")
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
  const propsTable: TableProps<TermLockDTO> = {
    scroll: {
      x: 800
    },
    bordered: true,
    rowKey: (record) => record.id,
    columns: columns.map((item) => ({
      ellipsis: true,
      with: 150,
      ...item
    })),
    rowSelection: rowSelection,
    dataSource: ListTermLock?.listPayload,
    onChange: handleChange,
    loading: LoadingListTermLock,
    pagination: {
      total: ListTermLock?.totalElement,
      pageSize: 10,
      showSizeChanger: false,
      showTotal: (total, range) => `${range[0]}-${range[1]} of ${total} items`
    },
    size: "middle"
  };

  return (
    <div className={"unit"}>
      <ModalContent
        visible={isOpenModal}
        setVisible={setIsOpenModal}
        title={id ? "Chỉnh sửa" : "Thêm mới"}
        width={"600px"}
      >
        <NewAndUpdateTermLock setVisible={setIsOpenModal} id={id} TermLock={editingTermLock} />
      </ModalContent>
      <Row gutter={[24, 0]}>
        <Col xs={24} sm={24} md={24} lg={24} xl={24} className="mb-24">
          <Typography.Title level={2}>Kỳ kế toán</Typography.Title>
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
                setEditingTermLock(undefined);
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
                  const result = await deleteListTermLock({ idsTermLock: selectedRowKeys as string[] }).unwrap();
                  if (result.success) return setSelectedRowKeys([]);
                } catch (e: any) {
                  await HandleError(e);
                }
              }}
            >
              <Button
                danger
                type="primary"
                loading={isLoadingDeleteListTermLock}
                disabled={!(selectedRowKeys.length > 0)}
                icon={<DeleteOutlined />}
              >
                Xóa {selectedRowKeys.length} mục
              </Button>
            </Popconfirm>
          </Space>
          <Card bordered={false} className="criclebox">
            <DragAndDropTable {...propsTable} />
          </Card>
        </Col>
      </Row>
    </div>
  );
};
export const TermLock = WithErrorBoundaryCustom(_TermLock);
