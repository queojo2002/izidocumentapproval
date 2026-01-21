import { CheckCircleOutlined, SaveOutlined } from "@ant-design/icons";
import { Button, Col, Form, Input, InputNumber, Row, Select, Space, Spin, Table, TableColumnsType } from "antd";
import { useCallback, useEffect, useMemo, useState } from "react";
import { useTranslation } from "react-i18next";
import { useGetListBusinessPlanQuery } from "~/API/services/BusinessPlan.service";
import {
  useGenerateBusinessPlanActualMutation,
  useGetBusinessPlanActualByIdQuery,
  useSaveBusinessPlanActualMutation
} from "~/API/services/BusinessPlanActual.service";
import { useGetListBusinessPlanTemplateQuery } from "~/API/services/BusinessPlanTemplate.service";
import { useGetListKHMasterDataQuery } from "~/API/services/KHMasterData.service";
import { useGetListPLMasterDataQuery } from "~/API/services/PLMasterData.service";
import { useGetListUnitOfMeasureQuery } from "~/API/services/UnitOfMeasure.service";
import { useGetListVatRateQuery } from "~/API/services/VatRate.service";
import { BusinessPlanActualDetail } from "~/models/businessPlanActualDTO";
import { KHMasterDataDTO } from "~/models/KHMasterDataDTO";
import { PLMasterDataDTO } from "~/models/PLMasterDataDTO";
import { UnitOfMeasureDTO } from "~/models/UnitOfMeasureDTO";
import { VatRateDTO } from "~/models/VatRateDTO";
import { HandleError } from "~/package/admin/components";
import WithErrorBoundaryCustom from "~/units/errorBounDary/WithErrorBoundaryCustom";
interface IProps {
  id?: string;
  setVisible: (v: boolean) => void;
  refetch: () => void;
}
function _NewAndUpdateBusinessPlanActual(props: IProps) {
  const { t } = useTranslation();

  const { id, setVisible, refetch } = props;
  const [form] = Form.useForm();
  const [showTable, setShowTable] = useState(false);
  const [dataSource, setDataSource] = useState<any[]>([]);
  const [businessPlanTemplateId, setBusinessPlanTemplateId] = useState<string | undefined>();

  const [saveBusinessPlanActual, { isLoading: LoadingSaveBusinessPlanActual }] = useSaveBusinessPlanActualMutation();

  const [generateBusinessPlanActual, { isLoading: LoadingGenerateBusinessPlanActual }] =
    useGenerateBusinessPlanActualMutation();

  const { data: ListBusinessPlan, isLoading: LoadingListBusinessPlan } = useGetListBusinessPlanQuery({
    pageSize: 0,
    pageNumber: 0
  });

  const { data: ListBusinessPlanTemplate, isLoading: LoadingListBusinessPlanTemplate } =
    useGetListBusinessPlanTemplateQuery({
      pageSize: 0,
      pageNumber: 0
    });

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

  const {
    data: BusinessPlanActual,
    isLoading: LoadingBusinessPlanActual,
    refetch: refetchBusinessPlanActual
  } = useGetBusinessPlanActualByIdQuery(
    {
      id: id!
    },
    { skip: !id }
  );

  const onFinish = async (payload: any) => {
    try {
      const newPayload = {
        ...payload,
        businessPlanIds: payload.businessPlanIds,
        businessPlanTemplateId: payload.businessPlanTemplateId,
        name: payload.name,
        businessPlanActualDetails: dataSource
      };

      if (id) {
        newPayload.id = id;
      }

      const res = await saveBusinessPlanActual({
        BusinessPlanActual: {
          ...newPayload
        }
      }).unwrap();

      if (res.success) {
        setShowTable(true);
        setVisible(false);
      }
    } catch (error: any) {
      await HandleError(error);
    } finally {
      refetch();
      refetchBusinessPlanActual();
    }
  };

  const handleGenerate = async () => {
    try {
      const values = await form.validateFields();

      const newPayload = {
        ...values
      };

      const res = await generateBusinessPlanActual({
        businessPlanIds: newPayload.businessPlanIds,
        businessPlanTemplateId: newPayload.businessPlanTemplateId,
        name: newPayload.name
      }).unwrap();

      if (res.success) {
        setShowTable(true);
        setDataSource(res.payload?.businessPlanActualDetails);

        const firstDetail = res.payload?.businessPlanActualDetails[0];

        if (firstDetail && firstDetail.businessPlanActualDetailMonthlyValues) {
          setColumns((prevColumns) => {
            const updatedColumns = prevColumns.slice(0, 5);
            firstDetail.businessPlanActualDetailMonthlyValues.forEach((item: any) => {
              let columnKey = null;
              if (item.title === "Actual" || item.title === "Plan") {
                columnKey = `${item.month} /${item.year}`.replace(/\s+/g, "");
              } else {
                columnKey = item.title;
              }

              const newColumn = {
                title: columnKey,
                key: item.index,
                dataIndex: item.index,
                width: 150,
                align: "center" as const,
                render: (text: any, record: any) => renderCell(record, item.index)
              };
              updatedColumns.push(newColumn);
            });
            return updatedColumns;
          });
        }
      }
    } catch (error: any) {
      if (error.errorFields) {
        return;
      }
      await HandleError(error);
    }
  };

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
  }, [KhMasterData?.listPayload, PLMasterData?.listPayload]);

  const uomOptions = useMemo(() => {
    return (
      UOMData?.listPayload?.map((item: UnitOfMeasureDTO) => ({
        label: item.name,
        value: item.id
      })) || []
    );
  }, [UOMData?.listPayload]);

  const vatOptions = useMemo(() => {
    return (
      VATData?.listPayload?.map((item: VatRateDTO) => ({
        label: item.code,
        value: item.id
      })) || []
    );
  }, [VATData?.listPayload]);

  const renderCell = useCallback(
    (data: BusinessPlanActualDetail, columnKey?: React.Key | undefined) => {
      const cellValue = data[columnKey as keyof BusinessPlanActualDetail];

      switch (columnKey) {
        case "indexCode":
          return (
            <Input
              style={{ width: "100%" }}
              value={cellValue as string}
              onChange={(value) => handleFieldChange(data.id, "indexCode", value.target.value)}
            />
          );
        case "name": {
          const value = !data.isUseKh ? cellValue : data.khId;
          if (!data.isUseKh) {
            return <Input style={{ width: "100%" }} value={value as string} />;
          } else {
            return (
              <Select
                style={{ width: "100%" }}
                showSearch
                filterOption={(input, option) => (option?.label as string).toLowerCase().includes(input.toLowerCase())}
                value={value ?? undefined}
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
              options={uomOptions}
              onChange={(value) => handleFieldChange(data.id, "uomId", value)}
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
              options={vatOptions}
              onChange={(value) => handleFieldChange(data.id, "vatRateId", value)}
            />
          );
        case "total":
          return (
            <InputNumber
              style={{ width: "100%" }}
              value={data.total || 0}
              formatter={(value) => `${value}`.replace(/\B(?=(\d{3})+(?!\d))/g, ",")}
            />
          );
        case "average":
          return (
            <InputNumber
              style={{ width: "100%" }}
              value={data.average || 0}
              formatter={(value) => `${value}`.replace(/\B(?=(\d{3})+(?!\d))/g, ",")}
            />
          );
        case "sddk":
          return (
            <InputNumber
              style={{ width: "100%" }}
              value={data.sddk || 0}
              onChange={(value) => handleFieldChange(data.id, "sddk", value)}
              formatter={(v) => `${v}`.replace(/\B(?=(\d{3})+(?!\d))/g, ",")}
            />
          );
        default:
          if (columnKey) {
            const foundItem = data.businessPlanActualDetailMonthlyValues.find(
              (e: any) => e.index === Number(columnKey)
            );
            const value = foundItem ? foundItem.value : 0;
            return (
              <InputNumber
                style={{ width: "100%" }}
                value={value as unknown as string}
                formatter={(value) => `${value}`.replace(/\B(?=(\d{3})+(?!\d))/g, ",")}
              />
            );
          }
          return null;
      }
    },
    [vatOptions, uomOptions, khOptions, LoadingVATData, LoadingUOMData, LoadingKhMasterData]
  );

  const [columns, setColumns] = useState<TableColumnsType<BusinessPlanActualDetail>>([
    {
      title: t("Business-Plan.index_code"),
      dataIndex: "indexCode",
      key: "indexCode",
      fixed: "left",
      width: 100,
      render: (text: any, record: BusinessPlanActualDetail) => renderCell(record, "indexCode")
    },
    {
      title: t("Business-Plan.content"),
      dataIndex: "name",
      key: "name",
      fixed: "left",
      width: 300,
      render: (text: any, record: BusinessPlanActualDetail) => renderCell(record, "name")
    },
    {
      title: t("Business-Plan.uomId"),
      key: "uomId",
      dataIndex: "uomId",
      fixed: "left",
      width: 120,
      render: (_: any, record: BusinessPlanActualDetail) => <>{renderCell(record, "uomId")}</>
    },
    {
      title: t("Business-Plan.vatRateId"),
      key: "vatRateId",
      dataIndex: "vatRateId",
      fixed: "left",
      width: 120,
      render: (_: any, record: BusinessPlanActualDetail) => <>{renderCell(record, "vatRateId")}</>
    },
    {
      title: t("Business-Plan.sddk"),
      dataIndex: "sddk",
      key: "sddk",
      fixed: "left",
      width: 150,
      render: (text: any, record: BusinessPlanActualDetail) => renderCell(record, "sddk")
    }
  ]);

  const handleFieldChange = (rowId: string, field: keyof BusinessPlanActualDetail, val: any) => {
    setDataSource((prev) => prev.map((row) => (row.id === rowId ? { ...row, [field]: val } : row)));
  };

  useEffect(() => {
    if (id && BusinessPlanActual) {
      form.setFieldsValue({
        ...BusinessPlanActual.payload,
        name: BusinessPlanActual.payload?.name,
        businessPlanIds: BusinessPlanActual.payload?.businessPlanActualMappings.map((item) => item.businessPlanId),
        businessPlanTemplateId: BusinessPlanActual.payload?.businessPlanTemplateId
      });
      setBusinessPlanTemplateId(BusinessPlanActual.payload?.businessPlanTemplateId);
      setShowTable(true);
      setDataSource(BusinessPlanActual.payload?.businessPlanActualDetails);

      const firstDetail = BusinessPlanActual.payload?.businessPlanActualDetails[0];

      if (firstDetail && firstDetail.businessPlanActualDetailMonthlyValues) {
        setColumns((prevColumns) => {
          const updatedColumns = prevColumns.slice(0, 5);
          firstDetail.businessPlanActualDetailMonthlyValues.forEach((item: any) => {
            let columnKey = null;
            if (item.title === "Actual" || item.title === "Plan") {
              columnKey = `${item.month} /${item.year}`.replace(/\s+/g, "");
            } else {
              columnKey = item.title;
            }

            const newColumn = {
              title: columnKey,
              key: item.index,
              dataIndex: item.index,
              width: 150,
              align: "center" as const,
              render: (text: any, record: any) => renderCell(record, item.index)
            };
            updatedColumns.push(newColumn);
          });
          return updatedColumns;
        });
      }
    } else {
      form.resetFields();
      setShowTable(false);
      setDataSource([]);
    }
  }, [id, BusinessPlanActual, form]);

  // const handleExport = async () => {
  //   try {
  //     setLoadingExport(true);
  //     const status = AccrualBalanceSheet?.payload?.status;
  //     const fileName = AccrualBalanceSheet?.payload?.fileName;
  //     if (status === "Auto" && fileName) {
  //       const res = await DownloadAccrualBalanceSheetFile(fileName);

  //       const data = res.data as Blob;
  //       const file = new Blob([data], {
  //         type: "application/vnd.openxmlformats-officedocument.spreadsheetml.sheet"
  //       });

  //       const a = document.createElement("a");
  //       a.href = window.URL.createObjectURL(file);
  //       a.download = fileName;
  //       a.click();

  //       window.URL.revokeObjectURL(a.href);
  //     } else {
  //       const res = await GetFileExcelAccrualBalanceSheetExcel(id!);
  //       const data = res?.data as Blob;
  //       const file = new Blob([data]);
  //       const a = document.createElement("a");
  //       a.href = window.URL.createObjectURL(file);
  //       a.download = `BaoCao_CanDoiPhatSinh_${Date.now()}.xlsx`;
  //       a.click();
  //     }
  //   } catch (error: any) {
  //     await HandleError(error);
  //   } finally {
  //     setLoadingExport(false);
  //   }
  // };

  // const handleExportAll = async () => {
  //   try {
  //     setLoadingExport(true);

  //     const newPayload = {
  //       ...form.getFieldsValue(),
  //       year: dayjs(form.getFieldsValue().year).year()
  //     };

  //     if (reportType === "month") {
  //       newPayload.startMonth = dayjs(form.getFieldsValue().month[0]).month() + 1;
  //       newPayload.endMonth = dayjs(form.getFieldsValue().month[1]).month() + 1;
  //     }

  //     const res = await GetFileExcelAccrualBalanceSheetExcelAll({ AccrualBalanceSheet: newPayload });
  //     const data = res?.data as Blob;
  //     const file = new Blob([data]);
  //     const a = document.createElement("a");
  //     a.href = window.URL.createObjectURL(file);
  //     a.download = `BaoCao_All_${Date.now()}.xlsx`;
  //     a.click();
  //   } catch (error: any) {
  //     await HandleError(error);
  //   } finally {
  //     setLoadingExport(false);
  //   }
  // };

  useEffect(() => {
    setColumns((prev) =>
      prev.map((col) => (col.render ? { ...col, render: (_, record) => renderCell(record, col.key) } : col))
    );
  }, [renderCell]);

  return (
    <Spin
      spinning={
        LoadingListBusinessPlan ||
        LoadingSaveBusinessPlanActual ||
        LoadingListBusinessPlan ||
        LoadingListBusinessPlanTemplate ||
        LoadingKhMasterData ||
        LoadingUOMData ||
        LoadingVATData ||
        LoadingGenerateBusinessPlanActual ||
        LoadingPLMasterData ||
        LoadingBusinessPlanActual
      }
    >
      <Form layout="vertical" form={form} onFinish={onFinish}>
        <div style={{ padding: 24, background: "#fff" }}>
          <Row gutter={[16, 16]}>
            <Col span={24}>
              <Form.Item
                name="name"
                label={t("Business-Plan-Actual.name")}
                rules={[{ required: true, message: t("Business-Plan-Actual.please_input_name") }]}
              >
                <Input placeholder={t("Business-Plan-Actual.please_input_name")} />
              </Form.Item>
            </Col>
          </Row>

          <Row gutter={[16, 16]}>
            <Col span={12}>
              <Form.Item
                name="businessPlanTemplateId"
                label={t("Business-Plan-Actual.business-plan-template")}
                rules={[{ required: true, message: t("Business-Plan-Actual.please_select_template") }]}
              >
                <Select
                  onChange={(value) => {
                    setBusinessPlanTemplateId(value);
                    form.setFieldsValue({
                      businessPlanIds: []
                    });
                  }}
                  placeholder={t("Business-Plan-Actual.please_select_template")}
                  loading={LoadingListBusinessPlanTemplate}
                  showSearch
                  allowClear
                  options={ListBusinessPlanTemplate?.listPayload?.map((item) => ({
                    label: item.name,
                    value: item.id
                  }))}
                />
              </Form.Item>
            </Col>

            <Col span={12}>
              <Form.Item
                name="businessPlanIds"
                label={t("Business-Plan-Actual.business-plan")}
                rules={[{ required: true, message: t("Business-Plan-Actual.please_select_business_plan") }]}
              >
                <Select
                  placeholder={t("Business-Plan-Actual.please_select_business_plan")}
                  loading={LoadingListBusinessPlan}
                  showSearch
                  allowClear
                  mode="multiple"
                  options={ListBusinessPlan?.listPayload
                    ?.filter(
                      (item) => item.businessPlanTemplateId === businessPlanTemplateId && item.isBlocked === true
                    )
                    .map((item) => ({
                      label: item.name,
                      value: item.id
                    }))}
                />
              </Form.Item>
            </Col>
          </Row>

          <Col span={24}>
            <Form.Item>
              <Space>
                <Button danger type="primary" htmlType="button" onClick={handleGenerate} icon={<CheckCircleOutlined />}>
                  Xử lý
                </Button>
                <Button type="primary" htmlType="submit" icon={<SaveOutlined />}>
                  Lưu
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
                rowKey={(record) => record.id}
                showSorterTooltip={false}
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

export const NewAndUpdateBusinessPlanActual = WithErrorBoundaryCustom(_NewAndUpdateBusinessPlanActual);
