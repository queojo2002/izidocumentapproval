import { CheckOutlined, CloseOutlined, PlusOutlined } from "@ant-design/icons";
import WithErrorBoundaryCustom from "@units/errorBounDary/WithErrorBoundaryCustom";
import { Button, Col, Form, Input, Row, Select, Space } from "antd";
import { useEffect } from "react";
import { useInsertKHMasterDataMutation, useUpdateKHMasterDataMutation } from "~/API/services/KHMasterData.service";
import { useGetListPLMasterDataQuery } from "~/API/services/PLMasterData.service";
import { HandleError } from "~/package/admin/components";

interface IProps {
  id?: string;
  setVisible: (v: boolean) => void;
  KHMasterData?: any;
}
function _NewAndUpdateKHMasterData(props: IProps) {
  const { id, setVisible, KHMasterData } = props;
  const [form] = Form.useForm();
  const [insertKHMasterData, { isLoading: loadingInsert }] = useInsertKHMasterDataMutation();
  const [updateKHMasterData, { isLoading: loadingUpdate }] = useUpdateKHMasterDataMutation();
  const { data: ListPLMasterData, isLoading: LoadingListPLMasterData } = useGetListPLMasterDataQuery({
    pageSize: 0,
    pageNumber: 0
  });
  useEffect(() => {
    if (id && KHMasterData) {
      form.setFieldsValue(KHMasterData);
    } else {
      form.resetFields();
    }
  }, [id, KHMasterData, form]);

  const onFinish = async (payload: any) => {
    try {
      if (id) {
        const res = await updateKHMasterData({
          id,
          KHMasterData: {
            ...payload
          }
        }).unwrap();

        if (res.success) {
          setVisible(false);
        } else {
          form.setFieldsValue(KHMasterData);
        }
      } else {
        const res = await insertKHMasterData(payload).unwrap();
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
          <Form.Item name="plId" label="PL" rules={[{ required: true, message: "Vui lòng chọn phân loại" }]}>
            <Select
              placeholder=""
              loading={LoadingListPLMasterData}
              showSearch
              optionFilterProp="children"
              onChange={(value) => {
                const selected = ListPLMasterData?.listPayload?.find((x) => x.id === value);
                form.setFieldsValue({ plName: selected?.plName });
              }}
            >
              {ListPLMasterData?.listPayload?.map((item) => (
                <Select.Option key={item.id} value={item.id}>
                  {item.plName}
                </Select.Option>
              ))}
            </Select>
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
export const NewAndUpdateKHMasterData = WithErrorBoundaryCustom(_NewAndUpdateKHMasterData);
