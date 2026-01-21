/* eslint-disable jsx-a11y/label-has-associated-control */
/* eslint-disable jsx-a11y/no-static-element-interactions */
/* eslint-disable jsx-a11y/click-events-have-key-events */
import { newLogoDPD } from "@admin/asset/logo";
import { AlignRightOutlined, CalendarOutlined, FormOutlined, WalletOutlined } from "@ant-design/icons";
import WithErrorBoundaryCustom from "@units/errorBounDary/WithErrorBoundaryCustom";
import { Card, Col, Row, Spin } from "antd";
import { useEffect } from "react";
import { useNavigate } from "react-router-dom";

import { useGetListMenuByUserQuery } from "~/API/services/Menu.service";
import "/src/styles/dashboard.css";
function _DashBoardLayout() {
  const navigate = useNavigate();
  const { data: listApp } = useGetListMenuByUserQuery({ pageNumber: 0, pageSize: 0 });
  const apps = listApp?.listPayload?.flatMap((item) => item.children || []) || [];

  useEffect(() => {
    if (apps.length > 0) {
      positionAppsInCircle(".app-circle", apps.length, 350); // radius = 220px
    }

    positionItemsInArc(".boxitems0", 280, 200, 250);
    positionItemsInArc(".boxitems1", 280, 290, 340);
    positionItemsInArc(".boxitems2", 280, 20, 70);
    positionItemsInArc(".boxitems3", 280, 100, 170);

    positionItemsInArc(".boxitems0", 280, 200, 250); // Trên
    positionItemsInArc(".boxitems1", 280, 290, 340); // Phải
    positionItemsInArc(".boxitems2", 280, 20, 70); // Dưới
    // positionItemsInArc(".boxitems3", 280, 100, 170); // Trái

    positionItemsInArc(".boxitemss1", 280, 110, 160);
    positionItemsInArc(".boxitemss2", 360, 120, 150);
    // Lớp xa hơn
    // Lớp xa hơn
    // positionItemsInArc(".outer", 270, 230, 270);

    function positionAppsInCircle(containerSelector: string, count: number, radius: number) {
      const container = document.querySelector(containerSelector);
      if (!container) return;

      const items = container.querySelectorAll(".app-item");
      if (items.length === 0) return;

      const angleStep = (2 * Math.PI) / count; // Góc chia đều

      items.forEach((item, i) => {
        const angle = i * angleStep - Math.PI / 2; // Bắt đầu từ trên cùng
        const x = radius * Math.cos(angle);
        const y = radius * Math.sin(angle);

        (item as HTMLElement).style.transform = `translate(${x}px, ${y}px)`;
      });
    }
    function positionItemsInArc(containerSelector: string, radius: number, startAngleDeg: number, endAngleDeg: number) {
      const container = document.querySelector(containerSelector);
      if (!container) return;

      const items = container.querySelectorAll(".boxitem");
      const count = items.length;
      if (count === 0) return;

      const startAngle = (startAngleDeg * Math.PI) / 180;
      const endAngle = (endAngleDeg * Math.PI) / 180;

      let angleStep = 0;
      let start = startAngle;

      if (count === 1) {
        start = (startAngle + endAngle) / 2;
      } else {
        angleStep = (endAngle - startAngle) / (count - 1);
      }

      items.forEach((item, i) => {
        const angle = start + angleStep * i;
        const x = radius * Math.cos(angle);
        const y = radius * Math.sin(angle);
        (item as HTMLElement).style.transform = `translate(${x}px, ${y}px) scale(1)`;
      });
    }
  }, [apps]);

  return (
    <Spin spinning={false}>
      <div className="layout-content">
        <Row gutter={[24, 0]}>
          <Col xs={24} md={24} sm={24} lg={24} xl={24} className="mb-24">
            <Card bordered={false} className="criclebox card-info-2 h-full">
              <body className="body-container">
                <div className="circle-container">
                  <div className="wrapper-conten" id="wrapper-conten">
                    <div className="wrapper" id="wrapper">
                      <div className="box box1" data-index="0">
                        <FormOutlined className="icon" />
                        QUẢN LÝ CÔNG VIỆC
                      </div>

                      <div className="box box2" data-index="1">
                        <AlignRightOutlined className="icon" />
                        TÀI LIỆU
                      </div>
                      <div className="box box3" data-index="2">
                        <WalletOutlined className="icon" />
                        QUẢN LÝ ỨNG DỤNG
                      </div>
                      <div className="box box4" data-index="3">
                        <CalendarOutlined className="icon" />
                        QUẢN LÝ HỆ THỐNG
                      </div>
                    </div>
                    <div className="app-circle">
                      {apps.map((app: any) => (
                        <div
                          key={app.id}
                          className="app-item"
                          onClick={() => navigate("/admin/app/" + app.url)} // dùng react-router-dom navigate
                          style={{ cursor: "pointer" }}
                        >
                          {app.name}
                        </div>
                      ))}
                    </div>

                    {/* <div className="boxitems boxitems0 info active">
                      <div
                        className="boxitem"
                        onClick={() => onNavigate("MENU_THONG_TIN_CONG_TY", "/admin/MENU_THONG_TIN_CONG_TY")}
                      >
                        <InfoCircleOutlined className="icon-large" />
                        <label id="boxitem-lable">Thông tin đơn vị</label>
                      </div>
                    </div>
                    <div className="boxitems boxitems1 Managerchung active">
                      <div
                        className="boxitem"
                        onClick={() => onNavigate("MENU_DON_VI_PHONG_BAN", "/admin/MENU_DON_VI_PHONG_BAN")}
                      >
                        <DeploymentUnitOutlined className="icon-large" />
                        <label id="boxitem-lable">Đơn vị/phòng ban</label>
                      </div>
                      <div
                        className="boxitem"
                        onClick={() => onNavigate("MENU_LOAI_NGUOI_DUNG", "/admin/MENU_LOAI_NGUOI_DUNG")}
                      >
                        <UsergroupAddOutlined className="icon-large" />
                        <label id="boxitem-lable">Loại người dùng</label>
                      </div>
                      <div className="boxitem" onClick={() => onNavigate("MENU_NGUOI_DUNG", "/admin/MENU_NGUOI_DUNG")}>
                        <UserOutlined className="icon-large" />
                        <label id="boxitem-lable">Người dùng</label>
                      </div>
                      <div
                        className="boxitem"
                        onClick={() => onNavigate("MENU_QUYEN_NGUOI_DUNG", "/admin/MENU_QUYEN_NGUOI_DUNG")}
                      >
                        <SlackSquareOutlined className="icon-large" />
                        <label id="boxitem-lable">Quyền người dùng</label>
                      </div>
                    </div>
                    <div className="boxitems boxitems2 daiary active">
                      <div
                        className="boxitem"
                        onClick={() => onNavigate("QUAN_LY_NHAT_KY_APP", "/admin/QUAN_LY_NHAT_KY_APP")}
                      >
                        <BookOutlined className="icon-large" />
                        <label id="boxitem-lable">Nhật ký ứng dụng</label>
                      </div>
                    </div>
                    <div className="boxitems boxitems3 manager active">
                      <div className="boxitems boxitemss1 active">
                        <div
                          className="boxitem inner"
                          onClick={() => onNavigate("QUAN_LY_TRUONG_DU_LIEU", "/admin/QUAN_LY_TRUONG_DU_LIEU")}
                        >
                          <DatabaseOutlined className="icon-large" />
                          <label id="boxitem-lable">Trường dữ liệu</label>
                        </div>
                        <div
                          className="boxitem inner"
                          onClick={() => onNavigate("QUAN_LY_CATEGORY", "/admin/QUAN_LY_CATEGORY")}
                        >
                          <BarChartOutlined className="icon-large" />
                          <label id="boxitem-lable">Danh mục</label>
                        </div>
                        <div className="boxitem inner" onClick={() => onNavigate("QUAN_LY_APP", "/admin/QUAN_LY_APP")}>
                          <AppstoreOutlined className="icon-large" />
                          <label id="boxitem-lable">Ứng dụng</label>
                        </div>

                        <div
                          className="boxitem inner"
                          onClick={() => onNavigate("QUAN_LY_MENU_DONG", "/admin/QUAN_LY_MENU_DONG")}
                        >
                          <MenuOutlined className="icon-large" />
                          <label id="boxitem-lable">Menu</label>
                        </div>
                      </div>
                      <div className="boxitems boxitemss2 active">
                        <div
                          className="boxitem outer"
                          onClick={() => onNavigate("QUAN_LY_BAO_CAO", "/admin/QUAN_LY_BAO_CAO")}
                        >
                          <TranslationOutlined className="icon-large" />
                          <label id="boxitem-lable">Báo cáo</label>
                        </div>
                        <div
                          className="boxitem outer"
                          onClick={() => onNavigate("QUAN_LY_QUY_TRINH", "/admin/QUAN_LY_QUY_TRINH")}
                        >
                          <FileDoneOutlined className="icon-large" />
                          <label id="boxitem-lable">Quy trình</label>
                        </div>
                        <div
                          className="boxitem outer"
                          onClick={() => onNavigate("QUAN_LY_DU_LIEU_ANH_XA", "/admin/QUAN_LY_DU_LIEU_ANH_XA")}
                        >
                          <FileDoneOutlined className="icon-large" />
                          <label id="boxitem-lable">Dữ liệu ánh xạ</label>
                        </div>
                      </div>
                    </div> */}
                    <img className="center-logo" src={newLogoDPD} alt="DPDTECH logo" />
                  </div>
                </div>
                {/* <div className="ring-container">
                  <div className="work-notifications">
                    <h3>🔔 Thông báo công việc</h3>
                    <div className="notification-list">
                      {isLoading ? (
                        <p>Đang tải...</p>
                      ) : notifications.length === 0 ? (
                        <p>Không có thông báo nào</p>
                      ) : (
                        notifications
                          .sort(
                            (a, b) => new Date(b.createdDate ?? "").getTime() - new Date(a.createdDate ?? "").getTime()
                          )
                          .slice(0, 6)
                          .map((item) => (
                            <div
                              key={item.id}
                              className={`notification-item ${item.isRead ? "" : "unread"} ${
                                item.title?.toLowerCase().includes("quá hạn") ? "urgent" : ""
                              }`}
                            >
                              <span className="time">
                                {new Date(item.createdDate ?? "").toLocaleString("vi-VN", {
                                  hour: "2-digit",
                                  minute: "2-digit",
                                  day: "2-digit",
                                  month: "2-digit"
                                })}
                              </span>
                              <p className="text">
                                <b>{item.title || "Thông báo"}:</b> {item.mainContent}
                              </p>
                            </div>
                          ))
                      )}
                    </div>
                  </div>
                </div> */}
              </body>
            </Card>
          </Col>
        </Row>
      </div>
    </Spin>
  );
}

export const DashBoardLayout = WithErrorBoundaryCustom(_DashBoardLayout);
