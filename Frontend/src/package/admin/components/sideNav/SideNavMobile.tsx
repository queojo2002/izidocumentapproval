import { MyIcon } from "@admin/components";
import * as Icons from "@ant-design/icons";
import { Divider, Image, Menu, MenuProps, Spin, Typography } from "antd";
import React from "react";
import { NavLink, useLocation } from "react-router-dom";
import { useGetGeneralInformationByIdQuery } from "~/API/services/GeneralInformation.service";
import { useGetListMappingMenuByUserQuery } from "~/API/services/Navigation.service";
import WithErrorBoundaryCustom from "~/units/errorBounDary/WithErrorBoundaryCustom";
interface IProps {
  visibleDraw: boolean;
  setVisibleDraw: (value: boolean) => void;
}

type MenuItem = Required<MenuProps>["items"][number];

function getItem(
  label: React.ReactNode,
  key: React.Key,
  icon?: React.ReactNode,
  children?: MenuItem[],
  type?: "group"
): MenuItem {
  return {
    key,
    icon,
    children,
    label,
    type
  } as MenuItem;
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
function _SideNavMobile(props: IProps) {
  const { pathname } = useLocation();
  const { visibleDraw, setVisibleDraw } = props;
  const setting = localStorage.getItem("setting")!;
  const color = JSON.parse(setting)?.PrimaryColor;
  const page = pathname?.replace("/", "");

  const handleVisibleDraw = () => {
    if (visibleDraw) {
      setVisibleDraw(false);
    }
  };

  const { data: GeneralInformation, isLoading: LoadingGeneralInformation } = useGetGeneralInformationByIdQuery();

  const { data: ListMappingMenu, isLoading: LoadingListMappingMenu } = useGetListMappingMenuByUserQuery({
    pageSize: 0,
    pageNumber: 0
  });

  const elementMenu = ListMappingMenu?.listPayload?.map((items, index) =>
    getItem(
      items?.menuName,
      `submenu-${index + 1}`,
      null,
      items?.children?.map((item) =>
        getItem(
          <NavLink
            to={
              item?.appId
                ? `/admin/app/${item?.url?.toUpperCase()}`
                : item?.analystId
                ? `/admin/analyst/${item?.url?.toUpperCase()}`
                : item?.url
            }
            onClick={() => {
              handleVisibleDraw();
            }}
          >
            <Typography.Text
              strong
              style={{
                color: page === item.url ? color : ""
              }}
            >
              {item?.menuName}
            </Typography.Text>
          </NavLink>,
          `submenu-item-${item.url}`,
          <span style={{ paddingLeft: 30 }}>{getIconComponent(item?.icon ?? "")}</span>
        )
      )
    )
  );

  const menuSideNavMobile: MenuItem[] = [
    getItem(
      <NavLink
        to="/admin/dashboard"
        onClick={() => {
          handleVisibleDraw();
        }}
      >
        <Typography.Text
          strong
          style={{
            color: page === "admin/dashboard" ? color : ""
          }}
        >
          Trang chủ
        </Typography.Text>
      </NavLink>,
      "1",
      <MyIcon type={"icon-dashboard"} fontSize={"20px"} fill={color} />
    ),
    ...(elementMenu || [])
  ];

  return (
    <Spin spinning={LoadingGeneralInformation || LoadingListMappingMenu}>
      <div className="SideNavMobile">
        <div className="brand" style={{ textAlign: "center" }}>
          <Image
            src={
              GeneralInformation?.payload?.logo ? `data:image/png;base64,${GeneralInformation.payload.logo}` : undefined
            }
            preview={false}
            width={150}
            height={100}
            style={{ objectFit: "contain" }}
          />
        </div>
        <Divider />
        <Spin spinning={LoadingListMappingMenu} size={"large"}>
          <Menu mode={"inline"} items={menuSideNavMobile} />
        </Spin>
      </div>
    </Spin>
  );
}

export const SideNavMobile = WithErrorBoundaryCustom(_SideNavMobile);
