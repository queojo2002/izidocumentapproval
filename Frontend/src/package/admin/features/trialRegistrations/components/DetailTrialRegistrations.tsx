import { Card, Descriptions, Spin, Tag } from "antd";
import dayjs from "dayjs";
import { useGetAllListTrialRegistrationsByIdQuery } from "~/API/services/TrialRegistrations.service";
import WithErrorBoundaryCustom from "~/units/errorBounDary/WithErrorBoundaryCustom";

interface IProps {
  id?: string;
  setVisible: (v: boolean) => void;
}

function _DetailTrialRegistrations({ id }: IProps) {
  const { data, isLoading } = useGetAllListTrialRegistrationsByIdQuery({ id: id! }, { skip: !id });

  const record = data?.payload;

  const businessTypeLabel = record?.businessType === 0 ? "Doanh nghiệp" : "Hộ kinh doanh";

  const statusColor = record?.status === 0 ? "gold" : record?.status === 1 ? "green" : "red";

  const statusText = record?.status === 0 ? "Pending" : record?.status === 1 ? "Approved" : "Rejected";

  return (
    <Spin spinning={isLoading}>
      <Card
        bordered={false}
        style={{
          borderRadius: 8,
          background: "#fff",
          boxShadow: "0 1px 4px rgba(0,0,0,0.08)"
        }}
      >
        <Descriptions
          bordered
          size="middle"
          column={2}
          labelStyle={{
            fontWeight: 500,
            width: "20%",
            background: "#fafafa",
            whiteSpace: "nowrap"
          }}
          contentStyle={{
            overflow: "hidden",
            textOverflow: "ellipsis"
          }}
        >
          {record?.businessType === 0 && (
            <>
              <Descriptions.Item label="Họ và tên">
                {record?.lastName} {record?.firstName}
              </Descriptions.Item>
              <Descriptions.Item label="Chức vụ">{record?.jobPosition || "—"}</Descriptions.Item>

              <Descriptions.Item label="Email">{record?.email || "—"}</Descriptions.Item>
              <Descriptions.Item label="Số điện thoại">{record?.phone || "—"}</Descriptions.Item>

              <Descriptions.Item label="Mã số thuế">{record?.taxCode || "—"}</Descriptions.Item>

              <Descriptions.Item label="Tên công ty">{record?.tenantName || "—"}</Descriptions.Item>
              <Descriptions.Item label="Loại hình kinh doanh">{businessTypeLabel}</Descriptions.Item>

              <Descriptions.Item label="Số điện thoại">{record?.phone || "—"}</Descriptions.Item>
              <Descriptions.Item label="Sản phẩm dùng thử">{record?.product || "—"}</Descriptions.Item>

              <Descriptions.Item label="Ngày tạo">
                {record?.createdAt ? dayjs(record.createdAt).format("DD/MM/YYYY") : "—"}
              </Descriptions.Item>
              <Descriptions.Item label="Trạng thái">
                <Tag color={statusColor}>{statusText}</Tag>
              </Descriptions.Item>
            </>
          )}

          {record?.businessType === 1 && (
            <>
              <Descriptions.Item label="Họ và tên">
                {record?.lastName} {record?.firstName}
              </Descriptions.Item>

              <Descriptions.Item label="Email">{record?.email || "—"}</Descriptions.Item>
              <Descriptions.Item label="Số điện thoại">{record?.phone || "—"}</Descriptions.Item>

              <Descriptions.Item label="CCCD">{record?.cccd || "—"}</Descriptions.Item>
              <Descriptions.Item label="Mã số thuế">{record?.taxCode || "—"}</Descriptions.Item>

              <Descriptions.Item label="Tên hộ kinh doanh">{record?.tenantName || "—"}</Descriptions.Item>
              <Descriptions.Item label="Loại hình kinh doanh">{businessTypeLabel}</Descriptions.Item>

              <Descriptions.Item label="Số điện thoại">{record?.phone || "—"}</Descriptions.Item>
              <Descriptions.Item label="Sản phẩm dùng thử">{record?.product || "—"}</Descriptions.Item>

              <Descriptions.Item label="Ngày tạo">
                {record?.createdAt ? dayjs(record.createdAt).format("DD/MM/YYYY") : "—"}
              </Descriptions.Item>
              <Descriptions.Item label="Trạng thái">
                <Tag color={statusColor}>{statusText}</Tag>
              </Descriptions.Item>
            </>
          )}
        </Descriptions>
      </Card>
    </Spin>
  );
}

export const DetailTrialRegistrations = WithErrorBoundaryCustom(_DetailTrialRegistrations);
