import { HandleError } from "@admin/components";
import DragAndDropTable from "@admin/components/DragAndDropTable/DragAndDropTable";
import { DeleteOutlined, EyeOutlined, PlusCircleOutlined } from "@ant-design/icons";
import { AccrualBalanceSheetDTO } from "@models/AccrualBalanceSheetDTO";
import { Button, Card, Col, Divider, Popconfirm, Row, Space, TableProps, Typography } from "antd";
import { ColumnsType, FilterValue } from "antd/lib/table/interface";
import dayjs from "dayjs";
import React, { useState } from "react";
import { useTranslation } from "react-i18next";
import {
  useDeleteBusinessPlanActualMutation,
  useGetListBusinessPlanActualQuery
} from "~/API/services/BusinessPlanActual.service";
import { useAuditColumns } from "~/hooks/useAuditColumns";
import BusinessPlanActual from "~/models/businessPlanActualDTO";
import { DrawerContent } from "~/package/admin/components/DrawerContent/DrawerContent";
import WithErrorBoundaryCustom from "~/units/errorBounDary/WithErrorBoundaryCustom";
import { NewAndUpdateBusinessPlanActual } from "../components/NewAndUpdateBusinessPlanActual";

const _BusinessPlanActualPage = () => {
  const { t } = useTranslation();
  const [isOpenModal, setIsOpenModal] = useState<boolean>(false);
  const [id, setId] = useState<string | undefined>(undefined);
  const [, setEditingAccrualBalanceSheet] = useState<AccrualBalanceSheetDTO | undefined>(undefined);
  const [filteredInfo, setFilteredInfo] = useState<Record<string, FilterValue | null>>({});
  const [selectedRowKeys, setSelectedRowKeys] = useState<React.Key[]>([]);

  const {
    data: ListBusinessPlanActual,
    isLoading: LoadingListBusinessPlanActual,
    refetch: refetchListBusinessPlanActual
  } = useGetListBusinessPlanActualQuery({
    pageSize: 0,
    pageNumber: 0
  });

  const [deleteBusinessPlanActual, { isLoading: isLoadingDeleteBusinessPlanActual }] =
    useDeleteBusinessPlanActualMutation();

  const handleChange: TableProps<BusinessPlanActual>["onChange"] = (pagination, filters) => {
    setFilteredInfo(filters);
  };

  const onSelectChange = (newSelectedRowKeys: React.Key[]) => {
    setSelectedRowKeys(newSelectedRowKeys);
  };

  const rowSelection = {
    selectedRowKeys,
    onChange: onSelectChange
  };

  const auditColumns = useAuditColumns(ListBusinessPlanActual?.listPayload || [], filteredInfo);

  const columns: ColumnsType<BusinessPlanActual> = [
    {
      title: t("Business-Plan-Actual.referenceNumber"),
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
      title: t("Business-Plan-Actual.name"),
      dataIndex: "name",
      key: "name"
    },
    {
      title: t("Business-Plan-Actual.fromDate"),
      dataIndex: "fromDate",
      key: "fromDate",
      render: (text) => (text ? dayjs(text).format("DD-MM-YYYY HH:mm") : "")
    },
    {
      title: t("Business-Plan-Actual.toDate"),
      dataIndex: "toDate",
      key: "toDate",
      render: (text) => (text ? dayjs(text).format("DD-MM-YYYY HH:mm") : "")
    },
    {
      title: t("Business-Plan-Actual.status"),
      dataIndex: "status",
      key: "status"
    },
    ...auditColumns
  ];

  const propsTable: TableProps<BusinessPlanActual> = {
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
    dataSource: ListBusinessPlanActual?.listPayload,
    loading: LoadingListBusinessPlanActual,
    pagination: {
      total: ListBusinessPlanActual?.totalElement,
      pageSize: 10,
      showSizeChanger: false,
      showTotal: (total, range) => `${range[0]}-${range[1]} of ${total} items`
    },
    size: "middle"
  };

  return (
    <div className={"businessPlanActualPage"}>
      <DrawerContent
        open={isOpenModal}
        onClose={() => setIsOpenModal(false)}
        title={id ? t("Business-Plan-Actual.edit") : t("Business-Plan-Actual.add")}
        width={"100%"}
      >
        <NewAndUpdateBusinessPlanActual setVisible={setIsOpenModal} id={id} refetch={refetchListBusinessPlanActual} />
      </DrawerContent>
      <Row gutter={[24, 0]}>
        <Col xs={24} sm={24} md={24} lg={24} xl={24} className="mb-24">
          <Typography.Title level={2}>{t("Business-Plan-Actual.business-plan-actual-information")}</Typography.Title>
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
                  const result = await deleteBusinessPlanActual({
                    ids: selectedRowKeys as string[]
                  }).unwrap();
                  if (result.success) return setSelectedRowKeys([]);
                } catch (e: any) {
                  await HandleError(e);
                } finally {
                  refetchListBusinessPlanActual();
                }
              }}
            >
              <Button
                danger
                type="primary"
                loading={isLoadingDeleteBusinessPlanActual}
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
export const BusinessPlanActualPage = WithErrorBoundaryCustom(_BusinessPlanActualPage);
