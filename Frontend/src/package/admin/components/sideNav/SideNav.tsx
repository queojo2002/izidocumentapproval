import { newLogoDPD } from "@admin/asset/logo";
import { dashboard, taiLieuMau } from "@admin/components";
import * as Icons from "@ant-design/icons";
import { Image, Menu, Spin, Tooltip } from "antd";
import { MenuProps } from "rc-menu";
import React, { useEffect } from "react";
import { NavLink, useLocation } from "react-router-dom";
import { useGetGeneralInformationByIdQuery } from "~/API/services/GeneralInformation.service";
import { useGetListMappingMenuByUserQuery } from "~/API/services/Navigation.service";
import "./style.css";
interface IProps {
  isOpenSideBar: boolean;
}
function getIconComponent(iconName?: string) {
  if (!iconName) return <Icons.AppstoreOutlined style={{ fontSize: 20 }} />;
  const IconComponent = (Icons as any)[iconName];
  return IconComponent ? (
    <IconComponent style={{ fontSize: 20 }} />
  ) : (
    <Icons.AppstoreOutlined style={{ fontSize: 20 }} />
  );
}

export const SideNav: React.FC<IProps> = ({ isOpenSideBar }) => {
  const { pathname } = useLocation();
  const setting = localStorage.getItem("setting")!;
  const color = JSON.parse(setting)?.PrimaryColor;
  const page = pathname?.replace("/", "/");

  const {
    data: GeneralInformationById,
    isLoading: loadingGeneralInformationById,
    refetch
  } = useGetGeneralInformationByIdQuery();

  const { data: ListMappingMenu, isLoading: LoadingListMappingMenu } = useGetListMappingMenuByUserQuery({
    pageSize: 0,
    pageNumber: 0
  });

  const menuItems: MenuProps["items"] = [
    {
      label: (
        <div>
          <NavLink to="/admin/dashboard">
            <span
              className="anticon anticon-code icon ant-menu-item-icon"
              style={{
                background: page === "/admin/dashboard" ? color : "",
                margin: 0
              }}
            >
              {dashboard(color)}
            </span>
            <span className="label" style={{ display: isOpenSideBar ? "none" : "inline-block" }}>
              Trang chủ
            </span>
          </NavLink>
        </div>
      ),
      key: "item-1"
    },
    {
      label: (
        <div>
          <NavLink to="/admin/QUAN_LY_TAI_LIEU_MAU">
            <span
              className="anticon anticon-code icon ant-menu-item-icon"
              style={{
                background: page === "/admin/QUAN_LY_TAI_LIEU_MAU" ? color : "",
                margin: 0
              }}
            >
              {taiLieuMau(color)}
            </span>
            <span className="label" style={{ display: isOpenSideBar ? "none" : "inline-block" }}>
              Tài liệu mẫu
            </span>
          </NavLink>
        </div>
      ),
      key: "item-3"
    },
    ...(ListMappingMenu?.listPayload ?? []).map((items) => ({
      label: (
        <Tooltip key={items?.menuName} title={items?.menuName} color={"#87d068"} placement="rightTop">
          {!isOpenSideBar ? (
            <span
              style={{
                color: "#8c8c8c",
                fontWeight: 700,
                fontSize: 13,
                textTransform: "uppercase",
                display: "block",
                overflow: "hidden",
                marginLeft: -12
              }}
            >
              {items?.menuName}
            </span>
          ) : (
            <span
              style={{
                color: "#8c8c8c",
                fontWeight: 700,
                fontSize: 25,
                textTransform: "uppercase",
                display: "block",
                overflow: "hidden",
                marginLeft: -12
              }}
            >
              {items?.menuName?.charAt(0)}
            </span>
          )}
        </Tooltip>
      ),
      key: `submenu-${items?.id}`,
      children: items?.children?.map((item) => ({
        label: (
          <>
            {item?.typeMenu === 2 && (
              <div>
                <Tooltip title={item?.menuName} color={"#87d068"} placement="rightTop">
                  {!item.appId && !item.analystId ? (
                    <a href={item.url} target="_blank" rel="noopener noreferrer">
                      <span className="anticon anticon-code icon ant-menu-item-icon" style={{ margin: 0 }}>
                        {getIconComponent(item?.icon ?? "")}
                      </span>
                      <span
                        className="label"
                        style={{
                          display: isOpenSideBar ? "none" : "inline-block",
                          width: 120,
                          whiteSpace: "normal",
                          lineHeight: "normal",
                          wordSpacing: "normal",
                          padding: 0
                        }}
                      >
                        {item?.menuName}
                      </span>
                    </a>
                  ) : (
                    <NavLink
                      to={
                        item?.appId
                          ? `/admin/app/${item?.url?.toUpperCase()}`
                          : `/admin/analyst/${item?.url?.toUpperCase()}`
                      }
                    >
                      <span
                        className="anticon anticon-code icon ant-menu-item-icon"
                        style={{
                          background: page === `/admin/app/${item?.url?.toUpperCase()}` ? color : "",
                          margin: 0
                        }}
                      >
                        {getIconComponent(item?.icon ?? "")}
                      </span>
                      <span
                        className="label"
                        style={{
                          display: isOpenSideBar ? "none" : "inline-block",
                          width: 120,
                          whiteSpace: "normal",
                          lineHeight: "normal",
                          wordSpacing: "normal",
                          padding: 0
                        }}
                      >
                        {item?.menuName}
                      </span>
                    </NavLink>
                  )}
                </Tooltip>
              </div>
            )}
            {item?.typeMenu === 1 && (
              <div>
                <Tooltip title={item?.menuName} color={"#87d068"} placement="rightTop">
                  <NavLink to={item?.url}>
                    <span
                      className="anticon anticon-code icon ant-menu-item-icon"
                      style={{
                        background: page === item?.url ? color : "",
                        margin: 0
                      }}
                    >
                      {getIconComponent(item?.icon ?? "")}
                    </span>
                    <span
                      className="label"
                      style={{
                        display: isOpenSideBar ? "none" : "inline-block",
                        width: 120,
                        whiteSpace: "normal",
                        lineHeight: "normal",
                        wordSpacing: "normal",
                        padding: 0
                      }}
                    >
                      {item?.menuName}
                    </span>
                  </NavLink>
                </Tooltip>
              </div>
            )}
          </>
        ),
        key: `submenu-item-${item.id}`
      }))
    }))
  ];

  useEffect(() => {
    if (GeneralInformationById) {
      refetch();
    }
  }, [GeneralInformationById]);

  return (
    <Spin spinning={LoadingListMappingMenu || loadingGeneralInformationById} size={"large"}>
      <div className={`sidebar`}>
        <div className="brand" style={{ textAlign: "center" }}>
          {!isOpenSideBar ? (
            <Image
              src={
                GeneralInformationById?.payload?.logo
                  ? `data:image/png;base64,${GeneralInformationById.payload.logo}`
                  : undefined
              }
              preview={false}
              width={150}
              height={50}
              style={{
                objectFit: "contain"
              }}
            />
          ) : (
            <Image
              src={newLogoDPD}
              preview={false}
              width={40}
              height={40}
              style={{
                objectFit: "contain"
              }}
            />
          )}
        </div>
        <hr />
        <Spin spinning={false} size={"large"}>
          <Menu
            theme="light"
            mode="inline"
            items={menuItems}
            selectedKeys={pathname === "/admin/dashboard" ? ["item-1"] : []}
          />
        </Spin>
        {/* <div className="aside-footer">
          <div
            className="footer-box"
            style={{
              background: color
            }}
          >
            <span className="icon" style={{ color }}>
              <MyIcon type="icon-contact" fontSize={"20px"} />
            </span>
            <h6 style={{ display: isOpenSideBar ? "none" : "block" }}>Cần giúp đỡ?</h6>
            <p style={{ display: isOpenSideBar ? "none" : "block" }}>Vui lòng liên hệ chúng tôi</p>
            <Button
              style={{ display: isOpenSideBar ? "none" : "block" }}
              type="primary"
              className="ant-btn-block"
              onClick={async () => {
                await navigator.clipboard.writeText(InformationCompany.phone);
                message.success("Số điện thoại đã được copy vào bộ nhớ tạm");
              }}
            >
              {InformationCompany.phoneDisplay}
            </Button>
          </div>
        </div> */}
        <hr />
        <div></div>
      </div>
    </Spin>
  );
};
