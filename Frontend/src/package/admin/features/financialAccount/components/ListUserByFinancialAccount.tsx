import DragAndDropTable from "@admin/components/DragAndDropTable/DragAndDropTable";
import {
  AuditOutlined,
  CheckCircleOutlined,
  CloseCircleOutlined,
  CopyOutlined,
  EditOutlined,
  SettingOutlined
} from "@ant-design/icons";
import { useGetListUserByIdUnitQuery } from "@API/services/UserApis.service";
import { UserDTO } from "@models/userDto";
import WithErrorBoundaryCustom from "@units/errorBounDary/WithErrorBoundaryCustom";
import { Card, Col, Dropdown, Menu, message, Row, Space, Spin, TableProps, Tag, Typography } from "antd";
import { ColumnsType, FilterValue } from "antd/lib/table/interface";
import React, { useState } from "react";
import { ModalContent } from "~/package/admin/components";
import { DrawerContent } from "~/package/admin/components/DrawerContent/DrawerContent";
import { NewAndUpdateUser, RoleUser } from "../../userManage";

interface IProps {
  setVisible: (value: boolean) => void;
  id?: string;
}

function _ListUserByFinancialAccount(props: IProps) {
  const { id } = props;

  const [idUserSelected, setIdUserSelected] = useState<string>("");
  const [isOpenModalNewAndUpdateUser, setIsOpenModalNewAndUpdateUser] = useState<boolean>(false);
  const [isOpenModalAuthorization, setIsOpenModalAuthorization] = useState<boolean>(false);

  const { data: ListUserByIdUnit, isLoading: LoadingListUserByIdUnit } = useGetListUserByIdUnitQuery({
    idUnit: id!,
    pageSize: 0,
    pageNumber: 0
  });

  const [selectedRowKeys, setSelectedRowKeys] = useState<React.Key[]>([]);
  const [filteredInfo, setFilteredInfo] = useState<Record<string, FilterValue | null>>({});
  const handleChange: TableProps<UserDTO>["onChange"] = (pagination, filters) => {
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
      render: (text) => <div style={{ whiteSpace: "break-spaces", width: "100%" }}>{text}</div>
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
    },
    {
      title: "Hiệu chỉnh",
      dataIndex: "Action",
      key: "Action",
      fixed: "right",
      width: "8%",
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
      x: "max-content"
    },
    bordered: true,
    rowKey: (record) => record.id,
    columns: columns.map((item) => ({
      ellipsis: true,
      width: 200,
      ...item
    })),
    rowSelection: rowSelection,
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
      <Row gutter={[24, 0]}>
        <Col xs={24} sm={24} md={24} lg={24} xl={24} className="mb-24">
          <Space
            style={{
              marginBottom: 16
            }}
            wrap
          ></Space>

          <Card bordered={false} className="criclebox">
            <DragAndDropTable {...propsTable} />
          </Card>
        </Col>
      </Row>
    </Spin>
  );
}

export const ListUserByFinancialAccount = WithErrorBoundaryCustom(_ListUserByFinancialAccount);
