import { CheckCircleOutlined, FileExcelOutlined, SaveOutlined } from "@ant-design/icons";
import { Button, Col, DatePicker, Form, Input, Row, Select, Space, Spin, Table, TreeSelect } from "antd";
import { FilterValue } from "antd/es/table/interface";
import { Option } from "antd/lib/mentions";
import dayjs, { Dayjs } from "dayjs";
import { useEffect, useState } from "react";
import {
  DownloadAccrualBalanceSheetFile,
  GetFileExcelAccrualBalanceSheetExcelAll,
  useExportAccrualBalanceSheetMutation,
  useGenerateAccrualBalanceSheetMutation,
  useGetAccrualBalanceSheetByIdQuery,
  useInsertAccrualBalanceSheetMutation,
  useLazyGetUrlExcelAccrualBalanceSheetExcelQuery,
  useUpdateAccrualBalanceSheetMutation
} from "~/API/services/AccrualBalanceSheet.service";
import { useGetListUnitQuery } from "~/API/services/UnitApis.service";
import { HandleError } from "~/package/admin/components";
import { DrawerContent } from "~/package/admin/components/DrawerContent/DrawerContent";
import WithErrorBoundaryCustom from "~/units/errorBounDary/WithErrorBoundaryCustom";
import { formatCurrencyVND } from "~/units/helpers";
import { WordViewer } from "../../documentTemplate/components/WordViewer";
import { arrayToTree, renderTree } from "../../unit";

interface IProps {
  id?: string;
  setVisible: (v: boolean) => void;
}

function _NewAndUpdateAccrualBalanceSheet(props: IProps) {
  const { RangePicker } = DatePicker;

  const { id, setVisible } = props;
  const [form] = Form.useForm();
  const [reportType, setReportType] = useState<string>("");
  const [showTable, setShowTable] = useState(false);
  const [selectedYear, setSelectedYear] = useState<number | null>(null);
  const [dataSource, setDataSource] = useState<any[]>([]);
  const [data, setData] = useState<any>({});
  const [loadingExport, setLoadingExport] = useState(false);
  const [status, setStatus] = useState<string | undefined>();
  const [filteredInfo, setFilteredInfo] = useState<Record<string, FilterValue | null>>({});
  const [isOpenPreviewExcel, setIsOpenPreviewExcel] = useState(false);
  const [urlExcel, setUrlExcel] = useState<string>("");

  const disabledDate = (current: Dayjs) => {
    if (!selectedYear) return true;
    return current.year() !== selectedYear;
  };

  const { data: ListUnit, isLoading: LoadingListUnit } = useGetListUnitQuery({ pageSize: 0, pageNumber: 0 });
  const arrayToTreeSelect = arrayToTree(ListUnit?.listPayload ?? []);

  const [insertAccrualBalanceSheet, { isLoading: LoadingInsertAccrualBalanceSheet }] =
    useInsertAccrualBalanceSheetMutation();

  const [updateAccrualBalanceSheet, { isLoading: LoadingUpdateAccrualBalanceSheet }] =
    useUpdateAccrualBalanceSheetMutation();

  const [generateAccrualBalanceSheet, { isLoading: LoadingGenerateAccrualBalanceSheet }] =
    useGenerateAccrualBalanceSheetMutation();

  const [getUrlExcelAccrualBalanceSheetExcel, { isLoading: LoadingGetUrlExcelAccrualBalanceSheetExcel }] =
    useLazyGetUrlExcelAccrualBalanceSheetExcelQuery();

  const [, { isLoading: LoadingExportAccrualBalanceSheet }] = useExportAccrualBalanceSheetMutation();

  const { data: AccrualBalanceSheet, isLoading: LoadingAccrualBalanceSheet } = useGetAccrualBalanceSheetByIdQuery(
    {
      id: id!
    },
    {
      skip: !id
    }
  );

  const onFinish = async (payload: any) => {
    try {
      const newPayload = {
        ...payload,
        year: dayjs(payload.year).year()
      };

      if (reportType === "month") {
        newPayload.startMonth = dayjs(payload.month[0]).month() + 1;
        newPayload.endMonth = dayjs(payload.month[1]).month() + 1;
      }

      if (id) {
        newPayload.id = id;
        const res = await updateAccrualBalanceSheet({
          AccrualBalanceSheet: {
            ...newPayload
          }
        }).unwrap();

        if (res.success) {
          setVisible(false);
        }
      } else {
        const res = await insertAccrualBalanceSheet({
          AccrualBalanceSheet: {
            ...newPayload
          }
        }).unwrap();
        if (res.success) {
          form.resetFields();
          setReportType("");
          setSelectedYear(null);
          setVisible(false);
          setShowTable(false);
        }
      }
    } catch (error: any) {
      await HandleError(error);
    }
  };

  const handleGenerateAccrualBalanceSheet = async () => {
    try {
      const values = await form.validateFields(); // validate toàn bộ rules
      const newPayload = {
        ...values,
        year: dayjs(values.year).year()
      };

      if (reportType === "month") {
        newPayload.startMonth = dayjs(form.getFieldsValue().month[0]).month() + 1;
        newPayload.endMonth = dayjs(form.getFieldsValue().month[1]).month() + 1;
      }

      const res = await generateAccrualBalanceSheet({
        AccrualBalanceSheet: {
          ...newPayload
        }
      }).unwrap();

      if (res.success) {
        setShowTable(true);
        setDataSource(res.payload?.accrualBalanceSheetDetails);
        setData(res.payload);
      }
    } catch (error: any) {
      if (error.errorFields) {
        return;
      }
      await HandleError(error);
    }
  };

  const columns = [
    {
      title: "Tài khoản",
      dataIndex: "accountNo",
      key: "accountNo",
      filters: [...new Set(dataSource?.map((item) => item.accountNo ?? ""))].map((d) => ({
        text: d === "" ? "Chưa có" : d,
        value: d
      })),
      filteredValue: filteredInfo?.accountNo || null,
      onFilter: (value: any, record: any) => {
        if (value === "") return !record.accountNo;
        return record.accountNo === value;
      }
    },
    { title: "Tên tài khoản", dataIndex: "accountName", key: "accountName" },
    {
      title: "Số dư đầu kỳ",
      children: [
        {
          title: "Nợ",
          dataIndex: "openingDebitBalance",
          key: "openingDebit",
          onHeaderCell: () => ({
            style: { textAlign: "center" }
          }),
          render: (value: any) => <div style={{ textAlign: "right" }}>{value > 0 ? formatCurrencyVND(value) : ""}</div>
        },
        {
          title: "Có",
          dataIndex: "openingCreditBalance",
          key: "openingCredit",
          onHeaderCell: () => ({
            style: { textAlign: "center" }
          }),
          render: (value: any) => <div style={{ textAlign: "right" }}>{value > 0 ? formatCurrencyVND(value) : ""}</div>
        }
      ]
    },
    {
      title: "Số phát sinh trong kỳ",
      children: [
        {
          title: "Nợ",
          dataIndex: "debitBalanceDuringPeriod",
          key: "periodDebit",
          onHeaderCell: () => ({
            style: { textAlign: "center" }
          }),
          render: (value: any) => <div style={{ textAlign: "right" }}>{value > 0 ? formatCurrencyVND(value) : ""}</div>
        },
        {
          title: "Có",
          dataIndex: "creditBalanceDuringPeriod",
          key: "periodCredit",
          onHeaderCell: () => ({
            style: { textAlign: "center" }
          }),
          render: (value: any) => <div style={{ textAlign: "right" }}>{value > 0 ? formatCurrencyVND(value) : ""}</div>
        }
      ]
    },
    {
      title: "Số dư cuối kỳ",
      children: [
        {
          title: "Nợ",
          dataIndex: "closingDebitBalance",
          key: "closingDebit",
          onHeaderCell: () => ({
            style: { textAlign: "center" }
          }),
          render: (value: any) => <div style={{ textAlign: "right" }}>{value > 0 ? formatCurrencyVND(value) : ""}</div>
        },
        {
          title: "Có",
          dataIndex: "closingCreditBalance",
          key: "closingCredit",
          onHeaderCell: () => ({
            style: { textAlign: "center" }
          }),
          render: (value: any) => <div style={{ textAlign: "right" }}>{value > 0 ? formatCurrencyVND(value) : ""}</div>
        }
      ]
    }
  ];

  useEffect(() => {
    if (id && AccrualBalanceSheet) {
      const filter = JSON.parse(AccrualBalanceSheet.payload?.filter);

      form.setFieldsValue({
        ...AccrualBalanceSheet.payload,
        year: dayjs(`${AccrualBalanceSheet.payload.year}-01-01`),
        type: filter["Type"],
        selectedQuarter: filter["SelectedQuarter"],
        month: [
          dayjs(`${filter["Year"]}-${filter["StartMonth"]}-01`),
          dayjs(`${filter["Year"]}-${filter["EndMonth"]}-01`)
        ],
        sixMonths: filter["SixMonths"],
        startMonth: dayjs(`${filter["Year"]}-${filter["StartMonth"]}-01`),
        endMonth: dayjs(`${filter["Year"]}-${filter["EndMonth"]}-01`)
      });

      if (AccrualBalanceSheet?.payload.status === "Auto") {
        form.setFieldsValue({ companyId: undefined });
      }

      setReportType(filter["Type"]);
      setSelectedYear(filter["Year"]);
      setShowTable(true);
      setStatus(AccrualBalanceSheet?.payload.status);
      setDataSource(AccrualBalanceSheet.payload?.accrualBalanceSheetDetails);
      setData(AccrualBalanceSheet.payload);
    } else {
      form.resetFields();
      setReportType("");
      setSelectedYear(null);
      setShowTable(false);
      setDataSource([]);
      setData({});
      setStatus(undefined);
    }
  }, [id, AccrualBalanceSheet, form]);

  const handleExport = async () => {
    try {
      setLoadingExport(true);
      const status = AccrualBalanceSheet?.payload?.status;
      const fileName = AccrualBalanceSheet?.payload?.fileName;
      if (status === "Auto" && fileName) {
        const res = await DownloadAccrualBalanceSheetFile(fileName);

        const data = res.data as Blob;
        const file = new Blob([data], {
          type: "application/vnd.openxmlformats-officedocument.spreadsheetml.sheet"
        });

        const a = document.createElement("a");
        a.href = window.URL.createObjectURL(file);
        a.download = fileName;
        a.click();

        window.URL.revokeObjectURL(a.href);
      } else {
        const accountNos = (filteredInfo.accountNo ?? []).filter((v): v is string => typeof v === "string");

        const res = await getUrlExcelAccrualBalanceSheetExcel({ id: id!, accountNos: accountNos }).unwrap();

        if (res?.payload?.url) {
          setUrlExcel(res.payload.url);
          setIsOpenPreviewExcel(true);
        }
      }
    } catch (error: any) {
      await HandleError(error);
    } finally {
      setLoadingExport(false);
    }
  };

  const handleExportAll = async () => {
    try {
      setLoadingExport(true);

      const newPayload = {
        ...form.getFieldsValue(),
        year: dayjs(form.getFieldsValue().year).year()
      };

      if (reportType === "month") {
        newPayload.startMonth = dayjs(form.getFieldsValue().month[0]).month() + 1;
        newPayload.endMonth = dayjs(form.getFieldsValue().month[1]).month() + 1;
      }
      const accountNos = (filteredInfo.accountNo ?? []).filter((v): v is string => typeof v === "string");

      const res = await GetFileExcelAccrualBalanceSheetExcelAll({
        id: id!,
        AccountNos: accountNos,
        AccrualBalanceSheet: newPayload
      });
      const data = res?.data as Blob;
      const file = new Blob([data]);
      const a = document.createElement("a");
      a.href = window.URL.createObjectURL(file);
      a.download = `BaoCao_All_${Date.now()}.xlsx`;
      a.click();
    } catch (error: any) {
      await HandleError(error);
    } finally {
      setLoadingExport(false);
    }
  };

  return (
    <Spin
      spinning={
        LoadingListUnit ||
        LoadingGenerateAccrualBalanceSheet ||
        LoadingInsertAccrualBalanceSheet ||
        LoadingUpdateAccrualBalanceSheet ||
        LoadingAccrualBalanceSheet ||
        LoadingExportAccrualBalanceSheet ||
        LoadingGetUrlExcelAccrualBalanceSheetExcel
      }
    >
      <DrawerContent
        destroyOnClose={true}
        open={isOpenPreviewExcel}
        title="Xem trước kết quả xuất excel"
        width={"100%"}
        onClose={() => setIsOpenPreviewExcel(false)}
      >
        <WordViewer fileUrl={urlExcel} fileName={`BaoCao_CanDoiPhatSinh_${Date.now()}.xlsx`} />
      </DrawerContent>

      <Form layout="vertical" form={form} onFinish={onFinish} initialValues={{ status: 1 }}>
        <div style={{ padding: 24, background: "#fff" }}>
          <Row gutter={[16, 16]}>
            <Col span={12}>
              <Form.Item
                name="name"
                label="Tên bảng cân đối"
                rules={[{ required: true, message: "Nhập tên bảng cân đối" }]}
              >
                <Input disabled={status === "Auto"} placeholder="Nhập tên bảng cân đối" />
              </Form.Item>
            </Col>
            <Col span={12}>
              <Form.Item name="companyId" label="Công ty" rules={[{ required: true, message: "Chọn công ty" }]}>
                <TreeSelect
                  disabled={status === "Auto"}
                  placeholder={"Chọn công ty"}
                  loading={LoadingListUnit}
                  showSearch
                  treeNodeFilterProp={"unitName"}
                  maxTagCount={"responsive"}
                  treeLine={true}
                  treeData={renderTree(arrayToTreeSelect)}
                />
              </Form.Item>
            </Col>
          </Row>

          <Row gutter={[16, 16]}>
            <Col span={6}>
              <Form.Item name="type" label="Loại báo cáo" rules={[{ required: true }]}>
                <Select
                  disabled={status === "Auto"}
                  onChange={(value) => {
                    if (value === "month") {
                      form.setFieldsValue({
                        month: [null, null]
                      });
                    }
                    setReportType(value);
                  }}
                >
                  <Option value="year">Năm</Option>
                  <Option value="sixMonths">6 tháng</Option>
                  <Option value="quarter">Quý</Option>
                  <Option value="month">Tháng</Option>
                </Select>
              </Form.Item>
            </Col>

            {(reportType === "year" ||
              reportType === "sixMonths" ||
              reportType === "quarter" ||
              reportType === "month") && (
              <Col span={6}>
                <Form.Item name="year" label="Chọn năm" rules={[{ required: true }]}>
                  <DatePicker
                    disabled={status === "Auto"}
                    picker="year"
                    style={{ width: "100%" }}
                    onChange={(date, dateString) => setSelectedYear(Number(dateString))}
                    placeholder="Chọn năm"
                  />
                </Form.Item>
              </Col>
            )}
          </Row>
          <Row gutter={[16, 16]}>
            {reportType === "sixMonths" && (
              <Col span={6}>
                <Form.Item name="sixMonths" label="Chọn tháng" rules={[{ required: true }]}>
                  <Select disabled={status === "Auto"}>
                    <Option value="firstHalf">6 tháng đầu năm</Option>
                    <Option value="secondHalf">6 tháng cuối năm</Option>
                  </Select>
                </Form.Item>
              </Col>
            )}
            {reportType === "quarter" && (
              <Col span={6}>
                <Form.Item name="selectedQuarter" label="Chọn quý" rules={[{ required: true }]}>
                  <Select disabled={status === "Auto"}>
                    <Option value="q1">Quý 1</Option>
                    <Option value="q2">Quý 2</Option>
                    <Option value="q3">Quý 3</Option>
                    <Option value="q4">Quý 4</Option>
                  </Select>
                </Form.Item>
              </Col>
            )}
            {reportType === "month" && (
              <Col span={6}>
                <Form.Item name="month" label="Chọn tháng" rules={[{ required: true }]}>
                  <RangePicker
                    picker="month"
                    style={{ width: "100%" }}
                    disabledDate={disabledDate}
                    placeholder={["Tháng bắt đầu", "Tháng kết thúc"]}
                    disabled={!selectedYear || status === "Auto"}
                  />
                </Form.Item>
              </Col>
            )}
          </Row>

          <Col span={24}>
            <Form.Item>
              <Space>
                {status !== "Auto" && (
                  <>
                    <Button
                      danger
                      type="primary"
                      htmlType="button"
                      onClick={handleGenerateAccrualBalanceSheet}
                      loading={
                        LoadingInsertAccrualBalanceSheet ||
                        LoadingUpdateAccrualBalanceSheet ||
                        LoadingGenerateAccrualBalanceSheet ||
                        loadingExport
                      }
                      icon={<CheckCircleOutlined />}
                    >
                      Xử lý
                    </Button>
                    <Button
                      type="primary"
                      htmlType="submit"
                      icon={<SaveOutlined />}
                      loading={
                        LoadingInsertAccrualBalanceSheet ||
                        LoadingUpdateAccrualBalanceSheet ||
                        LoadingExportAccrualBalanceSheet ||
                        loadingExport
                      }
                    >
                      Lưu
                    </Button>
                  </>
                )}
                <Button
                  hidden={!id}
                  type="default"
                  htmlType="button"
                  onClick={handleExport}
                  icon={<FileExcelOutlined />}
                  style={{
                    backgroundColor: "#52c41a",
                    color: "#fff",
                    border: "1px solid #52c41a"
                  }}
                  loading={
                    LoadingInsertAccrualBalanceSheet ||
                    LoadingUpdateAccrualBalanceSheet ||
                    LoadingExportAccrualBalanceSheet ||
                    loadingExport
                  }
                >
                  Xuất Excel
                </Button>
                <Button
                  hidden={!id}
                  type="default"
                  htmlType="button"
                  onClick={handleExportAll}
                  icon={<FileExcelOutlined />}
                  style={{
                    backgroundColor: "#52c41a",
                    color: "#fff",
                    border: "1px solid #52c41a"
                  }}
                  loading={
                    LoadingInsertAccrualBalanceSheet ||
                    LoadingUpdateAccrualBalanceSheet ||
                    LoadingExportAccrualBalanceSheet ||
                    loadingExport
                  }
                >
                  Xuất báo cáo tổng hợp
                </Button>
              </Space>
            </Form.Item>
          </Col>

          <div style={{ marginTop: 24 }}>
            {showTable && (
              <Table
                scroll={{ y: "calc(100vh - 580px)", x: "max-content" }}
                columns={columns}
                dataSource={dataSource}
                onChange={(pagination, filters) => {
                  setFilteredInfo(filters);
                }}
                rowKey={(record) => record.id}
                pagination={false}
                loading={
                  LoadingInsertAccrualBalanceSheet ||
                  LoadingUpdateAccrualBalanceSheet ||
                  LoadingExportAccrualBalanceSheet ||
                  loadingExport
                }
                showSorterTooltip={false}
                summary={() => (
                  <Table.Summary.Row>
                    <Table.Summary.Cell index={0} colSpan={2}>
                      <b>Tổng cộng</b>
                    </Table.Summary.Cell>
                    <Table.Summary.Cell index={1} align="right">
                      {data?.totalOpeningDebitBalance && data?.totalOpeningDebitBalance > 0
                        ? formatCurrencyVND(data?.totalOpeningDebitBalance || 0)
                        : ""}
                    </Table.Summary.Cell>

                    <Table.Summary.Cell index={2} align="right">
                      {data?.totalOpeningCreditBalance && data?.totalOpeningCreditBalance > 0
                        ? formatCurrencyVND(data?.totalOpeningCreditBalance || 0)
                        : ""}
                    </Table.Summary.Cell>

                    <Table.Summary.Cell index={3} align="right">
                      {data?.totalDebitBalanceDuringPeriod && data?.totalDebitBalanceDuringPeriod > 0
                        ? formatCurrencyVND(data?.totalDebitBalanceDuringPeriod || 0)
                        : ""}
                    </Table.Summary.Cell>

                    <Table.Summary.Cell index={4} align="right">
                      {data?.totalCreditBalanceDuringPeriod && data?.totalCreditBalanceDuringPeriod > 0
                        ? formatCurrencyVND(data?.totalCreditBalanceDuringPeriod || 0)
                        : ""}
                    </Table.Summary.Cell>

                    <Table.Summary.Cell index={5} align="right">
                      {data?.totalClosingDebitBalance && data?.totalClosingDebitBalance > 0
                        ? formatCurrencyVND(data?.totalClosingDebitBalance || 0)
                        : ""}
                    </Table.Summary.Cell>

                    <Table.Summary.Cell index={6} align="right">
                      {data?.totalClosingCreditBalance && data?.totalClosingCreditBalance > 0
                        ? formatCurrencyVND(data?.totalClosingCreditBalance || 0)
                        : ""}
                    </Table.Summary.Cell>
                  </Table.Summary.Row>
                )}
              />
            )}
          </div>
        </div>
      </Form>
    </Spin>
  );
}

export const NewAndUpdateAccrualBalanceSheet = WithErrorBoundaryCustom(_NewAndUpdateAccrualBalanceSheet);
