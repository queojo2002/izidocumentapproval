import { CheckOutlined, CloseOutlined } from "@ant-design/icons";
import { Button, Divider, Form, Space, Spin, Typography } from "antd";
import TextArea from "antd/es/input/TextArea";
import { FormInstance } from "antd/lib";
import { useEffect } from "react";
import {
  useGetValidApproversQuery,
  useInsertWorkFlowDocumentMutation
} from "~/API/services/WorkFlowDocumentApis.service";
import { ACTION_WORKFLOW, WORKFLOW_STEP_STATUS } from "~/units/constants";
import WithErrorBoundaryCustom from "~/units/errorBounDary/WithErrorBoundaryCustom";
import { HandleError } from "..";
import CustomSelect from "../CustomSelect/CustomSelect";

interface HandleActionWorkFlowNewProps {
  uuidModal: string;
  itemId?: string;
  typeDocument: string;
  setVisible: (value: boolean) => void;
  refetchListText: () => void;
  refetchWorkflowDocment: () => void;
  payload: any;
  setVisibleDrawerMain: (value: boolean) => void;
  formMain: FormInstance<any>;
  action: string | null;
  setWorkflowStatus: (value: number | null) => void;
}

function _HandleActionWorkFlowNewDocument(props: HandleActionWorkFlowNewProps) {
  const {
    uuidModal,
    itemId,
    typeDocument,
    setVisible,
    refetchListText,
    refetchWorkflowDocment,
    payload,
    setVisibleDrawerMain,
    formMain,
    action,
    setWorkflowStatus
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

  const [insertWorkFlowDocument, { isLoading: LoadingInsertWorkFlowDocument }] = useInsertWorkFlowDocumentMutation();

  const onFinish = async (values: any) => {
    try {
      const result = await insertWorkFlowDocument({
        itemId: itemId!,
        userId: values.userId,
        typeDocument: typeDocument!,
        message: values.message
      }).unwrap();
      if (result.success) {
        setVisibleDrawerMain(false);
        setVisible(false);
        formMain.resetFields();
        form.resetFields();
      }
    } catch (error: any) {
      await HandleError(error);
    } finally {
      refetchListText();
      refetchWorkflowDocment();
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
    <Spin spinning={LoadingValidApprovers || LoadingInsertWorkFlowDocument || FetchingValidApprovers}>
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
              {action === ACTION_WORKFLOW.APPROVE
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

export const HandleActionWorkFlowNewDocument = WithErrorBoundaryCustom(_HandleActionWorkFlowNewDocument);
