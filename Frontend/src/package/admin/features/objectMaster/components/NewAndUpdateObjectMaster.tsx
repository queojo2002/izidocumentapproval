import { CheckOutlined, CloseOutlined, PlusOutlined } from "@ant-design/icons";
import WithErrorBoundaryCustom from "@units/errorBounDary/WithErrorBoundaryCustom";
import { Button, Col, Form, Input, Row, Space } from "antd";
import { useEffect } from "react";
import { useInsertObjectMasterMutation, useUpdateObjectMasterMutation } from "~/API/services/ObjectMaster.service";
import { HandleError } from "~/package/admin/components";

interface IProps {
  id?: string;
  setVisible: (v: boolean) => void;
  ObjectMaster?: any;
}
function _NewAndUpdateObjectMaster(props: IProps) {
  const { id, setVisible, ObjectMaster } = props;
  const [form] = Form.useForm();
  const [insertObjectMaster, { isLoading: loadingInsert }] = useInsertObjectMasterMutation();
  const [updateObjectMaster, { isLoading: loadingUpdate }] = useUpdateObjectMasterMutation();

  useEffect(() => {
    if (id && ObjectMaster) {
      form.setFieldsValue(ObjectMaster);
    } else {
      form.resetFields();
    }
  }, [id, ObjectMaster, form]);

  const onFinish = async (payload: any) => {
    try {
      if (id) {
        const res = await updateObjectMaster({
          id,
          ObjectMaster: {
            ...payload
          }
        }).unwrap();

        if (res.success) {
          setVisible(false);
        } else {
          form.setFieldsValue(ObjectMaster);
        }
      } else {
        const res = await insertObjectMaster(payload).unwrap();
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
export const NewAndUpdateObjectMaster = WithErrorBoundaryCustom(_NewAndUpdateObjectMaster);
