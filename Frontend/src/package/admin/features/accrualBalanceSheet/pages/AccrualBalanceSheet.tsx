import { HandleError } from "@admin/components";
import DragAndDropTable from "@admin/components/DragAndDropTable/DragAndDropTable";
import { DeleteOutlined, EyeOutlined, PlusCircleOutlined } from "@ant-design/icons";
import {
  useDeleteAccrualBalanceSheetMutation,
  useGetListAccrualBalanceSheetQuery
} from "@API/services/AccrualBalanceSheet.service";
import { AccrualBalanceSheetDTO } from "@models/AccrualBalanceSheetDTO";
import { Button, Card, Col, Divider, Popconfirm, Row, Space, TableProps, Typography } from "antd";
import { ColumnsType, FilterValue } from "antd/lib/table/interface";
import React, { useState } from "react";
import { useTranslation } from "react-i18next";
import { useAuditColumns } from "~/hooks/useAuditColumns";
import { DrawerContent } from "~/package/admin/components/DrawerContent/DrawerContent";
import WithErrorBoundaryCustom from "~/units/errorBounDary/WithErrorBoundaryCustom";
import { NewAndUpdateAccrualBalanceSheet } from "../components/NewAndUpdateAccrualBalanceSheet";

const _AccrualBalanceSheet = () => {
  const { t } = useTranslation();
  const [isOpenModal, setIsOpenModal] = useState<boolean>(false);
  const [id, setId] = useState<string | undefined>(undefined);
  const [, setEditingAccrualBalanceSheet] = useState<AccrualBalanceSheetDTO | undefined>(undefined);

  const [filteredInfo, setFilteredInfo] = useState<Record<string, FilterValue | null>>({});
  const [selectedRowKeys, setSelectedRowKeys] = useState<React.Key[]>([]);

  const {
    data: ListAccrualBalanceSheet,
    isLoading: LoadingListAccrualBalanceSheet,
    refetch: refetchListAccrualBalanceSheet
  } = useGetListAccrualBalanceSheetQuery({
    pageSize: 0,
    pageNumber: 0
  });
  const [deleteListAccrualBalanceSheet, { isLoading: isLoadingDeleteListAccrualBalanceSheet }] =
    useDeleteAccrualBalanceSheetMutation();

  const handleChange: TableProps<AccrualBalanceSheetDTO>["onChange"] = (pagination, filters) => {
    setFilteredInfo(filters);
  };

  const onSelectChange = (newSelectedRowKeys: React.Key[]) => {
    setSelectedRowKeys(newSelectedRowKeys);
  };
  const rowSelection = {
    selectedRowKeys,
    onChange: onSelectChange
  };

  const auditColumns = useAuditColumns(ListAccrualBalanceSheet?.listPayload || [], filteredInfo);

  const columns: ColumnsType<AccrualBalanceSheetDTO> = [
    {
      title: "Số chứng từ",
      dataIndex: "referenceNumber",
      key: "referenceNumber",
      render: (text, record) => (
        <Button
          type="link"
          size="small"
          onClick={() => {
            setId(record.id);
            setIsOpenModal(true);
          }}
        >
          <EyeOutlined />
          {text}
        </Button>
      )
    },
    {
      title: "Tên bảng cân đối",
      dataIndex: "name",
      key: "name"
    },
    {
      title: "Năm",
      dataIndex: "year",
      key: "year"
    },
    {
      title: "Trạng thái",
      dataIndex: "status",
      key: "status"
    },
    ...auditColumns
  ];

  const propsTable: TableProps<AccrualBalanceSheetDTO> = {
    scroll: {
      x: "max-content"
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
    dataSource: ListAccrualBalanceSheet?.listPayload,
    loading: LoadingListAccrualBalanceSheet,
    pagination: {
      total: ListAccrualBalanceSheet?.totalElement,
      pageSize: 10,
      showSizeChanger: false,
      showTotal: (total, range) => `${range[0]}-${range[1]} of ${total} items`
    },
    size: "middle"
  };

  return (
    <div className={"accrualBalanceSheet"}>
      <DrawerContent
        open={isOpenModal}
        onClose={() => setIsOpenModal(false)}
        title={id ? t("Trial-Balance.edit") : t("Trial-Balance.add")}
        width={"100%"}
      >
        <NewAndUpdateAccrualBalanceSheet setVisible={setIsOpenModal} id={id} />
      </DrawerContent>
      <Row gutter={[24, 0]}>
        <Col xs={24} sm={24} md={24} lg={24} xl={24} className="mb-24">
          <Typography.Title level={2}>{t("Trial-Balance.trial-balance-information")}</Typography.Title>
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
                setEditingAccrualBalanceSheet(undefined);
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
                  const result = await deleteListAccrualBalanceSheet({
                    ids: selectedRowKeys as string[]
                  }).unwrap();
                  if (result.success) return setSelectedRowKeys([]);
                } catch (e: any) {
                  await HandleError(e);
                } finally {
                  refetchListAccrualBalanceSheet();
                }
              }}
            >
              <Button
                danger
                type="primary"
                loading={isLoadingDeleteListAccrualBalanceSheet}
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
export const AccrualBalanceSheet = WithErrorBoundaryCustom(_AccrualBalanceSheet);
