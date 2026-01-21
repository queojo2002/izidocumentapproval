import { CloseOutlined, PlusOutlined, SaveOutlined } from "@ant-design/icons";
import WithErrorBoundaryCustom from "@units/errorBounDary/WithErrorBoundaryCustom";
import { Button, Col, Divider, Form, Input, Row, Select, Space, Spin, Switch } from "antd";
import TextArea from "antd/es/input/TextArea";
import { useEffect } from "react";
import { useGetListAnalystQuery } from "~/API/services/Analyst.service";
import { useGetAppByIdQuery, useInsertAppMutation, useUpdateAppMutation } from "~/API/services/App.service";
import { AppFieldTypeDTO } from "~/models/AppFieldTypeDTO";
import { HandleError } from "~/package/admin/components";

interface IProps {
  setVisible: (value: boolean) => void;
  id?: string;
  isDetail?: boolean;
}

function _NewAndUpdateApp(props: IProps) {
  const { id, setVisible, isDetail } = props;

  const [form] = Form.useForm();

  const { data: App, isLoading: LoadingApp } = useGetAppByIdQuery(
    { idApp: id! },
    {
      skip: !id
    }
  );
  const [newApp, { isLoading: LoadingInsertApp }] = useInsertAppMutation();
  const [updateApp, { isLoading: LoadingUpdateApp }] = useUpdateAppMutation();

  const { refetch: refetchListAnalyst } = useGetListAnalystQuery({
    pageSize: 0,
    pageNumber: 0
  });

  const onFinish = async (payload: any) => {
    try {
      if (id) {
        const res = await updateApp({
          App: {
            ...payload,
            id,
            type: isDetail ? AppFieldTypeDTO.Details : AppFieldTypeDTO.App
          }
        }).unwrap();

        if (res.success) {
          setVisible(false);
        } else {
          form.setFieldsValue(App?.payload);
        }
      } else {
        const res = await newApp({
          App: { ...payload, type: isDetail ? AppFieldTypeDTO.Details : AppFieldTypeDTO.App }
        }).unwrap();
        if (res.success) {
          form.resetFields();
          setVisible(false);
        }
      }
    } catch (error: any) {
      await HandleError(error);
    } finally {
      refetchListAnalyst();
    }
  };

  useEffect(() => {
    if (id && App) {
      form.setFieldsValue(App?.payload);
    } else {
      form.resetFields();
    }
  }, [App, form, id]);

  return (
    <Spin spinning={LoadingApp && LoadingUpdateApp && LoadingInsertApp}>
      <Form
        layout={"vertical"}
        labelCol={{ span: 24 }}
        wrapperCol={{ span: 24 }}
        form={form}
        onFinish={onFinish}
        initialValues={{ required: true }}
      >
        <Row gutter={16}>
          <Col span={12}>
            <Form.Item
              name="appName"
              label="Tên ứng dụng (AppName)"
              rules={[{ required: true, message: "Vui lòng nhập tên ứng dụng" }]}
            >
              <Input />
            </Form.Item>
          </Col>

          <Col span={12}>
            <Form.Item
              name="prefix"
              label="Tiền tố Mã phiếu (Prefix)"
              rules={[{ required: true, message: "Vui lòng nhập tiền tố của mã phiếu" }]}
            >
              <Input />
            </Form.Item>
          </Col>

          <Col span={24}>
            <Form.Item name="description" label="Mô tả ứng dụng">
              <TextArea rows={4} />
            </Form.Item>
          </Col>

          <Col span={24}>
            <Form.Item name="status" label="Trạng thái" initialValue={1}>
              <Select>
                <Select.Option value={0}>Khóa</Select.Option>
                <Select.Option value={1}>Hoạt động</Select.Option>
              </Select>
            </Form.Item>
          </Col>

          <Col span={6} hidden={isDetail}>
            <Form.Item
              hidden={isDetail}
              name="hasWorkflowConfig"
              label="Áp dụng quy trình"
              valuePropName="checked"
              initialValue={true}
              tooltip="Nếu chọn có thì ứng dụng này có thể áp dụng quy trình"
            >
              <Switch checkedChildren="Có" unCheckedChildren="Không" />
            </Form.Item>
          </Col>

          <Col span={6} hidden={isDetail}>
            <Form.Item
              hidden={isDetail}
              name="hasAttachment"
              label="Tệp đính kèm"
              valuePropName="checked"
              initialValue={true}
              tooltip="Nếu chọn có thì ứng dụng này có thể đính kèm tệp"
            >
              <Switch checkedChildren="Có" unCheckedChildren="Không" />
            </Form.Item>
          </Col>

          <Col span={6}>
            <Form.Item name="isMapping" label="Ghi vào sổ nhật ký" valuePropName="checked">
              <Switch checkedChildren="Có" unCheckedChildren="Không" />
            </Form.Item>
          </Col>

          <Col span={12} hidden={isDetail}>
            <Form.Item
              hidden
              name="isAllowAddFileWhenInWorkflow"
              label="Cho phép thêm tệp khi đang trong quy trình"
              valuePropName="checked"
              initialValue={true}
              tooltip="Nếu chọn có thì ứng dụng này có thể thêm tệp khi đang trong quy trình"
            >
              <Switch checkedChildren="Có" unCheckedChildren="Không" />
            </Form.Item>
          </Col>

          <Divider />

          <Col span={24}>
            <Form.Item>
              <Space style={{ float: "right" }}>
                <Button
                  htmlType="reset"
                  icon={<CloseOutlined />}
                  onClick={() => {
                    form.resetFields();
                    setVisible(false);
                  }}
                >
                  Hủy
                </Button>
                <Button
                  type="primary"
                  htmlType="submit"
                  loading={LoadingUpdateApp || LoadingInsertApp}
                  icon={id ? <SaveOutlined /> : <PlusOutlined />}
                >
                  {id ? "Cập nhật" : "Xác nhận thêm mới"}
                </Button>
              </Space>
            </Form.Item>
          </Col>
        </Row>
      </Form>
    </Spin>
  );
}
export const NewAndUpdateApp = WithErrorBoundaryCustom(_NewAndUpdateApp);
