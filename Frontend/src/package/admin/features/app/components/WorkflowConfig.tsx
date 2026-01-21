/* eslint-disable react-hooks/exhaustive-deps */
import {
  useGetListWorkflowTemplateQuery,
  useGetWorkflowAppByAppIdQuery,
  useInsertWorkflowAppMutation
} from "@API/services/WorkflowTemplateApis.service";
import { HandleError } from "@admin/components";
import { CloseOutlined, SaveOutlined } from "@ant-design/icons";
import WithErrorBoundaryCustom from "@units/errorBounDary/WithErrorBoundaryCustom";
import { Button, Col, Form, Row, Select, Space, Spin, Switch } from "antd";
import { useEffect } from "react";

interface IProps {
  appId?: string;
  setVisible: (isOpenModal: boolean) => void;
}

function _WorkflowConfig(props: IProps) {
  const { appId, setVisible } = props;

  const { data: WorkflowApp, isLoading: isLoadingWorkflowApp } = useGetWorkflowAppByAppIdQuery(
    {
      appId: appId || ""
    },
    {
      skip: !appId
    }
  );
  const { data: ListWorkflow, isLoading: LoadingListWorkflow } = useGetListWorkflowTemplateQuery({
    pageSize: 0,
    pageNumber: 0
  });
  const [InsertWorkflowApp, { isLoading: isLoadingInsertWorkflowApp }] = useInsertWorkflowAppMutation();
  const [formWorkflowApp] = Form.useForm();

  const templateOptions = [
    ...(ListWorkflow?.listPayload?.map((x) => ({
      label: `${x.workflowName} ${x.freedom === false ? "(chuẩn)" : "(tự do)"}`,
      value: x.id
    })) || [])
  ];

  useEffect(() => {
    if (!appId) {
      formWorkflowApp.resetFields();
      return;
    }

    const templateId = WorkflowApp?.payload?.id;

    // Nếu không có payload hoặc là Guid.Empty thì reset
    if (!templateId || templateId === "00000000-0000-0000-0000-000000000000") {
      formWorkflowApp.resetFields();
      return;
    }

    // Có dữ liệu hợp lệ thì gán
    formWorkflowApp.setFieldsValue({
      ...WorkflowApp.payload,
      templateId,
      isSignature: WorkflowApp?.payload?.isSignature
    });
  }, [appId, WorkflowApp?.payload, ListWorkflow?.listPayload]);

  const onFinishSaveWorkflowApp = async (values: any) => {
    try {
      const payload = {
        appId: props.appId,
        templateId: values.templateId,
        isSignature: values.isSignature
      };

      const res = await InsertWorkflowApp({ workflowApp: payload }).unwrap();
      if (res.success) {
        setVisible(false);
      }
    } catch (error: any) {
      await HandleError(error);
    }
  };

  return (
    <div className={"workflowConfig"}>
      <Row>
        <Col span={24}>
          <Spin spinning={isLoadingWorkflowApp || isLoadingInsertWorkflowApp || LoadingListWorkflow} size={"large"}>
            <Form form={formWorkflowApp} layout="horizontal" name="formWorkflowApp" onFinish={onFinishSaveWorkflowApp}>
              <Form.Item name={"id"} hidden />

              <Form.Item
                name="templateId"
                label="Chọn quy trình"
                rules={[{ required: true, message: "Vui chọn quy trình!" }]}
              >
                <Select placeholder="Chọn quy trình" style={{ height: 40 }} options={templateOptions} />
              </Form.Item>

              <Form.Item
                name="isSignature"
                label="Áp dụng kí số"
                valuePropName="checked"
                style={{ marginBottom: 0 }}
                rules={[{ required: true, message: "Vui lòng chọn áp dụng kí số!" }]}
                initialValue={false}
              >
                <Switch checkedChildren="Có" unCheckedChildren="Không" />
              </Form.Item>

              <Form.Item>
                <Space style={{ float: "right" }}>
                  <Button onClick={() => setVisible(false)} icon={<CloseOutlined />}>
                    Hủy
                  </Button>
                  <Button type="primary" htmlType="submit" icon={<SaveOutlined />} block size={"middle"}>
                    Lưu
                  </Button>
                </Space>
              </Form.Item>
            </Form>
          </Spin>
        </Col>
      </Row>
    </div>
  );
}

export const WorkflowConfig = WithErrorBoundaryCustom(_WorkflowConfig);
