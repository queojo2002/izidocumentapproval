import { Card, Divider, Tabs, Typography } from "antd";
import { SettingEmailTemplates } from "~/package/admin/features/generalSettings/components/SettingEmailTemplates";
import WithErrorBoundaryCustom from "~/units/errorBounDary/WithErrorBoundaryCustom";

const _GeneralSettingsPage = () => {
  const tabItems = [
    {
      key: "approval",
      label: "Cấu hình mẫu email",
      children: <SettingEmailTemplates />
    }
  ];

  return (
    <div>
      <Typography.Title level={2}>Cấu hình chung</Typography.Title>
      <Divider />
      <Card bordered={false} className="criclebox">
        <Tabs items={tabItems} type="card" />
      </Card>
    </div>
  );
};

export const GeneralSettingsPage = WithErrorBoundaryCustom(_GeneralSettingsPage);
