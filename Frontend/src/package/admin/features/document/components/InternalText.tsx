import {
  CheckCircleOutlined,
  CheckOutlined,
  CloseOutlined,
  FileOutlined,
  PlusOutlined,
  RetweetOutlined,
  SearchOutlined
} from "@ant-design/icons";
import { useGetListCategoryItemQuery } from "@API/services/CategoryItem.service";
import { useGetAllHandleByDocumentIdQuery } from "@API/services/Document.service";
import {
  useGenerateNewReferenceNumberQuery,
  useGetListReceivingDepartmentDocumentsInternalTextQuery,
  useInsertDocumentInternalTextMutation,
  useUpdateDocumentsInternalTextMutation
} from "@API/services/DocumentsInternalText.service";

import { useGetListProfileQuery } from "@API/services/Profile.service";
import { useGetListUnitQuery } from "@API/services/UnitApis.service";
import { useGetListUserQuery, useGetUserQuery } from "@API/services/UserApis.service";
import {
  Avatar,
  Button,
  Checkbox,
  Col,
  DatePicker,
  Form,
  Input,
  List,
  notification,
  Radio,
  Row,
  Select,
  Space,
  Spin,
  Tabs,
  TreeSelect,
  Upload
} from "antd";
import TextArea from "antd/es/input/TextArea";
import dayjs from "dayjs";
import { useEffect, useState } from "react";
import { useGetListConfidentialLevelQuery } from "~/API/services/ConfidentialLevel.service";
import { useGetAllListDocumentForwardingByDocumentIdQuery } from "~/API/services/DocumentsOutgoingText.service";
import { useGetListDocumentTypeQuery } from "~/API/services/DocumentType.service";
import { useGetListUrgencyLevelQuery } from "~/API/services/UrgencyLevel.service";
import { useGetWorkflowDocumentInstancesByItemIdQuery } from "~/API/services/WorkFlowDocumentApis.service";
import { useGetListWorkflowTemplateQuery } from "~/API/services/WorkflowTemplateApis.service";
import { useAttachmentActions } from "~/hooks/useAttachmentActions";
import { UnitDTO } from "~/models/unitDto";
import { UserDTO } from "~/models/userDto";
import { HandleError, ModalContent } from "~/package/admin/components";
import { DrawerContent } from "~/package/admin/components/DrawerContent/DrawerContent";
import { mapAttachmentToUploadFile, uploadFiles } from "~/units/helpers";
import { arrayToTree } from "../../unit";
import { renderTree } from "../../unit/components/renderTree";
import DocumentEditor from "./DocumentEditor";
import { NewReceivingPlace } from "./NewReceivingPlace";
import { PhoneBook } from "./PhoneBook";
interface IProps {
  id?: string;
  setVisible: (v: boolean) => void;
  document?: any;
  refetch: () => void;
  appId?: string;
  itemId?: string;
  activeKey?: string | null;
}

export function InternalText(props: IProps) {
  const { id, setVisible, document, appId, itemId, activeKey } = props;
  const [form] = Form.useForm();
  const { data: user, isLoading } = useGetUserQuery({ fetch: false });
  const [isOpenNewReceivingPlace, setIsOpenNewReceivingPlace] = useState<boolean>(false);
  const [isOpenPhoneBook, setIsOpenPhoneBook] = useState<boolean>(false);
  const [isOpen, setIsOpen] = useState<boolean>(false);
  const [isOpenWord, setIsOpenWord] = useState<boolean>(false);
  const [selectedPeople, setSelectedPeople] = useState<any[]>([]);
  const [contacts, setContacts] = useState<any[]>([]);
  const [search, setSearch] = useState("");
  const [nameFile, setNameFile] = useState("");
  const [status, setStatus] = useState<string>("");
  const [attachmentId, setAttachmentId] = useState<string>("");
  const [fileUniqueName, setFileUniqueName] = useState<string>("");
  const [loading, setLoading] = useState<boolean>(false);
  const [currentDocumentUrl, setCurrentDocumentUrl] = useState<string | null>(null);

  const handleEditorReady = (editor: any) => {
    console.log("SuperDoc editor is ready", editor);
  };

  const { attachments, setAttachments, handleUploadChange, handleRemove, beforeUpload, handleDownload } =
    useAttachmentActions(100, true);
  console.log("document", attachments);
  const { data: ListUnit, isLoading: LoadingListUnit } = useGetListUnitQuery({ pageSize: 0, pageNumber: 0 });
  const { data: ListUser, isLoading: LoadingListUser } = useGetListUserQuery({ pageSize: 0, pageNumber: 0 });
  const { data: ListDocumentForwardingByDocumentId, isLoading: LoadingListDocumentForwardingByDocumentId } =
    useGetAllListDocumentForwardingByDocumentIdQuery({
      pageSize: 0,
      pageNumber: 0,
      documentId: id!
    });

  const { data: ListHandleByDocumentId, isLoading: LoadingListHandleByDocumentId } = useGetAllHandleByDocumentIdQuery({
    pageSize: 0,
    pageNumber: 0,
    documentId: id!
  });

  const { data: ListProfile, isLoading: LoadingListProfile } = useGetListProfileQuery({ pageSize: 0, pageNumber: 0 });
  const { data: ListCategoryItem, isLoading: LoadingListCategoryItem } = useGetListDocumentTypeQuery({
    pageNumber: 0,
    pageSize: 0
  });
  const { data: ListCategoryDensity, isLoading: LoadingListCategoryDensity } = useGetListConfidentialLevelQuery({
    pageSize: 0,
    pageNumber: 0
  });
  const { data: ListCategoryUrgency, isLoading: LoadingListCategoryUrgency } = useGetListUrgencyLevelQuery({
    pageSize: 0,
    pageNumber: 0
  });
  const { data: ListCategoryTextbook, isLoading: LoadingListCategoryTextbook } = useGetListCategoryItemQuery({
    categoryId: "AB9E9B0F-2ED1-4B2D-87B1-9C1FD532F597"!
  });
  const { data: ListReceivingDepartmentDocument } = useGetListReceivingDepartmentDocumentsInternalTextQuery({
    pageNumber: 0,
    pageSize: 0,
    idDocument: id!
  });
  const { data: ListWorkflow, isLoading: LoadingListWorkflow } = useGetListWorkflowTemplateQuery({
    pageSize: 0,
    pageNumber: 0
  });

  const { data: WorkflowDocumentInstances, isLoading: LoadingWorkflowDocumentInstances } =
    useGetWorkflowDocumentInstancesByItemIdQuery(
      { itemId: id! },
      {
        skip: !id || !id
      }
    );

  const [insertDocumentInternalText, { isLoading: LoadingInsertDocumentInternalText }] =
    useInsertDocumentInternalTextMutation();
  const [updateDocument, { isLoading: LoadingUpdateDocument }] = useUpdateDocumentsInternalTextMutation();
  const [listUnitTree, setListUnitTree] = useState<UnitDTO[]>([]);
  const { data: referenceNumber, refetch: refetchReferenceNumber } = useGenerateNewReferenceNumberQuery("DocumentOut");

  useEffect(() => {
    if (ListUnit?.listPayload) {
      setListUnitTree(arrayToTree(ListUnit.listPayload));
    }
  }, [ListUnit]);

  const onFinish = async (values: any) => {
    try {
      setLoading(true);
      const payload = id ? { id, ...values } : values;
      payload.listUserDocumentForwarding = selectedPeople?.map((item) => item.id);

      if (Array.isArray(values.listUserHandle)) {
        payload.listUserHandle = values.listUserHandle;
      } else {
        payload.listUserHandle = [];
      }
      let listAttachmentId: string[] = [];

      if (attachments.length > 0) {
        const uploadResult = await uploadFiles(attachments.filter((item: any) => item.originFileObj));

        const uploadedIds = uploadResult?.listPayload?.map((item: any) => item.id) ?? [];

        const listAttachmentIdOld: string[] = attachments
          .filter((item: any) => item.id && !item.originFileObj)
          .map((item: any) => item.id);

        listAttachmentId = uploadedIds;

        payload.attachmentFileIds = [...listAttachmentId, ...listAttachmentIdOld];
      } else {
        payload.attachmentFileIds = [];
      }

      payload.arrivalDate = payload.arrivalDate ? dayjs(payload.arrivalDate).format("YYYY-MM-DD") : null;
      payload.documentDate = payload.documentDate ? dayjs(payload.documentDate).format("YYYY-MM-DD") : null;
      payload.processingTime = payload.processingTime ? dayjs(payload.processingTime).format("YYYY-MM-DD") : null;
      payload.keyDocument = activeKey;

      if (appId) {
        payload.appId = appId;
      }
      if (appId) {
        payload.itemId = itemId;
      }
      if (document?.keyDocument === "2" && activeKey === "1") {
        const result = await insertDocumentInternalText(payload).unwrap();
        if (result.success) {
          if (!id) {
            form.resetFields();
            const res = await refetchReferenceNumber();
            if (res?.data) {
              form.setFieldsValue({ referenceNumber: res.data });
            }
          }
          setVisible(false);
        }
      } else {
        const result = id
          ? await updateDocument({
              DocumentTest: payload
            }).unwrap()
          : await insertDocumentInternalText(payload).unwrap();

        if (result.success) {
          if (!id) {
            form.resetFields();
            const res = await refetchReferenceNumber();
            if (res?.data) {
              form.setFieldsValue({ referenceNumber: res.data });
            }
          }
          setVisible(false);
        }
      }
    } catch (e: any) {
      await HandleError(e);
    } finally {
      setLoading(false);
    }
  };

  useEffect(() => {
    if (id && document) {
      const selectedUnits = ListReceivingDepartmentDocument?.listPayload?.map((x: any) => x.departmentId) || [];

      form.setFieldsValue({
        ...document,
        expectedDate: document.expectedDate ? dayjs(document.expectedDate) : null,
        documentDate: document.documentDate ? dayjs(document.documentDate) : null,
        created: document.created ? dayjs(document.created) : null,
        processingTime: document.created ? dayjs(document.processingTime) : null,
        receivingDepartments: selectedUnits.length > 0 ? selectedUnits.map((item: any) => ({ value: item })) : [],
        listUserHandle: ListHandleByDocumentId?.listPayload
          ? ListHandleByDocumentId?.listPayload?.map((item: any) => item.toUserId)
          : []
      });

      if (document.approverId) {
        form.setFieldsValue({
          idWorkflowTemplate: null,
          approverId: document.approverId
        });
      } else if (document.idWorkflowTemplate) {
        form.setFieldsValue({
          idWorkflowTemplate: document.idWorkflowTemplate ?? null,
          approverId: document.approverId
        });
      } else {
        form.setFieldsValue({
          idWorkflowTemplate: null,
          approverId: null
        });
      }
      if (ListDocumentForwardingByDocumentId?.listPayload) {
        const relatedUsers = ListDocumentForwardingByDocumentId.listPayload
          .map((f: any) => ListUser?.listPayload?.find((u: any) => u.id === f.toUserId))
          .filter((u: any) => u);
        setSelectedPeople(relatedUsers);
      } else {
        setSelectedPeople([]);
      }
      if (document?.documentAttachmentMapping && document?.documentAttachmentMapping.length > 0) {
        const mappedFiles = mapAttachmentToUploadFile(
          document?.documentAttachmentMapping.map((item: any) => {
            return {
              ...item,
              id: item.attachmentFileId
            };
          })
        );
        setAttachments(mappedFiles);
      } else {
        setAttachments([]);
      }
    } else {
      setAttachments([]);
      setSelectedPeople([]);
      setContacts([]);
      form.resetFields();
      (async () => {
        const res = await refetchReferenceNumber();
        if (res?.data) {
          form.setFieldsValue({ referenceNumber: res.data });
        }
      })();
    }
  }, [
    id,
    document,
    ListReceivingDepartmentDocument,
    referenceNumber,
    form,
    setAttachments,
    refetchReferenceNumber,
    ListDocumentForwardingByDocumentId,
    ListUser,
    ListHandleByDocumentId
  ]);

  const SectionTitle = ({ title }: { title: string }) => (
    <div
      style={{
        borderLeft: "4px solid black",
        paddingLeft: 10,
        fontWeight: 700,
        color: "black",
        textTransform: "uppercase",
        marginTop: 24,
        marginBottom: 16,
        fontSize: 15
      }}
    >
      {title}
    </div>
  );

  const filtered = ListUser?.listPayload?.filter(
    (x) =>
      (x.fullName.toLowerCase().includes(search.toLowerCase()) ||
        x.email.toLowerCase().includes(search.toLowerCase())) &&
      x.id !== user?.payload?.data.id
  );

  const toggleSelect = (person: UserDTO) => {
    setSelectedPeople((prev) =>
      prev.some((p) => p.id === person.id) ? prev.filter((p) => p.id !== person.id) : [...prev, person]
    );
  };
  const isSelected = (id: string) => selectedPeople.some((p) => p.id === id);
  return (
    <Spin
      spinning={
        LoadingListUnit ||
        LoadingListUser ||
        LoadingListProfile ||
        LoadingListCategoryItem ||
        LoadingListCategoryDensity ||
        LoadingListCategoryUrgency ||
        LoadingListCategoryTextbook ||
        LoadingInsertDocumentInternalText ||
        LoadingUpdateDocument ||
        LoadingListDocumentForwardingByDocumentId ||
        LoadingListHandleByDocumentId ||
        isLoading ||
        LoadingListWorkflow ||
        LoadingWorkflowDocumentInstances ||
        loading
      }
    >
      <ModalContent
        visible={isOpenNewReceivingPlace}
        setVisible={setIsOpenNewReceivingPlace}
        title={"Thêm mới nơi nhận"}
        width={"700px"}
      >
        <NewReceivingPlace
          setVisible={setIsOpenNewReceivingPlace}
          onAdded={(newPartner) => {
            setContacts((prev) => [...prev, newPartner]);
          }}
        />
      </ModalContent>
      <ModalContent visible={isOpenPhoneBook} setVisible={setIsOpenPhoneBook} title={"Danh bạ"} width={"700px"}>
        <PhoneBook
          setVisible={setIsOpenPhoneBook}
          onSelectContacts={(list) => setContacts(list)}
          selectedContacts={contacts}
        />
      </ModalContent>
      <ModalContent visible={isOpen} setVisible={setIsOpen} title={"Thêm mới người liên quan"} width={"450px"}>
        <div style={{ display: "flex", gap: 8, marginBottom: 12 }}>
          <Input
            placeholder="Tìm kiếm"
            prefix={<SearchOutlined />}
            value={search}
            onChange={(e) => setSearch(e.target.value)}
          />
          {/* <Dropdown overlay={<Menu items={ListUnit?.listPayload} />}>
            <Button>Tất cả phòng ban</Button>
          </Dropdown> */}
        </div>
        <div style={{ maxHeight: 400, overflowY: "auto", paddingRight: 4 }}>
          <List
            dataSource={filtered}
            renderItem={(item) => (
              <List.Item
                style={{
                  backgroundColor: isSelected(item.id) ? "#fff3e0" : "#fff",
                  borderRadius: 6,
                  padding: "8px 12px",
                  cursor: "pointer"
                }}
                onClick={() => toggleSelect(item)}
              >
                <List.Item.Meta
                  avatar={
                    <Avatar
                      style={{
                        backgroundColor: isSelected(item.id) ? "#f57c00" : "#1890ff"
                      }}
                    >
                      {item.fullName
                        .split(" ")
                        .slice(-2)
                        .map((x) => x[0])
                        .join("")
                        .toUpperCase()}
                    </Avatar>
                  }
                  title={
                    <div>
                      <strong>{item.fullName}</strong> ({item.userCode})
                    </div>
                  }
                  description={
                    <>
                      <div>{item.email}</div>
                      <div>{item.address}</div>
                    </>
                  }
                />
                {isSelected(item.id) ? <CheckOutlined style={{ color: "#f57c00" }} /> : <Checkbox checked={false} />}
              </List.Item>
            )}
          />
        </div>
      </ModalContent>
      <DrawerContent open={isOpenWord} onClose={() => setIsOpenWord(false)} title={nameFile} width={"100%"}>
        <div className="document-editor-wrapper">
          <DocumentEditor
            initialData={currentDocumentUrl}
            onEditorReady={handleEditorReady}
            fileName={nameFile}
            documentId={id}
            attachmentId={attachmentId}
            fileUniqueName={fileUniqueName}
          />
        </div>

        <style>{`
              .app {
                display: flex;
                flex-direction: column;
                height: 100%;
              }

              .editor-container {
                display: flex;
                gap: 16px;
                align-items: flex-start; /* 2 cột cùng top */
              }

              .file-list {
                width: 250px; /* điều chỉnh độ rộng */
                max-height: 500px; /* height danh sách */
                overflow-y: auto;
              }

              .document-editor-wrapper {
                flex: 1;
                height: 500px; /* bằng height danh sách */
              }
            `}</style>
      </DrawerContent>
      <Tabs defaultActiveKey="1">
        <Tabs.TabPane tab="Thêm mới văn bản" key="1">
          <SectionTitle title="TỆP VĂN BẢN" />
          <Row gutter={16} style={{ background: "#ffffffff", padding: 16, borderRadius: 8 }}>
            <Col span={24}>
              <Upload.Dragger
                height={100}
                action={undefined}
                beforeUpload={beforeUpload}
                fileList={attachments}
                onChange={handleUploadChange}
                onRemove={handleRemove}
                onDownload={handleDownload}
                onPreview={handleDownload}
                multiple={true}
              >
                <FileOutlined style={{ color: "blue", fontSize: 30 }} />
                <p className="ant-upload-text">Kéo & thả hoặc click để tải tệp đính kèm</p>
              </Upload.Dragger>
            </Col>
          </Row>
          <SectionTitle title="THÔNG TIN CHÍNH" />
          <Form
            layout="vertical"
            form={form}
            onFinish={onFinish}
            disabled={!!document?.id && WorkflowDocumentInstances?.payload.isCompleted}
          >
            <Row gutter={16} style={{ background: "#ffffffff", padding: 16, borderRadius: 8 }}>
              <Col span={24}>
                <Form.Item
                  label="Tên văn bản"
                  name="name"
                  rules={[{ required: true, message: "Vui lòng nhập tên văn bản" }]}
                >
                  <Input />
                </Form.Item>
              </Col>

              <Col span={24}>
                <Form.Item
                  label="Số tham chiếu"
                  name="referenceNumber"
                  rules={[{ required: true, message: "Vui lòng nhập số tham chiếu" }]}
                >
                  <Input
                    disabled
                    value={referenceNumber}
                    suffix={
                      <RetweetOutlined
                        onClick={async () => {
                          const res = await refetchReferenceNumber();
                          if (res.data) form.setFieldsValue({ referenceNumber: res.data });
                        }}
                        style={{ cursor: "pointer" }}
                      />
                    }
                  />
                </Form.Item>
              </Col>

              <Col span={12}>
                <Form.Item
                  label="Loại văn bản"
                  name="documentTypeId"
                  rules={[{ required: true, message: "Vui lòng chọn loại văn bản" }]}
                >
                  <Select placeholder="Chọn loại văn bản" loading={LoadingListCategoryItem} allowClear>
                    {ListCategoryItem?.listPayload
                      ?.filter((x) => x.status !== false)
                      .map((item: any) => (
                        <Select.Option key={item.id} value={item.id}>
                          {item.name}
                        </Select.Option>
                      ))}
                  </Select>
                </Form.Item>
              </Col>

              <Col span={12}>
                <Form.Item
                  label="Ngày phát hành"
                  name="expectedDate"
                  rules={[{ required: true, message: "Vui lòng chọn ngày phát hành" }]}
                >
                  <DatePicker format="DD/MM/YYYY" style={{ width: "100%" }} />
                </Form.Item>
              </Col>

              <Col span={12}>
                <Form.Item
                  label="Đơn vị soạn thảo"
                  name="sendingDepartmentId"
                  rules={[{ required: true, message: "Vui lòng chọn đơn vị soạn thảo" }]}
                >
                  <TreeSelect
                    placeholder="Chọn đơn vị soạn thảo"
                    loading={LoadingListUnit}
                    showSearch
                    treeNodeFilterProp="title"
                    treeLine
                    treeData={renderTree(listUnitTree)}
                    allowClear
                  />
                </Form.Item>
              </Col>
              <Col span={12}>
                <Form.Item
                  label="Sổ đăng ký"
                  name="registryId"
                  rules={[{ required: true, message: "Vui lòng chọn sổ đăng ký" }]}
                >
                  <Select placeholder="Chọn sổ đăng ký" loading={LoadingListCategoryTextbook} allowClear>
                    {ListCategoryTextbook?.listPayload?.map((item: any) => (
                      <Select.Option key={item.id} value={item.id}>
                        {item.name}
                      </Select.Option>
                    ))}
                  </Select>
                </Form.Item>
              </Col>
            </Row>

            {/* ===== TÌNH TRẠNG XỬ LÝ ===== */}
            <SectionTitle title="TÌNH TRẠNG XỬ LÝ" />
            <Form layout="vertical" form={form} onFinish={onFinish} disabled={false}>
              <Row gutter={[12, 12]} style={{ background: "#fff", padding: 16, borderRadius: 8 }}>
                <Col span={12}>
                  <Form.Item
                    label="Tình trạng"
                    name="status"
                    rules={[{ required: true, message: "Vui lòng chọn tình trạng" }]}
                  >
                    <Radio.Group onChange={(e) => setStatus(e.target.value)} style={{ display: "flex", gap: 16 }}>
                      <Radio value="1">Chưa xử lý</Radio>
                      <Radio value="2">Đang xử lý</Radio>
                      <Radio value="3">Đã xử lý</Radio>
                    </Radio.Group>
                  </Form.Item>
                </Col>

                {/* Hạn xử lý */}
                <Col span={12}>
                  <Form.Item
                    label="Hạn xử lý"
                    name="processingTime"
                    rules={[{ required: true, message: "Vui lòng chọn hạn xử lý" }]}
                  >
                    <DatePicker format="DD/MM/YYYY" style={{ width: "100%" }} />
                  </Form.Item>
                </Col>

                {/* Kết quả xử lý */}
                <Col span={24}>
                  <Form.Item label="Kết quả xử lý" name="processingResults">
                    <TextArea />
                  </Form.Item>
                </Col>
                {(status === "2" || status === "3" || document?.status == 2 || document?.status == 3) && (
                  <Col span={12}>
                    <Form.Item
                      label="Người xử lý"
                      name="listUserHandle"
                      rules={[{ required: true, message: "Vui lòng chọn người xử lý" }]}
                    >
                      <Select
                        placeholder="Chọn người xử lý"
                        loading={LoadingListUser}
                        allowClear={false}
                        mode="multiple"
                      >
                        {ListUser?.listPayload?.map((item: UserDTO) => (
                          <Select.Option key={item.id} value={item.id} disabled={item.id === document?.createdById}>
                            {item.fullName}
                          </Select.Option>
                        ))}
                      </Select>
                    </Form.Item>
                  </Col>
                )}
              </Row>
            </Form>

            <SectionTitle title="THÔNG TIN BỔ SUNG" />
            <Row gutter={16} style={{ background: "#ffffffff", padding: 16, borderRadius: 8 }}>
              <Col span={12}>
                <Form.Item label="Hình thức văn bản" name="formOfReceipt">
                  <Select placeholder="Chọn hình thức văn bản" allowClear>
                    <Select.Option value="Văn bản giấy">Văn bản giấy</Select.Option>
                    <Select.Option value="Văn bản điện tử">Văn bản điện tử</Select.Option>
                  </Select>
                </Form.Item>
              </Col>
              <Col span={12}>
                <Form.Item label="Mức độ bảo mật" name="securityLevelId">
                  <Select placeholder="Chọn mức độ bảo mật" loading={LoadingListCategoryDensity} allowClear>
                    {ListCategoryDensity?.listPayload?.map((item: any) => (
                      <Select.Option key={item.id} value={item.id}>
                        {item.name}
                      </Select.Option>
                    ))}
                  </Select>
                </Form.Item>
              </Col>

              <Col span={12}>
                <Form.Item label="Mức độ khẩn cấp" name="urgencyLevelId">
                  <Select placeholder="Chọn mức độ khẩn cấp" loading={LoadingListCategoryUrgency} allowClear>
                    {ListCategoryUrgency?.listPayload?.map((item: any) => (
                      <Select.Option key={item.id} value={item.id}>
                        {item.name}
                      </Select.Option>
                    ))}
                  </Select>
                </Form.Item>
              </Col>

              <Col span={12}>
                <Form.Item label="Hồ sơ" name="profileId">
                  <Select placeholder="Chọn hồ sơ" loading={LoadingListProfile} allowClear>
                    {ListProfile?.listPayload?.map((item: any) => (
                      <Select.Option key={item.id} value={item.id}>
                        {item.name}
                      </Select.Option>
                    ))}
                  </Select>
                </Form.Item>
              </Col>
              <Col span={12}>
                <Form.Item label="Bản bộ" name="banBo">
                  <Input type="number" />
                </Form.Item>
              </Col>
              <Col span={12}>
                <Form.Item label="Số trang" name="pageCount">
                  <Input type="number" />
                </Form.Item>
              </Col>
              <Col span={12}>
                <Form.Item label={null} name="listUserDocumentForwarding" style={{ marginBottom: 0 }}>
                  <Row align="middle" gutter={8}>
                    <Col>
                      <strong>Người liên quan</strong>
                    </Col>
                    <Col>
                      <Button
                        type="primary"
                        icon={<PlusOutlined style={{ marginLeft: 5, marginTop: 3 }} />}
                        style={{
                          width: 28,
                          height: 28,
                          borderRadius: "50%"
                        }}
                        onClick={() => setIsOpen(true)}
                      />
                    </Col>

                    {selectedPeople.length > 0 && (
                      <Col>
                        <Space wrap>
                          {selectedPeople
                            .filter((x) => x.id !== user?.payload?.data.id)
                            .map((p) => (
                              <Button
                                key={p.id}
                                type="default"
                                icon={
                                  <Avatar
                                    size={24}
                                    style={{
                                      backgroundColor: "#f57c00",
                                      fontSize: 12
                                    }}
                                  >
                                    {p.fullName
                                      .split(" ")
                                      .slice(-2)
                                      .map((x: any) => x[0])
                                      .join("")
                                      .toUpperCase()}
                                  </Avatar>
                                }
                                style={{
                                  height: 32,
                                  padding: "0 8px",
                                  backgroundColor: "#fff3e0",
                                  borderColor: "#f57c00",
                                  color: "#000"
                                }}
                                // onClick={() => setSelectedPeople((prev) => prev.filter((x) => x.id !== p.id))}
                              >
                                {p.fullName}
                              </Button>
                            ))}
                        </Space>
                      </Col>
                    )}
                  </Row>
                </Form.Item>
              </Col>
            </Row>
            <Row gutter={16} style={{ background: "#ffffffff", padding: 16, borderRadius: 8, marginTop: 8 }}>
              <Col span={24} style={{ padding: 20 }}>
                <Form.Item label="Mô tả" name="description">
                  <Input.TextArea rows={4} />
                </Form.Item>
              </Col>
              {activeKey === "1" && (
                <Col span={24} style={{ padding: 20 }}>
                  <Form.Item label="Quy trình" name="idWorkflowTemplate">
                    <Select>
                      {ListWorkflow?.listPayload
                        ?.filter((x: any) => x.freedom === false)
                        .map((option: any) => (
                          <Select.Option key={option.id} value={option.id}>
                            {option.workflowName}
                          </Select.Option>
                        ))}
                    </Select>
                  </Form.Item>
                </Col>
              )}

              <Col span={24}>
                <Form.Item style={{ textAlign: "right" }}>
                  <Space>
                    <Button
                      disabled={false}
                      htmlType="button"
                      onClick={() => setVisible(false)}
                      icon={<CloseOutlined />}
                    >
                      Đóng
                    </Button>
                    <Button disabled={false} danger htmlType="reset" icon={<RetweetOutlined />}>
                      Xóa
                    </Button>
                    <Button disabled={false} type="primary" htmlType="submit" icon={<CheckCircleOutlined />}>
                      Lưu
                    </Button>
                  </Space>
                </Form.Item>
              </Col>
            </Row>
          </Form>
        </Tabs.TabPane>
        <Tabs.TabPane tab="Chỉnh sửa word" key="2">
          <div>
            {attachments.length > 0 && (
              <List
                style={{ background: "#ffffffff" }}
                header={
                  <div style={{ display: "flex", justifyContent: "flex-start", fontSize: 14, fontWeight: 600 }}>
                    Danh sách file đính kèm
                  </div>
                }
                bordered
                dataSource={attachments}
                renderItem={(item: any) => (
                  <List.Item
                    style={{ cursor: "pointer" }}
                    onClick={() => {
                      const fileUrl = item.linkDownload;
                      if (item.extension === ".docx" || item.extension === ".doc") {
                        setIsOpenWord(true);
                        setCurrentDocumentUrl(fileUrl);
                        setNameFile(item.name);
                        setAttachmentId(item.id);
                        setFileUniqueName(item.url);
                      } else {
                        notification.warning({
                          message: "Chỉ có thể chỉnh sửa file Word (.doc, .docx)"
                        });
                      }
                    }}
                  >
                    {item.name}
                  </List.Item>
                )}
              />
            )}
          </div>
        </Tabs.TabPane>
      </Tabs>
    </Spin>
  );
}
