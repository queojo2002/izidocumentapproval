import { CheckOutlined, CloseOutlined, PlusOutlined } from "@ant-design/icons";
import WithErrorBoundaryCustom from "@units/errorBounDary/WithErrorBoundaryCustom";
import { Button, Col, Divider, Form, Input, Row, Space, Spin, Switch } from "antd";
import { useEffect } from "react";
import {
  useGetDocumentTypeByIdQuery,
  useInsertDocumentTypeMutation,
  useUpdateDocumentTypeMutation
} from "~/API/services/DocumentType.service";
import { HandleError } from "~/package/admin/components";

interface IProps {
  id?: string;
  setVisible: (v: boolean) => void;
  refetchListDocumentType: () => void;
}
function _NewAndUpdateDocumentType(props: IProps) {
  const { id, setVisible, refetchListDocumentType } = props;
  const [form] = Form.useForm();

  const [insertDocumentType, { isLoading: LoadingInsertDocumentType }] = useInsertDocumentTypeMutation();
  const [updateDocumentType, { isLoading: LoadingUpdateDocumentType }] = useUpdateDocumentTypeMutation();

  const { data: DocumentType, isLoading: LoadingDocumentType } = useGetDocumentTypeByIdQuery(
    { id: id! },
    {
      skip: !id
    }
  );

  const onFinish = async (payload: any) => {
    try {
      if (id) {
        payload.id = id;

        const res = await updateDocumentType({
          DocumentType: {
            ...payload
          }
        }).unwrap();

        if (res.success) {
          setVisible(false);
        } else {
          form.setFieldsValue(DocumentType);
        }
      } else {
        const res = await insertDocumentType({
          DocumentType: payload
        }).unwrap();
        if (res.success) {
          form.resetFields();
          setVisible(false);
        }
      }
    } catch (error: any) {
      await HandleError(error);
    } finally {
      refetchListDocumentType();
    }
  };

  useEffect(() => {
    if (id && DocumentType) {
      form.setFieldsValue(DocumentType?.payload);
    } else {
      form.resetFields();
    }
  }, [id, DocumentType, form]);

  return (
    <Spin spinning={LoadingDocumentType || LoadingInsertDocumentType || LoadingUpdateDocumentType}>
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
              label="Tên loại văn bản"
              rules={[
                { required: true, message: "Vui lòng nhập tên loại văn bản" },
                { max: 255, message: "Tên loại văn bản không được vượt quá 255 ký tự" }
              ]}
            >
              <Input placeholder="Nhập tên loại văn bản" maxLength={255} />
            </Form.Item>
          </Col>

          <Col span={24}>
            <Form.Item
              name="shortName"
              label="Tên viết tắt"
              rules={[
                { required: true, message: "Vui lòng nhập tên viết tắt" },
                { max: 50, message: "Tên viết tắt không được vượt quá 50 ký tự" }
              ]}
            >
              <Input placeholder="Nhập tên viết tắt" maxLength={50} />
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
export const NewAndUpdateDocumentType = WithErrorBoundaryCustom(_NewAndUpdateDocumentType);
