import { SaveOutlined, UploadOutlined } from "@ant-design/icons";
import { Alert, Button, Card, Col, Form, message, Space, Tag, Typography, Upload } from "antd";
import React, { useEffect, useState } from "react";
import { useGetPrintFileByIdQuery, useInsertPrintFileMutation } from "~/API/services/App.service";
import { useGetAppFieldByAppIdQuery } from "~/API/services/AppField.service";
import { useAttachmentActions } from "~/hooks/useAttachmentActions";
import { HandleError } from "~/package/admin/components";
import { mapAttachmentToUploadFile, uploadPrintFiles } from "~/units/helpers";
const { Text } = Typography;

export interface PrinterAppProps {
  id?: string;
  setVisible: (value: boolean) => void;
}

const PrinterApp: React.FC<PrinterAppProps> = ({ id, setVisible }) => {
  const [form] = Form.useForm();
  const [loading] = useState(false);
  const { attachments, setAttachments, handleUploadChange, handleRemove, beforeUpload, handlePrintDownload } =
    useAttachmentActions(100);
  const { data: fields } = useGetAppFieldByAppIdQuery({ appId: id! }, { skip: !id });
  const { data: PrintFiles } = useGetPrintFileByIdQuery({ appId: id! }, { skip: !id });
  const [newPrintFile] = useInsertPrintFileMutation();
  const detailFields = fields?.listPayload?.filter((f) => f.appIdDetails !== null);

  const isHidden =
    fields && fields?.listPayload && fields?.listPayload?.filter((x) => x.appIdDetails === null)?.length === 0;
  const isHiddenDetail = detailFields && detailFields?.length === 0;

  const onFinish = async (values: any) => {
    try {
      let listAttachmentId: string[] = [];
      values.appId = id;

      if (attachments.length > 0) {
        const uploadResult = await uploadPrintFiles(attachments.filter((item: any) => item.originFileObj));

        listAttachmentId = uploadResult?.listPayload?.map((item: any) => item.id);
        const listAttachmentIdOld = attachments
          .filter((item: any) => item.id && !item.originFileObj)
          .map((item: any) => item.id);

        values.attachmentFileIds = [...listAttachmentId, ...listAttachmentIdOld];
      } else {
        values.attachmentFileIds = [];
      }
      const res = await newPrintFile({ PrintAttachmentMappings: values }).unwrap();
      if (res.success) {
        message.success("Lưu mẫu in thành công");
        setVisible(false);
      }
    } catch (error: any) {
      await HandleError(error);
    }
  };

  useEffect(() => {
    if (PrintFiles?.listPayload) {
      const mappedFiles = mapAttachmentToUploadFile(
        PrintFiles?.listPayload?.map((item: any) => {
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
  }, [PrintFiles, form]);

  return (
    <Form form={form} layout="vertical" onFinish={onFinish}>
      <Space direction="vertical" style={{ width: "100%" }} size="large">
        {isHidden && (
          <>
            <Alert message="Chưa có trường dữ liệu chung" type="warning" showIcon />
          </>
        )}
        <Alert
          message={<div style={{ fontWeight: 600, marginBottom: 8 }}> Lưu ý click vào trường dữ liệu để copy</div>}
          type="info"
          style={{
            marginBottom: 16,
            fontSize: 14,
            borderRadius: 6,
            boxShadow: "0 2px 4px rgba(0,0,0,0.05)"
          }}
        />
        <Text strong>
          Logo công ty:{" "}
          <Space>
            <Tag
              color="blue"
              style={{ cursor: "pointer" }}
              onClick={() => {
                navigator.clipboard.writeText(`{${"LogoCompany"}}`);
                message.success(`Đã copy {${"LogoCompany"}}`);
              }}
            >
              {"Logo công ty"}
            </Tag>
          </Space>
        </Text>
        <Text strong>
          Tên công ty:{" "}
          <Space>
            <Tag
              color="blue"
              style={{ cursor: "pointer" }}
              onClick={() => {
                navigator.clipboard.writeText(`{${"CompanyName"}}`);
                message.success(`Đã copy {${"CompanyName"}}`);
              }}
            >
              {"Tên công ty"}
            </Tag>
          </Space>
        </Text>
        <Text strong>
          Tên người tạo:{" "}
          <Tag
            color="blue"
            style={{ cursor: "pointer" }}
            onClick={() => {
              navigator.clipboard.writeText(`{${"UserName"}}`);
              message.success(`Đã copy {${"UserName"}}`);
            }}
          >
            {"Tên người tạo"}
          </Tag>
        </Text>
        <Text strong>
          Tên phòng ban:{" "}
          <Tag
            color="blue"
            style={{ cursor: "pointer" }}
            onClick={() => {
              navigator.clipboard.writeText(`{${"UnitName"}}`);
              message.success(`Đã copy {${"UnitName"}}`);
            }}
          >
            {"Tên phòng ban"}
          </Tag>
        </Text>
        <div>
          {!isHidden && (
            <>
              <Text strong>Danh sách trường dữ liệu: </Text>
              <Card size="small" style={{ marginTop: 8, maxHeight: 200, overflowY: "auto" }}>
                <Space wrap>
                  {fields?.listPayload
                    ?.filter((x) => x.appIdDetails === null)
                    .map((f) => (
                      <Tag
                        key={f.key}
                        color="blue"
                        style={{ cursor: "pointer" }}
                        onClick={() => {
                          navigator.clipboard.writeText(`{${f.key}}`);
                          message.success(`Đã copy {${f.key}}`);
                        }}
                      >
                        {f.name}
                      </Tag>
                    ))}
                </Space>
              </Card>
            </>
          )}
        </div>

        {!isHiddenDetail && (
          <>
            <Text strong>Danh sách trường dữ liệu chi tiết:</Text>
            <Card size="small" style={{ marginTop: 8, maxHeight: 300, overflowY: "auto" }}>
              <Space direction="vertical" style={{ width: "100%" }}>
                {detailFields?.map((parent) => (
                  <div key={parent.id}>
                    <Tag
                      key={parent.key}
                      color="green"
                      style={{ cursor: "pointer" }}
                      onClick={() => {
                        navigator.clipboard.writeText(`{${parent.key}}`);
                        message.success(`Đã copy {${parent.key}}`);
                      }}
                    >
                      {"(Danh sách) " + parent.name}
                    </Tag>
                    {":  "}
                    <Space wrap style={{ marginTop: 6 }}>
                      {parent.appFieldsDetails?.map((child) => (
                        <Tag
                          key={child.key}
                          color="blue"
                          style={{ cursor: "pointer" }}
                          onClick={() => {
                            navigator.clipboard.writeText(`{${child.key}}`);
                            message.success(`Đã copy {${child.key}}`);
                          }}
                        >
                          {child.name}
                        </Tag>
                      ))}
                    </Space>
                  </div>
                ))}
              </Space>
            </Card>
          </>
        )}

        <Col span={24} hidden={isHidden}>
          <Form.Item label={"Mẫu in (file .docx)"} name="file">
            <Upload
              action={undefined}
              beforeUpload={beforeUpload}
              fileList={attachments}
              onChange={handleUploadChange}
              onRemove={handleRemove}
              onDownload={handlePrintDownload}
              onPreview={handlePrintDownload}
            >
              <Button>
                <UploadOutlined /> Chọn file Word
              </Button>
            </Upload>
          </Form.Item>
        </Col>
        <Space style={{ justifyContent: "flex-end", width: "100%" }}>
          <Button
            type="primary"
            htmlType="submit"
            icon={<SaveOutlined />}
            loading={loading}
            hidden={!attachments.length}
          >
            Lưu mẫu in
          </Button>
        </Space>
      </Space>
    </Form>
  );
};

export default PrinterApp;
