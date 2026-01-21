import { HandleError, ModalContent } from "@admin/components";
import { DeleteOutlined, EditOutlined, PlusCircleOutlined } from "@ant-design/icons";
import {
  Button,
  Card,
  Col,
  Divider,
  Popconfirm,
  Row,
  Space,
  Table,
  TableColumnsType,
  TableProps,
  Tag,
  Typography
} from "antd";
import dayjs from "dayjs";
import React, { useState } from "react";
import { useDeleteAnalystMutation, useGetListAnalystQuery } from "~/API/services/Analyst.service";
import { AnalystDTO, AnalystType } from "~/models/AnalystDTO";
import WithErrorBoundaryCustom from "~/units/errorBounDary/WithErrorBoundaryCustom";
import { NewAndUpdateApp } from "../../app";
import { NewAndUpdateAnalystDynamic } from "../components/NewAndUpdateAnalystDynamic";

const _AnalystDynamic = () => {
  const [id, setId] = useState<string | undefined>(undefined);
  const [selectedRowKeys, setSelectedRowKeys] = useState<React.Key[]>([]);
  const [isOpenModalNewAndUpdate, setIsOpenModalNewAndUpdate] = useState<boolean>(false);
  const onSelectChange = (newSelectedRowKeys: React.Key[]) => {
    setSelectedRowKeys(newSelectedRowKeys);
  };
  const [isOpenViewApp, setIsOpenViewApp] = useState<boolean>(false);
  const [idApp] = useState<string | undefined>(undefined);

  const { data: ListAnalyst, isLoading: LoadingListAnalyst } = useGetListAnalystQuery({ pageSize: 0, pageNumber: 0 });
  const [deleteAnalyst, { isLoading: isLoadingDeleteAnalyst }] = useDeleteAnalystMutation();

  const rowSelection = {
    selectedRowKeys,
    onChange: onSelectChange
  };

  const columns: TableColumnsType<AnalystDTO> = [
    {
      title: "Tên báo cáo",
      dataIndex: "analystName",
      key: "analystName",
      width: 200,
      render: (text) => <div style={{ whiteSpace: "break-spaces", width: "100%" }}>{text}</div>
    },
    {
      title: "Mã báo cáo",
      dataIndex: "analystCode",
      key: "analystCode",
      width: 200,
      render: (text) => <div style={{ whiteSpace: "break-spaces", width: "100%" }}>{text}</div>
    },
    {
      title: "Loại báo cáo",
      dataIndex: "type",
      key: "type",
      width: 150,
      render: (text) => (
        <Tag color={text === AnalystType.REPORT ? "blue" : "green"} style={{ width: "100%", textAlign: "center" }}>
          {text === AnalystType.REPORT ? "REPORT" : "Dashboard"}
        </Tag>
      )
    },
    {
      title: "Ngày tạo",
      dataIndex: "createdDate",
      key: "createdDate",
      width: 200,
      render: (text) => (
        <div style={{ whiteSpace: "break-spaces", width: "100%" }}>{dayjs(text).format("DD-MM-YYYY | HH:mm")}</div>
      )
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
          <Button
            type="default"
            icon={<EditOutlined />}
            style={{ width: 35, height: "auto", paddingLeft: 3, paddingTop: 3 }}
            onClick={() => {
              setIsOpenModalNewAndUpdate(true);
              setId(record.id);
            }}
          />
        </Space>
      )
    }
  ];

  const propsTable: TableProps<AnalystDTO> = {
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
    rowSelection: rowSelection,
    dataSource: ListAnalyst?.listPayload,
    loading: LoadingListAnalyst,
    pagination: {
      total: ListAnalyst?.totalElement,
      pageSize: 10,
      showSizeChanger: false,
      showTotal: (total, range) => `${range[0]}-${range[1]} of ${total} items`
    },
    size: "middle"
  };

  return (
    <div className={"analyst-dynamic"}>
      <ModalContent
        visible={isOpenModalNewAndUpdate}
        setVisible={setIsOpenModalNewAndUpdate}
        title={id ? "Chỉnh sửa báo cáo" : "Thêm mới báo cáo"}
        width={"1000px"}
      >
        <NewAndUpdateAnalystDynamic setVisible={setIsOpenModalNewAndUpdate} id={id} />
      </ModalContent>

      <ModalContent visible={isOpenViewApp} setVisible={setIsOpenViewApp} title="Thông tin ứng dụng" width={"1000px"}>
        <NewAndUpdateApp setVisible={setIsOpenViewApp} id={idApp} />
      </ModalContent>
      <Row gutter={[24, 0]}>
        <Col xs={24} sm={24} md={24} lg={24} xl={24} className="mb-24">
          <Typography.Title level={2}> Quản lý báo cáo </Typography.Title>
          <Divider />
          <Space
            style={{
              marginBottom: 16
            }}
            wrap
          >
            <Button
              onClick={() => {
                setIsOpenModalNewAndUpdate(true);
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
                  const result = await deleteAnalyst({ listId: selectedRowKeys as string[] }).unwrap();
                  if (result.success) return setSelectedRowKeys([]);
                } catch (e: any) {
                  await HandleError(e);
                }
              }}
            >
              <Button
                danger
                type="primary"
                loading={isLoadingDeleteAnalyst}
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
    </div>
  );
};
export const AnalystDynamic = WithErrorBoundaryCustom(_AnalystDynamic);
