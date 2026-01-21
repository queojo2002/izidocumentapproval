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
import {
  useGenerateExplanationMutation,
  useGetExplanationByIdQuery,
  useGetListExplanationTemplateQuery,
  useInsertAndUpdateExplanationMutation
} from "~/API/services/Explanation.service";
import { useGetListUnitQuery } from "~/API/services/UnitApis.service";
import { HandleError } from "~/package/admin/components";
import { DEFAULT_TIME_ZONE } from "~/units/constants";
import WithErrorBoundaryCustom from "~/units/errorBounDary/WithErrorBoundaryCustom";
import { convertToTimeZone, formatCurrencyVND } from "~/units/helpers";
import { arrayToTree, renderTree } from "../../unit";

interface IProps {
  id?: string;
  setVisible: (v: boolean) => void;
}
function _NewAndUpdateExplanation(props: IProps) {
  const { t } = useTranslation();

  const { RangePicker } = DatePicker;

  const { id, setVisible } = props;
  const [reportType, setReportType] = useState<string>("");
  const [showTable, setShowTable] = useState(false);
  const [selectedYear, setSelectedYear] = useState<number | null>(null);
  const [dateRange, setDateRange] = useState<[dayjs.Dayjs | null, dayjs.Dayjs | null]>([null, null]);
  const [monthRange, setMonthRange] = useState<[dayjs.Dayjs | null, dayjs.Dayjs | null]>([null, null]);
  const [selectedSixMonth, setSelectedSixMonth] = useState<string | null>(null);
  const [selectedQuarter, setSelectedQuarter] = useState<string | null>(null);

  const disabledDate = (current: Dayjs) => {
    if (!selectedYear) return true;
    return current.year() !== selectedYear;
  };

  const [form] = Form.useForm();
  const [dataSource, setDataSource] = useState<any>([]);

  const { data: ListUnit, isLoading: LoadingListUnit } = useGetListUnitQuery({ pageSize: 0, pageNumber: 0 });
  const arrayToTreeSelect = arrayToTree(ListUnit?.listPayload ?? []);

  const [insertAndUpdateExplanation, { isLoading: LoadingInsertAndUpdateExplanation }] =
    useInsertAndUpdateExplanationMutation();

  const { data: ListExplanationTemplate, isLoading: LoadingListExplanationTemplate } =
    useGetListExplanationTemplateQuery({
      pageNumber: 0,
      pageSize: 0
    });
  const {
    data: Explanation,
    isLoading: LoadingExplanation,
    refetch: refetchExplanation
  } = useGetExplanationByIdQuery({ id: id! }, { skip: !id });

  const [generateExplanation, { isLoading: LoadingGenerateExplanation }] = useGenerateExplanationMutation();

  const onFinish = async (payload: any) => {
    try {
      const newPayload: any = {
        name: payload.name,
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

      const res = await insertAndUpdateExplanation({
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
      refetchExplanation();
    }
  };

  const handleProcess = async () => {
    try {
      const newPayload: any = {
        ExplanationTemplateId: form.getFieldValue("templateId"),
        companyId: form.getFieldValue("companyId"),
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
        newPayload.startMonth = dayjs(form.getFieldsValue().month[0]).month() + 1;
        newPayload.endMonth = dayjs(form.getFieldsValue().month[1]).month() + 1;
      }

      const res = await generateExplanation({
        Explanation: {
          ...newPayload
        }
      }).unwrap();

      if (res.success) {
        setShowTable(true);
        setDataSource(res.payload?.data);
      }
    } catch (error: any) {
      await HandleError(error);
    }
  };

  const renderCell = useCallback((data: any, columnKey: keyof any) => {
    const cellValue = data[columnKey as keyof any];

    switch (columnKey) {
      case "indexCode":
        const des = data.indexCode === "-" ? data.indexName + " " + (data.name ?? "") : data.name ?? "";
        return des ?? "";
      case "closingBalances":
        return formatCurrencyVND(cellValue) ?? "";
      case "openingBalance":
        return formatCurrencyVND(cellValue) ?? "";
      default:
        return cellValue;
    }
  }, []);

  const columns: TableColumnsType<any> = [
    {
      title: t("Tài sán"),
      dataIndex: "indexCode",
      key: "indexCode",
      fixed: "left",
      render: (_: any, record: any) => (
        <span style={{ fontWeight: record.isBold ? "bold" : "normal" }}>{record.name}</span>
      )
    },
    {
      title: t("Tổng số chi tiêu và chi phí bổ sung đầu năm"),
      dataIndex: "totalExplAddInfMoneyStartOfYearAmount",
      key: "totalExplAddInfMoneyStartOfYearAmount",
      fixed: "left",
      render: (text, record) => renderCell(record, "totalExplAddInfMoneyStartOfYearAmount")
    },
    {
      title: t("Tổng số chi tiêu và chi phí bổ sung cuối năm"),
      dataIndex: "totalExplAddInfMoneyEndOfYearAmount",
      key: "totalExplAddInfMoneyEndOfYearAmount",
      fixed: "left",
      render: (text, record) => renderCell(record, "totalExplAddInfMoneyEndOfYearAmount")
    }
  ];

  // useEffect(() => {
  //   if (id && Explanation) {
  //     let filter: any = {};
  //     if (Explanation.payload?.filter) {
  //       try {
  //         filter = JSON.parse(Explanation.payload.filter);
  //       } catch (err) {
  //         console.error("Failed to parse filter:", err);
  //         filter = {};
  //       }
  //     }

  //     form.setFieldsValue({
  //       ...Explanation.payload,
  //       year: Explanation.payload.year ? dayjs(`${Explanation.payload.year}-01-01`) : null,
  //       type: filter.Type || "",
  //       selectedQuarter: filter.SelectedQuarter || null,
  //       month:
  //         filter.Year && filter.StartMonth && filter.EndMonth
  //           ? [dayjs(`${filter.Year}-${filter.StartMonth}-01`), dayjs(`${filter.Year}-${filter.EndMonth}-01`)]
  //           : [null, null],
  //       sixMonths: filter.SixMonths || null,
  //       startMonth: filter.Year && filter.StartMonth ? dayjs(`${filter.Year}-${filter.StartMonth}-01`) : null,
  //       endMonth: filter.Year && filter.EndMonth ? dayjs(`${filter.Year}-${filter.EndMonth}-01`) : null,
  //       startDate: filter.Year && filter.StartMonth ? dayjs(`${filter.Year}-${filter.StartMonth}-01`) : null,
  //       endDate: filter.Year && filter.EndMonth ? dayjs(`${filter.Year}-${filter.EndMonth}-01`) : null
  //     });

  //     setReportType(filter.Type || "");
  //     setSelectedYear(filter.Year || null);
  //     setSelectedQuarter(filter.SelectedQuarter || null);

  //     setShowTable(true);
  //     setDateRange([
  //       filter.Year && filter.StartMonth ? dayjs(`${filter.Year}-${filter.StartMonth}-01`) : null,
  //       filter.Year && filter.EndMonth ? dayjs(`${filter.Year}-${filter.EndMonth}-01`) : null
  //     ]);
  //   } else {
  //     form.resetFields();
  //     setReportType("");
  //     setSelectedYear(null);
  //     setSelectedQuarter(null);
  //     setShowTable(false);
  //     setDataSource([]);
  //   }
  // }, [Explanation, id]);

  useEffect(() => {
    if (id && Explanation) {
      form.setFieldsValue({
        ...Explanation.payload
      });

      setShowTable(true);
      setDataSource(ListExplanationTemplate?.listPayload);
      setShowTable(true);
    } else {
      form.resetFields();
      setReportType("");
      setSelectedYear(null);
      setSelectedQuarter(null);
      setShowTable(false);
      setDataSource([]);
    }
  }, [Explanation, id]);

  const calculateDates = useCallback(() => {
    if (!selectedYear) return;

    let start: dayjs.Dayjs | null = null;
    let end: dayjs.Dayjs | null = null;

    switch (reportType) {
      case "year":
        start = dayjs(`${selectedYear}-01-01`);
        end = dayjs(`${selectedYear}-12-31`);
        break;
      case "sixMonths":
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

  useEffect(() => {
    if (selectedYear && reportType && reportType !== "day") {
      calculateDates();
    }
  }, [reportType, selectedYear, monthRange, calculateDates]);

  return (
    <Spin
      spinning={
        LoadingListExplanationTemplate ||
        LoadingInsertAndUpdateExplanation ||
        LoadingGenerateExplanation ||
        LoadingExplanation
      }
    >
      <Form layout="vertical" form={form} onFinish={onFinish}>
        <div style={{ padding: 24, background: "#fff" }}>
          <Row gutter={16}>
            <Col span={12}>
              <Form.Item
                name="name"
                label="Tên bảng cân đối"
                rules={[{ required: true, message: "Nhập tên bảng cân đối" }]}
              >
                <Input placeholder="Nhập tên bảng cân đối" />
              </Form.Item>
            </Col>
            <Col span={12}>
              <Form.Item name="companyId" label="Công ty" rules={[{ required: true, message: "Chọn công ty" }]}>
                <TreeSelect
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
                <Select onChange={(value) => setReportType(value)}>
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
                  />
                </Form.Item>
              )}
            </Col>
          </Row>
          <Row gutter={16}>
            {reportType === "sixMonths" && (
              <Col span={6}>
                <Form.Item name="sixMonths" label="Chọn tháng" rules={[{ required: true }]}>
                  <Select onChange={(value) => setSelectedSixMonth(value)}>
                    <Option value="firstHalf">6 tháng đầu năm</Option>
                    <Option value="secondHalf">6 tháng cuối năm</Option>
                  </Select>
                </Form.Item>
              </Col>
            )}
            {reportType === "quarter" && (
              <Col span={6}>
                <Form.Item name="quarter" label="Chọn quý" rules={[{ required: true }]}>
                  <Select onChange={(value) => setSelectedQuarter(value)}>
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
                    disabled={!selectedYear}
                    onChange={(dates) => setMonthRange(dates ? dates : [null, null])}
                  />
                </Form.Item>
              </Col>
            )}
          </Row>

          <Col span={24}>
            <Form.Item>
              <Space>
                <Button
                  danger
                  type="primary"
                  htmlType="button"
                  onClick={handleProcess}
                  loading={LoadingInsertAndUpdateExplanation}
                  icon={<CheckCircleOutlined />}
                >
                  Xử lý
                </Button>
                <Button
                  type="primary"
                  htmlType="submit"
                  icon={<SaveOutlined />}
                  loading={LoadingInsertAndUpdateExplanation}
                >
                  Lưu
                </Button>
                <Button
                  type="default"
                  htmlType="button"
                  icon={<FileExcelOutlined />}
                  style={{
                    backgroundColor: "#52c41a",
                    color: "#fff",
                    border: "1px solid #52c41a"
                  }}
                  loading={LoadingInsertAndUpdateExplanation}
                >
                  Xuất Excel
                </Button>
              </Space>
            </Form.Item>
          </Col>

          <div style={{ marginTop: 24 }}>
            {showTable && (
              <Table
                bordered
                scroll={{ x: "max-content", y: "calc(100vh - 500px)" }}
                dataSource={dataSource}
                style={{ marginTop: 16 }}
                expandable={{
                  defaultExpandAllRows: true
                }}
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

export const NewAndUpdateExplanation = WithErrorBoundaryCustom(_NewAndUpdateExplanation);
