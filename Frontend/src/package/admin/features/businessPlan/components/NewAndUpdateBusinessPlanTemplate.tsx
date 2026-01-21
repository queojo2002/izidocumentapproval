import { SaveOutlined } from "@ant-design/icons";
import { DragEndEvent } from "@dnd-kit/core";
import { arrayMove } from "@dnd-kit/sortable";
import { Icon } from "@iconify/react";
import WithErrorBoundaryCustom from "@units/errorBounDary/WithErrorBoundaryCustom";
import {
  Button,
  Checkbox,
  Col,
  Divider,
  Form,
  Input,
  Popconfirm,
  Row,
  Select,
  Space,
  Spin,
  TableColumnsType
} from "antd";
import { useCallback, useEffect, useMemo, useState } from "react";
import { useTranslation } from "react-i18next";
import {
  useDeleteBusinessPlanTemplateDetailMutation,
  useGetBusinessPlanTemplateByIdQuery,
  useUpSertBusinessPlanTemplateMutation
} from "~/API/services/BusinessPlanTemplate.service";
import { useGetListKHMasterDataQuery } from "~/API/services/KHMasterData.service";
import { useGetListPLMasterDataQuery } from "~/API/services/PLMasterData.service";
import { useGetListUnitOfMeasureQuery } from "~/API/services/UnitOfMeasure.service";
import { useGetListVatRateQuery } from "~/API/services/VatRate.service";
import { BusinessPlanTemplateDetail } from "~/models/businessPlanDTO";
import { KHMasterDataDTO } from "~/models/KHMasterDataDTO";
import { PLMasterDataDTO } from "~/models/PLMasterDataDTO";
import { UnitOfMeasureDTO } from "~/models/UnitOfMeasureDTO";
import { VatRateDTO } from "~/models/VatRateDTO";
import { HandleError, ModalContent } from "~/package/admin/components";
import DndTable from "~/package/admin/components/DndTable/DndTable";
import { uuidv4 } from "~/units/helpers";
import { AddFormulaBusinessPlanTemplateDetails } from "./AddFormulaBusinessPlanTemplateDetails";

interface IProps {
  id?: string;
  setVisible: (v: boolean) => void;
  refetchListBusinessPlanTemplate: () => void;
  isDefault: boolean;
}

function _NewAndUpdateBusinessPlanTemplate(props: IProps) {
  const { id, refetchListBusinessPlanTemplate, isDefault } = props;
  const { t } = useTranslation();
  const [form] = Form.useForm();
  const [businessPlanTemplateDetailId, setBusinessPlanTemplateDetailId] = useState<string>("");
  const [openAddEdit, setOpenAddEdit] = useState(false);
  const [dataBusinessPlanTemplateDetail, setDataBusinessPlanTemplateDetail] = useState<BusinessPlanTemplateDetail[]>(
    []
  );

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
    data: BusinessPlanTemplate,
    isLoading: LoadingBusinessPlanTemplate,
    refetch: refetchBusinessPlanTemplate
  } = useGetBusinessPlanTemplateByIdQuery(
    {
      id: id!
    },
    {
      skip: !id
    }
  );

  const [upSertBusinessPlanTemplate, { isLoading: LoadingUpSertBusinessPlanTemplate }] =
    useUpSertBusinessPlanTemplateMutation();

  const [deleteBusinessPlanTemplateDetailById, { isLoading: LoadingDeleteBusinessPlanTemplateDetailById }] =
    useDeleteBusinessPlanTemplateDetailMutation();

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

  const onFinish = async (payload: any) => {
    try {
      const updatePayload = {
        ...payload,
        id: id,
        businessPlanTemplateDetails: dataBusinessPlanTemplateDetail
      };
      await upSertBusinessPlanTemplate({ businessPlanTemplateId: id!, data: updatePayload });
    } catch (error: any) {
      await HandleError(error);
    } finally {
      refetchListBusinessPlanTemplate();
    }
  };

  const handleInputChange = useCallback(
    (value: any, key: keyof BusinessPlanTemplateDetail, id?: string | null) => {
      setDataBusinessPlanTemplateDetail((prevTasks) => {
        const index = prevTasks.findIndex((item) => item.uid === id);

        if (index === -1) return prevTasks;

        const updatedTasks = [...prevTasks];
        const updatedItem = { ...updatedTasks[index], [key]: value };

        updatedTasks[index] = updatedItem;
        return updatedTasks;
      });
    },
    [dataBusinessPlanTemplateDetail]
  );

  const renderCell = useCallback(
    (businessPlanTemplateDetail: BusinessPlanTemplateDetail, columnKey: keyof BusinessPlanTemplateDetail) => {
      const cellValue = businessPlanTemplateDetail[columnKey];
      switch (columnKey) {
        case "indexCode":
          return (
            <Input
              readOnly={isDefault}
              value={cellValue as string}
              onChange={(e) => handleInputChange(e.target.value, columnKey, businessPlanTemplateDetail.uid)}
              style={{ fontWeight: businessPlanTemplateDetail.isBold ? "bold" : "normal" }}
            />
          );
        case "name": {
          const value = !businessPlanTemplateDetail.isUseKh ? cellValue : businessPlanTemplateDetail.khId;
          if (!businessPlanTemplateDetail.isUseKh) {
            return (
              <Input
                readOnly={isDefault}
                value={value as string}
                onChange={(e) => handleInputChange(e.target.value, "name", businessPlanTemplateDetail.uid)}
                style={{ fontWeight: businessPlanTemplateDetail.isBold ? "bold" : "normal", width: "100%" }}
              />
            );
          } else {
            return (
              <Select
                style={{ width: "100%" }}
                disabled={isDefault}
                showSearch
                filterOption={(input, option) => (option?.label as string)?.toLowerCase().includes(input.toLowerCase())}
                value={value ?? undefined}
                onChange={(value) => handleInputChange(value, "khId", businessPlanTemplateDetail.uid)}
                options={khOptions}
              />
            );
          }
        }
        case "uomId":
          return (
            <Select
              disabled={isDefault}
              showSearch
              value={cellValue as string}
              onChange={(value) => handleInputChange(value, columnKey, businessPlanTemplateDetail.uid)}
              options={uomOptions}
              style={{ fontWeight: businessPlanTemplateDetail.isBold ? "bold" : "normal", width: "100%" }}
            />
          );
        case "vatRateId":
          return (
            <Select
              disabled={isDefault}
              showSearch
              value={cellValue as string}
              onChange={(value) => handleInputChange(value, columnKey, businessPlanTemplateDetail.uid)}
              options={vatOptions}
              style={{ fontWeight: businessPlanTemplateDetail.isBold ? "bold" : "normal", width: "100%" }}
            />
          );
        case "isBold":
          return (
            <Checkbox
              disabled={isDefault}
              checked={cellValue as boolean}
              onChange={(e) => handleInputChange(e.target.checked, columnKey, businessPlanTemplateDetail.uid)}
            />
          );

        case "isUseKh":
          return (
            <Checkbox
              disabled={isDefault}
              checked={cellValue as boolean}
              onChange={(e) => handleInputChange(e.target.checked, columnKey, businessPlanTemplateDetail.uid)}
            />
          );
        case "internalFormulaDTO":
          let description = null;
          if (businessPlanTemplateDetail.internalFormulaDTO.length > 0) {
            description = businessPlanTemplateDetail.internalFormulaDTO
              .map((item, index) => {
                const operator = index === 0 && item.operator === "+" ? "" : item.operator;
                return `${operator} ${item.formulaName}`;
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
                  setBusinessPlanTemplateDetailId(businessPlanTemplateDetail.uid ?? "");
                }}
              />
            </Input.Group>
          );

        default:
          return cellValue;
      }
    },
    [isDefault, khOptions, uomOptions, vatOptions, PLMasterData]
  );

  const columns: TableColumnsType<BusinessPlanTemplateDetail> = [
    {
      title: t("Business-Plan.edit"),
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
      title: t("Business-Plan.index_code"),
      key: "indexCode",
      dataIndex: "indexCode",
      width: 70,
      render: (_, record) => <>{renderCell(record, "indexCode")}</>
    },
    {
      title: t("Business-Plan.isTitle"),
      key: "isUseKh",
      dataIndex: "isUseKh",
      width: 60,
      render: (_, record) => <>{renderCell(record, "isUseKh")}</>
    },
    {
      title: t("Business-Plan.name_column"),
      key: "name",
      dataIndex: "name",
      width: 500,
      render: (_, record) => <>{renderCell(record, "name")}</>
    },
    {
      title: t("Business-Plan.uomId"),
      key: "uomId",
      dataIndex: "uomId",
      width: 100,
      render: (_, record) => <>{renderCell(record, "uomId")}</>
    },
    {
      title: t("Business-Plan.vatRateId"),
      key: "vatRateId",
      dataIndex: "vatRateId",
      width: 100,
      render: (_, record) => <>{renderCell(record, "vatRateId")}</>
    },
    {
      title: t("Business-Plan.isBold"),
      key: "isBold",
      dataIndex: "isBold",
      width: 70,
      render: (_, record) => <>{renderCell(record, "isBold")}</>
    },
    {
      title: t("Business-Plan.formula"),
      key: "internalFormulaDTO",
      dataIndex: "internalFormulaDTO",
      width: 500,
      render: (_, record) => <>{renderCell(record, "internalFormulaDTO")}</>
    }
  ];

  const handleAddRow = (rowKey: string, index: number) => {
    const newData: BusinessPlanTemplateDetail = {
      id: "00000000-0000-0000-0000-000000000000",
      uid: uuidv4(),
      khId: null,
      uomId: null,
      vatRateId: null,
      businessPlanTemplateId: id!,
      isInternalFormula: false,
      index: 0,
      indexCode: "",
      name: "",
      partOf: null,
      isBold: false,
      isTitle: false,
      isUseKh: false,
      isDefault: false,
      internalFormula: [],
      internalFormulaDTO: [],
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
      newData.index = dataBusinessPlanTemplateDetail.length + 1;
    }
    newData.index = dataBusinessPlanTemplateDetail.length + 1;
    const newDataSource = [...dataBusinessPlanTemplateDetail];
    newDataSource.splice(index + 1, 0, newData);
    newDataSource.forEach((item, index) => {
      item.index = index + 1;
    });
    setDataBusinessPlanTemplateDetail(newDataSource);
  };

  const handleDelete = async (rowKey: string) => {
    try {
      const result = await deleteBusinessPlanTemplateDetailById({
        businessPlanTemplateId: id!,
        businessPlanTemplateDetailId: rowKey
      }).unwrap();
      if (result.success) {
        const newDataSource = dataBusinessPlanTemplateDetail.filter((item) => item.uid !== rowKey);
        setDataBusinessPlanTemplateDetail(newDataSource);
      }
    } catch (error: any) {
      await HandleError(error);
    }
  };

  const onDragEnd = ({ active, over }: DragEndEvent) => {
    if (active.id !== over?.id) {
      setDataBusinessPlanTemplateDetail((prevState) => {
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
    if (id && BusinessPlanTemplate) {
      const dataWithUid = (BusinessPlanTemplate?.payload?.businessPlanTemplateDetails || []).map((item) => ({
        ...item,
        uid: item.id || uuidv4()
      }));
      setDataBusinessPlanTemplateDetail(dataWithUid);
    } else {
      form.resetFields();
    }
  }, [id, form, BusinessPlanTemplate]);

  useEffect(() => {
    if (id && BusinessPlanTemplate) {
      form.setFieldsValue(BusinessPlanTemplate.payload);
    } else {
      form.resetFields();
    }
  }, [id, form, BusinessPlanTemplate]);

  return (
    <Spin
      spinning={
        LoadingBusinessPlanTemplate ||
        LoadingKhMasterData ||
        LoadingUOMData ||
        LoadingVATData ||
        LoadingUpSertBusinessPlanTemplate ||
        LoadingDeleteBusinessPlanTemplateDetailById ||
        LoadingPLMasterData
      }
    >
      <Form layout="vertical" form={form} onFinish={onFinish}>
        <ModalContent
          visible={openAddEdit}
          setVisible={setOpenAddEdit}
          title={t("Business-Plan.formula")}
          width={"1300px"}
        >
          <AddFormulaBusinessPlanTemplateDetails
            visible={openAddEdit}
            onCancel={() => setOpenAddEdit(false)}
            businessPlanTemplateDetailId={businessPlanTemplateDetailId}
            isDefault={isDefault}
            businessPlanTemplateId={id!}
            refetchBusinessPlanTemplateDetail={refetchBusinessPlanTemplate}
          />
        </ModalContent>
        <div style={{ padding: 24, background: "#fff" }}>
          <h2>{t("Business-Plan.business-plan-template-information")}</h2>

          {/* Thông tin chung */}
          <Row gutter={16}>
            <Col span={12}>
              <Form.Item
                name="name"
                label={t("Business-Plan.business-plan-template-name")}
                rules={[{ required: true, message: t("Business-Plan.business-plan-template-name") }]}
              >
                <Input placeholder={t("Business-Plan.business-plan-template-name")} />
              </Form.Item>
            </Col>
          </Row>

          <Divider />

          {/* Tabs và bảng */}
          <Row gutter={16}>
            <Col span={24}>
              <Space style={{ marginBottom: 16 }}>
                <Button type="primary" htmlType="submit" icon={<SaveOutlined />} loading={LoadingBusinessPlanTemplate}>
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
                dataSource={dataBusinessPlanTemplateDetail}
                columns={columns}
                addRow={!isDefault ? handleAddRow : undefined}
                deleteRow={!isDefault ? handleDelete : undefined}
                onDragEnd={!isDefault ? onDragEnd : undefined}
                loading={LoadingBusinessPlanTemplate}
              />
            </Col>
          </Row>
        </div>
      </Form>
    </Spin>
  );
}

export const NewAndUpdateBusinessPlanTemplate = WithErrorBoundaryCustom(_NewAndUpdateBusinessPlanTemplate);
