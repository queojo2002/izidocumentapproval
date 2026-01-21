import { CheckOutlined, CloseOutlined, PlusOutlined } from "@ant-design/icons";
import WithErrorBoundaryCustom from "@units/errorBounDary/WithErrorBoundaryCustom";
import { Button, Checkbox, Col, Form, Input, Row, Space } from "antd";
import { useEffect } from "react";
import { useInsertStatusMutation, useUpdateStatusMutation } from "~/API/services/Status.service";
import { HandleError } from "~/package/admin/components";

interface IProps {
  id?: string;
  setVisible: (v: boolean) => void;
  Status?: any;
}
function _NewAndUpdateStatus(props: IProps) {
  const { id, setVisible, Status } = props;
  const [form] = Form.useForm();
  const [insertStatus, { isLoading: loadingInsert }] = useInsertStatusMutation();
  const [updateStatus, { isLoading: loadingUpdate }] = useUpdateStatusMutation();

  useEffect(() => {
    if (id && Status) {
      form.setFieldsValue(Status);
    } else {
      form.resetFields();
    }
  }, [id, Status, form]);

  const onFinish = async (payload: any) => {
    try {
      if (id) {
        const res = await updateStatus({
          id,
          Status: {
            ...payload
          }
        }).unwrap();

        if (res.success) {
          setVisible(false);
        } else {
          form.setFieldsValue(Status);
        }
      } else {
        const res = await insertStatus(payload).unwrap();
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
          <Form.Item name="isWorkflow" valuePropName="checked">
            <Checkbox>Là quy trình</Checkbox>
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
export const NewAndUpdateStatus = WithErrorBoundaryCustom(_NewAndUpdateStatus);
