import { useDeleteFieldMutation, useGetListFieldQuery } from "@API/services/Field.service";
import { HandleError, ModalContent } from "@admin/components";
import { DeleteOutlined, EditOutlined, PlusCircleOutlined, SearchOutlined } from "@ant-design/icons";
import {
  Button,
  Card,
  Col,
  Divider,
  Input,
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
import { ColumnType } from "antd/es/table";
import { FilterDropdownProps } from "antd/es/table/interface";
import dayjs from "dayjs";
import React, { useState } from "react";
import { FieldDTO } from "~/models/FieldDTO";
import { FieldType, FieldTypeLabels } from "~/models/FieldTypeDTO";
import WithErrorBoundaryCustom from "~/units/errorBounDary/WithErrorBoundaryCustom";
import { NewAndUpdateField } from "../components/NewAndUpdateField";
const _Field = () => {
  const [id, setId] = useState<string | undefined>(undefined);
  const [selectedRowKeys, setSelectedRowKeys] = useState<React.Key[]>([]);
  const [isOpenAddField, setIsOpenAddField] = useState<boolean>(false);
  const onSelectChange = (newSelectedRowKeys: React.Key[]) => {
    setSelectedRowKeys(newSelectedRowKeys);
  };

  const { data: ListField, isLoading: LoadingListField } = useGetListFieldQuery({ pageSize: 0, pageNumber: 0 });

  const [deleteField, { isLoading: isLoadingDeleteField }] = useDeleteFieldMutation();

  const rowSelection = {
    selectedRowKeys,
    onChange: onSelectChange
  };

  const getColumnSearchProps = (dataIndex: string, placeholder: string): ColumnType<FieldDTO> => ({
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

  const columns: TableColumnsType<FieldDTO> = [
    {
      title: "Tên trường dữ liệu",
      dataIndex: "name",
      key: "name",
      width: 200,
      align: "center",
      ...getColumnSearchProps("name", "Tìm tên cột"),
      render: (text) => (
        <Tooltip title={text}>
          <span>{text ? (text.length > 40 ? text.slice(0, 40) + "..." : text) : ""}</span>
        </Tooltip>
      )
    },
    {
      title: "Loại trường dữ liệu",
      dataIndex: "type",
      key: "type",
      width: 200,
      align: "center",
      filters: Object.entries(FieldTypeLabels).map(([key, label]) => ({ text: label, value: Number(key) })),
      onFilter: (value, record) => record.type === value,
      render: (text) => FieldTypeLabels[text as FieldType]
    },
    {
      title: "Ghi chú",
      dataIndex: "description",
      key: "description",
      width: 300,
      align: "center",
      render: (text) => (
        <Tooltip title={text}>
          <span>{text ? (text.length > 50 ? text.slice(0, 50) + "..." : text) : ""}</span>
        </Tooltip>
      )
    },
    {
      title: "Ngày tạo",
      dataIndex: "createdAt",
      key: "createdAt",
      align: "center",
      render: (text) => dayjs(text).format("DD-MM-YYYY | HH:mm")
    },
    {
      title: "Hiệu chỉnh",
      dataIndex: "Action",
      key: "Action",
      fixed: "right",
      width: "10%",
      align: "center",
      render: (_, record) => (
        <Space size="middle">
          <Button
            type="default"
            icon={<EditOutlined />}
            style={{ width: 35, height: 30, paddingLeft: 3, paddingTop: 3 }}
            onClick={() => {
              setIsOpenAddField(true);
              setId(record.id);
            }}
          />
        </Space>
      )
    }
  ];

  const propsTable: TableProps<FieldDTO> = {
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
    loading: LoadingListField || isLoadingDeleteField,
    rowSelection: rowSelection,
    dataSource: ListField?.listPayload,
    pagination: {
      total: ListField?.totalElement,
      pageSize: 10,
      showSizeChanger: false,
      showTotal: (total, range) => `${range[0]}-${range[1]} of ${total} fields`
    },
    size: "middle"
  };

  return (
    <Spin spinning={LoadingListField || isLoadingDeleteField}>
      <ModalContent
        visible={isOpenAddField}
        setVisible={setIsOpenAddField}
        title={"Thêm mới trường dữ liệu"}
        width={"1000px"}
      >
        <NewAndUpdateField setVisible={setIsOpenAddField} id={id} />
      </ModalContent>

      <Row gutter={[24, 0]}>
        <Col xs={24} sm={24} md={24} lg={24} xl={24} className="mb-24">
          <Typography.Title level={2}> Quản lý trường dữ liệu </Typography.Title>
          <Divider />
          <Space
            style={{
              marginBottom: 16
            }}
            wrap
          >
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

            <Popconfirm
              title="Bạn có chắc chắn không ?"
              okText="Có"
              cancelText="Không"
              disabled={!(selectedRowKeys.length > 0)}
              onConfirm={async () => {
                try {
                  const result = await deleteField({ listId: selectedRowKeys as string[] }).unwrap();
                  if (result.success) return setSelectedRowKeys([]);
                } catch (e: any) {
                  await HandleError(e);
                }
              }}
            >
              <Button
                danger
                type="primary"
                loading={isLoadingDeleteField}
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
export const Field = WithErrorBoundaryCustom(_Field);
