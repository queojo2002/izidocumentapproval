import { CheckOutlined, CloseOutlined, PlusOutlined } from "@ant-design/icons";
import WithErrorBoundaryCustom from "@units/errorBounDary/WithErrorBoundaryCustom";
import { Button, Col, DatePicker, Form, Input, Row, Space, Switch } from "antd";
import dayjs from "dayjs";
import { useEffect } from "react";
import { useInsertTermLockMutation, useUpdateTermLockMutation } from "~/API/services/TermLock.service";
import { HandleError } from "~/package/admin/components";

interface IProps {
  id?: string;
  setVisible: (v: boolean) => void;
  TermLock?: any;
}
function _NewAndUpdateTermLock(props: IProps) {
  const { RangePicker } = DatePicker;
  const { id, setVisible, TermLock } = props;
  const [form] = Form.useForm();
  const [insertTermLock, { isLoading: loadingInsert }] = useInsertTermLockMutation();
  const [updateTermLock, { isLoading: loadingUpdate }] = useUpdateTermLockMutation();
  // const { data: ListTermLock, isLoading: LoadingListTermLock } = useGetListTermLockQuery({
  //     pageSize: 0,
  //     pageNumber: 0
  //   });
  //   const disabledRanges = ListTermLock?.data?.map((x: any) => ({
  //   from: dayjs(x.fromDate),
  //   to: dayjs(x.toDate),
  // })) || [];

  // // disable ngày đã khóa
  // const disabledDate = (current: dayjs.Dayjs) => {
  //   if (!current) return false;
  //   return disabledRanges.some(range =>
  //     current.isBetween(range.from, range.to, "day", "[]") /
  //   );
  // };

  useEffect(() => {
    if (id && TermLock) {
      form.setFieldsValue({
        ...TermLock,
        date: TermLock.fromDate && TermLock.toDate ? [dayjs(TermLock.fromDate), dayjs(TermLock.toDate)] : []
      });
    } else {
      form.resetFields();
    }
  }, [id, TermLock, form]);

  const onFinish = async (payload: any) => {
    try {
      const [fromDate, toDate] = payload.date || [];
      const finalPayload = {
        ...payload,
        fromDate: fromDate ? fromDate.toISOString() : null,
        toDate: toDate ? toDate.toISOString() : null
      };
      if (id) {
        const res = await updateTermLock({
          id,
          TermLock: {
            ...finalPayload
          }
        }).unwrap();

        if (res.success) {
          setVisible(false);
        } else {
          form.setFieldsValue(TermLock);
        }
      } else {
        const res = await insertTermLock(finalPayload).unwrap();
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
          <Form.Item name="description" label="Mô tả">
            <Input.TextArea rows={3} placeholder="Nhập mô tả" />
          </Form.Item>
        </Col>
        <Col span={24}>
          <Form.Item name="date" label="Chọn ngày giờ" rules={[{ required: true }]}>
            <RangePicker
              showTime={{ format: "HH:mm" }} // hiển thị giờ phút
              format="YYYY-MM-DD HH:mm"
              style={{ width: "100%" }}
              placeholder={["Bắt đầu", "Kết thúc"]}
            />
          </Form.Item>
        </Col>
        <Col span={24}>
          <Form.Item
            name="isLock"
            label="Khóa"
            valuePropName="checked"
            initialValue={false}
            tooltip="Nếu chọn có thì không thể nhập ở ngày trong kỳ này"
          >
            <Switch checkedChildren="Có" unCheckedChildren="Không" />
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
export const NewAndUpdateTermLock = WithErrorBoundaryCustom(_NewAndUpdateTermLock);
