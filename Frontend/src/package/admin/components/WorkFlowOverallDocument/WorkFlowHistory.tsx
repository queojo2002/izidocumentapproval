import { useGetListUnitQuery } from "@API/services/UnitApis.service";
import { useGetListUserQuery } from "@API/services/UserApis.service";

import {
  ApartmentOutlined,
  CheckCircleFilled,
  ClockCircleTwoTone,
  HistoryOutlined,
  IssuesCloseOutlined,
  MinusCircleOutlined,
  ReloadOutlined,
  StopOutlined,
  UserOutlined,
  UserSwitchOutlined
} from "@ant-design/icons";
import { Empty, message, Spin, Steps, Tabs, Typography } from "antd";
import dayjs from "dayjs";
import { useEffect, useState } from "react";

import {
  useGetListWorkflowHistoriesByIdInstanceQuery,
  useGetListWorkflowHistoriesStepByIdInstanceQuery
} from "~/API/services/WorkFlowDocumentApis.service";
import { useGetWorkflowTemplateByIdQuery } from "~/API/services/WorkflowTemplateApis.service";
import { WorkflowDocumentDTO } from "~/models/WorkflowDocumentDTO";

interface WorkFlowHistoryProps {
  workFlowInstance: WorkflowDocumentDTO | undefined;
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
  const {
    data: ListWorkflowHistoriesStepByIdInstance,
    isLoading: LoadingListWorkflowHistoriesStepByIdInstance,
    refetch: refetchListWorkflowHistoriesStepByIdInstance
  } = useGetListWorkflowHistoriesStepByIdInstanceQuery(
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
                    <span style={{ fontWeight: 500 }}>Người được ủy quyền: </span>
                    <span style={{ fontWeight: 500 }}>{userMap[item.userAssignmentId]?.fullName}</span>
                  </Typography.Paragraph>
                )}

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
                      refetchListWorkflowHistoriesStepByIdInstance();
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
                    display: "block",
                    fontSize: 15,
                    fontWeight: 600,
                    marginBottom: 16,
                    marginLeft: 20,
                    color: "#333",
                    lineHeight: 1.4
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
          }
        ]}
      />
    </Spin>
  );
}
