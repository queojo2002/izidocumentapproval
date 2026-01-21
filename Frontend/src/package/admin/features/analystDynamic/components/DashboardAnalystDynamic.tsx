import { BookOutlined, UserOutlined } from "@ant-design/icons";
import { Area, Column, Line } from "@ant-design/plots";
import { Card, Col, Collapse, DatePicker, Descriptions, Divider, message, Row, Skeleton, Spin, Typography } from "antd";
import dayjs from "dayjs";
import { useEffect, useState } from "react";
import {
  useLazyGetStatisticsAppByMonthQuery,
  useLazyGetStatisticsAppByQuarterQuery,
  useLazyGetStatisticsAppDayQuery,
  useLazyGetStatisticsAppQuery,
  useLazyGetStatisticsAppRangeQuery
} from "~/API/services/App.service";
import { AppCustomDTO } from "~/models/AppDTO";
import WithErrorBoundaryCustom from "~/units/errorBounDary/WithErrorBoundaryCustom";

interface IProps {
  appDataByIdMenusUrl: AppCustomDTO;
  appName: string;
  appCode: string;
  createdByUser: string;
  updatedAt: string;
}

function _DashboardAnalystDynamic(props: IProps) {
  const { appDataByIdMenusUrl, appName, appCode, createdByUser, updatedAt } = props;

  const [totalData, setTotalData] = useState<number>(0);
  const [totalUser, setTotalUser] = useState<number>(0);

  const [getStatisticsApp, { isLoading: LoadingStatisticsApp }] = useLazyGetStatisticsAppQuery();
  const [getStatisticsAppRange, { isLoading: LoadingStatisticsAppRange }] = useLazyGetStatisticsAppRangeQuery();
  const [getStatisticsAppByQuarter, { isLoading: LoadingStatisticsAppByQuarter }] =
    useLazyGetStatisticsAppByQuarterQuery();
  const [getStatisticsAppByMonth, { isLoading: LoadingStatisticsAppByMonth }] = useLazyGetStatisticsAppByMonthQuery();
  const [getStatisticsAppDay, { isLoading: LoadingStatisticsAppDay }] = useLazyGetStatisticsAppDayQuery();

  const [dataColumnYear, setDataColumnYear] = useState<any>({
    year: dayjs().year(),
    value: 0
  });
  const [dataFieldYearColumn, setDataFieldYearColumn] = useState<number>(dayjs().year());

  const [dataColumnQuarter, setDataColumnQuarter] = useState<any[]>([
    { quarter: "Quý I", value: 0 },
    { quarter: "Quý II", value: 0 },
    { quarter: "Quý III", value: 0 },
    { quarter: "Quý IV", value: 0 }
  ]);

  const [dataFieldYearPieQuarter, setDataFieldYearPieQuarter] = useState<number>(dayjs().year());

  const [dataLineMonth, setDataLineMonth] = useState<any[]>([]);
  const [dataFieldYearLineMonth, setDataFieldYearLineMonth] = useState<number>(dayjs().year());

  const [dataAreaRange, setDataAreaRange] = useState<any[]>([]);
  const [dataAreaRangeDate, setDataAreaRangeDate] = useState<any[]>([]);

  const columnYearConfig = {
    data: [{ year: dataColumnYear.year, value: dataColumnYear.value }],
    xField: "year",
    yField: "value",
    columnWidthRatio: 0.6,
    label: {
      position: "top",
      style: { fill: "#000", fontSize: 12 }
    },
    meta: {
      year: { alias: "Năm" },
      value: { alias: "Tổng số liệu" }
    }
  };

  const lineMonthConfig = {
    data: dataLineMonth,
    xField: "month",
    yField: "value",
    smooth: true,
    point: {
      size: 5,
      shape: "diamond"
    },
    meta: {
      month: { alias: "Tháng" },
      value: { alias: "Giá trị" }
    }
  };

  const columnQuarterConfig = {
    data: [
      { quarter: "Quý I", value: dataColumnQuarter[0].value },
      { quarter: "Quý II", value: dataColumnQuarter[1].value },
      { quarter: "Quý III", value: dataColumnQuarter[2].value },
      { quarter: "Quý IV", value: dataColumnQuarter[3].value }
    ],
    xField: "quarter",
    yField: "value",
    columnWidthRatio: 0.6,
    label: {
      position: "top",
      style: { fill: "#000", fontSize: 12 }
    },
    meta: {
      year: { alias: "Năm" },
      value: { alias: "Tổng số liệu" }
    }
  };

  const areaRangeConfig = {
    data: dataAreaRange,
    xField: "date",
    yField: "value",
    smooth: true,
    areaStyle: { fillOpacity: 0.2 },
    point: {
      size: 4,
      shape: "circle"
    },
    meta: {
      date: { alias: "Ngày" },
      value: { alias: "Số liệu" }
    }
  };

  useEffect(() => {
    getStatisticsAppRange({
      appFilter: {
        appId: appDataByIdMenusUrl?.app?.id ?? "",
        year: dataFieldYearColumn
      }
    })
      .unwrap()
      .then((data: any) => {
        if (data.payload.dataByYear) {
          setDataColumnYear({
            year: data.payload.dataByYear.year,
            value: data.payload.dataByYear.count
          });
        } else {
          setDataColumnYear({
            year: dataFieldYearColumn,
            value: 0
          });
        }
      });
  }, [appDataByIdMenusUrl?.app?.id, getStatisticsAppRange, dataFieldYearColumn]);

  useEffect(() => {
    getStatisticsAppByQuarter({
      appFilter: {
        appId: appDataByIdMenusUrl?.app?.id ?? "",
        year: dataFieldYearPieQuarter
      }
    })
      .unwrap()
      .then((data: any) => {
        if (data.payload.dataByQuarter) {
          const chartData = data.payload.dataByQuarter;

          setDataColumnQuarter([
            { quarter: "Quý I", value: chartData[0].count },
            { quarter: "Quý II", value: chartData[1].count },
            { quarter: "Quý III", value: chartData[2].count },
            { quarter: "Quý IV", value: chartData[3].count }
          ]);
        }
      });
  }, [appDataByIdMenusUrl?.app?.id, getStatisticsAppByQuarter, dataFieldYearPieQuarter]);

  useEffect(() => {
    getStatisticsAppByMonth({
      appFilter: {
        appId: appDataByIdMenusUrl?.app?.id ?? "",
        year: dataFieldYearLineMonth
      }
    })
      .unwrap()
      .then((data: any) => {
        if (data.payload.dataByMonth) {
          setDataLineMonth(
            data.payload.dataByMonth.map((item: any) => ({
              month: item.month,
              value: item.count
            }))
          );
        }
      });
  }, [appDataByIdMenusUrl?.app?.id, getStatisticsAppByMonth, dataFieldYearLineMonth]);

  useEffect(() => {
    getStatisticsAppDay({
      appFilter: {
        appId: appDataByIdMenusUrl?.app?.id ?? "",
        fromDate: dataAreaRangeDate[0],
        toDate: dataAreaRangeDate[1]
      }
    })
      .unwrap()
      .then((data: any) => {
        if (data.payload.dataByDate) {
          setDataAreaRange(
            data.payload.dataByDate.map((item: any) => ({
              date: item.date,
              value: item.count
            }))
          );
        }
      });
  }, [appDataByIdMenusUrl?.app?.id, getStatisticsAppDay, dataAreaRangeDate]);

  useEffect(() => {
    getStatisticsApp({
      appFilter: {
        appId: appDataByIdMenusUrl?.app?.id ?? ""
      }
    })
      .unwrap()
      .then((data: any) => {
        setTotalData(data.payload.totalData ?? 0);
        setTotalUser(data.payload.totalUser ?? 0);
      });
  }, [appDataByIdMenusUrl?.app?.id, getStatisticsApp]);

  return (
    <Spin
      spinning={
        LoadingStatisticsApp ||
        LoadingStatisticsAppByQuarter ||
        LoadingStatisticsAppByMonth ||
        LoadingStatisticsAppDay ||
        LoadingStatisticsAppRange
      }
    >
      <Row gutter={[24, 0]}>
        <Typography.Title level={2}>{appDataByIdMenusUrl?.analyst?.analystName}</Typography.Title>
        <Divider />
        <Col span={24} style={{ marginBottom: 16 }}>
          <Collapse>
            <Collapse.Panel header="Thông tin dữ liệu App (Dashboard)" key="1">
              <Descriptions bordered column={1} size="small">
                <Descriptions.Item label="Tên App">{appName}</Descriptions.Item>
                <Descriptions.Item label="Tên Báo cáo">{appDataByIdMenusUrl?.analyst?.analystName}</Descriptions.Item>
                <Descriptions.Item label="Mã App">{appCode}</Descriptions.Item>
                <Descriptions.Item label="Người tạo">{createdByUser}</Descriptions.Item>
                <Descriptions.Item label="Ngày cập nhật gần nhất">{updatedAt}</Descriptions.Item>
              </Descriptions>
            </Collapse.Panel>
          </Collapse>
        </Col>

        <Col xs={24} sm={24} md={12} lg={12} xl={12} className="mb-24">
          <Card bordered={false} className="criclebox ">
            <div className="number">
              <Skeleton active loading={false}>
                <Row align="middle" gutter={[24, 0]}>
                  <Col xs={18}>
                    <span>Tổng số dữ liệu của ứng dụng này</span>
                    <Typography.Title level={3}>{totalData}</Typography.Title>
                  </Col>
                  <Col xs={6}>
                    <div className="icon-box">
                      <BookOutlined />
                    </div>
                  </Col>
                </Row>
              </Skeleton>
            </div>
          </Card>
        </Col>
        <Col xs={24} sm={24} md={12} lg={12} xl={12} className="mb-24">
          <Card bordered={false} className="criclebox ">
            <div className="number">
              <Skeleton active loading={false}>
                <Row align="middle" gutter={[24, 0]}>
                  <Col xs={18}>
                    <span>Tổng số người dùng tham gia</span>
                    <Typography.Title level={3}>{totalUser}</Typography.Title>
                  </Col>
                  <Col xs={6}>
                    <div className="icon-box">
                      <UserOutlined />
                    </div>
                  </Col>
                </Row>
              </Skeleton>
            </div>
          </Card>
        </Col>

        <Col xs={12} sm={12} md={12} lg={12} xl={12} className="mb-24">
          <Card>
            <Typography.Title level={4}>Tổng số dữ liệu theo năm</Typography.Title>
            <Divider />
            <DatePicker.YearPicker
              style={{ width: "100%" }}
              allowClear
              onChange={(value) => {
                if (value) {
                  setDataFieldYearColumn(value.year());
                } else {
                  setDataFieldYearColumn(dayjs().year());
                }
              }}
            />
            <Divider />
            <Column {...columnYearConfig} />
          </Card>
        </Col>
        <Col xs={12} sm={12} md={12} lg={12} xl={12} className="mb-24">
          <Card>
            <Typography.Title level={4}>Tổng số dữ liệu theo quý</Typography.Title>
            <Divider />
            <DatePicker.YearPicker
              style={{ width: "100%" }}
              allowClear
              onChange={(value) => {
                if (value) {
                  setDataFieldYearPieQuarter(value.year());
                } else {
                  setDataFieldYearPieQuarter(dayjs().year());
                }
              }}
            />
            <Divider />
            <Column {...columnQuarterConfig} />
          </Card>
        </Col>
        <Col xs={12} sm={12} md={12} lg={12} xl={12} className="mb-24">
          <Card>
            <Typography.Title level={4}>Tổng số dữ liệu theo tháng</Typography.Title>
            <Divider />
            <DatePicker.YearPicker
              style={{ width: "100%" }}
              allowClear
              onChange={(value) => {
                if (value) {
                  setDataFieldYearLineMonth(value.year());
                } else {
                  setDataFieldYearLineMonth(dayjs().year());
                }
              }}
            />
            <Divider />
            <Line {...lineMonthConfig} />
          </Card>
        </Col>
        <Col xs={12} sm={12} md={12} lg={12} xl={12} className="mb-24">
          <Card>
            <Typography.Title level={4}>Tổng số dữ liệu theo ngày</Typography.Title>
            <Divider />
            <DatePicker.RangePicker
              style={{ width: "100%" }}
              allowClear
              onChange={(value) => {
                if (value && value[0] && value[1]) {
                  const start = value[0].startOf("day");
                  const end = value[1].endOf("day");
                  const diffDays = end.diff(start, "days");

                  if (diffDays > 30) {
                    message.warning("Chỉ được chọn tối đa 31 ngày.");
                    return;
                  }

                  setDataAreaRangeDate(value);
                } else {
                  setDataAreaRangeDate([]);
                }
              }}
            />

            <Divider />
            <Area {...areaRangeConfig} />
          </Card>
        </Col>
      </Row>
    </Spin>
  );
}

export const DashboardAnalystDynamic = WithErrorBoundaryCustom(_DashboardAnalystDynamic);
