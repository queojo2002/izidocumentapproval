import { HandleError, ModalContent } from "@admin/components";
import DragAndDropTable from "@admin/components/DragAndDropTable/DragAndDropTable";
import { DeleteOutlined, EditOutlined, PlusCircleOutlined, SettingOutlined } from "@ant-design/icons";
import { useGetListUserAvailableQuery, useGetUserQuery } from "@API/services/UserApis.service";
import WithErrorBoundaryCustom from "@units/errorBounDary/WithErrorBoundaryCustom";
import {
  Button,
  Card,
  Col,
  Divider,
  Dropdown,
  Form,
  Menu,
  Popconfirm,
  Row,
  Space,
  Spin,
  Tooltip,
  Typography
} from "antd";
import { ColumnsType } from "antd/es/table";
import { FilterValue } from "antd/es/table/interface";
import { TableProps } from "antd/lib";
import dayjs from "dayjs";
import { useState } from "react";
import { useGetListAppQuery } from "~/API/services/App.service";
import { useDeleteDelegateMutation, useGetListDelegateByUserIdQuery } from "~/API/services/Delegate.Service";
import { DelegateDTO } from "~/models/DelegateDTO";
import { NewAndUpdateDelegate } from "~/package/admin/components/userSetting/features/NewAndUpdateDelegate";

function _Delegate() {
  const { data, isLoading } = useGetUserQuery({ fetch: false });
  const userId = data?.payload.data.id;

  const [isOpenModal, setIsOpenModal] = useState(false);
  const [editingDelegate, setEditingDelegate] = useState<DelegateDTO | undefined>(undefined);
  const [form] = Form.useForm();

  const [selectedRowKeys, setSelectedRowKeys] = useState<React.Key[]>([]);
  const [filteredInfo, setFilteredInfo] = useState<Record<string, FilterValue | null>>({});
  const handleChange: TableProps<DelegateDTO>["onChange"] = (pagination, filters) => {
    // pagination = pagination || {};
    setFilteredInfo(filters);
  };

  const onSelectChange = (newSelectedRowKeys: React.Key[]) => {
    setSelectedRowKeys(newSelectedRowKeys);
  };

  const rowSelection = {
    selectedRowKeys,
    onChange: onSelectChange
  };

  const {
    data: listDelegate,
    isLoading: loadingListDelegate,
    refetch
  } = useGetListDelegateByUserIdQuery({ userId: userId! }, { skip: !userId });
  const { data: ListUser } = useGetListUserAvailableQuery({
    pageSize: 0,
    pageNumber: 0
  });

  const { data: listApp } = useGetListAppQuery({ pageNumber: 0, pageSize: 0 });

  const [deleteDelegate, { isLoading: loadingDelete }] = useDeleteDelegateMutation();
  const users = Array.isArray(ListUser?.listPayload) ? ListUser?.listPayload : [];
  const userMap = Object.fromEntries(users?.map((u: any) => [u.id, u]) ?? []);
  const apps = Array.isArray(listApp?.listPayload) ? listApp?.listPayload : [];
  const appMap = Object.fromEntries(apps?.map((u: any) => [u.id, u]) ?? []);

  const menuAction = (record: DelegateDTO) => {
    return (
      <Menu>
        <Menu.Item
          key="1"
          icon={<EditOutlined />}
          onClick={() => {
            // setId(record.id);
            // setUserId(record.userId);
            setIsOpenModal(true);
            setEditingDelegate(record);
          }}
        >
          Chỉnh sửa
        </Menu.Item>
      </Menu>
    );
  };
  const columns: ColumnsType<DelegateDTO> = [
    {
      title: "Người dùng",
      dataIndex: "toUserId",
      key: "toUserId",
      render: (toUserId: string) => {
        const user = userMap[toUserId];

        const name = user?.fullName || "(Không có tên)";

        return (
          <Tooltip title={name}>
            <span>{name.length > 50 ? name.slice(0, 50) + "..." : name}</span>
          </Tooltip>
        );
      }
    },
    {
      title: "Ứng dụng",
      dataIndex: "appId",
      key: "appId",
      render: (appId: string) => {
        const app = appMap[appId];

        const name = app?.appName || "(Không có tên)";

        return (
          <Tooltip title={name}>
            <span>{name.length > 50 ? name.slice(0, 50) + "..." : name}</span>
          </Tooltip>
        );
      }
    },
    {
      title: "Từ ngày",
      dataIndex: "fromDate",
      key: "fromDate",
      render: (fromDate: string) => (fromDate ? dayjs(fromDate).format("DD/MM/YYYY") : "")
    },
    {
      title: "Đến ngày",
      dataIndex: "toDate",
      key: "toDate",
      width: 100,
      render: (toDate: string) => (toDate ? dayjs(toDate).format("DD/MM/YYYY") : "")
    },
    {
      title: "Hiệu chỉnh",
      dataIndex: "Action",
      key: "Action",
      align: "center",
      render: (_, record) => (
        <Dropdown overlay={menuAction(record)} trigger={["click"]} placement={"bottomCenter"}>
          <SettingOutlined style={{ fontSize: 20 }} />
        </Dropdown>
      )
    }
  ];

  const propsTable: TableProps<DelegateDTO> = {
    scroll: {
      x: "max-content"
    },
    bordered: true,
    rowKey: (record) => record.id,
    columns: columns.map((item) => ({
      ellipsis: true,
      width: 150,
      ...item
    })),
    rowSelection: rowSelection,
    onChange: handleChange,
    dataSource: listDelegate?.listPayload,
    loading: loadingListDelegate,
    pagination: {
      total: listDelegate?.totalElement,
      pageSize: 10,
      showSizeChanger: false,
      showTotal: (total, range) => `${range[0]}-${range[1]} of ${total} items`
    },
    size: "middle"
  };

  return (
    <div className="Delegate">
      <Spin spinning={isLoading || loadingListDelegate}>
        <Card bordered={false} className="criclebox h-full">
          <Typography.Title level={4}>Ủy quyền xử lý</Typography.Title>
          <Divider />

          <Form form={form} layout="vertical">
            <ModalContent visible={isOpenModal} setVisible={setIsOpenModal} title="Ủy quyền xử lý" width="600px">
              <NewAndUpdateDelegate
                setVisible={setIsOpenModal}
                delegate={editingDelegate}
                fromUserId={userId}
                onSuccess={refetch}
              />
            </ModalContent>

            <Row gutter={16}>
              <Col span={24}>
                <Space style={{ marginBottom: 16 }}>
                  <Button
                    type="primary"
                    icon={<PlusCircleOutlined />}
                    onClick={() => {
                      setEditingDelegate(undefined);
                      setIsOpenModal(true);
                      filteredInfo;
                    }}
                  >
                    Thêm ủy quyền
                  </Button>
                  <Popconfirm
                    title="Bạn có chắc chắn không ?"
                    okText="Có"
                    cancelText="Không"
                    disabled={!(selectedRowKeys.length > 0)}
                    onConfirm={async () => {
                      try {
                        const result = await deleteDelegate({ ids: selectedRowKeys as string[] }).unwrap();
                        if (result.success) {
                          refetch();
                          return setSelectedRowKeys([]);
                        }
                      } catch (e: any) {
                        await HandleError(e);
                      }
                    }}
                  >
                    <Button
                      danger
                      type="primary"
                      loading={loadingDelete}
                      disabled={!(selectedRowKeys.length > 0)}
                      icon={<DeleteOutlined />}
                    >
                      Xóa {selectedRowKeys.length} mục
                    </Button>
                  </Popconfirm>
                </Space>
              </Col>

              <Card bordered={false} style={{ width: "100%" }} className="criclebox">
                <DragAndDropTable {...propsTable} />
              </Card>
            </Row>
          </Form>
        </Card>
      </Spin>
    </div>
  );
}

export const Delegate = WithErrorBoundaryCustom(_Delegate);
