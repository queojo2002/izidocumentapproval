/* eslint-disable react-hooks/exhaustive-deps */
import {
  useGetNotificationByIdQuery,
  useReadAllNotificationMutation,
  useRemoveAllNotificationMutation
} from "@API/services/Notification.service";
import { useGetUserQuery } from "@API/services/UserApis.service";
import { HandleError, ModalContent, SideNavMobile } from "@admin/components";
import { SwitchDarkMode } from "@admin/components/header/SwitchDarkMode";
import {
  BellOutlined,
  ClearOutlined,
  EyeOutlined,
  LogoutOutlined,
  MenuFoldOutlined,
  MenuUnfoldOutlined,
  ReloadOutlined,
  SettingOutlined,
  UserOutlined
} from "@ant-design/icons";
import { useBreakPoint } from "@hooks/useBreakpoint";
import * as signalR from "@microsoft/signalr";
import { Badge, Button, Col, Drawer, Dropdown, Image, Menu, Row, Space, Spin, Typography } from "antd";
import { memo, useEffect, useState } from "react";
import { useNavigate } from "react-router-dom";
import { useGetGeneralInformationByIdQuery } from "~/API/services/GeneralInformation.service";
import { globalVariable } from "~/globalVariable";
import { DocumentDTO } from "~/models/documentDTO";
import { DocumentsInternalTextDTO } from "~/models/documentsInternalTextDTO";
import { DocumentsOutgoingTextDTO } from "~/models/documentsOutgoingTextDTO";
import { NotificationDTO } from "~/models/notificationDTO";
import TaskManagement from "~/models/taskDTO";
import { TransferOptions } from "~/package/admin/components/header/TransferOptions";
import { NewAndUpdateDataInApp } from "~/package/admin/features/app";
import { DocumentDetail, DocumentDetailIncoming, DocumentDetailInternal } from "~/package/admin/features/document";
import { TaskDetails } from "~/package/admin/features/task/components/TaskDetails";
import { deleteCookie, getCookie } from "~/units";
import { ACTION_ITEM, WORKFLOW_STATUS } from "~/units/constants";
import { Notification } from "../../features/notification/pages/Notification";
import ChatBot from "../ChatBot/chatBot";
import { DrawerContent } from "../DrawerContent/DrawerContent";
import "./Header.css";
import { HeaderAutoComplete } from "./HeaderAutoComplete";
import { toggler } from "./svg";
interface PropsHeader {
  isOpenSideBar: boolean;
  setIsOpenSideBar: (isOpenSideBar: boolean) => void;
}

function _Header({ isOpenSideBar, setIsOpenSideBar }: PropsHeader) {
  const navigate = useNavigate();
  const breakpoint = useBreakPoint();
  const jwt = getCookie("jwt");

  const [visibleDrawSetting, setVisibleDrawSetting] = useState(false);
  const [visibleDraw, setVisibleDraw] = useState(false);
  const [badgeCount, setBadgeCount] = useState(0);
  const [isOpenNotification, setIsOpenNotification] = useState<boolean>(false);
  const [appId, setAppId] = useState<string | undefined>(undefined);
  const [idTableNew, setIdTableNew] = useState<string | undefined>(undefined);
  const [action, setAction] = useState<number>(ACTION_ITEM.SEEN_DETAIL);
  const [isOpenNewAndUpdateDataInApp, setIsOpenNewAndUpdateDataInApp] = useState<boolean>(false);
  const [mountAddData, setMountAddData] = useState(false);
  const [isOpenTaskDetailsModal, setIsOpenTaskDetailsModal] = useState<boolean>(false);
  const [taskDetails, setTaskDetails] = useState<TaskManagement | undefined>(undefined);
  const [isOpenDocumentDetailsIncomingModal, setIsOpenDocumentDetailsIncomingModal] = useState<boolean>(false);
  const [isOpenDocumentDetailsInternalModal, setIsOpenDocumentDetailsInternalModal] = useState<boolean>(false);
  const [isOpenDocumentDetailsOutgoingModal, setIsOpenDocumentDetailsOutgoingModal] = useState<boolean>(false);
  const [documentIncomingTextId, setDocumentIncomingTextId] = useState<string | undefined>(undefined);
  const [documentIncomingText, setDocumentIncomingText] = useState<DocumentDTO | undefined>(undefined);
  const [documentInternalTextId, setDocumentInternalTextId] = useState<string | undefined>(undefined);
  const [documentInternalText, setDocumentInternalText] = useState<DocumentsInternalTextDTO | undefined>(undefined);
  const [documentOutgoingTextId, setDocumentOutgoingTextId] = useState<string | undefined>(undefined);
  const [documentOutgoingText, setDocumentOutgoingText] = useState<DocumentsOutgoingTextDTO | undefined>(undefined);

  const [removeAllNotification, { isLoading: LoadingRemoveAllNotification }] = useRemoveAllNotificationMutation();
  const [readAllNotification, { isLoading: LoadingReadAllNotification }] = useReadAllNotificationMutation();

  const { data: user } = useGetUserQuery({ fetch: false }, { skip: !jwt });

  const { data: GeneralInformation, isLoading: LoadingGeneralInformation } = useGetGeneralInformationByIdQuery();

  const menuUserActions = (
    <Menu
      style={{ padding: 10 }}
      items={[
        {
          label: (
            <Space direction="horizontal" size={"middle"} onClick={() => navigate("/admin/user/setting")}>
              <SettingOutlined />
              <Typography.Text>Cài đặt</Typography.Text>
            </Space>
          ),
          key: "1"
        },
        {
          label: (
            <Space
              direction="horizontal"
              size={"middle"}
              onClick={() => window.open("https://documents.iziwork.com.vn/", "_blank")}
            >
              <EyeOutlined />
              <Typography.Text>Hướng dẫn sử dụng</Typography.Text>
            </Space>
          ),
          key: "2"
        },
        {
          type: "divider"
        },
        {
          label: (
            <Space
              direction="horizontal"
              size={"middle"}
              onClick={() => {
                deleteCookie("jwt");
                return (window.location.href = globalVariable.pathNameLogin);
              }}
            >
              <LogoutOutlined></LogoutOutlined>
              <Typography.Text>Đăng xuất</Typography.Text>
            </Space>
          ),
          key: "3"
        }
      ]}
    />
  );

  const {
    data: ListNotificationByUserId,
    isLoading: LoadingListNotificationByUserId,
    refetch: refetchNotificationByUserId
  } = useGetNotificationByIdQuery(
    {
      userId: user?.payload.data.id ?? "",
      pageSize: 0,
      pageNumber: 0
    },
    { skip: !user?.payload.data.id }
  );

  const openDrawer = () => {
    setMountAddData(true);
    setIsOpenNewAndUpdateDataInApp(true);
  };

  const closeDrawer = () => {
    setIsOpenNewAndUpdateDataInApp(false);
  };

  const handleRemoveAllNotification = async () => {
    await removeAllNotification().unwrap();
    await refetchNotificationByUserId();
  };

  const handleReadAllNotification = async () => {
    await readAllNotification().unwrap();
    await refetchNotificationByUserId();
  };

  const handleGoToNotification = async (item: NotificationDTO) => {
    try {
      if (item?.appId && item?.itemId) {
        setAppId(item?.appId);
        setIdTableNew(item?.itemId);
        setAction(item?.statusActionApp === WORKFLOW_STATUS.DRAFT ? ACTION_ITEM.UPDATE : ACTION_ITEM.SEEN_DETAIL);
        openDrawer();
      } else if (item?.taskManagementId) {
        setIsOpenTaskDetailsModal(true);
        setTaskDetails(item?.taskManagement);
      } else if (item?.documentIncomingTextId) {
        setDocumentIncomingTextId(item?.documentIncomingTextId);
        setDocumentIncomingText(item?.documentsIncomingText);
        setIsOpenDocumentDetailsIncomingModal(true);
      } else if (item?.documentInternalTextId) {
        setDocumentInternalTextId(item?.documentInternalTextId);
        setDocumentInternalText(item?.documentsInternalText);
        setIsOpenDocumentDetailsInternalModal(true);
      } else if (item?.documentOutgoingTextId) {
        setDocumentOutgoingTextId(item?.documentOutgoingTextId);
        setDocumentOutgoingText(item?.documentsOutgoingText);
        setIsOpenDocumentDetailsOutgoingModal(true);
      }
      setIsOpenNotification(false);
      navigate(item?.url ?? "");
    } catch (error: any) {
      await HandleError(error);
    }
  };

  const updateNotifications = () => {
    let totalBadgeCount = 0;

    const userNotifications = ListNotificationByUserId?.listPayload || [];

    const unreadNotifications = userNotifications.filter((x) => x.isRead === false);

    totalBadgeCount = unreadNotifications.length;
    setBadgeCount(totalBadgeCount);
  };

  const renderMobileHeader = () => (
    <div className="header-mobile">
      <div style={{ textAlign: "center" }}>
        <Image
          src={
            GeneralInformation?.payload?.logo ? `data:image/png;base64,${GeneralInformation.payload.logo}` : undefined
          }
          preview={false}
          width={150}
          height={40}
          style={{ objectFit: "contain" }}
        />
      </div>

      <div className="header-mobile-search">
        <HeaderAutoComplete width="300px" fullWidth={false} />
      </div>

      <div className="header-mobile-actions">
        <Space size="large" align="center">
          <a
            style={{ padding: 0, margin: 0 }}
            href="javascript:void(0)"
            className="sidebar-toggler"
            onClick={() => {
              setVisibleDraw(true);
            }}
          >
            {toggler}
          </a>

          <a onClick={() => setIsOpenNotification(true)} href="javascript:void(0)">
            <Badge count={badgeCount} offset={[2, 0]} showZero={false} color="red">
              <BellOutlined style={{ fontSize: "24px" }} />
            </Badge>
          </a>

          <Dropdown overlay={menuUserActions} trigger={["click"]}>
            <UserOutlined
              style={{
                fontSize: 22,
                cursor: "pointer",
                color: JSON.parse(localStorage.getItem("setting") || "")?.PrimaryColor
              }}
            />
          </Dropdown>

          <SwitchDarkMode />
        </Space>
      </div>
    </div>
  );

  const renderTabletHeader = () => (
    <div className="header-tablet">
      <div style={{ textAlign: "center" }}>
        <Image
          src={
            GeneralInformation?.payload?.logo ? `data:image/png;base64,${GeneralInformation.payload.logo}` : undefined
          }
          preview={false}
          width={150}
          height={40}
          style={{ objectFit: "contain" }}
        />
      </div>

      <div className="header-tablet-search">
        <HeaderAutoComplete width="400px" fullWidth={false} />
      </div>

      <div className="header-tablet-actions">
        <Space size="large" align="center">
          {/* Menu */}
          <a
            style={{ padding: 0, margin: 0 }}
            href="javascript:void(0)"
            className="sidebar-toggler"
            onClick={() => {
              setVisibleDraw(true);
            }}
          >
            {toggler}
          </a>

          {/* Notification */}
          <a onClick={() => setIsOpenNotification(true)} href="javascript:void(0)">
            <Badge count={badgeCount} offset={[2, 0]} showZero={false} color="red">
              <BellOutlined style={{ fontSize: "24px" }} />
            </Badge>
          </a>

          {/* User */}
          <Dropdown overlay={menuUserActions} trigger={["click"]}>
            <UserOutlined
              style={{
                fontSize: 22,
                cursor: "pointer",
                color: JSON.parse(localStorage.getItem("setting") || "")?.PrimaryColor
              }}
            />
          </Dropdown>

          {/* Dark mode */}
          <SwitchDarkMode />
        </Space>
      </div>
    </div>
  );

  const renderDesktopHeader = () => (
    <Row>
      <Col span={24} md={12} hidden={breakpoint.isMobile || breakpoint.isTablet} style={{ paddingTop: 10 }}>
        <Space direction="horizontal" size={"large"} align="center">
          {isOpenSideBar ? (
            <MenuUnfoldOutlined
              style={{
                fontSize: 28,
                cursor: "pointer",
                color: JSON.parse(localStorage.getItem("setting") || "")?.PrimaryColor
              }}
              onClick={() => {
                setIsOpenSideBar(false);
                localStorage.setItem("isOpenSideBar", "false");
              }}
            />
          ) : (
            <MenuFoldOutlined
              style={{
                fontSize: 28,
                cursor: "pointer",
                color: JSON.parse(localStorage.getItem("setting") || "")?.PrimaryColor
              }}
              onClick={() => {
                setIsOpenSideBar(true);
                localStorage.setItem("isOpenSideBar", "true");
              }}
            />
          )}

          <HeaderAutoComplete width="400px" fullWidth={false} />
        </Space>
      </Col>

      <Col span={24} md={12} className="header-control" style={{ paddingTop: 10 }}>
        <Space size="middle" wrap={false}>
          <Spin spinning={LoadingListNotificationByUserId}>
            <Badge count={badgeCount} showZero={false} color="red">
              <button
                onClick={() => setIsOpenNotification(true)}
                style={{
                  all: "unset",
                  transform: "scale(1.5)",
                  display: "flex",
                  alignItems: "center",
                  justifyContent: "center",
                  cursor: "pointer"
                }}
              >
                <BellOutlined style={{ fontSize: "24px" }} />
              </button>
            </Badge>
          </Spin>

          <Dropdown overlay={menuUserActions} trigger={["click"]}>
            <Button
              type={"link"}
              icon={
                <UserOutlined
                  style={{
                    fontSize: 28,
                    cursor: "pointer",
                    color: JSON.parse(localStorage.getItem("setting") || "")?.PrimaryColor
                  }}
                />
              }
            >
              <Typography.Text>{user?.payload?.data?.fullName}</Typography.Text>
            </Button>
          </Dropdown>
          <SwitchDarkMode />
          <TransferOptions setVisibleDrawSetting={setVisibleDrawSetting} visibleDrawSetting={visibleDrawSetting} />
        </Space>
      </Col>
    </Row>
  );

  useEffect(() => {
    updateNotifications();
  }, [ListNotificationByUserId?.listPayload]);

  useEffect(() => {
    const connection = new signalR.HubConnectionBuilder()
      .withUrl(`${globalVariable.urlServerApi}/hubs/notification`, {
        accessTokenFactory: () => jwt,
        transport: signalR.HttpTransportType.WebSockets
      })
      .withAutomaticReconnect()
      .build();

    connection.start().catch((err) => {
      connection.stop();
    });

    connection.on("NewNotification", () => {
      refetchNotificationByUserId();
    });
  }, [jwt]);

  return (
    <Spin spinning={LoadingGeneralInformation}>
      <div
        style={{
          display: "flex",
          flexDirection: "column",
          gap: "12px",
          position: "fixed",
          right: "20px",
          top: "80px",
          zIndex: 1000,
          bottom: "80px",
          alignItems: "center"
        }}
      >
        <ChatBot />
      </div>

      <DrawerContent
        open={isOpenDocumentDetailsOutgoingModal}
        onClose={() => setIsOpenDocumentDetailsOutgoingModal(false)}
        title={documentIncomingText?.referenceNumber ?? ""}
        width={"100%"}
      >
        <DocumentDetail
          visible={isOpenDocumentDetailsOutgoingModal}
          setVisible={setIsOpenDocumentDetailsOutgoingModal}
          document={documentOutgoingText || ({} as DocumentsOutgoingTextDTO)}
          id={documentOutgoingTextId}
          refetch={refetchNotificationByUserId}
          action={action}
        />
      </DrawerContent>

      <DrawerContent
        open={isOpenDocumentDetailsIncomingModal}
        onClose={() => setIsOpenDocumentDetailsIncomingModal(false)}
        title={documentIncomingText?.referenceNumber ?? ""}
        width={"100%"}
      >
        <DocumentDetailIncoming
          setVisible={setIsOpenDocumentDetailsIncomingModal}
          visible={isOpenDocumentDetailsIncomingModal}
          document={documentIncomingText || ({} as DocumentDTO)}
          refetchIncomingText={refetchNotificationByUserId}
          id={documentIncomingTextId}
          refetch={refetchNotificationByUserId}
          action={action}
        />
      </DrawerContent>

      <DrawerContent
        open={isOpenDocumentDetailsInternalModal}
        onClose={() => setIsOpenDocumentDetailsInternalModal(false)}
        title={documentInternalText?.referenceNumber ?? ""}
        width={"100%"}
      >
        <DocumentDetailInternal
          setVisible={setIsOpenDocumentDetailsInternalModal}
          visible={isOpenDocumentDetailsInternalModal}
          document={documentInternalText || ({} as DocumentsInternalTextDTO)}
          id={documentInternalTextId}
          refetch={refetchNotificationByUserId}
          action={action}
        />
      </DrawerContent>

      {mountAddData && (
        <NewAndUpdateDataInApp
          appId={appId}
          idTableNew={idTableNew}
          setVisible={closeDrawer}
          visible={isOpenNewAndUpdateDataInApp}
          refetchAppFieldByAppCode={() => {}}
          action={action}
          onAfterClose={() => setMountAddData(false)}
        />
      )}

      <ModalContent
        visible={isOpenTaskDetailsModal}
        setVisible={setIsOpenTaskDetailsModal}
        title="Chi tiết công việc"
        width="80%"
      >
        <TaskDetails
          task={taskDetails || ({} as TaskManagement)}
          refetch={refetchNotificationByUserId}
          setTask={setTaskDetails}
        />
      </ModalContent>

      <DrawerContent
        visible={isOpenNotification}
        placement={"right"}
        title={
          <div style={{ display: "flex", justifyContent: "space-between", alignItems: "center" }}>
            <span>Thông báo</span>
            <Space>
              <Button
                style={{ marginRight: 10, height: 35 }}
                danger
                type="primary"
                icon={<ClearOutlined />}
                onClick={handleRemoveAllNotification}
                loading={LoadingRemoveAllNotification}
              >
                Xóa tất cả
              </Button>
              <Button
                style={{ marginRight: 10, height: 35 }}
                type="primary"
                icon={<EyeOutlined />}
                onClick={handleReadAllNotification}
                loading={LoadingReadAllNotification}
              >
                Xem tất cả
              </Button>
              <Button
                style={{ marginRight: 10, height: 35 }}
                type="default"
                icon={<ReloadOutlined />}
                onClick={() => {
                  refetchNotificationByUserId();
                }}
              >
                Tải lại
              </Button>
            </Space>
          </div>
        }
        width={"800px"}
        onClose={() => {
          setIsOpenNotification(false);
        }}
      >
        <Notification
          setVisible={setIsOpenNotification}
          userId={user?.payload.data.id}
          handleGoToNotification={handleGoToNotification}
        />
      </DrawerContent>

      <Drawer
        title="Menu"
        placement={"left"}
        onClose={() => {
          setVisibleDraw(false);
        }}
        open={visibleDraw}
        width={"80%"}
      >
        <SideNavMobile setVisibleDraw={setVisibleDraw} visibleDraw={visibleDraw} />
      </Drawer>

      {breakpoint.isMobile ? renderMobileHeader() : breakpoint.isTablet ? renderTabletHeader() : renderDesktopHeader()}
    </Spin>
  );
}

export const Header = memo(_Header);
