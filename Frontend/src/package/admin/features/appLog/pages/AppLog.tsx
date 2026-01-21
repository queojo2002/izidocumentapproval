import { ReloadOutlined } from "@ant-design/icons";
import { useGetListAppByCreatedByQuery, useGetListLogQuery } from "@API/services/App.service";
import {
  Button,
  Card,
  Col,
  DatePicker,
  Divider,
  message,
  Row,
  Select,
  Space,
  Table,
  TableProps,
  Typography
} from "antd";
import dayjs, { Dayjs } from "dayjs";
import isSameOrAfter from "dayjs/plugin/isSameOrAfter";
import isSameOrBefore from "dayjs/plugin/isSameOrBefore";
import { useEffect, useState } from "react";
import { AppLogDTO } from "~/models/AppLogDTO";
import CONSTANTS from "~/units/constants";
import WithErrorBoundaryCustom from "~/units/errorBounDary/WithErrorBoundaryCustom";

dayjs.extend(isSameOrAfter);
dayjs.extend(isSameOrBefore);

const _AppLog = () => {
  const [fromDate, setFromDate] = useState<Dayjs | null>(null);
  const [toDate, setToDate] = useState<Dayjs | null>(null);
  const [appOptions, setAppOptions] = useState<{ label: string; value: string }[]>([]);
  const [selectedAppId, setSelectedAppId] = useState<string | undefined>(undefined);
  const [filteredLogs, setFilteredLogs] = useState<AppLogDTO[]>([]);

  const { data: appListData, isLoading: isLoadingApps } = useGetListAppByCreatedByQuery({
    pageSize: 0,
    pageNumber: 0
  });

  const { data: logListData, isLoading: isLoadingLog } = useGetListLogQuery(
    { idApp: selectedAppId! },
    {
      skip: !selectedAppId
    }
  );

  useEffect(() => {
    if (appListData?.listPayload) {
      setAppOptions(
        appListData.listPayload.map((app) => ({
          label: app.appName,
          value: app.id
        }))
      );
    } else {
      setAppOptions([]);
    }
  }, [appListData]);

  useEffect(() => {
    if (logListData?.listPayload) {
      const newFiltered = logListData.listPayload.filter((item) => {
        if (!item.createdAt) return false;

        const logDate = dayjs(item.createdAt);
        if (!logDate.isValid()) return false;

        if (fromDate && toDate) {
          return logDate.isSameOrAfter(fromDate.startOf("day")) && logDate.isSameOrBefore(toDate.endOf("day"));
        }

        if (fromDate) {
          return logDate.isSameOrAfter(fromDate.startOf("day"));
        }

        if (toDate) {
          return logDate.isSameOrBefore(toDate.endOf("day"));
        }

        return true;
      });
      setFilteredLogs(newFiltered);
    } else {
      setFilteredLogs([]);
    }
  }, [logListData, fromDate, toDate]);

  const handleFromDateChange = (date: Dayjs | null) => {
    if (toDate && date && date.isAfter(toDate)) {
      message.warning("Từ ngày không được lớn hơn đến ngày");
      return;
    }
    setFromDate(date);
  };

  const handleToDateChange = (date: Dayjs | null) => {
    if (fromDate && date && date.isBefore(fromDate)) {
      message.warning("Đến ngày không được nhỏ hơn từ ngày");
      return;
    }
    setToDate(date);
  };
  const columns: TableProps<AppLogDTO>["columns"] = [
    {
      title: "Hoạt động",
      dataIndex: "description",
      key: "description",
      align: "center",
      render: (text) => <div style={{ whiteSpace: "break-spaces", width: "100%" }}>{text}</div>
    }
  ];

  const propsTable: TableProps<AppLogDTO> = {
    scroll: { x: "max-content" },
    bordered: true,
    rowKey: (record) => record.id,
    columns: columns.map((col) => ({ ellipsis: true, width: 150, ...col })),
    dataSource: filteredLogs,
    loading: isLoadingLog,
    pagination: {
      total: filteredLogs ? filteredLogs?.length : 0,
      showTotal: (total, range) => `${range[0]}-${range[1]} of ${total} logs`,
      showSizeChanger: true
    },
    size: "middle"
  };

  return (
    <div className="appLog">
      <Row gutter={[24, 0]}>
        <Col span={24} className="mb-24">
          <Typography.Title level={2}>Nhật ký ứng dụng</Typography.Title>
          <Divider />
          <Space style={{ marginBottom: 16 }} wrap>
            <Select
              showSearch
              style={{ width: 300 }}
              placeholder="Chọn ứng dụng"
              loading={isLoadingApps}
              options={appOptions}
              value={selectedAppId}
              onChange={(value) => {
                setSelectedAppId(value);
              }}
              filterOption={(input, option) => (option?.label as string)?.toLowerCase().includes(input.toLowerCase())}
            />
            <DatePicker
              value={fromDate}
              onChange={handleFromDateChange}
              format={CONSTANTS.DATE_FORMAT}
              style={{ width: 200 }}
              placeholder="Từ ngày"
            />
            <DatePicker
              value={toDate}
              onChange={handleToDateChange}
              format={CONSTANTS.DATE_FORMAT}
              style={{ width: 200 }}
              placeholder="Đến ngày"
            />
            <Button
              onClick={async () => {
                await setSelectedAppId(undefined);
                await setFromDate(null);
                await setToDate(null);
                await setFilteredLogs([]);
              }}
              icon={<ReloadOutlined />}
              type="primary"
            >
              Đặt lại
            </Button>
          </Space>

          <Card bordered={false} className="criclebox">
            <Table {...propsTable} />
          </Card>
        </Col>
      </Row>
    </div>
  );
};

export const AppLog = WithErrorBoundaryCustom(_AppLog);
