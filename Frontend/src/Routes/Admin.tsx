import { Main } from "@admin/components";
import Loading from "@units/loading/loading";
import { Button, Result, Spin } from "antd";
import React, { Suspense, useEffect } from "react";
import { Route, Routes, useLocation, useNavigate } from "react-router-dom";
import { useGetListAnalystQuery } from "~/API/services/Analyst.service";
import { useGetListAppQuery } from "~/API/services/App.service";
import { useGetListMappingMenuByUserQuery, useGetListNavigationQuery } from "~/API/services/Navigation.service";
import { globalVariable } from "~/globalVariable";
import { MappingMenuDTO } from "~/models/MappingMenuDTO";
import { AppViewOnTab } from "~/package/admin/features/app/components/AppViewOnTab";
import { PrivateRoutes, PublicRoutes, WithAuthorization } from "~/package/admin/routes";
import {
  AccountingBalanceSheets,
  AccrualBalanceSheet,
  AnalystDynamic,
  AnnouncementPage,
  App,
  AppDetails,
  AppLog,
  BusinessActivityResultPage,
  BusinessPlanActualPage,
  BusinessPlanPage,
  CashFlow,
  Category,
  CompanyInfo,
  ConfidentialLevelPage,
  Dashboard,
  Document,
  DocumentDraft,
  DocumentsIncomingText,
  DocumentsInternalText,
  DocumentTemplate,
  DocumentTypePage,
  Explanation,
  Field,
  FinancialAccount,
  Formula,
  GeneralInformation,
  GeneralJournals,
  GeneralJournalsDraft,
  GeneralJournalType,
  GeneralSettingsPage,
  KHMasterData,
  Menu,
  ObjectMaster,
  PartnerPage,
  PLMasterData,
  Profile,
  RenderAnalystDynamic,
  RenderComponentsDynamic,
  Role,
  Signature,
  Status,
  Task,
  TermLock,
  TrialRegistrations,
  Unit,
  UnitOfMeasure,
  UrgencyLevelPage,
  UserType,
  VatRate,
  WorkflowTemplate
} from "~/Routes/ListComponentLazy";
import { LoginAdminLayout, UserManage, UserSetting } from "~/Routes/listComponetsLazyAdmin";
import { getCookie } from "~/units";

type MenuComponentMap = {
  [key: string]: React.ReactNode | React.FC<any>;
};

export function Admin() {
  const navigate = useNavigate();
  const path = useLocation();
  const jwt = getCookie("jwt");

  const { data, refetch: refetchMappingMenu } = useGetListMappingMenuByUserQuery(
    { pageNumber: 0, pageSize: 0 },
    {
      skip: !jwt
    }
  );

  const menuMap = data?.listPayload?.map((item) => item.children)?.flat() as MappingMenuDTO[];

  const {
    data: ListApp,
    refetch: refetchApp,
    isLoading: LoadingListApp,
    isFetching: FetchingListApp
  } = useGetListAppQuery({ pageNumber: 0, pageSize: 0 }, { skip: !jwt });

  const {
    data: ListNavigation,
    refetch: refetchNavigation,
    isLoading: LoadingListNavigation,
    isFetching: FetchingListNavigation
  } = useGetListNavigationQuery(
    {
      pageNumber: 0,
      pageSize: 0
    },
    { skip: !jwt }
  );

  const {
    data: ListAnalyst,
    refetch: refetchAnalyst,
    isLoading: LoadingListAnalyst,
    isFetching: FetchingListAnalyst
  } = useGetListAnalystQuery({ pageNumber: 0, pageSize: 0 }, { skip: !jwt });

  const menuComponentMap: MenuComponentMap = {
    QUAN_LY_DU_LIEU_ANH_XA: <GeneralJournalsDraft />,
    QUAN_LY_APP: <App />,
    QUAN_LY_UNG_DUNG_CHI_TIET: <AppDetails />,
    QUAN_LY_CATEGORY: <Category />,
    QUAN_LY_QUY_TRINH: <WorkflowTemplate />,
    QUAN_LY_MENU_DONG: <Menu />,
    QUAN_LY_TRUONG_DU_LIEU: <Field />,
    QUAN_LY_NHAT_KY_APP: <AppLog />,
    QUAN_LY_BAO_CAO: <AnalystDynamic />,
    MENU_DON_VI_PHONG_BAN: <Unit />,
    MENU_LOAI_NGUOI_DUNG: <UserType />,
    DANH_SACH_DUNG_THU: <TrialRegistrations />,
    MENU_NGUOI_DUNG: <UserManage />,
    MENU_QUYEN_NGUOI_DUNG: <Role />,
    QUAN_LY_HO_SO: <Profile />,
    QUAN_LY_CONG_TY: <CompanyInfo />,
    QUAN_LY_VAN_BAN_DEN: <DocumentsIncomingText />,
    QUAN_LY_VAN_BAN_DI: <Document type={1} />,
    QUAN_LY_VAN_BAN_NOI_BO: <DocumentsInternalText />,
    QUAN_LY_CONG_VIEC_TAT_CA: <Task />,
    DANH_SACH_CONG_VIEC: <Dashboard />,
    QUAN_LY_PL: <PLMasterData />,
    QUAN_LY_KH: <KHMasterData />,
    QUAN_LY_CONG_THUC: <Formula />,
    QUAN_LY_PHAN_LOAI: <GeneralJournalType />,
    QUAN_LY_DOI_TUONG: <ObjectMaster />,
    QUAN_LY_DON_VI_TINH: <UnitOfMeasure />,
    QUAN_LY_THUE_VAT: <VatRate />,
    QUAN_LY_TRANG_THAI: <Status />,
    QUAN_LY_CONG_VIEC_HE_THONG: <Task />,
    QUAN_LY_CONG_VIEC_UNG_DUNG: <Dashboard />,
    QUAN_LY_TAI_KHOAN_KE_TOAN: <FinancialAccount />,
    QUAN_LY_NHAT_KY_CHUNG: <GeneralJournals />,
    QUAN_LY_CAN_DOI_PHAT_SINH: <AccrualBalanceSheet />,
    QUAN_LY_CAN_DOI_KE_TOAN: <AccountingBalanceSheets />,
    QUAN_LY_KY_KE_TOAN: <TermLock />,
    QUAN_LY_TAI_LIEU_MAU: <DocumentTemplate />,
    QUAN_LY_TIEP_NHAN_VAN_BAN: <DocumentDraft />,
    BAO_CAO_LCTT: <CashFlow />,
    BAO_CAO_KQKD: <BusinessActivityResultPage />,
    BAO_CAO_TM: <Explanation />,
    BAO_CAO_KHKD: <BusinessPlanPage />,
    BAO_CAO_KHKDTT: <BusinessPlanActualPage />,
    QUAN_TRI_LOAI_VAN_BAN: <DocumentTypePage />,
    QUAN_TRI_MUC_DO_MAT: <ConfidentialLevelPage />,
    QUAN_TRI_MUC_DO_KHAN: <UrgencyLevelPage />,
    QUAN_TRI_DOI_TAC: <PartnerPage />,
    QUAN_LY_THONG_BAO: <AnnouncementPage />,
    QUAN_LY_CAU_HINH_CHUNG: <GeneralSettingsPage />,
    QUAN_LY_KY_SO: <Signature />,
    QUAN_LY_THONG_TIN_CHUNG: <GeneralInformation />
  };

  useEffect(() => {
    if (jwt) {
      refetchMappingMenu();
      refetchApp();
      refetchNavigation();
      refetchAnalyst();
    }
  }, [jwt]);

  return (
    <Spin
      spinning={
        FetchingListAnalyst ||
        FetchingListApp ||
        FetchingListNavigation ||
        LoadingListAnalyst ||
        LoadingListApp ||
        LoadingListNavigation
      }
    >
      <Suspense
        fallback={
          <div
            style={{
              display: "grid",
              placeItems: "center",
              zIndex: "100",
              width: "100vw",
              height: "100vh",
              backgroundColor: JSON.parse(localStorage.getItem("setting")!).darkMode ? "#000000" : "#ffffff"
            }}
          >
            <Loading />
          </div>
        }
      >
        {path.pathname.length === 1 ? (
          <Routes>
            <Route path={globalVariable.pathNameLogin} element={<PublicRoutes />}>
              <Route path={globalVariable.pathNameLogin} element={<LoginAdminLayout />} />
            </Route>
          </Routes>
        ) : path.pathname.includes("/Print") ? (
          <Routes>
            <Route path="/Print" element={<PrivateRoutes />}>
              <Route index path="/Print/PrintLibraryCard/:id" element={<></>} />
            </Route>
            <Route
              path="/Print-authorized-403"
              element={
                <Result
                  status="403"
                  title="403"
                  subTitle="Xin lỗi, bạn không được phép truy cập trang này."
                  extra={
                    <Button
                      type="primary"
                      onClick={() => {
                        navigate(globalVariable.pathNameLogin, { state: { from: location.pathname } });
                      }}
                    >
                      Đăng nhập
                    </Button>
                  }
                />
              }
            />
            {/* delete account succsess */}
            <Route
              path="/Print/user/setting/delete-account-success"
              element={
                <Result
                  status="success"
                  title="Bạn đã xóa tài khoản thành công"
                  subTitle="Tài khoản và thông tin liên quan của bạn đã được xóa khỏi hệ thống. Vui lòng đăng nhập lại để sử dụng"
                  extra={
                    <Button
                      type="primary"
                      onClick={() => {
                        navigate(globalVariable.pathNameLogin);
                      }}
                    >
                      Trở lại đăng nhập
                    </Button>
                  }
                />
              }
            />
          </Routes>
        ) : (
          <Main>
            <Route path="/admin" element={<PrivateRoutes />}>
              <Route path="/admin/user/setting" element={<UserSetting />} />
              <Route
                index
                path="/admin/dashboard"
                element={
                  <WithAuthorization requiredRole={"Trang chủ"}>
                    <Dashboard />
                  </WithAuthorization>
                }
              />
              <Route path="/admin/QUAN_LY_CONG_VIEC_UNG_DUNG" element={<Dashboard />} />
              <Route path="/admin/QUAN_LY_TAI_LIEU_MAU" element={<DocumentTemplate />} />
              <Route path="/admin/appView/:appId/:idTableNew" element={<AppViewOnTab />} />

              {menuMap?.map((item) => {
                const menuCode = ListNavigation?.listPayload?.find((nav) => nav.id === item.idMenu)?.menuCode;
                const Component = menuComponentMap[menuCode ?? ""];
                return <Route path={item.url} element={Component as React.ReactNode} key={item.id} />;
              })}
              {ListApp?.listPayload?.map((item: any) => (
                <Route path={`/admin/app/:menusUrl`} element={<RenderComponentsDynamic />} key={item.id} />
              ))}
              {ListAnalyst?.listPayload?.map((item) => (
                <Route path={`/admin/analyst/:analystCode`} element={<RenderAnalystDynamic />} key={item.id} />
              ))}
            </Route>
            {/* <Route path="/admin/appView/{appId}{itemId}" element={<AppViewOnTab />} /> */}

            {/* 404 not found */}
            <Route
              path="*"
              element={
                <Result
                  status="404"
                  title="404"
                  subTitle="Trang bạn đang tìm kiếm không tồn tại."
                  extra={
                    <Button
                      type="primary"
                      onClick={() => {
                        navigate(globalVariable.pathNameLogin);
                      }}
                    >
                      Back Home
                    </Button>
                  }
                />
              }
            />
            {/*403 not access*/}
            <Route
              path="/admin/403"
              element={
                <Result
                  status="403"
                  title="403"
                  subTitle="Xin lỗi, bạn không có quyền truy cập trang này."
                  extra={
                    <Button
                      type="primary"
                      onClick={() => {
                        navigate(-1);
                      }}
                    >
                      Quay lại
                    </Button>
                  }
                />
              }
            />
          </Main>
        )}
      </Suspense>
    </Spin>
  );
}
