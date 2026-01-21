import { SaveOutlined } from "@ant-design/icons";
import { Button, Card, Col, Form, Input, Row, Select, Space, Spin } from "antd";
import TextArea from "antd/es/input/TextArea";
import { useState } from "react";
import { useGetListEmailTemplateQuery, useUpdateEmailTemplateMutation } from "~/API/services/EmailTemplate.service";
import { EmailTemplatesDTO } from "~/models/EmailTemplatesDTO";
import { HandleError, MyEditor } from "~/package/admin/components";
import WithErrorBoundaryCustom from "~/units/errorBounDary/WithErrorBoundaryCustom";

const { Option } = Select;

const EMAIL_TEMPLATE_DESCRIPTION: Record<string, string> = {
  "{{ReceiverName}}": "Tên người nhận",
  "{{SenderName}}": "Tên người gửi",
  "{{NextApprover}}": "Tên của người duyệt kế tiếp",
  "{{AppName}}": "Tên của ứng dụng",
  "{{ItemCode}}": "Mã phiếu",
  "{{ItemTitle}}": "Tiêu đề phiếu",
  "{{Message}}": "Nội dung mô tả",
  "{{LinkToSystem}}": "Đường dẫn của phiếu"
};

const formatEmailTemplateDescription = (template: Record<string, string>): string => {
  return Object.entries(template)
    .map(([key, value]) => `${key}: ${value}`)
    .join("\n");
};

const _SettingEmailTemplates = () => {
  const [form] = Form.useForm();
  const [form2] = Form.useForm();
  const [selectedTemplate, setSelectedTemplate] = useState<string>("");
  const [initEmailContent, setInitEmailContent] = useState<string>("");
  const [emailContent, setEmailContent] = useState<string>("");

  const {
    data: EmailTemplates,
    isLoading: LoadingEmailTemplates,
    isFetching: FetchingEmailTemplates,
    refetch: RefetchEmailTemplates
  } = useGetListEmailTemplateQuery({ pageSize: 0, pageNumber: 0 });

  const [updateEmailTemplate, { isLoading: LoadingUpdateEmailTemplate }] = useUpdateEmailTemplateMutation();

  const handleTemplateChange = (value: string) => {
    const template = EmailTemplates?.listPayload?.find((template: EmailTemplatesDTO) => template.id === value);

    if (template) {
      setInitEmailContent(template.bodyHTML);
      setEmailContent(template.bodyHTML);
      setSelectedTemplate(value);
      form.setFieldsValue({
        subject: template.subject,
        description: template.templateDescription
      });
    }
  };

  const handleContentChange = (html: string) => {
    setEmailContent(html);
  };

  const onFinish = async (values: any) => {
    try {
      const payload = {
        ...values,
        bodyHTML: emailContent
      };

      const res = await updateEmailTemplate({ EmailTemplate: payload }).unwrap();

      if (res.success) {
        form.resetFields();
        setSelectedTemplate("");
        setInitEmailContent("");
        setEmailContent("");
      }
    } catch (error: any) {
      await HandleError(error);
    } finally {
      RefetchEmailTemplates();
    }
  };

  return (
    <Spin spinning={LoadingEmailTemplates || FetchingEmailTemplates || LoadingUpdateEmailTemplate}>
      <Row gutter={16} style={{ height: "100%" }}>
        <Col span={12}>
          <Form
            layout="vertical"
            form={form}
            onFinish={onFinish}
            initialValues={{
              description: formatEmailTemplateDescription(EMAIL_TEMPLATE_DESCRIPTION)
            }}
          >
            <Card>
              <Form.Item
                name="id"
                label="Chọn mẫu cần cấu hình"
                rules={[{ required: true, message: "Vui lòng chọn mẫu cần cấu hình" }]}
              >
                <Select
                  allowClear
                  placeholder="Chọn mẫu cần cấu hình"
                  value={selectedTemplate}
                  onChange={handleTemplateChange}
                >
                  {EmailTemplates?.listPayload?.map((template: EmailTemplatesDTO) => (
                    <Option key={template.id} value={template.id}>
                      {template.templateName}
                    </Option>
                  ))}
                </Select>
              </Form.Item>

              <Form.Item name="subject" label="Tiêu đề" rules={[{ required: true, message: "Vui lòng nhập tiêu đề" }]}>
                <Input placeholder="Nhập tiêu đề" />
              </Form.Item>

              <Form.Item label="Nội dung">
                <MyEditor setHtmlContent={handleContentChange} language="en" initHtmlContent={initEmailContent} />
              </Form.Item>
            </Card>

            <Form.Item style={{ float: "right", marginTop: 16 }}>
              <Space>
                {/* <Button type="default" htmlType="button" icon={<RetweetOutlined />}>
                  Khôi phục mặc định
                </Button>
                <Button
                  type="primary"
                  htmlType="button"
                  icon={<SendOutlined />}
                  style={{ backgroundColor: "#13c2c2", borderColor: "#13c2c2" }}
                >
                  Gửi thử nghiệm
                </Button> */}
                <Button type="primary" htmlType="submit" icon={<SaveOutlined />}>
                  Lưu thay đổi
                </Button>
              </Space>
            </Form.Item>
          </Form>
        </Col>

        <Col span={12}>
          <Card>
            <Form
              layout="vertical"
              form={form2}
              initialValues={{ description: formatEmailTemplateDescription(EMAIL_TEMPLATE_DESCRIPTION) }}
            >
              <Form.Item name="description" label="Mô tả các tham số cần thiết">
                <TextArea rows={8} readOnly />
              </Form.Item>
              <Form.Item name="preview" label="Xem trước">
                <div
                  style={{
                    border: "1px solid #d9d9d9",
                    borderRadius: "4px",
                    padding: "16px",
                    minHeight: "100%",
                    backgroundColor: "#fff"
                  }}
                  dangerouslySetInnerHTML={{
                    __html: emailContent || "<p>Chọn mẫu email và chỉnh sửa để xem trước</p>"
                  }}
                />
              </Form.Item>
            </Form>
          </Card>
        </Col>
      </Row>
    </Spin>
  );
};

export const SettingEmailTemplates = WithErrorBoundaryCustom(_SettingEmailTemplates);
