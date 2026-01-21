import WithErrorBoundaryCustom from "@units/errorBounDary/WithErrorBoundaryCustom";
import { Button, Col, Divider, Form, Input, Row, Select, Space, Spin, Tag } from "antd";
import TextArea from "antd/es/input/TextArea";
import { useEffect } from "react";
import {
  useGetAnalystByIdQuery,
  useInsertAnalystMutation,
  useUpdateAnalystMutation
} from "~/API/services/Analyst.service";
import { AnalystType } from "~/models/AnalystDTO";
import { HandleError } from "~/package/admin/components";
import { useGetListAppQuery } from "~/API/services/App.service";
import { CheckOutlined, CloseOutlined } from "@ant-design/icons";

interface IProps {
  setVisible: (value: boolean) => void;
  id?: string;
}

function _NewAndUpdateAnalystDynamic(props: IProps) {
  const { id, setVisible } = props;

  const [form] = Form.useForm();

  const { data: Analyst, isLoading: LoadingAnalyst } = useGetAnalystByIdQuery(
    { idAnalyst: id! },
    {
      skip: !id
    }
  );
  const [newAnalyst, { isLoading: LoadingInsertAnalyst }] = useInsertAnalystMutation();
  const [updateAnalyst, { isLoading: LoadingUpdateAnalyst }] = useUpdateAnalystMutation();

  const { data: ListApp, isLoading: LoadingListApp } = useGetListAppQuery({
    pageSize: 0,
    pageNumber: 0,
    searchText: ""
  });

  const onFinish = async (payload: any) => {
    try {
      if (id) {
        const res = await updateAnalyst({
          Analyst: {
            ...payload,
            id
          }
        }).unwrap();
        if (res.success) {
          form.resetFields();
          setVisible(false);
        }
      } else {
        const res = await newAnalyst({ Analyst: payload }).unwrap();
        if (res.success) {
          form.resetFields();
          setVisible(false);
        }
      }
    } catch (error: any) {
      await HandleError(error);
    }
  };

  useEffect(() => {
    if (id && Analyst) {
      form.setFieldsValue(Analyst?.payload);
    } else {
      form.resetFields();
    }
  }, [Analyst, form, id]);

  return (
    <Spin spinning={LoadingAnalyst && LoadingUpdateAnalyst && LoadingInsertAnalyst}>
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
              name="analystName"
              label="Tên báo cáo"
              rules={[{ required: true, message: "Vui lòng nhập tên báo cáo" }]}
            >
              <Input maxLength={50} />
            </Form.Item>
          </Col>

          {/* <Col span={12}>
            <Form.Item
              name="analystCode"
              label="Mã báo cáo"
              rules={[{ required: true, message: "Vui lòng nhập mã báo cáo" }]}
            >
              <Input maxLength={50} />
            </Form.Item>
          </Col> */}

          <Col span={24}>
            <Form.Item name="description" label="Mô tả báo cáo">
              <TextArea rows={4} maxLength={100} />
            </Form.Item>
          </Col>

          <Col span={12}>
            <Form.Item
              name="appId"
              label="Chọn ứng dụng"
              rules={[{ required: true, message: "Vui lòng chọn ứng dụng" }]}
            >
              <Select loading={LoadingListApp} placeholder="Chọn ứng dụng" showSearch optionFilterProp="children">
                {ListApp?.listPayload
                  ?.filter((app) => app.status === 1)
                  ?.map((app) => (
                    <Select.Option key={app.id} value={app.id}>
                      {app.appName}
                    </Select.Option>
                  ))}
              </Select>
            </Form.Item>
          </Col>

          <Col span={12}>
            <Form.Item
              name="type"
              label="Loại báo cáo"
              initialValue={AnalystType.REPORT}
              rules={[{ required: true, message: "Vui lòng chọn loại báo cáo" }]}
            >
              <Select>
                <Select.Option value={AnalystType.REPORT}>REPORT</Select.Option>
                <Select.Option value={AnalystType.DASHBOARD}>DASHBOARD</Select.Option>
              </Select>
            </Form.Item>
          </Col>

          <Col span={24}>
            <Form.Item name="status" label="Trạng thái" initialValue={1} hidden={true}>
              <Select style={{ width: "100%", height: "40px" }}>
                <Select.Option value={0}>
                  <Tag color="red">Chưa hoạt động</Tag>
                </Select.Option>
                <Select.Option value={1}>
                  <Tag color="green">Hoạt động</Tag>
                </Select.Option>
              </Select>
            </Form.Item>
          </Col>

          <Divider />

          <Col span={24}>
            <Form.Item>
              <Space style={{ float: "right" }}>
                <Button icon={<CloseOutlined />} htmlType="reset">
                  Hủy
                </Button>
                <Button icon={<CheckOutlined />} type="primary" htmlType="submit">
                  Xác nhận
                </Button>
              </Space>
            </Form.Item>
          </Col>
        </Row>
      </Form>
    </Spin>
  );
}
export const NewAndUpdateAnalystDynamic = WithErrorBoundaryCustom(_NewAndUpdateAnalystDynamic);
