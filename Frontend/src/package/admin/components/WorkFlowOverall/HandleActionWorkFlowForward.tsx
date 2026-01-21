import { CheckOutlined, CloseOutlined } from "@ant-design/icons";
import { Button, Divider, Form, Space, Spin, TreeSelect } from "antd";
import TextArea from "antd/es/input/TextArea";
import { useEffect, useState } from "react";
import { useGetAllUsersQuery } from "~/API/services/AppField.service";
import { useGetListUnitQuery } from "~/API/services/UnitApis.service";
import {
  useGetValidApproversQuery,
  useSendWorkflowOpinionMutation,
  useWorkflowForwardMutation
} from "~/API/services/WorkFlowApis.service";
import { UnitDTO } from "~/models/unitDto";
import { UserDTO } from "~/models/userDto";
import { ACTION_WORKFLOW, WORKFLOW_STEP_STATUS } from "~/units/constants";
import WithErrorBoundaryCustom from "~/units/errorBounDary/WithErrorBoundaryCustom";
import { HandleError } from "..";
import { arrayToTree, renderTree } from "../../features/unit";
import CustomSelect from "../CustomSelect/CustomSelect";

interface HandleActionWorkFlowForwardProps {
  appId: string;
  itemId: string;
  setVisible: (value: boolean) => void;
  refetchAppFieldByAppCode: () => void;
  refetchDataByIdTableNew: () => void;
  refetchDataForward: () => void;
  setVisibleDrawerMain: (value: boolean) => void;
  action: string | null;
  setWorkflowStatus: (value: number | null) => void;
  textButton: string | null;
  uuidModal: string;
}

function _HandleActionWorkFlowForward(props: HandleActionWorkFlowForwardProps) {
  const {
    appId,
    itemId,
    setVisible,
    refetchAppFieldByAppCode,
    refetchDataByIdTableNew,
    refetchDataForward,
    setVisibleDrawerMain,
    action,
    setWorkflowStatus,
    textButton,
    uuidModal
  } = props;

  const [form] = Form.useForm();
  const departmentId = Form.useWatch("departmentId", form);
  const [listUnitTree, setListUnitTree] = useState<UnitDTO[]>([]);
  const { data: ListUnit, isLoading: LoadingListUnit } = useGetListUnitQuery({ pageSize: 0, pageNumber: 0 });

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

  const [WorkFlowForward, { isLoading: LoadingUpdateStepWorkFlow }] = useWorkflowForwardMutation();
  const [sendWorkflowOpinion, { isLoading: LoadingSendWorkflowOpinion }] = useSendWorkflowOpinionMutation();

  const onFinish = async (values: any) => {
    try {
      const payload: any = {
        itemId: itemId,
        isTerminated: false,
        isRequestToChange: false,
        isAssignment: false,
        IsSendForward: false,
        message: values.message,
        appId: appId
      };

      if (action === ACTION_WORKFLOW.SENDFORWARD) {
        const updateResult = await sendWorkflowOpinion({
          itemId: itemId,
          appId: appId,
          message: values.message
        }).unwrap();
        if (updateResult.success) {
          setVisible(false);
          form.resetFields();
          setVisibleDrawerMain(false);
        }
      } else if (action === ACTION_WORKFLOW.DELEGATE) {
        payload.isAssignment = true;
        payload.userIdApprove = values.userId || undefined;
        payload.isTerminated = false;
        payload.isCompleted = false;
        payload.isRequestToChange = false;
        const updateResult = await WorkFlowForward(payload).unwrap();
        if (updateResult.success) {
          setVisible(false);
          form.resetFields();
          setVisibleDrawerMain(false);
        }
      }
    } catch (error: any) {
      await HandleError(error);
    } finally {
      refetchAppFieldByAppCode();
      refetchDataByIdTableNew();
      refetchDataForward();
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
    if (ListUnit?.listPayload) {
      setListUnitTree(arrayToTree(ListUnit.listPayload));
    }
  }, [ListUnit]);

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
    <Spin
      spinning={
        LoadingValidApprovers ||
        LoadingListUsers ||
        LoadingUpdateStepWorkFlow ||
        FetchingValidApprovers ||
        LoadingSendWorkflowOpinion
      }
    >
      <Form layout="horizontal" form={form} onFinish={onFinish} labelCol={{ span: 6 }} labelAlign="left">
        {action === ACTION_WORKFLOW.DELEGATE && (
          <>
            <Form.Item
              name="departmentId"
              label="Phòng ban"
              rules={[{ required: true, message: "Vui lòng chọn phòng ban!" }]}
            >
              <TreeSelect
                placeholder="Chọn phòng ban "
                loading={LoadingListUnit}
                showSearch
                treeNodeFilterProp="title"
                treeLine
                treeData={renderTree(listUnitTree)}
                allowClear
                onChange={(value) => {
                  form.setFieldsValue({
                    userId: undefined
                  });
                }}
              />
            </Form.Item>

            {departmentId && (
              <Form.Item
                name="userId"
                label="Người dùng"
                rules={[{ required: true, message: "Vui lòng chọn người được chuyển tiếp!" }]}
              >
                <CustomSelect users={ListUsers?.listPayload.filter((u: UserDTO) => u.unitId === departmentId) ?? []} />
              </Form.Item>
            )}
          </>
        )}

        {/* {action === ACTION_WORKFLOW.DELEGATE && (
          <>
            <Form.Item name="userId" label="Người ủy quyền">
              <CustomSelect users={ListUsers?.listPayload ?? []} />
            </Form.Item>
          </>
        )} */}

        <Form.Item
          name="message"
          label={action === ACTION_WORKFLOW.DELEGATE ? "Ghi chú" : "Ý kiến"}
          rules={[
            {
              required: true,
              message: action === ACTION_WORKFLOW.DELEGATE ? "Vui lòng nhập ghi chú" : "Vui lòng nhâp ý kiến"
            }
          ]}
        >
          <TextArea
            placeholder={action === ACTION_WORKFLOW.DELEGATE ? "Ghi chú" : "Ý kiến"}
            rows={4}
            allowClear
            showCount
          />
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
export const HandleActionWorkFlowForward = WithErrorBoundaryCustom(_HandleActionWorkFlowForward);
