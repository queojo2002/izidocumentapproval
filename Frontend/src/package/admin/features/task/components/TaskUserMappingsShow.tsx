import { Card, Space, Spin, Tooltip } from "antd";
import React from "react";
import { useGetListUserQuery } from "~/API/services/UserApis.service";
import { TaskUserTaskMappingsProps } from "~/models/taskDTO";
import { UserDTO } from "~/models/userDto";
import WithErrorBoundaryCustom from "~/units/errorBounDary/WithErrorBoundaryCustom";

type SizeType = "small" | "medium" | "large";

const sizeMap: Record<SizeType, { size: number; fontSize: number }> = {
  small: { size: 24, fontSize: 12 },
  medium: { size: 32, fontSize: 13 },
  large: { size: 48, fontSize: 16 }
};

const _TaskUserMappingsShow: React.FC<TaskUserTaskMappingsProps> = (props) => {
  const { mappings, size } = props;

  const { data: ListUser, isLoading: LoadingGetListUser } = useGetListUserQuery({ pageSize: 0, pageNumber: 0 });

  const sortedMappings = [...mappings].sort((a, b) => {
    if (a.isProcessed === b.isProcessed) return 0;
    return a.isProcessed ? -1 : 1;
  });

  const displayedMappings = sortedMappings.length <= 8 ? sortedMappings.slice(0, 8) : sortedMappings.slice(0, 7);

  const hasMoreMappings = sortedMappings.length > 8;

  return (
    <Spin spinning={LoadingGetListUser}>
      <Space wrap key={mappings.length.toString()}>
        {displayedMappings.map((mapping, index) => (
          <Tooltip
            title={ListUser?.listPayload?.find((user: UserDTO) => user.id === mapping.userId)?.fullName}
            key={mapping.id}
          >
            <Card
              key={index}
              style={{
                width: sizeMap[size as SizeType].size,
                height: sizeMap[size as SizeType].size,
                border: `1px solid ${mapping.isProcessed ? "#2aae19" : "#f59e0b"}`,
                backgroundColor: "rgb(254 202 202)",
                color: "#000",
                fontSize: sizeMap[size as SizeType].fontSize,
                display: "flex",
                alignItems: "center",
                justifyContent: "center",
                padding: 0,
                borderRadius: "50%"
              }}
              bodyStyle={{ padding: 0 }}
            >
              <div style={{ fontSize: sizeMap[size as SizeType].fontSize }}>
                {mapping.userId
                  ? ListUser?.listPayload
                      ?.find((user: UserDTO) => user.id === mapping.userId)
                      ?.fullName.charAt(0)
                      .toUpperCase()
                  : ""}
              </div>
            </Card>
          </Tooltip>
        ))}
        {hasMoreMappings && (
          <Card
            style={{
              width: sizeMap[size as SizeType].size,
              height: sizeMap[size as SizeType].size,
              border: "1px solid #d9d9d9",
              backgroundColor: "rgb(254 202 202)",
              color: "#000",
              fontSize: sizeMap[size as SizeType].fontSize,
              display: "flex",
              alignItems: "center",
              justifyContent: "center",
              padding: 0,
              borderRadius: "50%"
            }}
            bodyStyle={{ padding: 0 }}
          >
            <div style={{ fontSize: sizeMap[size as SizeType].fontSize }}>...</div>
          </Card>
        )}
      </Space>
    </Spin>
  );
};

export const TaskUserMappingsShow = WithErrorBoundaryCustom(_TaskUserMappingsShow);
