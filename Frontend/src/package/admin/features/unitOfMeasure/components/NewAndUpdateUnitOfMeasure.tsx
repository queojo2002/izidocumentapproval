import { CheckOutlined, CloseOutlined, PlusOutlined } from "@ant-design/icons";
import WithErrorBoundaryCustom from "@units/errorBounDary/WithErrorBoundaryCustom";
import { Button, Col, Form, Input, Row, Space } from "antd";
import { useEffect } from "react";
import { useInsertUnitOfMeasureMutation, useUpdateUnitOfMeasureMutation } from "~/API/services/UnitOfMeasure.service";
import { HandleError } from "~/package/admin/components";

interface IProps {
  id?: string;
  setVisible: (v: boolean) => void;
  UnitOfMeasure?: any;
}
function _NewAndUpdateUnitOfMeasure(props: IProps) {
  const { id, setVisible, UnitOfMeasure } = props;
  const [form] = Form.useForm();
  const [insertUnitOfMeasure, { isLoading: loadingInsert }] = useInsertUnitOfMeasureMutation();
  const [updateUnitOfMeasure, { isLoading: loadingUpdate }] = useUpdateUnitOfMeasureMutation();

  useEffect(() => {
    if (id && UnitOfMeasure) {
      form.setFieldsValue(UnitOfMeasure);
    } else {
      form.resetFields();
    }
  }, [id, UnitOfMeasure, form]);

  const onFinish = async (payload: any) => {
    try {
      if (id) {
        const res = await updateUnitOfMeasure({
          id,
          UnitOfMeasure: {
            ...payload
          }
        }).unwrap();

        if (res.success) {
          setVisible(false);
        } else {
          form.setFieldsValue(UnitOfMeasure);
        }
      } else {
        const res = await insertUnitOfMeasure(payload).unwrap();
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
          <Form.Item name="code" label="Mã" rules={[{ required: true, message: "Vui lòng nhập mã" }]}>
            <Input placeholder="Nhập mã" />
          </Form.Item>
        </Col>
        <Col span={24}>
          <Form.Item name="name" label="Tên" rules={[{ required: true, message: "Vui lòng nhập mã" }]}>
            <Input placeholder="Nhập tên" />
          </Form.Item>
        </Col>
        <Col span={24}>
          <Form.Item name="description" label="Mô tả">
            <Input.TextArea rows={3} placeholder="Nhập mô tả" />
          </Form.Item>
        </Col>
        <Col span={24}>
          <Form.Item>
            <Space style={{ float: "right" }}>
              <Button onClick={() => setVisible(false)} icon={<CloseOutlined />}>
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
export const NewAndUpdateUnitOfMeasure = WithErrorBoundaryCustom(_NewAndUpdateUnitOfMeasure);
