import { Card, Col, Collapse, Row, Space, Spin, Typography } from "antd";
import dayjs from "dayjs";
import { useEffect, useState } from "react";
import { DragDropContext, Draggable, DropResult, Droppable } from "react-beautiful-dnd";
import { useGetListTaskManagementQuery } from "~/API/services/TaskManagement.service";
import { useGetListUserQuery } from "~/API/services/UserApis.service";
import { useDragAndDropWithStrictMode } from "~/hooks/useDragAndDropWithStrictMode";
import TaskManagement from "~/models/taskDTO";
import { UserDTO } from "~/models/userDto";
import CONSTANTS from "~/units/constants";
import WithErrorBoundaryCustom from "~/units/errorBounDary/WithErrorBoundaryCustom";
import { ProgressBar, TaskUserMappingsShow, getProgressColor } from "..";

interface KanbanBoardProps {
  selectedTask: TaskManagement | null;
  currentUser: UserDTO;
  onSelect: (task: TaskManagement | null) => void;
  onDropTask: (task: TaskManagement, columnKey: string) => void;
  onShowDetail: () => void;
  onShowMore: (userId: string, page: number) => void;
}

type Column = "new" | "inProgress" | "update" | "over";

const collectTasks = (task: TaskManagement): TaskManagement[] => {
  let result: TaskManagement[] = [task];
  if (task.children && task.children.length > 0) {
    task.children.forEach((child) => {
      result = result.concat(collectTasks(child));
    });
  }
  return result;
};

const _KanbanBoard: React.FC<KanbanBoardProps> = (props) => {
  const { selectedTask, currentUser, onSelect, onDropTask } = props;
  const { Text, Title, Paragraph } = Typography;
  const [tasks, setTasks] = useState<TaskManagement[]>([]);
  const [activeKey, setActiveKey] = useState<string | string[]>([]);
  const { isDragAndDropEnabled } = useDragAndDropWithStrictMode();

  const { data: ListTask, isLoading: LoadingGetListTask } = useGetListTaskManagementQuery({
    pageSize: 0,
    pageNumber: 0
  });
  const { data: ListUser, isLoading: LoadingGetListUser } = useGetListUserQuery({ pageSize: 0, pageNumber: 0 });

  const columns: {
    [key in Column]: { title: string; color: string; colorCard: string; filter: (task: TaskManagement) => boolean };
  } = {
    new: {
      title: "Công việc mới",
      color: "#ff3b30",
      colorCard: "#ffcac7",
      filter: (task: TaskManagement) => task.status === "New" || task.status === "Viewed"
    },
    inProgress: {
      title: "Đang xử lý",
      color: "#34c759",
      colorCard: "#cff8d9",
      filter: (task: TaskManagement) => task.status === "In Process"
    },
    update: {
      title: "Cập nhật",
      color: "#007aff",
      colorCard: "#cce5ff",
      filter: (task: TaskManagement) => task.status === "Update"
    },
    over: {
      title: "Đã hoàn thành",
      color: "#a2a2a2",
      colorCard: "#d1d1d1",
      filter: (task: TaskManagement) => task.status === "Completed"
    }
  };

  const handleDragEnd = (result: DropResult) => {
    const { source, destination, draggableId } = result;
    if (!destination) return;

    const sourceColumn = source.droppableId as Column;
    const destinationColumn = destination.droppableId as Column;
    const draggedTask: TaskManagement = tasks.find((task) => task.id === draggableId)!;

    if (draggedTask.parentTaskId === null) {
      return;
    }

    if (sourceColumn === "over" || destinationColumn === "over") {
      return;
    }

    if (sourceColumn === destinationColumn) {
      return;
    }

    if (
      (sourceColumn === "new" && destinationColumn === "inProgress") ||
      (sourceColumn === "inProgress" && destinationColumn === "new")
    ) {
      return;
    }

    if ((sourceColumn === "new" || sourceColumn === "inProgress") && destinationColumn === "update") {
      onDropTask(draggedTask, destinationColumn);
      return;
    }
  };

  const handleCardClick = (task: TaskManagement) => {
    onSelect(task);
  };

  const groupedTasks = tasks.reduce((acc, task) => {
    task.taskDepartmentMappings?.forEach((mapping) => {
      if (mapping.isProcessed && task.parentTaskId !== null) {
        if (!acc[mapping.userId]) {
          acc[mapping.userId] = {
            tasks: [],
            fullName: ListUser?.listPayload?.find((u: any) => u.id === mapping.userId)?.fullName || ""
          };
        }
        acc[mapping.userId].tasks.push(task);
      }
    });

    return acc;
  }, {} as Record<string, { tasks: TaskManagement[]; fullName: string }>);

  const renderTitle = (column: string) => {
    switch (column) {
      case "new":
        return (
          <div style={{ textAlign: "center", justifyContent: "center", width: "100%", color: "white" }}>
            {columns.new.title}
          </div>
        );
      case "inProgress":
        return (
          <div style={{ textAlign: "center", justifyContent: "center", width: "100%", color: "white" }}>
            {columns.inProgress.title}
          </div>
        );
      case "update":
        return (
          <div style={{ textAlign: "center", justifyContent: "center", width: "100%", color: "white" }}>
            {columns.update.title}
          </div>
        );
      case "over":
        return (
          <div style={{ textAlign: "center", justifyContent: "center", width: "100%", color: "white" }}>
            {columns.over.title}
          </div>
        );
      default:
        return (
          <div style={{ textAlign: "center", justifyContent: "center", width: "100%", color: "white" }}>
            {columns.new.title}
          </div>
        );
    }
  };

  const renderKanbanBoard = (tasks: TaskManagement[]) => (
    <DragDropContext onDragEnd={handleDragEnd}>
      <Row gutter={[16, 16]}>
        {Object.entries(columns).map(([columnId, column]) => (
          <Col key={columnId} xs={24} md={24 / 2} sm={24 / 2} lg={24 / 2} xl={24 / 4}>
            <Card
              type="inner"
              headStyle={{
                backgroundColor: columns[columnId as Column].color,
                height: 0
              }}
              title={renderTitle(columnId)}
              bodyStyle={{
                maxHeight: "50vh",
                borderRadius: "unset",
                overflowY: "auto"
              }}
            >
              {isDragAndDropEnabled && (
                <Droppable droppableId={columnId} key={columnId}>
                  {(provided) => (
                    <div
                      style={{
                        width: "100%",
                        minHeight: 10
                      }}
                      ref={provided.innerRef}
                      {...provided.droppableProps}
                    >
                      {tasks
                        .filter((task) => columns[columnId as Column].filter(task))
                        ?.map((task, index) => (
                          <Draggable key={task.id} draggableId={task.id} index={index}>
                            {(provided) => (
                              <Card
                                type="inner"
                                ref={provided.innerRef}
                                {...provided.draggableProps}
                                {...provided.dragHandleProps}
                                size="small"
                                style={{
                                  cursor: "pointer",
                                  width: "100%",
                                  marginBottom: 16,
                                  border: selectedTask?.id === task.id ? "2px solid #1890ff" : "1px solid #f0f0f0",
                                  ...provided.draggableProps.style
                                }}
                                title={
                                  <Title level={5} style={{ margin: 0, color: "black", fontSize: 13 }}>
                                    <span style={{ marginRight: 6 }}>&#8226;</span>
                                    {task.referenceNumber}
                                  </Title>
                                }
                                headStyle={{
                                  backgroundColor: columns[columnId as Column].colorCard
                                }}
                                onClick={() => handleCardClick(task)}
                              >
                                <Space direction="vertical" style={{ width: "100%" }}>
                                  <Paragraph
                                    style={{ margin: 0, fontSize: 12 }}
                                    ellipsis={{ rows: 2, tooltip: task.name ?? "C" }}
                                  >
                                    {task.name ?? "C"}
                                  </Paragraph>

                                  <Text style={{ fontSize: 12, color: "#a0a0a8" }} ellipsis>
                                    {dayjs(task.fromDate).format(CONSTANTS.DATE_FORMAT)} -{" "}
                                    {dayjs(task.toDate).format(CONSTANTS.DATE_FORMAT)}
                                  </Text>

                                  <div style={{ fontSize: 10, paddingTop: 4 }}>
                                    <TaskUserMappingsShow mappings={task.taskDepartmentMappings} size="small" />
                                  </div>

                                  <div style={{ fontSize: 10, paddingTop: 4 }}>
                                    <ProgressBar
                                      progress={task.percentCompleted}
                                      progressText={
                                        task.percentCompleted ? task.percentCompleted.toString() + "%" : "0%"
                                      }
                                      color={getProgressColor(task.modified, task.toDate, task.status, "C")}
                                      borderColor={getProgressColor(task.modified, task.toDate, task.status, "B")}
                                    />
                                  </div>
                                </Space>
                              </Card>
                            )}
                          </Draggable>
                        ))}
                      {provided.placeholder}
                    </div>
                  )}
                </Droppable>
              )}
            </Card>
          </Col>
        ))}
      </Row>
    </DragDropContext>
  );

  const userIds = Object.keys(groupedTasks);
  userIds.sort((a, b) => (a === currentUser?.id ? -1 : b === currentUser?.id ? 1 : 0));

  useEffect(() => {
    if (ListTask) {
      const allTasks = ListTask.listPayload?.flatMap((task) => collectTasks(task)) || [];
      setTasks(allTasks);
    }
  }, [ListTask]);

  useEffect(() => {
    if (currentUser?.id) {
      setActiveKey(currentUser?.id);
    }
  }, [currentUser?.id]);

  return (
    <Spin spinning={LoadingGetListUser || LoadingGetListTask || LoadingGetListUser}>
      <div style={{ height: "calc(100vh - 200px)", overflowY: "auto" }}>
        <Collapse style={{ width: "100%" }} activeKey={activeKey} onChange={(key) => setActiveKey(key)}>
          {userIds.map((userId) => (
            <Collapse.Panel header={groupedTasks[userId].fullName} key={userId}>
              {renderKanbanBoard(groupedTasks[userId].tasks)}
            </Collapse.Panel>
          ))}
        </Collapse>
      </div>
    </Spin>
  );
};

export const KanbanBoard = WithErrorBoundaryCustom(_KanbanBoard);
