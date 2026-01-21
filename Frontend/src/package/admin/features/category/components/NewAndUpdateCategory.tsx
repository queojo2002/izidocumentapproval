import { CheckOutlined, CloseOutlined, PlusOutlined } from "@ant-design/icons";
import { Button, Col, Form, Input, Row, Select, Space } from "antd";
import { useEffect } from "react";
import { useInsertCategoryMutation, useUpdateCategoryMutation } from "~/API/services/Category.service";
import { HandleError } from "~/package/admin/components";

interface IProps {
  id?: string;
  setVisible: (v: boolean) => void;
  category?: any;
}

export function NewAndUpdateCategory(props: IProps) {
  const { id, setVisible, category } = props;
  const [form] = Form.useForm();
  const [insertCategory, { isLoading: loadingInsert }] = useInsertCategoryMutation();
  const [updateCategory, { isLoading: loadingUpdate }] = useUpdateCategoryMutation();

  useEffect(() => {
    if (id && category) {
      form.setFieldsValue(category);
    } else {
      form.resetFields();
    }
  }, [id, category, form]);

  const onFinish = async (payload: any) => {
    try {
      if (id) {
        const res = await updateCategory({
          id,
          category: {
            ...payload
          }
        }).unwrap();

        if (res.success) {
          setVisible(false);
        } else {
          form.setFieldsValue(category);
        }
      } else {
        const res = await insertCategory(payload).unwrap();
        if (res.success) {
          form.resetFields();
          setVisible(false);
        }
      }
    } catch (error: any) {
      await HandleError(error);
    }
  };

  return (
    <Form layout="vertical" form={form} onFinish={onFinish} initialValues={{ status: 1 }}>
      <Row gutter={16}>
        <Col span={24}>
          <Form.Item
            name="categoryName"
            label="Tên danh mục"
            rules={[{ required: true, message: "Vui lòng nhập tên danh mục" }]}
          >
            <Input placeholder="Nhập tên danh mục" />
          </Form.Item>
        </Col>
        <Col span={24}>
          <Form.Item name="description" label="Mô tả">
            <Input.TextArea rows={3} placeholder="Nhập mô tả" />
          </Form.Item>
        </Col>
        <Col span={24}>
          <Form.Item name="status" label="Trạng thái" initialValue={1}>
            <Select>
              <Select.Option value={1}>Hoạt động</Select.Option>
              <Select.Option value={0}>Khóa</Select.Option>
            </Select>
          </Form.Item>
        </Col>
        <Col span={24}>
          <Form.Item>
            <Space style={{ float: "right" }}>
              <Button htmlType="reset" onClick={() => setVisible(false)} icon={<CloseOutlined />}>
                Hủy
              </Button>
              <Button
                type="primary"
                htmlType="submit"
                loading={loadingInsert || loadingUpdate}
                icon={id ? <CheckOutlined /> : <PlusOutlined />}
              >
                {id ? "Cập nhật" : "Thêm mới"}
              </Button>
            </Space>
          </Form.Item>
        </Col>
      </Row>
    </Form>
  );
}
