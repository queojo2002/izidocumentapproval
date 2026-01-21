import { CheckOutlined, CloseOutlined } from "@ant-design/icons";
import { Button, Col, Form, Input, Modal, Row, Space } from "antd";
import { useEffect } from "react";
import { CategoryItemDTO } from "~/models/CategoryItemDTO";

interface Props {
  open: boolean;
  onCancel: () => void;
  onFinish: (values: any) => void;
  loading: boolean;
  editingItem?: CategoryItemDTO | null;
  code?: string;
}

export function CategoryItemFormModal({ open, onCancel, onFinish, loading, editingItem, code }: Props) {
  const [form] = Form.useForm();

  useEffect(() => {
    if (open) {
      if (editingItem) {
        form.setFieldsValue(editingItem);
      } else {
        form.resetFields();
      }
    }
  }, [open, editingItem, form]);

  return (
    <Modal
      open={open}
      onCancel={() => {
        form.resetFields();
        onCancel();
      }}
      title={editingItem ? "Cập nhật dữ liệu" : "Thêm dữ liệu"}
      footer={null}
      destroyOnClose
    >
      <Form layout="vertical" form={form} onFinish={onFinish}>
        <Row gutter={16}>
          <Col span={24}>
            <Form.Item
              name="name"
              label="Tên hiển thị"
              rules={[{ required: true, message: "Vui lòng nhập Tên hiển thị" }]}
            >
              <Input placeholder="Nhập Tên hiển thị" />
            </Form.Item>
          </Col>
          <Col span={24}>
            <Form.Item name="value" label="Giá trị" rules={[{ required: true, message: "Vui lòng nhập giá trị" }]}>
              <Input placeholder="Nhập giá trị" />
            </Form.Item>
          </Col>
          <Col span={24}>
            <Form.Item>
              <Space style={{ float: "right" }}>
                <Button
                  icon={<CloseOutlined />}
                  htmlType="reset"
                  onClick={() => {
                    form.resetFields();
                    onCancel();
                  }}
                >
                  Hủy
                </Button>
                <Button icon={<CheckOutlined />} type="primary" htmlType="submit" loading={loading}>
                  {editingItem ? "Cập nhật" : "Thêm mới"}
                </Button>
              </Space>
            </Form.Item>
          </Col>
        </Row>
      </Form>
    </Modal>
  );
}
