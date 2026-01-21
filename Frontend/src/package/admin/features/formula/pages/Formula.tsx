import { HandleError, ModalContent } from "@admin/components";
import DragAndDropTable from "@admin/components/DragAndDropTable/DragAndDropTable";
import { DeleteOutlined, EditOutlined, PlusCircleOutlined, SettingOutlined } from "@ant-design/icons";
import { useDeleteFormulaMutation, useGetListFormulaQuery } from "@API/services/Formula.service";
import type FormulaDTO from "@models/FormulaDTO";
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
import { NewAndUpdateFormula } from "~/package/admin/features/formula";
import WithErrorBoundaryCustom from "~/units/errorBounDary/WithErrorBoundaryCustom";

const _Formula = () => {
  const [isOpenModal, setIsOpenModal] = useState<boolean>(false);
  const [id, setId] = useState<string | undefined>(undefined);
  const [editingFormula, setEditingFormula] = useState<FormulaDTO | undefined>(undefined);
  const [selectedRowKeys, setSelectedRowKeys] = useState<React.Key[]>([]);
  const [filteredInfo, setFilteredInfo] = useState<Record<string, FilterValue | null>>({});

  const { data: ListFormula, isLoading: LoadingListFormula } = useGetListFormulaQuery({ pageSize: 0, pageNumber: 0 });
  const [deleteListFormula, { isLoading: isLoadingDeleteListFormula }] = useDeleteFormulaMutation();

  const handleChange: TableProps<FormulaDTO>["onChange"] = (pagination, filters) => {
    setFilteredInfo(filters);
  };
  const onSelectChange = (newSelectedRowKeys: React.Key[]) => {
    setSelectedRowKeys(newSelectedRowKeys);
  };
  const rowSelection = {
    selectedRowKeys,
    onChange: onSelectChange
  };
  const menuAction = (record: FormulaDTO) => {
    return (
      <Menu>
        <Menu.Item
          key="1"
          icon={<EditOutlined />}
          onClick={() => {
            setId(record.id);
            setIsOpenModal(true);
            setEditingFormula(record);
          }}
        >
          Chỉnh sửa
        </Menu.Item>
      </Menu>
    );
  };

  const reportTypeOptions: Record<string, string> = {
    1: "Bảng cân đối kế toán",
    2: "Quy trình công việc",
    3: "Lưu chuyển tiền tệ",
    4: "Hoạt động kinh doanh",
    5: "Hệ thống"
  };

  // const auditColumns = useAuditColumns(ListFormula?.listPayload || [], filteredInfo);

  const columns: ColumnsType<FormulaDTO> = [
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
      title: "Loại báo cáo",
      dataIndex: "reportType",
      key: "reportType",
      render: (value) => reportTypeOptions[value] || ""
    },
    {
      title: "Đã tạo",
      dataIndex: "created",
      key: "created",
      align: "center",
      filters: Array.from(
        new Set((ListFormula?.listPayload || []).map((item) => dayjs(item.created).format("DD-MM-YYYY HH:mm")))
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
        new Set((ListFormula?.listPayload || []).map((item) => dayjs(item.modified).format("DD-MM-YYYY HH:mm")))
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
  const propsTable: TableProps<FormulaDTO> = {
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
    dataSource: ListFormula?.listPayload,
    onChange: handleChange,
    loading: LoadingListFormula,
    pagination: {
      total: ListFormula?.totalElement,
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
        <NewAndUpdateFormula setVisible={setIsOpenModal} id={id} Formula={editingFormula} />
      </ModalContent>
      <Row gutter={[24, 0]}>
        <Col xs={24} sm={24} md={24} lg={24} xl={24} className="mb-24">
          <Typography.Title level={2}>Công thức</Typography.Title>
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
                setEditingFormula(undefined);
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
                  const result = await deleteListFormula({ idsFormula: selectedRowKeys as string[] }).unwrap();
                  if (result.success) return setSelectedRowKeys([]);
                } catch (e: any) {
                  await HandleError(e);
                }
              }}
            >
              <Button
                danger
                type="primary"
                loading={isLoadingDeleteListFormula}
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
export const Formula = WithErrorBoundaryCustom(_Formula);
