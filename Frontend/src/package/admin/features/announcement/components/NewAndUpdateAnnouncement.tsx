import { CheckOutlined, CloseOutlined, PlusOutlined } from "@ant-design/icons";
import WithErrorBoundaryCustom from "@units/errorBounDary/WithErrorBoundaryCustom";
import { Button, Col, Divider, Form, Input, InputNumber, message, Row, Space, Spin, Switch } from "antd";
import { useEffect, useState } from "react";
import {
  useGetAnnouncementByIdQuery,
  useInsertAnnouncementMutation,
  useUpdateAnnouncementMutation
} from "~/API/services/Announcement.service";
import { CustomUploadImage, HandleError, MyEditor, normFile } from "~/package/admin/components";
interface IProps {
  id?: string;
  setVisible: (v: boolean) => void;
  refetchListAnnouncement: () => void;
}

function _NewAndUpdateAnnouncement(props: IProps) {
  const { id, setVisible, refetchListAnnouncement } = props;
  const [form] = Form.useForm();

  const [content, setContent] = useState(``);
  const [initHtmlContent, setInitHtmlContent] = useState(``);

  const [insertAnnouncement, { isLoading: LoadingInsertAnnouncement }] = useInsertAnnouncementMutation();
  const [updateAnnouncement, { isLoading: LoadingUpdateAnnouncement }] = useUpdateAnnouncementMutation();

  const {
    data: Announcement,
    isLoading: LoadingAnnouncement,
    isFetching: FetchingAnnouncement
  } = useGetAnnouncementByIdQuery(
    { id: id! },
    {
      skip: !id
    }
  );

  const onFinish = async (payload: any) => {
    try {
      if (payload.imageUrl && payload.imageUrl.length > 0) {
        if (payload.imageUrl[0].status !== "done") {
          message.error("Vui lòng tải lên ảnh bìa");
          return;
        }
        payload.imageUrl = JSON.stringify(payload.imageUrl);
      } else {
        message.error("Vui lòng tải lên ảnh bìa");
        return;
      }

      const payloadData = {
        ...payload,
        content: content
      };

      if (id) {
        payloadData.id = id;

        const res = await updateAnnouncement({
          Announcement: {
            ...payloadData
          }
        }).unwrap();

        if (res.success) {
          setVisible(false);
        } else {
          form.setFieldsValue(Announcement?.payload);
        }
      } else {
        const res = await insertAnnouncement({ Announcement: payloadData }).unwrap();
        if (res.success) {
          form.resetFields();
          setVisible(false);
        }
      }
    } catch (error: any) {
      await HandleError(error);
    } finally {
      refetchListAnnouncement();
    }
  };

  useEffect(() => {
    if (id && Announcement) {
      form.setFieldsValue({
        ...Announcement?.payload,
        imageUrl: JSON.parse(Announcement?.payload?.imageUrl || "[]")
      });
      setContent(Announcement?.payload?.content || "");
      setInitHtmlContent(Announcement?.payload?.content || "");
    } else {
      form.resetFields();
      setContent(``);
      setInitHtmlContent(``);
      setContent(``);
    }
  }, [id, Announcement, form]);

  return (
    <Spin
      spinning={LoadingAnnouncement || LoadingInsertAnnouncement || LoadingUpdateAnnouncement || FetchingAnnouncement}
    >
      <Form layout="vertical" form={form} onFinish={onFinish} labelCol={{ span: 6 }} labelAlign="left">
        <Row gutter={16}>
          <Col span={24}>
            <Form.Item
              name="title"
              label="Tiêu đề"
              rules={[
                { required: true, message: "Vui lòng nhập tiêu đề" },
                { max: 255, message: "Tiêu đề không được vượt quá 255 ký tự" }
              ]}
            >
              <Input placeholder="Nhập tiêu đề" maxLength={255} />
            </Form.Item>
          </Col>

          <Col span={24}>
            <Form.Item
              name="sort"
              label="Thứ tự hiển thị"
              rules={[{ required: true, message: "Vui lòng nhập thứ tự hiển thị" }]}
            >
              <InputNumber placeholder="Nhập thứ tự hiển thị" min={0} max={1000000} style={{ width: "100%" }} />
            </Form.Item>
          </Col>

          <Col span={24}>
            <Form.Item label="Ảnh bìa" name="imageUrl" getValueFromEvent={normFile} valuePropName="fileList">
              <CustomUploadImage
                multiple={false}
                beforeUpload={(file) => {
                  const isImage = file.type.startsWith("image/");
                  if (!isImage) {
                    message.error("Chỉ được tải lên ảnh!");
                    return false;
                  }
                  return true;
                }}
              />
            </Form.Item>
          </Col>

          <Col span={24}>
            <Form.Item name="isActive" label="Trạng thái" valuePropName="checked" initialValue={true}>
              <Switch checkedChildren="Hoạt động" unCheckedChildren="Không hoạt động" />
            </Form.Item>
          </Col>

          <Col span={24}>
            <Form.Item name="content" label="Nội dung">
              <MyEditor setHtmlContent={setContent} language="en" initHtmlContent={initHtmlContent} />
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
export const NewAndUpdateAnnouncement = WithErrorBoundaryCustom(_NewAndUpdateAnnouncement);
