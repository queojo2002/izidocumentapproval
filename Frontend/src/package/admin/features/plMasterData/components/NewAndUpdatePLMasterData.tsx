import { CheckOutlined, CloseOutlined, PlusOutlined } from "@ant-design/icons";
import WithErrorBoundaryCustom from "@units/errorBounDary/WithErrorBoundaryCustom";
import { Button, Col, Form, Input, Row, Space } from "antd";
import { useEffect } from "react";
import { useInsertPLMasterDataMutation, useUpdatePLMasterDataMutation } from "~/API/services/PLMasterData.service";
import { HandleError } from "~/package/admin/components";

interface IProps {
  id?: string;
  setVisible: (v: boolean) => void;
  PLMasterData?: any;
}
function _NewAndUpdatePLMasterData(props: IProps) {
  const { id, setVisible, PLMasterData } = props;
  const [form] = Form.useForm();
  const [insertPLMasterData, { isLoading: loadingInsert }] = useInsertPLMasterDataMutation();
  const [updatePLMasterData, { isLoading: loadingUpdate }] = useUpdatePLMasterDataMutation();

  useEffect(() => {
    if (id && PLMasterData) {
      form.setFieldsValue(PLMasterData);
    } else {
      form.resetFields();
    }
  }, [id, PLMasterData, form]);

  const onFinish = async (payload: any) => {
    try {
      if (id) {
        const res = await updatePLMasterData({
          id,
          PLMasterData: {
            ...payload
          }
        }).unwrap();

        if (res.success) {
          setVisible(false);
        } else {
          form.setFieldsValue(PLMasterData);
        }
      } else {
        const res = await insertPLMasterData(payload).unwrap();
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
          <Form.Item name="plCode" label="Mã PL" rules={[{ required: true, message: "Vui lòng nhập mã" }]}>
            <Input placeholder="Nhập mã" />
          </Form.Item>
        </Col>
        <Col span={24}>
          <Form.Item name="plName" label="Tên PL" rules={[{ required: true, message: "Vui lòng nhập mã" }]}>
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
export const NewAndUpdatePLMasterData = WithErrorBoundaryCustom(_NewAndUpdatePLMasterData);
