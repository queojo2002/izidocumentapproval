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
  useCloneAccountingBalanceSheetTemplateMutation,
  useDeleteAccountingBalanceSheetMutation,
  useDeleteAccountingBalanceSheetTemplateMutation,
  useGetListAccountingBalanceSheetQuery,
  useGetListAccountingBalanceSheetTemplateQuery,
  useSetDefaultAccountBalanceSheetTemplateMutation
} from "~/API/services/AccountingBalanceSheet.service";
import { useAuditColumns } from "~/hooks/useAuditColumns";
import type AccountingBalanceSheet from "~/models/AccountingBalanceSheet";
import { AccountingBalanceSheetTemplate } from "~/models/AccountingBalanceSheet";
import { HandleError } from "~/package/admin/components";
import { DrawerContent } from "~/package/admin/components/DrawerContent/DrawerContent";
import WithErrorBoundaryCustom from "~/units/errorBounDary/WithErrorBoundaryCustom";
import { NewAndUpdateAccountingBalanceSheet } from "../components/NewAndUpdateAccountingBalanceSheet";
import { NewAndUpdateAccountingBalanceSheetTemplate } from "../components/NewAndUpdateAccountingBalanceSheetTemplate";

interface DocumentProps {
  type?: number;
}

const _AccountingBalanceSheets = ({ type }: DocumentProps) => {
  const { t } = useTranslation();
  const [id, setId] = useState<string | undefined>(undefined);
  const [idTemplate, setIdTemplate] = useState<string | undefined>(undefined);
  const [isModalOpen, setIsModalOpen] = useState(false);
  const [selectedTemplate, setSelectedTemplate] = useState<string | undefined>(undefined);
  const [filteredInfo, setFilteredInfo] = useState<Record<string, FilterValue | null>>({});
  const [filteredInfoTemplate, setFilteredInfoTemplate] = useState<Record<string, FilterValue | null>>({});
  const [selectedRowKeys, setSelectedRowKeys] = useState<React.Key[]>([]);
  const [selectedRowKeysTemplate, setSelectedRowKeysTemplate] = useState<React.Key[]>([]);
  const [isOpenAddAccountingBalanceSheet, setIsOpenAddAccountingBalanceSheet] = useState<boolean>(false);
  const [isOpenAddAccountingBalanceSheetTemplate, setIsOpenAddAccountingBalanceSheetTemplate] =
    useState<boolean>(false);

  const [pagination, setPagination] = useState({
    current: 1,
    pageSize: 10
  });
  const [paginationDetail, setPaginationDetail] = useState({
    current: 1,
    pageSize: 10
  });

  const {
    data: ListAccountingBalanceSheet,
    isLoading: LoadingListAccountingBalanceSheet,
    refetch: refetchListAccountingBalanceSheet
  } = useGetListAccountingBalanceSheetQuery({
    pageNumber: 0,
    pageSize: 0
  });
  const {
    data: ListAccountingBalanceSheetTemplate,
    isLoading: LoadingListAccountingBalanceSheetTemplate,
    refetch: refetchListAccountingBalanceSheetTemplate
  } = useGetListAccountingBalanceSheetTemplateQuery({
    pageNumber: 0,
    pageSize: 0
  });

  const [cloneAccountingBalanceSheetTemplate, { isLoading: LoadingCloneAccountingBalanceSheetTemplate }] =
    useCloneAccountingBalanceSheetTemplateMutation();

  const [setDefaultAccountBalanceSheetTemplate, { isLoading: LoadingSetDefaultAccountBalanceSheetTemplate }] =
    useSetDefaultAccountBalanceSheetTemplateMutation();

  const [deleteAccountingBalanceSheetTemplate, { isLoading: LoadingDeleteAccountingBalanceSheetTemplate }] =
    useDeleteAccountingBalanceSheetTemplateMutation();

  const [deleteListAccountingBalanceSheet, { isLoading: LoadingDeleteListAccountingBalanceSheet }] =
    useDeleteAccountingBalanceSheetMutation();

  const handleChange: TableProps<AccountingBalanceSheet>["onChange"] = (pagination, filters) => {
    setFilteredInfo(filters);
  };

  const handleChangeTemplate: TableProps<AccountingBalanceSheetTemplate>["onChange"] = (pagination, filters) => {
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

  const auditColumns = useAuditColumns(ListAccountingBalanceSheet?.listPayload || [], filteredInfo);

  const columns: TableColumnsType<AccountingBalanceSheet> = [
    // {
    //   title: t("Accountting-Balance-Sheet.no"),
    //   key: "no",
    //   dataIndex: "no",
    //   width: 80,
    //   fixed: "left",
    //   className: "text-center",
    //   sorter: (a: any, b: any) => Number(a.no) - Number(b.no)
    // },
    {
      title: t("Accountting-Balance-Sheet.referenceNumber"),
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
              setId(record.id);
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
      title: t("Accountting-Balance-Sheet.balance_name"),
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
      title: t("Accountting-Balance-Sheet.year"),
      key: "year",
      dataIndex: "year",
      width: 80,
      fixed: "left",
      className: "text-center",
      sorter: (a: any, b: any) => Number(a.no) - Number(b.no)
    },
    {
      title: t("Accountting-Balance-Sheet.status"),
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
      await setDefaultAccountBalanceSheetTemplate({ id: record.id }).unwrap();
    } catch (error: any) {
      await HandleError(error);
    } finally {
      refetchListAccountingBalanceSheetTemplate();
    }
  };

  const auditColumnsTemplate = useAuditColumns(
    ListAccountingBalanceSheetTemplate?.listPayload || [],
    filteredInfoTemplate
  );

  const columnsTemplate: TableColumnsType<AccountingBalanceSheetTemplate> = [
    // {
    //   title: t("Accountting-Balance-Sheet.no"),
    //   key: "no",
    //   dataIndex: "no",
    //   width: 80,
    //   align: "center",
    //   sorter: (a: any, b: any) => Number(a.no) - Number(b.no)
    // },

    {
      title: t("Accountting-Balance-Sheet.balance_template_name"),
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
              setIdTemplate(record.id);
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
      title: t("Accountting-Balance-Sheet.isDefault"),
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
      title: t("Accountting-Balance-Sheet.action"),
      key: "action",
      dataIndex: "action",
      width: 150,
      align: "center",
      render: (text, record) => {
        return (
          <Popconfirm
            title={`Bạn có chắc chắn muốn xóa ${record.name} không?`}
            onConfirm={() => handleDeleteAccountingBalanceSheetTemplate(record.id!)}
          >
            <Button danger type="default" size="small">
              <DeleteOutlined /> Xóa
            </Button>
          </Popconfirm>
        );
      }
    }
  ];

  const propsTable: TableProps<AccountingBalanceSheet> = {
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
    loading: LoadingListAccountingBalanceSheet,
    dataSource: ListAccountingBalanceSheet?.listPayload?.map((item, index) => ({
      ...item,
      no: index + 1
    })),
    size: "middle",
    pagination: {
      current: pagination.current,
      pageSize: pagination.pageSize,
      total: ListAccountingBalanceSheet?.listPayload?.length || 0,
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

  const propsTableTemplate: TableProps<AccountingBalanceSheetTemplate> = {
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
    loading: LoadingListAccountingBalanceSheetTemplate,
    dataSource: ListAccountingBalanceSheetTemplate?.listPayload?.map((item, index) => ({
      ...item,
      no: index + 1
    })),
    size: "middle",
    pagination: {
      current: paginationDetail.current,
      pageSize: paginationDetail.pageSize,
      total: ListAccountingBalanceSheetTemplate?.listPayload?.length || 0,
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
    ListAccountingBalanceSheetTemplate?.listPayload?.map((x) => ({
      label: x.name,
      value: x.id
    })) || [];

  const handleCloneAccountingBalanceSheetTemplate = async (value: string) => {
    try {
      await cloneAccountingBalanceSheetTemplate({ id: value }).unwrap();
    } catch (error: any) {
      await HandleError(error);
    } finally {
      refetchListAccountingBalanceSheetTemplate();
      setIsModalOpen(false);
    }
  };

  const handleDeleteAccountingBalanceSheetTemplate = async (id: string) => {
    try {
      await deleteAccountingBalanceSheetTemplate({ id }).unwrap();
    } catch (error: any) {
      await HandleError(error);
    } finally {
      refetchListAccountingBalanceSheetTemplate();
    }
  };

  return (
    <Spin
      spinning={
        LoadingListAccountingBalanceSheet ||
        LoadingListAccountingBalanceSheetTemplate ||
        LoadingCloneAccountingBalanceSheetTemplate ||
        LoadingSetDefaultAccountBalanceSheetTemplate ||
        LoadingDeleteAccountingBalanceSheetTemplate ||
        LoadingDeleteListAccountingBalanceSheet
      }
    >
      <DrawerContent
        visible={isOpenAddAccountingBalanceSheet}
        onClose={() => setIsOpenAddAccountingBalanceSheet(false)}
        title="Bảng cân đối kế toán"
        width={"100%"}
      >
        <NewAndUpdateAccountingBalanceSheet setVisible={setIsOpenAddAccountingBalanceSheet} id={id} />
      </DrawerContent>
      <DrawerContent
        visible={isOpenAddAccountingBalanceSheetTemplate}
        onClose={() => setIsOpenAddAccountingBalanceSheetTemplate(false)}
        title="Mẫu bảng cân đối kế toán"
        width={"100%"}
      >
        <NewAndUpdateAccountingBalanceSheetTemplate
          setVisible={setIsOpenAddAccountingBalanceSheetTemplate}
          id={idTemplate}
        />
      </DrawerContent>

      <Modal
        title="Chọn mẫu"
        open={isModalOpen}
        onOk={() => {
          if (!selectedTemplate) return;
          handleCloneAccountingBalanceSheetTemplate(selectedTemplate);
        }}
        onCancel={() => setIsModalOpen(false)}
        okText="Xác nhận"
        cancelText="Hủy"
      >
        <Select
          value={selectedTemplate}
          style={{ width: "100%" }}
          placeholder={t("Accountting-Balance-Sheet.select-template")}
          onChange={(value) => setSelectedTemplate(value)}
          options={templateOptions}
          loading={LoadingListAccountingBalanceSheetTemplate || LoadingCloneAccountingBalanceSheetTemplate}
        />
      </Modal>

      <Tabs defaultActiveKey="1" type="card" size="large" tabBarStyle={{ color: "#8D949C" }} style={{ width: "100%" }}>
        <Tabs.TabPane tab="Bảng cân đối kế toán" key="1">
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
                  Thêm mới
                </Button>
                {/* <Button type="default" icon={<Icon icon="mdi:magnify" />}>
                  Tìm kiếm
                </Button> */}
                <Popconfirm
                  title="Bạn có chắc chắn không ?"
                  okText="Có"
                  cancelText="Không"
                  disabled={!(selectedRowKeys.length > 0)}
                  onConfirm={async () => {
                    try {
                      const result = await deleteListAccountingBalanceSheet({
                        ids: selectedRowKeys as string[]
                      }).unwrap();
                      if (result.success) return setSelectedRowKeys([]);
                    } catch (e: any) {
                      await HandleError(e);
                    } finally {
                      refetchListAccountingBalanceSheet();
                    }
                  }}
                >
                  <Button danger type="primary" disabled={!(selectedRowKeys.length > 0)} icon={<DeleteOutlined />}>
                    Xóa {selectedRowKeys.length} mục
                  </Button>
                </Popconfirm>
              </Space>
              <Card bordered={false} className="criclebox">
                <Table {...propsTable} />
              </Card>
            </Col>
          </Row>
        </Tabs.TabPane>

        {/* Tab 2: General Journal Detail */}
        <Tabs.TabPane tab="Mẫu bảng cân đối kế toán" key="2">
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
                  Thêm mới mẫu
                </Button>

                {/* <Button type="default" icon={<Icon icon="mdi:magnify" />}>
                  Tìm kiếm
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
export const AccountingBalanceSheets = WithErrorBoundaryCustom(_AccountingBalanceSheets);
