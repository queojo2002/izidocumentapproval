import WithErrorBoundaryCustom from "@units/errorBounDary/WithErrorBoundaryCustom";
import { Col, Divider, Form, Row, Spin, Typography } from "antd";
import dayjs from "dayjs";
import { useEffect, useState } from "react";
import { useGetAnnouncementByIdQuery } from "~/API/services/Announcement.service";
import { DrawerContent } from "~/package/admin/components/DrawerContent/DrawerContent";
interface IProps {
  id?: string;
  visible: boolean;
  setVisible: (v: boolean) => void;
}

function _PreviewAnnouncement(props: IProps) {
  const { id, visible, setVisible } = props;
  const [form] = Form.useForm();

  const [content, setContent] = useState(``);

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

  useEffect(() => {
    if (id && Announcement) {
      form.setFieldsValue({
        ...Announcement?.payload,
        imageUrl: JSON.parse(Announcement?.payload?.imageUrl || "[]")
      });
      setContent(Announcement?.payload?.content || "");
    } else {
      form.resetFields();
      setContent(``);
    }
  }, [id, Announcement, form]);

  return (
    <DrawerContent
      visible={visible}
      onClose={() => setVisible(false)}
      title={Announcement?.payload?.title}
      width={"100%"}
    >
      <Spin spinning={LoadingAnnouncement || FetchingAnnouncement}>
        <Row gutter={16}>
          <Col span={24}>
            <Typography.Title level={2} style={{ textAlign: "center" }}>
              {Announcement?.payload?.title}
            </Typography.Title>
          </Col>

          <Col span={24} style={{ textAlign: "center" }}>
            <Typography.Text>
              <Typography.Text strong>{Announcement?.payload?.createdByFullName}</Typography.Text> -{" "}
              <Typography.Text strong>
                {dayjs(Announcement?.payload?.created).format("DD/MM/YYYY HH:mm:ss")}
              </Typography.Text>
            </Typography.Text>
          </Col>

          <Col span={24} style={{ marginTop: 16 }}>
            <Typography.Paragraph>
              <div
                className="preview-html"
                dangerouslySetInnerHTML={{ __html: content || "<i>Không có nội dung</i>" }}
              />
            </Typography.Paragraph>
          </Col>

          <Divider />
        </Row>
      </Spin>
    </DrawerContent>
  );
}
export const PreviewAnnouncement = WithErrorBoundaryCustom(_PreviewAnnouncement);
