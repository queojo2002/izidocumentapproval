import { CloseOutlined, PlusOutlined } from "@ant-design/icons";
import WithErrorBoundaryCustom from "@units/errorBounDary/WithErrorBoundaryCustom";
import { Button, Col, Divider, Form, Input, Row, Space, Spin } from "antd";
import { useInsertPartnerMutation } from "~/API/services/Partner.service";
import { HandleError } from "~/package/admin/components";

interface IProps {
  setVisible: (v: boolean) => void;
  onAdded?: (newPartner: any) => void;
}

function _NewReceivingPlace(props: IProps) {
  const { setVisible, onAdded } = props;
  const [form] = Form.useForm();
  const [insertPartner, { isLoading: LoadingInsertPartner }] = useInsertPartnerMutation();

  const onFinish = async (payload: any) => {
    try {
      const res = await insertPartner({
        Partner: {
          ...payload,
          status: true
        }
      }).unwrap();
      if (res.success) {
        onAdded?.(res?.payload);
        form.resetFields();

        setVisible(false);
      }
    } catch (error: any) {
      await HandleError(error);
    }
  };

  return (
    <Spin spinning={LoadingInsertPartner}>
      <Form layout="horizontal" form={form} onFinish={onFinish} labelCol={{ span: 6 }} labelAlign="left">
        <Row gutter={16}>
          <Col span={24}>
            <Form.Item
              name="name"
              label="Tên đối tác"
              rules={[
                { required: true, message: "Vui lòng nhập tên đối tác" },
                { max: 255, message: "Tên đối tác không được vượt quá 255 ký tự" }
              ]}
            >
              <Input placeholder="Nhập tên đối tác" maxLength={255} />
            </Form.Item>
          </Col>

          <Col span={24}>
            <Form.Item name="address" label="Địa chỉ">
              <Input.TextArea rows={4} placeholder="Nhập địa chỉ" maxLength={500} />
            </Form.Item>
          </Col>

          <Col span={24}>
            <Form.Item name="email" label="Email" rules={[{ type: "email", message: "Email không hợp lệ" }]}>
              <Input placeholder="Nhập email" maxLength={255} />
            </Form.Item>
          </Col>

          <Col span={24}>
            <Form.Item name="phoneNumber" label="Số điện thoại">
              <Input placeholder="Nhập số điện thoại" maxLength={50} />
            </Form.Item>
          </Col>

          <Divider />

          <Col span={24}>
            <Form.Item>
              <Space style={{ float: "right" }}>
                <Button onClick={() => setVisible(false)} icon={<CloseOutlined />}>
                  Hủy
                </Button>
                <Button type="primary" htmlType="submit" icon={<PlusOutlined />}>
                  {"Thêm mới"}
                </Button>
              </Space>
            </Form.Item>
          </Col>
        </Row>
      </Form>
    </Spin>
  );
}
export const NewReceivingPlace = WithErrorBoundaryCustom(_NewReceivingPlace);
