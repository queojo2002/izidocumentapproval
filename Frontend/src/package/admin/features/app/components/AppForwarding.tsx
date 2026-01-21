import { CheckOutlined, CloseOutlined, DeleteOutlined, ReloadOutlined } from "@ant-design/icons";
import {
  useDeleteAppForwardingMutation,
  useGetListAppForwardingByAppIdQuery,
  useGetListAppForwardingLogQuery,
  useInsertAppForwardingMutation
} from "@API/services/App.service";
import { useGetListUnitQuery } from "@API/services/UnitApis.service";
import { useGetListUserQuery } from "@API/services/UserApis.service";
import {
  Button,
  Card,
  Col,
  Divider,
  Form,
  Popconfirm,
  Row,
  Select,
  Space,
  Table,
  TableColumnType,
  Tabs,
  TreeSelect
} from "antd";
import dayjs from "dayjs";
import { useEffect, useState } from "react";
import { AppForwardingDTO } from "~/models/appForwardingDTO";
import { UnitDTO } from "~/models/unitDto";
import { UserDTO } from "~/models/userDto";
import { HandleError } from "~/package/admin/components";
import { arrayToTree } from "../../unit";
import { renderTree } from "../../unit/components/renderTree";

interface IProps {
  setVisible: (v: boolean) => void;
  appId?: string;
  itemId?: string;
  reload: () => void;
}

export function AppForwarding(props: IProps) {
  const { appId, itemId, setVisible, reload } = props;
  const [form] = Form.useForm();
  const [listUnitTree, setListUnitTree] = useState<UnitDTO[]>([]);
  const [filteredUsers, setFilteredUsers] = useState<UserDTO[]>([]);
  const [departmentId, setDepartmentId] = useState<string | undefined>(undefined);
  const [subTabKey, setSubTabKey] = useState<string>("list");
  const [selectedRowKeys, setSelectedRowKeys] = useState<React.Key[]>([]);

  const { data: ListUser } = useGetListUserQuery({ pageSize: 0, pageNumber: 0 });
  const { data: ListUnit, isLoading: LoadingListUnit } = useGetListUnitQuery({ pageSize: 0, pageNumber: 0 });
  const {
    data: ListForwarding,
    isLoading: LoadingListForwarding,
    refetch: refetchListAppForwardingByAppId
  } = useGetListAppForwardingByAppIdQuery(
    { pageNumber: 0, pageSize: 0, appId: appId!, idTableNew: itemId! },
    { skip: !appId || !itemId }
  );
  const { data: ListForwardingLog, refetch: refetchListAppForwardingLog } = useGetListAppForwardingLogQuery(
    { itemId: itemId! },
    { skip: !itemId }
  );

  const [insertAppForwarding, { isLoading: LoadingInsertAppForwarding }] = useInsertAppForwardingMutation();
  const [deleteAppForwarding, { isLoading: LoadingDelete }] = useDeleteAppForwardingMutation();

  const handleAppForwarding = async (values: any) => {
    values.appId = appId ?? "";
    values.idTableNew = itemId ?? "";

    try {
      const res = await insertAppForwarding({
        ...values,
        fromUserId: "00000000-0000-0000-0000-000000000000",
        type: 1
      }).unwrap();

      if (res.success) {
        form.resetFields();
        await refetchListAppForwardingByAppId();
        await refetchListAppForwardingLog();
      }
    } catch (error: any) {
      await HandleError(error);
    }
  };

  useEffect(() => {
    if (ListUnit?.listPayload) {
      setListUnitTree(arrayToTree(ListUnit.listPayload));
    }
  }, [ListUnit]);

  useEffect(() => {
    if (departmentId) {
      const users = ListUser?.listPayload?.filter((u: UserDTO) => u.unitId === departmentId);
      setFilteredUsers(users || []);
      form.setFieldsValue({ toUserId: [] });
    } else {
      setFilteredUsers([]);
      form.setFieldsValue({ toUserId: [] });
    }
  }, [departmentId, ListUser, form]);

  const columns: TableColumnType<AppForwardingDTO>[] = [
    {
      title: "Người thêm",
      dataIndex: "fromUserId",
      key: "fromUserId",
      render: (text) => {
        const user = ListUser?.listPayload?.find((u) => u.id === text);
        return user ? user.fullName : "Không xác định";
      }
    },
    {
      title: "Người được thêm theo dõi",
      dataIndex: "toUserId",
      key: "toUserId",
      render: (text) => {
        const user = ListUser?.listPayload?.find((u) => u.id === text);
        return user
          ? user.fullName + " _ " + dayjs(user.birthDay).format("DD-MM-YYYY") + " _ " + user.userCode
          : "Không xác định";
      }
    },
    {
      title: "Ngày thêm",
      dataIndex: "created",
      key: "created",
      render: (text) => dayjs(text).format("DD-MM-YYYY")
    }
  ];

  return (
    <>
      {/* --- FORM THÊM MỚI --- */}
      <Form form={form} layout="vertical" onFinish={handleAppForwarding}>
        <Form.Item
          name="departmentId"
          label="Phòng ban trực thuộc của người theo dõi"
          rules={[{ required: true, message: "Vui lòng chọn phòng ban trực thuộc của người theo dõi!" }]}
        >
          <TreeSelect
            placeholder="Chọn phòng ban trực thuộc của người theo dõi"
            loading={LoadingListUnit}
            showSearch
            treeNodeFilterProp="title"
            treeLine
            treeData={renderTree(listUnitTree)}
            allowClear
            onChange={(value) => setDepartmentId(value)}
          />
        </Form.Item>

        <Form.Item
          name="toUserId"
          label="Người theo dõi"
          rules={[{ required: true, message: "Vui lòng chọn người theo dõi!" }]}
        >
          <Select mode="multiple" placeholder="Chọn người theo dõi" allowClear showSearch optionFilterProp="children">
            {filteredUsers.map((p: UserDTO) => (
              <Select.Option key={p.id} value={p.id}>
                {p.fullName + " _ " + dayjs(p.birthDay).format("DD-MM-YYYY") + " _ " + p.userCode}
              </Select.Option>
            ))}
          </Select>
        </Form.Item>

        <Form.Item style={{ textAlign: "right" }}>
          <Space>
            <Button onClick={() => setVisible(false)} icon={<CloseOutlined />}>
              Hủy
            </Button>
            <Button type="primary" htmlType="submit" loading={LoadingInsertAppForwarding} icon={<CheckOutlined />}>
              Xác nhận
            </Button>
          </Space>
        </Form.Item>
      </Form>

      {/* --- TABS DƯỚI FORM --- */}
      <Divider />
      <Tabs activeKey={subTabKey} onChange={setSubTabKey} type="card">
        <Tabs.TabPane key="list" tab="Danh sách người xử lý">
          <Space style={{ marginBottom: 12, textAlign: "left" }}>
            <Popconfirm
              title="Bạn có chắc chắn muốn xóa những người xử lý đã chọn?"
              onConfirm={async () => {
                try {
                  await deleteAppForwarding({ ids: selectedRowKeys as string[] }).unwrap();
                  setSelectedRowKeys([]);
                  await refetchListAppForwardingByAppId();
                  reload();
                } catch (error: any) {
                  await HandleError(error);
                }
              }}
              okText="Xóa"
              cancelText="Hủy"
              disabled={selectedRowKeys.length === 0}
            >
              <Button danger icon={<DeleteOutlined />} disabled={selectedRowKeys.length === 0} loading={LoadingDelete}>
                Xóa ({selectedRowKeys.length})
              </Button>
            </Popconfirm>
            <Button
              type="default"
              icon={<ReloadOutlined />}
              onClick={() => {
                refetchListAppForwardingByAppId();
                refetchListAppForwardingLog();
              }}
            >
              Làm mới
            </Button>
          </Space>

          <Table
            rowSelection={{
              selectedRowKeys,
              onChange: (keys) => setSelectedRowKeys(keys)
            }}
            bordered
            dataSource={ListForwarding?.listPayload || []}
            columns={columns}
            loading={LoadingListForwarding}
            rowKey="id"
            scroll={{ x: "max-content" }}
            pagination={{
              total: ListForwarding?.totalElement,
              pageSize: 10,
              showSizeChanger: false,
              showTotal: (total, range) => `${range[0]}-${range[1]} of ${total} items`
            }}
          />
        </Tabs.TabPane>

        <Tabs.TabPane key="log" tab="Nhật ký hoạt động">
          <Row gutter={[16, 16]}>
            <Col span={24}>
              <Card>
                {ListForwardingLog?.listPayload && ListForwardingLog?.listPayload?.length > 0 ? (
                  <div
                    style={{
                      border: "1px solid #d9d9d9",
                      borderRadius: "4px",
                      padding: "8px",
                      backgroundColor: "#fafafa",
                      height: "400px",
                      overflowY: "auto",
                      display: "flex",
                      flexDirection: "column"
                    }}
                  >
                    {ListForwardingLog?.listPayload?.map((log, index) => (
                      <div
                        key={index}
                        style={{
                          padding: "4px 8px",
                          borderBottom:
                            index < (ListForwardingLog?.listPayload?.length ?? 0) - 1 ? "1px solid #f0f0f0" : "none",
                          fontFamily: "monospace"
                        }}
                      >
                        {log.action}
                      </div>
                    ))}
                  </div>
                ) : (
                  <div style={{ textAlign: "center", padding: "20px" }}>Chưa có nhật ký hoạt động</div>
                )}
              </Card>
            </Col>
          </Row>
        </Tabs.TabPane>
      </Tabs>
    </>
  );
}
