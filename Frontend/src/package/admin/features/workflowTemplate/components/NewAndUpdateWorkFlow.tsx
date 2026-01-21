import { HandleError } from "@admin/components";
import { CloseOutlined, SaveOutlined } from "@ant-design/icons";
import {
  useGetWorkflowTemplateByIdQuery,
  useInsertWorkflowTemplateMutation,
  useUpdateWorkflowTemplateMutation
} from "@API/services/WorkflowTemplateApis.service";
import { WorkflowTemplateDTO } from "@models/workflowTemplateDTO";
import WithErrorBoundaryCustom from "@units/errorBounDary/WithErrorBoundaryCustom";
import { Button, Col, Form, Input, Row, Space, Spin } from "antd";
import { useEffect } from "react";
import { TableWorkFlowStep } from "./TableWorkFlowStep";

interface IProps {
  idWorkflowTemplate?: string;
  setIsOpenModal: (isOpenModal: boolean) => void;
  workflowType?: "TEMPLATE" | "FREE";
}

function _NewAndUpdateWorkFlow(props: IProps) {
  const { setIsOpenModal, workflowType } = props;
  const { idWorkflowTemplate } = props;

  const { data: WorkflowTemplate, isLoading: isLoadingWorkflowTemplate } = useGetWorkflowTemplateByIdQuery(
    {
      idWorkflowTemplate: idWorkflowTemplate || ""
    },
    {
      skip: !idWorkflowTemplate
    }
  );
  const [InsertWorkflowTemplate, { isLoading: isLoadingInsertWorkflowTemplate }] = useInsertWorkflowTemplateMutation();
  const [UpdateWorkflowTemplate, { isLoading: isLoadingUpdateWorkflowTemplate }] = useUpdateWorkflowTemplateMutation();
  const [formWorkflowTemplate] = Form.useForm();

  const onFinishSaveWorkFlowTemplate = async (values: WorkflowTemplateDTO) => {
    try {
      if (workflowType == "TEMPLATE") {
        values.freedom = false;
      } else {
        values.freedom = true;
      }
      const result = idWorkflowTemplate
        ? await UpdateWorkflowTemplate({ workflowTemplate: values }).unwrap()
        : await InsertWorkflowTemplate({ workflowTemplate: values }).unwrap();

      if (result.success && !idWorkflowTemplate) {
        setIsOpenModal(false);
        formWorkflowTemplate.resetFields();
      } else if (result.success && idWorkflowTemplate) {
        setIsOpenModal(false);
      }
    } catch (error: any) {
      await HandleError(error);
    }
  };

  useEffect(() => {
    if (WorkflowTemplate?.payload && idWorkflowTemplate) {
      formWorkflowTemplate.setFieldsValue(WorkflowTemplate.payload);
    } else {
      formWorkflowTemplate.resetFields();
    }
  }, [idWorkflowTemplate, formWorkflowTemplate, WorkflowTemplate?.payload]);

  return (
    <div className={"NewAndUpdateWorkFlow"}>
      <Row>
        <Col span={24}>
          <Spin
            spinning={isLoadingWorkflowTemplate || isLoadingInsertWorkflowTemplate || isLoadingUpdateWorkflowTemplate}
            size={"large"}
          >
            <Form
              form={formWorkflowTemplate}
              layout="horizontal"
              name="formWorkflowTemplate"
              onFinish={onFinishSaveWorkFlowTemplate}
            >
              <Row gutter={16}>
                <Col span={24}>
                  <Form.Item name={"id"} hidden />

                  <Form.Item
                    name="workflowName"
                    label="Tên quy trình"
                    rules={[
                      {
                        required: true,
                        message: "Vui lòng nhập tên quy trình!"
                      }
                    ]}
                  >
                    <Input placeholder="Nhập tên quy trình" />
                  </Form.Item>
                </Col>

                <Col span={24}>
                  <Form.Item
                    name="startButton"
                    label="Nút bắt đầu quy trình"
                    tooltip="Đây là nút khi người dùng bắt đầu quy trình sẽ hiển thị"
                    rules={[
                      {
                        required: true,
                        message: "Vui lòng nhập tên nút quy trình!"
                      }
                    ]}
                  >
                    <Input />
                  </Form.Item>
                </Col>
                <Col span={24}>
                  <Form.Item
                    name="finalButton"
                    label="Trạng thái hoàn thành"
                    tooltip="Đây là trạng thái khi người dùng hoàn thành quy trình sẽ hiển thị"
                    rules={[
                      {
                        required: true,
                        message: "Vui lòng nhập tên nút quy trình!"
                      }
                    ]}
                  >
                    <Input />
                  </Form.Item>
                </Col>
                <Col span={24}>
                  <Form.Item>
                    <Space style={{ float: "right" }}>
                      <Button onClick={() => setIsOpenModal(false)} icon={<CloseOutlined />}>
                        Hủy
                      </Button>
                      <Button
                        onClick={() => setIsOpenModal(false)}
                        type="primary"
                        htmlType="submit"
                        icon={<SaveOutlined />}
                        block
                        size={"middle"}
                      >
                        Lưu thay đổi
                      </Button>
                    </Space>
                  </Form.Item>
                </Col>
              </Row>
            </Form>
          </Spin>
        </Col>

        {workflowType === "TEMPLATE" && idWorkflowTemplate && (
          <Col span={24}>
            <TableWorkFlowStep idWorkflowTemplate={idWorkflowTemplate} />
          </Col>
        )}

        {/* <Col span={24} hidden={!idWorkflowTemplate}>
          <TableWorkFlowStep idWorkflowTemplate={idWorkflowTemplate} />
        </Col> */}
      </Row>
    </div>
  );
}

export const NewAndUpdateWorkFlow = WithErrorBoundaryCustom(_NewAndUpdateWorkFlow);
