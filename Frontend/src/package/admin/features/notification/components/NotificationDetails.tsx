/* eslint-disable react-hooks/exhaustive-deps */
import { ArrowRightOutlined, CloseOutlined } from "@ant-design/icons";
import { useGetUserByIdQuery } from "@API/services/UserApis.service";
import WithErrorBoundaryCustom from "@units/errorBounDary/WithErrorBoundaryCustom";

import { Button, Col, Row, Space, Spin, Typography } from "antd";
import dayjs from "dayjs";
import { NotificationDTO } from "~/models/notificationDTO";

const { Paragraph } = Typography;

interface IProps {
  notification?: NotificationDTO;
  setVisible: (isOpenModal: boolean) => void;
  setIsOpenNotification: (isOpenModal: boolean) => void;
  handleGoToNotification: (item: NotificationDTO) => void;
}

function _NotificationDetails(props: IProps) {
  const { notification, setVisible, handleGoToNotification } = props;

  const { data: user, isLoading: LoadingUser } = useGetUserByIdQuery(
    {
      id: notification?.senderId ?? ""
    },
    {
      skip: !notification?.senderId
    }
  );

  return (
    <Spin spinning={LoadingUser}>
      <Row>
        <Col span={24}>
          {notification ? (
            <div style={{ padding: 16 }}>
              <Paragraph>
                <strong>Tiêu đề:</strong> {notification.title || "Không có"}
              </Paragraph>
              <Paragraph>
                <strong>Chi tiết:</strong> {notification.mainContent || "Không có"}
              </Paragraph>
              <Paragraph>
                <strong>Người gửi:</strong> {user?.payload.fullName || "Không có"}
              </Paragraph>
              <Paragraph>
                <strong>Ngày gửi:</strong>{" "}
                {notification?.createdDate ? dayjs(notification.createdDate).format("DD/MM/YYYY HH:mm:ss") : "Không có"}
              </Paragraph>
              <div style={{ marginTop: 24, textAlign: "right" }}>
                <Space>
                  <Button onClick={() => setVisible(false)} icon={<CloseOutlined />}>
                    Hủy
                  </Button>
                  <Button
                    type="primary"
                    onClick={() => handleGoToNotification(notification)}
                    icon={<ArrowRightOutlined />}
                  >
                    Đi đến
                  </Button>
                </Space>
              </div>
            </div>
          ) : (
            <Paragraph type="secondary">Không tìm thấy thông báo.</Paragraph>
          )}
        </Col>
      </Row>
    </Spin>
  );
}

export const NotificationDetails = WithErrorBoundaryCustom(_NotificationDetails);
