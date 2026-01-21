import { HandleError, ModalContent } from "@admin/components";
import DragAndDropTable from "@admin/components/DragAndDropTable/DragAndDropTable";
import { DrawerContent } from "@admin/components/DrawerContent/DrawerContent";
import { NewAndUpdateUser, RoleUser } from "@admin/features/userManage";
import {
  AuditOutlined,
  CheckCircleOutlined,
  CloseCircleOutlined,
  CopyOutlined,
  DeleteOutlined,
  EditOutlined,
  InboxOutlined,
  SafetyCertificateOutlined,
  SettingOutlined,
  StopOutlined,
  UserAddOutlined
} from "@ant-design/icons";
import { useGetAllUsersQuery } from "@API/services/AppField.service";
import {
  useGetListUserQuery,
  useImportUserWithExcelMutation,
  useLockUserAccountByListMutation,
  useRemoveUserByListMutation,
  useRenewPasswordUserByListMutation
} from "@API/services/UserApis.service";
import {
  Button,
  Card,
  Col,
  Divider,
  Dropdown,
  Menu,
  message,
  Modal,
  Popconfirm,
  Row,
  Space,
  Spin,
  TableProps,
  Tag,
  Tooltip,
  Typography
} from "antd";
import Dragger from "antd/es/upload/Dragger";
import { ColumnsType, FilterValue } from "antd/lib/table/interface";
import dayjs from "dayjs";
import React, { useState } from "react";
import { UserDTO } from "~/models/userDto";
import WithErrorBoundaryCustom from "~/units/errorBounDary/WithErrorBoundaryCustom";

const _UserManage: React.FC = () => {
  const [isOpenModalAuthorization, setIsOpenModalAuthorization] = useState(false);
  const [isOpenModalNewAndUpdateUser, setIsOpenModalNewAndUpdateUser] = useState(false);
  const [idUserSelected, setIdUserSelected] = useState<string | undefined>(undefined);
  const [removeUserByList, { isLoading: isLoadingRemoveUser }] = useRemoveUserByListMutation();
  const [renewPasswordUserByList, { isLoading: isLoadingRenewPasswordUser }] = useRenewPasswordUserByListMutation();
  const [lockUserByList, { isLoading: isLoadingLockUser }] = useLockUserAccountByListMutation();
  const [file, setFile] = useState<File | null>(null);
  const [confirmLoading, setConfirmLoading] = useState(false);
  const [open, setOpen] = useState(false);
  const [openRenewPassword, setOpenPopupRenewPassword] = useState(false);

  const { data, isLoading } = useGetListUserQuery({
    pageSize: 0,
    pageNumber: 0
  });

  const { refetch: refetchListUsers } = useGetAllUsersQuery();

  const [importUserWithExcel] = useImportUserWithExcelMutation();

  const [selectedRowKeys, setSelectedRowKeys] = useState<React.Key[]>([]);

  const [filteredInfo, setFilteredInfo] = useState<Record<string, FilterValue | null>>({});
  const handleChange: TableProps<UserDTO>["onChange"] = (pagination, filters) => {
    setFilteredInfo(filters);
  };

  const onSelectChange = (newSelectedRowKeys: React.Key[]) => {
    setSelectedRowKeys(newSelectedRowKeys);
  };

  const rowSelection = {
    selectedRowKeys,
    onChange: onSelectChange
  };

  const menuAction = (record: UserDTO) => {
    return (
      <Menu>
        <Menu.Item
          key="1"
          icon={<EditOutlined />}
          onClick={() => {
            setIdUserSelected(record.id);
            setIsOpenModalNewAndUpdateUser(true);
          }}
        >
          Chỉnh sửa
        </Menu.Item>
        <Menu.Item
          key="2"
          icon={<AuditOutlined />}
          onClick={() => {
            setIdUserSelected(record.id);
            setIsOpenModalAuthorization(true);
          }}
        >
          Phân quyền tài khoản
        </Menu.Item>
      </Menu>
    );
  };

  const handleOk = async () => {
    setConfirmLoading(true);
    if (file !== null) {
      await handleImportWithExcel(file);
    }
    setOpen(false);
    setConfirmLoading(false);
  };

  const handleRenewPassword = async () => {
    setConfirmLoading(true);
    if (selectedRowKeys !== null) {
      try {
        await renewPasswordUserByList({ userIds: selectedRowKeys as string[], newPassword: "Admin@1234" }).unwrap();
      } catch (e: any) {
        await HandleError(e);
      }
    }
    setOpenPopupRenewPassword(false);
    setConfirmLoading(false);
  };

  const handleImportWithExcel = async (file: File) => {
    try {
      await importUserWithExcel({ file: file });
    } catch (e: any) {
      await HandleError(e);
    }
  };

  const columns: ColumnsType<UserDTO> = [
    {
      title: "Họ và tên",
      dataIndex: "fullName",
      key: "fullName",
      filters: data?.listPayload?.map((item) => ({
        text: item.fullName,
        value: item.fullName
      })),
      filteredValue: filteredInfo?.fullName || null,
      filterSearch: true,
      width: "10%",
      fixed: "left",
      onFilter: (value: any, record) => record.fullName.startsWith(value),
      render: (text) => (
        <Tooltip title={text}>
          <Typography.Text style={{ whiteSpace: "break-spaces", width: "100%" }}>
            {<UserAddOutlined />} <span>{text ? (text.length > 30 ? text.slice(0, 30) + "..." : text) : ""}</span>
          </Typography.Text>
        </Tooltip>
      )
    },
    {
      title: "Email",
      dataIndex: "email",
      key: "email",
      width: "11%",
      fixed: "left",
      filters: data?.listPayload?.map((item) => ({
        text: item.email,
        value: item.email
      })),
      filteredValue: filteredInfo?.email || null,
      filterSearch: true,
      onFilter: (value: any, record) => record.email.startsWith(value),
      render: (text, record) => (
        <Tooltip title={text}>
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
        </Tooltip>
      )
    },
    {
      title: "Phòng ban",
      dataIndex: "userUnitList",
      key: "userUnitList",
      width: "10%",
      render: (userUnitList: any) => {
        const sortedList = [...userUnitList].sort((a, b) => (b.isHeadCount ? 1 : 0) - (a.isHeadCount ? 1 : 0));

        return (
          <Tooltip title={sortedList.map((unit: any) => unit.unitName).join(", ")}>
            {sortedList.map((unit: any, index: number) => (
              <span key={index} style={{ fontWeight: "normal" }}>
                {unit.unitName}
                {index < sortedList.length - 1 ? ", " : ""}
              </span>
            ))}
          </Tooltip>
        );
      }
    },
    {
      title: "Chức vụ",
      dataIndex: "userTypeList",
      key: "userTypeList",
      width: "10%",
      render: (userTypeList: any) => {
        return (
          <Tooltip title={userTypeList && userTypeList.map((type: any) => type.typeName).join(", ")}>
            {userTypeList && userTypeList.map((type: any) => type.typeName).join(", ")}
          </Tooltip>
        );
      }
    },
    {
      title: "Vai trò",
      dataIndex: "roleList",
      key: "roleList",
      width: "10%",
      render: (roleList: any) => {
        return (
          <Tooltip title={roleList && roleList.map((role: any) => role.roleName).join(", ")}>
            {roleList && roleList.map((role: any) => role.roleName).join(", ").length > 30
              ? roleList &&
                roleList
                  .map((role: any) => role.roleName)
                  .join(", ")
                  .slice(0, 30) + "..."
              : roleList && roleList.map((role: any) => role.roleName).join(", ")}
          </Tooltip>
        );
      }
    },
    {
      title: "Ngày tháng năm sinh",
      dataIndex: "birthDay",
      key: "birthDay",
      width: "8%",
      align: "center",
      render: (text) => {
        return (
          <Tooltip title={text ? dayjs(text).format("DD/MM/YYYY") : "N/A"}>
            {text ? dayjs(text).format("DD/MM/YYYY") : "N/A"}
          </Tooltip>
        );
      }
    },
    {
      title: "Mã tài khoản",
      dataIndex: "userCode",
      key: "userCode",
      filters: data?.listPayload?.map((item) => ({
        text: item.userCode,
        value: item.userCode
      })),
      filteredValue: filteredInfo?.userCode || null,
      filterSearch: true,
      width: "8%",
      onFilter: (value: any, record) => record.userCode === value,
      render: (text) => {
        return <Tooltip title={text}>{text ? (text.length > 30 ? text.slice(0, 30) + "..." : text) : ""}</Tooltip>;
      }
    },
    {
      title: "Số điện thoại",
      dataIndex: "phone",
      key: "phone",
      filters: [...new Set(data?.listPayload?.map((item) => item.phone))].map((phone) => ({
        text: phone,
        value: phone
      })),
      filteredValue: filteredInfo?.phone || null,
      filterSearch: true,
      width: "6%",
      onFilter: (value: any, record) => (record.phone ? record.phone.startsWith(value) : false)
    },
    {
      title: "Trạng thái",
      dataIndex: "isLocked",
      key: "isLocked",
      width: "6%",
      align: "center",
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
    },
    {
      title: "Hiệu chỉnh",
      dataIndex: "Action",
      key: "Action",
      fixed: "right",
      width: "5%",
      align: "center",
      render: (_, record) => (
        <Dropdown overlay={menuAction(record)} trigger={["click"]}>
          <SettingOutlined style={{ fontSize: 20 }} />
        </Dropdown>
      )
    }
  ];
  const propsTable: TableProps<UserDTO> = {
    scroll: {
      x: 2000,
      y: 500
    },
    virtual: true,
    bordered: true,
    rowKey: (record) => record.id,
    columns: columns.map((item) => ({
      ellipsis: true,
      width: 150,
      ...item
    })),
    rowSelection: {
      ...rowSelection,
      columnWidth: 50,
      checkStrictly: true
    },
    loading: isLoading,
    dataSource: data?.listPayload,
    onChange: handleChange,
    pagination: {
      total: data?.totalElement,
      pageSize: 10,
      showSizeChanger: false,
      showTotal: (total, range) => `${range[0]}-${range[1]} of ${total} items`
    },
    size: "middle"
  };

  return (
    <Spin spinning={isLoading}>
      <DrawerContent
        onClose={() => setIsOpenModalNewAndUpdateUser(false)}
        open={isOpenModalNewAndUpdateUser}
        title={!idUserSelected ? "Thêm tài khoản mới" : "Chỉnh sửa tài khoản"}
        width={"65%"}
      >
        <NewAndUpdateUser setVisible={setIsOpenModalNewAndUpdateUser} idUser={idUserSelected} />
      </DrawerContent>
      <Modal
        title="Tải lên tệp tin lên hệ thống"
        open={open}
        onOk={handleOk}
        confirmLoading={confirmLoading}
        onCancel={() => {
          setOpen(false);
        }}
        okText="Xác nhận thêm"
        cancelText={"Hủy thêm"}
      >
        <Dragger
          multiple={false}
          maxCount={1}
          beforeUpload={(file) => {
            setFile(file);
            return false;
          }}
        >
          {" "}
          <p className="ant-upload-drag-icon">
            <InboxOutlined />
          </p>
          <p className="ant-upload-text">Nhấn hoặc kéo thả tệp vào đây để tải tệp tin vào đây</p>
          <p className="ant-upload-hint">
            Chỉ cho phép tải lên một tệp duy nhất. Vui lòng tải đúng tệp biểu mẫu Excel và không được tải lên các tệp
            tin bị cấm.
          </p>
        </Dragger>
      </Modal>
      <Modal
        title="Đặt lại mật khẩu mặc định"
        open={openRenewPassword}
        onOk={handleRenewPassword}
        confirmLoading={confirmLoading}
        onCancel={() => {
          setOpenPopupRenewPassword(false);
        }}
        okText="Xác nhận"
        cancelText={"Hủy"}
      >
        <br></br>
        <p>Bấm xác nhận để thực hiện thay đổi mật khẩu các tài khoản đã cho.</p>
        <p style={{ color: "red" }}>Chú ý: Mật khẩu mặc định sẽ được đặt lại là: Admin@1234</p>
      </Modal>
      <ModalContent
        visible={isOpenModalAuthorization}
        setVisible={setIsOpenModalAuthorization}
        title={"Phần quyền tài khoản"}
        width={"600px"}
      >
        <RoleUser setVisible={setIsOpenModalAuthorization} id={idUserSelected} />
      </ModalContent>
      <Row gutter={[24, 0]}>
        <Col xs={24} sm={24} md={24} lg={24} xl={24} className="mb-24">
          <Typography.Title level={2}> Danh sách tài khoản </Typography.Title>
          <Divider />

          <Space
            style={{
              marginBottom: 16
            }}
            wrap
          >
            <Button
              onClick={() => {
                setIsOpenModalNewAndUpdateUser(true);
                setIdUserSelected(undefined);
              }}
              icon={<UserAddOutlined />}
              type="primary"
            >
              Thêm tài khoản mới
            </Button>

            <Popconfirm
              title="Bạn có chắc chắn không ?"
              okText="Có"
              disabled={!(selectedRowKeys.length > 0)}
              cancelText="Không"
              onConfirm={async () => {
                try {
                  await lockUserByList({ listId: selectedRowKeys as string[], isLock: false });
                  refetchListUsers();
                } catch (e: any) {
                  await HandleError(e);
                }
              }}
            >
              <Button
                type="default"
                disabled={!(selectedRowKeys.length > 0)}
                loading={isLoadingLockUser}
                icon={<SafetyCertificateOutlined />}
              >
                Kích hoạt {selectedRowKeys.length} mục
              </Button>
            </Popconfirm>
            <Popconfirm
              title="Bạn có chắc chắn không ?"
              okText="Có"
              disabled={!(selectedRowKeys.length > 0)}
              cancelText="Không"
              onConfirm={async () => {
                try {
                  await lockUserByList({ listId: selectedRowKeys as string[], isLock: true });
                  refetchListUsers();
                } catch (e: any) {
                  await HandleError(e);
                }
              }}
            >
              <Button
                danger
                type="default"
                disabled={!(selectedRowKeys.length > 0)}
                loading={isLoadingLockUser}
                icon={<StopOutlined />}
              >
                Khóa {selectedRowKeys.length} mục
              </Button>
            </Popconfirm>
            <Popconfirm
              title="Bạn có chắc chắn không ?"
              okText="Có"
              cancelText="Không"
              disabled={!(selectedRowKeys.length > 0)}
              onConfirm={async () => {
                try {
                  const result = await removeUserByList({ listId: selectedRowKeys as string[] }).unwrap();
                  if (result.success) return setSelectedRowKeys([]);
                } catch (e: any) {
                  await HandleError(e);
                }
              }}
            >
              <Button
                danger
                type="primary"
                loading={isLoadingRemoveUser}
                disabled={!(selectedRowKeys.length > 0)}
                icon={<DeleteOutlined />}
              >
                Xóa {selectedRowKeys.length} mục
              </Button>
            </Popconfirm>
            <Button
              danger
              type="primary"
              loading={isLoadingRenewPasswordUser}
              disabled={!(selectedRowKeys.length > 0)}
              icon={<DeleteOutlined />}
              onClick={async () => {
                setOpenPopupRenewPassword(true);
              }}
            >
              Thay đổi mật khẩu {selectedRowKeys.length} mục
            </Button>
          </Space>

          <Card bordered={false} className="criclebox">
            <DragAndDropTable {...propsTable} />
          </Card>
        </Col>
      </Row>
    </Spin>
  );
};
export const UserManage = WithErrorBoundaryCustom(_UserManage);
