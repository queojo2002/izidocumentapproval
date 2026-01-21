import {
  CalendarOutlined,
  ClockCircleOutlined,
  EyeOutlined,
  LeftOutlined,
  ReloadOutlined,
  RightOutlined,
  SettingOutlined
} from "@ant-design/icons";
import { Button, Card, Carousel, Col, message, Row, Space, Spin, Table, Tag, Tooltip } from "antd";
import { ColumnType, TableProps } from "antd/es/table";
import dayjs from "dayjs";
import isBetween from "dayjs/plugin/isBetween";
import { useEffect, useRef, useState } from "react";
import { useNavigate } from "react-router-dom"; // <-- thêm dòng này
import { useGetListAnnouncementQuery } from "~/API/services/Announcement.service";
import { useGetDatasAppsByRecordCountAsyncQuery } from "~/API/services/App.service";
import {
  useGetListTaskManagementByWorkScheduleQuery,
  useInsertWorkScheduleMutation
} from "~/API/services/TaskManagement.service";
import { useGetListUserQuery } from "~/API/services/UserApis.service";
import TaskManagement from "~/models/taskDTO";
import { HandleError, ModalContent } from "~/package/admin/components";
import { NewAndUpdateDataInApp } from "~/package/admin/features/app/components/NewAndUpdateDataInApp";
import { TaskDetails } from "~/package/admin/features/task/components/TaskDetails";
import { ACTION_ITEM, WORKFLOW_STATUS } from "~/units/constants";
import WithErrorBoundaryCustom from "~/units/errorBounDary/WithErrorBoundaryCustom";
import { PreviewAnnouncement } from "../../announcement/components/PreviewAnnouncement";

dayjs.extend(isBetween);

function _Dashboard() {
  const navigate = useNavigate();
  const cardRef = useRef<HTMLDivElement>(null);
  const [isOpenTaskDetailsModal, setIsOpenTaskDetailsModal] = useState(false);
  const [isOpenAddData, setIsOpenAddData] = useState(false);
  const [itemId, setItemId] = useState<string>("");
  const [appId, setAppId] = useState<string>("");
  const [selectedTask, setSelectedTask] = useState<TaskManagement | null>(null);
  const [idAnnouncement, setIdAnnouncement] = useState<string>("");
  const [isOpenPreviewAnnouncement, setIsOpenPreviewAnnouncement] = useState(false);
  const [mountAddData, setMountAddData] = useState(false);
  const [action, setAction] = useState<number | null>(null);

  const [newWorkSchedule, { isLoading: LoadingInsertWorkSchedule }] = useInsertWorkScheduleMutation();
  const [events, setEvents] = useState<
    { day: string; date: number; title: string; time: string; task: TaskManagement }[]
  >([]);

  const openDrawer = () => {
    setMountAddData(true);
    setIsOpenAddData(true);
  };

  const closeDrawer = () => {
    setIsOpenAddData(false);
  };

  const {
    data: ListTask,
    isLoading: LoadingGetListTask,
    refetch: refetchListTask,
    isFetching: FetchingListTask
  } = useGetListTaskManagementByWorkScheduleQuery({
    pageSize: 0,
    pageNumber: 0
  });

  const { data: ListUser, isLoading: LoadingListUser } = useGetListUserQuery({ pageSize: 0, pageNumber: 0 });

  const {
    data: ListAppRecordCount,
    isLoading: LoadingListAppRecordCount,
    refetch: refetchListAppRecordCount,
    isFetching: FetchingListAppRecordCount
  } = useGetDatasAppsByRecordCountAsyncQuery();

  const { data: ListAnnouncement, isLoading: LoadingListAnnouncement } = useGetListAnnouncementQuery({
    pageSize: 0,
    pageNumber: 0
  });

  const NextArrow = (props: any) => {
    const { style, currentSlide, slideCount, ...rest } = props;

    return (
      <div {...rest} style={{ ...style, right: 20, zIndex: 1 }}>
        <RightOutlined style={{ fontSize: 16, color: "#fff" }} />
      </div>
    );
  };

  const PrevArrow = (props: any) => {
    const { style, currentSlide, slideCount, ...rest } = props;

    return (
      <div {...rest} style={{ ...style, left: 20, zIndex: 1 }}>
        <LeftOutlined style={{ fontSize: 16, color: "#fff" }} />
      </div>
    );
  };

  const dynamicColumns: ColumnType<any>[] = [
    {
      title: "Mã phiếu",
      dataIndex: "ReferenceCode",
      key: "ReferenceCode",
      width: "20%",
      align: "center",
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
              if (!record?.workflowInstances) {
                message.error("Phiếu này không có quy trình");
                return;
              }
              setItemId(record?.Id || "");
              setAppId(record?.workflowInstances?.appId || "");
              setAction(record?.Status === WORKFLOW_STATUS.DRAFT ? ACTION_ITEM.UPDATE : ACTION_ITEM.SEEN_DETAIL);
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
      width: "25%",
      render: (title: any) => (
        <Tooltip title={title}>
          <span>{title ? (title.length > 80 ? title.slice(0, 80) + "..." : title) : ""}</span>
        </Tooltip>
      )
    },
    {
      title: "Người tạo dữ liệu",
      dataIndex: "createdBy",
      key: "createdBy",
      filters: ListUser?.listPayload?.map((x) => ({ text: x.fullName, value: x.id })),
      onFilter: (value, record) => record.CreatedBy === value,
      render: (_: any, record: any) => (
        <div style={{ whiteSpace: "break-spaces", width: "100%" }}>
          {ListUser?.listPayload?.find((x) => x.id === record.CreatedBy)?.fullName}
        </div>
      )
    },
    {
      title: "Ngày tạo dữ liệu",
      dataIndex: "CreatedAt",
      key: "CreatedAt",
      render: (createdAt: any) => (
        <div style={{ whiteSpace: "break-spaces", width: "100%" }}>
          {createdAt && dayjs(createdAt).format("DD-MM-YYYY HH:mm:ss")}
        </div>
      )
    },
    {
      title: "Tệp đính kèm",
      dataIndex: "Attachment",
      key: "Attachment",
      width: 150,
      render: (attachment: any) => {
        const listFile = JSON.parse(attachment);
        return listFile?.length > 0 ? <Tag color="blue">Có {listFile.length} tệp</Tag> : "Không có tệp";
      }
    },
    {
      title: "Trạng thái",
      dataIndex: "status",
      key: "status",
      width: "13%",
      align: "center",
      render: (_: any, record: any) => {
        const instance = record?.workflowInstances;

        let color = "default";
        let text = record?.workflowInstances ? "Đang xử lý" : "Bản nháp";

        if (instance) {
          text = instance.instancesName || "Đang xử lý";

          if (instance.isCompleted) {
            color = "green-inverse";
          } else if (instance.isRequestToChange) {
            color = "gold";
          } else if (instance.isTerminated) {
            color = "red";
          } else {
            color = "blue";
          }
        }
        if (!record?.workflowInstances) {
          return (
            <Tag style={{ fontSize: 13, width: "100%", textAlign: "center" }} color="default">
              Bản nháp
            </Tag>
          );
        } else {
          return (
            <Tag style={{ fontSize: 13, width: "100%", textAlign: "center" }} color={color}>
              {text}
            </Tag>
          );
        }
      }
    }
  ];

  const propsTable: TableProps<any> = {
    scroll: {
      x: "max-content"
    },
    bordered: true,
    rowKey: (record: any) => record.Id,
    columns: dynamicColumns.map((item) => ({
      ellipsis: true,
      ...item
    })),
    dataSource: ListAppRecordCount?.payload?.items ?? [],
    loading: LoadingListAppRecordCount || FetchingListAppRecordCount,
    size: "small",
    pagination: {
      pageSize: 10,
      showSizeChanger: true,
      showTotal: (total, range) => `${range[0]}-${range[1]} of ${total} items`
    }
  };

  useEffect(() => {
    if (ListTask?.listPayload) {
      setEvents(
        ListTask?.listPayload.map((task) => ({
          day: task?.toDate ? dayjs(task?.toDate).format("dddd") : "",
          date: task?.toDate ? dayjs(task?.toDate).date() : 0,
          title: task?.name,
          time:
            task?.toDate && task?.toDate
              ? `${dayjs(task?.toDate).format("DD/MM/YYYY")} - ${dayjs(task?.toDate).format("DD/MM/YYYY")}`
              : "",
          task: task
        }))
      );
    }
  }, [ListTask]);

  return (
    <Spin
      spinning={
        LoadingGetListTask ||
        LoadingListUser ||
        LoadingListAnnouncement ||
        LoadingInsertWorkSchedule ||
        FetchingListTask
      }
    >
      <PreviewAnnouncement
        id={idAnnouncement}
        visible={isOpenPreviewAnnouncement}
        setVisible={setIsOpenPreviewAnnouncement}
      />

      <ModalContent
        visible={isOpenTaskDetailsModal}
        setVisible={setIsOpenTaskDetailsModal}
        title="Chi tiết công việc"
        width="80%"
      >
        <TaskDetails
          task={selectedTask || ({} as TaskManagement)}
          refetch={refetchListTask}
          setTask={setSelectedTask}
        />
      </ModalContent>

      {mountAddData && (
        <NewAndUpdateDataInApp
          appId={appId}
          idTableNew={itemId}
          setVisible={closeDrawer}
          visible={isOpenAddData}
          refetchAppFieldByAppCode={refetchListAppRecordCount}
          action={action}
          onAfterClose={() => setMountAddData(false)}
        />
      )}
      <Row gutter={[16, 16]} align="stretch">
        {/* Bên trái: Banner + 3 Card */}
        <Col xs={24} md={18} style={{ display: "flex", flexDirection: "column" }}>
          {/* Banner */}
          {ListAnnouncement?.listPayload && ListAnnouncement?.listPayload?.length > 0 ? (
            <Carousel autoplay arrows nextArrow={<NextArrow />} prevArrow={<PrevArrow />}>
              {ListAnnouncement?.listPayload
                ?.filter((announcement) => announcement?.isActive)
                .map((announcement, idx) => (
                  <div key={idx}>
                    <Card
                      bordered={false}
                      bodyStyle={{ padding: 0 }}
                      style={{
                        minHeight: 200,
                        background: "none",
                        boxShadow: "none",
                        marginBottom: 24
                      }}
                      className="criclebox card-info-2 h-full"
                    >
                      <div
                        className="gradent h-full col-content"
                        style={{
                          background: `linear-gradient(to right, rgba(31,64,55,0.7), rgba(153,242,200,0.7)), url('${
                            JSON.parse(announcement?.imageUrl || "[]")[0].response.secure_url
                          }') center/cover no-repeat`,
                          minHeight: 200,
                          borderRadius: 8,
                          display: "flex",
                          alignItems: "center",
                          justifyContent: "flex-start",
                          cursor: "pointer"
                        }}
                      >
                        {/* lớp phủ gradient */}
                        <div
                          style={{
                            position: "absolute",
                            top: 0,
                            left: 0,
                            width: "100%",
                            height: "100%",
                            background: "linear-gradient(to right, rgba(31,64,55,0.6), rgba(153,242,200,0.5))",
                            zIndex: 1
                          }}
                        />

                        {/* nội dung overlay */}
                        <div
                          className="card-img-overlay"
                          style={{
                            position: "absolute",
                            top: 0,
                            left: 0,
                            zIndex: 2,
                            padding: "24px 32px",
                            color: "#fff",
                            display: "flex",
                            flexDirection: "column",
                            justifyContent: "center",
                            height: "100%",
                            textAlign: "left",
                            marginLeft: "5%"
                          }}
                        >
                          <p
                            className="card-title"
                            style={{
                              fontSize: 20,
                              fontWeight: 600,
                              marginBottom: 4
                            }}
                          >
                            {announcement?.title
                              ? announcement?.title?.length > 80
                                ? announcement?.title?.slice(0, 80) + "..."
                                : announcement?.title
                              : ""}
                          </p>
                          <p
                            className="card-text"
                            style={{
                              margin: 0,
                              opacity: 0.9,
                              fontSize: 13
                            }}
                          >
                            {dayjs(announcement?.created).format("DD/MM/YYYY HH:mm:ss")}
                          </p>
                          <p
                            className="card-text"
                            style={{
                              margin: 0,
                              opacity: 0.9,
                              fontSize: 13
                            }}
                          >
                            {announcement?.createdByFullName}
                          </p>

                          <div style={{ height: 10 }} />

                          <Button
                            type="default"
                            onClick={() => {
                              setIdAnnouncement(announcement?.id || "");
                              setIsOpenPreviewAnnouncement(true);
                            }}
                            style={{
                              backgroundColor: "#fff",
                              color: "#000",
                              borderRadius: 12,
                              padding: "2px 12px",
                              fontSize: 12,
                              fontWeight: 500,
                              height: "auto",
                              lineHeight: "18px",
                              border: "none",
                              display: "inline-flex",
                              alignItems: "center",
                              gap: 4,
                              width: "fit-content"
                            }}
                          >
                            Xem thêm →
                          </Button>
                        </div>
                      </div>
                    </Card>
                  </div>
                ))}
            </Carousel>
          ) : (
            <div
              style={{
                minHeight: 200,
                marginBottom: 24,
                display: "flex",
                justifyContent: "center",
                alignItems: "center",
                color: "#fff",
                background: "#999",
                borderRadius: 10
              }}
            >
              Hiện chưa có thông báo nào
            </div>
          )}

          {/* 3 Card thống kê */}
          <Row gutter={[16, 16]} align="stretch">
            <Col xs={24} sm={24} md={24}>
              <Card
                loading={LoadingListAppRecordCount || FetchingListAppRecordCount}
                style={{
                  height: "100%",
                  borderRadius: 16,
                  background: "linear-gradient(to right, #36d1c4, #a2f0cf)", // xanh ngọc phù hợp dữ liệu tổng
                  display: "flex",
                  flexDirection: "column",
                  justifyContent: "center",
                  boxShadow: "0 2px 8px #36d1c422"
                }}
                bodyStyle={{ padding: 24 }}
              >
                {/* Header Card */}
                <div
                  style={{
                    display: "flex",
                    justifyContent: "space-between",
                    alignItems: "center",
                    marginBottom: 8
                  }}
                >
                  <span style={{ fontSize: 16, color: "black", fontWeight: 500 }}>Tổng số lượng dữ liệu</span>
                  {/* <div style={{ display: "flex", gap: 8 }}>
                    <Button
                      type="text"
                      size="small"
                      icon={<SettingOutlined style={{ color: "black" }} />}
                      onClick={() => message.info("Tính năng đang phát triển thêm")}
                    />
                    <Button
                      type="text"
                      size="small"
                      icon={<FilterOutlined style={{ color: "black" }} />}
                      onClick={() => message.info("Tính năng đang phát triển thêm")}
                    />
                  </div> */}
                </div>
                <div style={{ fontSize: 32, fontWeight: 700, color: "white" }}>
                  {ListAppRecordCount?.payload?.totalCount ?? 0}
                </div>
              </Card>
            </Col>
            <Col xs={24} sm={12} md={8}>
              <Card
                loading={LoadingListAppRecordCount || FetchingListAppRecordCount}
                style={{
                  height: "100%",
                  borderRadius: 16,
                  background: "linear-gradient(to right, #195b75ff, #bbfbf8ff)",
                  display: "flex",
                  flexDirection: "column",
                  justifyContent: "center",
                  boxShadow: "0 4px 12px rgba(33, 150, 243, 0.3)"
                }}
                bodyStyle={{ padding: 24 }}
              >
                {/* Header Card */}
                <div
                  style={{
                    display: "flex",
                    justifyContent: "space-between",
                    alignItems: "center",
                    marginBottom: 8
                  }}
                >
                  <span style={{ fontSize: 16, color: "black", fontWeight: 500 }}>Số lượng công việc đang xử lý</span>
                </div>
                <div style={{ fontSize: 32, fontWeight: 700, color: "white" }}>
                  {ListAppRecordCount?.payload?.processingCount ?? 0}
                </div>
              </Card>
            </Col>

            <Col xs={24} sm={12} md={8}>
              <Card
                loading={LoadingListAppRecordCount || FetchingListAppRecordCount}
                style={{
                  height: "100%",
                  borderRadius: 16,
                  background: "linear-gradient(to right, #2196f3, #bbdefb)",
                  display: "flex",
                  flexDirection: "column",
                  justifyContent: "center",
                  boxShadow: "0 4px 12px rgba(33, 150, 243, 0.3)"
                }}
                bodyStyle={{ padding: 24 }}
              >
                {/* Header Card */}
                <div
                  style={{
                    display: "flex",
                    justifyContent: "space-between",
                    alignItems: "center",
                    marginBottom: 8
                  }}
                >
                  <span style={{ fontSize: 16, color: "black", fontWeight: 500 }}>Số lượng công việc đã thực hiện</span>
                </div>
                <div style={{ fontSize: 32, fontWeight: 700, color: "white" }}>
                  {ListAppRecordCount?.payload?.completedCount ?? 0}
                </div>
              </Card>
            </Col>
            <Col xs={24} sm={12} md={8}>
              <Card
                loading={LoadingListAppRecordCount || FetchingListAppRecordCount}
                style={{
                  height: "100%",
                  borderRadius: 16,
                  background: "linear-gradient(135deg, #9c27b0, #e1bee7)",
                  display: "flex",
                  flexDirection: "column",
                  justifyContent: "center",
                  boxShadow: "0 4px 12px rgba(156, 39, 176, 0.3)"
                }}
                bodyStyle={{ padding: 24 }}
              >
                {/* Header Card */}
                <div
                  style={{
                    display: "flex",
                    justifyContent: "space-between",
                    alignItems: "center",
                    marginBottom: 8
                  }}
                >
                  <span style={{ fontSize: 16, color: "black", fontWeight: 500 }}>Số lượng công việc đã từ chối</span>
                </div>

                <div style={{ fontSize: 32, fontWeight: 700, color: "white" }}>
                  {ListAppRecordCount?.payload?.rejectedCount ?? 0}
                </div>
              </Card>
            </Col>
          </Row>
        </Col>

        {/* Bên phải: Lịch trình */}
        <Col xs={24} md={6} style={{ display: "flex" }}>
          <Card
            ref={cardRef}
            title="Lịch công việc"
            extra={
              <Space>
                <Button
                  type="text"
                  size="small"
                  icon={<SettingOutlined />}
                  onClick={() => message.info("Tính năng đang phát triển")}
                />
                <Button type="text" size="small" icon={<ReloadOutlined />} onClick={() => refetchListTask()} />
              </Space>
            }
            style={{ borderRadius: 16, flex: 1, height: 3 * 150 + 20 * 2 }}
            bodyStyle={{
              display: "flex",
              flexDirection: "column",
              padding: 0,
              height: "100%"
            }}
          >
            <div
              style={{
                display: "flex",
                flexDirection: "column",
                flex: 1,
                height: "100%",
                minHeight: 0
              }}
            >
              {/* Scrollable event list */}
              <div
                style={{
                  padding: 16,
                  flex: 1,
                  overflowY: "auto",
                  maxHeight: "82%",
                  scrollbarWidth: "thin", // Firefox
                  minHeight: 0
                }}
                className="custom-scrollbar"
              >
                {events.length > 0 &&
                  events.map((ev, idx) => {
                    const now = dayjs(); // hôm nay
                    const due = dayjs(ev.task.toDate); // hạn task

                    const isOverdue = now.isAfter(due, "day"); // Quá hạn
                    const isToday = now.isSame(due, "day"); // Đến hạn hôm nay
                    const daysLeft = due.diff(now, "day"); // còn mấy ngày
                    const isSoon = daysLeft <= 3 && daysLeft >= 0 && !isToday; // sắp đến hạn (< 3 ngày)

                    const bgColor = isOverdue ? "#ffd6d6" : isToday ? "#fff7e6" : isSoon ? "#e6f7ff" : "#ffffffff";

                    const borderColor = isOverdue ? "#ff4d4f" : isToday ? "#fa8c16" : isSoon ? "#1890ff" : "#19572eff";

                    const handleHide = async (taskId: string) => {
                      try {
                        await newWorkSchedule({
                          WorkSchedule: {
                            idTaskManagement: taskId
                          }
                        }).unwrap();
                      } catch (error: any) {
                        await HandleError(error);
                      }
                    };

                    return (
                      <Tooltip title="Double click để xem chi tiết" key={idx}>
                        <div
                          onDoubleClick={() => {
                            setSelectedTask(ev.task);
                            setIsOpenTaskDetailsModal(true);
                          }}
                          style={{
                            position: "relative",
                            borderRadius: 10,
                            padding: "12px 14px",
                            background: bgColor,
                            border: `1px solid ${borderColor}`,
                            boxShadow: "0 2px 6px rgba(0,0,0,0.05)",
                            cursor: "pointer",
                            transition: "all 0.2s ease",
                            marginBottom: 16
                          }}
                        >
                          {/* Header trạng thái */}

                          <div
                            style={{
                              position: "absolute",
                              top: -10,
                              left: 14,
                              padding: "2px 8px",
                              borderRadius: 6,
                              fontSize: 11,
                              fontWeight: 600,
                              color: "white",
                              backgroundColor: isOverdue
                                ? "#ff4d4f"
                                : isToday
                                ? "#fa8c16"
                                : isSoon
                                ? "#1890ff"
                                : "#52c41a",
                              boxShadow: "0 1px 3px rgba(0,0,0,0.1)"
                            }}
                          >
                            {isOverdue ? "Hết hạn" : isToday ? "Hôm nay" : isSoon ? "Sắp đến hạn" : "Mới"}
                          </div>

                          {/* Nút ẩn */}
                          <Button
                            size="small"
                            type="text"
                            style={{
                              position: "absolute",
                              top: 6,
                              right: 6,
                              fontSize: 10,
                              padding: "0 4px",
                              lineHeight: "12px",
                              height: "auto",
                              color: "#888"
                            }}
                            onClick={(e) => {
                              e.stopPropagation();
                              handleHide(ev.task.id);
                            }}
                          >
                            Ẩn
                          </Button>

                          {/* Nội dung */}
                          <div style={{ marginTop: 8 }}>
                            <div style={{ fontWeight: 600, fontSize: 14, color: "#000" }}>
                              {ev?.title ? (ev?.title.length > 50 ? ev?.title.slice(0, 50) + "..." : ev?.title) : "-"}
                            </div>

                            <div
                              style={{
                                display: "flex",
                                alignItems: "center",
                                gap: 6,
                                color: "#666",
                                fontSize: 12,
                                marginTop: 4
                              }}
                            >
                              <CalendarOutlined />
                              {dayjs(ev.task.fromDate).format("DD/MM/YYYY")} -{" "}
                              {dayjs(ev.task.toDate).format("DD/MM/YYYY")}
                            </div>

                            <div
                              style={{
                                display: "flex",
                                alignItems: "center",
                                justifyContent: "space-between",
                                fontSize: 12,
                                marginTop: 6,
                                color: "#888"
                              }}
                            >
                              <div style={{ color: "#fa8c16", fontWeight: 500 }}>
                                <ClockCircleOutlined style={{ marginRight: 4 }} />
                                {dayjs(ev.task.toDate)
                                  .format("dddd, DD/MM/YYYY")
                                  .replace(/^./, (c) => c.toUpperCase())}
                              </div>
                            </div>
                          </div>
                        </div>
                      </Tooltip>
                    );
                  })}

                {events.length === 0 && (
                  <div style={{ textAlign: "center", color: "#888", padding: 8 }}>Hiện chưa có công việc nào</div>
                )}
              </div>

              <div
                style={{
                  textAlign: "center",
                  color: "#1890ff",
                  fontWeight: 500,
                  cursor: "pointer",
                  padding: 12,
                  borderTop: "1px solid #f0f0f0",
                  background: "#fff",
                  flexShrink: 0,
                  borderRadius: 10
                }}
                onClick={() => navigate("/admin/QUAN_LY_CONG_VIEC_HE_THONG")}
              >
                Xem tất cả
              </div>
            </div>
          </Card>
        </Col>

        {/* Phần còn lại giữ nguyên */}
        <Col xs={24} className="mb-24" style={{ marginTop: 16 }}>
          <Card>
            <Button
              type="default"
              icon={<ReloadOutlined />}
              onClick={() => refetchListAppRecordCount()}
              style={{ marginBottom: 16 }}
            >
              Làm mới
            </Button>

            <Table {...propsTable} />
          </Card>
        </Col>
      </Row>

      {/* Chart thống kê */}
      <Col span={24} style={{ marginTop: 16 }}>
        {/* <Card title="Thống kê số lượng phiếu theo ứng dụng">
          <Column
            data={appChartData}
            xField="appName"
            yField="value"
            seriesField="type"
            isGroup={true}
            legend={{ position: "top" }}
            height={350}
            barWidthRatio={0.6}
            label={{
              position: "top",
              style: { fill: "#595959" }
            }}
          />
        </Card> */}

        {/* Chart thống kê tình hình công việc*/}
        {/* <Card
          title="Thống kê tình hình công việc"
          extra={
            <Row gutter={8} align="middle">
              <Col>
                <Select
                  value={statisticType}
                  onChange={(val) => {
                    setStatisticType(val);
                    localStorage.setItem("statisticType", val);
                    if (val === "year") setStatisticRange([dayjs().startOf("year"), dayjs().endOf("year")]);
                    else if (val === "month") setStatisticRange([dayjs().startOf("month"), dayjs().endOf("month")]);
                    else setStatisticRange([dayjs().startOf("day"), dayjs().endOf("day")]);
                  }}
                  style={{ width: 120 }}
                >
                  <Select.Option value="date">Theo ngày</Select.Option>
                  <Select.Option value="month">Theo tháng</Select.Option>
                  <Select.Option value="year">Theo năm</Select.Option>
                </Select>
              </Col>
              <Col>
                <RangePicker
                  picker={statisticType}
                  value={statisticRange}
                  onChange={(range) => {
                    setStatisticRange(range as [any, any]);
                    localStorage.setItem("statisticRange", JSON.stringify(range?.map((d) => d?.toISOString())));
                  }}
                  allowClear={false}
                />
              </Col>
            </Row>
          }
        >
          <div style={{ display: "flex", gap: 32, flexWrap: "wrap", justifyContent: "center" }}>
            <div style={{ flex: 1, minWidth: 320 }}>
              <h4 style={{ textAlign: "center" }}>Theo trạng thái</h4>
              <Pie
                data={ListAppRecordCount?.listPayload}
                angleField="value"
                colorField="type"
                radius={0.8}
                label={{ type: "outer", content: "value" }}
              />
            </div>
            <div style={{ flex: 1, minWidth: 320 }}>
              <h4 style={{ textAlign: "center" }}>Theo người tạo</h4>
              <Column
                data={ListAppRecordCount?.listPayload}
                xField="user"
                yField="value"
                seriesField="user"
                isGroup={true}
                legend={{ position: "top" }}
                height={350}
                barWidthRatio={0.6}
                label={{
                  position: "top",
                  style: { fill: "#595959" }
                }}
              />
            </div>
          </div>
        </Card> */}
      </Col>
    </Spin>
  );
}

export const Dashboard = WithErrorBoundaryCustom(_Dashboard);
