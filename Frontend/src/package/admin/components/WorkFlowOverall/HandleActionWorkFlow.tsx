import { CheckOutlined, CloseOutlined } from "@ant-design/icons";
import { Button, Divider, Form, Space, Spin, Typography } from "antd";
import TextArea from "antd/es/input/TextArea";
import { useEffect } from "react";
import { useGetAllUsersQuery } from "~/API/services/AppField.service";
import { useGetUserQuery } from "~/API/services/UserApis.service";
import { useGetValidApproversQuery, useUpdateStepWorkFlowMutation } from "~/API/services/WorkFlowApis.service";
import { ACTION_WORKFLOW, WORKFLOW_STEP_STATUS } from "~/units/constants";
import WithErrorBoundaryCustom from "~/units/errorBounDary/WithErrorBoundaryCustom";
import { HandleError } from "..";
import CustomSelect from "../CustomSelect/CustomSelect";

interface HandleActionWorkFlowProps {
  appId: string;
  itemId: string;
  setVisible: (value: boolean) => void;
  refetchAppFieldByAppCode: () => void;
  refetchDataByIdTableNew: () => void;
  setVisibleDrawerMain: (value: boolean) => void;
  action: string | null;
  setWorkflowStatus: (value: number | null) => void;
  textButton: string | null;
  uuidModal: string;
}

function _HandleActionWorkFlow(props: HandleActionWorkFlowProps) {
  const {
    appId,
    itemId,
    setVisible,
    refetchAppFieldByAppCode,
    refetchDataByIdTableNew,
    setVisibleDrawerMain,
    action,
    setWorkflowStatus,
    textButton,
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
      appId: appId
    },
    {
      skip: !appId
    }
  );

  const { data: ListUsers, isLoading: LoadingListUsers } = useGetAllUsersQuery();
  const { data: user } = useGetUserQuery({ fetch: false });

  const [updateStepWorkFlow, { isLoading: LoadingUpdateStepWorkFlow }] = useUpdateStepWorkFlowMutation();

  const onFinish = async (values: any) => {
    try {
      const payload: any = {
        itemId: itemId,
        isTerminated: false,
        isRequestToChange: false,
        isAssignment: false,
        message: values.message,
        appId: appId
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
      refetchAppFieldByAppCode();
      refetchDataByIdTableNew();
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
  useEffect(() => {
    if (user?.payload.data.workflowMessage) {
      form.setFieldsValue({
        message: user?.payload.data.workflowMessage
      });
    }
  }, [user]);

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
              {textButton}
            </Button>
          </Space>
        </Form.Item>
      </Form>
    </Spin>
  );
}

export const HandleActionWorkFlow = WithErrorBoundaryCustom(_HandleActionWorkFlow);
