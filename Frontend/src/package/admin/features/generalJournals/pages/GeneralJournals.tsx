import { EditOutlined, EyeOutlined, FileExcelOutlined, PlusCircleOutlined, SettingOutlined } from "@ant-design/icons";
import { Icon } from "@iconify/react";
import {
  Button,
  Card,
  Col,
  Divider,
  Dropdown,
  Menu,
  Row,
  Space,
  Spin,
  Table,
  TableColumnsType,
  TableProps,
  Tabs
} from "antd";
import dayjs from "dayjs";
import { useEffect, useState } from "react";
import { useTranslation } from "react-i18next";
import { useGetListFinancialAccountQuery } from "~/API/services/FinancialAccountApis.service";
import {
  DownloadGeneralJournalsFile,
  useGetListGeneralJournalsQuery,
  useSearchGeneralJournalDetailsQuery
} from "~/API/services/GeneralJournalsApis.service";
import GeneralJournal, { GeneralJournalDetail, SearchGeneralJournalDetailArgs } from "~/models/generalJournal";
import { DrawerContent } from "~/package/admin/components/DrawerContent/DrawerContent";
import { HandleError } from "~/package/admin/components/HandleError/HandleError";
import { ModalContent } from "~/package/admin/components/ModalContent/ModalContent";
import { GeneralJournalsDraft } from "~/Routes/ListComponentLazy";
import CONSTANTS from "~/units/constants";
import WithErrorBoundaryCustom from "~/units/errorBounDary/WithErrorBoundaryCustom";
import { formatCurrencyVND } from "~/units/helpers";
import { GeneralJournalDetailView } from "../components/GeneralJournalDetailView";
import { NewAndUpdateGeneralJournals } from "../components/NewAndUpdateGeneralJournals";
import { SearchGeneralJournalDetail } from "../components/SearchGeneralJournalDetail";

interface DocumentProps {
  type?: number;
}

const _GeneralJournals = ({ type }: DocumentProps) => {
  const { t } = useTranslation();
  const [id, setId] = useState<string | undefined>(undefined);
  const [idDetail, setIdDetail] = useState<string | null>(null);
  const [isOpenAddGeneralJournal, setIsOpenAddGeneralJournal] = useState<boolean>(false);
  const [isOpenGeneralJournalDetail, setIsOpenGeneralJournalDetail] = useState<boolean>(false);
  const [isOpenSearchGeneralJournalDetail, setIsOpenSearchGeneralJournalDetail] = useState<boolean>(false);
  const [loadingExport, setLoadingExport] = useState<boolean>(false);
  const [loadingImport] = useState<boolean>(false);

  const initialSearchGeneralJournalDetail: SearchGeneralJournalDetailArgs = {
    pageSize: 10,
    pageNumber: 1,
    departmentId: null,
    objectMasterId: null,
    fromDateOfPeriod: null,
    toDateOfPeriod: null,
    fromDocumentDate: null,
    toDocumentDate: null,
    documentNo: null,
    debitAccounts: null,
    creditAccounts: null
  };
  const [searchGeneralJournalDetail, setSearchGeneralJournalDetail] = useState<SearchGeneralJournalDetailArgs>(
    initialSearchGeneralJournalDetail
  );

  const [generalJournalDetails, setGeneralJournalDetails] = useState<GeneralJournalDetail[]>([]);
  const [generalJournalDetailsTotal, setGeneralJournalDetailsTotal] = useState<number>(0);

  const [pagination, setPagination] = useState({
    current: 1,
    pageSize: 10
  });

  const { data: ListGeneralJournals, isLoading: LoadingListGeneralJournals } = useGetListGeneralJournalsQuery({
    pageNumber: 0,
    pageSize: 0
  });

  const { data: ListGeneralJournalDetails, isLoading: LoadingListGeneralJournalDetails } =
    useSearchGeneralJournalDetailsQuery(searchGeneralJournalDetail);

  const { data: ListFinancialAccounts, isLoading: LoadingListFinancialAccounts } = useGetListFinancialAccountQuery({
    pageNumber: 0,
    pageSize: 0
  });

  const menuAction = (record: GeneralJournalDetail) => (
    <Menu>
      <Menu.Item
        key="1"
        icon={<EditOutlined />}
        onClick={() => {
          setId(record.generalJournalId);
          setIsOpenAddGeneralJournal(true);
        }}
      >
        Chỉnh sửa
      </Menu.Item>
    </Menu>
  );

  const columns: TableColumnsType<GeneralJournal> = [
    {
      title: t("GeneralJournal.no"),
      key: "no",
      dataIndex: "no",
      width: 80,
      fixed: "left",
      className: "text-center",
      sorter: (a: any, b: any) => Number(a.no) - Number(b.no)
    },
    {
      title: t("GeneralJournal.documentNo"),
      key: "documentNo",
      dataIndex: "documentNo",
      width: 150,
      fixed: "left",
      render: (text, record) => {
        return (
          <Button
            type="link"
            size="small"
            onClick={() => {
              setId(record.id);
              setIsOpenAddGeneralJournal(true);
            }}
          >
            <EyeOutlined />
            {text}
          </Button>
        );
      },
      sorter: (a, b) => a.documentNo.localeCompare(b.documentNo)
    },
    {
      title: t("GeneralJournal.documentDate"),
      key: "documentDate",
      dataIndex: "documentDate",
      width: 150,
      align: "center",
      render: (text, record) => {
        return <div>{dayjs(text).format(CONSTANTS.DATE_TIME_FORMAT)}</div>;
      },
      sorter: (a, b) => dayjs(a.documentDate).diff(dayjs(b.documentDate))
    },
    {
      title: t("GeneralJournal.dateOfPeriod"),
      key: "dateOfPeriod",
      dataIndex: "dateOfPeriod",
      width: 150,
      align: "center",
      render: (text, record) => {
        return <div>{dayjs(text).format(CONSTANTS.DATE_TIME_FORMAT)}</div>;
      },
      sorter: (a, b) => dayjs(a.dateOfPeriod).diff(dayjs(b.dateOfPeriod))
    },
    {
      title: t("GeneralJournal.totalAmount"),
      key: "totalAmount",
      dataIndex: "totalAmount",
      width: 150,
      align: "right",
      render: (text, record) => {
        return <div>{formatCurrencyVND(text)}</div>;
      },
      sorter: (a, b) => a.totalAmount - b.totalAmount
    },
    {
      title: t("GeneralJournal.description"),
      key: "description",
      dataIndex: "description",
      width: 350,
      align: "center",
      render: (text, record) => {
        return <div>{text}</div>;
      }
    },
    {
      title: t("GeneralJournal.created"),
      key: "created",
      dataIndex: "created",
      width: 150,
      align: "center",
      render: (text, record) => {
        return <div>{dayjs(text).format(CONSTANTS.DATE_TIME_FORMAT)}</div>;
      },
      sorter: (a, b) => dayjs(a.created).diff(dayjs(b.created))
    },
    {
      title: t("GeneralJournal.created-by"),
      key: "createdByFullName",
      dataIndex: "createdByFullName",
      width: 250,
      align: "center",
      render: (text, record) => {
        return <div>{text}</div>;
      },
      sorter: (a, b) => a.createdByFullName.localeCompare(b.createdByFullName)
    },
    {
      title: t("GeneralJournal.modified-by"),
      key: "modifiedByFullName",
      dataIndex: "modifiedByFullName",
      width: 250,
      align: "center",
      render: (text, record) => {
        return <div>{text}</div>;
      },
      sorter: (a, b) => a.modifiedByFullName.localeCompare(b.modifiedByFullName)
    }
  ];

  const columnsDetail: TableColumnsType<GeneralJournalDetail> = [
    {
      title: t("GeneralJournal.no"),
      key: "no",
      dataIndex: "no",
      width: 80,
      fixed: "left",
      className: "text-center",
      sorter: (a: any, b: any) => Number(a.no) - Number(b.no)
    },
    {
      title: t("GeneralJournal.documentNo"),
      key: "documentNo",
      dataIndex: "documentNo",
      width: 150,
      fixed: "left",
      render: (text, record) => {
        return (
          <Button
            type="link"
            size="small"
            onClick={() => {
              setIdDetail(record.id);
              setIsOpenGeneralJournalDetail(true);
            }}
          >
            <EyeOutlined />
            {text}
          </Button>
        );
      },
      sorter: (a, b) => a.documentNo.localeCompare(b.documentNo)
    },
    {
      title: t("GeneralJournal.documentDate"),
      key: "documentDate",
      dataIndex: "documentDate",
      width: 150,
      align: "center",
      render: (text, record) => {
        return <div>{dayjs(text).format(CONSTANTS.DATE_TIME_FORMAT)}</div>;
      },
      sorter: (a, b) => dayjs(a.documentDate).diff(dayjs(b.documentDate))
    },
    {
      title: t("GeneralJournal.dateOfPeriod"),
      key: "dateOfPeriod",
      dataIndex: "dateOfPeriod",
      width: 150,
      align: "center",
      render: (text, record) => {
        return <div>{dayjs(text).format(CONSTANTS.DATE_TIME_FORMAT)}</div>;
      },
      sorter: (a, b) => dayjs(a.dateOfPeriod).diff(dayjs(b.dateOfPeriod))
    },
    {
      title: t("GeneralJournal.amount"),
      key: "amount",
      dataIndex: "amount",
      width: 150,
      align: "right",
      render: (text, record) => {
        return <div>{formatCurrencyVND(text)}</div>;
      },
      sorter: (a, b) => a.amount - b.amount
    },
    {
      title: t("GeneralJournal.debitAccount"),
      key: "debitAccount",
      dataIndex: "debitAccount",
      width: 150,
      align: "center",
      render: (text, record) => {
        return (
          <div>
            {ListFinancialAccounts?.listPayload?.find((item) => item.id === record.debitAccountId)?.accountNo || ""}
          </div>
        );
      }
    },
    {
      title: t("GeneralJournal.creditAccount"),
      key: "creditAccount",
      dataIndex: "creditAccount",
      width: 150,
      align: "center",
      render: (text, record) => {
        return (
          <div>
            {ListFinancialAccounts?.listPayload?.find((item) => item.id === record.creditAccountId)?.accountNo || ""}
          </div>
        );
      }
    },
    {
      title: t("GeneralJournal.description"),
      key: "description",
      dataIndex: "description",
      width: 350,
      align: "center",
      render: (text, record) => {
        return <div>{text}</div>;
      }
    },
    {
      title: t("GeneralJournal.created"),
      key: "created",
      dataIndex: "created",
      width: 150,
      align: "center",
      render: (text, record) => {
        return <div>{dayjs(text).format(CONSTANTS.DATE_TIME_FORMAT)}</div>;
      },
      sorter: (a, b) => dayjs(a.created).diff(dayjs(b.created))
    },
    {
      title: t("GeneralJournal.created-by"),
      key: "createdByFullName",
      dataIndex: "createdByFullName",
      width: 250,
      align: "center",
      render: (text, record) => {
        return <div>{text}</div>;
      },
      sorter: (a, b) => a.createdByFullName.localeCompare(b.createdByFullName)
    },
    {
      title: t("GeneralJournal.modified-by"),
      key: "modifiedByFullName",
      dataIndex: "modifiedByFullName",
      width: 250,
      align: "center",
      render: (text, record) => {
        return <div>{text}</div>;
      },
      sorter: (a, b) => a.modifiedByFullName.localeCompare(b.modifiedByFullName)
    },
    {
      title: "Hiệu chỉnh",
      dataIndex: "Action",
      key: "Action",
      fixed: "right",
      width: "6%",
      align: "center",
      render: (_, record) => (
        <Space size="middle">
          <Dropdown overlay={menuAction(record)} trigger={["click"]} placement={"bottomCenter"}>
            <SettingOutlined style={{ fontSize: 20 }} />
          </Dropdown>
        </Space>
      )
    }
  ];

  const propsTable: TableProps<GeneralJournal> = {
    scroll: {
      x: 2000,
      y: 600
    },
    bordered: true,
    rowKey: (record) => record.id,
    columns: columns.map((item) => ({
      ellipsis: true,
      width: 150,
      ...item
    })),
    loading: LoadingListGeneralJournals,
    dataSource: ListGeneralJournals?.listPayload?.map((item, index) => ({
      ...item,
      no: index + 1
    })),
    size: "middle",
    pagination: {
      current: pagination.current,
      pageSize: pagination.pageSize,
      total: ListGeneralJournals?.listPayload?.length || 0,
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
      showTotal: (total, range) => `${range[0]}-${range[1]} of ${total} ${t("GeneralJournal.general-journal")}`
    }
  };

  const propsTableDetail: TableProps<GeneralJournalDetail> = {
    scroll: {
      x: 2000,
      y: 600
    },
    virtual: true,
    bordered: true,
    rowKey: (record) => record.id,
    columns: columnsDetail.map((item) => ({
      ellipsis: true,
      width: 150,
      ...item
    })),
    loading: LoadingListGeneralJournalDetails,
    dataSource: generalJournalDetails?.map((item, index) => ({
      ...item,
      no: (searchGeneralJournalDetail.pageNumber - 1) * searchGeneralJournalDetail.pageSize + index + 1
    })),
    size: "middle",
    pagination: {
      current: searchGeneralJournalDetail.pageNumber,
      pageSize: searchGeneralJournalDetail.pageSize,
      total: generalJournalDetailsTotal || 0,
      showSizeChanger: true,
      onChange: (current, pageSize) => {
        setSearchGeneralJournalDetail({
          ...searchGeneralJournalDetail,
          pageNumber: current,
          pageSize: pageSize
        });
      },
      onShowSizeChange: (current, pageSize) => {
        setSearchGeneralJournalDetail({
          ...searchGeneralJournalDetail,
          pageNumber: current,
          pageSize: pageSize
        });
      },
      showTotal: (total, range) => `${range[0]}-${range[1]} of ${total} ${t("GeneralJournal.ledger-information")}`
    }
  };

  const handleExport = async () => {
    try {
      setLoadingExport(true);

      const res = await DownloadGeneralJournalsFile();

      const data = res.data as Blob;
      const file = new Blob([data], {
        type: "application/vnd.openxmlformats-officedocument.spreadsheetml.sheet"
      });

      const a = document.createElement("a");
      a.href = window.URL.createObjectURL(file);
      a.download = `NhatKyChung_${Date.now()}.xlsx`;
      a.click();

      window.URL.revokeObjectURL(a.href);
    } catch (error: any) {
      await HandleError(error);
    } finally {
      setLoadingExport(false);
    }
  };

  useEffect(() => {
    if (ListGeneralJournalDetails?.listPayload) {
      setGeneralJournalDetails(ListGeneralJournalDetails.listPayload);
      setGeneralJournalDetailsTotal(ListGeneralJournalDetails.totalElement);
    }
  }, [ListGeneralJournalDetails, searchGeneralJournalDetail]);

  return (
    <Spin
      spinning={
        LoadingListGeneralJournals ||
        LoadingListGeneralJournalDetails ||
        LoadingListFinancialAccounts ||
        loadingExport ||
        loadingImport
      }
    >
      <DrawerContent
        visible={isOpenAddGeneralJournal}
        onClose={() => setIsOpenAddGeneralJournal(false)}
        title={t("GeneralJournal.general-journal-information")}
        width={"100%"}
      >
        <NewAndUpdateGeneralJournals setVisible={setIsOpenAddGeneralJournal} id={id} />
      </DrawerContent>
      <ModalContent
        visible={isOpenGeneralJournalDetail}
        setVisible={setIsOpenGeneralJournalDetail}
        title={t("GeneralJournal.ledger-information")}
        width={"30%"}
      >
        <GeneralJournalDetailView setVisible={setIsOpenGeneralJournalDetail} id={idDetail || null} />
      </ModalContent>
      <ModalContent
        visible={isOpenSearchGeneralJournalDetail}
        setVisible={setIsOpenSearchGeneralJournalDetail}
        title={"Tìm kiếm Thông tin sổ cái"}
        width={"50%"}
      >
        <SearchGeneralJournalDetail
          setVisible={setIsOpenSearchGeneralJournalDetail}
          searchGeneralJournalDetail={searchGeneralJournalDetail}
          setSearchGeneralJournalDetail={setSearchGeneralJournalDetail}
          initialSearchGeneralJournalDetail={initialSearchGeneralJournalDetail}
        />
      </ModalContent>
      <Tabs defaultActiveKey="1" type="card" size="large" tabBarStyle={{ color: "#8D949C" }} style={{ width: "100%" }}>
        <Tabs.TabPane tab={t("GeneralJournal.general-journal")} key="1">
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
                    setIsOpenAddGeneralJournal(true);
                    setId(undefined);
                  }}
                  icon={<PlusCircleOutlined />}
                  type="primary"
                >
                  Thêm mới
                </Button>
                {/* <Upload
                  multiple={false}
                  showUploadList={false}
                  beforeUpload={() => false}
                  accept=".xlsx,.xls"
                  onChange={handleImport}
                >
                  <Button
                    type="default"
                    htmlType="button"
                    icon={<Icon icon="mdi:file-import-outline" />}
                    style={{
                      backgroundColor: "#52c41a",
                      color: "#fff",
                      border: "1px solid #52c41a"
                    }}
                  >
                    Import Excel
                  </Button>
                </Upload> */}
                <Button
                  type="default"
                  htmlType="button"
                  onClick={handleExport}
                  icon={<FileExcelOutlined />}
                  style={{
                    backgroundColor: "#52c41a",
                    color: "#fff",
                    border: "1px solid #52c41a"
                  }}
                >
                  Xuất Excel
                </Button>
              </Space>
              <Card bordered={false} className="criclebox">
                <Table {...propsTable} />
              </Card>
            </Col>
          </Row>
        </Tabs.TabPane>

        {/* Tab 2: General Journal Detail */}
        <Tabs.TabPane tab={t("GeneralJournal.ledger-information")} key="2">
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
                  type="default"
                  icon={<Icon icon="mdi:magnify" />}
                  onClick={() => setIsOpenSearchGeneralJournalDetail(true)}
                >
                  Tìm kiếm
                </Button>
              </Space>

              <Card bordered={false} className="criclebox">
                <Table {...propsTableDetail} />
              </Card>
            </Col>
          </Row>
        </Tabs.TabPane>

        <Tabs.TabPane tab={t("GeneralJournal.general-journal-draft-information")} key="3">
          <GeneralJournalsDraft />
        </Tabs.TabPane>
      </Tabs>
    </Spin>
  );
};
export const GeneralJournals = WithErrorBoundaryCustom(_GeneralJournals);
