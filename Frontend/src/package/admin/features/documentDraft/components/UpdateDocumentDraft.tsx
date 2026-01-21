import { useGetListCategoryItemQuery } from "@API/services/CategoryItem.service";
import {
  useGenerateNewReferenceNumberQuery,
  useInsertDocumentDraftMutation,
  useUpdateDocumentDraftMutation
} from "@API/services/DocumentDraft.service";
import { useGetListProfileQuery } from "@API/services/Profile.service";
import { useGetListUnitQuery } from "@API/services/UnitApis.service";
import { useGetListUserQuery } from "@API/services/UserApis.service";
import { useGetListWorkflowTemplateQuery } from "@API/services/WorkflowTemplateApis.service";
import { CheckCircleOutlined, CloseOutlined, FileOutlined, ReloadOutlined, RetweetOutlined } from "@ant-design/icons";
import { Button, Checkbox, Col, DatePicker, Form, Input, Row, Select, Space, Spin, TreeSelect, Upload } from "antd";
import dayjs from "dayjs";
import { useEffect, useState } from "react";
import { useGetListReceivingDepartmentDocumentsInternalTextQuery } from "~/API/services/DocumentsInternalText.service";
import { useAttachmentActions } from "~/hooks/useAttachmentActions";
import { UnitDTO } from "~/models/unitDto";
import { UserDTO } from "~/models/userDto";
import { WorkflowTemplateDTO } from "~/models/workflowTemplateDTO";
import { HandleError } from "~/package/admin/components";
import { mapAttachmentToUploadFile, uploadFiles } from "~/units/helpers";
import { arrayToTree } from "../../unit";
import { renderTree } from "../../unit/components/renderTree";

interface IProps {
  id?: string;
  setVisible: (v: boolean) => void;
  document?: any;
  refetch: () => void;
}

export function UpdateDocumentDraft(props: IProps) {
  const [form] = Form.useForm();
  const { id, setVisible, document } = props;

  const { attachments, setAttachments, handleUploadChange, handleRemove, beforeUpload, handleDownload } =
    useAttachmentActions(100);

  const { data: ListUnit, isLoading: LoadingListUnit } = useGetListUnitQuery({ pageSize: 0, pageNumber: 0 });
  const { data: ListProfile, isLoading: LoadingListProfile } = useGetListProfileQuery({ pageSize: 0, pageNumber: 0 });
  const { data: ListUser, isLoading: LoadingListUser } = useGetListUserQuery({ pageSize: 0, pageNumber: 0 });
  const { data: ListWorkflowTemplate, isLoading: LoadingListWorkflowTemplate } = useGetListWorkflowTemplateQuery({
    pageSize: 0,
    pageNumber: 0
  });
  const { data: ListCategoryItem, isLoading: LoadingListCategoryItem } = useGetListCategoryItemQuery({
    categoryId: "08BC8892-DF93-438F-9337-248BE955D6C5"!
  });
  const { data: ListCategoryDensity, isLoading: LoadingListCategoryDensity } = useGetListCategoryItemQuery({
    categoryId: "AAAEC441-54DF-4AB0-9519-90B5A75DA7B7"!
  });
  const { data: ListCategoryUrgency, isLoading: LoadingListCategoryUrgency } = useGetListCategoryItemQuery({
    categoryId: "B3248242-4BD8-4CAA-92AA-3B613C8AA0B7"!
  });
  const { data: ListCategoryTextbook, isLoading: LoadingListCategoryTextbook } = useGetListCategoryItemQuery({
    categoryId: "AB9E9B0F-2ED1-4B2D-87B1-9C1FD532F597"!
  });
  const { data: ListReceivingDepartmentDocument, isLoading: LoadingListReceivingDepartmentDocument } =
    useGetListReceivingDepartmentDocumentsInternalTextQuery({
      pageNumber: 0,
      pageSize: 0,
      idDocument: id!
    });

  const [insertDocument, { isLoading: LoadingInsertDocument }] = useInsertDocumentDraftMutation();
  const [updateDocument, { isLoading: LoadingUpdateDocument }] = useUpdateDocumentDraftMutation();

  const [listUnitTree, setListUnitTree] = useState<UnitDTO[]>([]);
  const { data: referenceNumber, refetch: refetchReferenceNumber } =
    useGenerateNewReferenceNumberQuery("DocumentInternal");

  const onFinish = async (values: any) => {
    try {
      const payload = id ? { id, ...values } : values;

      if (values.receivingDepartments && values.receivingDepartments.length > 0) {
        const listReceivingDepartments = values.receivingDepartments
          .filter((item: any) => item !== undefined)
          .map((item: any) => item.value);
        payload.receivingDepartments = listReceivingDepartments;
      } else {
        payload.receivingDepartments = [];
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

      const result = id
        ? await updateDocument({ DocumentTest: payload }).unwrap()
        : await insertDocument(payload).unwrap();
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
    } catch (e: any) {
      await HandleError(e);
    }
  };

  useEffect(() => {
    if (id && document) {
      const selectedUnits = ListReceivingDepartmentDocument?.listPayload?.map((x: any) => x.departmentId) || [];

      form.setFieldsValue({
        ...document,
        arrivalDate: document.arrivalDate ? dayjs(document.arrivalDate) : null,
        documentDate: document.documentDate ? dayjs(document.documentDate) : null,
        created: document.created ? dayjs(document.created) : null,
        receivingDepartments: selectedUnits.length > 0 ? selectedUnits.map((item: any) => ({ value: item })) : []
      });

      if (document.approverId) {
        form.setFieldsValue({
          idWorkflowTemplate: null,
          approverId: document.approverId
        });
      } else if (document.idWorkflowTemplate) {
        form.setFieldsValue({
          idWorkflowTemplate: document.idWorkflowTemplate,
          approverId: document.approverId
        });
      } else {
        form.setFieldsValue({
          idWorkflowTemplate: null,
          approverId: null
        });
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
      form.resetFields();
      (async () => {
        const res = await refetchReferenceNumber();
        if (res?.data) {
          form.setFieldsValue({ referenceNumber: res.data });
        }
      })();
    }
  }, [id, document, ListReceivingDepartmentDocument, referenceNumber, form, setAttachments, refetchReferenceNumber]);

  useEffect(() => {
    if (ListUnit?.listPayload) {
      setListUnitTree(arrayToTree(ListUnit.listPayload));
    }
  }, [ListUnit]);

  return (
    <Spin
      spinning={
        LoadingListUnit ||
        LoadingListReceivingDepartmentDocument ||
        LoadingListProfile ||
        LoadingListCategoryItem ||
        LoadingListCategoryDensity ||
        LoadingListCategoryUrgency ||
        LoadingListCategoryTextbook ||
        LoadingListWorkflowTemplate ||
        LoadingListUser ||
        LoadingInsertDocument ||
        LoadingUpdateDocument
      }
    >
      <Form layout="vertical" form={form} onFinish={onFinish} style={{ padding: 16 }}>
        {/* ===== Nhóm Thông tin nhận ===== */}
        <Row gutter={16}>
          <Col span={24}>
            <Form.Item
              label="Tên văn bản"
              name="name"
              rules={[{ required: true, message: "Vui lòng nhập tên văn bản" }]}
            >
              <Input />
            </Form.Item>
          </Col>
          <Col span={6}>
            <Form.Item
              label="Phòng ban nhận"
              name="receivingDepartments"
              rules={[{ required: true, message: "Vui lòng chọn phòng ban nhận" }]}
            >
              <TreeSelect
                treeCheckable
                treeCheckStrictly={true}
                placeholder={"Chọn phòng ban nhận"}
                loading={LoadingListUnit || LoadingListReceivingDepartmentDocument}
                showSearch
                treeNodeFilterProp={"title"}
                maxTagCount={"responsive"}
                treeLine={true}
                treeData={renderTree(listUnitTree)}
                multiple
              />
            </Form.Item>
          </Col>
          <Col span={6}>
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
          <Col span={6}>
            <Form.Item
              label="Loại văn bản"
              name="documentTypeId"
              rules={[{ required: true, message: "Vui lòng chọn loại văn bản" }]}
            >
              <Select placeholder="Chọn loại văn bản" loading={LoadingListCategoryItem} allowClear>
                {ListCategoryItem?.listPayload?.map((item: any) => (
                  <Select.Option key={item.id} value={item.id}>
                    {item.name}
                  </Select.Option>
                ))}
              </Select>
            </Form.Item>
          </Col>
          <Col span={3}>
            <Form.Item label="Số đến" name="arrivalNumber" rules={[{ required: true }]}>
              <Input />
            </Form.Item>
          </Col>
          <Col span={3}>
            <Form.Item label="Ngày đến" name="arrivalDate" rules={[{ required: true }]}>
              <DatePicker format="DD/MM/YYYY" style={{ width: "100%" }} />
            </Form.Item>
          </Col>
          <Col span={12}>
            <Form.Item label="Hình thức nhận" required>
              <Space>
                <Form.Item name="isDirect" valuePropName="checked" rules={[{ required: false }]}>
                  <Checkbox>Trực tiếp</Checkbox>
                </Form.Item>

                <Form.Item name="isEmail" valuePropName="checked" rules={[{ required: false }]}>
                  <Checkbox>Email</Checkbox>
                </Form.Item>

                <Form.Item name="isPostOffice" valuePropName="checked" rules={[{ required: false }]}>
                  <Checkbox>Bưu điện</Checkbox>
                </Form.Item>

                <Form.Item name="isFax" valuePropName="checked" rules={[{ required: false }]}>
                  <Checkbox>Fax</Checkbox>
                </Form.Item>
              </Space>
            </Form.Item>
          </Col>
        </Row>

        {/* ===== Nhóm Thông tin tài liệu ===== */}
        <h3 style={{ marginTop: 16 }}>Thông tin tài liệu</h3>
        <Row gutter={16}>
          <Col span={24}>
            <Form.Item label="Số tham chiếu" name="referenceNumber">
              <Input
                disabled
                value={referenceNumber}
                suffix={
                  <ReloadOutlined
                    onClick={async () => {
                      const res = await refetchReferenceNumber();
                      if (res.data) {
                        form.setFieldsValue({ referenceNumber: res.data });
                      }
                    }}
                    style={{ cursor: "pointer" }}
                  />
                }
              />
            </Form.Item>
          </Col>
          <Col span={6}>
            <Form.Item label="Gửi bởi" name="sentBy" rules={[{ required: true }]}>
              <Input />
            </Form.Item>
          </Col>
          <Col span={6}>
            <Form.Item label="Từ phòng ban" name="sendingDepartmentId" rules={[{ required: true }]}>
              <TreeSelect
                placeholder="Chọn phòng ban "
                loading={LoadingListUnit}
                showSearch
                treeNodeFilterProp="title"
                treeLine
                treeData={renderTree(listUnitTree)}
                allowClear
              />
            </Form.Item>
          </Col>
          <Col span={6}>
            <Form.Item label="Ngày văn bản" name="documentDate" rules={[{ required: true }]}>
              <DatePicker format="DD/MM/YYYY" style={{ width: "100%" }} />
            </Form.Item>
          </Col>
          <Col span={6}>
            <Form.Item label="Hồ sơ" name="profileId" rules={[{ required: true, message: "Vui lòng chọn hồ sơ" }]}>
              <Select placeholder="Chọn hồ sơ" loading={LoadingListProfile} allowClear>
                {ListProfile?.listPayload?.map((item: any) => (
                  <Select.Option key={item.id} value={item.id}>
                    {item.name}
                  </Select.Option>
                ))}
              </Select>
            </Form.Item>
          </Col>
          <Col span={6}>
            <Form.Item
              label="Mức độ bảo mật"
              name="securityLevelId"
              rules={[{ required: true, message: "Vui lòng chọn mức độ bảo mật" }]}
            >
              <Select placeholder="Chọn mức độ bảo mật" loading={LoadingListCategoryDensity} allowClear>
                {ListCategoryDensity?.listPayload?.map((item: any) => (
                  <Select.Option key={item.id} value={item.id}>
                    {item.name}
                  </Select.Option>
                ))}
              </Select>
            </Form.Item>
          </Col>
          <Col span={6}>
            <Form.Item
              label="Mức độ khẩn cấp"
              name="urgencyLevelId"
              rules={[{ required: true, message: "Vui lòng chọn mức độ khẩn cấp" }]}
            >
              <Select placeholder="Chọn mức độ khẩn cấp" loading={LoadingListCategoryUrgency} allowClear>
                {ListCategoryUrgency?.listPayload?.map((item: any) => (
                  <Select.Option key={item.id} value={item.id}>
                    {item.name}
                  </Select.Option>
                ))}
              </Select>
            </Form.Item>
          </Col>
          <Col span={6}>
            <Form.Item label="Bản bộ" name="banBo" rules={[{ required: true, message: "Vui lòng nhập bản bộ" }]}>
              <Input type="number" />
            </Form.Item>
          </Col>
          <Col span={6}>
            <Form.Item
              label="Số trang"
              name="pageCount"
              rules={[{ required: true, message: "Vui lòng nhập số trang" }]}
            >
              <Input type="number" />
            </Form.Item>
          </Col>
          <Col span={24}>
            <Form.Item label="Mô tả" name="description" rules={[{ required: true }]}>
              <Input.TextArea rows={2} />
            </Form.Item>
          </Col>
        </Row>

        <h3>Thông tin xử lý</h3>

        <Row gutter={16}>
          <Col span={12}>
            <Form.Item noStyle shouldUpdate={(prev, curr) => prev.approverId !== curr.approverId}>
              {({ getFieldValue }) => (
                <Form.Item label="Quy trình" name="idWorkflowTemplate">
                  <Select
                    placeholder="Chọn quy trình"
                    loading={LoadingListWorkflowTemplate}
                    allowClear
                    disabled={!!getFieldValue("approverId")}
                  >
                    {ListWorkflowTemplate?.listPayload?.map((item: WorkflowTemplateDTO) => (
                      <Select.Option key={item.id} value={item.id}>
                        {item.workflowName}
                      </Select.Option>
                    ))}
                  </Select>
                </Form.Item>
              )}
            </Form.Item>
          </Col>

          <Col span={12}>
            <Form.Item noStyle shouldUpdate={(prev, curr) => prev.idWorkflowTemplate !== curr.idWorkflowTemplate}>
              {({ getFieldValue }) => (
                <Form.Item label="Người phê duyệt" name="approverId">
                  <Select
                    placeholder="Chọn người phê duyệt"
                    loading={LoadingListUser}
                    allowClear
                    disabled={!!getFieldValue("idWorkflowTemplate")}
                  >
                    {ListUser?.listPayload?.map((item: UserDTO) => (
                      <Select.Option key={item.id} value={item.id}>
                        {item.fullName}
                      </Select.Option>
                    ))}
                  </Select>
                </Form.Item>
              )}
            </Form.Item>
          </Col>
        </Row>

        <h3>Tài liệu đính kèm</h3>
        <Row gutter={16}>
          <Col span={24}>
            <Form.Item label="Tệp đính kèm">
              <Upload.Dragger
                action={undefined}
                beforeUpload={beforeUpload}
                fileList={attachments}
                onChange={handleUploadChange}
                onRemove={handleRemove}
                onDownload={handleDownload}
                onPreview={handleDownload}
              >
                <p className="ant-upload-drag-icon">
                  <FileOutlined />
                </p>
                <p className="ant-upload-text">Kéo & thả hoặc click để tải tệp đính kèm</p>
              </Upload.Dragger>
            </Form.Item>
          </Col>
        </Row>

        <Form.Item style={{ textAlign: "right" }}>
          <Space>
            <Button htmlType="button" onClick={() => setVisible(false)} icon={<CloseOutlined />}>
              Đóng
            </Button>
            <Button danger htmlType="reset" icon={<RetweetOutlined />}>
              Xóa
            </Button>
            <Button type="primary" htmlType="submit" icon={<CheckCircleOutlined />}>
              Lưu
            </Button>
          </Space>
        </Form.Item>
      </Form>
    </Spin>
  );
}
