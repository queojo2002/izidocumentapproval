import { CheckOutlined, CloseOutlined, PlusOutlined } from "@ant-design/icons";
import WithErrorBoundaryCustom from "@units/errorBounDary/WithErrorBoundaryCustom";
import { Button, Col, Form, Input, InputNumber, Row, Space } from "antd";
import { useEffect } from "react";
import { useInsertVatRateMutation, useUpdateVatRateMutation } from "~/API/services/VatRate.service";
import { HandleError } from "~/package/admin/components";

interface IProps {
  id?: string;
  setVisible: (v: boolean) => void;
  VatRate?: any;
}
function _NewAndUpdateVatRate(props: IProps) {
  const { id, setVisible, VatRate } = props;
  const [form] = Form.useForm();
  const [insertVatRate, { isLoading: loadingInsert }] = useInsertVatRateMutation();
  const [updateVatRate, { isLoading: loadingUpdate }] = useUpdateVatRateMutation();

  useEffect(() => {
    if (id && VatRate) {
      form.setFieldsValue(VatRate);
    } else {
      form.resetFields();
    }
  }, [id, VatRate, form]);

  const onFinish = async (payload: any) => {
    try {
      if (id) {
        const res = await updateVatRate({
          id,
          VatRate: {
            ...payload
          }
        }).unwrap();

        if (res.success) {
          setVisible(false);
        } else {
          form.setFieldsValue(VatRate);
        }
      } else {
        const res = await insertVatRate(payload).unwrap();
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
          <Form.Item name="rate" label="Tỷ lệ" rules={[{ required: true, message: "Vui lòng nhập tỷ lệ" }]}>
            <InputNumber placeholder="Nhập tỷ lệ" min={0} max={100} style={{ width: "100%" }} />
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
export const NewAndUpdateVatRate = WithErrorBoundaryCustom(_NewAndUpdateVatRate);
