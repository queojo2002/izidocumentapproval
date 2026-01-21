import { CheckCircleOutlined, FileExcelOutlined, LockOutlined, SaveOutlined } from "@ant-design/icons";
import {
  Button,
  Col,
  DatePicker,
  Form,
  Input,
  InputNumber,
  Popconfirm,
  Row,
  Select,
  Space,
  Spin,
  Table,
  TableColumnsType,
  TreeSelect
} from "antd";
import dayjs from "dayjs";
import { useEffect, useMemo, useState } from "react";
import { useTranslation } from "react-i18next";
import {
  GetFileExcelBusinessPlanExcel,
  useGenerateBusinessPlanMutation,
  useGetBusinessPlanByIdQuery,
  useLockBusinessPlanMutation,
  useSaveBusinessPlanMutation
} from "~/API/services/BusinessPlan.service";
import { useGetListBusinessPlanTemplateQuery } from "~/API/services/BusinessPlanTemplate.service";
import { useGetListKHMasterDataQuery } from "~/API/services/KHMasterData.service";
import { useGetListPLMasterDataQuery } from "~/API/services/PLMasterData.service";
import { useGetListUnitQuery } from "~/API/services/UnitApis.service";
import { useGetListUnitOfMeasureQuery } from "~/API/services/UnitOfMeasure.service";
import { useGetListVatRateQuery } from "~/API/services/VatRate.service";
import { BusinessPlanDetail } from "~/models/businessPlanDTO";
import { KHMasterDataDTO } from "~/models/KHMasterDataDTO";
import { PLMasterDataDTO } from "~/models/PLMasterDataDTO";
import { UnitOfMeasureDTO } from "~/models/UnitOfMeasureDTO";
import { VatRateDTO } from "~/models/VatRateDTO";
import { HandleError } from "~/package/admin/components";
import { DEFAULT_TIME_ZONE } from "~/units/constants";
import WithErrorBoundaryCustom from "~/units/errorBounDary/WithErrorBoundaryCustom";
import { convertToTimeZone } from "~/units/helpers";
import { arrayToTree, renderTree } from "../../unit";

interface IProps {
  id?: string;
  setVisible: (v: boolean) => void;
  refetch: () => void;
}
function _NewAndUpdateBusinessPlan(props: IProps) {
  const { t } = useTranslation();

  const { RangePicker } = DatePicker;

  const { id, setVisible, refetch } = props;
  const [showTable, setShowTable] = useState(true);
  const [dateRange, setDateRange] = useState<[dayjs.Dayjs | null, dayjs.Dayjs | null]>([null, null]);

  const [form] = Form.useForm();
  const [dataSource, setDataSource] = useState<BusinessPlanDetail[]>([]);
  const [months, setMonths] = useState<string[]>([]);
  const [loadingExport, setLoadingExport] = useState(false);

  const columns: TableColumnsType<BusinessPlanDetail> = [
    {
      title: t("Business-Plan.index_code"),
      dataIndex: "indexCode",
      key: "indexCode",
      fixed: "left",
      width: 100,
      render: (text: any, record: BusinessPlanDetail) => renderCell(record, "indexCode")
    },
    {
      title: t("Business-Plan.content"),
      dataIndex: "name",
      key: "name",
      fixed: "left",
      width: 300,
      render: (text: any, record: BusinessPlanDetail) => renderCell(record, "name")
    },
    {
      title: t("Business-Plan.uomId"),
      key: "uomId",
      dataIndex: "uomId",
      fixed: "left",
      width: 120,
      render: (_: any, record: BusinessPlanDetail) => <>{renderCell(record, "uomId")}</>
    },
    {
      title: t("Business-Plan.vatRateId"),
      key: "vatRateId",
      dataIndex: "vatRateId",
      fixed: "left",
      width: 120,
      render: (_: any, record: BusinessPlanDetail) => <>{renderCell(record, "vatRateId")}</>
    },
    {
      title: t("Business-Plan.total"),
      dataIndex: "total",
      key: "total",
      fixed: "left",
      width: 160,
      render: (text: any, record: BusinessPlanDetail) => renderCell(record, "total")
    },
    {
      title: t("Business-Plan.average"),
      dataIndex: "average",
      key: "average",
      fixed: "left",
      width: 160,
      render: (text: any, record: BusinessPlanDetail) => renderCell(record, "average")
    },
    {
      title: t("Business-Plan.description"),
      dataIndex: "description",
      key: "description",
      fixed: "left",
      width: 120,
      render: (text: any, record: BusinessPlanDetail) => renderCell(record, "description")
    },
    {
      title: t("Business-Plan.sddk"),
      dataIndex: "sddk",
      key: "sddk",
      fixed: "left",
      width: 120,
      render: (text: any, record: BusinessPlanDetail) => renderCell(record, "sddk")
    }
  ];

  const { data: ListUnit, isLoading: LoadingListUnit } = useGetListUnitQuery({ pageSize: 0, pageNumber: 0 });
  const arrayToTreeSelect = arrayToTree(ListUnit?.listPayload ?? []);

  const { data: PLMasterData, isLoading: LoadingPLMasterData } = useGetListPLMasterDataQuery({
    pageSize: 0,
    pageNumber: 0
  });

  const { data: KhMasterData, isLoading: LoadingKhMasterData } = useGetListKHMasterDataQuery({
    pageSize: 0,
    pageNumber: 0
  });

  const { data: UOMData, isLoading: LoadingUOMData } = useGetListUnitOfMeasureQuery({
    pageSize: 0,
    pageNumber: 0
  });

  const { data: VATData, isLoading: LoadingVATData } = useGetListVatRateQuery({
    pageSize: 0,
    pageNumber: 0
  });

  const [generateBusinessPlan, { isLoading: LoadingGenerateBusinessPlan }] = useGenerateBusinessPlanMutation();
  const [saveBusinessPlan, { isLoading: LoadingSaveBusinessPlan }] = useSaveBusinessPlanMutation();
  const [lockBusinessPlan, { isLoading: LoadingLockBusinessPlan }] = useLockBusinessPlanMutation();

  const { data: ListBusinessPlanTemplate, isLoading: LoadingListBusinessPlanTemplate } =
    useGetListBusinessPlanTemplateQuery({
      pageNumber: 0,
      pageSize: 0
    });

  const {
    data: BusinessPlan,
    isLoading: LoadingBusinessPlan,
    refetch: refetchBusinessPlan
  } = useGetBusinessPlanByIdQuery({ id: id! }, { skip: !id });

  const khOptions = useMemo(() => {
    return (
      KhMasterData?.listPayload?.map((item: KHMasterDataDTO) => {
        const correspondingPL = PLMasterData?.listPayload?.find((pl: PLMasterDataDTO) => pl.id === item.plId);

        return {
          label: `${correspondingPL?.plCode} - ${item.code} - ${item.name}`,
          value: item.id
        };
      }) || []
    );
  }, [KhMasterData, PLMasterData]);

  const uomOptions = useMemo(() => {
    return (
      UOMData?.listPayload?.map((item: UnitOfMeasureDTO) => ({
        label: item.name,
        value: item.id
      })) || []
    );
  }, [UOMData]);

  const vatOptions = useMemo(() => {
    return (
      VATData?.listPayload?.map((item: VatRateDTO) => ({
        label: item.code,
        value: item.id
      })) || []
    );
  }, [VATData]);

  // ================== Helpers ==================
  const hasFormula = (row: BusinessPlanDetail) => row.internalFormulaDTO && row.internalFormulaDTO.length > 0;

  // --- Tính Total ---
  const calcTotal = (row: BusinessPlanDetail, visited: Set<string> = new Set()): number => {
    if (visited.has(row.businessPlanTemplateDetailId)) return 0;
    visited.add(row.businessPlanTemplateDetailId);

    if (hasFormula(row)) {
      return row.internalFormulaDTO!.reduce((result, f, idx) => {
        const child = dataSource.find((d) => d.businessPlanTemplateDetailId === f.formulaId);
        if (!child) return result;
        const childVal = calcTotal(child, visited);

        if (idx === 0 && (f.operator === "*" || f.operator === "/")) return childVal;

        switch (f.operator) {
          case "+":
            return result + childVal;
          case "-":
            return result - childVal;
          case "*":
            return result * childVal;
          case "/":
            return childVal !== 0 ? result / childVal : result;
          default:
            return result;
        }
      }, 0);
    }

    // không công thức
    return row.total ?? 0;
  };

  // --- Tính Average ---
  const calcAvg = (row: BusinessPlanDetail, visited: Set<string> = new Set()): number => {
    if (visited.has(row.businessPlanTemplateDetailId)) return 0;
    visited.add(row.businessPlanTemplateDetailId);

    // if (hasFormula(row)) {
    //   return row.internalFormulaDTO!.reduce((result, f, idx) => {
    //     const child = dataSource.find((d) => d.businessPlanTemplateDetailId === f.formulaId);
    //     if (!child) return result;
    //     const childVal = calcAvg(child, visited);

    //     if (idx === 0 && (f.operator === "*" || f.operator === "/")) return childVal;

    //     switch (f.operator) {
    //       case "+":
    //         return result + childVal;
    //       case "-":
    //         return result - childVal;
    //       case "*":
    //         return result * childVal;
    //       case "/":
    //         return childVal !== 0 ? result / childVal : result;
    //       default:
    //         return result;
    //     }
    //   }, 0);
    // }

    // không công thức -> Total / số tháng có số liệu khác 0
    const count = row.businessPlanDetailMonthlyValues.filter((m) => m.value !== 0).length;
    return count > 0 ? (row.total ?? 0) / count : 0;
  };

  // --- Tính Month (cho trigger) ---
  const calcMonthFormula = (row: BusinessPlanDetail, monthKey: string, visited: Set<string> = new Set()): number => {
    if (visited.has(row.businessPlanTemplateDetailId)) return 0;
    visited.add(row.businessPlanTemplateDetailId);

    if (hasFormula(row)) {
      return row.internalFormulaDTO!.reduce((result, f, idx) => {
        const child = dataSource.find((d) => d.businessPlanTemplateDetailId === f.formulaId);
        if (!child) return result;
        const childVal = calcMonthFormula(child, monthKey, visited);

        if (idx === 0 && (f.operator === "*" || f.operator === "/")) return childVal;

        switch (f.operator) {
          case "+":
            return result + childVal;
          case "-":
            return result - childVal;
          case "*":
            return result * childVal;
          case "/":
            return childVal !== 0 ? result / childVal : result;
          default:
            return result;
        }
      }, 0);
    }

    const [m, y] = monthKey.split("/");
    const found = row.businessPlanDetailMonthlyValues.find((v) => v.month === m && v.year === y);
    return found?.value ?? 0;
  };

  // ================== Handlers ==================
  // nhập Total (chỉ cho dòng không công thức)
  const handleTotalChange = (rowId: string, newTotal: number) => {
    setDataSource((prev) =>
      prev.map((row) => {
        if (row.businessPlanTemplateDetailId === rowId && !hasFormula(row)) {
          const perMonth = months.length ? newTotal / months.length : 0;
          const newMonths = row.businessPlanDetailMonthlyValues.map((m) => ({
            ...m,
            value: parseFloat(perMonth.toFixed(2))
          }));
          const newAverage =
            row.businessPlanDetailMonthlyValues.filter((x) => x.value !== 0).length > 0
              ? newTotal / row.businessPlanDetailMonthlyValues.filter((x) => x.value !== 0).length
              : 0;
          return {
            ...row,
            businessPlanDetailMonthlyValues: newMonths,
            total: newTotal,
            average: parseFloat(newAverage.toFixed(2))
          };
        }
        return row;
      })
    );
  };

  // nhập Month
  const handleMonthChange = (rowId: string, monthKey: string, val: number) => {
    setDataSource((prev) =>
      prev.map((row) => {
        if (row.businessPlanTemplateDetailId === rowId) {
          const [m, y] = monthKey.split("/");
          const newMonths = row.businessPlanDetailMonthlyValues.map((v) =>
            v.month === m && v.year === y ? { ...v, value: val } : v
          );

          // Tính lại total từ tất cả các tháng
          const newTotal = newMonths.reduce((sum, month) => sum + (month.value || 0), 0);

          let newAverage = 0;
          const nonZeroMonths = newMonths.filter((x) => x.value !== 0).length;
          if (nonZeroMonths > 0) {
            newAverage = newTotal / nonZeroMonths;
          }

          return {
            ...row,
            businessPlanDetailMonthlyValues: newMonths,
            total: newTotal,
            average: parseFloat(newAverage.toFixed(2))
          };
        }
        return row;
      })
    );
  };

  // trigger tính lại tháng theo công thức
  const handleMonthFormula = (rowId: string, monthKey: string) => {
    setDataSource((prev) =>
      prev.map((row) => {
        if (row.businessPlanTemplateDetailId === rowId && hasFormula(row)) {
          const newVal = calcMonthFormula(row, monthKey);
          const [m, y] = monthKey.split("/");
          const newMonths = row.businessPlanDetailMonthlyValues.map((v) =>
            v.month === m && v.year === y ? { ...v, value: newVal } : v
          );

          // Tính lại total từ tất cả các tháng
          const newTotal = newMonths.reduce((sum, month) => sum + (month.value || 0), 0);

          let newAverage = 0;
          const nonZeroMonths = newMonths.filter((x) => x.value !== 0).length;
          if (nonZeroMonths > 0) {
            newAverage = newTotal / nonZeroMonths;
          }

          return {
            ...row,
            businessPlanDetailMonthlyValues: newMonths,
            total: newTotal,
            average: parseFloat(newAverage.toFixed(2))
          };
        }
        return row;
      })
    );
  };

  const handleFieldChange = (rowId: string, field: keyof BusinessPlanDetail, val: any) => {
    setDataSource((prev) => prev.map((row) => (row.id === rowId ? { ...row, [field]: val } : row)));
  };

  const onFinish = async (payload: any) => {
    try {
      const enrichedDataSource = dataSource.map((row) => {
        let total = row.total ?? 0;
        if (row.internalFormulaDTO?.length > 0) {
          total = calcTotal(row);
        }

        // let avg = row.average ?? 0;
        // if (row.internalFormulaDTO?.length > 0) {
        //   avg = calcAvg(row);
        // } else if (total && row.businessPlanDetailMonthlyValues.length > 0) {
        //   const count = row.businessPlanDetailMonthlyValues.filter((m) => m.value !== 0).length;
        //   avg = count > 0 ? total / count : 0;
        // }

        let avg = row.average ?? 0;
        if (total && row.businessPlanDetailMonthlyValues.length > 0) {
          const count = row.businessPlanDetailMonthlyValues.filter((m) => m.value !== 0).length;
          avg = count > 0 ? total / count : 0;
        }

        return {
          ...row,
          total: Number(total),
          average: parseFloat(avg.toFixed(2))
        };
      });

      const newPayload: any = {
        name: payload.name,
        businessPlanTemplateId: form.getFieldValue("templateId"),
        companyId: form.getFieldValue("companyId"),
        fromDate: dateRange[0] ? convertToTimeZone(dateRange[0], DEFAULT_TIME_ZONE) : null,
        toDate: dateRange[1] ? convertToTimeZone(dateRange[1], DEFAULT_TIME_ZONE) : null,
        businessPlanDetails: enrichedDataSource
      };

      if (id) {
        newPayload.id = id;
      }

      const res = await saveBusinessPlan({
        BusinessPlan: newPayload
      }).unwrap();

      if (res.success) {
        setVisible(false);
      }
    } catch (error: any) {
      await HandleError(error);
    } finally {
      refetch();
      refetchBusinessPlan();
    }
  };

  const handleProcess = async () => {
    try {
      const values = await form.validateFields();

      const newPayload: any = {
        businessPlanTemplateId: values.templateId,
        companyId: values.companyId,
        fromDate: dateRange[0] ? convertToTimeZone(dateRange[0], DEFAULT_TIME_ZONE) : null,
        toDate: dateRange[1] ? convertToTimeZone(dateRange[1], DEFAULT_TIME_ZONE) : null
      };

      const res = await generateBusinessPlan({
        BusinessPlan: {
          ...newPayload
        }
      }).unwrap();

      if (res.success) {
        setShowTable(true);
        setDataSource(res.listPayload || []);
        setMonths(res.listPayload?.[0]?.businessPlanDetailMonthlyValues.map((x) => x.month + "/" + x.year) || []);
      }
    } catch (error: any) {
      if (error.errorFields) {
        return;
      }
      await HandleError(error);
    }
  };

  const renderCell = (data: BusinessPlanDetail, columnKey?: React.Key | undefined) => {
    const cellValue = data[columnKey as keyof BusinessPlanDetail];

    switch (columnKey) {
      case "indexCode":
        return (
          <Input
            style={{ width: "100%" }}
            value={cellValue as string}
            onChange={(e) => handleFieldChange(data.id, "name", e.target.value)}
          />
        );
      case "name": {
        const value = !data.isUseKh ? cellValue : data.khId;
        if (!data.isUseKh) {
          return (
            <Input
              style={{ width: "100%" }}
              value={value as string}
              onChange={(e) => handleFieldChange(data.id, "name", e.target.value)}
            />
          );
        } else {
          return (
            <Select
              style={{ width: "100%" }}
              showSearch
              filterOption={(input, option) => (option?.label as string).toLowerCase().includes(input.toLowerCase())}
              value={value ?? undefined}
              onChange={(value) => handleFieldChange(data.id, "khId", value)}
              options={khOptions}
            />
          );
        }
      }
      case "uomId":
        return (
          <Select
            showSearch
            filterOption={(input, option) =>
              (option?.label as unknown as string).toLowerCase().indexOf(input.toLowerCase()) >= 0
            }
            style={{ width: "100%" }}
            value={cellValue as string}
            onChange={(value) => handleFieldChange(data.id, "uomId", value)}
            options={uomOptions}
          />
        );
      case "vatRateId":
        return (
          <Select
            showSearch
            filterOption={(input, option) =>
              (option?.label as unknown as string).toLowerCase().indexOf(input.toLowerCase()) >= 0
            }
            style={{ width: "100%" }}
            value={cellValue as string}
            onChange={(value) => handleFieldChange(data.id, "vatRateId", value)}
            options={vatOptions}
          />
        );
      case "total":
        return data.internalFormulaDTO && data.internalFormulaDTO.length > 0 ? (
          <InputNumber
            disabled={true}
            style={{ width: "100%" }}
            value={calcTotal(data)}
            formatter={(value) => `${value}`.replace(/\B(?=(\d{3})+(?!\d))/g, ",")}
          />
        ) : (
          <InputNumber
            style={{ width: "100%" }}
            value={data.total || 0}
            onChange={(val) => handleTotalChange(data.businessPlanTemplateDetailId, val || 0)}
            formatter={(value) => `${value}`.replace(/\B(?=(\d{3})+(?!\d))/g, ",")}
          />
        );
      case "average":
        return data.internalFormulaDTO && data.internalFormulaDTO.length > 0 ? (
          <InputNumber
            disabled={true}
            style={{ width: "100%" }}
            value={calcAvg(data)}
            formatter={(v) => `${v}`.replace(/\B(?=(\d{3})+(?!\d))/g, ",")}
          />
        ) : (
          <InputNumber
            style={{ width: "100%" }}
            value={
              data.total && data.businessPlanDetailMonthlyValues.filter((x) => x.value !== 0).length > 0
                ? data.total / data.businessPlanDetailMonthlyValues.filter((x) => x.value !== 0).length
                : 0
            }
            onChange={(val) => handleFieldChange(data.id, "average", parseFloat((val || 0).toFixed(2)))}
            formatter={(v) => `${v}`.replace(/\B(?=(\d{3})+(?!\d))/g, ",")}
          />
        );
      case "sddk":
        return (
          <InputNumber
            style={{ width: "100%" }}
            value={cellValue as string}
            onChange={(val) => handleFieldChange(data.id, "sddk", val || 0)}
            formatter={(value) => `${value}`.replace(/\B(?=(\d{3})+(?!\d))/g, ",")}
          />
        );
      case "description":
        return (
          <Input
            style={{ width: "100%" }}
            value={cellValue as string}
            onChange={(e) => handleFieldChange(data.id, "description", e.target.value)}
          />
        );
      default:
        return null;
    }
  };

  const monthCols = months.map((m) => ({
    title: m,
    width: 200,
    render: (_: any, record: BusinessPlanDetail) => {
      const value = record.businessPlanDetailMonthlyValues.find((v) => `${v.month}/${v.year}` === m)?.value;

      return !hasFormula(record) ? (
        <InputNumber
          value={value}
          onChange={(val) => handleMonthChange(record.businessPlanTemplateDetailId, m, val || 0)}
          style={{ width: "100%" }}
          formatter={(v) => `${v}`.replace(/\B(?=(\d{3})+(?!\d))/g, ",")}
        />
      ) : (
        <Space>
          <InputNumber
            value={value}
            onChange={(val) => handleMonthChange(record.businessPlanTemplateDetailId, m, val || 0)}
            style={{ width: "100%" }}
            formatter={(v) => `${v}`.replace(/\B(?=(\d{3})+(?!\d))/g, ",")}
          />
          <Button size="small" onClick={() => handleMonthFormula(record.businessPlanTemplateDetailId, m)}>
            Tính
          </Button>
        </Space>
      );
    }
  }));

  const handleLockData = async () => {
    try {
      await lockBusinessPlan({ id: id! });
    } catch (error: any) {
      await HandleError(error);
    } finally {
      refetchBusinessPlan();
      refetch();
    }
  };

  const handleExport = async () => {
    try {
      setLoadingExport(true);
      const res = await GetFileExcelBusinessPlanExcel(id!);
      const data = res?.data as Blob;
      const file = new Blob([data]);
      const a = document.createElement("a");
      a.href = window.URL.createObjectURL(file);
      a.download = `BaoCao_KeHoachKinhDoanh_${Date.now()}.xlsx`;
      a.click();
    } catch (error: any) {
      await HandleError(error);
    } finally {
      setLoadingExport(false);
    }
  };

  useEffect(() => {
    if (id && BusinessPlan) {
      form.setFieldsValue({
        ...BusinessPlan.payload,
        templateId: BusinessPlan.payload.businessPlanTemplateId,
        dateRange: [dayjs(BusinessPlan.payload.fromDate), dayjs(BusinessPlan.payload.toDate)]
      });

      setDataSource(BusinessPlan?.payload?.businessPlanDetails);
      setDateRange([dayjs(BusinessPlan.payload.fromDate), dayjs(BusinessPlan.payload.toDate)]);
      setShowTable(true);
      setMonths(
        BusinessPlan.payload.businessPlanDetails[0].businessPlanDetailMonthlyValues.map((x) => x.month + "/" + x.year)
      );
    } else {
      form.resetFields();
      setShowTable(false);
      setDataSource([]);
    }
  }, [BusinessPlan, id]);

  return (
    <Spin
      spinning={
        LoadingGenerateBusinessPlan ||
        LoadingBusinessPlan ||
        LoadingPLMasterData ||
        LoadingKhMasterData ||
        LoadingUOMData ||
        LoadingVATData ||
        LoadingListBusinessPlanTemplate ||
        LoadingSaveBusinessPlan ||
        LoadingLockBusinessPlan ||
        loadingExport
      }
    >
      <Form layout="vertical" form={form} onFinish={onFinish}>
        <div style={{ padding: 24, background: "#fff" }}>
          <Row gutter={16}>
            <Col span={12}>
              <Form.Item
                name="name"
                label={t("Business-Plan.name")}
                rules={[{ required: true, message: t("Business-Plan.name") }]}
              >
                <Input placeholder={t("Business-Plan.name")} />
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
            <Col span={12}>
              <Form.Item name="dateRange" label="Chọn năm/tháng" rules={[{ required: true }]}>
                <RangePicker
                  picker="month"
                  style={{ width: "100%" }}
                  placeholder={["Năm/tháng bắt đầu", "Năm/tháng kết thúc"]}
                  onChange={(dates) => setDateRange(dates ? dates : [null, null])}
                />
              </Form.Item>
            </Col>

            <Col span={12}>
              <Form.Item name="templateId" label="Mẫu" rules={[{ required: true }]}>
                <Select
                  placeholder="Chọn mẫu"
                  options={ListBusinessPlanTemplate?.listPayload?.map((x) => ({ label: x.name, value: x.id })) || []}
                ></Select>
              </Form.Item>
            </Col>
          </Row>

          <Col span={24}>
            <Form.Item>
              <Space>
                <Button
                  danger
                  disabled={BusinessPlan?.payload.isBlocked === true}
                  type="primary"
                  htmlType="button"
                  onClick={handleProcess}
                  loading={LoadingSaveBusinessPlan}
                  icon={<CheckCircleOutlined />}
                >
                  Xử lý
                </Button>
                <Button
                  disabled={BusinessPlan?.payload.isBlocked === true}
                  type="primary"
                  htmlType="submit"
                  icon={<SaveOutlined />}
                  loading={LoadingSaveBusinessPlan}
                >
                  Lưu
                </Button>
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
                >
                  Xuất Excel
                </Button>
                <Popconfirm
                  title="Xác nhận khóa dữ liệu"
                  description="Bạn có chắc chắn muốn khóa dữ liệu này không?"
                  onConfirm={handleLockData}
                  okText="Có"
                  cancelText="Không"
                >
                  <Button
                    hidden={!id}
                    type="default"
                    htmlType="button"
                    icon={<LockOutlined />}
                    loading={LoadingLockBusinessPlan}
                    style={{
                      backgroundColor: "#faad14",
                      color: "#fff",
                      border: "1px solid #faad14"
                    }}
                  >
                    Khóa dữ liệu
                  </Button>
                </Popconfirm>
              </Space>
            </Form.Item>
          </Col>

          <div style={{ marginTop: 24 }}>
            {showTable && (
              <Table
                scroll={{ x: "max-content", y: "calc(100vh - 200px)" }}
                dataSource={dataSource}
                rowKey={(record) => record.id}
                columns={[...columns, ...monthCols]}
                virtual
                bordered
                pagination={false}
              />
            )}
          </div>
        </div>
      </Form>
    </Spin>
  );
}

export const NewAndUpdateBusinessPlan = WithErrorBoundaryCustom(_NewAndUpdateBusinessPlan);
