import { DeleteOutlined, EyeOutlined, PlusCircleOutlined } from "@ant-design/icons";
import {
  Button,
  Card,
  Checkbox,
  Col,
  Divider,
  Modal,
  Popconfirm,
  Row,
  Select,
  Space,
  Spin,
  Table,
  TableColumnsType,
  Tabs
} from "antd";
import { FilterValue } from "antd/es/table/interface";
import { TableProps } from "antd/lib";
import dayjs from "dayjs";
import { useState } from "react";
import { useTranslation } from "react-i18next";
import {
  useCloneCashFlowTemplateMutation,
  useDeleteCashFlowMutation,
  useDeleteCashFlowTemplateMutation,
  useGetListCashFlowQuery,
  useGetListCashFlowTemplateQuery,
  useSetDefaultCashFlowTemplateMutation
} from "~/API/services/CashFlow.service";
import { useAuditColumns } from "~/hooks/useAuditColumns";
import { CashFlow, CashFlowTemplate } from "~/models/cashFlow";
import { HandleError } from "~/package/admin/components";
import { DrawerContent } from "~/package/admin/components/DrawerContent/DrawerContent";
import WithErrorBoundaryCustom from "~/units/errorBounDary/WithErrorBoundaryCustom";
import { NewAndUpdateCashFlow } from "../components/NewAndUpdateCashFlow";
import { NewAndUpdateCashFlowTemplate } from "../components/NewAndUpdateCashFlowTemplate";

const _CashFlow = () => {
  const { t } = useTranslation();
  const [id, setId] = useState<string | undefined>(undefined);
  const [idTemplate, setIdTemplate] = useState<string | undefined>(undefined);
  const [isModalOpen, setIsModalOpen] = useState(false);
  const [selectedTemplate, setSelectedTemplate] = useState<string | undefined>(undefined);
  const [isOpenAddAccountingBalanceSheet, setIsOpenAddAccountingBalanceSheet] = useState<boolean>(false);
  const [isOpenAddAccountingBalanceSheetTemplate, setIsOpenAddAccountingBalanceSheetTemplate] =
    useState<boolean>(false);
  const [filteredInfo, setFilteredInfo] = useState<Record<string, FilterValue | null>>({});
  const [filteredInfoTemplate, setFilteredInfoTemplate] = useState<Record<string, FilterValue | null>>({});
  const [selectedRowKeys, setSelectedRowKeys] = useState<React.Key[]>([]);
  const [selectedRowKeysTemplate, setSelectedRowKeysTemplate] = useState<React.Key[]>([]);

  const [pagination, setPagination] = useState({
    current: 1,
    pageSize: 10
  });

  const [paginationDetail, setPaginationDetail] = useState({
    current: 1,
    pageSize: 10
  });

  const {
    data: ListCashFlow,
    isLoading: LoadingListCashFlow,
    refetch: refetchListCashFlow
  } = useGetListCashFlowQuery({
    pageNumber: 0,
    pageSize: 0
  });
  const {
    data: ListCashFlowTemplate,
    isLoading: LoadingListCashFlowTemplate,
    refetch: refetchListCashFlowTemplate
  } = useGetListCashFlowTemplateQuery({
    pageNumber: 0,
    pageSize: 0
  });

  const [cloneCashFlowTemplate, { isLoading: LoadingCloneCashFlowTemplate }] = useCloneCashFlowTemplateMutation();

  const [deleteCashFlowTemplate, { isLoading: LoadingDeleteCashFlowTemplate }] = useDeleteCashFlowTemplateMutation();

  const [deleteListCashFlow, { isLoading: LoadingDeleteListCashFlow }] = useDeleteCashFlowMutation();

  const [setDefaultCashFlowTemplate, { isLoading: LoadingSetDefaultCashFlowTemplate }] =
    useSetDefaultCashFlowTemplateMutation();

  const handleChange: TableProps<CashFlow>["onChange"] = (pagination, filters) => {
    setFilteredInfo(filters);
  };

  const handleChangeTemplate: TableProps<CashFlowTemplate>["onChange"] = (pagination, filters) => {
    setFilteredInfoTemplate(filters);
  };

  const onSelectChange = (newSelectedRowKeys: React.Key[]) => {
    setSelectedRowKeys(newSelectedRowKeys);
  };

  const onSelectChangeTemplate = (newSelectedRowKeys: React.Key[]) => {
    setSelectedRowKeysTemplate(newSelectedRowKeys);
  };

  const rowSelection = {
    selectedRowKeys,
    onChange: onSelectChange
  };

  const rowSelectionTemplate = {
    selectedRowKeysTemplate,
    onChange: onSelectChangeTemplate
  };

  const auditColumns = useAuditColumns(ListCashFlow?.listPayload || [], filteredInfo);

  const columns: TableColumnsType<CashFlow> = [
    // {
    //   title: t("Cash-Flow.no"),
    //   key: "no",
    //   dataIndex: "no",
    //   width: 80,
    //   fixed: "left",
    //   className: "text-center",
    //   sorter: (a: any, b: any) => Number(a.no) - Number(b.no)
    // },
    {
      title: t("Cash-Flow.referenceNumber"),
      key: "referenceNumber",
      dataIndex: "referenceNumber",
      fixed: "left",
      width: 250,
      render: (text, record) => {
        return (
          <Button
            type="link"
            size="small"
            onClick={() => {
              setId(record.id!);
              setIsOpenAddAccountingBalanceSheet(true);
            }}
          >
            <EyeOutlined />
            {text}
          </Button>
        );
      },
      sorter: (a, b) => a.referenceNumber.localeCompare(b.referenceNumber)
    },
    {
      title: t("Cash-Flow.cash-flow-name"),
      key: "name",
      dataIndex: "name",
      width: 250,
      fixed: "left",
      render: (text, record) => {
        return <div>{text}</div>;
      },
      sorter: (a, b) => dayjs(a.name).diff(dayjs(b.name))
    },
    {
      title: t("Cash-Flow.year"),
      key: "year",
      dataIndex: "year",
      width: 80,
      fixed: "left",
      className: "text-center",
      sorter: (a: any, b: any) => Number(a.no) - Number(b.no)
    },
    {
      title: t("Cash-Flow.status"),
      key: "status",
      dataIndex: "status",
      width: 80,
      fixed: "left",
      className: "text-center",
      sorter: (a: any, b: any) => Number(a.status) - Number(b.no)
    },
    ...auditColumns
  ];

  const handleChangeIsDefault = async (e: any, record: any) => {
    try {
      await setDefaultCashFlowTemplate({ id: record.id }).unwrap();
    } catch (error: any) {
      await HandleError(error);
    } finally {
      refetchListCashFlowTemplate();
    }
  };

  const handleDeleteCashFlowTemplate = async (id: string) => {
    try {
      await deleteCashFlowTemplate({ id }).unwrap();
    } catch (error: any) {
      await HandleError(error);
    } finally {
      refetchListCashFlowTemplate();
    }
  };

  const auditColumnsTemplate = useAuditColumns(ListCashFlowTemplate?.listPayload || [], filteredInfoTemplate);

  const columnsTemplate: TableColumnsType<CashFlowTemplate> = [
    // {
    //   title: t("Cash-Flow.no"),
    //   key: "no",
    //   dataIndex: "no",
    //   width: 80,
    //   align: "center",
    //   sorter: (a: any, b: any) => Number(a.no) - Number(b.no)
    // },
    {
      title: t("Cash-Flow.cash-flow-template-name"),
      key: "name",
      dataIndex: "name",
      width: 250,
      fixed: "left",
      render: (text, record) => {
        return (
          <Button
            type="link"
            size="small"
            onClick={() => {
              setIdTemplate(record.id!);
              setIsOpenAddAccountingBalanceSheetTemplate(true);
            }}
          >
            <EyeOutlined />
            {text}
          </Button>
        );
      },
      sorter: (a: any, b: any) => Number(a.no) - Number(b.no)
    },
    {
      title: t("Cash-Flow.isDefault"),
      key: "isDefault",
      dataIndex: "isDefault",
      width: 80,
      align: "center",
      render: (value: boolean, record) => (
        <Checkbox checked={value} onChange={(e) => handleChangeIsDefault(e, record)} />
      )
    },
    ...auditColumnsTemplate,
    {
      title: t("Cash-Flow.action"),
      key: "action",
      dataIndex: "action",
      width: 150,
      align: "center",
      render: (text, record) => {
        return (
          <Popconfirm
            title={`Bạn có chắc chắn muốn xóa ${record.name} không?`}
            onConfirm={() => handleDeleteCashFlowTemplate(record.id!)}
          >
            <Button danger type="default" size="small">
              <DeleteOutlined /> Xóa
            </Button>
          </Popconfirm>
        );
      }
    }
  ];

  const propsTable: TableProps<CashFlow> = {
    scroll: {
      x: "max-content"
    },
    bordered: true,
    rowSelection: rowSelection,
    onChange: handleChange,
    rowKey: (record) => record.id,
    columns: columns.map((item) => ({
      ellipsis: true,
      width: 150,
      ...item
    })),
    loading: LoadingListCashFlow,
    dataSource: ListCashFlow?.listPayload?.map((item, index) => ({
      ...item,
      no: index + 1
    })),
    size: "middle",
    pagination: {
      current: pagination.current,
      pageSize: pagination.pageSize,
      total: ListCashFlow?.listPayload?.length || 0,
      showSizeChanger: true,
      onChange: (current, pageSize) => {
        setPagination({
          current,
          pageSize
        });
      },
      onShowSizeChange: (current, pageSize) => {
        setPagination({
          current,
          pageSize
        });
      },
      showTotal: (total, range) =>
        `${range[0]}-${range[1]} of ${total} ${t("Accountting-Balance-Sheet.accounting-balance")}`
    }
  };

  const propsTableTemplate: TableProps<CashFlowTemplate> = {
    scroll: {
      x: "max-content"
    },
    bordered: true,
    rowSelection: rowSelectionTemplate,
    onChange: handleChangeTemplate,
    rowKey: (record) => record.id,
    columns: columnsTemplate.map((item) => ({
      ellipsis: true,
      width: 150,
      ...item
    })),
    loading: LoadingListCashFlowTemplate,
    dataSource: ListCashFlowTemplate?.listPayload?.map((item, index) => ({
      ...item,
      no: index + 1
    })),
    size: "middle",
    pagination: {
      current: paginationDetail.current,
      pageSize: paginationDetail.pageSize,
      total: ListCashFlowTemplate?.listPayload?.length || 0,
      showSizeChanger: true,
      onChange: (current, pageSize) => {
        setPaginationDetail({
          current,
          pageSize
        });
      },
      onShowSizeChange: (current, pageSize) => {
        setPaginationDetail({
          current,
          pageSize
        });
      },
      showTotal: (total, range) =>
        `${range[0]}-${range[1]} of ${total} ${t("Accountting-Balance-Sheet.balance-template")}`
    }
  };

  const templateOptions =
    ListCashFlowTemplate?.listPayload?.map((x) => ({
      label: x.name,
      value: x.id
    })) || [];

  const handleCloneCashFlowTemplate = async (value: string) => {
    try {
      await cloneCashFlowTemplate({ id: value }).unwrap();
    } catch (error: any) {
      await HandleError(error);
    } finally {
      refetchListCashFlowTemplate();
      setIsModalOpen(false);
    }
  };

  return (
    <Spin
      spinning={
        LoadingListCashFlow ||
        LoadingListCashFlowTemplate ||
        LoadingCloneCashFlowTemplate ||
        LoadingSetDefaultCashFlowTemplate ||
        LoadingDeleteCashFlowTemplate ||
        LoadingDeleteListCashFlow
      }
    >
      <DrawerContent
        visible={isOpenAddAccountingBalanceSheet}
        onClose={() => setIsOpenAddAccountingBalanceSheet(false)}
        title={t("Cash-Flow.cash-flow")}
        width={"100%"}
      >
        <NewAndUpdateCashFlow setVisible={setIsOpenAddAccountingBalanceSheet} id={id} />
      </DrawerContent>
      <DrawerContent
        visible={isOpenAddAccountingBalanceSheetTemplate}
        onClose={() => setIsOpenAddAccountingBalanceSheetTemplate(false)}
        title={t("Cash-Flow.cash-flow-template")}
        width={"100%"}
      >
        <NewAndUpdateCashFlowTemplate
          setVisible={setIsOpenAddAccountingBalanceSheetTemplate}
          id={idTemplate}
          refetchListCashFlowTemplate={refetchListCashFlowTemplate}
        />
      </DrawerContent>

      <Modal
        title="Chọn mẫu"
        open={isModalOpen}
        onOk={() => {
          if (!selectedTemplate) return;
          handleCloneCashFlowTemplate(selectedTemplate);
        }}
        onCancel={() => setIsModalOpen(false)}
        okText="Xác nhận"
        cancelText="Hủy"
      >
        <Select
          value={selectedTemplate}
          style={{ width: "100%" }}
          placeholder="Chọn mẫu"
          onChange={(value) => setSelectedTemplate(value)}
          options={templateOptions}
          loading={LoadingListCashFlowTemplate || LoadingCloneCashFlowTemplate}
        />
      </Modal>

      <Tabs defaultActiveKey="1" type="card" size="large" tabBarStyle={{ color: "#8D949C" }} style={{ width: "100%" }}>
        <Tabs.TabPane tab={t("Cash-Flow.cash-flow")} key="1">
          <Row gutter={[24, 0]}>
            <Col xs={24} sm={24} md={24} lg={24} xl={24} className="mb-24">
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
                    setIdTemplate(undefined);
                    setIsOpenAddAccountingBalanceSheet(true);
                  }}
                  icon={<PlusCircleOutlined />}
                  type="primary"
                >
                  {t("Cash-Flow.add")}
                </Button>
                <Popconfirm
                  title="Bạn có chắc chắn không ?"
                  okText="Có"
                  cancelText="Không"
                  disabled={!(selectedRowKeys.length > 0)}
                  onConfirm={async () => {
                    try {
                      const result = await deleteListCashFlow({
                        ids: selectedRowKeys as string[]
                      }).unwrap();
                      if (result.success) return setSelectedRowKeys([]);
                    } catch (e: any) {
                      await HandleError(e);
                    } finally {
                      refetchListCashFlow();
                    }
                  }}
                >
                  <Button danger type="primary" disabled={!(selectedRowKeys.length > 0)} icon={<DeleteOutlined />}>
                    Xóa {selectedRowKeys.length} mục
                  </Button>
                </Popconfirm>
                {/* <Button type="default" icon={<Icon icon="mdi:magnify" />}>
                  {t("Cash-Flow.search")}
                </Button> */}
              </Space>
              <Card bordered={false} className="criclebox">
                <Table {...propsTable} />
              </Card>
            </Col>
          </Row>
        </Tabs.TabPane>

        {/* Tab 2: General Journal Detail */}
        <Tabs.TabPane tab={t("Cash-Flow.cash-flow-template")} key="2">
          <Row gutter={[24, 0]}>
            <Col xs={24} sm={24} md={24} lg={24} xl={24} className="mb-24">
              <Divider />
              <Space
                style={{
                  marginBottom: 16
                }}
                wrap
              >
                <Button
                  onClick={() => {
                    setIsModalOpen(true);
                    setSelectedTemplate(undefined);
                  }}
                  icon={<PlusCircleOutlined />}
                  type="primary"
                >
                  {t("Cash-Flow.add")}
                </Button>

                {/* <Button type="default" icon={<Icon icon="mdi:magnify" />}>
                  {t("Cash-Flow.search")}
                </Button> */}
              </Space>

              <Card bordered={false} className="criclebox">
                <Table {...propsTableTemplate} />
              </Card>
            </Col>
          </Row>
        </Tabs.TabPane>
      </Tabs>
    </Spin>
  );
};
export const CashFlowPage = WithErrorBoundaryCustom(_CashFlow);
