import { DownloadOutlined, EyeOutlined, InfoCircleOutlined, RedoOutlined } from "@ant-design/icons";
import {
  Button,
  Card,
  Col,
  DatePicker,
  Descriptions,
  Divider,
  Row,
  Select,
  Space,
  Spin,
  Tag,
  Tooltip,
  Typography,
  message
} from "antd";
import { ColumnType } from "antd/es/table";
import { Table, TableProps } from "antd/lib";
import dayjs, { Dayjs } from "dayjs";
import { useEffect, useState } from "react";
import { DownloadExcelDynamic, useLazyGetDataInAppQuery } from "~/API/services/App.service";

import { AppCustomDTO } from "~/models/AppDTO";
import { AppFieldCustomDTO } from "~/models/AppFieldCustomDTO";
import { UserDTO } from "~/models/userDto";
import { HandleError } from "~/package/admin/components";
import { DrawerContent } from "~/package/admin/components/DrawerContent/DrawerContent";
import { ACTION_ITEM } from "~/units/constants";
import WithErrorBoundaryCustom from "~/units/errorBounDary/WithErrorBoundaryCustom";
import { NewAndUpdateDataInApp } from "../../app";

interface IProps {
  appId: string | null;
  appDataByIdMenusUrl: AppCustomDTO | null;
  appName: string;
  appCode: string;
  createdByUser: string;
  updatedAt: string;
  ListUser: UserDTO[];
}

function _ReportAnalystDynamic(props: IProps) {
  const { appId, appDataByIdMenusUrl, appName, appCode, createdByUser, updatedAt, ListUser } = props;

  const [statusStep, setStatusStep] = useState<number | null>(null);
  const [filterType, setFilterType] = useState<string | null>(null);
  const [fromDate, setFromDate] = useState<Dayjs | null>(null);
  const [toDate, setToDate] = useState<Dayjs | null>(null);
  const [loadingButton, setLoadingButton] = useState(false);
  const [selectedRowKeys, setSelectedRowKeys] = useState<React.Key[]>([]);
  const [dataInApp, setDataInApp] = useState<AppFieldCustomDTO | null>(null);
  const [idTableNew, setIdTableNew] = useState<string | null>(null);
  const [isOpenAddData, setIsOpenAddData] = useState(false);
  const [isOpenDetailApp, setIsOpenDetailApp] = useState(false);
  const [mountAddData, setMountAddData] = useState(false);

  const onSelectChange = (newSelectedRowKeys: React.Key[]) => {
    setSelectedRowKeys(newSelectedRowKeys);
  };

  const rowSelection = {
    selectedRowKeys,
    onChange: onSelectChange
  };

  const openDrawer = () => {
    setMountAddData(true);
    setIsOpenAddData(true);
  };

  const closeDrawer = () => {
    setIsOpenAddData(false);
  };
  const [getDataInApp, { isLoading: LoadingDataInApp }] = useLazyGetDataInAppQuery();

  const dynamicColumns: ColumnType<any>[] = [
    {
      title: "Mã phiếu",
      dataIndex: "ReferenceCode",
      key: "ReferenceCode",
      render: (referenceCode: any, record: any) => (
        <div
          style={{
            whiteSpace: "break-spaces",
            width: "100%",
            display: "flex",
            alignItems: "center",
            justifyContent: "center"
          }}
        >
          <Button
            type="link"
            size="small"
            icon={<EyeOutlined />}
            onClick={() => {
              setIdTableNew(record.Id);
              openDrawer();
            }}
          >
            {referenceCode ? (referenceCode.length > 25 ? referenceCode.slice(0, 25) + "..." : referenceCode) : ""}
          </Button>
        </div>
      )
    },
    {
      title: "Tiêu đề phiếu",
      dataIndex: "Title",
      key: "Title",
      render: (title: any) => (
        <Tooltip title={title}>
          <span>{title ? (title.length > 80 ? title.slice(0, 80) + "..." : title) : ""}</span>
        </Tooltip>
      )
    },
    {
      title: "Người tạo dữ liệu",
      dataIndex: "CreatedBy",
      key: "CreatedBy",
      render: (userId: any) => {
        const user = ListUser?.find((x: any) => x.id === userId)?.fullName;
        return <div style={{ whiteSpace: "break-spaces", width: "100%" }}>{user}</div>;
      }
    },
    {
      title: "Ngày tạo dữ liệu",
      dataIndex: "CreatedAt",
      key: "CreatedAt",
      render: (body: any) => {
        return (
          <div style={{ whiteSpace: "break-spaces", width: "100%" }}>
            {body && dayjs(body).format("DD-MM-YYYY HH:mm:ss")}
          </div>
        );
      }
    },
    ...(dataInApp?.app?.hasAttachment
      ? [
          {
            title: "Tệp đính kèm",
            dataIndex: "Attachment",
            key: "Attachment",
            width: 150,
            render: (attachment: any) => {
              const listFile = JSON.parse(attachment);
              return listFile?.length > 0 ? <Tag color="blue">Có {listFile.length} tệp</Tag> : "Không có tệp";
            }
          }
        ]
      : [])
  ];

  const columns: ColumnType<any>[] = [...dynamicColumns];

  const propsTable: TableProps<any> = {
    scroll: {
      x: "max-content"
    },
    rowSelection: {
      ...rowSelection,
      checkStrictly: true
    },
    bordered: true,
    rowKey: (record: any) => record.Id,
    columns: columns.map((item) => ({
      ellipsis: true,
      //width: 150,
      align: "center",
      ...item
    })),
    dataSource: dataInApp?.data,
    loading: LoadingDataInApp,
    size: "small",
    pagination: {
      pageSize: 10,
      showSizeChanger: true,
      showTotal: (total, range) => `${range[0]}-${range[1]} of ${total} items`
    }
  };

  const handleDownloadExcel = async (appId: string, statusStep: number | null) => {
    setLoadingButton(true);
    try {
      const res = await DownloadExcelDynamic({
        appId: appId,
        status: statusStep ?? null,
        fromDate: fromDate?.toDate() ?? null,
        toDate: toDate?.toDate() ?? null,
        type: 0,
        year: null
      });
      if (res.data.type === "application/json") {
        message.warning("Hiện không có dữ liệu để xuất");
        setLoadingButton(false);
        return;
      }

      const time = dayjs().format("DD-MM-YYYY_HH-mm-ss");
      const data = res?.data as Blob;
      const file = new Blob([data]);

      const a = document.createElement("a");
      a.href = window.URL.createObjectURL(file);

      a.download = `${dataInApp?.app?.appCode}_Report_${time}.xlsx`;

      a.click();

      setLoadingButton(false);
    } catch (e: any) {
      setLoadingButton(false);
      await HandleError(e);
    }
  };

  useEffect(() => {
    if (appId) {
      getDataInApp({
        appFilter: {
          appId: appId,
          status: statusStep ?? null,
          fromDate: fromDate?.toDate() ?? null,
          toDate: toDate?.toDate() ?? null,
          type: 0,
          year: null
        }
      })
        .unwrap()
        .then((data) => {
          setDataInApp(data.payload);
        })
        .catch((error) => {
          console.error("Error fetching data:", error);
        });
    }
  }, [appId, fromDate, getDataInApp, statusStep, toDate]);

  return (
    <Spin spinning={LoadingDataInApp}>
      {mountAddData && (
        <NewAndUpdateDataInApp
          appId={appId ?? ""}
          idTableNew={idTableNew ?? ""}
          setVisible={closeDrawer}
          visible={isOpenAddData}
          refetchAppFieldByAppCode={() => {}}
          action={ACTION_ITEM.SEEN_DETAIL}
          onAfterClose={() => setMountAddData(false)}
        />
      )}

      <DrawerContent
        title="Thông tin ứng dụng"
        visible={isOpenDetailApp}
        onClose={() => setIsOpenDetailApp(false)}
        width={500}
      >
        <Descriptions bordered column={1} size="small">
          <Descriptions.Item label="Tên App">{appName}</Descriptions.Item>
          <Descriptions.Item label="Tên Báo cáo">{appDataByIdMenusUrl?.analyst?.analystName}</Descriptions.Item>
          <Descriptions.Item label="Mã App">{appCode}</Descriptions.Item>
          <Descriptions.Item label="Người tạo">{createdByUser}</Descriptions.Item>
          <Descriptions.Item label="Ngày cập nhật gần nhất">{updatedAt}</Descriptions.Item>
        </Descriptions>
      </DrawerContent>

      <Row align="middle" justify="space-between" style={{ marginBottom: 16, width: "100%" }}>
        <Col>
          <Typography.Title level={2} style={{ margin: 0, display: "inline-flex", alignItems: "center" }}>
            {appDataByIdMenusUrl?.analyst?.analystName}
          </Typography.Title>
        </Col>
        <Col>
          <Tooltip title="Xem chi tiết ứng dụng">
            <Button
              type="text"
              shape="round"
              onClick={() => setIsOpenDetailApp(true)}
              icon={
                <InfoCircleOutlined
                  style={{
                    fontSize: 20,
                    color: "#0958d9",
                    marginTop: 10,
                    marginLeft: -6
                  }}
                />
              }
              style={{
                width: 40,
                height: 40,
                color: "#1677ff",
                boxShadow: "0 2px 8px rgba(0,0,0,0.15)",
                border: "none",
                display: "flex"
              }}
            />
          </Tooltip>
        </Col>
      </Row>
      <Divider />
      <Row gutter={[16, 16]}>
        {dataInApp && dataInApp?.app?.hasWorkflowConfig && (
          <Col span={8}>
            <Select
              placeholder="Lọc theo bước"
              value={statusStep}
              style={{ width: "100%" }}
              options={[
                {
                  label: "Chưa gửi duyệt",
                  value: 0
                },
                ...(appDataByIdMenusUrl?.workflowStep?.map((item: any) => ({
                  label: item.stepName,
                  value: item.order
                })) || []),
                {
                  label: "Tất cả",
                  value: null
                }
              ]}
              onChange={(value) => setStatusStep(value)}
            />
          </Col>
        )}

        <Col span={8}>
          <Select
            placeholder="Lọc theo năm, tháng, quý"
            value={filterType}
            style={{ width: "100%" }}
            options={[
              {
                label: "Năm",
                value: "year"
              },
              {
                label: "Tháng",
                value: "month"
              },
              {
                label: "Quý",
                value: "quarter"
              },
              {
                label: "Từ ngày - đến ngày",
                value: "dateRange"
              }
            ]}
            onChange={(value) => {
              setFilterType(value);
              setFromDate(null);
              setToDate(null);
            }}
          />
        </Col>

        <Col span={8}>
          {filterType === "dateRange" && (
            <DatePicker.RangePicker
              style={{ width: "100%" }}
              onChange={(value) => {
                if (value) {
                  setFromDate(value[0]);
                  setToDate(value[1]);
                } else {
                  setFromDate(null);
                  setToDate(null);
                }
              }}
            />
          )}

          {filterType === "year" && (
            <DatePicker.YearPicker
              style={{ width: "100%" }}
              onChange={(value) => {
                if (value) {
                  const start = value.startOf("year");
                  const end = value.endOf("year");
                  setFromDate(start);
                  setToDate(end);
                } else {
                  setFromDate(null);
                  setToDate(null);
                }
              }}
            />
          )}

          {filterType === "month" && (
            <DatePicker.MonthPicker
              style={{ width: "100%" }}
              onChange={(value) => {
                if (value) {
                  const start = value.startOf("month");
                  const end = value.endOf("month");
                  setFromDate(start);
                  setToDate(end);
                } else {
                  setFromDate(null);
                  setToDate(null);
                }
              }}
            />
          )}

          {filterType === "quarter" && (
            <DatePicker.QuarterPicker
              style={{ width: "100%" }}
              onChange={(value) => {
                if (value) {
                  const quarter = Math.floor(value.month() / 3);
                  const start = value
                    .startOf("year")
                    .add(quarter * 3, "month")
                    .startOf("month");
                  const end = start.clone().add(2, "month").endOf("month");
                  setFromDate(start);
                  setToDate(end);
                } else {
                  setFromDate(null);
                  setToDate(null);
                }
              }}
            />
          )}
        </Col>

        <Col span={12}>
          <Space>
            <Button
              type="primary"
              icon={<RedoOutlined />}
              onClick={() => {
                setStatusStep(null);
                setFilterType(null);
                setFromDate(null);
                setToDate(null);
              }}
              loading={loadingButton}
            >
              Đặt lại
            </Button>
            <Button
              loading={loadingButton}
              type="primary"
              icon={<DownloadOutlined />}
              style={{
                backgroundColor: "#217346",
                borderColor: "#217346"
              }}
              onClick={() => handleDownloadExcel(appId ?? "", statusStep ?? null)}
            >
              Xuất Excel
            </Button>
          </Space>
        </Col>
        <Col span={24}>
          <Card>
            <Table {...propsTable} />
          </Card>
        </Col>
      </Row>
    </Spin>
  );
}

export const ReportAnalystDynamic = WithErrorBoundaryCustom(_ReportAnalystDynamic);
