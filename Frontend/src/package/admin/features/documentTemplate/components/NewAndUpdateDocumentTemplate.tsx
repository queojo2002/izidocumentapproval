import { CheckOutlined, CloseOutlined, FileOutlined, PlusOutlined } from "@ant-design/icons";
import { Button, Col, Form, Input, Row, Space, Spin, Upload } from "antd";
import { useEffect, useState } from "react";
import { useTranslation } from "react-i18next";
import {
  useGetDocumentTemplateDataByIdQuery,
  useInsertDocumentTemplateDataMutation,
  useUpdateDocumentTemplateDataMutation
} from "~/API/services/DocumentTemplateData.service";
import { useAttachmentActions } from "~/hooks/useAttachmentActions";
import { HandleError } from "~/package/admin/components";
import { mapAttachmentToUploadFile, uploadFiles } from "~/units/helpers";
interface IProps {
  id?: string;
  setVisible: (v: boolean) => void;
  refetchDocumentStorageStatistics: () => void;
}

export function NewAndUpdateDocumentTemplate(props: IProps) {
  const { t } = useTranslation();
  const { id, setVisible, refetchDocumentStorageStatistics } = props;

  const [form] = Form.useForm();
  const [isUploading, setIsUploading] = useState<boolean>(false);

  const { attachments, setAttachments, handleUploadChange, handleRemove, beforeUpload, handleDownload } =
    useAttachmentActions(100, false);

  const [insertDocumentTemplateData, { isLoading: LoadingInsertDocumentTemplateData }] =
    useInsertDocumentTemplateDataMutation();
  const [updateDocumentTemplateData, { isLoading: LoadingUpdateDocumentTemplateData }] =
    useUpdateDocumentTemplateDataMutation();

  const {
    data: DocumentTemplateData,
    isLoading: LoadingDocumentTemplateData,
    refetch: refetchDocumentTemplateData
  } = useGetDocumentTemplateDataByIdQuery({ id: id! }, { skip: !id });

  const onFinish = async (payload: any) => {
    try {
      setIsUploading(true);

      if (id) {
        payload.id = id;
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

      if (id) {
        const res = await updateDocumentTemplateData(payload as any).unwrap();

        if (res.success) {
          await refetchDocumentStorageStatistics();
          await refetchDocumentTemplateData();
          setVisible(false);
        } else {
          form.setFieldsValue(DocumentTemplateData?.payload);

          const attachmentFile = DocumentTemplateData?.payload?.attachmentFile;

          const file = {
            ...attachmentFile,
            id: attachmentFile.id,
            uid: attachmentFile.id,
            attachmentFileId: attachmentFile.id
          };

          setAttachments([...mapAttachmentToUploadFile([file])]);
        }
      } else {
        const res = await insertDocumentTemplateData(payload as any).unwrap();
        if (res.success) {
          await refetchDocumentStorageStatistics();
          form.resetFields();
          setAttachments([]);
          setIsUploading(false);
          setVisible(false);
        }
      }
    } catch (error: any) {
      await HandleError(error);
    } finally {
      await refetchDocumentStorageStatistics();
      await refetchDocumentTemplateData();
      setIsUploading(false);
    }
  };

  useEffect(() => {
    if (id && DocumentTemplateData) {
      form.setFieldsValue(DocumentTemplateData?.payload);

      if (DocumentTemplateData?.payload?.attachmentFile) {
        const attachmentFile = DocumentTemplateData?.payload?.attachmentFile;

        const file = {
          ...attachmentFile,
          id: attachmentFile.id,
          uid: attachmentFile.id,
          attachmentFileId: attachmentFile.id
        };

        setAttachments([...mapAttachmentToUploadFile([file])]);
      } else {
        setAttachments([]);
      }
    } else {
      form.resetFields();
      setAttachments([]);
    }
  }, [id, DocumentTemplateData, form]);

  return (
    <Spin
      spinning={
        LoadingDocumentTemplateData ||
        LoadingUpdateDocumentTemplateData ||
        LoadingInsertDocumentTemplateData ||
        isUploading
      }
    >
      <Form layout="vertical" form={form} onFinish={onFinish} initialValues={{ status: 1 }}>
        <Row gutter={16}>
          <Col span={24}>
            <Form.Item
              name="name"
              label={t("Document-Storage-Statistics.name")}
              rules={[{ required: true, message: "Vui lòng nhập tên tài liệu mẫu" }]}
            >
              <Input placeholder="Nhập tên tài liệu mẫu" />
            </Form.Item>
          </Col>
          <Col span={24}>
            <Form.Item name="description" label="Mô tả">
              <Input.TextArea rows={3} placeholder="Nhập mô tả" />
            </Form.Item>
          </Col>
          <Col span={24}>
            <Form.Item label="Tải tài liệu" rules={[{ required: true, message: "Vui lòng tải tài liệu" }]}>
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
          <Col span={24}>
            <Form.Item>
              <Space style={{ float: "right" }}>
                <Button onClick={() => setVisible(false)} icon={<CloseOutlined />}>
                  Hủy
                </Button>
                <Button type="primary" htmlType="submit" icon={id ? <CheckOutlined /> : <PlusOutlined />}>
                  {id ? "Cập nhật" : "Thêm mới"}
                </Button>
              </Space>
            </Form.Item>
          </Col>
        </Row>
      </Form>
    </Spin>
  );
}
