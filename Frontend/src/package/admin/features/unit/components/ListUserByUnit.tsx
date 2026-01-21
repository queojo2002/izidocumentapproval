import DragAndDropTable from "@admin/components/DragAndDropTable/DragAndDropTable";
import { CheckCircleOutlined, CloseCircleOutlined, CopyOutlined } from "@ant-design/icons";
import { useGetListUserByIdUnitQuery, useGetListUserQuery } from "@API/services/UserApis.service";
import { UserDTO } from "@models/userDto";
import WithErrorBoundaryCustom from "@units/errorBounDary/WithErrorBoundaryCustom";
import {
  Button,
  Card,
  Checkbox,
  Col,
  message,
  Modal,
  Row,
  Space,
  Spin,
  Table,
  TableProps,
  Tag,
  Typography
} from "antd";
import { ColumnsType, FilterValue } from "antd/lib/table/interface";
import { useEffect, useState } from "react";
import { useInsertUserByIdUnitMutation } from "~/API/services/UnitApis.service";
import { HandleError, ModalContent } from "~/package/admin/components";
import { DrawerContent } from "~/package/admin/components/DrawerContent/DrawerContent";
import { NewAndUpdateUser, RoleUser } from "../../userManage";

interface IProps {
  setVisible: (value: boolean) => void;
  id?: string;
}

function _ListUserByUnit(props: IProps) {
  const { id } = props;

  const [idUserSelected] = useState<string>("");
  const [isOpenModalNewAndUpdateUser, setIsOpenModalNewAndUpdateUser] = useState<boolean>(false);
  const [isOpenModalAuthorization, setIsOpenModalAuthorization] = useState<boolean>(false);
  const [isModalVisible, setIsModalVisible] = useState(false);
  const [selectedUsers, setSelectedUsers] = useState<string[]>([]);

  const {
    data: ListUserByIdUnit,
    isLoading: LoadingListUserByIdUnit,
    refetch: refetchListUserByIdUnit
  } = useGetListUserByIdUnitQuery({
    idUnit: id!,
    pageSize: 0,
    pageNumber: 0
  });
  const { data: ListUser, isLoading: LoadingListUser } = useGetListUserQuery({ pageSize: 0, pageNumber: 0 });

  // const [selectedRowKeys, setSelectedRowKeys] = useState<React.Key[]>([]);
  const [filteredInfo, setFilteredInfo] = useState<Record<string, FilterValue | null>>({});
  const handleChange: TableProps<UserDTO>["onChange"] = (pagination, filters) => {
    // pagination = pagination || {};
    setFilteredInfo(filters);
  };
  // const onSelectChange = (newSelectedRowKeys: React.Key[]) => {
  //   setSelectedRowKeys(newSelectedRowKeys);
  // };
  // const rowSelection = {
  //   selectedRowKeys,
  //   onChange: onSelectChange
  // };

  const [insertListUserByUnit, { isLoading: isLoadingInsertListUserByUnit }] = useInsertUserByIdUnitMutation();

  const columns: ColumnsType<UserDTO> = [
    {
      title: "Họ và tên",
      dataIndex: "fullName",
      key: "fullName",
      filters: ListUserByIdUnit?.listPayload?.map((item) => ({
        text: item.fullName,
        value: item.fullName
      })),
      filteredValue: filteredInfo?.fullName || null,
      filterSearch: true,
      width: 200,
      onFilter: (value: any, record) => record.fullName.startsWith(value),
      // render: (text) => <div style={{ whiteSpace: "break-spaces", width: "100%" }}>{text}</div>,
      render: (text: any, record: any) => {
        const idUnit = id;
        const userUnitList = record.userUnitList;

        const currentUnit = userUnitList?.find((unit: any) => unit.id === idUnit);
        const isHeadCount = currentUnit?.isHeadCount === true;

        return (
          <div
            style={{
              whiteSpace: "break-spaces",
              width: "100%",
              fontWeight: isHeadCount ? "bold" : "normal"
            }}
          >
            {text}
          </div>
        );
      }
    },
    {
      title: "Email",
      dataIndex: "email",
      key: "email",
      width: 300,
      filters: ListUserByIdUnit?.listPayload?.map((item) => ({
        text: item.email,
        value: item.email
      })),
      filteredValue: filteredInfo?.email || null,
      filterSearch: true,
      onFilter: (value: any, record) => record.email.startsWith(value),
      render: (text, record) => (
        <Space size={10}>
          <Typography.Link
            target={"_blank"}
            style={{ whiteSpace: "break-spaces", width: "100%" }}
            onClick={() => {
              navigator.clipboard.writeText(record.email);
              message.success("Đã copy email");
            }}
          >
            {text}
          </Typography.Link>
          <CopyOutlined
            onClick={() => {
              navigator.clipboard.writeText(record.email);
              message.success("Đã copy email");
            }}
          />
        </Space>
      )
    },

    {
      title: "Vai trò",
      dataIndex: "roleList",
      key: "roleList",
      render: (roleList: any) => {
        return (
          <div style={{ whiteSpace: "break-spaces", width: "100%" }}>
            {roleList && roleList.map((role: any) => role.roleName).join(", ")}
          </div>
        );
      }
    },
    {
      title: "Nhân sự chính thức",
      dataIndex: "userUnitList",
      key: "userUnitList",
      render: (userUnitList: any, record: any) => {
        const idUnit = id;

        const currentUnit = userUnitList?.find((unit: any) => unit.id === idUnit);

        return (
          <div style={{ textAlign: "center" }}>
            {currentUnit ? <Checkbox checked={currentUnit.isHeadCount} /> : null}
          </div>
        );
      }
    },
    {
      title: "Mã tài khoản",
      dataIndex: "userCode",
      key: "userCode",
      filters: ListUserByIdUnit?.listPayload?.map((item) => ({
        text: item.userCode,
        value: item.userCode
      })),
      filteredValue: filteredInfo?.userCode || null,
      filterSearch: true,
      onFilter: (value: any, record) => record.userCode.startsWith(value)
    },
    {
      title: "Số điện thoại",
      dataIndex: "phone",
      key: "phone",
      filters: ListUserByIdUnit?.listPayload?.map((item) => ({
        text: item.phone,
        value: item.phone
      })),
      filteredValue: filteredInfo?.phone || null,
      filterSearch: true,
      onFilter: (value: any, record) => record.phone.startsWith(value),
      render: (text) => (
        <div style={{ whiteSpace: "break-spaces", width: "100%" }}>
          <Typography.Link href={`tel:${text}`} target={"_blank"}>
            {text}
          </Typography.Link>
        </div>
      )
    },
    {
      title: "Trạng thái",
      dataIndex: "isLocked",
      key: "isLocked",
      render: (text) =>
        !text ? (
          <Tag color={"success"}>
            <CheckCircleOutlined /> Hoạt động
          </Tag>
        ) : (
          <Tag color={"error"}>
            <CloseCircleOutlined /> Không
          </Tag>
        )
    }
    // {
    //   title: "Hiệu chỉnh",
    //   dataIndex: "Action",
    //   key: "Action",
    //   fixed: "right",
    //   width: "8%",
    //   align: "center",
    //   render: (_, record) => (
    //     <Dropdown overlay={menuAction(record)} trigger={["click"]}>
    //       <SettingOutlined style={{ fontSize: 20 }} />
    //     </Dropdown>
    //   )
    // }
  ];
  const propsTable: TableProps<UserDTO> = {
    scroll: {
      x: "max-content"
    },
    bordered: true,
    rowKey: (record) => record.id,
    columns: columns.map((item) => ({
      ellipsis: true,
      width: 200,
      ...item
    })),
    // rowSelection: rowSelection,
    dataSource: ListUserByIdUnit?.listPayload,
    onChange: handleChange,
    loading: LoadingListUserByIdUnit,
    pagination: {
      total: ListUserByIdUnit?.totalElement,
      pageSize: 10,
      showSizeChanger: false,
      showTotal: (total, range) => `${range[0]}-${range[1]} of ${total} items`
    },
    size: "middle"
  };

  useEffect(() => {
    if (ListUserByIdUnit?.listPayload) {
      setSelectedUsers(ListUserByIdUnit.listPayload.map((u: any) => u.id));
    }
  }, [ListUserByIdUnit]);

  return (
    <Spin spinning={LoadingListUserByIdUnit} size={"large"}>
      <DrawerContent
        open={isOpenModalNewAndUpdateUser}
        onClose={() => setIsOpenModalNewAndUpdateUser(false)}
        title={"Chỉnh sửa tài khoản"}
        width={"1000px"}
      >
        <NewAndUpdateUser setVisible={setIsOpenModalNewAndUpdateUser} idUser={idUserSelected} />
      </DrawerContent>
      <ModalContent
        visible={isOpenModalAuthorization}
        setVisible={setIsOpenModalAuthorization}
        title={"Phân quyền tài khoản"}
        width={"700px"}
      >
        <RoleUser setVisible={setIsOpenModalAuthorization} id={idUserSelected} />
      </ModalContent>
      <Modal
        title="Chọn nhân sự thêm vào phòng ban"
        open={isModalVisible}
        onOk={async () => {
          try {
            const result = await insertListUserByUnit({ ids: selectedUsers as string[], idUnit: id! }).unwrap();
            if (result.success) {
              setIsModalVisible(false);
              refetchListUserByIdUnit();
            }
          } catch (e: any) {
            await HandleError(e);
          }
        }}
        onCancel={() => setIsModalVisible(false)}
        okText="Xác nhận"
        cancelText="Hủy"
        width={800}
      >
        <Table
          rowKey="id"
          loading={LoadingListUser}
          rowSelection={{
            type: "checkbox",
            selectedRowKeys: selectedUsers,
            onChange: (keys) => setSelectedUsers(keys as string[])
          }}
          dataSource={ListUser?.listPayload || []}
          columns={[
            { title: "Họ và tên", dataIndex: "fullName", key: "fullName" },
            { title: "Email", dataIndex: "email", key: "email" },
            { title: "Số điện thoại", dataIndex: "phone", key: "phone" }
          ]}
          pagination={false}
        />
      </Modal>
      <Row gutter={[24, 0]}>
        <Col xs={24} sm={24} md={24} lg={24} xl={24} className="mb-24">
          <Space
            style={{
              marginBottom: 16
            }}
            wrap
          ></Space>

          <Space
            style={{
              width: "100%",
              marginLeft: "23px"
            }}
          >
            <Button
              type="primary"
              htmlType="submit"
              loading={isLoadingInsertListUserByUnit}
              icon={<CheckCircleOutlined />}
              onClick={() => setIsModalVisible(true)}
              style={{
                float: "left"
              }}
            >
              Điều chỉnh nhân sự
            </Button>
            {/* <Popconfirm
              title="Bạn có chắc chắn không ?"
              okText="Có"
              cancelText="Không"
              disabled={!(selectedRowKeys.length > 0)}
              onConfirm={async () => {
                try {
                  const result = await deleteListUserByUnit({ ids: selectedRowKeys as string[], idUnit: id! }).unwrap();
                  if (result.success) return setSelectedRowKeys([]);
                } catch (e: any) {
                  await HandleError(e);
                }
              }}
            >
              <Button
                danger
                type="primary"
                loading={isLoadingDeleteListUserByUnit}
                icon={<RetweetOutlined />}
                disabled={!(selectedRowKeys.length > 0)}
              >
                Xóa {selectedRowKeys.length} mục
              </Button>
            </Popconfirm> */}
          </Space>

          <Card bordered={false} className="criclebox">
            <DragAndDropTable {...propsTable} />
          </Card>
        </Col>
      </Row>
    </Spin>
  );
}

export const ListUserByUnit = WithErrorBoundaryCustom(_ListUserByUnit);
