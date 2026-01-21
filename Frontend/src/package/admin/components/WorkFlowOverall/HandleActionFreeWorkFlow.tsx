import { CheckOutlined, CloseOutlined } from "@ant-design/icons";
import { Button, Divider, Form, Space, Spin, TreeSelect } from "antd";
import TextArea from "antd/es/input/TextArea";
import { useEffect, useState } from "react";
import { useGetAllUsersQuery } from "~/API/services/AppField.service";
import { useGetListUnitQuery } from "~/API/services/UnitApis.service";
import { useGetUserQuery } from "~/API/services/UserApis.service";
import { useGetWorkflowInstancesByIdQuery, useUpdateStepWorkFlowMutation } from "~/API/services/WorkFlowApis.service";
import { UnitDTO } from "~/models/unitDto";
import { UserDTO } from "~/models/userDto";
import { ACTION_WORKFLOW } from "~/units/constants";
import WithErrorBoundaryCustom from "~/units/errorBounDary/WithErrorBoundaryCustom";
import { HandleError } from "..";
import { arrayToTree, renderTree } from "../../features/unit";
import CustomSelect from "../CustomSelect/CustomSelect";

interface HandleActionFreeWorkFlowProps {
  appId: string;
  itemId: string;
  setVisible: (value: boolean) => void;
  refetchAppFieldByAppCode: () => void;
  refetchDataByIdTableNew: () => void;
  setVisibleDrawerMain: (value: boolean) => void;
  action: string | null;
  setWorkflowStatus: (value: number | null) => void;
  textButton: string | null;
}

function _HandleActionFreeWorkFlow(props: HandleActionFreeWorkFlowProps) {
  const {
    appId,
    itemId,
    setVisible,
    refetchAppFieldByAppCode,
    refetchDataByIdTableNew,
    setVisibleDrawerMain,
    action,
    setWorkflowStatus,
    textButton
  } = props;

  const [form] = Form.useForm();
  const departmentId = Form.useWatch("departmentId", form);
  const [isSendBack, setIsSendBack] = useState(false);

  const [listUnitTree, setListUnitTree] = useState<UnitDTO[]>([]);
  const { data: ListUnit, isLoading: LoadingListUnit } = useGetListUnitQuery({ pageSize: 0, pageNumber: 0 });

  const { data: ListUsers, isLoading: LoadingListUsers } = useGetAllUsersQuery();
  const { data: user } = useGetUserQuery({ fetch: false });
  const { data: intance, isLoading: LoadingIntance } = useGetWorkflowInstancesByIdQuery({ itemId: itemId });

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
      if (isSendBack) values.userId = intance?.payload?.createdById;

      if (action === ACTION_WORKFLOW.APPROVE) {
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
    if (ListUnit?.listPayload) {
      setListUnitTree(arrayToTree(ListUnit.listPayload));
    }
  }, [ListUnit]);

  useEffect(() => {
    if (user?.payload.data.workflowMessage) {
      form.setFieldsValue({
        message: user?.payload.data.workflowMessage
      });
    }
  }, [user]);

  return (
    <Spin spinning={LoadingListUsers || LoadingUpdateStepWorkFlow || LoadingIntance}>
      <Form layout="horizontal" form={form} onFinish={onFinish} labelCol={{ span: 6 }} labelAlign="left">
        {action === ACTION_WORKFLOW.APPROVE &&
          !isSendBack &&
          user?.payload?.data.id != intance?.payload?.createdById && (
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
                  <CustomSelect
                    users={ListUsers?.listPayload.filter((u: UserDTO) => u.unitId === departmentId) ?? []}
                  />
                </Form.Item>
              )}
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
          {action === ACTION_WORKFLOW.APPROVE && user?.payload?.data.id != intance?.payload?.createdById && (
            <Button
              htmlType="submit"
              type="primary"
              icon={<CheckOutlined />}
              onClick={() => {
                setIsSendBack(true);
              }}
              style={{ background: "#52c41a", borderColor: "#52c41a" }}
            >
              Gửi về người tạo
            </Button>
          )}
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

export const HandleActionFreeWorkFlow = WithErrorBoundaryCustom(_HandleActionFreeWorkFlow);
