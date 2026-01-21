import WithErrorBoundaryCustom from "@units/errorBounDary/WithErrorBoundaryCustom";
import { Alert, Button, Col, Form, message, Row, Select, Space, Spin, TreeSelect } from "antd";
import { useGetListRoleQuery } from "~/API/services/Role.service";
import { useGetListUnitQuery } from "~/API/services/UnitApis.service";
import { HandleError } from "~/package/admin/components";

import { CheckCircleOutlined, RetweetOutlined } from "@ant-design/icons";
import { useEffect, useState } from "react";
import {
  useGetListRolePermissionByAppIdQuery,
  useGetListUnitPermissionByAppIdQuery,
  useInsertPermissionsMutation
} from "~/API/services/App.service";
import { UnitDTO } from "~/models/unitDto";
import { arrayToTree } from "../../unit";
import { renderTree } from "../../unit/components/renderTree";
interface IProps {
  setVisible: (value: boolean) => void;
  appId?: string;
}

function _SecurityConfig(props: IProps) {
  const { appId, setVisible } = props;
  const [form] = Form.useForm();

  const [listUnitTree, setListUnitTree] = useState<UnitDTO[]>([]);

  const { data: ListUnit, isLoading: LoadingListUnit } = useGetListUnitQuery({
    pageSize: 0,
    pageNumber: 0
  });

  const { data: ListRole, isLoading: LoadingListRole } = useGetListRoleQuery({
    pageSize: 0,
    pageNumber: 0
  });

  const {
    data: ListRolePermission,
    isLoading: LoadingListRolePermission,
    refetch: refetchListRolePermission
  } = useGetListRolePermissionByAppIdQuery(
    {
      appId: appId!
    },
    {
      skip: !appId
    }
  );

  const {
    data: ListUnitPermission,
    isLoading: LoadingListUnitPermission,
    refetch: refetchListUnitPermission
  } = useGetListUnitPermissionByAppIdQuery(
    {
      appId: appId!
    },
    {
      skip: !appId
    }
  );
  const [insertPermissions, { isLoading: LoadingInsertPermissions }] = useInsertPermissionsMutation();

  const onFinish = async (payload: any) => {
    try {
      let unitIds = payload.unitIds;
      let roleIds = payload.roleIds;

      if (unitIds === undefined && roleIds === undefined) {
        unitIds = [];
        roleIds = [];
      }

      const payloadCustom = {
        AppPermissions: {
          appId: appId,
          unitIds: unitIds,
          roleIds: roleIds
        }
      };

      const result = await insertPermissions(payloadCustom).unwrap();

      if (result.success) {
        message.success("Cấu hình phân quyền thành công");
      } else {
        message.error("Cấu hình phân quyền thất bại");
      }
    } catch (error: any) {
      await HandleError(error);
    } finally {
      await refetchListRolePermission();
      await refetchListUnitPermission();
      setVisible(false);
    }
  };

  useEffect(() => {
    if (ListRolePermission?.payload) {
      const roleIds = ListRolePermission?.payload?.roleIds || [];
      form.setFieldsValue({ roleIds });
    }

    if (ListUnitPermission?.payload) {
      const unitIds = ListUnitPermission?.payload?.unitIds || [];
      form.setFieldsValue({ unitIds });
    }
  }, [appId, ListRolePermission, ListUnitPermission, form]);

  useEffect(() => {
    if (ListUnit?.listPayload) {
      setListUnitTree(arrayToTree(ListUnit.listPayload));
    }
  }, [ListUnit]);

  const isLoading =
    LoadingListUnit ||
    LoadingListRole ||
    LoadingListRolePermission ||
    LoadingListUnitPermission ||
    LoadingInsertPermissions;

  return (
    <Spin spinning={isLoading}>
      <Form form={form} layout="vertical" onFinish={onFinish}>
        <Row gutter={[16, 16]}>
          <Col span={24}>
            <Alert
              message={
                <>
                  <div style={{ fontWeight: 600, marginBottom: 8 }}>* Lưu ý khi cấu hình phân quyền:</div>
                  <div style={{ paddingLeft: 8, lineHeight: "1.8" }}>
                    <div>1. Khi chọn cả đơn vị và vai trò: Người dùng phải có đầy đủ cả 2 quyền được chọn</div>
                    <div>2. Khi chỉ chọn đơn vị hoặc vai trò: Người dùng chỉ cần có 1 trong 2 quyền được chọn</div>
                    <div>3. Khi không chọn đơn vị và vai trò: Người dùng nào cũng có quyền truy cập</div>
                  </div>
                </>
              }
              type="info"
              style={{
                marginBottom: 16,
                fontSize: 14,
                borderRadius: 6,
                boxShadow: "0 2px 4px rgba(0,0,0,0.05)"
              }}
            />
          </Col>
          <Col span={24}>
            <Form.Item label="Đơn vị" name="unitIds">
              <TreeSelect
                showCheckedStrategy={TreeSelect.SHOW_PARENT}
                treeCheckable={true}
                placeholder={"Chọn đơn vị"}
                loading={LoadingListUnit}
                showSearch
                treeNodeFilterProp={"title"}
                maxTagCount={"responsive"}
                treeLine={true}
                treeData={renderTree(listUnitTree)}
                style={{ height: 40 }}
                multiple
              />
            </Form.Item>
          </Col>
          <Col span={24}>
            <Form.Item label="Vai trò" name="roleIds">
              <Select
                mode="multiple"
                placeholder="Chọn vai trò"
                style={{ height: 40 }}
                options={ListRole?.listPayload?.map((x) => ({ label: x.roleName, value: x.id })) || []}
              />
            </Form.Item>
          </Col>

          <Col span={24}>
            <Form.Item>
              <Space
                style={{
                  width: "100%",
                  justifyContent: "flex-end"
                }}
              >
                <Button
                  disabled={isLoading}
                  type="default"
                  htmlType="reset"
                  icon={<RetweetOutlined />}
                  loading={isLoading}
                >
                  Xóa
                </Button>
                <Button
                  type="primary"
                  icon={<RetweetOutlined />}
                  onClick={() => {
                    refetchListRolePermission();
                    refetchListUnitPermission();
                  }}
                >
                  Làm mới
                </Button>

                <Button
                  disabled={isLoading}
                  loading={isLoading}
                  type="primary"
                  htmlType="submit"
                  icon={<CheckCircleOutlined />}
                  style={{
                    float: "right"
                  }}
                >
                  Lưu
                </Button>
              </Space>
            </Form.Item>
          </Col>
        </Row>
      </Form>
    </Spin>
  );
}

export const SecurityConfig = WithErrorBoundaryCustom(_SecurityConfig);
