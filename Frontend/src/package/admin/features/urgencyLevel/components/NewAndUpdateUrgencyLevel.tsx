import { CheckOutlined, CloseOutlined, PlusOutlined } from "@ant-design/icons";
import WithErrorBoundaryCustom from "@units/errorBounDary/WithErrorBoundaryCustom";
import { Button, Col, Divider, Form, Input, Row, Space, Spin, Switch } from "antd";
import { useEffect } from "react";
import {
  useGetUrgencyLevelByIdQuery,
  useInsertUrgencyLevelMutation,
  useUpdateUrgencyLevelMutation
} from "~/API/services/UrgencyLevel.service";
import { HandleError } from "~/package/admin/components";

interface IProps {
  id?: string;
  setVisible: (v: boolean) => void;
  refetchListUrgencyLevel: () => void;
}
function _NewAndUpdateUrgencyLevel(props: IProps) {
  const { id, setVisible, refetchListUrgencyLevel } = props;
  const [form] = Form.useForm();
  const [insertUrgencyLevel, { isLoading: LoadingInsertUrgencyLevel }] = useInsertUrgencyLevelMutation();
  const [updateUrgencyLevel, { isLoading: LoadingUpdateUrgencyLevel }] = useUpdateUrgencyLevelMutation();

  const { data: UrgencyLevel, isLoading: LoadingUrgencyLevel } = useGetUrgencyLevelByIdQuery(
    { id: id! },
    {
      skip: !id
    }
  );

  const onFinish = async (payload: any) => {
    try {
      if (id) {
        payload.id = id;

        const res = await updateUrgencyLevel({
          UrgencyLevel: {
            ...payload
          }
        }).unwrap();

        if (res.success) {
          setVisible(false);
        } else {
          form.setFieldsValue(UrgencyLevel?.payload);
        }
      } else {
        const res = await insertUrgencyLevel({ UrgencyLevel: payload }).unwrap();
        if (res.success) {
          form.resetFields();
          setVisible(false);
        }
      }
    } catch (error: any) {
      await HandleError(error);
    } finally {
      refetchListUrgencyLevel();
    }
  };

  useEffect(() => {
    if (id && UrgencyLevel) {
      form.setFieldsValue(UrgencyLevel?.payload);
    } else {
      form.resetFields();
    }
  }, [id, UrgencyLevel, form]);

  return (
    <Spin spinning={LoadingUrgencyLevel || LoadingInsertUrgencyLevel || LoadingUpdateUrgencyLevel}>
      <Form
        layout="horizontal"
        form={form}
        onFinish={onFinish}
        initialValues={{ status: true }}
        labelCol={{ span: 6 }}
        labelAlign="left"
      >
        <Row gutter={16}>
          <Col span={24}>
            <Form.Item
              name="name"
              label="Tên mức độ khẩn"
              rules={[
                { required: true, message: "Vui lòng nhập tên mức độ khẩn" },
                { max: 255, message: "Tên mức độ khẩn không được vượt quá 255 ký tự" }
              ]}
            >
              <Input placeholder="Nhập tên mức độ khẩn" maxLength={255} />
            </Form.Item>
          </Col>

          <Col span={24}>
            <Form.Item
              name="code"
              label="Ký hiệu"
              rules={[
                { required: true, message: "Vui lòng nhập ký hiệu" },
                { max: 50, message: "Ký hiệu không được vượt quá 50 ký tự" }
              ]}
            >
              <Input placeholder="Nhập ký hiệu" maxLength={50} />
            </Form.Item>
          </Col>

          <Col span={24}>
            <Form.Item
              name="description"
              label="Mô tả"
              rules={[{ max: 500, message: "Mô tả không được vượt quá 500 ký tự" }]}
            >
              <Input.TextArea rows={4} placeholder="Nhập mô tả" maxLength={500} />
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
export const NewAndUpdateUrgencyLevel = WithErrorBoundaryCustom(_NewAndUpdateUrgencyLevel);
