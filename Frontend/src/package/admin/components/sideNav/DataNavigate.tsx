import {
  Account,
  appDetails,
  applicationTaskOutline,
  appLog,
  appManagement,
  Candidate,
  categoryManagement,
  CategoryNews,
  CompanyInformation,
  companyOutline,
  ConsolidationDashboard,
  duLieuSoNhatKy,
  fieldManagement,
  financialAccountOutline,
  formulaOutline,
  generalJournalTypeOutline,
  iconMenuOutline,
  khOutline,
  manageCommonly,
  menuManagement,
  News,
  objectMasterOutline,
  plOutline,
  profileOutline,
  report,
  statusInfoOutline,
  systemTaskOutline,
  Unit,
  unitOfMeasureOutline,
  UserRole,
  UserType,
  vanBanDen,
  vanBanDi,
  vanBanNoiBo,
  vatRateOutline,
  WorkFlow
} from "@admin/components";
import { useGetListNavigationByTokenQuery } from "@API/services/Navigation.service";
import React from "react";

type Map = {
  [key: string]: React.JSX.Element[];
};
export const DataNavigate = () => {
  const { data: listNavigation } = useGetListNavigationByTokenQuery({ pageNumber: 0, pageSize: 0 });
  const setting = localStorage.getItem("setting")!;
  const color = JSON.parse(setting)?.PrimaryColor;
  const iconMap: Map = {
    //admin
    ICON_MENU_NGUOI_DUNG: Account(color),
    ICON_MENU_LOAI_NGUOI_DUNG: UserType(color),
    ICON_MENU_DON_VI_PHONG_BAN: Unit(color),
    ICON_MENU_QUYEN_NGUOI_DUNG: UserRole(color),
    ICON_QUY_TRINH: WorkFlow(color),
    ICON_DANH_SACH_CONG_VIEC: ConsolidationDashboard(color),
    ICON_QUAN_LY_BAO_CAO: report(color),
    ICON_QUAN_LY_NHAT_KY_APP: appLog(color),
    ICON_QUAN_LY_TRUONG_DU_LIEU: fieldManagement(color),
    ICON_QUAN_LY_MENU_DONG: menuManagement(color),
    ICON_QUAN_LY_APP: appManagement(color),
    ICON_QUAN_LY_CATEGORY: categoryManagement(color),
    ICON_MENU_THONG_TIN_CONG_TY: CompanyInformation(color),
    ICON_MENU_THONG_TIN_UNG_VIEN: Candidate(color),
    ICON_MENU_DANH_MUC_THONG_TIN_TUYEN_DUNG: CategoryNews(color),
    ICON_MENU_THONG_TIN_TUYEN_DUNG: News(color),
    ICON_MENU_QUAN_LY_CHAM_CONG: manageCommonly(color),
    ICON_MENU_QUAN_LY_TRANG_THAI: statusInfoOutline(color),
    ICON_MENU_QUAN_LY_HO_SO: profileOutline(color),
    ICON_MENU_QUAN_LY_CONG_TY: companyOutline(color),
    ICON_MENU_QUAN_LY_TAI_KHOAN_TAI_CHINH: financialAccountOutline(color),
    ICON_MENU_QUAN_LY_KH: khOutline(color),
    ICON_MENU_QUAN_LY_PL: plOutline(color),
    ICON_MENU_QUAN_LY_CONG_THUC: formulaOutline(color),
    ICON_MENU_QUAN_LY_PHAN_LOAI: generalJournalTypeOutline(color),
    ICON_MENU_QUAN_LY_DOI_TUONG: objectMasterOutline(color),
    ICON_MENU_QUAN_LY_THU_SUAT_VAT: vatRateOutline(color),
    ICON_MENU_QUAN_LY_DON_VI_TINH: unitOfMeasureOutline(color),
    ICON_MENU_QUAN_LY_CONG_VIEC_HE_THONG: systemTaskOutline(color),
    ICON_MENU_QUAN_LY_CONG_VIEC_UNG_DUNG: applicationTaskOutline(color),
    ICON_MENU_QUAN_LY_VAN_BAN_DEN: vanBanDen(color),
    ICON_MENU_QUAN_LY_VAN_BAN_DI: vanBanDi(color),
    ICON_MENU_QUAN_LY_VAN_BAN_NOI_BO: vanBanNoiBo(color),
    ICON_MENU_QUAN_LY_APP_DETAILS: appDetails(color),
    ICON_MENU_QUAN_LY_ICON_MENU: iconMenuOutline(color),
    ICON_MENU_QUAN_LY_DU_LIEU_SO_NHAT_KY: duLieuSoNhatKy(color)
  };
  const mapNavigation = listNavigation?.listPayload?.map((items) => {
    return {
      ...items,
      navigationsChild: items?.navigationsChild?.map((x) => {
        return {
          ...x,
          icon: iconMap[x?.iconLink]
        };
      })
    };
  });
  return mapNavigation || [];
};
