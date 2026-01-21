import { CloseOutlined, DeleteOutlined, SaveOutlined } from "@ant-design/icons";
import { DragEndEvent } from "@dnd-kit/core";
import { arrayMove } from "@dnd-kit/sortable";
import WithErrorBoundaryCustom from "@units/errorBounDary/WithErrorBoundaryCustom";
import { Button, Divider, Form, Input, notification, Row, Select, Spin } from "antd";
import { useEffect, useState } from "react";
import { useTranslation } from "react-i18next";
import {
  useGetFormulaClosingBalanceByAccountingBalanceSheetTemplateDetailIdQuery,
  useGetFormulaOpeningBalanceByAccountingBalanceSheetTemplateDetailIdQuery,
  useGetListAccountingBalanceSheetTemplateDetailsByAccountingBalanceSheetTemplateIdQuery,
  useUpSertFormulaClosingBalanceMutation,
  useUpSertFormulaOpeningBalanceMutation
} from "~/API/services/AccountingBalanceSheet.service";
import { useGetListFinancialAccountQuery } from "~/API/services/FinancialAccountApis.service";
import { useGetListFormulaQuery } from "~/API/services/Formula.service";
import { AccountingBalanceSheetTemplateDetailBalanceMappings } from "~/models/AccountingBalanceSheet";
import { HandleError } from "~/package/admin/components";
import DndTable from "~/package/admin/components/DndTable/DndTable";
import { uuidv4 } from "~/units/helpers";

interface IProps {
  visible: boolean;
  isDefault: boolean;
  onCancel: () => void;
  type: string;
  internalFormula: boolean;
  accountingBalanceSheetTemplateDetailId: string;
  accountingBalanceSheetTemplateId: string;
  refetchAccountingBalanceSheetTemplateDetailByType: () => void;
}

function _AddFormula(props: IProps) {
  const {
    isDefault,
    onCancel,
    type,
    internalFormula,
    accountingBalanceSheetTemplateDetailId,
    accountingBalanceSheetTemplateId,
    refetchAccountingBalanceSheetTemplateDetailByType
  } = props;

  const [form] = Form.useForm();
  const { t } = useTranslation();
  const [description, setDescription] = useState<string>("");
  const [details, setDetails] = useState<AccountingBalanceSheetTemplateDetailBalanceMappings[]>([]);
  const { data: ListFinancialAccount, isLoading: LoadingListFinancialAccount } = useGetListFinancialAccountQuery({
    pageSize: 0,
    pageNumber: 0
  });
  const { data: ListFormula, isLoading: LoadingListFormula } = useGetListFormulaQuery({ pageSize: 0, pageNumber: 0 });

  const { data: ListInternalFormula, isLoading: LoadingListInternalFormula } =
    useGetListAccountingBalanceSheetTemplateDetailsByAccountingBalanceSheetTemplateIdQuery(
      {
        accountingBalanceSheetId: accountingBalanceSheetTemplateId
      },
      { skip: !accountingBalanceSheetTemplateId }
    );

  const { data: closingRes, isLoading: LoadingClosingRes } =
    useGetFormulaClosingBalanceByAccountingBalanceSheetTemplateDetailIdQuery(
      { accountingBalanceSheetTemplateDetailId },
      { skip: type !== "close" }
    );

  const { data: openingRes, isLoading: LoadingOpeningRes } =
    useGetFormulaOpeningBalanceByAccountingBalanceSheetTemplateDetailIdQuery(
      { accountingBalanceSheetTemplateDetailId },
      { skip: type !== "open" }
    );
  const [upSertFormulaClosingBalance, { isLoading: loadingUpSertFormulaClosingBalance }] =
    useUpSertFormulaClosingBalanceMutation();
  const [upSertFormulaOpeningBalance, { isLoading: loadingUpSertFormulaOpeningBalance }] =
    useUpSertFormulaOpeningBalanceMutation();

  const updateDescription = (data: AccountingBalanceSheetTemplateDetailBalanceMappings[]) => {
    const formattedDescription = data
      .map((item, index) => {
        if (internalFormula) {
          const formulaName = ListInternalFormula?.listPayload?.find((f: any) => f.id === item.formulaId)?.name || "";
          const operator = index === 0 && item.operator === "+" ? "" : item.operator;
          return `${operator} ${formulaName}`;
        } else {
          const formulaName = ListFormula?.listPayload?.find((f: any) => f.id === item.formulaId)?.name || "";
          const accountNo =
            ListFinancialAccount?.listPayload?.find((a) => a.id === item.financeAccountId)?.accountNo || "";
          const contraNo =
            ListFinancialAccount?.listPayload?.find((a) => a.id === item.contraAccountId)?.accountNo || "";
          const operator = index === 0 && item.operator === "+" ? "" : item.operator;
          return `${operator} ${formulaName}(${accountNo},${contraNo})`;
        }
      })
      .join(" ");
    setDescription(formattedDescription.trim());
  };

  // const handleEdit = (record: any) => {
  //   const updatedChildren = details.map((item) => (item.uid === record.uid ? { ...item } : item));
  //   setDetails(updatedChildren);
  //   updateDescription(updatedChildren);
  // };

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
      // Special handling when selecting report formula with labelInValue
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
    const newData: AccountingBalanceSheetTemplateDetailBalanceMappings = {
      uid: uuidv4(),
      id: null,
      accountingBalanceSheetTemplateDetailId: accountingBalanceSheetTemplateDetailId,
      reportFormulaId: null,
      reportType: 1,
      operator: "",
      formulaId: null,
      index: 0,
      formulaName: "",
      description: "",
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
      if (!internalFormula && item.financeAccountId === "") {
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
          // Ensure formulaId exists (case new row where handleInputChange not triggered)
          if (!item.formulaId) {
            item.formulaId =
              ListFormula?.listPayload?.find((f: any) => f.id === item.reportFormulaId)?.id || item.reportFormulaId;
          }
          // Then derive human-readable name
          item.formulaName = ListFormula?.listPayload?.find((f: any) => f.id === item.reportFormulaId)?.name || "";
          item.financeAccountNo =
            ListFinancialAccount?.listPayload?.find((a) => a.id === item.financeAccountId)?.accountNo || "";
          item.contraAccountNo =
            ListFinancialAccount?.listPayload?.find((a) => a.id === item.contraAccountId)?.accountNo || "";
        }
      });
      const model = {
        id: accountingBalanceSheetTemplateDetailId || null,
        isInternalFormula: internalFormula,
        details: details
      };

      if (model.id === null || model.id === "") {
        notification.error({
          message: t("Accountting-Balance-Sheet.error"),
          description: "Vui lòng nhấn Lưu ở bên ngoài trước khi thêm công thức"
        });
        return;
      }

      if (type === "close") {
        await upSertFormulaClosingBalance(model);
      } else {
        await upSertFormulaOpeningBalance(model).unwrap();
      }
    } catch (error: any) {
      await HandleError(error);
    } finally {
      refetchAccountingBalanceSheetTemplateDetailByType();
    }
  };

  const headerColumns = [
    {
      title: t("Accountting-Balance-Sheet.index"),
      dataIndex: "index",
      key: "index",
      width: 60,
      render: (_: any, record: any, idx: number) => idx + 1
    },
    {
      title: t("Accountting-Balance-Sheet.operator"),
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
            title: t("Accountting-Balance-Sheet.formula"),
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
                  ?.filter((item: any) => item.id !== record.accountingBalanceSheetTemplateDetailId)
                  .map((item: any) => ({ label: `${item.indexCode}. ${item.name}`, value: item.id }))}
              />
            )
          }
        ]
      : [
          {
            title: t("Accountting-Balance-Sheet.formula"),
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
            title: t("Accountting-Balance-Sheet.financial_account"),
            key: "financeAccountId",
            dataIndex: "financeAccountId",
            width: 200,
            render: (_: any, record: any) => (
              <Select
                disabled={isDefault}
                showSearch
                filterOption={(input, option) =>
                  (option?.children as unknown as string).toLowerCase().includes(input.toLowerCase())
                }
                style={{ width: "100%" }}
                value={record.financeAccountId}
                onChange={(val) => {
                  handleInputChange(val, "financeAccountId", record);
                }}
              >
                {ListFinancialAccount?.listPayload?.map((item) => (
                  <Select.Option key={item.id} value={item.id}>
                    {item.accountNo}
                  </Select.Option>
                ))}
              </Select>
            )
          },
          {
            title: t("Accountting-Balance-Sheet.reciprocal_account"),
            key: "contraAccountId",
            dataIndex: "contraAccountId",
            width: 200,
            render: (_: any, record: any) => (
              <Select
                disabled={isDefault}
                showSearch
                filterOption={(input, option) =>
                  (option?.children as unknown as string).toLowerCase().includes(input.toLowerCase())
                }
                style={{ width: "100%" }}
                value={record.contraAccountId}
                onChange={(val) => {
                  handleInputChange(val, "contraAccountId", record);
                }}
              >
                {ListFinancialAccount?.listPayload?.map((item) => (
                  <Select.Option key={item.id} value={item.id}>
                    {item.accountNo}
                  </Select.Option>
                ))}
              </Select>
            )
          }
        ]),
    {
      title: t("Accountting-Balance-Sheet.delete"),
      key: "delete",
      dataIndex: "delete",
      width: 50,
      render: (_: any, record: any) => (
        <Button danger icon={<DeleteOutlined />} type="link" onClick={() => handleDelete(record.uid)}>
          {t("Accountting-Balance-Sheet.delete")}
        </Button>
      )
    }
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
    if (accountingBalanceSheetTemplateDetailId) {
      if (type === "close" && closingRes) {
        setDetails(
          closingRes.payload?.accountingBalanceSheetTemplateDetailClosingBalanceMappings?.map((x) => ({
            ...x,
            uid: x.id
          })) || []
        );
        updateDescription(closingRes.payload?.accountingBalanceSheetTemplateDetailClosingBalanceMappings || []);
      } else if (type === "open" && openingRes) {
        setDetails(
          openingRes.payload?.accountingBalanceSheetTemplateDetailOpeningBalanceMappings?.map((x) => ({
            ...x,
            uid: x.id
          })) || []
        );
        updateDescription(openingRes.payload?.accountingBalanceSheetTemplateDetailOpeningBalanceMappings || []);
      }
    }
  }, [type, accountingBalanceSheetTemplateDetailId, closingRes, openingRes]);

  return (
    <Spin
      spinning={
        LoadingListFormula ||
        LoadingListInternalFormula ||
        LoadingListFinancialAccount ||
        loadingUpSertFormulaClosingBalance ||
        loadingUpSertFormulaOpeningBalance ||
        LoadingClosingRes ||
        LoadingOpeningRes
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

export const AddFormula = WithErrorBoundaryCustom(_AddFormula);
