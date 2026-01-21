import { CheckOutlined, CloseOutlined, PlusOutlined } from "@ant-design/icons";
import WithErrorBoundaryCustom from "@units/errorBounDary/WithErrorBoundaryCustom";
import { Button, Col, Form, Input, Row, Space } from "antd";
import { useEffect } from "react";
import { useInsertProfileMutation, useUpdateProfileMutation } from "~/API/services/Profile.service";
import { HandleError } from "~/package/admin/components";

interface IProps {
  id?: string;
  setVisible: (v: boolean) => void;
  Profile?: any;
}
function _NewAndUpdateProfile(props: IProps) {
  const { id, setVisible, Profile } = props;
  const [form] = Form.useForm();
  const [insertProfile, { isLoading: loadingInsert }] = useInsertProfileMutation();
  const [updateProfile, { isLoading: loadingUpdate }] = useUpdateProfileMutation();

  useEffect(() => {
    if (id && Profile) {
      form.setFieldsValue(Profile);
    } else {
      form.resetFields();
    }
  }, [id, Profile, form]);

  const onFinish = async (payload: any) => {
    try {
      if (id) {
        const res = await updateProfile({
          id,
          Profile: {
            ...payload
          }
        }).unwrap();

        if (res.success) {
          setVisible(false);
        } else {
          form.setFieldsValue(Profile);
        }
      } else {
        const res = await insertProfile(payload).unwrap();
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
          <Form.Item name="name" label="Tên hồ sơ" rules={[{ required: true, message: "Vui lòng nhập tên hồ sơ" }]}>
            <Input placeholder="Nhập tên hồ sơ" />
          </Form.Item>
        </Col>
        <Col span={24}>
          <Form.Item name="code" label="Mã" rules={[{ required: true, message: "Vui lòng nhập mã" }]}>
            <Input placeholder="Nhập mã" />
          </Form.Item>
        </Col>
        <Col span={24}>
          <Form.Item name="description" label="Mô tả" rules={[{ required: true, message: "Vui lòng nhập mô tả" }]}>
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
export const NewAndUpdateProfile = WithErrorBoundaryCustom(_NewAndUpdateProfile);
