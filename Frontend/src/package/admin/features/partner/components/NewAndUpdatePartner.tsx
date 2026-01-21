import { CheckOutlined, CloseOutlined, PlusOutlined } from "@ant-design/icons";
import WithErrorBoundaryCustom from "@units/errorBounDary/WithErrorBoundaryCustom";
import { Button, Col, Divider, Form, Input, Row, Space, Spin, Switch } from "antd";
import { useEffect } from "react";
import {
  useGetPartnerByIdQuery,
  useInsertPartnerMutation,
  useUpdatePartnerMutation
} from "~/API/services/Partner.service";
import { HandleError } from "~/package/admin/components";

interface IProps {
  id?: string;
  setVisible: (v: boolean) => void;
  refetchListPartner: () => void;
}

function _NewAndUpdatePartner(props: IProps) {
  const { id, setVisible, refetchListPartner } = props;
  const [form] = Form.useForm();
  const [insertPartner, { isLoading: LoadingInsertPartner }] = useInsertPartnerMutation();
  const [updatePartner, { isLoading: LoadingUpdatePartner }] = useUpdatePartnerMutation();

  const { data: Partner, isLoading: LoadingPartner } = useGetPartnerByIdQuery(
    { id: id! },
    {
      skip: !id
    }
  );

  const onFinish = async (payload: any) => {
    try {
      if (id) {
        payload.id = id;

        const res = await updatePartner({
          Partner: {
            ...payload
          }
        }).unwrap();

        if (res.success) {
          setVisible(false);
        } else {
          form.setFieldsValue(Partner?.payload);
        }
      } else {
        const res = await insertPartner({ Partner: payload }).unwrap();
        if (res.success) {
          form.resetFields();
          setVisible(false);
        }
      }
    } catch (error: any) {
      await HandleError(error);
    } finally {
      refetchListPartner();
    }
  };

  useEffect(() => {
    if (id && Partner) {
      form.setFieldsValue(Partner?.payload);
    } else {
      form.resetFields();
    }
  }, [id, Partner, form]);

  return (
    <Spin spinning={LoadingPartner || LoadingInsertPartner || LoadingUpdatePartner}>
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

          <Col span={24}>
            <Form.Item name="status" label="Trạng thái" valuePropName="checked" initialValue={true}>
              <Switch checkedChildren="Hoạt động" unCheckedChildren="Không hoạt động" />
            </Form.Item>
          </Col>

          <Divider />

          <Col span={24}>
            <Form.Item>
              <Space style={{ float: "right" }}>
                <Button onClick={() => setVisible(false)} icon={<CloseOutlined />}>
                  Hủy
                </Button>
                <Button type="primary" htmlType="submit" icon={id ? <CheckOutlined /> : <PlusOutlined />}>
                  {id ? "Cập nhật" : "Thêm mới"}
                </Button>
              </Space>
            </Form.Item>
          </Col>
        </Row>
      </Form>
    </Spin>
  );
}
export const NewAndUpdatePartner = WithErrorBoundaryCustom(_NewAndUpdatePartner);
