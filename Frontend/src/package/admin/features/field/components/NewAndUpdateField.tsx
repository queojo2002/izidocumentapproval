import { CloseOutlined, EditOutlined, PlusOutlined } from "@ant-design/icons";
import { useGetFieldByIdQuery, useInsertFieldMutation, useUpdateFieldMutation } from "@API/services/Field.service";
import WithErrorBoundaryCustom from "@units/errorBounDary/WithErrorBoundaryCustom";
import { Button, Col, Divider, Form, Input, Row, Select, Space, Spin } from "antd";
import TextArea from "antd/es/input/TextArea";
import { useEffect } from "react";
import { FieldTypeLabels } from "~/models/FieldTypeDTO";
import { HandleError } from "~/package/admin/components";
interface IProps {
  setVisible: (value: boolean) => void;
  id?: string;
}

function _NewAndUpdateField(props: IProps) {
  const { id, setVisible } = props;
  const { Option } = Select;

  const [form] = Form.useForm();

  const {
    data: Field,
    isLoading: LoadingField,
    refetch: refetchField
  } = useGetFieldByIdQuery(
    { idField: id! },
    {
      skip: !id
    }
  );
  const [newField, { isLoading: LoadingInsertField }] = useInsertFieldMutation();
  const [updateField, { isLoading: LoadingUpdateField }] = useUpdateFieldMutation();

  const onFinish = async (values: any) => {
    try {
      const payload = id ? { id, ...values } : values;
      if (id) {
        const res = await updateField({
          Field: payload
        }).unwrap();
        if (res.success) {
          form.resetFields();
        }
      } else {
        const res = await newField({ Field: payload }).unwrap();
        if (res.success) {
          form.resetFields();
        }
      }
    } catch (e: any) {
      await HandleError(e);
    } finally {
      const result = await refetchField();
      form.setFieldsValue(result.data?.payload);
      setVisible(false);
    }
  };

  useEffect(() => {
    if (Field && id) {
      form.setFieldsValue(Field?.payload);
    } else {
      form.resetFields();
    }
  }, [Field, form, id]);

  return (
    <div className="NewAndUpdateField">
      <Spin spinning={LoadingField}>
        <Form
          layout={"vertical"}
          labelCol={{ span: 24 }}
          wrapperCol={{ span: 24 }}
          form={form}
          onFinish={onFinish}
          initialValues={{ required: true }}
        >
          <Row gutter={16}>
            <Col span={24}>
              <Form.Item
                name="name"
                label="Tên hiển thị"
                rules={[{ required: true, message: "Vui lòng nhập tên hiển thị" }]}
              >
                <Input maxLength={50} />
              </Form.Item>
            </Col>

            <Col span={24}>
              <Form.Item name="description" label="Ghi chú">
                <TextArea rows={3} maxLength={100} />
              </Form.Item>
            </Col>

            <Col span={24}>
              <Form.Item
                name="type"
                label="Loại trường dữ liệu"
                rules={[{ required: true, message: "Vui lòng chọn loại trường dữ liệu" }]}
              >
                <Select>
                  {Object.entries(FieldTypeLabels)
                    .sort((a, b) => a[1].localeCompare(b[1]))
                    .map(([key, label]) => (
                      <Option key={key} value={Number(key)}>
                        {label}
                      </Option>
                    ))}
                </Select>
              </Form.Item>
            </Col>

            <Divider />

            <Col span={24}>
              <Form.Item>
                <Space style={{ float: "right" }}>
                  <Button htmlType="reset" icon={<CloseOutlined />}>
                    Hủy
                  </Button>
                  <Button
                    type="primary"
                    htmlType="submit"
                    loading={LoadingInsertField || LoadingUpdateField}
                    icon={id ? <EditOutlined /> : <PlusOutlined />}
                  >
                    {id ? "Cập nhật" : "Xác nhận thêm mới"}
                  </Button>
                </Space>
              </Form.Item>
            </Col>
          </Row>
        </Form>
      </Spin>
    </div>
  );
}
export const NewAndUpdateField = WithErrorBoundaryCustom(_NewAndUpdateField);
