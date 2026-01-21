import { CheckOutlined, CloseOutlined, PlusOutlined } from "@ant-design/icons";
import WithErrorBoundaryCustom from "@units/errorBounDary/WithErrorBoundaryCustom";
import { Button, Col, Form, Input, Row, Select, Space } from "antd";
import { useEffect } from "react";
import { useInsertFormulaMutation, useUpdateFormulaMutation } from "~/API/services/Formula.service";
import { HandleError } from "~/package/admin/components";

interface IProps {
  id?: string;
  setVisible: (v: boolean) => void;
  Formula?: any;
}
function _NewAndUpdateFormula(props: IProps) {
  const { id, setVisible, Formula } = props;
  const [form] = Form.useForm();
  const [insertFormula, { isLoading: loadingInsert }] = useInsertFormulaMutation();
  const [updateFormula, { isLoading: loadingUpdate }] = useUpdateFormulaMutation();
  useEffect(() => {
    if (id && Formula) {
      form.setFieldsValue(Formula);
    } else {
      form.resetFields();
    }
  }, [id, Formula, form]);

  const onFinish = async (payload: any) => {
    try {
      if (id) {
        const res = await updateFormula({
          id,
          Formula: {
            ...payload
          }
        }).unwrap();

        if (res.success) {
          setVisible(false);
        } else {
          form.setFieldsValue(Formula);
        }
      } else {
        const res = await insertFormula(payload).unwrap();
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
          <Form.Item name="name" label="Tên" rules={[{ required: true, message: "Vui lòng nhập mã" }]}>
            <Input placeholder="Nhập tên" />
          </Form.Item>
        </Col>
        <Col span={24}>
          <Form.Item name="reportType" label="Loại báo cáo" rules={[{ required: true, message: "Vui lòng nhập mã" }]}>
            <Select placeholder="" style={{ width: "100%" }}>
              <Select.Option value="1">Bảng cân đối kế toán</Select.Option>
              <Select.Option value="2">Quy trình công việc</Select.Option>
              <Select.Option value="3">Lưu chuyển tiền tệ</Select.Option>
              <Select.Option value="4">Hoạt động kinh doanh</Select.Option>
              <Select.Option value="5">Hệ thống</Select.Option>
            </Select>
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
export const NewAndUpdateFormula = WithErrorBoundaryCustom(_NewAndUpdateFormula);
