import { CloseOutlined, SaveOutlined } from "@ant-design/icons";
import { DragEndEvent } from "@dnd-kit/core";
import { arrayMove } from "@dnd-kit/sortable";
import WithErrorBoundaryCustom from "@units/errorBounDary/WithErrorBoundaryCustom";
import { Button, Divider, Form, Input, notification, Row, Select, Spin } from "antd";
import { useEffect, useState } from "react";
import { useTranslation } from "react-i18next";
import {
  useGetBusinessPlanTemplateByIdQuery,
  useGetFormulaByBusinessPlanTemplateDetailIdQuery,
  useUpsertFormulaBusinessPlanTemplateDetailMutation
} from "~/API/services/BusinessPlanTemplate.service";
import { useGetListFormulaQuery } from "~/API/services/Formula.service";
import { BusinessPlanTemplateDetailFormulaMappings } from "~/models/businessPlanDTO";
import { HandleError } from "~/package/admin/components";
import DndTable from "~/package/admin/components/DndTable/DndTable";
import { uuidv4 } from "~/units/helpers";

interface IProps {
  visible: boolean;
  isDefault: boolean;
  onCancel: () => void;
  businessPlanTemplateDetailId: string;
  businessPlanTemplateId: string;
  refetchBusinessPlanTemplateDetail: () => void;
}

function _AddFormulaBusinessPlanTemplateDetails(props: IProps) {
  const {
    isDefault,
    onCancel,
    businessPlanTemplateDetailId,
    businessPlanTemplateId,
    refetchBusinessPlanTemplateDetail
  } = props;

  const [form] = Form.useForm();
  const { t } = useTranslation();
  const [description, setDescription] = useState<string>("");
  const [details, setDetails] = useState<BusinessPlanTemplateDetailFormulaMappings[]>([]);

  const { data: ListFormula, isLoading: LoadingListFormula } = useGetListFormulaQuery({ pageSize: 0, pageNumber: 0 });

  const {
    data: BusinessPlanTemplate,
    isLoading: LoadingBusinessPlanTemplate,
    refetch: refetchBusinessPlanTemplate
  } = useGetBusinessPlanTemplateByIdQuery(
    {
      id: businessPlanTemplateId!
    },
    {
      skip: !businessPlanTemplateId
    }
  );

  const { data: FormulaByBusinessPlanTemplateDetailId, isLoading: LoadingFormulaByBusinessPlanTemplateDetailId } =
    useGetFormulaByBusinessPlanTemplateDetailIdQuery(
      {
        businessPlanTemplateId: businessPlanTemplateId!,
        businessPlanTemplateDetailId: businessPlanTemplateDetailId!
      },
      {
        skip: !businessPlanTemplateId || !businessPlanTemplateDetailId
      }
    );

  const [upSertFormulaBusinessPlanTemplateDetail, { isLoading: LoadingUpSertFormulaBusinessPlanTemplateDetail }] =
    useUpsertFormulaBusinessPlanTemplateDetailMutation();

  const updateDescription = (data: BusinessPlanTemplateDetailFormulaMappings[]) => {
    const formattedDescription = data
      .map((item, index) => {
        const formulaName =
          BusinessPlanTemplate?.payload?.businessPlanTemplateDetails?.find((f: any) => f.id === item.formulaId)?.name ||
          "";
        const operator = index === 0 && item.operator === "+" ? "" : item.operator;
        return `${operator} ${formulaName}`;
      })
      .join(" ");
    setDescription(formattedDescription.trim());
    return;
  };

  const handleDelete = async (rowKey: string) => {
    const currentData = details.filter((item) => item.uid == rowKey);
    if (currentData.length > 0) {
      if (currentData[0].id === "" || currentData[0].id === null) {
        const newDataSource = details.filter((item) => item.uid !== rowKey);
        setDetails(newDataSource);
        return;
      } else {
        setDetails(details.filter((item) => item.uid !== rowKey));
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
    const newData: BusinessPlanTemplateDetailFormulaMappings = {
      index: 0,
      id: null,
      uid: uuidv4(),
      businessPlanTemplateDetailId: businessPlanTemplateDetailId,
      reportFormulaId: null,
      reportType: 1,
      operator: "",
      formulaId: null,
      formulaName: "",
      financeAccountId: null,
      financeAccountNo: "",
      financeAccountName: "",
      contraAccountId: null,
      contraAccountNo: "",
      contraAccountName: "",
      isDefault: false,
      created: null,
      modified: null,
      createdById: null,
      modifiedById: null,
      createdBy: null,
      modifiedBy: null,
      createdByFullName: null,
      modifiedByFullName: null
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
      if (item.operator === "") {
        checked = true;
        notification.error({
          message: t("Accountting-Balance-Sheet.error"),
          description: t("Accountting-Balance-Sheet.operator_required")
        });
        return;
      }
    });
    if (checked) return;
    try {
      details.forEach((item) => {
        item.formulaName =
          BusinessPlanTemplate?.payload?.businessPlanTemplateDetails?.find((f: any) => f.id === item.formulaId)?.name ||
          "";
      });

      const model: any = {
        id: businessPlanTemplateDetailId || null,
        details: details
      };

      if (model.id === null || model.id === "") {
        notification.error({
          message: t("Business-Plan.error"),
          description: "Vui lòng nhấn Lưu ở bên ngoài trước khi thêm công thức"
        });
        return;
      }

      await upSertFormulaBusinessPlanTemplateDetail({
        businessPlanTemplateId,
        businessPlanTemplateDetailId,
        data: model
      }).unwrap();
      await refetchBusinessPlanTemplate();
    } catch (error: any) {
      await HandleError(error);
    } finally {
      refetchBusinessPlanTemplateDetail();
    }
  };

  const headerColumns = [
    {
      title: t("Business-Plan.index"),
      dataIndex: "index",
      key: "index",
      width: 60,
      render: (_: any, record: any, idx: number) => idx + 1
    },
    {
      title: t("Business-Plan.operator"),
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
    {
      title: t("Business-Plan.formula"),
      key: "formulaId",
      dataIndex: "formulaId",
      width: 300,
      render: (_: any, record: any) => (
        <Select
          disabled={isDefault}
          showSearch
          filterOption={(input: any, option: any) =>
            (option?.label as string)?.toLowerCase().includes(input.toLowerCase())
          }
          style={{ width: "100%" }}
          value={record.formulaId}
          onChange={(e) => handleInputChange(e, "formulaId", record)}
          options={BusinessPlanTemplate?.payload?.businessPlanTemplateDetails?.map((item: any) => ({
            label: item.indexCode ? `${item.indexCode}. ${item.name}` : item.name,
            value: item.id
          }))}
        />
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
    if (businessPlanTemplateDetailId && businessPlanTemplateId) {
      if (FormulaByBusinessPlanTemplateDetailId) {
        setDetails(
          FormulaByBusinessPlanTemplateDetailId?.payload?.internalFormulaDTO?.map((x: any) => ({
            ...x,
            uid: x.id
          })) || []
        );
        updateDescription(
          FormulaByBusinessPlanTemplateDetailId?.payload?.internalFormulaDTO?.map((x: any) => ({
            ...x,
            uid: x.id
          })) || []
        );
      }
    }
  }, [businessPlanTemplateDetailId, businessPlanTemplateId, FormulaByBusinessPlanTemplateDetailId]);

  return (
    <Spin
      spinning={
        LoadingListFormula ||
        LoadingUpSertFormulaBusinessPlanTemplateDetail ||
        LoadingBusinessPlanTemplate ||
        LoadingFormulaByBusinessPlanTemplateDetailId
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

export const AddFormulaBusinessPlanTemplateDetails = WithErrorBoundaryCustom(_AddFormulaBusinessPlanTemplateDetails);
