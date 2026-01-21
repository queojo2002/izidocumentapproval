import { SaveOutlined } from "@ant-design/icons";
import { DragEndEvent } from "@dnd-kit/core";
import { arrayMove } from "@dnd-kit/sortable";
import { Icon } from "@iconify/react";
import WithErrorBoundaryCustom from "@units/errorBounDary/WithErrorBoundaryCustom";
import { Button, Checkbox, Col, Divider, Form, Input, Popconfirm, Row, Space, Spin } from "antd";
import { useCallback, useEffect, useState } from "react";
import { useTranslation } from "react-i18next";
import {
  useDeleteCashFlowTemplateDetailByIdMutation,
  useGetCashFlowTemplateByIdQuery,
  useGetListCashFlowTemplateDetailByCashFlowTemplateIdQuery,
  useUpSertCashFlowTemplateMutation
} from "~/API/services/CashFlow.service";
import { CashFlowTemplateDetail } from "~/models/cashFlow";
import { HandleError, ModalContent } from "~/package/admin/components";
import DndTable from "~/package/admin/components/DndTable/DndTable";
import { uuidv4 } from "~/units/helpers";
import { AddFormulaCashFlowTemplateDetails } from "./AddFormulaCashFlowTemplateDetails";

interface IProps {
  id?: string;
  setVisible: (v: boolean) => void;
  refetchListCashFlowTemplate: () => void;
}

function _NewAndUpdateCashFlowTemplate(props: IProps) {
  const { id, refetchListCashFlowTemplate } = props;
  const { t } = useTranslation();
  const [form] = Form.useForm();
  const [isDefault, setIsDefault] = useState(false);
  const [cashFlowTemplateDetailId, setCashFlowTemplateDetailId] = useState<string>("");
  const [curTypeFormula, setCurTypeFormula] = useState("open");
  const [curInternalFormulaTab, setInternalFormulaTab] = useState(false);
  const [openAddEdit, setOpenAddEdit] = useState(false);
  const [dataCashFlowTemplateDetail, setDataCashFlowTemplateDetail] = useState<CashFlowTemplateDetail[]>([]);

  const { data: CashFlowTemplate, isLoading: LoadingCashFlowTemplate } = useGetCashFlowTemplateByIdQuery(
    {
      id: id!
    },
    {
      skip: !id
    }
  );

  const {
    data: CashFlowTemplateDetails,
    isLoading: LoadingListCashFlowTemplateDetails,
    refetch: refetchCashFlowTemplateDetails
  } = useGetListCashFlowTemplateDetailByCashFlowTemplateIdQuery(
    {
      cashFlowTemplateId: id!
    },
    { skip: !id }
  );

  const [upSertCashFlowTemplate, { isLoading: LoadingUpSertCashFlowTemplate }] = useUpSertCashFlowTemplateMutation();

  const [deleteCashFlowTemplateDetailById, { isLoading: LoadingDeleteCashFlowTemplateDetailById }] =
    useDeleteCashFlowTemplateDetailByIdMutation();

  const onFinish = async (payload: any) => {
    try {
      const updatePayload = {
        ...payload,
        id: id,
        cashFlowTemplateDetails: dataCashFlowTemplateDetail
      };
      await upSertCashFlowTemplate(updatePayload);
    } catch (error: any) {
      await HandleError(error);
    } finally {
      refetchCashFlowTemplateDetails();
      refetchListCashFlowTemplate();
    }
  };

  const handleInputChange = useCallback(
    (value: any, key: keyof CashFlowTemplateDetail, id?: string | null) => {
      setDataCashFlowTemplateDetail((prevTasks) => {
        const index = prevTasks.findIndex((item) => item.uid === id);

        if (index === -1) return prevTasks;

        const updatedTasks = [...prevTasks];
        const updatedItem = { ...updatedTasks[index], [key]: value };

        // Nếu user bật/tắt công thức nội bộ -> reset 2 mảng công thức
        if (key === "isInternalFormula") {
          updatedItem.cashFlowTemplateDetailCurrentYearBalanceMappings = [];
          updatedItem.cashFlowTemplateDetailPreviousYearBalanceMappings = [];
        }

        updatedTasks[index] = updatedItem;
        return updatedTasks;
      });
    },
    [setDataCashFlowTemplateDetail]
  );

  const renderCell = useCallback(
    (cashFlowTemplateDetail: CashFlowTemplateDetail, columnKey: keyof CashFlowTemplateDetail) => {
      const cellValue = cashFlowTemplateDetail[columnKey];
      switch (columnKey) {
        case "indexCode":
          return (
            <Input
              readOnly={isDefault}
              value={cellValue as string}
              onChange={(e) => handleInputChange(e.target.value, columnKey, cashFlowTemplateDetail.uid)}
              style={{ fontWeight: cashFlowTemplateDetail.isBold ? "bold" : "normal" }}
            />
          );
        case "name":
          return (
            <Input
              readOnly={isDefault}
              value={cellValue as string}
              onChange={(e) => handleInputChange(e.target.value, columnKey, cashFlowTemplateDetail.uid)}
              style={{ fontWeight: cashFlowTemplateDetail.isBold ? "bold" : "normal" }}
            />
          );
        case "explanationDetailName":
          return (
            <Input
              readOnly={isDefault}
              value={cellValue as string}
              onChange={(e) => handleInputChange(e.target.value, columnKey, cashFlowTemplateDetail.uid)}
              style={{ fontWeight: cashFlowTemplateDetail.isBold ? "bold" : "normal" }}
            />
          );
        case "maSo":
          return (
            <Input
              readOnly={isDefault}
              value={cellValue as string}
              onChange={(e) => handleInputChange(e.target.value, columnKey, cashFlowTemplateDetail.uid)}
              style={{ fontWeight: cashFlowTemplateDetail.isBold ? "bold" : "normal" }}
            />
          );
        case "isBold":
          return (
            <Checkbox
              disabled={isDefault}
              checked={cellValue as boolean}
              onChange={(e) => handleInputChange(e.target.checked, columnKey, cashFlowTemplateDetail.uid)}
            />
          );
        case "isInternalFormula":
          return (
            <Checkbox
              disabled={isDefault}
              checked={cellValue as boolean}
              onChange={(e) => handleInputChange(e.target.checked, columnKey, cashFlowTemplateDetail.uid)}
            />
          );
        case "cashFlowTemplateDetailCurrentYearBalanceMappings": {
          const arr = cashFlowTemplateDetail.cashFlowTemplateDetailCurrentYearBalanceMappings;
          let description = null;
          if (arr) {
            description = arr
              .map((item, index) => {
                if (cashFlowTemplateDetail.isInternalFormula) {
                  const operator = index === 0 && item.operator === "+" ? "" : item.operator;
                  return `${operator} ${item.formulaName}`;
                } else {
                  const operator = index === 0 && item.operator === "+" ? "" : item.operator;
                  return `${operator} ${item.formulaName}(${item.financeGroupAccountNo},${item.contraGroupAccountNo})`;
                }
              })
              .join(" ");
            description = description.trim();
          }
          return (
            <Input.Group compact style={{ display: "flex" }}>
              <Input
                value={description as string}
                readOnly
                style={{
                  flex: 1,
                  whiteSpace: "nowrap",
                  overflow: "hidden",
                  textOverflow: "ellipsis"
                }}
              />
              <Button
                type="text"
                icon={<Icon icon="solar:pen-bold" />}
                onClick={() => {
                  setOpenAddEdit(true);
                  setCashFlowTemplateDetailId(cashFlowTemplateDetail.id ?? "");
                  setCurTypeFormula("open");
                  setInternalFormulaTab(!!cashFlowTemplateDetail.isInternalFormula);
                }}
              />
            </Input.Group>
          );
        }
        case "cashFlowTemplateDetailPreviousYearBalanceMappings": {
          const arr = cashFlowTemplateDetail.cashFlowTemplateDetailPreviousYearBalanceMappings;
          let description = null;
          if (arr) {
            description = arr
              .map((item, index) => {
                if (cashFlowTemplateDetail.isInternalFormula) {
                  const operator = index === 0 && item.operator === "+" ? "" : item.operator;
                  return `${operator} ${item.formulaName}`;
                } else {
                  const operator = index === 0 && item.operator === "+" ? "" : item.operator;
                  return `${operator} ${item.formulaName}(${item.financeGroupAccountNo},${item.contraGroupAccountNo})`;
                }
              })
              .join(" ");
            description = description.trim();
          }
          return (
            <Input.Group compact style={{ display: "flex" }}>
              <Input
                value={description as string}
                readOnly
                style={{
                  flex: 1,
                  whiteSpace: "nowrap",
                  overflow: "hidden",
                  textOverflow: "ellipsis"
                }}
              />
              <Button
                type="text"
                icon={<Icon icon="solar:pen-bold" />}
                onClick={() => {
                  setOpenAddEdit(true);
                  setCashFlowTemplateDetailId(cashFlowTemplateDetail.id ?? "");
                  setCurTypeFormula("close");
                  setInternalFormulaTab(!!cashFlowTemplateDetail.isInternalFormula);
                }}
              />
            </Input.Group>
          );
        }
        default:
          return cellValue;
      }
    },
    [isDefault]
  );

  const columns: any[] = [
    {
      title: t("Cash-Flow.edit"),
      dataIndex: "uid",
      key: "uid",
      width: 100,
      align: "center",
      render: (_: any, record: any) => {
        return (
          <Popconfirm title="Bạn có chắc chắn muốn xóa dòng này không?" onConfirm={() => handleDelete(record.uid)}>
            <Button type="text" danger icon={<Icon icon="solar:trash-bin-trash-bold" />} size="small" />
          </Popconfirm>
        );
      }
    },
    {
      title: t("Cash-Flow.index"),
      dataIndex: "indexCode",
      key: "indexCode",
      width: 100,
      align: "center",
      render: (_: any, record: any) => renderCell(record, "indexCode")
    },
    {
      title: t("Cash-Flow.name"),
      dataIndex: "name",
      key: "name",
      render: (_: any, record: any) => renderCell(record, "name")
    },
    {
      title: t("Cash-Flow.explanationDetailName"),
      dataIndex: "explanationDetailName",
      key: "explanationDetailName",
      width: 150,
      render: (_: any, record: any) => renderCell(record, "explanationDetailName")
    },
    {
      title: t("Cash-Flow.financialCodeCode"),
      dataIndex: "maSo",
      key: "maSo",
      width: 120,
      render: (_: any, record: any) => renderCell(record, "maSo")
    },
    {
      title: t("Cash-Flow.isBold"),
      dataIndex: "isBold",
      key: "isBold",
      width: 100,
      align: "center",
      render: (_: any, record: any) => renderCell(record, "isBold")
    },
    {
      title: t("Cash-Flow.isInternalFormula"),
      dataIndex: "isInternalFormula",
      key: "isInternalFormula",
      width: 150,
      align: "center",
      render: (_: any, record: any) => renderCell(record, "isInternalFormula")
    },
    {
      title: t("Cash-Flow.this_year"),
      dataIndex: "cashFlowTemplateDetailCurrentYearBalanceMappings",
      key: "cashFlowTemplateDetailCurrentYearBalanceMappings",
      width: 350,
      render: (_: any, record: CashFlowTemplateDetail) => (
        <>{renderCell(record, "cashFlowTemplateDetailCurrentYearBalanceMappings")}</>
      )
    },
    {
      title: t("Cash-Flow.last_year"),
      dataIndex: "cashFlowTemplateDetailPreviousYearBalanceMappings",
      key: "cashFlowTemplateDetailPreviousYearBalanceMappings",
      width: 350,
      render: (_: any, record: CashFlowTemplateDetail) => (
        <>{renderCell(record, "cashFlowTemplateDetailPreviousYearBalanceMappings")}</>
      )
    }
  ];

  // Hàm thêm dòng
  const handleAddRow = (rowKey: string, index: number) => {
    const newData: CashFlowTemplateDetail = {
      id: "00000000-0000-0000-0000-000000000000",
      uid: uuidv4(),
      cashFlowTemplateId: id!,
      index: 0,
      indexCode: "",
      name: "",
      maSo: "",
      partOf: "",
      explanationDetailName: "",
      currentYearBalance: 0,
      previousYearBalance: 0,
      isInternalFormula: false,
      isBold: false,
      created: new Date().toISOString(),
      modified: new Date().toISOString(),
      createdById: null,
      modifiedById: null,
      createdBy: null,
      modifiedBy: null,
      createdByFullName: null,
      modifiedByFullName: null,
      cashFlowTemplateDetailCurrentYearBalanceMappings: null,
      cashFlowTemplateDetailPreviousYearBalanceMappings: null,
      internalFormulaCurrentYearBalances: null,
      internalFormulaPreviousYearBalances: null
    };
    if (index === -1) {
      newData.index = dataCashFlowTemplateDetail.length + 1;
    }
    newData.index = dataCashFlowTemplateDetail.length + 1;
    const newDataSource = [...dataCashFlowTemplateDetail];
    newDataSource.splice(index + 1, 0, newData);
    newDataSource.forEach((item, index) => {
      item.index = index + 1;
    });
    setDataCashFlowTemplateDetail(newDataSource);
  };

  const handleDelete = async (rowKey: string) => {
    try {
      const result = await deleteCashFlowTemplateDetailById({ id: rowKey }).unwrap();
      if (result.success) {
        const newDataSource = dataCashFlowTemplateDetail.filter((item) => item.uid !== rowKey);
        setDataCashFlowTemplateDetail(newDataSource);
      }
    } catch (error: any) {
      await HandleError(error);
    }
  };

  const onDragEnd = ({ active, over }: DragEndEvent) => {
    if (active.id !== over?.id) {
      setDataCashFlowTemplateDetail((prevState) => {
        const activeIndex = prevState.findIndex((record) => record.uid === active?.id);
        const overIndex = prevState.findIndex((record) => record.uid === over?.id);
        const newState = arrayMove(prevState, activeIndex, overIndex);

        return newState.map((item, index) => ({
          ...item,
          index: index + 1
        }));
      });
    }
  };

  useEffect(() => {
    if (id && CashFlowTemplateDetails) {
      const dataWithUid = (CashFlowTemplateDetails?.listPayload || []).map((item) => ({
        ...item,
        uid: item.id || uuidv4()
      }));
      setDataCashFlowTemplateDetail(dataWithUid);
    } else {
      form.resetFields();
    }
  }, [id, form, CashFlowTemplateDetails]);

  useEffect(() => {
    if (id && CashFlowTemplate) {
      form.setFieldsValue(CashFlowTemplate.payload);
      setIsDefault(CashFlowTemplate.payload.isDefault);
    } else {
      form.resetFields();
    }
  }, [id, form, CashFlowTemplate]);

  return (
    <Spin
      spinning={
        LoadingListCashFlowTemplateDetails ||
        LoadingUpSertCashFlowTemplate ||
        LoadingCashFlowTemplate ||
        LoadingDeleteCashFlowTemplateDetailById
      }
    >
      <Form layout="vertical" form={form} onFinish={onFinish}>
        <ModalContent
          visible={openAddEdit}
          setVisible={setOpenAddEdit}
          title={curTypeFormula === "open" ? t("Cash-Flow.this_year") : t("Cash-Flow.last_year")}
          width={"1300px"}
        >
          <AddFormulaCashFlowTemplateDetails
            visible={openAddEdit}
            onCancel={() => setOpenAddEdit(false)}
            cashFlowTemplateDetailId={cashFlowTemplateDetailId}
            type={curTypeFormula}
            internalFormula={curInternalFormulaTab}
            isDefault={isDefault}
            cashFlowTemplateId={id!}
            refetchCashFlowTemplateDetail={refetchCashFlowTemplateDetails}
          />
        </ModalContent>
        <div style={{ padding: 24, background: "#fff" }}>
          <h2>{t("Cash-Flow.cash-flow-template-information")}</h2>

          {/* Thông tin chung */}
          <Row gutter={16}>
            <Col span={12}>
              <Form.Item
                name="name"
                label={t("Cash-Flow.cash-flow-template-name")}
                rules={[{ required: true, message: t("Cash-Flow.cash-flow-template-name") }]}
              >
                <Input placeholder={t("Cash-Flow.cash-flow-template-name")} />
              </Form.Item>
            </Col>
          </Row>

          <Divider />

          {/* Tabs và bảng */}
          <Row gutter={16}>
            <Col span={24}>
              <Space style={{ marginBottom: 16 }}>
                <Button
                  type="primary"
                  htmlType="submit"
                  icon={<SaveOutlined />}
                  loading={LoadingListCashFlowTemplateDetails}
                >
                  Lưu thay đổi
                </Button>

                <Button
                  type="default"
                  style={{ backgroundColor: "#52c41a", color: "white" }}
                  onClick={() => handleAddRow(uuidv4(), -1)}
                >
                  + Thêm dòng
                </Button>
              </Space>
              <DndTable
                rowkey="uid"
                scroll={{ y: "calc(100vh - 485px)", x: "max-content" }}
                dataSource={dataCashFlowTemplateDetail}
                columns={columns}
                addRow={!isDefault ? handleAddRow : undefined}
                deleteRow={!isDefault ? handleDelete : undefined}
                onDragEnd={!isDefault ? onDragEnd : undefined}
                loading={LoadingListCashFlowTemplateDetails}
              />
            </Col>
          </Row>
        </div>
      </Form>
    </Spin>
  );
}

export const NewAndUpdateCashFlowTemplate = WithErrorBoundaryCustom(_NewAndUpdateCashFlowTemplate);
