import { useGetListUnitQuery } from "@API/services/UnitApis.service";
import { useGetListUserQuery } from "@API/services/UserApis.service";
import {
  useGetListWorkflowHistoriesByIdInstanceQuery,
  useGetListWorkflowHistoriesStepByIdInstanceQuery
} from "@API/services/WorkFlowApis.service";
import {
  ApartmentOutlined,
  CheckCircleFilled,
  ClockCircleTwoTone,
  HistoryOutlined,
  IssuesCloseOutlined,
  MinusCircleOutlined,
  ReloadOutlined,
  SearchOutlined,
  StopOutlined,
  UserOutlined,
  UserSwitchOutlined
} from "@ant-design/icons";
import { WorkflowInstancesDTO } from "@models/workflowInstancesDTO";
import { Button, Card, Col, Empty, Input, message, Row, Space, Spin, Steps, Table, Tabs, Typography } from "antd";
import { ColumnType } from "antd/es/table";
import { TableProps } from "antd/lib";
import dayjs from "dayjs";
import { useEffect, useState } from "react";
import { useGetListAppQuery, useGetListLogByItemIdQuery } from "~/API/services/App.service";
import { useGetWorkflowTemplateByIdQuery } from "~/API/services/WorkflowTemplateApis.service";

interface WorkFlowHistoryProps {
  workFlowInstance: WorkflowInstancesDTO | undefined;
  itemId: string;
}

export function WorkFlowHistory({ workFlowInstance, itemId }: WorkFlowHistoryProps) {
  const [rounds, setRounds] = useState<any[]>([]);
  const [roundsWorkflow, setRoundsWorkflow] = useState<any[]>([]);
  const [tabKey, setTabKey] = useState(0);

  const { data: dataUser } = useGetListUserQuery({ pageNumber: 0, pageSize: 0 }, { skip: !workFlowInstance });
  const { data: dataUnit } = useGetListUnitQuery({ pageNumber: 0, pageSize: 0 }, { skip: !workFlowInstance });

  const {
    data: ListWorkflowHistoriesByIdInstance,
    isLoading: LoadingListWorkflowHistoriesByIdInstance,
    refetch: refetchListWorkflowHistoriesByIdInstance
  } = useGetListWorkflowHistoriesByIdInstanceQuery(
    { idWorkFlowInstance: workFlowInstance?.id ?? "" },
    { skip: !workFlowInstance?.id }
  );
  const { data: ListWorkflowHistoriesStepByIdInstance, isLoading: LoadingListWorkflowHistoriesStepByIdInstance } =
    useGetListWorkflowHistoriesStepByIdInstanceQuery(
      { idWorkFlowInstance: workFlowInstance?.id ?? "", templateId: workFlowInstance?.templateId ?? "" },
      { skip: !workFlowInstance?.id || !workFlowInstance?.templateId }
    );

  const {
    data: WorkflowTemplateById,
    isLoading: LoadingWorkflowTemplateById,
    refetch: refetchWorkflowTemplateById
  } = useGetWorkflowTemplateByIdQuery(
    { idWorkflowTemplate: workFlowInstance?.templateId ?? "" },
    { skip: !workFlowInstance?.templateId }
  );
  const {
    data: AppLogsByItemId,
    isLoading: LoadingAppLogsByItemId,
    refetch: refetchAppLogsByItemId
  } = useGetListLogByItemIdQuery(
    {
      itemId: itemId!
    },
    { skip: !itemId }
  );

  const { data: ListApp, isLoading: LoadingListApp } = useGetListAppQuery({
    pageSize: 0,
    pageNumber: 0
  });

  const userMap = Object.fromEntries((dataUser?.listPayload || []).map((u: any) => [u.id, u]));
  const unitMap = Object.fromEntries((dataUnit?.listPayload || []).map((u: any) => [u.id, u]));

  type StepStatus = "error" | "process" | "finish" | "wait";

  const getStatusAndIcon = (item: any): { status: StepStatus; icon: JSX.Element } => {
    if (item.isTerminated) return { status: "error", icon: <StopOutlined style={{ color: "red" }} /> };
    if (item.isRequestToChange)
      return { status: "process", icon: <IssuesCloseOutlined style={{ color: "#15d4ed" }} /> };
    if (item.isAssignment) return { status: "process", icon: <UserSwitchOutlined style={{ color: "#ff9800" }} /> };
    if (item.isCompleted) return { status: "finish", icon: <CheckCircleFilled style={{ color: "green" }} /> };
    return { status: "wait", icon: <HistoryOutlined /> };
  };
  const getStatusAndIcons = (item: any): { status: StepStatus; icon: JSX.Element } => {
    if (item.isTerminated) return { status: "error", icon: <StopOutlined style={{ color: "red" }} /> };
    if (item.isRequestToChange)
      return { status: "process", icon: <IssuesCloseOutlined style={{ color: "#15d4ed" }} /> };
    if (item.isAssignment) return { status: "process", icon: <UserSwitchOutlined style={{ color: "#ff9800" }} /> };
    if (item.isCompleted) return { status: "finish", icon: <CheckCircleFilled style={{ color: "green" }} /> };
    if (
      item.userId &&
      item.approvedAt &&
      !item.isCompleted &&
      !item.isTerminated &&
      !item.isRequestToChange &&
      !item.isAssignment
    )
      return { status: "finish", icon: <CheckCircleFilled style={{ color: "green" }} /> };
    if (
      !item.isCompleted &&
      !item.isTerminated &&
      !item.isRequestToChange &&
      !item.isAssignment &&
      item.userId !== "00000000-0000-0000-0000-000000000000" &&
      !item.approvedAt
    )
      return { status: "wait", icon: <HistoryOutlined style={{ color: "#15d4ed" }} /> };
    return { status: "wait", icon: <MinusCircleOutlined /> };
  };

  const renderRound = (roundItems: any[]) => {
    const sortedItems = [
      ...roundItems.filter((x) => x.currentStepId === "00000000-0000-0000-0000-000000000000"),
      ...roundItems.filter((x) => x.currentStepId !== "00000000-0000-0000-0000-000000000000")
    ];

    return (
      <Steps
        direction="vertical"
        items={sortedItems.map((item) => {
          const user = userMap[item.userId];
          const unit = unitMap[user?.unitId];
          const { status, icon } = getStatusAndIcon(item);
          const isInitialStep = item.currentStepId === "00000000-0000-0000-0000-000000000000";

          return {
            icon,
            status,
            title: isInitialStep ? "📝 Bước lập phiếu" : item.action || "Không xác định",
            subTitle: (
              <Typography.Text type="secondary">
                <ClockCircleTwoTone /> {dayjs(item.created).format("DD/MM/YYYY HH:mm:ss")}
              </Typography.Text>
            ),
            description: (
              <div style={{ lineHeight: 1.6 }}>
                <Typography.Text style={{ display: "block", color: "#333" }}>
                  <UserOutlined style={{ color: "#1677ff" }} /> <strong>{user?.fullName ?? "Không rõ"}</strong>
                  {unit && (
                    <>
                      {" "}
                      • <ApartmentOutlined style={{ color: "#999" }} /> {unit.unitName}
                    </>
                  )}
                </Typography.Text>

                {item?.note && (
                  <Typography.Paragraph
                    ellipsis={{ rows: 2, expandable: true, symbol: "Xem thêm" }}
                    style={{
                      marginTop: 4,
                      marginBottom: 0,
                      color: "#555",
                      fontStyle: "italic"
                    }}
                  >
                    <span style={{ fontWeight: 500 }}>Nội dung:</span> {item?.note?.trim()}
                  </Typography.Paragraph>
                )}

                {item?.message && (
                  <Typography.Paragraph
                    ellipsis={{ rows: 2, expandable: true, symbol: "Xem thêm" }}
                    style={{
                      marginTop: item?.note ? 2 : 4,
                      marginBottom: 0,
                      color: "#555",
                      fontStyle: "italic"
                    }}
                  >
                    <span style={{ fontWeight: 500 }}>Ghi chú người gửi:</span> {item?.message?.trim()}
                  </Typography.Paragraph>
                )}
              </div>
            )
          };
        })}
      />
    );
  };

  const renderRoundWorkflow = (roundItems: any[]) => {
    const sortedItems = [
      ...roundItems.filter((x) => x.currentStepId === "00000000-0000-0000-0000-000000000000"),
      ...roundItems.filter((x) => x.currentStepId !== "00000000-0000-0000-0000-000000000000")
    ];

    return (
      <Steps
        direction="vertical"
        items={sortedItems.map((item) => {
          const user = userMap[item.userId];
          const unit = unitMap[user?.unitId];
          const { status, icon } = getStatusAndIcons(item);
          const isInitialStep = item.currentStepId === "00000000-0000-0000-0000-000000000000";

          return {
            icon,
            status,
            title: isInitialStep ? "📝 Bước lập phiếu" : item.action || "Không xác định",
            description: (
              <div style={{ lineHeight: 1.6 }}>
                <Typography.Text style={{ display: "block", color: "#555" }}>
                  <span style={{ fontWeight: 500 }}>Người duyệt: </span> <span>{user?.fullName ?? ""}</span>
                  {unit && (
                    <>
                      {" "}
                      • <ApartmentOutlined style={{ color: "#999" }} /> {unit.unitName}
                    </>
                  )}
                </Typography.Text>

                {item.isAssignment && item.userId && (
                  <Typography.Paragraph
                    ellipsis={{ rows: 2, expandable: true, symbol: "Xem thêm" }}
                    style={{
                      marginTop: item?.note ? 2 : 4,
                      marginBottom: 0,
                      color: "#555"
                    }}
                  >
                    <span style={{ fontWeight: 500 }}>Người được chuyển tiếp: </span>
                    <span style={{ fontWeight: 500 }}>{userMap[item.userAssignmentId]?.fullName}</span>
                  </Typography.Paragraph>
                )}

                {/* <Typography.Paragraph
                  ellipsis={{ rows: 2, expandable: true, symbol: "Xem thêm" }}
                  style={{
                    marginTop: item?.note ? 2 : 4,
                    marginBottom: 0,
                    color: "#555"
                  }}
                >
                  <span style={{ fontWeight: 500 }}>Ngày bắt đầu:</span>{" "}
                  {item.createdDate ? dayjs(item.createdDate).format("DD/MM/YYYY HH:mm:ss") : ""}
                </Typography.Paragraph> */}

                <Typography.Paragraph
                  ellipsis={{ rows: 2, expandable: true, symbol: "Xem thêm" }}
                  style={{
                    marginTop: item?.note ? 2 : 4,
                    marginBottom: 0,
                    color: "#555"
                  }}
                >
                  <span style={{ fontWeight: 500 }}>Ngày duyệt:</span>{" "}
                  {item.approvedAt ? dayjs(item.approvedAt).format("DD/MM/YYYY HH:mm:ss") : ""}
                </Typography.Paragraph>

                <Typography.Paragraph
                  ellipsis={{ rows: 2, expandable: true, symbol: "Xem thêm" }}
                  style={{
                    marginTop: 4,
                    marginBottom: 0,
                    color: "#555"
                  }}
                >
                  <span style={{ fontWeight: 500 }}>Trạng thái: </span>
                  {item.isCompleted && <span style={{ fontWeight: 500 }}>Hoàn thành</span>}
                  {item.userId &&
                    item.approvedAt &&
                    !item.isCompleted &&
                    !item.isTerminated &&
                    !item.isRequestToChange && <span style={{ fontWeight: 500 }}>Đã duyệt</span>}
                  {item.isTerminated && item.userId && <span style={{ fontWeight: 500 }}>Từ chối</span>}
                  {item.isRequestToChange && item.userId && <span style={{ fontWeight: 500 }}>Yêu cầu thay đổi</span>}
                  {!item.isCompleted &&
                    !item.isTerminated &&
                    !item.isRequestToChange &&
                    !item.approvedAt &&
                    item.userId !== "00000000-0000-0000-0000-000000000000" &&
                    item.userId && <span style={{ fontWeight: 500 }}>Chờ phê duyệt</span>}
                </Typography.Paragraph>

                {item.message && (
                  <Typography.Paragraph
                    ellipsis={{ rows: 2, expandable: true, symbol: "Xem thêm" }}
                    style={{
                      marginTop: item?.note ? 2 : 4,
                      marginBottom: 0,
                      color: "#555"
                    }}
                  >
                    <span style={{ fontWeight: 500 }}>Ghi chú người gửi:</span> {item?.message?.trim()}
                  </Typography.Paragraph>
                )}
              </div>
            )
          };
        })}
      />
    );
  };

  const columnsHistory: ColumnType<any>[] = [
    {
      title: "Mã phiếu",
      dataIndex: "referenceCode",
      key: "referenceCode",
      width: "5%"
    },
    {
      title: "Ngày thực hiện",
      dataIndex: "createdAt",
      key: "createdAt",
      width: "5%",
      render: (createdAt: string) => (createdAt ? dayjs(createdAt).format("DD/MM/YYYY HH:mm:ss") : "")
    },
    {
      title: "Người thực hiện",
      dataIndex: "userName",
      key: "userName",
      width: "5%"
    },
    {
      title: "Hành động",
      dataIndex: "action",
      key: "action",
      width: "5%"
    },
    {
      title: "Mô tả",
      dataIndex: "description",
      key: "description",
      width: "20%",
      filterDropdown: ({ setSelectedKeys, selectedKeys, confirm, clearFilters }: any) => (
        <div style={{ padding: 8 }}>
          <Input
            placeholder="Nhập từ khóa..."
            value={selectedKeys[0]}
            onChange={(e) => setSelectedKeys(e.target.value ? [e.target.value] : [])}
            onPressEnter={() => confirm()}
            style={{ width: 188, marginBottom: 8, display: "block" }}
          />
          <Space>
            <Button
              type="primary"
              onClick={() => confirm()}
              icon={<SearchOutlined />}
              size="small"
              style={{ width: 90 }}
            >
              Tìm
            </Button>
            <Button onClick={() => clearFilters()} size="small" style={{ width: 90 }}>
              Xóa
            </Button>
          </Space>
        </div>
      ),
      onFilter: (value: any, record: any) =>
        record.description
          ?.toString()
          .toLowerCase()
          .includes((value as string).toLowerCase()),
      filterIcon: (filtered: boolean) => <SearchOutlined style={{ color: filtered ? "#1677ff" : undefined }} />,
      render: (description: string) => (
        <div style={{ whiteSpace: "break-spaces", width: "100%" }}>
          {description ? (description.length > 200 ? description.slice(0, 200) + "..." : description) : ""}
        </div>
      )
    },
    {
      title: "Được tạo từ ứng dụng",
      dataIndex: "parentAppId",
      key: "parentAppId",
      width: "5%",
      render: (parentAppId: any) => {
        const app = ListApp?.listPayload?.find((x: any) => x.id === parentAppId);
        return app ? app.appName : "";
      }
    },
    {
      title: "Id phiếu cha",
      dataIndex: "parentItemId",
      key: "parentItemId",
      width: "5%"
    },
    {
      title: "Mã phiếu cha",
      dataIndex: "parentReferenceCode",
      key: "parentReferenceCode",
      width: "5%"
    },
    {
      title: "Id của phiếu",
      dataIndex: "itemId",
      key: "itemId",
      width: "10%"
    },
    {
      title: "Id",
      dataIndex: "id",
      key: "id",
      width: "5%"
    }
  ];

  const propsTableHistory: TableProps<any> = {
    scroll: {
      x: "max-content"
    },
    bordered: true,
    rowKey: (record: any) => record.id,
    columns: columnsHistory.map((item) => ({
      ellipsis: true,
      align: "left",
      ...item
    })),
    dataSource: AppLogsByItemId?.listPayload,
    loading: LoadingAppLogsByItemId,
    size: "small",
    pagination: {
      pageSize: 10,
      showSizeChanger: true,
      showTotal: (total, range) => `${range[0]}-${range[1]} of ${total} items`
    }
  };

  useEffect(() => {
    if (workFlowInstance?.id && ListWorkflowHistoriesByIdInstance?.listPayload) {
      const groupedByRound = ListWorkflowHistoriesByIdInstance?.listPayload?.reduce(
        (acc: Record<number, any[]>, item) => {
          const round = item.round || 1;
          if (!acc[round]) acc[round] = [];
          acc[round].push(item);
          return acc;
        },
        {}
      );

      setRounds(
        Object.keys(groupedByRound)
          .sort((a, b) => Number(a) - Number(b))
          .map((roundKey) => ({
            key: `round-${roundKey}`,
            label: `Round ${roundKey}`,
            children: renderRound(groupedByRound[Number(roundKey)])
          }))
      );
    } else {
      setRounds([]);
    }
  }, [workFlowInstance?.id, ListWorkflowHistoriesByIdInstance, itemId]);

  useEffect(() => {
    if (workFlowInstance?.id && ListWorkflowHistoriesStepByIdInstance?.listPayload) {
      const groupedByRound = ListWorkflowHistoriesStepByIdInstance?.listPayload?.reduce(
        (acc: Record<number, any[]>, item) => {
          const round = item.round || 1;
          if (!acc[round]) acc[round] = [];
          acc[round].push(item);
          return acc;
        },
        {}
      );

      setRoundsWorkflow(
        Object.keys(groupedByRound)
          .sort((a, b) => Number(a) - Number(b))
          .map((roundKey) => ({
            key: `round-${roundKey}`,
            label: `Round ${roundKey}`,
            children: renderRoundWorkflow(groupedByRound[Number(roundKey)])
          }))
      );
    } else {
      setRoundsWorkflow([]);
    }
  }, [workFlowInstance?.id, ListWorkflowHistoriesStepByIdInstance, itemId]);

  useEffect(() => {
    setTabKey((k) => k + 1);
  }, [itemId]);

  return (
    <Spin
      spinning={
        LoadingAppLogsByItemId ||
        LoadingListApp ||
        LoadingListWorkflowHistoriesByIdInstance ||
        LoadingWorkflowTemplateById ||
        LoadingListWorkflowHistoriesStepByIdInstance
      }
    >
      <Tabs
        key={tabKey}
        type="card"
        defaultActiveKey="workflow"
        items={[
          {
            key: "workflow",
            label: (
              <span>
                Quy trình{" "}
                <ReloadOutlined
                  style={{
                    fontSize: 15,
                    marginLeft: 6,
                    color: "#1677ff",
                    cursor: "pointer",
                    verticalAlign: "middle"
                  }}
                  onClick={() => {
                    if (workFlowInstance?.id) {
                      // refetchListWorkflowHistoriesByIdInstance();
                      refetchWorkflowTemplateById();
                      message.success("Làm mới bước quy trình thành công");
                    }
                  }}
                />
              </span>
            ),
            children: (
              <div>
                <strong
                  style={{
                    display: "block", // cho xuống dòng
                    fontSize: 15,
                    // chữ lớn hơn bình thường
                    fontWeight: 600, // hơi đậm nhưng không quá nặng
                    marginBottom: 16,
                    marginLeft: 20, // khoảng cách phía dưới
                    color: "#333", // màu chữ tối, dễ đọc
                    lineHeight: 1.4 // khoảng cách dòng
                  }}
                >
                  {WorkflowTemplateById?.payload?.workflowName}
                </strong>
                {roundsWorkflow.length > 0 ? (
                  <Tabs type="card" defaultActiveKey="round-1" items={roundsWorkflow} />
                ) : (
                  <Empty description="Quy trình" />
                )}
              </div>
            )
          },
          {
            key: "history",
            label: (
              <span>
                Nhật ký hoạt động quy trình{" "}
                <ReloadOutlined
                  style={{
                    fontSize: 15,
                    marginLeft: 6,
                    color: "#1677ff",
                    cursor: "pointer",
                    verticalAlign: "middle"
                  }}
                  onClick={() => {
                    if (workFlowInstance?.id) {
                      refetchListWorkflowHistoriesByIdInstance();
                      message.success("Làm mới nhật ký hoạt động quy trình thành công");
                    }
                  }}
                />
              </span>
            ),
            children: (
              <div>
                {rounds.length > 0 ? (
                  <Tabs type="card" defaultActiveKey="round-1" items={rounds} />
                ) : (
                  <Empty description="Không có nhật ký hoạt động quy trình" />
                )}
              </div>
            )
          },
          {
            key: "activity-log",
            label: (
              <span>
                Nhật ký hoạt động{" "}
                <ReloadOutlined
                  style={{
                    fontSize: 15,
                    marginLeft: 6,
                    color: "#1677ff",
                    cursor: "pointer",
                    verticalAlign: "middle"
                  }}
                  onClick={() => {
                    refetchAppLogsByItemId();
                    message.success("Làm mới nhật ký hoạt động thành công");
                  }}
                />
              </span>
            ),
            children: (
              <Row gutter={[16, 16]}>
                <Col span={24}>
                  <Card>
                    <Space direction="vertical" style={{ width: "100%" }} size="large">
                      <Table {...propsTableHistory} />
                    </Space>
                  </Card>
                </Col>
              </Row>
            )
          }
        ]}
      />
    </Spin>
  );
}
