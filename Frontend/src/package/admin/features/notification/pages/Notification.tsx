/* eslint-disable react-hooks/exhaustive-deps */
import { HandleError, ModalContent } from "@admin/components";
import {
  useGetNotificationByIdQuery,
  useRemoveListNotificationMutation,
  useUpdateNotificationMutation
} from "@API/services/Notification.service";
import WithErrorBoundaryCustom from "@units/errorBounDary/WithErrorBoundaryCustom";

import { CloseOutlined } from "@ant-design/icons";
import { Button, Col, List, Row, Spin, Typography } from "antd";
import { useState } from "react";
import { NotificationDTO } from "~/models/notificationDTO";
import { NotificationDetails } from "../../notification/components/NotificationDetails";

const { Paragraph } = Typography;

interface IProps {
  userId?: string;
  setVisible: (isOpenModal: boolean) => void;
  handleGoToNotification: (item: NotificationDTO) => void;
}

function _Notification(props: IProps) {
  const { userId, setVisible, handleGoToNotification } = props;
  const [isOpenDetail, setIsOpenDetail] = useState<boolean>(false);
  const [selectedNotification, setSelectedNotification] = useState<NotificationDTO | null>(null);

  const {
    data: ListNotificationByUserId,
    isLoading: LoadingListNotificationByUserId,
    refetch: refetchNotificationByUserId
  } = useGetNotificationByIdQuery(
    {
      userId: userId!,
      pageSize: 0,
      pageNumber: 0
    },
    { skip: !userId }
  );
  const [updateNotification, { isLoading: LoadingUpdateNotification }] = useUpdateNotificationMutation();
  const [removeListNotification, { isLoading: LoadingRemoveListNotification }] = useRemoveListNotificationMutation();

  const handleNotificationClick = async (item: NotificationDTO) => {
    try {
      await updateNotification({
        id: item.id,
        isRead: true,
        readDate: new Date()
      }).unwrap();
      setSelectedNotification(item);
      setIsOpenDetail(true);
      await refetchNotificationByUserId();
    } catch (error: any) {
      await HandleError(error);
    }
  };

  const handleRemoveNotification = async (item: NotificationDTO) => {
    try {
      await removeListNotification({
        ids: [item.id]
      }).unwrap();
      await refetchNotificationByUserId();
    } catch (error: any) {
      await HandleError(error);
    }
  };

  const notifications = (ListNotificationByUserId?.listPayload ?? []) as NotificationDTO[];

  const menuNotification = (
    <List
      min-width="100%"
      className="header-notifications-dropdown"
      itemLayout="horizontal"
      dataSource={notifications}
      renderItem={(item: NotificationDTO) => (
        <List.Item
          onClick={() => {
            handleNotificationClick(item);
          }}
          key={item?.id}
          style={{ background: "#fafafa", paddingLeft: 5, cursor: "pointer" }}
          actions={[
            <Button
              key={item?.id}
              type="text"
              size="small"
              icon={<CloseOutlined />}
              style={{ paddingLeft: 4 }}
              onClick={(e) => {
                e.stopPropagation();
                handleRemoveNotification(item);
              }}
              loading={LoadingRemoveListNotification}
            />
          ]}
        >
          <List.Item.Meta
            title={
              <span style={{ fontWeight: item.isRead ? "normal" : "bold" }}>
                {item?.title ? (item?.title.length > 100 ? item?.title.slice(0, 100) + "..." : item?.title) : "-"}
              </span>
            }
            description={
              item?.mainContent
                ? item?.mainContent.length > 100
                  ? item?.mainContent.slice(0, 100) + "..."
                  : item?.mainContent
                : "-"
            }
          />
        </List.Item>
      )}
    />
  );

  return (
    <div className={"notification"}>
      <Row>
        <Col span={24}>
          <Spin spinning={LoadingListNotificationByUserId || LoadingUpdateNotification} size="large">
            {notifications.length === 0 ? (
              <Paragraph type="secondary">Không có thông báo nào.</Paragraph>
            ) : (
              menuNotification
            )}
          </Spin>
        </Col>
      </Row>
      <ModalContent visible={isOpenDetail} setVisible={setIsOpenDetail} title={"Thông báo"} width={"800px"}>
        {selectedNotification && (
          <NotificationDetails
            setVisible={setIsOpenDetail}
            notification={selectedNotification}
            setIsOpenNotification={setVisible}
            handleGoToNotification={handleGoToNotification}
          />
        )}
      </ModalContent>
    </div>
  );
}

export const Notification = WithErrorBoundaryCustom(_Notification);
