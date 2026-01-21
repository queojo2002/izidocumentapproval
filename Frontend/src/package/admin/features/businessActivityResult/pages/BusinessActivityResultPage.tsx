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
  useCloneBusinessActivityResultTemplateMutation,
  useDeleteBusinessActivityResultMutation,
  useDeleteBusinessActivityResultTemplateMutation,
  useGetListBusinessActivityResultQuery,
  useGetListBusinessActivityResultTemplateQuery,
  useSetDefaultBusinessActivityResultTemplateMutation
} from "~/API/services/BusinessActivityResult.service";
import { useAuditColumns } from "~/hooks/useAuditColumns";
import BusinessActivityResultTemplate, { BusinessActivityResult } from "~/models/businessActivityResultDTO";
import { HandleError } from "~/package/admin/components";
import { DrawerContent } from "~/package/admin/components/DrawerContent/DrawerContent";
import WithErrorBoundaryCustom from "~/units/errorBounDary/WithErrorBoundaryCustom";
import { NewAndUpdateBusinessActivityResult } from "../components/NewAndUpdateBusinessActivityResult";
import { NewAndUpdateBusinessActivityResultTemplate } from "../components/NewAndUpdateBusinessActivityResultTemplate";

const _BusinessActivityResult = () => {
  const { t } = useTranslation();
  const [id, setId] = useState<string | undefined>(undefined);
  const [idTemplate, setIdTemplate] = useState<string | undefined>(undefined);
  const [isModalOpen, setIsModalOpen] = useState(false);
  const [selectedTemplate, setSelectedTemplate] = useState<string | undefined>(undefined);
  const [isOpenAddBusinessActivityResult, setIsOpenAddBusinessActivityResult] = useState<boolean>(false);
  const [isOpenAddBusinessActivityResultTemplate, setIsOpenAddBusinessActivityResultTemplate] =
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
    data: ListBusinessActivityResult,
    isLoading: LoadingListBusinessActivityResult,
    refetch: refetchListBusinessActivityResult
  } = useGetListBusinessActivityResultQuery({
    pageNumber: 0,
    pageSize: 0
  });

  const {
    data: ListBusinessActivityResultTemplate,
    isLoading: LoadingListBusinessActivityResultTemplate,
    refetch: refetchListBusinessActivityResultTemplate
  } = useGetListBusinessActivityResultTemplateQuery({
    pageNumber: 0,
    pageSize: 0
  });

  const [cloneBusinessActivityResultTemplate, { isLoading: LoadingCloneBusinessActivityResultTemplate }] =
    useCloneBusinessActivityResultTemplateMutation();

  const [deleteBusinessActivityResultTemplate, { isLoading: LoadingDeleteBusinessActivityResultTemplate }] =
    useDeleteBusinessActivityResultTemplateMutation();

  const [setDefaultBusinessActivityResultTemplate, { isLoading: LoadingSetDefaultBusinessActivityResultTemplate }] =
    useSetDefaultBusinessActivityResultTemplateMutation();

  const [deleteListBusinessActivityResult, { isLoading: LoadingDeleteListBusinessActivityResult }] =
    useDeleteBusinessActivityResultMutation();

  const handleChange: TableProps<BusinessActivityResult>["onChange"] = (pagination, filters) => {
    setFilteredInfo(filters);
  };

  const handleChangeTemplate: TableProps<BusinessActivityResultTemplate>["onChange"] = (pagination, filters) => {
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

  const auditColumns = useAuditColumns(ListBusinessActivityResult?.listPayload || [], filteredInfo);

  const columns: TableColumnsType<BusinessActivityResult> = [
    // {
    //   title: t("Business-Activity-Result.no"),
    //   key: "no",
    //   dataIndex: "no",
    //   width: 80,
    //   fixed: "left",
    //   className: "text-center",
    //   sorter: (a: any, b: any) => Number(a.no) - Number(b.no)
    // },
    {
      title: t("Business-Activity-Result.referenceNumber"),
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
              setIsOpenAddBusinessActivityResult(true);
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
      title: t("Business-Activity-Result.name"),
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
      title: t("Business-Activity-Result.year"),
      key: "year",
      dataIndex: "year",
      width: 80,
      fixed: "left",
      className: "text-center",
      sorter: (a: any, b: any) => Number(a.no) - Number(b.no)
    },
    {
      title: t("Business-Activity-Result.status"),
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
      await setDefaultBusinessActivityResultTemplate({ id: record.id }).unwrap();
    } catch (error: any) {
      await HandleError(error);
    } finally {
      refetchListBusinessActivityResultTemplate();
    }
  };

  const handleDeleteCashFlowTemplate = async (id: string) => {
    try {
      await deleteBusinessActivityResultTemplate({ id }).unwrap();
    } catch (error: any) {
      await HandleError(error);
    } finally {
      refetchListBusinessActivityResultTemplate();
    }
  };

  const auditColumnsTemplate = useAuditColumns(
    ListBusinessActivityResultTemplate?.listPayload || [],
    filteredInfoTemplate
  );

  const columnsTemplate: TableColumnsType<BusinessActivityResultTemplate> = [
    // {
    //   title: t("Business-Activity-Result.no"),
    //   key: "no",
    //   dataIndex: "no",
    //   width: 80,
    //   align: "center",
    //   sorter: (a: any, b: any) => Number(a.no) - Number(b.no)
    // },
    {
      title: t("Business-Activity-Result.business-activity-result-template-name"),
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
              setIsOpenAddBusinessActivityResultTemplate(true);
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
      title: t("Business-Activity-Result.isDefault"),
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
      title: t("Business-Activity-Result.action"),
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

  const propsTable: TableProps<BusinessActivityResult> = {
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
    loading: LoadingListBusinessActivityResult,
    dataSource: ListBusinessActivityResult?.listPayload?.map((item, index) => ({
      ...item,
      no: index + 1
    })),
    size: "middle",
    pagination: {
      current: pagination.current,
      pageSize: pagination.pageSize,
      total: ListBusinessActivityResult?.listPayload?.length || 0,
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
        `${range[0]}-${range[1]} of ${total} ${t("Business-Activity-Result.business-activity-result")}`
    }
  };

  const propsTableTemplate: TableProps<BusinessActivityResultTemplate> = {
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
    loading: LoadingListBusinessActivityResultTemplate,
    dataSource: ListBusinessActivityResultTemplate?.listPayload?.map((item, index) => ({
      ...item,
      no: index + 1
    })),
    size: "middle",
    pagination: {
      current: paginationDetail.current,
      pageSize: paginationDetail.pageSize,
      total: ListBusinessActivityResultTemplate?.listPayload?.length || 0,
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
    ListBusinessActivityResultTemplate?.listPayload?.map((x) => ({
      label: x.name,
      value: x.id
    })) || [];

  const handleCloneBusinessActivityResultTemplate = async (value: string) => {
    try {
      await cloneBusinessActivityResultTemplate({ id: value }).unwrap();
    } catch (error: any) {
      await HandleError(error);
    } finally {
      refetchListBusinessActivityResultTemplate();
      setIsModalOpen(false);
    }
  };

  return (
    <Spin
      spinning={
        LoadingListBusinessActivityResult ||
        LoadingListBusinessActivityResultTemplate ||
        LoadingCloneBusinessActivityResultTemplate ||
        LoadingSetDefaultBusinessActivityResultTemplate ||
        LoadingDeleteBusinessActivityResultTemplate ||
        LoadingDeleteListBusinessActivityResult
      }
    >
      <DrawerContent
        visible={isOpenAddBusinessActivityResult}
        onClose={() => setIsOpenAddBusinessActivityResult(false)}
        title={t("Business-Activity-Result.business-activity-result")}
        width={"100%"}
      >
        <NewAndUpdateBusinessActivityResult setVisible={setIsOpenAddBusinessActivityResult} id={id} />
      </DrawerContent>
      <DrawerContent
        visible={isOpenAddBusinessActivityResultTemplate}
        onClose={() => setIsOpenAddBusinessActivityResultTemplate(false)}
        title={t("Business-Activity-Result.business-activity-result-template")}
        width={"100%"}
      >
        <NewAndUpdateBusinessActivityResultTemplate
          setVisible={setIsOpenAddBusinessActivityResultTemplate}
          id={idTemplate}
          refetchListBusinessActivityResultTemplate={refetchListBusinessActivityResultTemplate}
        />
      </DrawerContent>

      <Modal
        title="Chọn mẫu"
        open={isModalOpen}
        onOk={() => {
          if (!selectedTemplate) return;
          handleCloneBusinessActivityResultTemplate(selectedTemplate);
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
          loading={LoadingListBusinessActivityResultTemplate || LoadingCloneBusinessActivityResultTemplate}
        />
      </Modal>

      <Tabs defaultActiveKey="1" type="card" size="large" tabBarStyle={{ color: "#8D949C" }} style={{ width: "100%" }}>
        {/* Tab 1: Business Activity Result */}
        <Tabs.TabPane tab={t("Business-Activity-Result.business-activity-result")} key="1">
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
                    setIsOpenAddBusinessActivityResult(true);
                  }}
                  icon={<PlusCircleOutlined />}
                  type="primary"
                >
                  {t("Business-Activity-Result.add")}
                </Button>
                <Popconfirm
                  title="Bạn có chắc chắn không ?"
                  okText="Có"
                  cancelText="Không"
                  disabled={!(selectedRowKeys.length > 0)}
                  onConfirm={async () => {
                    try {
                      const result = await deleteListBusinessActivityResult({
                        ids: selectedRowKeys as string[]
                      }).unwrap();
                      if (result.success) return setSelectedRowKeys([]);
                    } catch (e: any) {
                      await HandleError(e);
                    } finally {
                      refetchListBusinessActivityResult();
                    }
                  }}
                >
                  <Button danger type="primary" disabled={!(selectedRowKeys.length > 0)} icon={<DeleteOutlined />}>
                    Xóa {selectedRowKeys.length} mục
                  </Button>
                </Popconfirm>
                {/* <Button type="default" icon={<Icon icon="mdi:magnify" />}>
                  {t("Business-Activity-Result.search")}
                </Button> */}
              </Space>
              <Card bordered={false} className="criclebox">
                <Table {...propsTable} />
              </Card>
            </Col>
          </Row>
        </Tabs.TabPane>

        {/* Tab 2: Business Activity Result Template */}
        <Tabs.TabPane tab={t("Business-Activity-Result.business-activity-result-template")} key="2">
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
export const BusinessActivityResultPage = WithErrorBoundaryCustom(_BusinessActivityResult);
