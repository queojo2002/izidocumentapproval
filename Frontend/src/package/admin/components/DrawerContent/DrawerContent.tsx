import WithErrorBoundaryCustom from "@units/errorBounDary/WithErrorBoundaryCustom";
import { Drawer, DrawerProps } from "antd";

function _DrawerContent(props: DrawerProps) {
  // const { PrimaryColor } = JSON.parse(localStorage.getItem("setting")!);
  const { children } = props;

  return (
    <div className="DrawerContent">
      <Drawer {...props}>{children}</Drawer>
    </div>
  );
}
export const DrawerContent = WithErrorBoundaryCustom(_DrawerContent);
