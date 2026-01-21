import { useGetListRoleQuery } from "@API/services/Role.service";
import { useGetListUnitQuery } from "@API/services/UnitApis.service";
import {
  useGetWorkflowStepByIdQuery,
  useInsertWorkflowStepMutation,
  useUpdateWorkflowStepMutation
} from "@API/services/WorkflowStepApis.service";
import { HandleError } from "@admin/components";
import { CheckCircleOutlined, CloseOutlined } from "@ant-design/icons";
import WithErrorBoundaryCustom from "@units/errorBounDary/WithErrorBoundaryCustom";
import {
  Button,
  Col,
  Divider,
  Form,
  Input,
  InputNumber,
  Radio,
  Row,
  Select,
  Space,
  Spin,
  Switch,
  Tag,
  TreeSelect
} from "antd";
import { useEffect, useState } from "react";
import { useGetListUserQuery } from "~/API/services/UserApis.service";
import { DEFAULT_ACTION_LABELS, WORKFLOW_STEP_STATUS } from "~/units/constants";
import { arrayToTree, renderTree } from "../../unit";

interface NewAndUpdateWorkFlowStepProps {
  setVisible: (value: boolean) => void;
  idWorkFlowStep?: string;
  idWorkFlowTemplate?: string;
}

function _NewAndUpdateWorkFlowStep(props: NewAndUpdateWorkFlowStepProps) {
  const { setVisible, idWorkFlowStep, idWorkFlowTemplate } = props;
  const [form] = Form.useForm();
  const [status, setStatus] = useState<number>(WORKFLOW_STEP_STATUS.ALL_USER);

  const { data: WorkflowStep, isLoading: LoadingWorkflowStep } = useGetWorkflowStepByIdQuery(
    { idWorkflowStep: idWorkFlowStep! },
    { skip: !idWorkFlowStep }
  );

  const { data: ListUser, isLoading: LoadingListUser } = useGetListUserQuery({ pageSize: 0, pageNumber: 0 });

  const [UpdateWorkflowStep, { isLoading: LoadingUpdateWorkflowStep }] = useUpdateWorkflowStepMutation();
  const [NewWorkflowStep, { isLoading: LoadingNewWorkflowStep }] = useInsertWorkflowStepMutation();

  const { data: ListUnit, isLoading: isLoadingListUnit } = useGetListUnitQuery({
    pageSize: 0,
    pageNumber: 0
  });

  const { data: ListRole, isLoading: isLoadingListRole } = useGetListRoleQuery({ pageSize: 0, pageNumber: 0 });

  const handleUpdateWorkflowStep = async (values: any) => {
    try {
      values.templateId ??= idWorkFlowTemplate || "";

      const res = idWorkFlowStep
        ? await UpdateWorkflowStep({ workflowStep: values }).unwrap()
        : await NewWorkflowStep({ workflowStep: values }).unwrap();
      if (res) {
        setVisible(false);
        form.resetFields();
        setStatus(WORKFLOW_STEP_STATUS.ALL_USER);
      }
    } catch (e: any) {
      await HandleError(e);
    }
  };

  const arrayToTreeSelect = arrayToTree(ListUnit?.listPayload ?? []);

  useEffect(() => {
    if (WorkflowStep?.payload && idWorkFlowStep) {
      form.setFieldsValue(WorkflowStep?.payload);

      setStatus(WorkflowStep?.payload?.status || WORKFLOW_STEP_STATUS.ALL_USER);

      const currentUnitId = WorkflowStep?.payload?.unitAssignId;

      if (currentUnitId) {
        const flattenTree = (nodes: any[]): any[] => {
          let ids: any[] = [];
          nodes.forEach((n) => {
            ids.push(n.value);
            if (n.children) ids = ids.concat(flattenTree(n.children));
          });
          return ids;
        };

        const allIds = flattenTree(renderTree(arrayToTreeSelect));

        if (!allIds.includes(currentUnitId)) {
          form.setFieldsValue({ unitAssignId: "" });
        }
      }
    } else {
      form.resetFields();

      setStatus(WORKFLOW_STEP_STATUS.ALL_USER);
    }
  }, [WorkflowStep?.payload, form, idWorkFlowStep, idWorkFlowTemplate]);

  useEffect(() => {
    if (!idWorkFlowStep) {
      form.setFieldsValue({
        approveButton: DEFAULT_ACTION_LABELS.approve,
        rejectButton: DEFAULT_ACTION_LABELS.reject,
        requestEditButton: DEFAULT_ACTION_LABELS.requestEdit,
        forwardButton: DEFAULT_ACTION_LABELS.forward
      });

      setStatus(WORKFLOW_STEP_STATUS.ALL_USER);
    }
  }, [idWorkFlowStep]);

  return (
    <Spin
      spinning={LoadingWorkflowStep || LoadingUpdateWorkflowStep || LoadingNewWorkflowStep || LoadingListUser}
      size={"large"}
    >
      <Row>
        <Col span={24}>
          <Form form={form} layout="vertical" onFinish={handleUpdateWorkflowStep}>
            <Form.Item name={"id"} hidden />
            <Form.Item name={"templateId"} hidden />
            <Form.Item
              name="stepName"
              label="Tên bước"
              rules={[
                {
                  required: true,
                  message: "Vui lòng nhập tên bước!"
                }
              ]}
            >
              <Input />
            </Form.Item>

            <Form.Item
              name="dueDays"
              label="Số ngày hạn (ngày)"
              rules={[
                {
                  required: true,
                  message: "Vui lòng nhập số ngày hạn!"
                }
              ]}
            >
              <InputNumber style={{ width: "100%" }} min={1} />
            </Form.Item>

            <Form.Item
              name="status"
              label="Loại bước"
              rules={[
                {
                  required: true,
                  message: "Vui lòng nhập loại bước!"
                }
              ]}
              initialValue={WORKFLOW_STEP_STATUS.ALL_USER}
            >
              <Radio.Group style={{ display: "flex", flexDirection: "column", gap: 8 }}>
                <Radio value={WORKFLOW_STEP_STATUS.ALL_USER} onChange={() => setStatus(WORKFLOW_STEP_STATUS.ALL_USER)}>
                  <Tag color={"purple-inverse"}>Người dùng tự chọn</Tag>
                </Radio>
                <Radio value={WORKFLOW_STEP_STATUS.UNIT} onChange={() => setStatus(WORKFLOW_STEP_STATUS.UNIT)}>
                  <Tag color={"green-inverse"}>Đơn vị/Phòng ban</Tag>
                </Radio>
                <Radio value={WORKFLOW_STEP_STATUS.ROLE} onChange={() => setStatus(WORKFLOW_STEP_STATUS.ROLE)}>
                  <Tag color={"red-inverse"}>Quyền xử lý</Tag>
                </Radio>
                <Radio value={WORKFLOW_STEP_STATUS.USER} onChange={() => setStatus(WORKFLOW_STEP_STATUS.USER)}>
                  <Tag color={"blue-inverse"}>Chỉ định người xử lý</Tag>
                </Radio>
                <Radio
                  value={WORKFLOW_STEP_STATUS.UNIT_AND_ROLE}
                  onChange={() => setStatus(WORKFLOW_STEP_STATUS.UNIT_AND_ROLE)}
                >
                  <Tag color={"pink-inverse"}>Đơn vị phòng ban và Quyền người dùng</Tag>
                </Radio>
              </Radio.Group>
            </Form.Item>
            <Form.Item
              name="digitalSignature"
              label="Áp dụng chữ ký số"
              valuePropName="checked"
              initialValue={false}
              tooltip="Nếu chọn có thì bước này có thể áp dụng chữ ký số"
            >
              <Switch checkedChildren="Có" unCheckedChildren="Không" />
            </Form.Item>

            <Form.Item label="Tên nút Duyệt" name="approveButton">
              <Input placeholder="Duyệt / Phê duyệt / Đồng ý..." />
            </Form.Item>

            <Form.Item label="Tên nút Từ chối" name="rejectButton">
              <Input placeholder="Từ chối / Không duyệt..." />
            </Form.Item>

            <Form.Item label="Tên nút Yêu cầu chỉnh sửa" name="requestEditButton">
              <Input placeholder="Yêu cầu chỉnh sửa..." />
            </Form.Item>

            <Form.Item label="Tên nút Chuyển tiếp" name="forwardButton">
              <Input placeholder="Chuyển tiếp / Ủy quyền..." />
            </Form.Item>

            {status === WORKFLOW_STEP_STATUS.UNIT && (
              <Form.Item
                name="unitAssignId"
                label="Phòng ban xử lý"
                rules={[
                  {
                    required: true,
                    message: "Vui lòng nhập phòng ban xử lý!"
                  }
                ]}
              >
                <TreeSelect
                  placeholder={"Chọn phòng ban xử lý"}
                  loading={isLoadingListUnit}
                  showSearch
                  treeNodeFilterProp={"title"}
                  maxTagCount={"responsive"}
                  treeLine={true}
                  style={{ height: 40 }}
                  treeData={renderTree(arrayToTreeSelect)}
                />
              </Form.Item>
            )}
            {status === WORKFLOW_STEP_STATUS.UNIT_AND_ROLE && (
              <>
                <Form.Item
                  name="unitAssignId"
                  label="Phòng ban xử lý"
                  rules={[
                    {
                      required: true,
                      message: "Vui lòng nhập phòng ban xử lý!"
                    }
                  ]}
                >
                  <TreeSelect
                    placeholder={"Chọn phòng ban xử lý"}
                    loading={isLoadingListUnit}
                    showSearch
                    treeNodeFilterProp={"title"}
                    maxTagCount={"responsive"}
                    treeLine={true}
                    style={{ height: 40 }}
                    treeData={renderTree(arrayToTreeSelect)}
                  />
                </Form.Item>
                <Form.Item
                  name="roleAssignId"
                  label="Quyền xử lý"
                  rules={[
                    {
                      required: true,
                      message: "Vui lòng nhập phòng ban xử lý!"
                    }
                  ]}
                >
                  <Select
                    style={{ width: "100%", height: 40 }}
                    placeholder={"Chọn quyên xử lý"}
                    allowClear
                    showSearch
                    loading={isLoadingListRole}
                    options={ListRole?.listPayload?.map((x) => ({ label: x.roleName, value: x.id }))}
                    optionFilterProp={"label"}
                  />
                </Form.Item>
              </>
            )}

            {status === WORKFLOW_STEP_STATUS.ROLE && (
              <Form.Item
                name="roleAssignId"
                label="Quyền xử lý"
                rules={[
                  {
                    required: true,
                    message: "Vui lòng nhập quyền xử lý!"
                  }
                ]}
              >
                <Select
                  style={{ width: "100%", height: 40 }}
                  allowClear
                  showSearch
                  loading={isLoadingListRole}
                  options={ListRole?.listPayload?.map((x) => ({ label: x.roleName, value: x.id }))}
                  optionFilterProp={"label"}
                />
              </Form.Item>
            )}

            {status === WORKFLOW_STEP_STATUS.USER && (
              <Form.Item
                name="userAssignId"
                label="Chỉ định người xử lý"
                rules={[
                  {
                    required: true,
                    message: "Vui lòng nhập chỉ định người xử lý!"
                  }
                ]}
              >
                <Select
                  style={{ width: "100%", height: 40 }}
                  placeholder={"Chọn người xử lý"}
                  loading={LoadingListUser}
                  showSearch
                  options={ListUser?.listPayload?.map((x) => ({ label: `${x.fullName} - ${x.email} `, value: x.id }))}
                  optionFilterProp={"label"}
                />
              </Form.Item>
            )}

            <Divider />

            <Form.Item>
              <Space
                style={{
                  width: "100%",
                  justifyContent: "flex-end"
                }}
              >
                <Button type="default" icon={<CloseOutlined />} onClick={() => setVisible(false)}>
                  Đóng
                </Button>
                <Button type="primary" htmlType="submit" block icon={<CheckCircleOutlined />}>
                  Lưu thay đổi
                </Button>
              </Space>
            </Form.Item>
          </Form>
        </Col>
      </Row>
    </Spin>
  );
}

export const NewAndUpdateWorkFlowStep = WithErrorBoundaryCustom(_NewAndUpdateWorkFlowStep);
