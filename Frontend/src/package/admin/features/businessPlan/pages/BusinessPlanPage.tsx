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
import { useDeleteBusinessPlanMutation, useGetListBusinessPlanQuery } from "~/API/services/BusinessPlan.service";
import {
  useCloneBusinessPlanTemplateMutation,
  useDeleteBusinessPlanTemplateMutation,
  useGetListBusinessPlanTemplateQuery,
  useSetDefaultBusinessPlanTemplateMutation
} from "~/API/services/BusinessPlanTemplate.service";
import { useAuditColumns } from "~/hooks/useAuditColumns";
import BusinessPlanTemplate, { BusinessPlan } from "~/models/businessPlanDTO";
import { HandleError } from "~/package/admin/components";
import { DrawerContent } from "~/package/admin/components/DrawerContent/DrawerContent";
import CONSTANTS from "~/units/constants";
import WithErrorBoundaryCustom from "~/units/errorBounDary/WithErrorBoundaryCustom";
import { NewAndUpdateBusinessPlan } from "../components/NewAndUpdateBusinessPlan";
import { NewAndUpdateBusinessPlanTemplate } from "../components/NewAndUpdateBusinessPlanTemplate";

const _BusinessPlanPage = () => {
  const { t } = useTranslation();
  const [id, setId] = useState<string | undefined>(undefined);
  const [idTemplate, setIdTemplate] = useState<string | undefined>(undefined);
  const [isModalOpen, setIsModalOpen] = useState(false);
  const [selectedTemplate, setSelectedTemplate] = useState<string | undefined>(undefined);
  const [isDefault, setIsDefault] = useState<boolean>(false);
  const [isOpenAddBusinessPlan, setIsOpenAddBusinessPlan] = useState<boolean>(false);
  const [isOpenAddBusinessPlanTemplate, setIsOpenAddBusinessPlanTemplate] = useState<boolean>(false);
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
    data: ListBusinessPlan,
    isLoading: LoadingListBusinessPlan,
    refetch: refetchListBusinessPlan
  } = useGetListBusinessPlanQuery({
    pageNumber: 0,
    pageSize: 0
  });

  const {
    data: ListBusinessPlanTemplate,
    isLoading: LoadingListBusinessPlanTemplate,
    refetch: refetchListBusinessPlanTemplate
  } = useGetListBusinessPlanTemplateQuery({
    pageNumber: 0,
    pageSize: 0
  });

  const [cloneBusinessPlanTemplate, { isLoading: LoadingCloneBusinessPlanTemplate }] =
    useCloneBusinessPlanTemplateMutation();

  const [deleteBusinessPlanTemplate, { isLoading: LoadingDeleteBusinessPlanTemplate }] =
    useDeleteBusinessPlanTemplateMutation();

  const [setDefaultBusinessPlanTemplate, { isLoading: LoadingSetDefaultBusinessPlanTemplate }] =
    useSetDefaultBusinessPlanTemplateMutation();

  const [deleteBusinessPlan, { isLoading: LoadingDeleteBusinessPlan }] = useDeleteBusinessPlanMutation();

  const handleChange: TableProps<BusinessPlan>["onChange"] = (pagination, filters) => {
    setFilteredInfo(filters);
  };

  const handleChangeTemplate: TableProps<BusinessPlanTemplate>["onChange"] = (pagination, filters) => {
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

  const handleChangeIsDefault = async (e: any, record: any) => {
    try {
      await setDefaultBusinessPlanTemplate({ businessPlanTemplateId: record.id }).unwrap();
    } catch (error: any) {
      await HandleError(error);
    } finally {
      refetchListBusinessPlanTemplate();
    }
  };

  const handleDeleteCashFlowTemplate = async (id: string) => {
    try {
      await deleteBusinessPlanTemplate({ businessPlanTemplateId: id }).unwrap();
    } catch (error: any) {
      await HandleError(error);
    } finally {
      refetchListBusinessPlanTemplate();
    }
  };

  const auditColumns = useAuditColumns(ListBusinessPlan?.listPayload || [], filteredInfo);

  const columns: TableColumnsType<BusinessPlan> = [
    // {
    //   title: t("Business-Plan.no"),
    //   key: "no",
    //   dataIndex: "no",
    //   width: 80,
    //   fixed: "left",
    //   className: "text-center",
    //   sorter: (a: any, b: any) => Number(a.no) - Number(b.no)
    // },
    {
      title: t("Business-Plan.referenceNumber"),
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
              setIsOpenAddBusinessPlan(true);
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
      title: t("Business-Plan.name"),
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
      title: t("Business-Plan.fromDate"),
      key: "fromDate",
      dataIndex: "fromDate",
      fixed: "left",
      className: "text-center",
      render: (text, record) => {
        return <div>{text ? dayjs(text).format(CONSTANTS.DATE_TIME_FORMAT) : "-"}</div>;
      },
      sorter: (a: any, b: any) => dayjs(a.fromDate).diff(dayjs(b.fromDate))
    },
    {
      title: t("Business-Plan.toDate"),
      key: "toDate",
      dataIndex: "toDate",
      fixed: "left",
      className: "text-center",
      render: (text, record) => {
        return <div>{text ? dayjs(text).format(CONSTANTS.DATE_TIME_FORMAT) : "-"}</div>;
      },
      sorter: (a: any, b: any) => dayjs(a.toDate).diff(dayjs(b.toDate))
    },
    ...auditColumns
  ];

  const auditColumnsTemplate = useAuditColumns(ListBusinessPlanTemplate?.listPayload || [], filteredInfoTemplate);

  const columnsTemplate: TableColumnsType<BusinessPlanTemplate> = [
    // {
    //   title: t("Business-Plan.no"),
    //   key: "no",
    //   dataIndex: "no",
    //   width: 80,
    //   align: "center",
    //   sorter: (a: any, b: any) => Number(a.no) - Number(b.no)
    // },
    {
      title: t("Business-Plan.business-plan-template-name"),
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
              setIsDefault(record.isDefault);
              setIsOpenAddBusinessPlanTemplate(true);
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
      title: t("Business-Plan.isDefault"),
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
      title: t("Business-Plan.action"),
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
              <DeleteOutlined /> {t("Business-Plan.delete")}
            </Button>
          </Popconfirm>
        );
      }
    }
  ];

  const propsTable: TableProps<BusinessPlan> = {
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
    loading: LoadingListBusinessPlan,
    dataSource: ListBusinessPlan?.listPayload?.map((item, index) => ({
      ...item,
      no: index + 1
    })),
    size: "middle",
    pagination: {
      current: pagination.current,
      pageSize: pagination.pageSize,
      total: ListBusinessPlan?.listPayload?.length || 0,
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
      showTotal: (total, range) => `${range[0]}-${range[1]} of ${total} ${t("Business-Plan.business-plan")}`
    }
  };

  const propsTableTemplate: TableProps<BusinessPlanTemplate> = {
    scroll: {
      x: "max-content"
    },
    bordered: true,
    rowKey: (record) => record.id,
    columns: columnsTemplate.map((item) => ({
      ellipsis: true,
      width: 150,
      ...item
    })),
    rowSelection: rowSelectionTemplate,
    onChange: handleChangeTemplate,
    loading: LoadingListBusinessPlanTemplate,
    dataSource: ListBusinessPlanTemplate?.listPayload?.map((item, index) => ({
      ...item,
      no: index + 1
    })),
    size: "middle",
    pagination: {
      current: paginationDetail.current,
      pageSize: paginationDetail.pageSize,
      total: ListBusinessPlanTemplate?.listPayload?.length || 0,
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
        `${range[0]}-${range[1]} of ${total} ${t("Business-Activity-Result.business-activity-result-template")}`
    }
  };

  const templateOptions =
    ListBusinessPlanTemplate?.listPayload?.map((x) => ({
      label: x.name,
      value: x.id
    })) || [];

  const handleCloneBusinessActivityResultTemplate = async (value: string) => {
    try {
      await cloneBusinessPlanTemplate({ businessPlanTemplateId: value }).unwrap();
    } catch (error: any) {
      await HandleError(error);
    } finally {
      refetchListBusinessPlanTemplate();
      setIsModalOpen(false);
    }
  };

  return (
    <Spin
      spinning={
        LoadingListBusinessPlan ||
        LoadingListBusinessPlanTemplate ||
        LoadingCloneBusinessPlanTemplate ||
        LoadingSetDefaultBusinessPlanTemplate ||
        LoadingDeleteBusinessPlanTemplate ||
        LoadingDeleteBusinessPlan
      }
    >
      <DrawerContent
        visible={isOpenAddBusinessPlan}
        onClose={() => setIsOpenAddBusinessPlan(false)}
        title={t("Business-Plan.business-plan")}
        width={"100%"}
      >
        <NewAndUpdateBusinessPlan setVisible={setIsOpenAddBusinessPlan} id={id} refetch={refetchListBusinessPlan} />
      </DrawerContent>

      {/* <DrawerContent
        visible={isOpenAddBusinessPlan}
        onClose={() => setIsOpenAddBusinessPlan(false)}
        title={t("Business-Plan.business-plan")}
        width={"100%"}
      >
        <NewAndUpdateBusinessPlan_OK />
      </DrawerContent> */}

      <DrawerContent
        visible={isOpenAddBusinessPlanTemplate}
        onClose={() => setIsOpenAddBusinessPlanTemplate(false)}
        title={t("Business-Plan.business-plan-template")}
        width={"100%"}
      >
        <NewAndUpdateBusinessPlanTemplate
          setVisible={setIsOpenAddBusinessPlanTemplate}
          id={idTemplate}
          refetchListBusinessPlanTemplate={refetchListBusinessPlanTemplate}
          isDefault={isDefault}
        />
      </DrawerContent>

      <Modal
        title={t("Business-Plan.select-template")}
        open={isModalOpen}
        onOk={() => {
          if (!selectedTemplate) return;
          handleCloneBusinessActivityResultTemplate(selectedTemplate);
        }}
        onCancel={() => setIsModalOpen(false)}
        okText={t("Business-Plan.confirm")}
        cancelText={t("Business-Plan.cancel")}
      >
        <Select
          value={selectedTemplate}
          style={{ width: "100%" }}
          placeholder={t("Business-Plan.select-template")}
          onChange={(value) => setSelectedTemplate(value)}
          options={templateOptions}
          loading={LoadingListBusinessPlanTemplate || LoadingCloneBusinessPlanTemplate}
        />
      </Modal>

      <Tabs defaultActiveKey="1" type="card" size="large" tabBarStyle={{ color: "#8D949C" }} style={{ width: "100%" }}>
        {/* Tab 1: Business Plan */}
        <Tabs.TabPane tab={t("Business-Plan.business-plan")} key="1">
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
                    setIsOpenAddBusinessPlan(true);
                  }}
                  icon={<PlusCircleOutlined />}
                  type="primary"
                >
                  {t("Business-Plan.add")}
                </Button>
                <Popconfirm
                  title="Bạn có chắc chắn không ?"
                  okText="Có"
                  cancelText="Không"
                  disabled={!(selectedRowKeys.length > 0)}
                  onConfirm={async () => {
                    try {
                      const result = await deleteBusinessPlan({
                        ids: selectedRowKeys as string[]
                      }).unwrap();
                      if (result.success) return setSelectedRowKeys([]);
                    } catch (e: any) {
                      await HandleError(e);
                    } finally {
                      refetchListBusinessPlan();
                    }
                  }}
                >
                  <Button danger type="primary" disabled={!(selectedRowKeys.length > 0)} icon={<DeleteOutlined />}>
                    Xóa {selectedRowKeys.length} mục
                  </Button>
                </Popconfirm>
                {/* <Button type="default" icon={<Icon icon="mdi:magnify" />}>
                  {t("Business-Plan.search")}
                </Button> */}
              </Space>
              <Card bordered={false} className="criclebox">
                <Table {...propsTable} />
              </Card>
            </Col>
          </Row>
        </Tabs.TabPane>

        {/* Tab 2: Business Activity Result Template */}
        <Tabs.TabPane tab={t("Business-Plan.business-plan-template")} key="2">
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
                  {t("Business-Activity-Result.add")}
                </Button>

                {/* <Button type="default" icon={<Icon icon="mdi:magnify" />}>
                  {t("Business-Activity-Result.search")}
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
export const BusinessPlanPage = WithErrorBoundaryCustom(_BusinessPlanPage);
