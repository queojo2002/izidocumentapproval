import { CheckCircleOutlined, PlusOutlined } from "@ant-design/icons";
import {
  useGetGeneralJournalsDraftByIdQuery,
  useInsertAndUpdateGeneralJournalsDraftMutation
} from "@API/services/GeneralJournalsDraftApis.service";
import { Icon } from "@iconify/react";
import WithErrorBoundaryCustom from "@units/errorBounDary/WithErrorBoundaryCustom";
import {
  Button,
  Col,
  DatePicker,
  Form,
  Input,
  InputNumber,
  notification,
  Popconfirm,
  Row,
  Select,
  Space,
  Spin,
  TableColumnsType
} from "antd";
import TextArea from "antd/es/input/TextArea";
import dayjs from "dayjs";
import { useEffect, useState } from "react";
import { useTranslation } from "react-i18next";
import { useGetListFinancialAccountLeafQuery } from "~/API/services/FinancialAccountApis.service";
import { useGetListGeneralJournalTypeQuery } from "~/API/services/GeneralJournalType.service";
import { useGetListKHMasterDataQuery } from "~/API/services/KHMasterData.service";
import { useGetListObjectMasterQuery } from "~/API/services/ObjectMaster.service";
import { useGetListPLMasterDataQuery } from "~/API/services/PLMasterData.service";
import { useGetListVatRateQuery } from "~/API/services/VatRate.service";
import { GeneralJournalDraftDetailRequest, GeneralJournalDraftRequest } from "~/models/GeneralJournalsDraftDTO";
import { KHMasterDataDTO } from "~/models/KHMasterDataDTO";
import { VatRateDTO } from "~/models/VatRateDTO";
import { HandleError, ModalContent } from "~/package/admin/components";
import DndTable from "~/package/admin/components/DndTable/DndTable";
import CONSTANTS from "~/units/constants";
import { formatCurrencyVND, uuidv4 } from "~/units/helpers";
import { NewAndUpdateGeneralJournalType } from "../../generalJournalType";
import { NewAndUpdateObjectMaster } from "../../objectMaster";
interface IProps {
  id?: string;
  setVisible: (v: boolean) => void;
  status: number;
}
function _GeneralJournalsDraftDetail(props: IProps) {
  const { t } = useTranslation();
  const { id, setVisible, status } = props;
  const [form] = Form.useForm();
  const [openAddGJType, setOpenAddGJType] = useState(false);
  const [openAddObjectMaster, setOpenAddObjectMaster] = useState(false);

  const [insertAndUpdateGeneralJournals, { isLoading: LoadingInsertAndUpdateGeneralJournals }] =
    useInsertAndUpdateGeneralJournalsDraftMutation();
  const {
    data: GeneralJournal,
    isLoading: LoadingGeneralJournal,
    refetch: refetchGeneralJournal
  } = useGetGeneralJournalsDraftByIdQuery({ id: id ?? "" }, { skip: !id });

  const { data: ListVAT, isLoading: LoadingListVAT } = useGetListVatRateQuery({
    pageSize: 0,
    pageNumber: 0
  });

  const { data: ListKHDataMaster, isLoading: LoadingListKHDataMaster } = useGetListKHMasterDataQuery({
    pageSize: 0,
    pageNumber: 0
  });

  const { data: ListPLMasterData, isLoading: LoadingListPLMasterData } = useGetListPLMasterDataQuery({
    pageSize: 0,
    pageNumber: 0
  });

  const { data: ListAccountFinanceLeaf, isLoading: LoadingListAccountFinanceLeaf } =
    useGetListFinancialAccountLeafQuery({
      pageSize: 0,
      pageNumber: 0
    });

  const { data: ListGeneralJournalType, isLoading: LoadingListGeneralJournalType } = useGetListGeneralJournalTypeQuery({
    pageSize: 0,
    pageNumber: 0
  });

  const { data: ListObjectMaster, isLoading: LoadingListObjectMaster } = useGetListObjectMasterQuery({
    pageSize: 0,
    pageNumber: 0
  });

  const [generalJournal, setGeneralJournal] = useState<GeneralJournalDraftRequest>({
    id: null,
    khId: "",
    year: "",
    dateOfPeriod: "",
    documentNo: "",
    documentDate: "",
    description: "",
    totalAmount: 0,
    vatpercent: 0,
    generalJournalDraftrDetails: [],
    isEdit: false
  });

  const [generalDetails, setGeneralDetails] = useState<GeneralJournalDraftDetailRequest[]>([]);

  const onFinish = async (values: any) => {
    try {
      const payload: Partial<GeneralJournalDraftRequest> = {
        ...values,
        generalJournalDraftrDetails: generalDetails,
        id: id ?? null
      };

      let hasValidationError = false;
      if (payload?.generalJournalDraftrDetails && payload?.generalJournalDraftrDetails?.length > 0) {
        payload.generalJournalDraftrDetails.forEach((item: any) => {
          if (item.debitAccountId == null || item.debitAccountId == "") {
            hasValidationError = true;
            notification.warning({
              message: t("GeneralJournal.warning"),
              description: t("GeneralJournal.account_is_not_null") + item.no
            });
            return;
          } else if (item.dateOfPeriod == null || item.dateOfPeriod == "") {
            hasValidationError = true;
            notification.warning({
              message: t("GeneralJournal.warning"),
              description: t("GeneralJournal.dateOfPeriod_is_not_null") + item.no
            });
            return;
          } else if (item.documentDate == null || item.documentDate == "") {
            hasValidationError = true;
            notification.warning({
              message: t("GeneralJournal.warning"),
              description: t("GeneralJournal.documentDate_is_not_null") + item.no
            });
            return;
          }
        });
      }

      if (hasValidationError) {
        return;
      }

      const res = await insertAndUpdateGeneralJournals(payload).unwrap();
      if (res.success) {
        if (!id) {
          form.resetFields();
          setGeneralDetails([]);
        } else {
          refetchGeneralJournal();
        }
        setVisible(false);
      }
    } catch (error: any) {
      await HandleError(error);
    }
  };

  const handleAddRow = () => {
    const check = generalDetails.filter((item) => item.isEdit == true).length > 0;
    if (check) {
      notification.warning({
        message: t("GeneralJournal.warning"),
        description: t("GeneralJournal.save_editing_record")
      });
      return;
    }
    const newData: GeneralJournalDraftDetailRequest = {
      no: generalDetails ? generalDetails.length + 1 : 1,
      uid: uuidv4(),
      id: null,
      generalJournalId: generalJournal?.id ?? "00000000-0000-0000-0000-000000000000",
      dateOfPeriod: form.getFieldValue("dateOfPeriod"),
      documentNo: form.getFieldValue("documentNo"),
      documentDate: form.getFieldValue("documentDate"),
      description: form.getFieldValue("description"),
      isEdit: true,
      debitAccountId: "",
      creditAccountId: "",
      interfaceType: form.getFieldValue("interfaceType"),
      amount: 0
    };
    setGeneralDetails([...generalDetails, newData]);
  };

  const handleDeleteRow = async (rowKey: string, index: number) => {
    const currentData = generalDetails.filter((item) => item.uid == rowKey);
    if (currentData.length > 0) {
      if (
        currentData[0].id === "" ||
        currentData[0].id === null ||
        currentData[0].id === "00000000-0000-0000-0000-000000000000"
      ) {
        const newDataSource = generalDetails.filter((item) => item.uid !== rowKey);
        setGeneralDetails(newDataSource.map((item, index) => ({ ...item, no: index + 1 })));
        return;
      } else {
        const newDataSource = generalDetails.filter((item) => item.uid !== rowKey);
        setGeneralDetails(newDataSource.map((item, index) => ({ ...item, no: index + 1 })));
      }
    }
  };

  const handleSaveChild = async (record: any) => {
    if (
      generalJournal.id == null ||
      generalJournal.id == "" ||
      generalJournal.id == "00000000-0000-0000-0000-000000000000"
    ) {
      const updatedChildren = generalDetails.map((item) =>
        item.id === record.id && item.uid === record.uid ? { ...item, isEdit: false } : item
      );
      setGeneralDetails(updatedChildren);
      form.setFieldsValue({
        totalAmount: updatedChildren.map((item) => item.amount).reduce((a, b) => a + b, 0)
      });
    } else {
      const updatedChildren = generalDetails.map((item) =>
        item.id === record.id && item.uid === record.uid ? { ...item, isEdit: false } : item
      );
      setGeneralDetails(updatedChildren);
      form.setFieldsValue({
        totalAmount: updatedChildren.map((item) => item.amount).reduce((a, b) => a + b, 0)
      });
    }
  };

  const handleEditRow = (record: any) => {
    const check = generalDetails?.filter((item) => item.isEdit == true)?.length > 0;
    if (check) {
      notification.warning({
        message: t("GeneralJournal.warning"),
        description: t("GeneralJournal.save_editing_record")
      });
      return;
    }
    const updatedChildren = generalDetails.map((item: any) =>
      item.key === record.key && item.uid === record.uid ? { ...item, isEdit: true } : item
    );
    setGeneralDetails(updatedChildren);
  };

  const handleInputChange = (value: any, key: any, record: any) => {
    const updatedChildren = generalDetails.map((item) => (item.uid === record.uid ? { ...item, [key]: value } : item));
    setGeneralDetails(updatedChildren);
    if (key == "amount") {
      const total = updatedChildren.reduce((acc, item) => acc + (Number(item.amount) || 0), 0);
      form.setFieldsValue({ totalAmount: total });
    }
  };

  const handleAddVAT = () => {
    const vat = form.getFieldValue("vatPercent");
    const total = form.getFieldValue("totalAmount");
    const documentNo = form.getFieldValue("documentNo");

    if (!documentNo) {
      notification.warning({
        message: t("GeneralJournal.warning"),
        description: t("GeneralJournal.documentNo")
      });
      return;
    }

    if (vat == null) {
      const newData: any = {
        no: generalDetails ? generalDetails.length + 1 : 1,
        id: null,
        uid: uuidv4(),
        generalJournalId: generalJournal?.id ?? "00000000-0000-0000-0000-000000000000",
        dateOfPeriod: form.getFieldValue("dateOfPeriod"),
        documentNo: form.getFieldValue("documentNo"),
        documentDate: form.getFieldValue("documentDate"),
        description: form.getFieldValue("description"),
        amount: generalJournal.totalAmount,
        interfaceType: form.getFieldValue("interfaceType"),
        isEdit: true
      };

      setGeneralDetails([...generalDetails, newData]);
    } else {
      if (total <= 0 || total == null) {
        notification.warning({
          message: t("GeneralJournal.warning"),
          description: t("GeneralJournal.totalAmount")
        });
        return;
      }
      const amount = (total * vat) / 100;
      const vatAmount = total - amount;

      const newData: any = {
        no: generalDetails ? generalDetails.length + 1 : 1,
        id: null,
        uid: uuidv4(),
        generalJournalId: generalJournal?.id ?? "00000000-0000-0000-0000-000000000000",
        dateOfPeriod: form.getFieldValue("dateOfPeriod"),
        documentNo: form.getFieldValue("documentNo"),
        documentDate: form.getFieldValue("documentDate"),
        description: form.getFieldValue("description"),
        amount: vatAmount,
        interfaceType: form.getFieldValue("interfaceType"),
        isEdit: false
      };

      const newVatData: any = {
        no: generalDetails ? generalDetails?.length + 2 : 2, // Increment for the second entry
        id: null,
        uid: uuidv4(),
        generalJournalId: generalJournal?.id ?? "00000000-0000-0000-0000-000000000000",
        dateOfPeriod: form.getFieldValue("dateOfPeriod"),
        documentNo: form.getFieldValue("documentNo") + " - VAT",
        documentDate: form.getFieldValue("documentDate"),
        description: form.getFieldValue("description"),
        amount: amount,
        interfaceType: form.getFieldValue("interfaceType"),
        isEdit: false
      };

      setGeneralDetails([...generalDetails, newData, newVatData]); // Combine both data entries
    }
  };

  const headerColumns: TableColumnsType<any> = [
    {
      title: t("GeneralJournal.no"),
      key: "no",
      dataIndex: "no",
      width: 80,
      fixed: "left"
    },
    {
      title: t("GeneralJournal.documentNo"),
      key: "documentNo",
      width: 150,
      dataIndex: "documentNo",
      render: (_, record) =>
        record.isEdit ? (
          <Input value={record.documentNo} onChange={(e) => handleInputChange(e.target.value, "documentNo", record)} />
        ) : (
          record.documentNo
        ),
      fixed: "left"
    },
    {
      title: t("GeneralJournal.documentDate"),
      key: "documentDate",
      dataIndex: "documentDate",
      width: 150,
      render: (_, record) =>
        record.isEdit ? (
          <DatePicker
            value={record.documentDate}
            style={{ width: "100%" }}
            format={CONSTANTS.DATE_FORMAT}
            onChange={(e) => handleInputChange(e, "documentDate", record)}
          />
        ) : (
          dayjs(record.documentDate).format(CONSTANTS.DATE_FORMAT)
        )
    },
    {
      title: t("GeneralJournal.dateOfPeriod"),
      key: "dateOfPeriod",
      dataIndex: "dateOfPeriod",
      width: 150,
      render: (_, record) =>
        record.isEdit ? (
          <DatePicker
            value={record.dateOfPeriod}
            style={{ width: "100%" }}
            format={CONSTANTS.DATE_FORMAT}
            onChange={(e) => handleInputChange(e, "dateOfPeriod", record)}
          />
        ) : (
          dayjs(record.dateOfPeriod).format(CONSTANTS.DATE_FORMAT)
        )
    },
    {
      title: "Loại giao dịch",
      key: "interfaceType",
      dataIndex: "interfaceType",
      width: 150,
      render: (_, record) =>
        record.isEdit ? (
          <Select
            value={record.interfaceType}
            onChange={(value) => handleInputChange(value, "interfaceType", record)}
            style={{ width: 120 }}
            options={[
              { value: "1", label: "Thu" },
              { value: "2", label: "Chi" }
            ]}
          />
        ) : record.interfaceType === "1" ? (
          "Thu"
        ) : record.interfaceType === "2" ? (
          "Chi"
        ) : (
          ""
        )
    },
    {
      title: t("GeneralJournal.amount"),
      key: "amount",
      dataIndex: "amount",
      width: 200,
      render: (_, record) =>
        record.isEdit ? (
          <InputNumber
            value={record.amount}
            onChange={(e) => handleInputChange(e, "amount", record)}
            formatter={(value) => `${value}`.replace(/\B(?=(\d{3})+(?!\d))/g, ",")}
            addonAfter="VND"
          />
        ) : (
          formatCurrencyVND(record.amount)
        )
    },
    {
      title: t("GeneralJournal.debitAccount"),
      key: "debitAccountId",
      dataIndex: "debitAccountId",
      width: 100,
      render: (_, record) =>
        record.isEdit ? (
          <Select
            showSearch
            filterOption={(input, option) =>
              (option?.children as unknown as string).toLowerCase().indexOf(input.toLowerCase()) >= 0
            }
            id="debitAccountId"
            style={{ width: 100 }}
            value={record.debitAccountId}
            onChange={(e) => handleInputChange(e, "debitAccountId", record)}
          >
            {ListAccountFinanceLeaf?.listPayload?.map((item) => (
              <Select.Option key={item.id} value={item.id}>
                {item.accountNo}
              </Select.Option>
            ))}
          </Select>
        ) : record?.debitAccount ? (
          record.debitAccount.accountNo
        ) : (
          ListAccountFinanceLeaf?.listPayload?.filter((item: any) => item.id == record.debitAccountId)[0]?.accountNo ||
          ""
        )
    },
    {
      title: t("GeneralJournal.creditAccount"),
      key: "creditAccountId",
      dataIndex: "creditAccountId",
      width: 150,
      render: (_, record) =>
        record.isEdit ? (
          <Select
            showSearch
            filterOption={(input, option) =>
              (option?.children as unknown as string).toLowerCase().indexOf(input.toLowerCase()) >= 0
            }
            id="creditAccountId"
            style={{ width: 100 }}
            value={record.creditAccountId}
            onChange={(e) => handleInputChange(e, "creditAccountId", record)}
          >
            {ListAccountFinanceLeaf?.listPayload?.map((item) => (
              <Select.Option key={item.id} value={item.id}>
                {item.accountNo}
              </Select.Option>
            ))}
          </Select>
        ) : record?.creditAccount ? (
          record.creditAccount.accountNo
        ) : (
          ListAccountFinanceLeaf?.listPayload?.filter((item: any) => item.id == record.creditAccountId)[0]?.accountNo ||
          ""
        )
    },
    {
      title: t("GeneralJournal.general-journal-type"),
      key: "typeId",
      dataIndex: "typeId",
      width: 200,
      render: (_, record) =>
        record.isEdit ? (
          <Space>
            <Select
              showSearch
              filterOption={(input, option) =>
                (option?.children as unknown as string).toLowerCase().indexOf(input.toLowerCase()) >= 0
              }
              id="typeId"
              style={{ width: 160 }}
              value={record.typeId}
              onChange={(e) => handleInputChange(e, "typeId", record)}
            >
              {ListGeneralJournalType?.listPayload?.map((item: any) => (
                <Select.Option key={item.id} value={item.id}>
                  {item.name}
                </Select.Option>
              ))}
            </Select>
            <div style={{ cursor: "pointer", paddingTop: 5 }}>
              <Icon
                onClick={() => {
                  setOpenAddGJType(true);
                }}
                width={20}
                icon="solar:add-circle-line-duotone"
              />
            </div>
          </Space>
        ) : (
          ListGeneralJournalType?.listPayload?.filter((item: any) => item.id == record.typeId)[0]?.name || ""
        )
    },
    {
      title: t("GeneralJournal.object-master"),
      key: "objectMasterId",
      dataIndex: "objectMasterId",
      width: 200,
      render: (_, record) =>
        record.isEdit ? (
          <Space>
            <Select
              showSearch
              filterOption={(input, option) =>
                (option?.children as unknown as string).toLowerCase().indexOf(input.toLowerCase()) >= 0
              }
              id="objectMasterId"
              style={{ width: 160 }}
              value={record.objectMasterId}
              onChange={(e) => handleInputChange(e, "objectMasterId", record)}
            >
              {ListObjectMaster?.listPayload?.map((item: any) => (
                <Select.Option key={item.id} value={item.id}>
                  {item.name}
                </Select.Option>
              ))}
            </Select>
            <div style={{ cursor: "pointer", paddingTop: 5 }}>
              <Icon
                onClick={() => {
                  setOpenAddObjectMaster(true);
                }}
                width={20}
                icon="solar:add-circle-line-duotone"
              />
            </div>
          </Space>
        ) : (
          ListObjectMaster?.listPayload?.filter((item: any) => item.id == record.objectMasterId)[0]?.name || ""
        )
    },
    {
      title: t("GeneralJournal.description"),
      key: "description",
      dataIndex: "description",
      width: 200,
      render: (_, record) =>
        record.isEdit ? (
          <Input
            value={record.description}
            onChange={(e) => handleInputChange(e.target.value, "description", record)}
          />
        ) : (
          record.description
        )
    },
    {
      title: t("GeneralJournal.action"),
      key: "actions",
      dataIndex: "actions",
      width: "10%",
      fixed: "right",
      render: (_, record) =>
        generalDetails?.length >= 1 ? (
          <Space>
            {record.isEdit ? (
              <Button disabled={false} onClick={() => handleSaveChild(record)}>
                <Icon icon="solar:file-broken" /> {t("GeneralJournal.save")}
              </Button>
            ) : (
              <Space>
                <Button disabled={false} onClick={() => handleEditRow(record)}>
                  <Icon icon="solar:pen-new-square-outline" /> {t("GeneralJournal.edit")}
                </Button>
                <Popconfirm
                  title="Bạn có chắc chắn muốn xóa mục này?"
                  okText="Có"
                  cancelText="Không"
                  onConfirm={() => handleDeleteRow(record.uid, record.no)}
                >
                  <Button disabled={false} danger>
                    <Icon icon="solar:trash-bin-minimalistic-outline" /> {t("GeneralJournal.delete")}
                  </Button>
                </Popconfirm>
              </Space>
            )}
          </Space>
        ) : null
    }
  ];

  useEffect(() => {
    if (id && GeneralJournal) {
      form.setFieldsValue({
        ...GeneralJournal.payload,
        documentDate: GeneralJournal.payload.documentDate ? dayjs(GeneralJournal.payload.documentDate) : null,
        dateOfPeriod: GeneralJournal.payload.dateOfPeriod ? dayjs(GeneralJournal.payload.dateOfPeriod) : null
      });
      setGeneralJournal({
        ...GeneralJournal.payload,
        documentDate: GeneralJournal.payload.documentDate
          ? dayjs(GeneralJournal.payload.documentDate).format(CONSTANTS.DATE_FORMAT).toString()
          : null,
        dateOfPeriod: GeneralJournal.payload.dateOfPeriod
          ? dayjs(GeneralJournal.payload.dateOfPeriod).format(CONSTANTS.DATE_FORMAT).toString()
          : null
      });

      setGeneralDetails(
        (GeneralJournal?.payload?.generalJournalDraftrDetails ?? []).map((item: any, index: number) => ({
          ...item,
          documentDate: item.documentDate ? dayjs(item.documentDate) : null,
          dateOfPeriod: item.dateOfPeriod ? dayjs(item.dateOfPeriod) : null,
          uid: item.id ?? uuidv4(),
          no: index + 1
        }))
      );
    } else {
      form.resetFields();
      setGeneralDetails([]);
    }
  }, [id, GeneralJournal, form]);

  return (
    <Spin
      spinning={
        LoadingListVAT ||
        LoadingListKHDataMaster ||
        LoadingListPLMasterData ||
        LoadingListAccountFinanceLeaf ||
        LoadingListGeneralJournalType ||
        LoadingListObjectMaster ||
        LoadingInsertAndUpdateGeneralJournals ||
        LoadingGeneralJournal
      }
    >
      <ModalContent
        visible={openAddGJType}
        setVisible={setOpenAddGJType}
        title={t("GeneralJournal.general-journal-type")}
        width={"30%"}
      >
        <NewAndUpdateGeneralJournalType setVisible={setOpenAddGJType} />
      </ModalContent>
      <ModalContent
        visible={openAddObjectMaster}
        setVisible={setOpenAddObjectMaster}
        title={t("GeneralJournal.object-master")}
        width={"30%"}
      >
        <NewAndUpdateObjectMaster setVisible={setOpenAddObjectMaster} />
      </ModalContent>

      <Form layout="vertical" form={form} onFinish={onFinish} initialValues={{ status: 1 }}>
        <Row justify="space-between" align="middle">
          <Col>
            <h2 className="mb-4 mt-3 text-xl font-bold">{t("GeneralJournal.account-information")}</h2>
          </Col>
          <Col>
            <Button
              type="primary"
              icon={<CheckCircleOutlined />}
              onClick={() => {
                if (status === 2) {
                  notification.warning({
                    message: "Thông báo",
                    description: "Dữ liệu này đã được xử lý nên không thể thao tác nữa!"
                  });
                  return;
                }
                form.submit();
              }}
            >
              Lưu
            </Button>
          </Col>
        </Row>

        <Row gutter={[16, 16]}>
          <Col span={8}>
            <Form.Item
              required
              name="documentNo"
              label={t("GeneralJournal.documentNo")}
              rules={[{ required: true, message: "Please input" }]}
            >
              <Input />
            </Form.Item>
          </Col>
          <Col span={8}>
            <Form.Item
              required
              name="documentDate"
              label={t("GeneralJournal.documentDate")}
              rules={[{ required: true, message: "Please input" }]}
            >
              <DatePicker style={{ width: "100%" }} format={CONSTANTS.DATE_FORMAT} />
            </Form.Item>
          </Col>
          <Col span={8}>
            <Form.Item
              required
              name="dateOfPeriod"
              label={t("GeneralJournal.dateOfPeriod")}
              rules={[{ required: true, message: "Please input" }]}
            >
              <DatePicker style={{ width: "100%" }} format={CONSTANTS.DATE_FORMAT} />
            </Form.Item>
          </Col>
        </Row>
        <Row gutter={[16, 16]}>
          <Col span={8}>
            <Form.Item
              required
              name="totalAmount"
              label={t("GeneralJournal.totalAmount")}
              style={{ width: "100%" }}
              rules={[{ required: true, message: "Please input" }]}
            >
              <InputNumber
                readOnly={generalDetails?.length > 0}
                style={{ width: "100%" }}
                formatter={
                  (value) => `${value}`.replace(/\B(?=(\d{3})+(?!\d))/g, ",") // Add commas for thousands
                }
                addonAfter="VND"
              />
            </Form.Item>
          </Col>
          <Col span={4}>
            <Form.Item
              name="vatPercent"
              label={t("GeneralJournal.vatpercent")}
              rules={[{ required: true, message: "Please input" }]}
            >
              <Select placeholder={t("GeneralJournal.vatpercent")}>
                {ListVAT?.listPayload?.map((item: VatRateDTO) => (
                  <Select.Option key={item.id} value={item.rate}>
                    {item.code}
                  </Select.Option>
                ))}
              </Select>
            </Form.Item>
          </Col>
          <Col span={4}>
            <Form.Item label={" "}>
              <>
                {generalDetails?.length <= 0 && (
                  <Button
                    onClick={handleAddVAT}
                    type="primary"
                    style={{ marginBottom: 16, height: 35 }}
                    icon={<Icon icon="solar:add-circle-line-duotone" style={{ marginTop: 4 }} />}
                  >
                    {t("GeneralJournal.process")}
                  </Button>
                )}
              </>
            </Form.Item>
          </Col>
          <Col span={8}>
            <Form.Item
              name="khId"
              label={t("GeneralJournal.KhId")}
              rules={[{ required: true, message: "Please input" }]}
            >
              <Select
                showSearch
                filterOption={(input, option) => (option?.label as string).toLowerCase().includes(input.toLowerCase())}
                style={{ width: "100%" }}
                options={ListKHDataMaster?.listPayload?.map((item: KHMasterDataDTO) => ({
                  label: `${item.code} - ${item.name} (${
                    ListPLMasterData?.listPayload?.find((pl) => pl.id === item.plId)?.plCode
                  })`,
                  value: item.id
                }))}
              />
            </Form.Item>
          </Col>
        </Row>
        <Row gutter={[16, 16]}>
          <Col span={16}>
            <Form.Item name="description" label={t("GeneralJournal.description")}>
              <TextArea />
            </Form.Item>
          </Col>
        </Row>

        <h2 className="mb-4 mt-3 text-xl font-bold">{t("GeneralJournal.general-journal-detail")}</h2>

        <Row gutter={[16, 16]}>
          <Col span={24}>
            <Button
              onClick={handleAddRow}
              type="primary"
              icon={<PlusOutlined style={{ marginTop: 4 }} />}
              disabled={generalDetails?.filter((item) => item.isEdit == true)?.length > 0}
            >
              {t("GeneralJournal.add")}
            </Button>
          </Col>

          <Col span={24}>
            <DndTable
              dataSource={generalDetails}
              columns={headerColumns}
              scroll={{ y: "calc(67vh - 330px)", x: "max-content" }}
              rowkey="uid"
              addRow={handleAddRow}
              deleteRow={handleDeleteRow}
            />
          </Col>
        </Row>
      </Form>
    </Spin>
  );
}
export const GeneralJournalsDraftDetail = WithErrorBoundaryCustom(_GeneralJournalsDraftDetail);
