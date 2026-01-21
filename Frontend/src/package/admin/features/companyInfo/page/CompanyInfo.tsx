import { HandleError, ModalContent } from "@admin/components";
import DragAndDropTable from "@admin/components/DragAndDropTable/DragAndDropTable";
import { NewAndUpdateCompanyInfo } from "@admin/features/companyInfo";
import { DeleteOutlined, EditOutlined, PlusCircleOutlined, SettingOutlined } from "@ant-design/icons";
import { useDeleteCompanyInfoMutation, useGetListCompanyInfoQuery } from "@API/services/CompanyInfoApis.service";
import { CompanyInfoDTO } from "@models/CompanyInfoDTO";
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
  TableProps,
  Tooltip,
  Typography
} from "antd";
import { ColumnsType, FilterValue } from "antd/lib/table/interface";
import React, { useState } from "react";
import { useAuditColumns } from "~/hooks/useAuditColumns";
import WithErrorBoundaryCustom from "~/units/errorBounDary/WithErrorBoundaryCustom";

const _CompanyInfo = () => {
  const [isOpenModal, setIsOpenModal] = useState<boolean>(false);
  const [id, setId] = useState<string | undefined>(undefined);
  const [editingCompanyInfo, setEditingCompanyInfo] = useState<CompanyInfoDTO | undefined>(undefined);
  const [filteredInfo, setFilteredInfo] = useState<Record<string, FilterValue | null>>({});
  const [selectedRowKeys, setSelectedRowKeys] = useState<React.Key[]>([]);

  const { data: ListCompanyInfo, isLoading: LoadingListCompanyInfo } = useGetListCompanyInfoQuery({
    pageSize: 0,
    pageNumber: 0
  });
  const [deleteListCompanyInfo, { isLoading: isLoadingDeleteListCompanyInfo }] = useDeleteCompanyInfoMutation();

  const handleChange: TableProps<CompanyInfoDTO>["onChange"] = (pagination, filters) => {
    setFilteredInfo(filters);
  };

  const onSelectChange = (newSelectedRowKeys: React.Key[]) => {
    setSelectedRowKeys(newSelectedRowKeys);
  };
  const rowSelection = {
    selectedRowKeys,
    onChange: onSelectChange
  };

  const menuAction = (record: CompanyInfoDTO) => {
    return (
      <Menu>
        <Menu.Item
          key="1"
          icon={<EditOutlined />}
          onClick={() => {
            setId(record.id);
            setIsOpenModal(true);
            setEditingCompanyInfo(record);
          }}
        >
          Chỉnh sửa
        </Menu.Item>
      </Menu>
    );
  };

  const auditColumns = useAuditColumns(ListCompanyInfo?.listPayload || [], filteredInfo);

  const columns: ColumnsType<CompanyInfoDTO> = [
    {
      title: "Tên công ty",
      dataIndex: "companyName",
      key: "companyName",
      render: (text) => (
        <Tooltip title={text}>
          <span>{text ? (text.length > 50 ? text.slice(0, 50) + "..." : text) : ""}</span>
        </Tooltip>
      )
    },
    {
      title: "Mã số thuế",
      dataIndex: "taxNo",
      key: "taxNo"
    },
    {
      title: "Địa chỉ",
      dataIndex: "address",
      key: "address"
    },
    {
      title: "Số điện thoại",
      dataIndex: "phoneNumber",
      key: "phoneNumber"
    },
    {
      title: "Giám đốc",
      dataIndex: "ceoName",
      key: "ceoName"
    },
    ...auditColumns,
    {
      title: "Hiệu chỉnh",
      dataIndex: "Action",
      key: "Action",
      fixed: "right",
      render: (_, record) => (
        <Dropdown overlay={menuAction(record)} trigger={["click"]} placement={"bottomCenter"}>
          <SettingOutlined style={{ fontSize: 20 }} />
        </Dropdown>
      ),
      width: "8%"
    }
  ];

  const propsTable: TableProps<CompanyInfoDTO> = {
    scroll: {
      x: 800
    },
    bordered: true,
    rowKey: (record) => record.id,
    columns: columns.map((item) => ({
      ellipsis: true,
      with: 150,
      ...item
    })),
    onChange: handleChange,
    rowSelection: rowSelection,
    dataSource: ListCompanyInfo?.listPayload,
    loading: LoadingListCompanyInfo,
    pagination: {
      total: ListCompanyInfo?.totalElement,
      pageSize: 10,
      showSizeChanger: false,
      showTotal: (total, range) => `${range[0]}-${range[1]} of ${total} items`
    },
    size: "middle"
  };

  return (
    <div className={"unit"}>
      <ModalContent
        visible={isOpenModal}
        setVisible={setIsOpenModal}
        title={id ? "Chỉnh sửa" : "Thêm mới"}
        width={"1300px"}
      >
        <NewAndUpdateCompanyInfo setVisible={setIsOpenModal} id={id} CompanyInfo={editingCompanyInfo} />
      </ModalContent>
      <Row gutter={[24, 0]}>
        <Col xs={24} sm={24} md={24} lg={24} xl={24} className="mb-24">
          <Typography.Title level={2}> Danh sách công ty </Typography.Title>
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
                setEditingCompanyInfo(undefined);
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
                  const result = await deleteListCompanyInfo({ idsCompanyInfo: selectedRowKeys as string[] }).unwrap();
                  if (result.success) return setSelectedRowKeys([]);
                } catch (e: any) {
                  await HandleError(e);
                }
              }}
            >
              <Button
                danger
                type="primary"
                loading={isLoadingDeleteListCompanyInfo}
                disabled={!(selectedRowKeys.length > 0)}
                icon={<DeleteOutlined />}
              >
                Xóa {selectedRowKeys.length} mục
              </Button>
            </Popconfirm>
          </Space>
          <Card bordered={false} className="criclebox">
            <DragAndDropTable {...propsTable} />
          </Card>
        </Col>
      </Row>
    </div>
  );
};
export const CompanyInfo = WithErrorBoundaryCustom(_CompanyInfo);
