import { CloseOutlined, SaveOutlined } from "@ant-design/icons";
import { DragEndEvent } from "@dnd-kit/core";
import { arrayMove } from "@dnd-kit/sortable";
import { Icon } from "@iconify/react";
import WithErrorBoundaryCustom from "@units/errorBounDary/WithErrorBoundaryCustom";
import { Button, Checkbox, Col, Divider, Form, Input, Popconfirm, Row, Space, Spin, Tabs } from "antd";
import { useCallback, useEffect, useState } from "react";
import {
  useDeleteAccountingBalanceSheetTemplateByIdMutation,
  useGetAccountingBalanceSheetTemplateByIdQuery,
  useGetListAccountingBalanceSheetTemplateDetailByTypeQuery,
  useUpSertAccountingBalanceSheetTemplateMutation
} from "~/API/services/AccountingBalanceSheet.service";
import { AccountingBalanceSheetTemplateDetail } from "~/models/AccountingBalanceSheet";
import { HandleError, ModalContent } from "~/package/admin/components";
import DndTable from "~/package/admin/components/DndTable/DndTable";
import { uuidv4 } from "~/units/helpers";
import { AddFormula } from "../components/AddFormula";

interface IProps {
  id?: string;
  setVisible: (v: boolean) => void;
}

enum TabType {
  TAI_SAN = "TAI_SAN",
  CHI_TIEU = "CHI_TIEU",
  NGUON_VON = "NGUON_VON"
}

function _NewAndUpdateAccountingBalanceSheetTemplate(props: IProps) {
  const { id, setVisible } = props;
  const [form] = Form.useForm();
  const [isDefault] = useState(false);
  const [accountingBalanceSheetTemplateDetailId, setAccountingBalanceSheetTemplateDetailId] = useState<string>("");
  const [curTypeFormula, setCurTypeFormula] = useState("open");
  const [curInternalFormulaTab, setInternalFormulaTab] = useState(false);
  const [openAddEdit, setOpenAddEdit] = useState(false);
  const [dataAccountingBalanceSheetTemplateDetail, setDataAccountingBalanceSheetTemplateDetail] = useState<
    AccountingBalanceSheetTemplateDetail[]
  >([]);
  const [curTab, setCurTab] = useState<TabType>(TabType.TAI_SAN);

  const { data: AccountingBalanceSheetTemplate, isLoading: LoadingAccountingBalanceSheetTemplate } =
    useGetAccountingBalanceSheetTemplateByIdQuery(
      {
        id: id!
      },
      {
        skip: !id
      }
    );

  const {
    data: AccountingBalanceSheetTemplateDetailByType,
    isLoading: LoadingListAccountingBalanceSheetTemplateDetailByType,
    refetch: refetchAccountingBalanceSheetTemplateDetailByType
  } = useGetListAccountingBalanceSheetTemplateDetailByTypeQuery(
    {
      accountingBalanceSheetId: id!,
      type: curTab
    },
    { skip: !id || !curTab }
  );

  const [upSertAccountingBalanceSheetTemplate, { isLoading: LoadingUpSertAccountingBalanceSheetTemplate }] =
    useUpSertAccountingBalanceSheetTemplateMutation();

  const [deleteAccountingBalanceSheetTemplateById, { isLoading: LoadingDeleteAccountingBalanceSheetTemplateById }] =
    useDeleteAccountingBalanceSheetTemplateByIdMutation();

  const onFinish = async (payload: any) => {
    try {
      const updatePayload = {
        ...payload,
        id: id,
        type: curTab,
        accountingBalanceSheetTemplateDetail: dataAccountingBalanceSheetTemplateDetail
      };
      await upSertAccountingBalanceSheetTemplate(updatePayload);
    } catch (error: any) {
      await HandleError(error);
    } finally {
      refetchAccountingBalanceSheetTemplateDetailByType();
    }
  };

  const handleInputChange = useCallback(
    (value: any, key: keyof AccountingBalanceSheetTemplateDetail, uid?: string | null) => {
      setDataAccountingBalanceSheetTemplateDetail((prevTasks) => {
        const index = prevTasks.findIndex((item) => item.uid === uid);

        if (index === -1) return prevTasks;

        const updatedTasks = [...prevTasks];
        const updatedItem = { ...updatedTasks[index], [key]: value };

        // Nếu user bật/tắt công thức nội bộ -> reset 2 mảng công thức
        if (key === "isInternalFormula") {
          updatedItem.accountingBalanceSheetTemplateDetailOpeningBalanceMappings = [];
          updatedItem.accountingBalanceSheetTemplateDetailClosingBalanceMappings = [];
        }

        updatedTasks[index] = updatedItem;
        return updatedTasks;
      });
    },
    [setDataAccountingBalanceSheetTemplateDetail]
  );

  const renderCell = useCallback(
    (
      accountingBalanceSheetTemplateDetail: AccountingBalanceSheetTemplateDetail,
      columnKey: keyof AccountingBalanceSheetTemplateDetail
    ) => {
      const cellValue = accountingBalanceSheetTemplateDetail[columnKey];
      switch (columnKey) {
        case "indexCode":
          return (
            <Input
              readOnly={isDefault}
              value={cellValue as string}
              onChange={(e) => handleInputChange(e.target.value, columnKey, accountingBalanceSheetTemplateDetail.uid)}
              style={{ fontWeight: accountingBalanceSheetTemplateDetail.isBold ? "bold" : "normal" }}
            />
          );
        case "name":
          return (
            <Input
              readOnly={isDefault}
              value={cellValue as string}
              onChange={(e) => handleInputChange(e.target.value, columnKey, accountingBalanceSheetTemplateDetail.uid)}
              style={{ fontWeight: accountingBalanceSheetTemplateDetail.isBold ? "bold" : "normal" }}
            />
          );
        case "explanationDetailName":
          return (
            <Input
              readOnly={isDefault}
              value={cellValue as string}
              onChange={(e) => handleInputChange(e.target.value, columnKey, accountingBalanceSheetTemplateDetail.uid)}
              style={{ fontWeight: accountingBalanceSheetTemplateDetail.isBold ? "bold" : "normal" }}
            />
          );
        case "maSo":
          return (
            <Input
              readOnly={isDefault}
              value={cellValue as string}
              onChange={(e) => handleInputChange(e.target.value, columnKey, accountingBalanceSheetTemplateDetail.uid)}
              style={{ fontWeight: accountingBalanceSheetTemplateDetail.isBold ? "bold" : "normal" }}
            />
          );
        case "isBold":
          return (
            <div
              style={{
                display: "flex",
                justifyContent: "center",
                alignItems: "center",
                height: "100%"
              }}
            >
              <Checkbox
                disabled={isDefault}
                checked={cellValue as boolean}
                onChange={(e) =>
                  handleInputChange(e.target.checked, columnKey, accountingBalanceSheetTemplateDetail.uid)
                }
              />
            </div>
          );
        case "isInternalFormula":
          return (
            <div
              style={{
                display: "flex",
                justifyContent: "center",
                alignItems: "center",
                height: "100%"
              }}
            >
              <Checkbox
                disabled={isDefault}
                checked={cellValue as boolean}
                onChange={(e) =>
                  handleInputChange(e.target.checked, columnKey, accountingBalanceSheetTemplateDetail.uid)
                }
              />
            </div>
          );
        case "accountingBalanceSheetTemplateDetailOpeningBalanceMappings": {
          const arr = accountingBalanceSheetTemplateDetail.accountingBalanceSheetTemplateDetailOpeningBalanceMappings;
          let description = null;
          if (arr) {
            description = arr
              .map((item, index) => {
                if (accountingBalanceSheetTemplateDetail.isInternalFormula) {
                  const operator = index === 0 && item.operator === "+" ? "" : item.operator;
                  return `${operator} ${item.formulaName}`;
                } else {
                  const operator = index === 0 && item.operator === "+" ? "" : item.operator;
                  return `${operator} ${item.formulaName}(${item.financeAccountNo},${item.contraAccountNo})`;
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
                  setAccountingBalanceSheetTemplateDetailId(accountingBalanceSheetTemplateDetail.uid ?? "");
                  setCurTypeFormula("open");
                  setInternalFormulaTab(!!accountingBalanceSheetTemplateDetail.isInternalFormula);
                }}
              />
            </Input.Group>
          );
        }
        case "accountingBalanceSheetTemplateDetailClosingBalanceMappings": {
          const arr = accountingBalanceSheetTemplateDetail.accountingBalanceSheetTemplateDetailClosingBalanceMappings;
          let description = null;
          if (arr) {
            description = arr
              .map((item, index) => {
                if (accountingBalanceSheetTemplateDetail.isInternalFormula) {
                  const operator = index === 0 && item.operator === "+" ? "" : item.operator;
                  return `${operator} ${item.formulaName}`;
                } else {
                  const operator = index === 0 && item.operator === "+" ? "" : item.operator;
                  return `${operator} ${item.formulaName}(${item.financeAccountNo},${item.contraAccountNo})`;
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
                  setAccountingBalanceSheetTemplateDetailId(accountingBalanceSheetTemplateDetail.uid ?? "");
                  setCurTypeFormula("close");
                  accountingBalanceSheetTemplateDetail.isInternalFormula
                    ? setInternalFormulaTab(true)
                    : setInternalFormulaTab(false);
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
      title: "Hiệu chỉnh",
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
      title: "STT",
      dataIndex: "indexCode",
      key: "indexCode",
      width: 100,
      align: "center",
      render: (_: any, record: any) => renderCell(record, "indexCode")
    },
    {
      title: "Tên cột",
      dataIndex: "name",
      key: "name",
      render: (_: any, record: any) => renderCell(record, "name")
    },
    {
      title: "Mã thuyết minh",
      dataIndex: "explanationDetailName",
      key: "explanationDetailName",
      width: 150,
      render: (_: any, record: any) => renderCell(record, "explanationDetailName")
    },
    {
      title: "Mã số",
      dataIndex: "maSo",
      key: "maSo",
      width: 120,
      render: (_: any, record: any) => renderCell(record, "maSo")
    },
    {
      title: "Bôi đậm",
      dataIndex: "isBold",
      key: "isBold",
      width: 100,
      align: "center",
      render: (_: any, record: any) => renderCell(record, "isBold")
    },
    {
      title: "Nội bộ",
      dataIndex: "isInternalFormula",
      key: "isInternalFormula",
      width: 100,
      align: "center",
      render: (_: any, record: any) => renderCell(record, "isInternalFormula")
    },
    {
      title: "Đầu kỳ",
      dataIndex: "openingBalance",
      key: "openingBalance",
      width: 350,
      render: (_: any, record: AccountingBalanceSheetTemplateDetail) => (
        <>{renderCell(record, "accountingBalanceSheetTemplateDetailOpeningBalanceMappings")}</>
      )
    },
    {
      title: "Cuối kỳ",
      dataIndex: "closingBalances",
      key: "closingBalances",
      width: 350,
      render: (_: any, record: AccountingBalanceSheetTemplateDetail) => (
        <>{renderCell(record, "accountingBalanceSheetTemplateDetailClosingBalanceMappings")}</>
      )
    }
  ];

  // Hàm thêm dòng
  const handleAddRow = (rowKey: string, index: number) => {
    const newData: AccountingBalanceSheetTemplateDetail = {
      id: null,
      uid: uuidv4(),
      accountingBalanceSheetTemplateId: id!,
      type: "",
      index: 0,
      indexCode: "",
      openingBalance: "",
      closingBalances: "",
      name: "",
      maSo: "",
      explanationDetailName: "",
      partOf: "",
      isBold: false,
      isDefault: false,
      isInternalFormula: false,
      created: "",
      modified: "",
      createdById: "",
      modifiedById: null,
      createdBy: "",
      modifiedBy: null,
      createdByFullName: "",
      modifiedByFullName: null,
      accountingBalanceSheetTemplateDetailClosingBalanceMappings: null,
      accountingBalanceSheetTemplateDetailOpeningBalanceMappings: null
    };
    if (index === -1) {
      newData.index = dataAccountingBalanceSheetTemplateDetail.length + 1;
    }
    newData.index = dataAccountingBalanceSheetTemplateDetail.length + 1;
    const newDataSource = [...dataAccountingBalanceSheetTemplateDetail];
    newDataSource.splice(index + 1, 0, newData);
    newDataSource.forEach((item, index) => {
      item.index = index + 1;
    });
    setDataAccountingBalanceSheetTemplateDetail(newDataSource);
  };

  const handleDelete = async (rowKey: string) => {
    try {
      const result = await deleteAccountingBalanceSheetTemplateById({ id: rowKey }).unwrap();
      if (result.success) {
        const newDataSource = dataAccountingBalanceSheetTemplateDetail.filter((item) => item.uid !== rowKey);
        setDataAccountingBalanceSheetTemplateDetail(newDataSource);
      }
    } catch (error: any) {
      await HandleError(error);
    }
  };

  const onDragEnd = ({ active, over }: DragEndEvent) => {
    if (active.id !== over?.id) {
      setDataAccountingBalanceSheetTemplateDetail((prevState) => {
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
    if (id && curTab && AccountingBalanceSheetTemplateDetailByType) {
      const dataWithUid = (AccountingBalanceSheetTemplateDetailByType?.listPayload || []).map((item) => ({
        ...item,
        uid: item.id || uuidv4()
      }));
      setDataAccountingBalanceSheetTemplateDetail(dataWithUid);
    } else {
      form.resetFields();
    }
  }, [id, curTab, form, AccountingBalanceSheetTemplateDetailByType]);

  useEffect(() => {
    if (id && AccountingBalanceSheetTemplate) {
      form.setFieldsValue(AccountingBalanceSheetTemplate.payload);
    } else {
      form.resetFields();
    }
  }, [id, form, AccountingBalanceSheetTemplate]);

  return (
    <Spin
      spinning={
        LoadingListAccountingBalanceSheetTemplateDetailByType ||
        LoadingUpSertAccountingBalanceSheetTemplate ||
        LoadingAccountingBalanceSheetTemplate ||
        LoadingDeleteAccountingBalanceSheetTemplateById
      }
    >
      <Form layout="vertical" form={form} onFinish={onFinish}>
        <ModalContent
          visible={openAddEdit}
          setVisible={setOpenAddEdit}
          title={curTypeFormula === "open" ? "Đầu kỳ" : "Cuối kỳ"}
          width={"1300px"}
        >
          <AddFormula
            visible={openAddEdit}
            onCancel={() => setOpenAddEdit(false)}
            accountingBalanceSheetTemplateDetailId={accountingBalanceSheetTemplateDetailId}
            type={curTypeFormula}
            internalFormula={curInternalFormulaTab}
            isDefault={isDefault}
            accountingBalanceSheetTemplateId={id!}
            refetchAccountingBalanceSheetTemplateDetailByType={refetchAccountingBalanceSheetTemplateDetailByType}
          />
        </ModalContent>
        <div style={{ padding: 24, background: "#fff" }}>
          <h2>THÔNG TIN MẪU BẢNG CÂN ĐỐI</h2>

          {/* Thông tin chung */}
          <Row gutter={16}>
            <Col span={12}>
              <Form.Item
                name="name"
                label="Tên bảng cân đối kế toán"
                rules={[{ required: true, message: "Nhập tên bảng cân đối" }]}
              >
                <Input placeholder="Nhập tên bảng cân đối" />
              </Form.Item>
            </Col>
          </Row>

          <Divider />

          {/* Tabs và bảng */}
          <Row gutter={16}>
            <Col span={24}>
              <Space style={{ marginBottom: 16 }}>
                <Button type="primary" onClick={() => handleAddRow(uuidv4(), -1)}>
                  + Thêm dòng
                </Button>
              </Space>
              <Tabs
                tabPosition="left"
                activeKey={curTab}
                onChange={(key) => {
                  setCurTab(key as TabType);
                }}
                items={[
                  {
                    label: "1. Tài sản",
                    key: TabType.TAI_SAN,
                    children: (
                      <DndTable
                        rowkey="uid"
                        scroll={{ y: "calc(100vh - 485px)", x: "max-content" }}
                        dataSource={dataAccountingBalanceSheetTemplateDetail}
                        columns={columns}
                        addRow={!isDefault ? handleAddRow : undefined}
                        deleteRow={!isDefault ? handleDelete : undefined}
                        onDragEnd={!isDefault ? onDragEnd : undefined}
                        loading={LoadingListAccountingBalanceSheetTemplateDetailByType}
                      />
                    )
                  },
                  {
                    label: "2. Chỉ tiêu",
                    key: TabType.CHI_TIEU,
                    children: (
                      <DndTable
                        rowkey="uid"
                        scroll={{ y: "calc(100vh - 485px)", x: "max-content" }}
                        dataSource={dataAccountingBalanceSheetTemplateDetail}
                        columns={columns}
                        addRow={!isDefault ? handleAddRow : undefined}
                        deleteRow={!isDefault ? handleDelete : undefined}
                        onDragEnd={!isDefault ? onDragEnd : undefined}
                        loading={LoadingListAccountingBalanceSheetTemplateDetailByType}
                      />
                    )
                  },
                  {
                    label: "3. Nguồn vốn",
                    key: TabType.NGUON_VON,
                    children: (
                      <DndTable
                        rowkey="uid"
                        scroll={{ y: "calc(100vh - 485px)", x: "max-content" }}
                        dataSource={dataAccountingBalanceSheetTemplateDetail}
                        columns={columns}
                        addRow={!isDefault ? handleAddRow : undefined}
                        deleteRow={!isDefault ? handleDelete : undefined}
                        onDragEnd={!isDefault ? onDragEnd : undefined}
                        loading={LoadingListAccountingBalanceSheetTemplateDetailByType}
                      />
                    )
                  }
                ]}
              />
            </Col>
          </Row>

          <Row justify="end" style={{ marginTop: 24 }}>
            <Button
              onClick={() => setVisible(false)}
              style={{ marginRight: 8 }}
              icon={<CloseOutlined />}
              loading={LoadingListAccountingBalanceSheetTemplateDetailByType}
            >
              Hủy
            </Button>
            <Button
              type="primary"
              htmlType="submit"
              icon={<SaveOutlined />}
              loading={LoadingListAccountingBalanceSheetTemplateDetailByType}
            >
              Lưu
            </Button>
          </Row>
        </div>
      </Form>
    </Spin>
  );
}

export const NewAndUpdateAccountingBalanceSheetTemplate = WithErrorBoundaryCustom(
  _NewAndUpdateAccountingBalanceSheetTemplate
);
