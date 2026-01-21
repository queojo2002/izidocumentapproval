import WithErrorBoundaryCustom from "@units/errorBounDary/WithErrorBoundaryCustom";
import { Alert, Button, Col, Form, Row, Select, Space, Spin, TreeSelect } from "antd";
import { useGetListRoleQuery } from "~/API/services/Role.service";
import { useGetListUnitAvailableQuery } from "~/API/services/UnitApis.service";
import { useGetListUserAvailableQuery } from "~/API/services/UserApis.service";
import { HandleError } from "~/package/admin/components";

import { CheckCircleOutlined, RetweetOutlined } from "@ant-design/icons";
import { useEffect, useState } from "react";
import {
  useGetListRolePermissionByMenuIdQuery,
  useGetListUnitPermissionByMenuIdQuery,
  useGetListUserPermissionByMenuIdQuery,
  useInsertPermissionsMutation
} from "~/API/services/Menu.service";
import { UnitDTO } from "~/models/unitDto";
import { arrayToTree } from "../../unit";
import { renderTree } from "../../unit/components/renderTree";
interface IProps {
  setVisible: (value: boolean) => void;
  menuId?: string;
}

function _SecurityMenuConfig(props: IProps) {
  const { menuId, setVisible } = props;
  const [form] = Form.useForm();

  const [listUnitTree, setListUnitTree] = useState<UnitDTO[]>([]);

  const { data: ListUser, isLoading: LoadingListUser } = useGetListUserAvailableQuery({
    pageSize: 0,
    pageNumber: 0
  });

  const { data: ListUnit, isLoading: LoadingListUnit } = useGetListUnitAvailableQuery({
    pageSize: 0,
    pageNumber: 0
  });

  const { data: ListRole, isLoading: LoadingListRole } = useGetListRoleQuery({
    pageSize: 0,
    pageNumber: 0
  });

  const {
    data: ListUserPermission,
    isLoading: LoadingListUserPermission,
    refetch: refetchListUserPermission
  } = useGetListUserPermissionByMenuIdQuery(
    {
      menuId: menuId!
    },
    {
      skip: !menuId
    }
  );

  const {
    data: ListRolePermission,
    isLoading: LoadingListRolePermission,
    refetch: refetchListRolePermission
  } = useGetListRolePermissionByMenuIdQuery(
    {
      menuId: menuId!
    },
    {
      skip: !menuId
    }
  );

  const {
    data: ListUnitPermission,
    isLoading: LoadingListUnitPermission,
    refetch: refetchListUnitPermission
  } = useGetListUnitPermissionByMenuIdQuery(
    {
      menuId: menuId!
    },
    {
      skip: !menuId
    }
  );
  const [insertPermissions, { isLoading: LoadingInsertPermissions }] = useInsertPermissionsMutation();

  const onFinish = async (payload: any) => {
    try {
      let unitIds = payload.unitIds;
      let roleIds = payload.roleIds;
      let userIds = payload.userIds;

      // if (payload.unitIds ) {
      //   unitIds = payload.unitIds.map((x: any) => x.value);
      // }

      if (unitIds === undefined && roleIds === undefined && userIds === undefined) {
        unitIds = [];
        roleIds = [];
        userIds = [];
      }

      const payloadCustom = {
        MenuPermissions: {
          menuId: menuId,
          unitIds: unitIds,
          roleIds: roleIds,
          userIds: userIds
        }
      };

      await insertPermissions(payloadCustom).unwrap();
    } catch (error: any) {
      await HandleError(error);
    } finally {
      await refetchListUserPermission();
      await refetchListRolePermission();
      await refetchListUnitPermission();
      setVisible(false);
    }
  };

  useEffect(() => {
    let userIds: string[] = [];
    let roleIds: string[] = [];
    let unitIds: string[] = [];
    if (ListUserPermission?.payload) {
      userIds = ListUserPermission?.payload?.userIds || [];
      form.setFieldsValue({ userIds });
    }
    if (ListRolePermission?.payload) {
      roleIds = ListRolePermission?.payload?.roleIds || [];
      form.setFieldsValue({ roleIds });
    }

    if (ListUnitPermission?.payload) {
      unitIds = ListUnitPermission?.payload?.unitIds || [];
      form.setFieldsValue({ unitIds });
    } else {
      form.setFieldsValue({ unitIds: [] });
    }
  }, [menuId, ListUserPermission, ListRolePermission, ListUnitPermission, form]);

  useEffect(() => {
    if (ListUnit?.listPayload) {
      setListUnitTree(arrayToTree(ListUnit.listPayload));
    }
  }, [ListUnit]);

  const isLoading =
    LoadingListUser ||
    LoadingListUnit ||
    LoadingListRole ||
    LoadingListUserPermission ||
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
                  <div style={{ fontWeight: 600, marginBottom: 8 }}>* Quy tắc phân quyền menu:</div>
                  <div style={{ paddingLeft: 8, lineHeight: "1.8" }}>
                    <div>1. Nếu chọn người dùng → chỉ những người dùng đó được truy cập</div>
                    <div>
                      2. Nếu không chọn người dùng nhưng chọn vai trò & đơn vị → người dùng phải đúng cả vai trò và đơn
                      vị
                    </div>
                    <div>3. Nếu chỉ chọn vai trò → người dùng phải có vai trò đó</div>
                    <div>4. Nếu chỉ chọn đơn vị → người dùng phải thuộc đơn vị đó</div>
                    <div>5. Nếu không cấu hình gì → tất cả người dùng đều truy cập được</div>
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
            <Form.Item label="Đơn vị" name="unitIds" style={{ marginTop: -10 }}>
              <TreeSelect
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
          <Col span={24} style={{ marginTop: -10 }}>
            <Form.Item label="Vai trò" name="roleIds">
              <Select
                mode="multiple"
                placeholder="Chọn vai trò"
                style={{ height: 40 }}
                options={ListRole?.listPayload?.map((x) => ({ label: x.roleName, value: x.id })) || []}
              />
            </Form.Item>
          </Col>
          <Col span={24} style={{ marginTop: -10 }}>
            <Form.Item label="Người dùng" name="userIds">
              <Select
                mode="multiple"
                placeholder="Chọn người dùng"
                style={{ height: 40 }}
                options={ListUser?.listPayload?.map((x) => ({ label: x.fullName, value: x.id })) || []}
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

export const SecurityMenuConfig = WithErrorBoundaryCustom(_SecurityMenuConfig);
