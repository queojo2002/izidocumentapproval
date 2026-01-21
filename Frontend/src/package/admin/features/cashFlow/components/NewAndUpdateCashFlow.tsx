import { CheckCircleOutlined, FileExcelOutlined, SaveOutlined } from "@ant-design/icons";
import {
  Button,
  Col,
  DatePicker,
  Form,
  Input,
  Row,
  Select,
  Space,
  Spin,
  Table,
  TableColumnsType,
  TreeSelect
} from "antd";
import { Option } from "antd/lib/mentions";
import dayjs, { Dayjs } from "dayjs";
import { useCallback, useEffect, useState } from "react";
import { useTranslation } from "react-i18next";
import { DownloadAccrualBalanceSheetFile } from "~/API/services/AccrualBalanceSheet.service";
import {
  GetFileExcelCashFlowExcel,
  useGenerateCashFlowMutation,
  useGetCashFlowByIdQuery,
  useGetListCashFlowTemplateQuery,
  useInsertAndUpdateCashFlowMutation
} from "~/API/services/CashFlow.service";
import { useLazyGetTabByIndexCodeQuery } from "~/API/services/ExplanationTemplateMapping.service";
import { useGetListUnitQuery } from "~/API/services/UnitApis.service";
import { HandleError, ModalContent } from "~/package/admin/components";
import { DEFAULT_TIME_ZONE } from "~/units/constants";
import WithErrorBoundaryCustom from "~/units/errorBounDary/WithErrorBoundaryCustom";
import { convertToTimeZone, formatCurrencyVND } from "~/units/helpers";
import { arrayToTree, renderTree } from "../../unit";
import { NewAndUpdateExplanationTemplateMapping } from "./NewAndUpdateExplanationTemplateMapping";

interface IProps {
  id?: string;
  setVisible: (v: boolean) => void;
}
function _NewAndUpdateCashFlow(props: IProps) {
  const { t } = useTranslation();

  const { RangePicker } = DatePicker;

  const { id, setVisible } = props;
  const [reportType, setReportType] = useState<string>("");
  const [selectedYear, setSelectedYear] = useState<number | null>(null);
  const [showTable, setShowTable] = useState(false);
  const [dateRange, setDateRange] = useState<[dayjs.Dayjs | null, dayjs.Dayjs | null]>([null, null]);
  const [monthRange, setMonthRange] = useState<[dayjs.Dayjs | null, dayjs.Dayjs | null]>([null, null]);
  const [selectedSixMonth, setSelectedSixMonth] = useState<string | null>(null);
  const [selectedQuarter, setSelectedQuarter] = useState<string | null>(null);
  const [loadingExport, setLoadingExport] = useState(false);
  const [status, setStatus] = useState<string | undefined>();
  const [indexCode, setIndexCode] = useState<string>();
  const [isOpenAddExplanationTemplateMapping, setIsOpenAddExplanationTemplateMapping] = useState<boolean>(false);

  const disabledDate = (current: Dayjs) => {
    if (!selectedYear) return true;
    return current.year() !== selectedYear;
  };

  const [form] = Form.useForm();
  const [dataSource, setDataSource] = useState<any>([]);

  const [getTabByIndexCode] = useLazyGetTabByIndexCodeQuery();

  const { data: ListUnit, isLoading: LoadingListUnit } = useGetListUnitQuery({ pageSize: 0, pageNumber: 0 });
  const arrayToTreeSelect = arrayToTree(ListUnit?.listPayload ?? []);

  const [insertAndUpdateCashFlow, { isLoading: LoadingInsertAndUpdateCashFlow }] = useInsertAndUpdateCashFlowMutation();

  const { data: ListCashFlowTemplate, isLoading: LoadingListCashFlowTemplate } = useGetListCashFlowTemplateQuery({
    pageNumber: 0,
    pageSize: 0
  });

  const [generateCashFlow, { isLoading: LoadingGenerateCashFlow }] = useGenerateCashFlowMutation();

  const {
    data: CashFlow,
    isLoading: LoadingCashFlow,
    refetch: refetchCashFlow
  } = useGetCashFlowByIdQuery({ id: id! }, { skip: !id });

  const onFinish = async (payload: any) => {
    try {
      const newPayload: any = {
        name: payload.name,
        cashFlowTemplateId: form.getFieldValue("templateId"),
        companyId: form.getFieldValue("companyId"),
        type: reportType || "",
        year: selectedYear ? Number(selectedYear.toString()) : "",
        sixMonths: selectedSixMonth || "",
        selectedQuarter: selectedQuarter || "",
        startMonth: monthRange[0] ? monthRange[0]?.format("MM") : 0,
        endMonth: monthRange[1] ? monthRange[1]?.format("MM") : 0,
        startDate: dateRange[0] ? convertToTimeZone(dateRange[0], DEFAULT_TIME_ZONE) : null,
        endDate: dateRange[1] ? convertToTimeZone(dateRange[1], DEFAULT_TIME_ZONE) : null
      };

      if (reportType === "month") {
        newPayload.startMonth = dayjs(form.getFieldsValue().month[0]).month() + 1;
        newPayload.endMonth = dayjs(form.getFieldsValue().month[1]).month() + 1;
      }

      if (id) {
        newPayload.id = id;
      }

      const res = await insertAndUpdateCashFlow({
        ...newPayload
      }).unwrap();

      if (res.success) {
        if (id) {
          setVisible(false);
        } else {
          form.resetFields();
          setVisible(false);
        }
      }
    } catch (error: any) {
      await HandleError(error);
    } finally {
      refetchCashFlow();
    }
  };

  const handleProcess = async () => {
    try {
      const values = await form.validateFields();

      const newPayload: any = {
        cashFlowTemplateId: values.templateId,
        companyId: values.companyId,
        type: reportType || "",
        year: selectedYear ? selectedYear.toString() : "",
        sixMonths: selectedSixMonth || "",
        selectedQuarter: selectedQuarter || "",
        startMonth: monthRange[0] ? monthRange[0]?.format("MM") : 0,
        endMonth: monthRange[1] ? monthRange[1]?.format("MM") : 0,
        startDate: dateRange[0] ? convertToTimeZone(dateRange[0], DEFAULT_TIME_ZONE) : null,
        endDate: dateRange[1] ? convertToTimeZone(dateRange[1], DEFAULT_TIME_ZONE) : null
      };

      if (reportType === "month") {
        newPayload.startMonth = dayjs(values.month[0]).month() + 1;
        newPayload.endMonth = dayjs(values.month[1]).month() + 1;
      }

      const res = await generateCashFlow({
        CashFlow: {
          ...newPayload
        }
      }).unwrap();

      if (res.success) {
        setShowTable(true);
        setDataSource(res.payload?.data);
      }
    } catch (error: any) {
      if (error.errorFields) {
        return;
      }
      await HandleError(error);
    }
  };

  const renderCell = useCallback((data: any, columnKey: React.Key) => {
    const cellValue = data[columnKey as keyof any];

    switch (columnKey) {
      case "indexCode": {
        const des =
          data.indexCode === "-" ? data.indexName + " " + (data.name ?? "") : data.indexName + ". " + (data.name ?? "");
        return des ?? "";
      }
      case "previousYearBalance":
        if (cellValue > 0) {
          return formatCurrencyVND(cellValue) ?? "";
        } else if (cellValue < 0) {
          return "(" + formatCurrencyVND(cellValue * -1) + ")";
        }
        return "";
      case "currentYearBalance":
        if (cellValue > 0) {
          return formatCurrencyVND(cellValue) ?? "";
        } else if (cellValue < 0) {
          return "(" + formatCurrencyVND(cellValue * -1) + ")";
        }
        return "";
      default:
        return cellValue;
    }
  }, []);

  const columns: TableColumnsType<any> = [
    {
      title: t("Cash-Flow.target"),
      dataIndex: "indexCode",
      key: "indexCode",
      render: (text, record) => renderCell(record, "indexCode")
    },
    {
      title: t("Cash-Flow.financialCodeCode"),
      dataIndex: "maSo",
      key: "maSo",
      align: "center",
      render: (text, record) => renderCell(record, "maSo")
    },
    {
      title: t("Cash-Flow.explanationDetailName"),
      dataIndex: "explanationDetailName",
      key: "explanationDetailName",
      render: (text, record) => {
        return (
          <Button
            type="link"
            size="small"
            disabled={status === "Auto" || id === undefined}
            onClick={async () => {
              setIndexCode(record.explanationDetailName);
              const res = await getTabByIndexCode({
                idReport: id!,
                indexCode: record.explanationDetailName
              });
              if (res?.data?.payload) {
                setIsOpenAddExplanationTemplateMapping(true);
              }
            }}
          >
            {text}
          </Button>
        );
      }
    },
    {
      title: t("Cash-Flow.this_year"),
      dataIndex: "currentYearBalance",
      key: "currentYearBalance",
      render: (text, record) => renderCell(record, "currentYearBalance")
    },
    {
      title: t("Cash-Flow.last_year"),
      dataIndex: "previousYearBalance",
      key: "previousYearBalance",
      render: (text, record) => renderCell(record, "previousYearBalance")
    }
  ];

  const calculateDates = useCallback(() => {
    if (!selectedYear) return;

    let start: dayjs.Dayjs | null = null;
    let end: dayjs.Dayjs | null = null;

    switch (reportType) {
      case "year":
        // Năm đầy đủ
        start = dayjs(`${selectedYear}-01-01`);
        end = dayjs(`${selectedYear}-12-31`);
        break;
      case "sixMonths":
        // 6 tháng đầu hoặc cuối năm
        if (reportType === "sixMonths" && form.getFieldValue("sixMonths") === "firstHalf") {
          start = dayjs(`${selectedYear}-01-01`);
          end = dayjs(`${selectedYear}-06-30`);
        } else if (reportType === "sixMonths" && form.getFieldValue("sixMonths") === "secondHalf") {
          start = dayjs(`${selectedYear}-07-01`);
          end = dayjs(`${selectedYear}-12-31`);
        }
        break;
      case "quarter":
        // Quý
        if (reportType === "quarter" && form.getFieldValue("quarter") === "q1") {
          start = dayjs(`${selectedYear}-01-01`);
          end = dayjs(`${selectedYear}-03-31`);
        } else if (reportType === "quarter" && form.getFieldValue("quarter") === "q2") {
          start = dayjs(`${selectedYear}-04-01`);
          end = dayjs(`${selectedYear}-06-30`);
        } else if (reportType === "quarter" && form.getFieldValue("quarter") === "q3") {
          start = dayjs(`${selectedYear}-07-01`);
          end = dayjs(`${selectedYear}-09-30`);
        } else if (reportType === "quarter" && form.getFieldValue("quarter") === "q4") {
          start = dayjs(`${selectedYear}-10-01`);
          end = dayjs(`${selectedYear}-12-31`);
        }
        break;
      case "month":
        // Khoảng tháng
        if (monthRange[0] && monthRange[1]) {
          const startMonth = monthRange[0].format("MM");
          const endMonth = monthRange[1].format("MM");
          start = dayjs(`${selectedYear}-${startMonth}-01`);

          // Tính ngày cuối cùng của tháng kết thúc
          const lastDay = dayjs(`${selectedYear}-${endMonth}-01`).endOf("month").format("DD");
          end = dayjs(`${selectedYear}-${endMonth}-${lastDay}`);
        }
        break;
      case "day":
        // Đã có DateRange (không cần tính lại vì người dùng đã chọn trực tiếp)
        break;
    }

    if (start && end && reportType !== "day") {
      setDateRange([start, end]);
    }
  }, [reportType, selectedYear, monthRange]);

  const handleExport = async () => {
    try {
      setLoadingExport(true);
      const status = CashFlow?.payload?.status;
      const fileName = CashFlow?.payload?.fileName;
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
        const res = await GetFileExcelCashFlowExcel(id!);
        const data = res?.data as Blob;
        const file = new Blob([data]);
        const a = document.createElement("a");
        a.href = window.URL.createObjectURL(file);
        a.download = `BaoCao_LuuChuyenTienTe_${Date.now()}.xlsx`;
        a.click();
      }
    } catch (error: any) {
      await HandleError(error);
    } finally {
      setLoadingExport(false);
    }
  };

  useEffect(() => {
    if (id && CashFlow) {
      const filter = JSON.parse(CashFlow.payload?.filter);

      form.setFieldsValue({
        ...CashFlow.payload,
        year: dayjs(`${CashFlow.payload.year}-01-01`),
        type: filter["Type"],
        selectedQuarter: filter["SelectedQuarter"],
        month: [
          dayjs(`${filter["Year"]}-${filter["StartMonth"]}-01`),
          dayjs(`${filter["Year"]}-${filter["EndMonth"]}-01`)
        ],
        quarter: filter["SelectedQuarter"],
        sixMonths: filter["SixMonths"],
        startMonth: dayjs(`${filter["Year"]}-${filter["StartMonth"]}-01`),
        endMonth: dayjs(`${filter["Year"]}-${filter["EndMonth"]}-01`),
        templateId: CashFlow.payload.cashFlowTemplateId,
        startDate: dayjs(`${filter["Year"]}-${filter["StartMonth"]}-01`),
        endDate: dayjs(`${filter["Year"]}-${filter["EndMonth"]}-01`)
      });

      if (CashFlow?.payload.status === "Auto") {
        form.setFieldsValue({ companyId: undefined });
      }

      setReportType(filter["Type"]);
      setSelectedYear(filter["Year"]);
      setSelectedQuarter(filter["SelectedQuarter"]);

      setDataSource(CashFlow?.payload?.cashFlowDetails);
      setShowTable(true);
      setDateRange([
        dayjs(`${filter["Year"]}-${filter["StartMonth"]}-01`),
        dayjs(`${filter["Year"]}-${filter["EndMonth"]}-01`)
      ]);
      setStatus(CashFlow?.payload.status);
    } else {
      form.resetFields();
      setReportType("");
      setSelectedYear(null);
      setSelectedQuarter(null);
      setShowTable(false);
      setDataSource([]);
      setStatus(undefined);
    }
  }, [CashFlow, id]);

  useEffect(() => {
    if (selectedYear && reportType && reportType !== "day") {
      calculateDates();
    }
  }, [reportType, selectedYear, monthRange, selectedSixMonth, selectedQuarter, calculateDates]);

  return (
    <Spin
      spinning={
        LoadingListCashFlowTemplate ||
        LoadingInsertAndUpdateCashFlow ||
        LoadingGenerateCashFlow ||
        LoadingCashFlow ||
        loadingExport
      }
    >
      {id && (
        <ModalContent
          setVisible={setIsOpenAddExplanationTemplateMapping}
          visible={isOpenAddExplanationTemplateMapping}
          title="Thuyết minh kết quả kinh doanh"
          width={"1300px"}
        >
          <NewAndUpdateExplanationTemplateMapping
            setVisible={setIsOpenAddExplanationTemplateMapping}
            indexCode={indexCode!}
            id={id}
          />
        </ModalContent>
      )}
      <Form layout="vertical" form={form} onFinish={onFinish}>
        <div style={{ padding: 24, background: "#fff" }}>
          <Row gutter={16}>
            <Col span={12}>
              <Form.Item
                name="name"
                label={t("Cash-Flow.cash-flow-name")}
                rules={[{ required: true, message: t("Cash-Flow.cash-flow-name") }]}
              >
                <Input disabled={status === "Auto"} placeholder={t("Cash-Flow.cash-flow-name")} />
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

          <Row gutter={16}>
            <Col span={6}>
              <Form.Item name="type" label="Loại báo cáo" rules={[{ required: true }]}>
                <Select onChange={(value) => setReportType(value)} disabled={status === "Auto"}>
                  <Option value="year">Năm</Option>
                  <Option value="sixMonths">6 tháng</Option>
                  <Option value="quarter">Quý</Option>
                  <Option value="month">Tháng</Option>
                </Select>
              </Form.Item>
            </Col>
            <Col span={6}>
              {(reportType === "year" ||
                reportType === "sixMonths" ||
                reportType === "quarter" ||
                reportType === "month") && (
                <Form.Item name="year" label="Chọn năm" rules={[{ required: true }]}>
                  <DatePicker
                    picker="year"
                    style={{ width: "100%" }}
                    onChange={(date, dateString) => {
                      setSelectedYear(Number(dateString));
                      setMonthRange([null, null]);
                    }}
                    placeholder="Chọn năm"
                    disabled={status === "Auto"}
                  />
                </Form.Item>
              )}
            </Col>
            <Col span={12}>
              <Form.Item name="templateId" label="Mẫu" rules={[{ required: true }]}>
                <Select
                  disabled={status === "Auto"}
                  placeholder="Chọn mẫu"
                  options={ListCashFlowTemplate?.listPayload?.map((x) => ({ label: x.name, value: x.id })) || []}
                ></Select>
              </Form.Item>
            </Col>
          </Row>
          <Row gutter={16}>
            {reportType === "sixMonths" && (
              <Col span={6}>
                <Form.Item name="sixMonths" label="Chọn tháng" rules={[{ required: true }]}>
                  <Select onChange={(value) => setSelectedSixMonth(value)} disabled={status === "Auto"}>
                    <Option value="firstHalf">6 tháng đầu năm</Option>
                    <Option value="secondHalf">6 tháng cuối năm</Option>
                  </Select>
                </Form.Item>
              </Col>
            )}
            {reportType === "quarter" && (
              <Col span={6}>
                <Form.Item name="quarter" label="Chọn quý" rules={[{ required: true }]}>
                  <Select onChange={(value) => setSelectedQuarter(value)} disabled={status === "Auto"}>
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
                    onChange={(dates) => setMonthRange(dates ? dates : [null, null])}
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
                      onClick={handleProcess}
                      loading={LoadingInsertAndUpdateCashFlow || loadingExport}
                      icon={<CheckCircleOutlined />}
                    >
                      Xử lý
                    </Button>
                    <Button
                      type="primary"
                      htmlType="submit"
                      icon={<SaveOutlined />}
                      loading={LoadingInsertAndUpdateCashFlow || loadingExport}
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
                  loading={LoadingInsertAndUpdateCashFlow || loadingExport}
                >
                  Xuất Excel
                </Button>
              </Space>
            </Form.Item>
          </Col>

          <div style={{ marginTop: 24 }}>
            {showTable && (
              <Table
                virtual
                bordered
                scroll={{ x: "max-content", y: "calc(100vh - 350px)" }}
                dataSource={dataSource}
                rowKey="id"
                columns={columns}
                pagination={false}
                showSorterTooltip={false}
              />
            )}
          </div>
        </div>
      </Form>
    </Spin>
  );
}

export const NewAndUpdateCashFlow = WithErrorBoundaryCustom(_NewAndUpdateCashFlow);
