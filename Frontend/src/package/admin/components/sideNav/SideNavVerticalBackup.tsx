// import { newLogoDPD } from "@admin/asset/logo";
// import { dashboard, MyIcon } from "@admin/components";
// import { AppstoreOutlined, BarChartOutlined } from "@ant-design/icons";
// import { Button, Image, Menu, message, Spin, Tooltip } from "antd";
// import { MenuProps } from "rc-menu";
// import React from "react";
// import { NavLink, useLocation } from "react-router-dom";
// import { useGetListAnalystQuery } from "~/API/services/Analyst.service";
// import { useGetListAppQuery } from "~/API/services/App.service";
// import { InformationCompany } from "~/globalVariable";
// import { DataNavigate } from "./DataNavigate";
// import "./style.css";

// interface IProps {
//   isOpenSideBar: boolean;
// }

// export const SideNav: React.FC<IProps> = ({ isOpenSideBar }) => {
//   const { pathname } = useLocation();
//   const setting = localStorage.getItem("setting")!;
//   const color = JSON.parse(setting)?.PrimaryColor;
//   const generalSettingsItem = DataNavigate();
//   const page = pathname?.replace("/", "/");

//   const { data: ListApp, isLoading: LoadingListApp } = useGetListAppQuery({ pageNumber: 0, pageSize: 0 });

//   const { data: ListAnalyst, isLoading: LoadingListAnalyst } = useGetListAnalystQuery({
//     pageNumber: 0,
//     pageSize: 0
//   });

//   // Helper function to render menu items recursively
//   const renderMenuItem = (item: any, isOpenSideBar: boolean, color: string, page: string) => {
//     // Nếu có navigationsChildOfChild (menu cấp 3)
//     if (item.navigationsChildOfChild && item.navigationsChildOfChild.length > 0) {
//       return {
//         key: `submenu-item-${item.id}`,
//         label: (
//           <>
//             <span
//               className="label"
//               style={{
//                 display: isOpenSideBar ? "none" : "inline-block",
//                 whiteSpace: "normal",
//                 lineHeight: "normal",
//                 wordSpacing: "normal",
//                 marginLeft: "-4px"
//               }}
//             >
//               {item.menuName.slice(0, 30)}
//             </span>
//           </>
//         ),
//         icon: (
//           <span
//             className="anticon anticon-code icon ant-menu-item-icon"
//             style={{
//               margin: 0,
//               fontSize: "20px",
//               color: page === item.path ? color : "#8c8c8c",
//               borderRadius: "50%",
//               padding: "5px",
//               width: "35px",
//               height: "35px",
//               marginLeft: "-16px"
//             }}
//           >
//             {item.icon}
//           </span>
//         ),
//         children: item.navigationsChildOfChild.map((child: any) => {
//           console.log(child, "hehe");
//           return {
//             key: `submenu-item-${child.id}`,
//             label: (
//               <NavLink to={child.path}>
//                 <span
//                   className="label"
//                   style={{
//                     display: isOpenSideBar ? "none" : "inline-block",
//                     whiteSpace: "normal",
//                     lineHeight: "normal",
//                     wordSpacing: "normal",
//                     paddingRight: "8px",
//                     marginLeft: "-4px"
//                   }}
//                 >
//                   {child.menuName.slice(0, 30)}
//                 </span>
//               </NavLink>
//             ),
//             icon: (
//               <span
//                 className="anticon anticon-code icon ant-menu-item-icon"
//                 style={{
//                   margin: 0,
//                   fontSize: "20px",
//                   color: page === item.path ? color : "#8c8c8c",
//                   borderRadius: "50%",
//                   padding: "5px",
//                   width: "35px",
//                   height: "35px"
//                 }}
//               >
//                 {item.icon}
//               </span>
//             )
//           };
//         })
//       };
//     }

//     // Nếu có navigationsChild (menu cấp 2)
//     if (item.navigationsChild && item.navigationsChild.length > 0) {
//       return {
//         key: `submenu-${item.navigation?.id}`,
//         label: (
//           <div>
//             {!isOpenSideBar ? (
//               <span
//                 style={{
//                   color: "#8c8c8c",
//                   fontWeight: 700,
//                   fontSize: 13,
//                   textTransform: "uppercase",
//                   display: "block",
//                   overflow: "hidden",
//                   marginLeft: -12
//                 }}
//               >
//                 {item.navigation?.menuName}
//               </span>
//             ) : (
//               <span
//                 style={{
//                   color: "#8c8c8c",
//                   fontWeight: 700,
//                   fontSize: 25,
//                   textTransform: "uppercase",
//                   display: "block",
//                   overflow: "hidden",
//                   marginLeft: -12
//                 }}
//               >
//                 {item.navigation?.menuName?.charAt(0)}
//               </span>
//             )}
//           </div>
//         ),
//         children: item.navigationsChild.map((child: any) => renderMenuItem(child, isOpenSideBar, color, page))
//       };
//     }

//     // Menu item thông thường (không có children)
//     return {
//       label: (
//         <NavLink to={item.path}>
//           <span
//             className="label"
//             style={{
//               display: isOpenSideBar ? "none" : "inline-block",
//               whiteSpace: "normal",
//               lineHeight: "normal",
//               wordSpacing: "normal",
//               paddingRight: "20px"
//             }}
//           >
//             {item.menuName.slice(0, 30)}
//           </span>
//         </NavLink>
//       ),
//       key: `submenu-item-${item.id}`,
//       icon: (
//         <span
//           className="anticon anticon-code icon ant-menu-item-icon"
//           style={{
//             margin: 0,
//             fontSize: "20px",
//             color: page === item.path ? color : "#8c8c8c",
//             borderRadius: "50%",
//             padding: "5px",
//             width: "35px",
//             height: "35px"
//           }}
//         >
//           {item.icon}
//         </span>
//       )
//     };
//   };

//   const menuItems: MenuProps["items"] = [
//     {
//       label: (
//         <div>
//           <NavLink to="/admin/dashboard">
//             <span
//               className="anticon anticon-code icon ant-menu-item-icon"
//               style={{
//                 background: page === "/admin/dashboard" ? color : "",
//                 margin: 0
//               }}
//             >
//               {dashboard(color)}
//             </span>
//             <span className="label" style={{ display: isOpenSideBar ? "none" : "inline-block" }}>
//               Trang chủ
//             </span>
//           </NavLink>
//         </div>
//       ),
//       key: "item-1"
//     },
//     ...generalSettingsItem.map((items) => renderMenuItem(items, isOpenSideBar, color, page)),
//     {
//       label: (
//         <div>
//           {!isOpenSideBar ? (
//             <span
//               style={{
//                 color: "#8c8c8c",
//                 fontWeight: 700,
//                 fontSize: 13,
//                 textTransform: "uppercase",
//                 display: "block",
//                 overflow: "hidden",
//                 marginLeft: -12
//               }}
//             >
//               Danh sách APP
//             </span>
//           ) : (
//             <span
//               style={{
//                 color: "#8c8c8c",
//                 fontWeight: 700,
//                 fontSize: 25,
//                 textTransform: "uppercase",
//                 display: "block",
//                 overflow: "hidden",
//                 marginLeft: -12
//               }}
//             >
//               D
//             </span>
//           )}
//         </div>
//       ),
//       key: "app-list",
//       children:
//         ListApp?.listPayload
//           ?.filter((item) => item.status === 1)
//           ?.map((item) => ({
//             label: (
//               <div>
//                 <NavLink to={`/admin/app/${item.appCode.toUpperCase()}`}>
//                   <span className="anticon anticon-code icon ant-menu-item-icon">
//                     <AppstoreOutlined style={{ fontSize: "20px", padding: "5px" }} />
//                   </span>
//                   <span
//                     className="label"
//                     style={{
//                       display: isOpenSideBar ? "none" : "inline-block",
//                       width: 120,
//                       whiteSpace: "normal",
//                       lineHeight: "normal",
//                       wordSpacing: "normal",
//                       padding: 0
//                     }}
//                   >
//                     {item.appName}
//                   </span>
//                 </NavLink>
//               </div>
//             ),
//             key: `app-${item.id}`
//           })) || []
//     },
//     {
//       label: (
//         <div>
//           {!isOpenSideBar ? (
//             <span
//               style={{
//                 color: "#8c8c8c",
//                 fontWeight: 700,
//                 fontSize: 13,
//                 textTransform: "uppercase",
//                 display: "block",
//                 overflow: "hidden",
//                 marginLeft: -12
//               }}
//             >
//               Thống kê báo cáo
//             </span>
//           ) : (
//             <span
//               style={{
//                 color: "#8c8c8c",
//                 fontWeight: 700,
//                 fontSize: 25,
//                 textTransform: "uppercase",
//                 display: "block",
//                 overflow: "hidden",
//                 marginLeft: -12
//               }}
//             >
//               T
//             </span>
//           )}
//         </div>
//       ),
//       key: "report-list",
//       children:
//         ListAnalyst?.listPayload
//           ?.filter((item) => item.status === 1)
//           ?.map((item) => ({
//             label: (
//               <div>
//                 <Tooltip title={item.analystName} color={"#87d068"} placement="rightTop">
//                   <NavLink to={`/admin/analyst/${item.analystCode.toUpperCase()}`}>
//                     <span
//                       className="anticon anticon-code icon ant-menu-item-icon"
//                       style={{
//                         background: page === `/admin/analyst/${item.analystCode.toUpperCase()}` ? color : "",
//                         margin: 0
//                       }}
//                     >
//                       <BarChartOutlined style={{ fontSize: "20px" }} />
//                     </span>
//                     <span
//                       className="label"
//                       style={{
//                         display: isOpenSideBar ? "none" : "inline-block",
//                         width: 120,
//                         whiteSpace: "normal",
//                         lineHeight: "normal",
//                         wordSpacing: "normal",
//                         padding: 0
//                       }}
//                     >
//                       {item.analystName}
//                     </span>
//                   </NavLink>
//                 </Tooltip>
//               </div>
//             ),
//             key: `analyst-${item.id}`
//           })) || []
//     }
//   ];

//   return (
//     <Spin spinning={LoadingListApp || LoadingListAnalyst} size={"large"}>
//       <div className={`sidebar`}>
//         <div className="brand" style={{ textAlign: "center" }}>
//           {!isOpenSideBar ? (
//             <Image
//               src={newLogoDPD}
//               preview={false}
//               width={150}
//               height={110}
//               style={{
//                 objectFit: "contain"
//               }}
//             />
//           ) : (
//             <Image
//               src={newLogoDPD}
//               preview={false}
//               width={40}
//               height={40}
//               style={{
//                 objectFit: "contain"
//               }}
//             />
//           )}
//         </div>
//         <hr />
//         <Spin spinning={false} size={"large"}>
//           <Menu theme="light" mode="vertical" items={menuItems} />
//         </Spin>
//         <div className="aside-footer">
//           <div
//             className="footer-box"
//             style={{
//               background: color
//             }}
//           >
//             <span className="icon" style={{ color }}>
//               <MyIcon type="icon-contact" fontSize={"20px"} />
//             </span>
//             <h6 style={{ display: isOpenSideBar ? "none" : "block" }}>Cần giúp đỡ?</h6>
//             <p style={{ display: isOpenSideBar ? "none" : "block" }}>Vui lòng liên hệ chúng tôi</p>
//             <Button
//               style={{ display: isOpenSideBar ? "none" : "block" }}
//               type="primary"
//               className="ant-btn-block"
//               onClick={async () => {
//                 await navigator.clipboard.writeText(InformationCompany.phone);
//                 message.success("Số điện thoại đã được copy vào bộ nhớ tạm");
//               }}
//             >
//               {InformationCompany.phoneDisplay}
//             </Button>
//           </div>
//         </div>
//       </div>
//     </Spin>
//   );
// };
