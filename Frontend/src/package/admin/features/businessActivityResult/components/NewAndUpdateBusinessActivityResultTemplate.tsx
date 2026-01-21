import { SaveOutlined } from "@ant-design/icons";
import { DragEndEvent } from "@dnd-kit/core";
import { arrayMove } from "@dnd-kit/sortable";
import { Icon } from "@iconify/react";
import WithErrorBoundaryCustom from "@units/errorBounDary/WithErrorBoundaryCustom";
import { Button, Checkbox, Col, Divider, Form, Input, Popconfirm, Row, Space, Spin } from "antd";
import { useCallback, useEffect, useState } from "react";
import { useTranslation } from "react-i18next";
import {
  useDeleteBusinessActivityResultTemplateDetailByIdMutation,
  useGetBusinessActivityResultTemplateByIdQuery,
  useGetListBusinessActivityResultTemplateDetailByBusinessActivityResultTemplateIdQuery,
  useUpSertBusinessActivityResultTemplateMutation
} from "~/API/services/BusinessActivityResult.service";
import { BusinessActivityResultTemplateDetail } from "~/models/businessActivityResultDTO";
import { CashFlowTemplateDetail } from "~/models/cashFlow";
import { HandleError, ModalContent } from "~/package/admin/components";
import DndTable from "~/package/admin/components/DndTable/DndTable";
import { uuidv4 } from "~/units/helpers";
import { AddFormulaBusinessActivityResultTemplateDetails } from "./AddFormulaBusinessActivityResultTemplateDetails";

interface IProps {
  id?: string;
  setVisible: (v: boolean) => void;
  refetchListBusinessActivityResultTemplate: () => void;
}

function _NewAndUpdateBusinessActivityResultTemplate(props: IProps) {
  const { id, refetchListBusinessActivityResultTemplate } = props;
  const { t } = useTranslation();
  const [form] = Form.useForm();
  const [isDefault, setIsDefault] = useState(false);
  const [businessActivityResultTemplateDetailId, setBusinessActivityResultTemplateDetailId] = useState<string>("");
  const [curTypeFormula, setCurTypeFormula] = useState("open");
  const [curInternalFormulaTab, setInternalFormulaTab] = useState(false);
  const [openAddEdit, setOpenAddEdit] = useState(false);
  const [dataBusinessActivityResultTemplateDetail, setDataBusinessActivityResultTemplateDetail] = useState<
    BusinessActivityResultTemplateDetail[]
  >([]);

  const { data: BusinessActivityResultTemplate, isLoading: LoadingBusinessActivityResultTemplate } =
    useGetBusinessActivityResultTemplateByIdQuery(
      {
        id: id!
      },
      {
        skip: !id
      }
    );

  const {
    data: BusinessActivityResultTemplateDetails,
    isLoading: LoadingListBusinessActivityResultTemplateDetails,
    refetch: refetchBusinessActivityResultTemplateDetails
  } = useGetListBusinessActivityResultTemplateDetailByBusinessActivityResultTemplateIdQuery(
    {
      businessActivityResultTemplateId: id!
    },
    { skip: !id }
  );

  const [upSertBusinessActivityResultTemplate, { isLoading: LoadingUpSertBusinessActivityResultTemplate }] =
    useUpSertBusinessActivityResultTemplateMutation();

  const [
    deleteBusinessActivityResultTemplateDetailById,
    { isLoading: LoadingDeleteBusinessActivityResultTemplateDetailById }
  ] = useDeleteBusinessActivityResultTemplateDetailByIdMutation();

  const onFinish = async (payload: any) => {
    try {
      const updatePayload = {
        ...payload,
        id: id,
        businessActivityResultTemplateDetails: dataBusinessActivityResultTemplateDetail
      };
      await upSertBusinessActivityResultTemplate(updatePayload);
    } catch (error: any) {
      await HandleError(error);
    } finally {
      refetchBusinessActivityResultTemplateDetails();
      refetchListBusinessActivityResultTemplate();
    }
  };

  const handleInputChange = useCallback(
    (value: any, key: keyof CashFlowTemplateDetail, id?: string | null) => {
      setDataBusinessActivityResultTemplateDetail((prevTasks) => {
        const index = prevTasks.findIndex((item) => item.uid === id);

        if (index === -1) return prevTasks;

        const updatedTasks = [...prevTasks];
        const updatedItem = { ...updatedTasks[index], [key]: value };

        // Nếu user bật/tắt công thức nội bộ -> reset 2 mảng công thức
        if (key === "isInternalFormula") {
          updatedItem.businessActivityResultTemplateDetailOpeningBalanceMappings = [];
          updatedItem.businessActivityResultTemplateDetailClosingBalanceMappings = [];
        }

        updatedTasks[index] = updatedItem;
        return updatedTasks;
      });
    },
    [setDataBusinessActivityResultTemplateDetail]
  );

  const renderCell = useCallback(
    (
      businessActivityResultTemplateDetail: BusinessActivityResultTemplateDetail,
      columnKey: keyof BusinessActivityResultTemplateDetail
    ) => {
      const cellValue = businessActivityResultTemplateDetail[columnKey];
      switch (columnKey) {
        case "indexCode":
          return (
            <Input
              readOnly={isDefault}
              value={cellValue as string}
              onChange={(e) => handleInputChange(e.target.value, columnKey, businessActivityResultTemplateDetail.uid)}
              style={{ fontWeight: businessActivityResultTemplateDetail.isBold ? "bold" : "normal" }}
            />
          );
        case "name":
          return (
            <Input
              readOnly={isDefault}
              value={cellValue as string}
              onChange={(e) => handleInputChange(e.target.value, columnKey, businessActivityResultTemplateDetail.uid)}
              style={{ fontWeight: businessActivityResultTemplateDetail.isBold ? "bold" : "normal" }}
            />
          );
        case "explanationDetailName":
          return (
            <Input
              readOnly={isDefault}
              value={cellValue as string}
              onChange={(e) => handleInputChange(e.target.value, columnKey, businessActivityResultTemplateDetail.uid)}
              style={{ fontWeight: businessActivityResultTemplateDetail.isBold ? "bold" : "normal" }}
            />
          );
        case "maSo":
          return (
            <Input
              readOnly={isDefault}
              value={cellValue as string}
              onChange={(e) => handleInputChange(e.target.value, columnKey, businessActivityResultTemplateDetail.uid)}
              style={{ fontWeight: businessActivityResultTemplateDetail.isBold ? "bold" : "normal" }}
            />
          );
        case "isBold":
          return (
            <Checkbox
              disabled={isDefault}
              checked={cellValue as boolean}
              onChange={(e) => handleInputChange(e.target.checked, columnKey, businessActivityResultTemplateDetail.uid)}
            />
          );
        case "isInternalFormula":
          return (
            <Checkbox
              disabled={isDefault}
              checked={cellValue as boolean}
              onChange={(e) => handleInputChange(e.target.checked, columnKey, businessActivityResultTemplateDetail.uid)}
            />
          );
        case "businessActivityResultTemplateDetailOpeningBalanceMappings": {
          const arr = businessActivityResultTemplateDetail.businessActivityResultTemplateDetailOpeningBalanceMappings;
          let description = null;
          if (arr) {
            description = arr
              .map((item, index) => {
                if (businessActivityResultTemplateDetail.isInternalFormula) {
                  const operator = index === 0 && item.operator === "+" ? "" : item.operator;
                  return `${operator} ${item.formulaName}`;
                } else {
                  const operator = index === 0 && item.operator === "+" ? "" : item.operator;

                  if (item.financeGroupAccountNo && item.contraGroupAccountNo) {
                    return `${operator} ${item.formulaName}(${item.financeGroupAccountNo ?? ""},${
                      item.contraGroupAccountNo ?? ""
                    })`;
                  } else if (item.financeGroupAccountNo) {
                    return `${operator} ${item.formulaName}(${item.financeGroupAccountNo ?? ""})`;
                  } else if (item.contraGroupAccountNo) {
                    return `${operator} ${item.formulaName}(${item.contraGroupAccountNo ?? ""})`;
                  } else {
                    return `${operator} ${item.formulaName}`;
                  }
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
                  setBusinessActivityResultTemplateDetailId(businessActivityResultTemplateDetail.id ?? "");
                  setCurTypeFormula("open");
                  setInternalFormulaTab(!!businessActivityResultTemplateDetail.isInternalFormula);
                }}
              />
            </Input.Group>
          );
        }
        case "businessActivityResultTemplateDetailClosingBalanceMappings": {
          const arr = businessActivityResultTemplateDetail.businessActivityResultTemplateDetailClosingBalanceMappings;
          let description = null;
          if (arr) {
            description = arr
              .map((item, index) => {
                if (businessActivityResultTemplateDetail.isInternalFormula) {
                  const operator = index === 0 && item.operator === "+" ? "" : item.operator;
                  return `${operator} ${item.formulaName}`;
                } else {
                  const operator = index === 0 && item.operator === "+" ? "" : item.operator;

                  if (item.financeGroupAccountNo && item.contraGroupAccountNo) {
                    return `${operator} ${item.formulaName}(${item.financeGroupAccountNo ?? ""},${
                      item.contraGroupAccountNo ?? ""
                    })`;
                  } else if (item.financeGroupAccountNo) {
                    return `${operator} ${item.formulaName}(${item.financeGroupAccountNo ?? ""})`;
                  } else if (item.contraGroupAccountNo) {
                    return `${operator} ${item.formulaName}(${item.contraGroupAccountNo ?? ""})`;
                  } else {
                    return `${operator} ${item.formulaName}`;
                  }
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
                  setBusinessActivityResultTemplateDetailId(businessActivityResultTemplateDetail.id ?? "");
                  setCurTypeFormula("close");
                  setInternalFormulaTab(!!businessActivityResultTemplateDetail.isInternalFormula);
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
      title: t("Business-Activity-Result.edit"),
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
      title: t("Business-Activity-Result.index"),
      dataIndex: "indexCode",
      key: "indexCode",
      width: 100,
      align: "center",
      render: (_: any, record: any) => renderCell(record, "indexCode")
    },
    {
      title: t("Business-Activity-Result.name"),
      dataIndex: "name",
      key: "name",
      render: (_: any, record: any) => renderCell(record, "name")
    },
    {
      title: t("Business-Activity-Result.explanationDetailName"),
      dataIndex: "explanationDetailName",
      key: "explanationDetailName",
      width: 150,
      render: (_: any, record: any) => renderCell(record, "explanationDetailName")
    },
    {
      title: t("Business-Activity-Result.financialCodeCode"),
      dataIndex: "maSo",
      key: "maSo",
      width: 120,
      render: (_: any, record: any) => renderCell(record, "maSo")
    },
    {
      title: t("Business-Activity-Result.isBold"),
      dataIndex: "isBold",
      key: "isBold",
      width: 100,
      align: "center",
      render: (_: any, record: any) => renderCell(record, "isBold")
    },
    {
      title: t("Business-Activity-Result.isInternalFormula"),
      dataIndex: "isInternalFormula",
      key: "isInternalFormula",
      width: 150,
      align: "center",
      render: (_: any, record: any) => renderCell(record, "isInternalFormula")
    },
    {
      title: t("Business-Activity-Result.this_year"),
      dataIndex: "cashFlowTemplateDetailCurrentYearBalanceMappings",
      key: "cashFlowTemplateDetailCurrentYearBalanceMappings",
      width: 350,
      render: (_: any, record: BusinessActivityResultTemplateDetail) => (
        <>{renderCell(record, "businessActivityResultTemplateDetailOpeningBalanceMappings")}</>
      )
    },
    {
      title: t("Business-Activity-Result.last_year"),
      dataIndex: "businessActivityResultTemplateDetailPreviousYearBalanceMappings",
      key: "businessActivityResultTemplateDetailPreviousYearBalanceMappings",
      width: 350,
      render: (_: any, record: BusinessActivityResultTemplateDetail) => (
        <>{renderCell(record, "businessActivityResultTemplateDetailClosingBalanceMappings")}</>
      )
    }
  ];

  // Hàm thêm dòng
  const handleAddRow = (rowKey: string, index: number) => {
    const newData: BusinessActivityResultTemplateDetail = {
      id: "00000000-0000-0000-0000-000000000000",
      uid: uuidv4(),
      businessActivityResultTemplateId: id!,
      index: 0,
      indexCode: "",
      name: "",
      maSo: "",
      partOf: "",
      explanationDetailName: "",
      openingBalance: 0,
      closingBalances: 0,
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
      businessActivityResultTemplateDetailOpeningBalanceMappings: null,
      businessActivityResultTemplateDetailClosingBalanceMappings: null,
      internalFormulaOpeningBalances: null,
      internalFormulaClosingBalances: null
    };
    if (index === -1) {
      newData.index = dataBusinessActivityResultTemplateDetail.length + 1;
    }
    newData.index = dataBusinessActivityResultTemplateDetail.length + 1;
    const newDataSource = [...dataBusinessActivityResultTemplateDetail];
    newDataSource.splice(index + 1, 0, newData);
    newDataSource.forEach((item, index) => {
      item.index = index + 1;
    });
    setDataBusinessActivityResultTemplateDetail(newDataSource);
  };

  const handleDelete = async (rowKey: string) => {
    try {
      const result = await deleteBusinessActivityResultTemplateDetailById({ id: rowKey }).unwrap();
      if (result.success) {
        const newDataSource = dataBusinessActivityResultTemplateDetail.filter((item) => item.uid !== rowKey);
        setDataBusinessActivityResultTemplateDetail(newDataSource);
      }
    } catch (error: any) {
      await HandleError(error);
    }
  };

  const onDragEnd = ({ active, over }: DragEndEvent) => {
    if (active.id !== over?.id) {
      setDataBusinessActivityResultTemplateDetail((prevState) => {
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
    if (id && BusinessActivityResultTemplateDetails) {
      const dataWithUid = (BusinessActivityResultTemplateDetails?.listPayload || []).map((item) => ({
        ...item,
        uid: item.id || uuidv4()
      }));
      setDataBusinessActivityResultTemplateDetail(dataWithUid);
    } else {
      form.resetFields();
    }
  }, [id, form, BusinessActivityResultTemplateDetails]);

  useEffect(() => {
    if (id && BusinessActivityResultTemplate) {
      form.setFieldsValue(BusinessActivityResultTemplate.payload);
      setIsDefault(BusinessActivityResultTemplate.payload.isDefault);
    } else {
      form.resetFields();
    }
  }, [id, form, BusinessActivityResultTemplate]);

  return (
    <Spin
      spinning={
        LoadingListBusinessActivityResultTemplateDetails ||
        LoadingUpSertBusinessActivityResultTemplate ||
        LoadingBusinessActivityResultTemplate ||
        LoadingDeleteBusinessActivityResultTemplateDetailById
      }
    >
      <Form layout="vertical" form={form} onFinish={onFinish}>
        <ModalContent
          visible={openAddEdit}
          setVisible={setOpenAddEdit}
          title={
            curTypeFormula === "open"
              ? t("Business-Activity-Result.this_year")
              : t("Business-Activity-Result.last_year")
          }
          width={"1300px"}
        >
          <AddFormulaBusinessActivityResultTemplateDetails
            visible={openAddEdit}
            onCancel={() => setOpenAddEdit(false)}
            businessActivityResultTemplateDetailId={businessActivityResultTemplateDetailId}
            type={curTypeFormula}
            internalFormula={curInternalFormulaTab}
            isDefault={isDefault}
            businessActivityResultTemplateId={id!}
            refetchBusinessActivityResultTemplateDetail={refetchBusinessActivityResultTemplateDetails}
          />
        </ModalContent>
        <div style={{ padding: 24, background: "#fff" }}>
          <h2>{t("Business-Activity-Result.business-activity-result-template-information")}</h2>

          {/* Thông tin chung */}
          <Row gutter={16}>
            <Col span={12}>
              <Form.Item
                name="name"
                label={t("Business-Activity-Result.business-activity-result-template-name")}
                rules={[
                  { required: true, message: t("Business-Activity-Result.business-activity-result-template-name") }
                ]}
              >
                <Input placeholder={t("Business-Activity-Result.business-activity-result-template-name")} />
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
                  loading={LoadingListBusinessActivityResultTemplateDetails}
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
                dataSource={dataBusinessActivityResultTemplateDetail}
                columns={columns}
                addRow={!isDefault ? handleAddRow : undefined}
                deleteRow={!isDefault ? handleDelete : undefined}
                onDragEnd={!isDefault ? onDragEnd : undefined}
                loading={LoadingListBusinessActivityResultTemplateDetails}
              />
            </Col>
          </Row>
        </div>
      </Form>
    </Spin>
  );
}

export const NewAndUpdateBusinessActivityResultTemplate = WithErrorBoundaryCustom(
  _NewAndUpdateBusinessActivityResultTemplate
);
