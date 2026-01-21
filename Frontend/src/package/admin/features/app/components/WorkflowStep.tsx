import WithErrorBoundaryCustom from "@units/errorBounDary/WithErrorBoundaryCustom";
import { Card, Col, Row, Spin } from "antd";

import { useGetListUserQuery, useGetUserQuery } from "@API/services/UserApis.service";
import dayjs from "dayjs";
import { useParams } from "react-router-dom";
import { useGetAppFieldByAppCodeHistoryQuery } from "~/API/services/AppField.service";
import { useGetListWorkflowStepByIdTemplateQuery } from "~/API/services/WorkflowStepApis.service";
interface IProps {
  idWorkflowStep?: string;
  idTemplate?: string;
}
function _WorkflowStep(props: IProps) {
  const { appCode } = useParams();
  const { idWorkflowStep, idTemplate } = props;
  const { data: user } = useGetUserQuery({ fetch: false });

  const { data: ListUser } = useGetListUserQuery({
    pageSize: 0,
    pageNumber: 0
  });

  const { data: AppFieldByAppCodeHistory, isLoading: LoadingAppFieldByAppCodeHistory } =
    useGetAppFieldByAppCodeHistoryQuery({ appCode: appCode! }, { skip: !appCode });

  const { data: WorkflowStepByIdTemplate, isLoading: LoadingWorkflowStepByIdTemplate } =
    useGetListWorkflowStepByIdTemplateQuery(
      {
        pageNumber: 0,
        pageSize: 0,
        idTemplate: idTemplate || ""
      },
      {
        skip: !idTemplate
      }
    );
  const userWorkflowInstanceData = AppFieldByAppCodeHistory?.payload?.data.find((x) => x.Id === idWorkflowStep);
  const currentStep = userWorkflowInstanceData?.workflowInstances?.[0]?.currentStep;

  return (
    <Spin spinning={LoadingWorkflowStepByIdTemplate || LoadingAppFieldByAppCodeHistory}>
      <div style={{ padding: 24 }}>
        <Row gutter={[16, 16]}>
          <Col span={24}>
            {/* Bước 0 - Mặc định */}
            {(() => {
              const defaultStep = {
                createdDate: userWorkflowInstanceData?.CreatedAt ?? "",
                updatedDate: userWorkflowInstanceData?.UpdatedAt ?? "",
                createdByName: user?.payload?.data?.fullName || "—",
                isDraft:
                  userWorkflowInstanceData?.workflowInstances?.[0]?.isDraft === true ? "Chưa gửi duyệt" : "Đã gửi duyệt"
              };

              return (
                <div
                  style={{
                    display: "flex",
                    alignItems: "center",
                    marginBottom: 16,
                    position: "relative"
                  }}
                >
                  <Card
                    title={<span style={{ color: "#1890ff", fontWeight: 500 }}>{"Bước 1"}</span>}
                    style={{
                      flex: 1,
                      border: "1px solid #91d5ff",
                      borderRadius: 8,
                      backgroundColor: "#f0faff"
                    }}
                    bodyStyle={{ padding: 24 }}
                  >
                    <Row gutter={[16, 8]}>
                      <Col span={12}>
                        <strong>Người thêm dữ liệu:</strong>{" "}
                        {ListUser?.listPayload?.find(
                          (x) =>
                            x.id === userWorkflowInstanceData?.workflowHistory.find((x: any) => x.status === 0).idUser
                        )?.fullName || ""}
                      </Col>
                      <Col span={12}>
                        <strong>Ngày tạo:</strong>{" "}
                        {defaultStep.createdDate ? new Date(defaultStep.createdDate).toLocaleDateString() : "—"}
                      </Col>
                      <Col span={12}>
                        <strong>Ngày cập nhật:</strong>{" "}
                        {defaultStep.updatedDate ? new Date(defaultStep.updatedDate).toLocaleDateString() : "—"}
                      </Col>
                      <Col span={12}>
                        <strong>Trạng thái:</strong> {defaultStep.isDraft}
                      </Col>
                    </Row>
                  </Card>

                  <div
                    style={{
                      width: 28,
                      height: 28,
                      borderRadius: "50%",
                      backgroundColor: "#1890ff",
                      color: "white",
                      fontWeight: "bold",
                      display: "flex",
                      justifyContent: "center",
                      alignItems: "center",
                      marginLeft: 12,
                      position: "relative",
                      flexShrink: 0,
                      userSelect: "none"
                    }}
                  >
                    1
                    {(WorkflowStepByIdTemplate?.listPayload?.length || 0) > 0 && (
                      <div
                        style={{
                          position: "absolute",
                          top: 28,
                          left: 14,
                          width: 2,
                          height: 40,
                          backgroundColor: "#91d5ff"
                        }}
                      />
                    )}
                  </div>
                </div>
              );
            })()}

            {/* Các bước workflow */}
            {WorkflowStepByIdTemplate?.listPayload?.map((process: any, index: number) => (
              <div
                key={process.id}
                style={{
                  display: "flex",
                  alignItems: "center",
                  marginBottom: 16,
                  position: "relative"
                }}
              >
                <Card
                  title={<span style={{ color: "#1890ff", fontWeight: 500 }}>{"Bước " + (process.order + 1)}</span>}
                  style={{
                    flex: 1,
                    border: "1px solid #91d5ff",
                    borderRadius: 8,
                    backgroundColor: process.order + 1 <= currentStep ? "#f0faff" : "#e9e9e9"
                  }}
                  bodyStyle={{ padding: 24 }}
                >
                  {process.order < currentStep ? (
                    <Row gutter={[16, 8]}>
                      <Col span={12}>
                        <strong>Người thực hiện:</strong>{" "}
                        {ListUser?.listPayload?.find(
                          (x) =>
                            x.id ===
                            userWorkflowInstanceData?.workflowHistory.find((x: any) => x.status === currentStep - 1)
                              .idUser
                        )?.fullName || ""}
                      </Col>
                      <Col span={12}>
                        <strong>Ngày gửi duyệt:</strong>{" "}
                        {dayjs(
                          userWorkflowInstanceData?.workflowHistory.find((x: any) => x.status === currentStep - 1)
                            ?.createdDate
                        ).format("DD/MM/YYYY")}
                      </Col>

                      <Col span={12}>
                        <strong>Người duyệt:</strong>{" "}
                        {ListUser?.listPayload?.find(
                          (x) =>
                            x.id ===
                            userWorkflowInstanceData?.workflowHistory.find((x: any) => x.status === currentStep).idUser
                        )?.fullName || ""}
                      </Col>
                      <Col span={12}>
                        <strong>Ngày duyệt:</strong>{" "}
                        {dayjs(
                          userWorkflowInstanceData?.workflowHistory.find((x: any) => x.status === currentStep)
                            ?.createdDate
                        ).format("DD/MM/YYYY")}
                      </Col>
                    </Row>
                  ) : (
                    <Row gutter={[16, 8]}>
                      <Col span={12}>
                        <strong>Người thực hiện:</strong> {""}
                        {"—"}
                      </Col>
                      <Col span={12}>
                        <strong>Ngày gửi duyệt:</strong> {"—"}
                      </Col>
                      <Col span={12}>
                        <strong>Người duyệt:</strong> {"—"}
                      </Col>
                      <Col span={12}>
                        <strong>Ngày duyệt:</strong> {"—"}
                      </Col>
                    </Row>
                  )}
                </Card>

                {/* Vòng tròn bước */}
                <div
                  style={{
                    width: 28,
                    height: 28,
                    borderRadius: "50%",
                    backgroundColor: process.order + 1 <= currentStep ? "#1890ff" : "#d9d9d9",
                    color: "white",
                    fontWeight: "bold",
                    display: "flex",
                    justifyContent: "center",
                    alignItems: "center",
                    marginLeft: 12,
                    position: "relative",
                    flexShrink: 0,
                    userSelect: "none"
                  }}
                >
                  {process.order + 1}
                  {index !== (WorkflowStepByIdTemplate?.listPayload?.length || 0) - 1 && (
                    <div
                      style={{
                        position: "absolute",
                        top: 28,
                        left: 14,
                        width: 2,
                        height: 40,
                        backgroundColor: "#91d5ff"
                      }}
                    />
                  )}
                </div>
              </div>
            ))}
          </Col>
        </Row>
      </div>
    </Spin>
  );
}

export const WorkflowStep = WithErrorBoundaryCustom(_WorkflowStep);
