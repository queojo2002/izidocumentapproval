import { CheckOutlined, CloseOutlined, PlusOutlined } from "@ant-design/icons";
import WithErrorBoundaryCustom from "@units/errorBounDary/WithErrorBoundaryCustom";
import { Button, Col, Form, Input, Row, Space } from "antd";
import { useEffect } from "react";
import {
  useInsertGeneralJournalTypeMutation,
  useUpdateGeneralJournalTypeMutation
} from "~/API/services/GeneralJournalType.service";
import { HandleError } from "~/package/admin/components";

interface IProps {
  id?: string;
  setVisible: (v: boolean) => void;
  GeneralJournalType?: any;
}
function _NewAndUpdateGeneralJournalType(props: IProps) {
  const { id, setVisible, GeneralJournalType } = props;
  const [form] = Form.useForm();
  const [insertGeneralJournalType, { isLoading: loadingInsert }] = useInsertGeneralJournalTypeMutation();
  const [updateGeneralJournalType, { isLoading: loadingUpdate }] = useUpdateGeneralJournalTypeMutation();

  useEffect(() => {
    if (id && GeneralJournalType) {
      form.setFieldsValue(GeneralJournalType);
    } else {
      form.resetFields();
    }
  }, [id, GeneralJournalType, form]);

  const onFinish = async (payload: any) => {
    try {
      if (id) {
        const res = await updateGeneralJournalType({
          id,
          GeneralJournalType: {
            ...payload
          }
        }).unwrap();

        if (res.success) {
          setVisible(false);
        } else {
          form.setFieldsValue(GeneralJournalType);
        }
      } else {
        const res = await insertGeneralJournalType(payload).unwrap();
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
export const NewAndUpdateGeneralJournalType = WithErrorBoundaryCustom(_NewAndUpdateGeneralJournalType);
