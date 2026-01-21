import { Footer, Header, SideNav } from "@admin/components";
import { LoadingProgress } from "@units/loading/LoadingProgress";
import { Layout } from "antd";
import React, { Suspense, useEffect, useState } from "react";
import { Routes } from "react-router-dom";
import { useBreakPoint } from "~/hooks/useBreakpoint";

const { Header: AntHeader, Content, Sider } = Layout;

interface IProps {
  children: React.ReactNode;
}

export const Main: React.FC<IProps> = ({ children }) => {
  const breakPoint = useBreakPoint();
  const [isOpenSideBar, setIsOpenSideBar] = useState(false);
  const setting = JSON.parse(localStorage.getItem("setting")!);
  const { styleSideNav, darkMode } = setting;

  useEffect(() => {
    const savedState = localStorage.getItem("isOpenSideBar");

    if (savedState !== null) {
      setIsOpenSideBar(savedState === "true");
    }
  }, [location.pathname]);

  return (
    <Layout
      className={`layout-dashboard`}
      style={{
        minHeight: "100vh"
      }}
    >
      <Sider
        width={240}
        hidden={isOpenSideBar || !breakPoint.isDesktop}
        theme="light"
        breakpoint="lg"
        collapsedWidth="0"
        className={`sider-primary ant-layout-sider-primary  ${styleSideNav === "#8a6b6b" ? "active-route" : ""}`}
        style={{
          backgroundColor: darkMode ? "rgba(49, 53, 65, 1)" : "#ffffff",
          margin: "0px 0 0 0px",
          borderRight: "1px solid rgba(0, 0, 0, 0.12)",
          minHeight: "100vh"
        }}
      >
        <SideNav isOpenSideBar={isOpenSideBar} />
      </Sider>
      <Layout
        style={{
          marginLeft: breakPoint.isDesktop ? (isOpenSideBar ? 0 : 235) : 0,
          backgroundColor: darkMode ? "rgba(49, 53, 65, 1)" : "#f4f7fe"
        }}
      >
        <AntHeader
          style={{
            backgroundColor: darkMode ? "rgba(49, 53, 65, 1)" : "#ffffff"
          }}
        >
          <Header isOpenSideBar={isOpenSideBar} setIsOpenSideBar={setIsOpenSideBar} />
        </AntHeader>

        <Content className="content-ant">
          <Suspense
            fallback={
              <div
                style={{
                  display: "grid",
                  placeItems: "center",
                  zIndex: "999",
                  width: "100%",
                  height: "100%",
                  backgroundColor: darkMode ? "rgba(31, 37, 39, 1)" : "#f4f7fe"
                }}
              >
                <LoadingProgress isDarkMode={darkMode} />
              </div>
            }
          >
            <Routes>{children}</Routes>
          </Suspense>
        </Content>
        <Footer />
      </Layout>
    </Layout>
  );
};
