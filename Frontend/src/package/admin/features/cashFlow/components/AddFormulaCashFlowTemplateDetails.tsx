import { CloseOutlined, SaveOutlined } from "@ant-design/icons";
import { DragEndEvent } from "@dnd-kit/core";
import { arrayMove } from "@dnd-kit/sortable";
import WithErrorBoundaryCustom from "@units/errorBounDary/WithErrorBoundaryCustom";
import { Button, Divider, Form, Input, notification, Row, Select, Spin } from "antd";
import { useEffect, useState } from "react";
import { useTranslation } from "react-i18next";
import {
  useGetFormulaCurrentYearByCashFlowTemplateDetailIdQuery,
  useGetFormulaPreviousYearByCashFlowTemplateDetailIdQuery,
  useGetListCashFlowTemplateDetailByCashFlowTemplateIdQuery,
  useUpSertFormulaCurrentYearMutation,
  useUpSertFormulaPreviousYearMutation
} from "~/API/services/CashFlow.service";
import { useGetListFormulaQuery } from "~/API/services/Formula.service";
import { CashFlowTemplateDetailBalanceMappings } from "~/models/cashFlow";
import { HandleError } from "~/package/admin/components";
import DndTable from "~/package/admin/components/DndTable/DndTable";
import { uuidv4 } from "~/units/helpers";

interface IProps {
  visible: boolean;
  isDefault: boolean;
  onCancel: () => void;
  type: string;
  internalFormula: boolean;
  cashFlowTemplateDetailId: string;
  cashFlowTemplateId: string;
  refetchCashFlowTemplateDetail: () => void;
}

function _AddFormulaCashFlowTemplateDetails(props: IProps) {
  const {
    isDefault,
    onCancel,
    type,
    internalFormula,
    cashFlowTemplateDetailId,
    cashFlowTemplateId,
    refetchCashFlowTemplateDetail
  } = props;

  const [form] = Form.useForm();
  const { t } = useTranslation();
  const [description, setDescription] = useState<string>("");
  const [details, setDetails] = useState<CashFlowTemplateDetailBalanceMappings[]>([]);

  const { data: ListFormula, isLoading: LoadingListFormula } = useGetListFormulaQuery({ pageSize: 0, pageNumber: 0 });

  const { data: ListInternalFormula, isLoading: LoadingListInternalFormula } =
    useGetListCashFlowTemplateDetailByCashFlowTemplateIdQuery(
      {
        cashFlowTemplateId: cashFlowTemplateId
      },
      { skip: !cashFlowTemplateId }
    );

  const {
    data: previousYearRes,
    isLoading: LoadingPreviousYearRes,
    refetch: refetchPreviousYearRes
  } = useGetFormulaPreviousYearByCashFlowTemplateDetailIdQuery(
    { cashFlowTemplateDetailId: cashFlowTemplateDetailId! },
    { skip: type !== "close" }
  );

  const {
    data: currentYearRes,
    isLoading: LoadingCurrentYearRes,
    refetch: refetchCurrentYearRes
  } = useGetFormulaCurrentYearByCashFlowTemplateDetailIdQuery(
    { cashFlowTemplateDetailId: cashFlowTemplateDetailId! },
    { skip: type !== "open" }
  );

  const [upSertFormulaCurrentYear, { isLoading: LoadingUpSertFormulaCurrentYear }] =
    useUpSertFormulaCurrentYearMutation();

  const [upSertFormulaPreviousYear, { isLoading: LoadingUpSertFormulaPreviousYear }] =
    useUpSertFormulaPreviousYearMutation();

  const updateDescription = (data: CashFlowTemplateDetailBalanceMappings[]) => {
    const formattedDescription = data
      .map((item, index) => {
        if (internalFormula) {
          const formulaName = ListInternalFormula?.listPayload?.find((f: any) => f.id === item.formulaId)?.name || "";
          const operator = index === 0 && item.operator === "+" ? "" : item.operator;
          return `${operator} ${formulaName}`;
        } else {
          const formulaName = ListFormula?.listPayload?.find((f: any) => f.id === item.formulaId)?.name || "";
          const accountNo = item.financeGroupAccountNo;
          const contraNo = item.contraGroupAccountNo;
          const operator = index === 0 && item.operator === "+" ? "" : item.operator;
          return `${operator} ${formulaName}(${accountNo},${contraNo})`;
        }
      })
      .join(" ");
    setDescription(formattedDescription.trim());
  };

  const handleDelete = async (rowKey: string) => {
    const currentData = details.filter((item) => item.uid == rowKey);
    if (currentData.length > 0) {
      if (currentData[0].id === "" || currentData[0].id === null) {
        const newDataSource = details.filter((item) => item.uid !== rowKey);
        setDetails(newDataSource);
        return;
      } else {
        if (type === "close") {
          setDetails(details.filter((item) => item.uid !== rowKey));

          // const res = await deleteFormulaClosingBalanceById(currentData[0].id);
          // if (res.isSuccess) {
          //   const newDataSource = details.filter((item) => item.uid !== rowKey);
          //   setDetails(newDataSource);
          //   return;
          // }
        } else {
          setDetails(details.filter((item) => item.uid !== rowKey));

          // const res = await deleteFormulaOpeningBalanceById(currentData[0].id);
          // if (res.isSuccess) {
          //   const newDataSource = details.filter((item) => item.uid !== rowKey);
          //   setDetails(newDataSource);
          //   return;
          // }
        }
      }
    }
  };

  const handleInputChange = (value: any, key: any, record: any) => {
    const updatedChildren = details.map((item) => {
      if (item.uid !== record.uid) return item;
      if (key === "reportFormulaId" && value) {
        const selectedReport = ListFormula?.listPayload?.find((f: any) => f.id === value.value);
        return {
          ...item,
          reportFormulaId: value.value,
          formulaId: selectedReport && selectedReport.id ? selectedReport.id : value.value,
          formulaName: value.label
        };
      }
      return { ...item, [key]: value };
    });
    setDetails(updatedChildren);
    updateDescription(updatedChildren);
  };

  const handleAdd = (rowKey: string, index: number) => {
    const newData: CashFlowTemplateDetailBalanceMappings = {
      uid: uuidv4(),
      id: null,
      cashFlowTemplateDetailId: cashFlowTemplateDetailId,
      reportFormulaId: null,
      reportType: 1,
      operator: "",
      formulaId: null,
      index: 0,
      formulaName: "",
      description: "",
      financeGroupAccountNo: "",
      contraGroupAccountNo: "",
      financeAccountNo: "",
      financeAccountName: "",
      contraAccountId: null,
      contraAccountNo: "",
      contraAccountName: "",
      isDefault: false,
      created: "",
      modified: "",
      createdById: "",
      modifiedById: null,
      createdBy: "",
      modifiedBy: null,
      createdByFullName: "",
      modifiedByFullName: null,
      reportFormula: null,
      financeAccountId: null
    };
    if (index === -1) {
      newData.index = details.length + 1;
    }
    newData.index = details.length + 1;
    const newDataSource = [...details];
    newDataSource.splice(index + 1, 0, newData);
    setDetails(newDataSource);
  };

  const handleSave = async () => {
    let checked = false;
    details.forEach((item) => {
      if (!internalFormula && (item.financeGroupAccountNo === "" || item.contraGroupAccountNo === "")) {
        checked = true;
        notification.error({
          message: t("Accountting-Balance-Sheet.error"),
          description: t("Accountting-Balance-Sheet.accountNo_required")
        });
        return;
      }

      if (item.operator === "") {
        checked = true;
        notification.error({
          message: t("Accountting-Balance-Sheet.error"),
          description: t("Accountting-Balance-Sheet.operator_required")
        });
        return;
      }

      if (internalFormula && item.formulaId === "") {
        checked = true;
        notification.error({
          message: t("Accountting-Balance-Sheet.error"),
          description: t("Accountting-Balance-Sheet.formula_required")
        });
        return;
      }
      if (!internalFormula && item.reportFormulaId === "") {
        checked = true;
        notification.error({
          message: t("Accountting-Balance-Sheet.error"),
          description: t("Accountting-Balance-Sheet.formula_required")
        });
        return;
      }
      if (!internalFormula && item.contraAccountId === "") {
        checked = true;
        notification.error({
          message: t("Accountting-Balance-Sheet.error"),
          description: t("Accountting-Balance-Sheet.formula_required")
        });
        return;
      }
    });
    if (checked) return;
    try {
      details.forEach((item) => {
        if (internalFormula) {
          item.formulaName = ListInternalFormula?.listPayload?.find((f: any) => f.id === item.formulaId)?.name || "";
          item.contraAccountId = null;
          item.financeAccountId = null;
        } else {
          item.formulaName = ListFormula?.listPayload?.find((f: any) => f.id === item.reportFormulaId)?.name || "";
        }
      });

      const model: any = {
        id: cashFlowTemplateDetailId || null,
        isInternalFormula: internalFormula,
        details: details
      };

      if (model.id === null || model.id === "") {
        notification.error({
          message: t("Cash-Flow.error"),
          description: "Vui lòng nhấn Lưu ở bên ngoài trước khi thêm công thức"
        });
        return;
      }

      if (type === "close") {
        await upSertFormulaPreviousYear(model).unwrap();
        await refetchPreviousYearRes();
      } else {
        await upSertFormulaCurrentYear(model).unwrap();
        await refetchCurrentYearRes();
      }
    } catch (error: any) {
      await HandleError(error);
    } finally {
      refetchCashFlowTemplateDetail();
    }
  };

  const headerColumns = [
    {
      title: t("Cash-Flow.index"),
      dataIndex: "index",
      key: "index",
      width: 60,
      render: (_: any, record: any, idx: number) => idx + 1
    },
    {
      title: t("Cash-Flow.operator"),
      dataIndex: "operator",
      key: "operator",
      width: 80,
      render: (_: any, record: any) => (
        <Select
          disabled={isDefault}
          style={{ width: "100%" }}
          value={record.operator}
          onChange={(val) => {
            const updated = details.map((r) => (r.uid === record.uid ? { ...r, operator: val } : r));
            setDetails(updated);
          }}
          options={[
            { label: "+", value: "+" },
            { label: "-", value: "-" }
          ]}
        />
      )
    },
    ...(internalFormula
      ? [
          {
            title: t("Cash-Flow.formula"),
            key: "formulaId",
            dataIndex: "formulaId",
            width: 300,
            render: (_: any, record: any) => (
              <Select
                disabled={isDefault}
                showSearch
                filterOption={(input, option) =>
                  (option?.label?.toString() ?? "").toLowerCase().includes(input.toLowerCase())
                }
                style={{ width: "100%" }}
                value={record.formulaId}
                onChange={(val) => {
                  handleInputChange(val, "formulaId", record);
                }}
                options={ListInternalFormula?.listPayload
                  ?.filter((item: any) => item.id !== record.cashFlowTemplateDetailId)
                  .map((item: any) => ({ label: `${item.indexCode}. ${item.name}`, value: item.id }))}
              />
            )
          }
        ]
      : [
          {
            title: t("Cash-Flow.formula"),
            key: "reportFormulaId",
            dataIndex: "reportFormulaId",
            width: 150,
            render: (_: any, record: any) => (
              <Select
                labelInValue
                disabled={isDefault || LoadingListFormula}
                showSearch
                loading={LoadingListFormula}
                filterOption={(input, option) =>
                  (option?.children as unknown as string).toLowerCase().includes(input.toLowerCase())
                }
                style={{ width: "100%" }}
                value={
                  record.reportFormulaId
                    ? {
                        value: record.reportFormulaId,
                        label: record.formulaName
                      }
                    : undefined
                }
                onChange={(val) => {
                  handleInputChange(val, "reportFormulaId", record);
                }}
              >
                {ListFormula?.listPayload?.map((item: any) => (
                  <Select.Option key={item.id} value={item.id}>
                    {item.name}
                  </Select.Option>
                ))}
              </Select>
            )
          },
          {
            title: t("Cash-Flow.financial_account"),
            key: "financeGroupAccountNo",
            dataIndex: "financeGroupAccountNo",
            width: 200,
            render: (_: any, record: any) => (
              <Input
                disabled={isDefault}
                value={record.financeGroupAccountNo}
                onChange={(e) => handleInputChange(e.target.value, "financeGroupAccountNo", record)}
              />
            )
          },
          {
            title: t("Cash-Flow.reciprocal_account"),
            key: "contraGroupAccountNo",
            dataIndex: "contraGroupAccountNo",
            width: 200,
            render: (_: any, record: any) => (
              <Input
                disabled={isDefault}
                value={record.contraGroupAccountNo}
                onChange={(e) => handleInputChange(e.target.value, "contraGroupAccountNo", record)}
              />
            )
          }
        ])
  ].filter(Boolean);

  const onDragEnd = ({ active, over }: DragEndEvent) => {
    if (active.id !== over?.id) {
      setDetails((prevState) => {
        const activeIndex = prevState.findIndex((record) => record.uid === active?.id);
        const overIndex = prevState.findIndex((record) => record.uid === over?.id);
        return arrayMove(prevState, activeIndex, overIndex);
      });
      setDetails((prevState) => prevState.map((item, index) => ({ ...item, index: index + 1 })));
    }
  };

  useEffect(() => {
    if (cashFlowTemplateDetailId) {
      if (type === "close" && previousYearRes) {
        setDetails(
          previousYearRes.payload?.cashFlowTemplateDetailPreviousYearBalanceMappings?.map((x) => ({
            ...x,
            uid: x.id
          })) || []
        );
        updateDescription(previousYearRes.payload?.cashFlowTemplateDetailPreviousYearBalanceMappings || []);
      } else if (type === "open" && currentYearRes) {
        setDetails(
          currentYearRes.payload?.cashFlowTemplateDetailCurrentYearBalanceMappings?.map((x) => ({
            ...x,
            uid: x.id
          })) || []
        );
        updateDescription(currentYearRes.payload?.cashFlowTemplateDetailCurrentYearBalanceMappings || []);
      }
    }
  }, [type, cashFlowTemplateDetailId, previousYearRes, currentYearRes]);

  return (
    <Spin
      spinning={
        LoadingListFormula ||
        LoadingListInternalFormula ||
        LoadingListFormula ||
        LoadingListInternalFormula ||
        LoadingUpSertFormulaCurrentYear ||
        LoadingUpSertFormulaPreviousYear ||
        LoadingPreviousYearRes ||
        LoadingCurrentYearRes
      }
    >
      <Form form={form} layout="vertical">
        <div style={{ padding: 24, background: "#fff" }}>
          <Form.Item label="Mô tả">
            <Input.TextArea value={description} rows={4} />
          </Form.Item>

          <h2>Chi tiết công thức</h2>

          <Divider />

          <DndTable
            rowkey="uid"
            dataSource={details}
            columns={headerColumns as any}
            scroll={{ x: "max-content", y: "calc(100vh - 385px)" }}
            onDragEnd={!isDefault == true ? onDragEnd : undefined}
            addRow={!isDefault ? handleAdd : undefined}
            deleteRow={!isDefault ? handleDelete : undefined}
          />

          <Row justify="end" style={{ marginTop: 24 }}>
            <Button onClick={onCancel} style={{ marginRight: 8 }} icon={<CloseOutlined />}>
              Hủy
            </Button>
            <Button type="primary" onClick={handleSave} icon={<SaveOutlined />}>
              Lưu
            </Button>
          </Row>
        </div>
      </Form>
    </Spin>
  );
}

export const AddFormulaCashFlowTemplateDetails = WithErrorBoundaryCustom(_AddFormulaCashFlowTemplateDetails);
