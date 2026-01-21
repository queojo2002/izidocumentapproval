import { HandleError } from "@admin/components";
import DragAndDropTable from "@admin/components/DragAndDropTable/DragAndDropTable";
import { EditOutlined, EyeOutlined, ReloadOutlined, SendOutlined } from "@ant-design/icons";
import {
  useGetListGeneralJournalsDraftQuery,
  useInsertMappingDataMutation
} from "@API/services/GeneralJournalsDraftApis.service";
import { GeneralJournalsDraftDTO } from "@models/GeneralJournalsDraftDTO";
import WithErrorBoundaryCustom from "@units/errorBounDary/WithErrorBoundaryCustom";
import { Button, Card, Col, Divider, Row, Space, Spin, TableProps, Tag } from "antd";
import { ColumnsType } from "antd/lib/table/interface";
import dayjs from "dayjs";
import React, { useState } from "react";
import { DrawerContent } from "~/package/admin/components/DrawerContent/DrawerContent";
import { GeneralJournalsDraftDetail } from "../components/GeneralJournalsDraftDetail";
function _GeneralJournalsDraft() {
  const {
    data: ListGeneralJournalsDraft,
    isLoading: isLoadingListGeneralJournalsDraft,
    refetch: refetchListGeneralJournalsDraft
  } = useGetListGeneralJournalsDraftQuery({
    pageSize: 0,
    pageNumber: 0
  });

  const [isOpenModal, setIsOpenModal] = useState<boolean>(false);
  const [id, setId] = useState<string | undefined>(undefined);
  const [status, setStatus] = useState<number | undefined>(undefined);
  const [insertMappingData, { isLoading: LoadingInsertMappingData }] = useInsertMappingDataMutation();
  const [selectedRowKeys, setSelectedRowKeys] = useState<React.Key[]>([]);
  const onSelectChange = (newSelectedRowKeys: React.Key[]) => {
    setSelectedRowKeys(newSelectedRowKeys);
  };
  const rowSelection = {
    selectedRowKeys,
    onChange: onSelectChange
  };

  const columns: ColumnsType<GeneralJournalsDraftDTO> = [
    {
      title: "Số chứng từ",
      dataIndex: "documentNo",
      key: "documentNo",
      fixed: "left",
      width: "5%",
      render: (text, record) => (
        <div
          style={{
            whiteSpace: "break-spaces",
            width: "100%",
            display: "flex",
            alignItems: "center",
            justifyContent: "center"
          }}
        >
          <Button
            type="link"
            size="small"
            icon={<EyeOutlined />}
            onClick={() => {
              setId(record.id);
              setIsOpenModal(true);
              setStatus(record?.status ?? 0);
            }}
          >
            {text}
          </Button>
        </div>
      )
    },
    {
      title: "Ngày chứng từ",
      dataIndex: "dateOfPeriod",
      key: "dateOfPeriod",
      width: "5%",
      render: (text) => dayjs(text).format("DD-MM-YYYY")
    },
    {
      title: "Ngày trong kỳ",
      dataIndex: "documentDate",
      key: "documentDate",
      width: "5%",
      render: (text) => dayjs(text).format("DD-MM-YYYY")
    },
    {
      title: "Tổng tiền",
      dataIndex: "totalAmount",
      key: "totalAmount",
      width: "5%",
      render: (text) => <span>{text.toLocaleString("vi-VN")} VNĐ</span>
    },

    {
      title: "Ngày tạo",
      dataIndex: "created",
      key: "created",
      width: "5%",
      render: (text) => dayjs(text).format("DD-MM-YYYY")
    },
    {
      title: "Trạng thái",
      dataIndex: "status",
      key: "status",
      width: "5%",
      render: (status: number) => {
        let text = "";
        let color = "";

        if (status === 1) {
          text = "Chưa xử lý";
          color = "red";
        } else if (status === 2) {
          text = "Đã xử lý";
          color = "green";
        }

        return <Tag color={color}>{text}</Tag>;
      }
    },
    {
      title: "Xử lý",
      dataIndex: "status",
      key: "status",
      fixed: "right",
      width: "7%",
      render: (_, record) => (
        <Space>
          <Button
            type="primary"
            disabled={record.status === 2}
            onClick={async () => {
              try {
                const result = await insertMappingData({ id: record.id }).unwrap();
                if (result.success) {
                  refetchListGeneralJournalsDraft();
                }
              } catch (e: any) {
                await HandleError(e);
              }
            }}
          >
            <SendOutlined /> {"Xác nhận"}
          </Button>
          <Button
            type="primary"
            disabled={record.status === 2}
            onClick={() => {
              setId(record.id);
              setIsOpenModal(true);
              setStatus(record?.status ?? 0);
            }}
          >
            <EditOutlined /> {"Chỉnh sửa dữ liệu"}
          </Button>
        </Space>
      )
    }
  ];
  const propsTable: TableProps<GeneralJournalsDraftDTO> = {
    scroll: {
      x: 2000,
      y: 600
    },
    virtual: true,
    bordered: true,
    rowKey: (record) => record.id,
    columns: columns.map((item) => ({
      ellipsis: true,
      width: 150,
      align: "center" as const,
      ...item
    })),
    dataSource: ListGeneralJournalsDraft?.listPayload,
    loading: isLoadingListGeneralJournalsDraft,
    rowSelection: {
      ...rowSelection,
      columnWidth: 30,
      checkStrictly: true
    },
    pagination: {
      total: ListGeneralJournalsDraft?.totalElement,
      pageSize: 10,
      showSizeChanger: false,
      showTotal: (total, range) => `${range[0]}-${range[1]} of ${total} items`
    },
    size: "middle"
  };

  return (
    <Spin spinning={isLoadingListGeneralJournalsDraft || LoadingInsertMappingData}>
      <DrawerContent
        open={isOpenModal}
        onClose={() => setIsOpenModal(false)}
        title={id ? "Chỉnh sửa dữ liệu sổ nhật ký" : "Thêm mới dữ liệu sổ nhật ký"}
        width={"100%"}
      >
        <GeneralJournalsDraftDetail id={id ?? ""} setVisible={setIsOpenModal} status={status ?? 0} />
      </DrawerContent>
      <Row gutter={[24, 0]}>
        <Col xs={24} sm={24} md={24} lg={24} xl={24} className="mb-24">
          <Divider />
          <Space
            style={{
              marginBottom: 16
            }}
            wrap
          >
            <Button onClick={() => refetchListGeneralJournalsDraft()} icon={<ReloadOutlined />} type="primary">
              Tải lại dữ liệu
            </Button>
            {/* <Popconfirm
              title="Bạn có chắc chắn không ?"
              okText="Có"
              cancelText="Không"
              disabled={!(selectedRowKeys.length > 0)}
              onConfirm={async () => {
                try {
                  const result = await DeleteWorkflowTemplate({
                    idGeneralJournalsDraft: selectedRowKeys as string[]
                  }).unwrap();
                  if (result.success) return setSelectedRowKeys([]);
                } catch (e: any) {
                  await HandleError(e);
                }
              }}
            >
              <Button
                danger
                type="primary"
                loading={isLoadingDeleteWorkflowTemplate}
                disabled={!(selectedRowKeys.length > 0)}
                icon={<DeleteOutlined />}
              >
                Xóa {selectedRowKeys.length} mục
              </Button>
            </Popconfirm> */}
          </Space>
          <Card bordered={false} className="criclebox">
            <DragAndDropTable {...propsTable} />
          </Card>
        </Col>
      </Row>
    </Spin>
  );
}

export const GeneralJournalsDraft = WithErrorBoundaryCustom(_GeneralJournalsDraft);
