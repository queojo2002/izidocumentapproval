import { HandleError, ModalContent } from "@admin/components";
import DragAndDropTable from "@admin/components/DragAndDropTable/DragAndDropTable";
import { DeleteOutlined, EditOutlined, PlusCircleOutlined, SettingOutlined } from "@ant-design/icons";
import { useDeleteVatRateMutation, useGetListVatRateQuery } from "@API/services/VatRate.service";
import { VatRateDTO } from "@models/VatRateDTO";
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
import { NewAndUpdateVatRate } from "~/package/admin/features/vatRate";
import WithErrorBoundaryCustom from "~/units/errorBounDary/WithErrorBoundaryCustom";

const _VatRate = () => {
  const [isOpenModal, setIsOpenModal] = useState<boolean>(false);
  const [id, setId] = useState<string | undefined>(undefined);
  const [editingVatRate, setEditingVatRate] = useState<VatRateDTO | undefined>(undefined);
  const [filteredInfo, setFilteredInfo] = useState<Record<string, FilterValue | null>>({});
  const [selectedRowKeys, setSelectedRowKeys] = useState<React.Key[]>([]);

  const { data: ListVatRate, isLoading: LoadingListVatRate } = useGetListVatRateQuery({ pageSize: 0, pageNumber: 0 });
  const [deleteListVatRate, { isLoading: isLoadingDeleteListVatRate }] = useDeleteVatRateMutation();

  const handleChange: TableProps<VatRateDTO>["onChange"] = (pagination, filters) => {
    setFilteredInfo(filters);
  };

  const onSelectChange = (newSelectedRowKeys: React.Key[]) => {
    setSelectedRowKeys(newSelectedRowKeys);
  };
  const rowSelection = {
    selectedRowKeys,
    onChange: onSelectChange
  };
  const menuAction = (record: VatRateDTO) => {
    return (
      <Menu>
        <Menu.Item
          key="1"
          icon={<EditOutlined />}
          onClick={() => {
            setId(record.id);
            setIsOpenModal(true);
            setEditingVatRate(record);
          }}
        >
          Chỉnh sửa
        </Menu.Item>
      </Menu>
    );
  };

  // const auditColumns = useAuditColumns(ListVatRate?.listPayload || [], filteredInfo);

  const columns: ColumnsType<VatRateDTO> = [
    {
      title: "Mã",
      dataIndex: "code",
      key: "code"
    },
    {
      title: "Tỷ lệ",
      dataIndex: "rate",
      key: "rate",
      render: (text) => (
        <Tooltip title={text}>
          <span>
            {text !== null && text !== undefined
              ? text.toString().length > 50
                ? text.toString().slice(0, 50) + "..."
                : text
              : ""}
          </span>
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
      title: "Đã tạo",
      dataIndex: "created",
      key: "created",
      align: "center",
      filters: Array.from(
        new Set((ListVatRate?.listPayload || []).map((item) => dayjs(item.created).format("DD-MM-YYYY HH:mm")))
      ).map((dateStr) => ({
        text: dateStr,
        value: dateStr
      })),
      filteredValue: filteredInfo?.created || null,
      filterSearch: true,
      onFilter: (value: any, record) => dayjs(record.created).format("DD-MM-YYYY HH:mm") === value,
      render: (text) => dayjs(text).format("DD-MM-YYYY HH:mm")
    },
    {
      title: "Đã sửa đổi",
      dataIndex: "modified",
      key: "modified",
      align: "center",
      filters: Array.from(
        new Set((ListVatRate?.listPayload || []).map((item) => dayjs(item.modified).format("DD-MM-YYYY HH:mm")))
      ).map((dateStr) => ({
        text: dateStr,
        value: dateStr
      })),
      filteredValue: filteredInfo?.modified || null,
      filterSearch: true,
      onFilter: (value: any, record) => dayjs(record.modified).format("DD-MM-YYYY HH:mm") === value,
      render: (text) => dayjs(text).format("DD-MM-YYYY HH:mm")
    },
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
  const propsTable: TableProps<VatRateDTO> = {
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
    onChange: handleChange,
    dataSource: ListVatRate?.listPayload,
    loading: LoadingListVatRate,
    pagination: {
      total: ListVatRate?.totalElement,
      pageSize: 10,
      showSizeChanger: false,
      showTotal: (total, range) => `${range[0]}-${range[1]} of ${total} items`
    },
    size: "middle"
  };

  return (
    <div className={"vatRate"}>
      <ModalContent
        visible={isOpenModal}
        setVisible={setIsOpenModal}
        title={id ? "Chỉnh sửa" : "Thêm mới"}
        width={"600px"}
      >
        <NewAndUpdateVatRate setVisible={setIsOpenModal} id={id} VatRate={editingVatRate} />
      </ModalContent>
      <Row gutter={[24, 0]}>
        <Col xs={24} sm={24} md={24} lg={24} xl={24} className="mb-24">
          <Typography.Title level={2}> Thuế VAT </Typography.Title>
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
                setEditingVatRate(undefined);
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
                  const result = await deleteListVatRate({ idsVatRate: selectedRowKeys as string[] }).unwrap();
                  if (result.success) return setSelectedRowKeys([]);
                } catch (e: any) {
                  await HandleError(e);
                }
              }}
            >
              <Button
                danger
                type="primary"
                loading={isLoadingDeleteListVatRate}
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
export const VatRate = WithErrorBoundaryCustom(_VatRate);
