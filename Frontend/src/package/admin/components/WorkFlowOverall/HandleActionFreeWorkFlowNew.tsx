import { CheckOutlined, CloseOutlined } from "@ant-design/icons";
import { Button, Divider, Form, Space, Spin, TreeSelect } from "antd";
import TextArea from "antd/es/input/TextArea";
import { FormInstance } from "antd/lib";
import { useEffect, useState } from "react";
import {
  useGetAllUsersQuery,
  useInsertDynamicDataMutation,
  useUpdateDynamicDataMutation
} from "~/API/services/AppField.service";
import { useGetListUnitQuery } from "~/API/services/UnitApis.service";
import { UnitDTO } from "~/models/unitDto";
import { UserDTO } from "~/models/userDto";
import WithErrorBoundaryCustom from "~/units/errorBounDary/WithErrorBoundaryCustom";
import { HandleError } from "..";
import { arrayToTree, renderTree } from "../../features/unit";
import CustomSelect from "../CustomSelect/CustomSelect";

interface HandleActionFreeWorkFlowNewProps {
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

function _HandleActionFreeWorkFlowNew(props: HandleActionFreeWorkFlowNewProps) {
  const {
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
  const departmentId = Form.useWatch("departmentId", form);
  const [listUnitTree, setListUnitTree] = useState<UnitDTO[]>([]);
  const { data: ListUnit, isLoading: LoadingListUnit } = useGetListUnitQuery({ pageSize: 0, pageNumber: 0 });

  const { data: ListUsers, isLoading: LoadingListUsers } = useGetAllUsersQuery();

  const [newDataInApp, { isLoading: LoadingNewDataInApp }] = useInsertDynamicDataMutation();
  const [updateDataInApp, { isLoading: LoadingUpdateDataInApp }] = useUpdateDynamicDataMutation();

  const onFinish = async (values: any) => {
    try {
      if (!itemId || itemId === "00000000-0000-0000-0000-000000000000") {
        const { departmentId, ...submitValues } = values;
        const result = await newDataInApp({
          data: {
            ...payload,
            ...submitValues
          }
        }).unwrap();
        if (result.success) {
          setVisibleDrawerMain(false);
          setVisible(false);
          formMain.resetFields();
          form.resetFields();
        }
      } else {
        const { departmentId, ...submitValues } = values;
        const result = await updateDataInApp({
          data: {
            ...payload,
            ...submitValues,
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
      if (appId && itemId) {
        refetchDataByIdTableNew();
      }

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

  return (
    <Spin spinning={LoadingListUsers || LoadingNewDataInApp || LoadingUpdateDataInApp}>
      <Form layout="horizontal" form={form} onFinish={onFinish} labelCol={{ span: 6 }} labelAlign="left">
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

        {/* {action === ACTION_WORKFLOW.DELEGATE && (
          <>
            <Form.Item name="userId" label="Người ủy quyền">
              <CustomSelect users={ListUsers?.listPayload ?? []} />
            </Form.Item>
          </>
        )} */}

        <Form.Item
          name="message"
          label="Ghi chú"
          rules={[
            {
              required: true,
              message: "Vui lòng nhập ghi chú"
            }
          ]}
        >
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
export const HandleActionFreeWorkFlowNew = WithErrorBoundaryCustom(_HandleActionFreeWorkFlowNew);
