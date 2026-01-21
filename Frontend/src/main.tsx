import { Auth0Provider } from "@auth0/auth0-react";
import { ConfigProvider, theme } from "antd";
import "antd/dist/reset.css";
import lang_vn from "antd/es/locale/vi_VN";
import dayjs from "dayjs";
import "dayjs/locale/vi";
import { createRoot } from "react-dom/client";
import { Provider } from "react-redux";
import { BrowserRouter } from "react-router-dom";
import AppRoot from "~/AppRoot";
import { store } from "~/app/store";
import { globalVariable } from "~/globalVariable";
import { reportWebVitals } from "~/reportWebVitals";
import "./i18n/request";
import "./index.css";
import "./styles/custom.css";
import "./styles/main.css";
import "./styles/responsive.css";

dayjs.locale("vi");
(() => {
  const initSetting = {
    PrimaryColor: "#1890ff",
    BorderRadius: 8,
    FontFamily: "",
    darkMode: false,
    compactAlgorithm: false,
    fixedNavbar: true,
    styleSideNav: "transparent",
    RandomPrimaryColorEachDay: false
  };
  if (!localStorage.getItem("setting")) {
    localStorage.setItem("setting", JSON.stringify(initSetting));
  }
})();

const localSetting = localStorage.getItem("setting")!;
const algorithm =
  JSON.parse(localSetting).darkMode && !JSON.parse(localSetting).compactAlgorithm
    ? theme.darkAlgorithm
    : JSON.parse(localSetting).darkMode && JSON.parse(localSetting).compactAlgorithm
    ? [theme.compactAlgorithm, theme.darkAlgorithm]
    : !JSON.parse(localSetting).darkMode && !JSON.parse(localSetting).compactAlgorithm
    ? theme.defaultAlgorithm
    : theme.compactAlgorithm;

const rootApp = (
  <Auth0Provider
    domain={globalVariable.domainAuth0}
    clientId={globalVariable.clientIdAuth0}
    authorizationParams={{
      redirect_uri: window.location.origin,
      audience: globalVariable.urlServerApi,
      scope: "openid profile email"
    }}
    cacheLocation="memory"
    useRefreshTokens={true}
    useRefreshTokensFallback={true}
    cookieDomain=".dpdtech.local"
  >
    <BrowserRouter>
      <Provider store={store}>
        <ConfigProvider
          locale={lang_vn}
          theme={{
            token: {
              colorIconHover: JSON.parse(localSetting)?.PrimaryColor || "#1890ff",
              colorPrimary: JSON.parse(localSetting)?.PrimaryColor || "#1890ff",
              colorLink: JSON.parse(localSetting)?.PrimaryColor || "#1890ff",
              borderRadius: JSON.parse(localSetting).BorderRadius || 8,
              fontFamily:
                JSON.parse(localSetting).FontFamily ||
                "-apple-system, BlinkMacSystemFont, 'Segoe UI', Roboto, 'Helvetica Neue', Arial, 'Noto Sans', sans-serif, 'Apple Color Emoji', 'Segoe UI Emoji', 'Segoe UI Symbol', 'Noto Color Emoji'"
            },
            algorithm: algorithm
          }}
        >
          <AppRoot />
        </ConfigProvider>
      </Provider>
    </BrowserRouter>
  </Auth0Provider>
);

const rootElement = document.getElementById("asp.net")!;
createRoot(rootElement).render(rootApp);
reportWebVitals(console.table);
