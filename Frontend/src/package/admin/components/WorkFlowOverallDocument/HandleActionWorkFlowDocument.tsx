import { CheckOutlined, CloseOutlined } from "@ant-design/icons";
import { Button, Divider, Form, Space, Spin, Typography } from "antd";
import TextArea from "antd/es/input/TextArea";
import { useEffect } from "react";
import { useGetAllUsersQuery } from "~/API/services/AppField.service";
import { useGetValidApproversQuery, useUpdateStepWorkFlowMutation } from "~/API/services/WorkFlowDocumentApis.service";
import { ACTION_WORKFLOW, WORKFLOW_STEP_STATUS } from "~/units/constants";
import WithErrorBoundaryCustom from "~/units/errorBounDary/WithErrorBoundaryCustom";

import CustomSelect from "../CustomSelect/CustomSelect";
import { HandleError } from "../HandleError/HandleError";

interface HandleActionWorkFlowProps {
  typeDocument: string;
  itemId: string;
  setVisible: (value: boolean) => void;
  refetchListText: () => void;
  refetchWorkflowDocment: () => void;
  setVisibleDrawerMain: (value: boolean) => void;
  action: string | null;
  setWorkflowStatus: (value: number | null) => void;
  uuidModal: string;
}

function _HandleActionWorkFlowDocument(props: HandleActionWorkFlowProps) {
  const {
    typeDocument,
    itemId,
    setVisible,
    refetchListText,
    refetchWorkflowDocment,
    setVisibleDrawerMain,
    action,
    setWorkflowStatus,
    uuidModal
  } = props;

  const [form] = Form.useForm();
  const { Text } = Typography;

  const {
    data: ValidApprovers,
    isLoading: LoadingValidApprovers,
    isFetching: FetchingValidApprovers,
    refetch: refetchValidApprovers
  } = useGetValidApproversQuery(
    {
      itemId: itemId || "00000000-0000-0000-0000-000000000000",
      typeDocument: typeDocument
    },
    {
      skip: !typeDocument
    }
  );

  const { data: ListUsers, isLoading: LoadingListUsers } = useGetAllUsersQuery();

  const [updateStepWorkFlow, { isLoading: LoadingUpdateStepWorkFlow }] = useUpdateStepWorkFlowMutation();

  const onFinish = async (values: any) => {
    try {
      const payload: any = {
        itemId: itemId,
        isTerminated: false,
        isRequestToChange: false,
        isAssignment: false,
        message: values.message,
        typeDocument: typeDocument
      };

      if (action === ACTION_WORKFLOW.APPROVE && ValidApprovers?.payload?.isLastStep === true) {
        payload.isCompleted = true;
        payload.isTerminated = false;
        payload.isRequestToChange = false;
        payload.isAssignment = false;
        payload.userIdApprove = undefined;
      } else if (action === ACTION_WORKFLOW.APPROVE && ValidApprovers?.payload?.isLastStep === false) {
        payload.userIdApprove = values.userId || undefined;
        payload.isTerminated = false;
        payload.isRequestToChange = false;
        payload.isAssignment = false;
        payload.isCompleted = false;
      } else if (action === ACTION_WORKFLOW.REJECT) {
        payload.isTerminated = true;
        payload.isCompleted = false;
        payload.isRequestToChange = false;
        payload.isAssignment = false;
      } else if (action === ACTION_WORKFLOW.REQUEST_EDIT) {
        payload.isRequestToChange = true;
        payload.isTerminated = false;
        payload.isCompleted = false;
        payload.isAssignment = false;
      } else if (action === ACTION_WORKFLOW.DELEGATE) {
        payload.isAssignment = true;
        payload.userIdApprove = values.userId || undefined;
        payload.isTerminated = false;
        payload.isCompleted = false;
        payload.isRequestToChange = false;
      }

      const updateResult = await updateStepWorkFlow(payload).unwrap();
      if (updateResult.success) {
        setVisible(false);
        form.resetFields();
        setVisibleDrawerMain(false);
      }
    } catch (error: any) {
      await HandleError(error);
    } finally {
      refetchListText();
      refetchWorkflowDocment();
      refetchValidApprovers();
      setWorkflowStatus(null);
    }
  };

  useEffect(() => {
    if (itemId) {
      form.resetFields();
    }
  }, [itemId]);

  useEffect(() => {
    if (action) {
      form.resetFields();
    }
  }, [action]);

  useEffect(() => {
    if (
      ValidApprovers?.payload?.users &&
      ValidApprovers?.payload?.typeApprover === WORKFLOW_STEP_STATUS.USER &&
      action === ACTION_WORKFLOW.APPROVE
    ) {
      if (ValidApprovers?.payload?.users.length > 0) {
        form.setFieldsValue({
          userId: ValidApprovers?.payload?.users[0]?.id
        });
      }
    }
  }, [ValidApprovers?.payload?.users, ValidApprovers?.payload?.typeApprover, action]);

  useEffect(() => {
    if (uuidModal) {
      refetchValidApprovers();
    }
  }, [uuidModal]);

  return (
    <Spin spinning={LoadingValidApprovers || LoadingListUsers || LoadingUpdateStepWorkFlow || FetchingValidApprovers}>
      <Form layout="horizontal" form={form} onFinish={onFinish} labelCol={{ span: 6 }} labelAlign="left">
        {action === ACTION_WORKFLOW.APPROVE && ValidApprovers?.payload?.isLastStep === false && (
          <>
            <Form.Item label="Gửi đến bước">
              <Text style={{ fontSize: 14, fontWeight: "bold" }}>
                {ValidApprovers?.payload?.workflowStep?.stepName}
              </Text>
            </Form.Item>

            <Form.Item name="userId" label="Người xử lý">
              <CustomSelect users={ValidApprovers?.payload?.users ?? []} />
            </Form.Item>
          </>
        )}

        {action === ACTION_WORKFLOW.DELEGATE && (
          <>
            <Form.Item name="userId" label="Người ủy quyền">
              <CustomSelect users={ListUsers?.listPayload ?? []} />
            </Form.Item>
          </>
        )}

        <Form.Item name="message" label="Ghi chú" rules={[{ required: true, message: "Vui lòng nhập ghi chú" }]}>
          <TextArea placeholder="Ghi chú" rows={4} allowClear showCount />
        </Form.Item>

        <Divider />

        <Form.Item>
          <Space style={{ float: "right" }}>
            <Button type="default" icon={<CloseOutlined />} onClick={() => setVisible(false)}>
              Hủy bỏ
            </Button>

            <Button
              htmlType="submit"
              type="primary"
              icon={<CheckOutlined />}
              style={{ background: "#52c41a", borderColor: "#52c41a" }}
            >
              {action === ACTION_WORKFLOW.APPROVE && ValidApprovers?.payload?.isLastStep === true
                ? "Hoàn thành"
                : action === ACTION_WORKFLOW.APPROVE && ValidApprovers?.payload?.isLastStep === false
                ? "Đồng ý"
                : action === ACTION_WORKFLOW.REJECT
                ? "Từ chối"
                : action === ACTION_WORKFLOW.REQUEST_EDIT
                ? "Yêu cầu chỉnh sửa"
                : action === ACTION_WORKFLOW.DELEGATE
                ? "Xác nhận ủy quyền"
                : "Đồng ý"}
            </Button>
          </Space>
        </Form.Item>
      </Form>
    </Spin>
  );
}

export const HandleActionWorkFlowDocument = WithErrorBoundaryCustom(_HandleActionWorkFlowDocument);
