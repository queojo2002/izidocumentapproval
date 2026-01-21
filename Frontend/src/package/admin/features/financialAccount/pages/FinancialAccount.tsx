import { HandleError, ModalContent } from "@admin/components";
import { DeleteOutlined, EditOutlined, PlusCircleOutlined, SettingOutlined } from "@ant-design/icons";
import { FinancialAccountDTO } from "@models/FinancialAccountDTO";
import {
  Button,
  Card,
  Col,
  Divider,
  Dropdown,
  Menu,
  Popconfirm,
  Row,
  Space,
  Table,
  TableColumnsType,
  TableProps,
  Typography
} from "antd";
import { FilterValue } from "antd/lib/table/interface";
import React, { useState } from "react";
import {
  useDeleteFinancialAccountMutation,
  useGetListFinancialAccountQuery
} from "~/API/services/FinancialAccountApis.service";
import { useAuditColumns } from "~/hooks/useAuditColumns";
import { arrayToTree, NewAndUpdateFinancialAccount, renderTree } from "~/package/admin/features/financialAccount";
import WithErrorBoundaryCustom from "~/units/errorBounDary/WithErrorBoundaryCustom";

const _FinancialAccount = () => {
  const [isOpenModal, setIsOpenModal] = useState<boolean>(false);
  const [id, setId] = useState<string | undefined>(undefined);
  const [editingFinancialAccount, setEditingFinancialAccount] = useState<FinancialAccountDTO | undefined>(undefined);
  const [selectedRowKeys, setSelectedRowKeys] = useState<React.Key[]>([]);
  const [filteredInfo, setFilteredInfo] = useState<Record<string, FilterValue | null>>({});

  const { data: ListFinancialAccount, isLoading: LoadingListFinancialAccount } = useGetListFinancialAccountQuery({
    pageSize: 0,
    pageNumber: 0
  });

  const [deleteListFinancialAccount, { isLoading: isLoadingDeleteListFinancialAccount }] =
    useDeleteFinancialAccountMutation();

  const handleChange: TableProps<FinancialAccountDTO>["onChange"] = (pagination, filters) => {
    setFilteredInfo(filters);
  };
  const onSelectChange = (newSelectedRowKeys: React.Key[]) => {
    setSelectedRowKeys(newSelectedRowKeys);
  };
  const rowSelection = {
    selectedRowKeys,
    onChange: onSelectChange
  };

  const data = arrayToTree(ListFinancialAccount?.listPayload ?? []);

  const menuAction = (record: FinancialAccountDTO) => {
    return (
      <Menu>
        <Menu.Item
          key="1"
          icon={<EditOutlined />}
          onClick={() => {
            setId(record.id);
            setIsOpenModal(true);
            setEditingFinancialAccount(record);
          }}
        >
          Chỉnh sửa
        </Menu.Item>
      </Menu>
    );
  };

  const auditColumns = useAuditColumns(ListFinancialAccount?.listPayload || [], filteredInfo);

  const columns: TableColumnsType<FinancialAccountDTO> = [
    {
      title: "Số tài khoản",
      dataIndex: "accountNo",
      key: "accountNo",
      sorter: (a, b) => Number(a.accountNo) - Number(b.accountNo),
      sortDirections: ["ascend", "descend"]
    },
    {
      title: "Tên tài khoản",
      dataIndex: "accountName",
      key: "accountName",
      render: (text) => <div style={{ whiteSpace: "break-spaces", width: "100%" }}>{text}</div>
    },
    ...auditColumns,
    {
      title: "Hiệu chỉnh",
      dataIndex: "Action",
      key: "Action",
      fixed: "right",
      width: "8%",
      align: "center",
      render: (_, record) => (
        <Space size="middle">
          <Dropdown overlay={menuAction(record)} trigger={["click"]} placement={"bottomCenter"}>
            <SettingOutlined style={{ fontSize: 20 }} />
          </Dropdown>
        </Space>
      )
    }
  ];

  const propsTable: TableProps<FinancialAccountDTO> = {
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
    rowSelection: {
      ...rowSelection,
      checkStrictly: true
    },
    onChange: handleChange,
    loading: LoadingListFinancialAccount,
    dataSource: renderTree(data),
    size: "middle",
    pagination: {
      total: renderTree(data)?.length ?? 0,
      pageSize: 10,
      showSizeChanger: false,
      showTotal: (total, range) => `${range[0]}-${range[1]} of ${total} items`
    }
  };

  return (
    <div className={"financialAccount"}>
      <ModalContent
        visible={isOpenModal}
        setVisible={setIsOpenModal}
        title={id ? "Chỉnh sửa tài khoản kế toán" : "Thêm mới tài khoản kế toán"}
        width={"900px"}
      >
        <NewAndUpdateFinancialAccount
          setVisible={setIsOpenModal}
          id={id}
          getFinancialAccount={editingFinancialAccount}
        />
      </ModalContent>

      <Row gutter={[24, 0]}>
        <Col xs={24} sm={24} md={24} lg={24} xl={24} className="mb-24">
          <Typography.Title level={2}> Tài khoản kế toán </Typography.Title>
          <Divider />
          <Space
            style={{
              marginBottom: 16
            }}
            wrap
          >
            <Button
              onClick={() => {
                setId(undefined);
                setIsOpenModal(true);
                setEditingFinancialAccount(undefined);
              }}
              icon={<PlusCircleOutlined />}
              type="primary"
            >
              Thêm mới
            </Button>

            <Popconfirm
              title="Bạn có chắc chắn không ?"
              okText="Có"
              cancelText="Không"
              disabled={!(selectedRowKeys.length > 0)}
              onConfirm={async () => {
                try {
                  const result = await deleteListFinancialAccount({
                    idFinancialAccount: selectedRowKeys as string[]
                  }).unwrap();
                  if (result.success) return setSelectedRowKeys([]);
                } catch (e: any) {
                  await HandleError(e);
                }
              }}
            >
              <Button
                danger
                type="primary"
                loading={isLoadingDeleteListFinancialAccount}
                disabled={!(selectedRowKeys.length > 0)}
                icon={<DeleteOutlined />}
              >
                Xóa {selectedRowKeys.length} mục
              </Button>
            </Popconfirm>
          </Space>
          <Card bordered={false} className="criclebox">
            <Table {...propsTable} />
          </Card>
        </Col>
      </Row>
    </div>
  );
};

export const FinancialAccount = WithErrorBoundaryCustom(_FinancialAccount);
