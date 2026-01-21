import dayjs from "dayjs";
import { TASK_STATUS } from "~/units/constants";
import WithErrorBoundaryCustom from "~/units/errorBounDary/WithErrorBoundaryCustom";

export type ProgressBarProps = {
  progress: number;
  progressText?: string;
  color?: string;
  borderColor?: string;
};

const _ProgressBar = ({ progress, progressText = "", color = "", borderColor = "" }: ProgressBarProps) => {
  // Ensure progress value stays between 0 and 100.
  const _progress = Math.min(Math.max(0, progress), 100);

  // Handle border-radius for full progress or no progress
  return (
    <div
      style={{
        display: "flex",
        width: "100%",
        flexDirection: "column",
        justifyContent: "center"
      }}
    >
      <div
        style={{
          position: "relative",
          height: "24px",
          width: "100%",
          borderRadius: "10px",
          border: `2px solid ${borderColor}`
        }}
      >
        <div
          style={{
            position: "absolute",
            height: "100%",
            width: `${_progress}%`,
            backgroundColor: color,
            borderRadius: "6px",
            transition: "all 0.25s"
          }}
        />
        <div
          style={{
            position: "absolute",
            inset: 0,
            display: "flex",
            justifyContent: "center",
            alignItems: "center",
            padding: "0 8px",
            whiteSpace: "nowrap",
            textOverflow: "ellipsis",
            overflow: "hidden"
          }}
        >
          <span style={{ color: "#000000" }}>{progressText}</span>
        </div>
      </div>
    </div>
  );
};

export const ProgressBar = WithErrorBoundaryCustom(_ProgressBar);

export function getProgressColor(completedDate: string, toDate: string, status: string, type: "C" | "B" | "I"): string {
  const today = dayjs();
  const endDate = dayjs(toDate);
  const compDate = dayjs(completedDate);

  if (
    (endDate.isBefore(today) && status !== TASK_STATUS.COMPLETED) ||
    (status === TASK_STATUS.COMPLETED && endDate.isBefore(compDate))
  ) {
    return type === "C" ? "#ff4d4f" : type === "B" ? "#cf1322" : "#bc2929"; // Red if toDate < today
  }
  if (status === TASK_STATUS.COMPLETED) {
    return type === "C" ? "#52c41a" : type === "B" ? "#389e0d" : "#2aae19"; // Green if completed
  }
  if (status === TASK_STATUS.VIEWED || status === TASK_STATUS.NEW) {
    return "#8c8c8c"; // White for these statuses
  }
  if (status === TASK_STATUS.IN_PROCESS || status === TASK_STATUS.REPORTING) {
    return type === "C" ? "#1890ff" : type === "B" ? "#096dd9" : "#0d65d9"; // Blue for these statuses
  }

  return "#8c8c8c"; // Gray for other cases
}

export function getStatusColor(completedDate: string, toDate: string, status: string): string {
  const today = dayjs();
  const endDate = dayjs(toDate);
  const compDate = dayjs(completedDate);

  if (
    (endDate.isBefore(today) && status !== TASK_STATUS.COMPLETED) ||
    (status === TASK_STATUS.COMPLETED && endDate.isBefore(compDate))
  ) {
    return "volcano";
  }
  if (status === TASK_STATUS.COMPLETED) {
    return "green"; // Green if completed
  }
  if (status === TASK_STATUS.VIEWED || status === TASK_STATUS.NEW) {
    return "default"; // White for these statuses
  }
  if (status === TASK_STATUS.IN_PROCESS || status === TASK_STATUS.REPORTING) {
    return "processing"; // Blue for these statuses
  }

  return "default"; // Gray for other cases
}
