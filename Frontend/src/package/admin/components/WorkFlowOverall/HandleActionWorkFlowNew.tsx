import { CheckOutlined, CloseOutlined } from "@ant-design/icons";
import { Button, Divider, Form, Space, Spin, Typography } from "antd";
import TextArea from "antd/es/input/TextArea";
import { FormInstance } from "antd/lib";
import { useEffect } from "react";
import { useInsertDynamicDataMutation, useUpdateDynamicDataMutation } from "~/API/services/AppField.service";
import { useGetUserQuery } from "~/API/services/UserApis.service";
import { useGetValidApproversQuery } from "~/API/services/WorkFlowApis.service";
import { WORKFLOW_STEP_STATUS } from "~/units/constants";
import WithErrorBoundaryCustom from "~/units/errorBounDary/WithErrorBoundaryCustom";
import { HandleError } from "..";
import CustomSelect from "../CustomSelect/CustomSelect";

interface HandleActionWorkFlowNewProps {
  uuidModal: string;
  itemId?: string;
  appId: string;
  setVisible: (value: boolean) => void;
  refetchAppFieldByAppCode: () => void;
  refetchDataByIdTableNew: () => void;
  payload: any;
  setVisibleDrawerMain: (value: boolean) => void;
  formMain: FormInstance<any>;
  action: string | null;
  setWorkflowStatus: (value: number | null) => void;
  textButton: string | null;
}

function _HandleActionWorkFlowNew(props: HandleActionWorkFlowNewProps) {
  const {
    uuidModal,
    itemId,
    appId,
    setVisible,
    refetchAppFieldByAppCode,
    refetchDataByIdTableNew,
    payload,
    setVisibleDrawerMain,
    formMain,
    action,
    setWorkflowStatus,
    textButton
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
  const { data: user } = useGetUserQuery({ fetch: false });

  const [newDataInApp, { isLoading: LoadingNewDataInApp }] = useInsertDynamicDataMutation();
  const [updateDataInApp, { isLoading: LoadingUpdateDataInApp }] = useUpdateDynamicDataMutation();

  const onFinish = async (values: any) => {
    try {
      if (!itemId || itemId === "00000000-0000-0000-0000-000000000000") {
        const result = await newDataInApp({
          data: {
            ...payload,
            ...values
          }
        }).unwrap();
        if (result.success) {
          setVisibleDrawerMain(false);
          setVisible(false);
          formMain.resetFields();
          form.resetFields();
        }
      } else {
        const result = await updateDataInApp({
          data: {
            ...payload,
            ...values,
            sendApproval: true
          }
        }).unwrap();
        if (result.success) {
          setVisibleDrawerMain(false);
          setVisible(false);
          formMain.resetFields();
          form.resetFields();
        }
      }
    } catch (error: any) {
      await HandleError(error);
    } finally {
      refetchAppFieldByAppCode();
      refetchDataByIdTableNew();
      setWorkflowStatus(null);
      refetchValidApprovers();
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
    if (user?.payload.data.workflowMessage) {
      form.setFieldsValue({
        message: user?.payload.data.workflowMessage
      });
    }
  }, [user]);

  useEffect(() => {
    if (ValidApprovers?.payload?.users && ValidApprovers?.payload?.typeApprover === WORKFLOW_STEP_STATUS.USER) {
      if (ValidApprovers?.payload?.users.length > 0) {
        form.setFieldsValue({
          userId: ValidApprovers?.payload?.users[0]?.id
        });
      }
    }
  }, [ValidApprovers?.payload?.users, ValidApprovers?.payload?.typeApprover, payload]);

  useEffect(() => {
    if (uuidModal) {
      refetchValidApprovers();
    }
  }, [uuidModal]);

  return (
    <Spin spinning={LoadingValidApprovers || LoadingNewDataInApp || LoadingUpdateDataInApp || FetchingValidApprovers}>
      <Form layout="horizontal" form={form} onFinish={onFinish} labelCol={{ span: 6 }} labelAlign="left">
        <Form.Item label="Gửi đến bước">
          <Text style={{ fontSize: 14, fontWeight: "bold" }}>{ValidApprovers?.payload?.workflowStep?.stepName}</Text>
        </Form.Item>

        <Form.Item name="userId" label="Người xử lý">
          <CustomSelect users={ValidApprovers?.payload?.users ?? []} />
        </Form.Item>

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

export const HandleActionWorkFlowNew = WithErrorBoundaryCustom(_HandleActionWorkFlowNew);
