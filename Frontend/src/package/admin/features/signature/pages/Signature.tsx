import { HandleError, ModalContent } from "@admin/components";
import DragAndDropTable from "@admin/components/DragAndDropTable/DragAndDropTable";
import { DeleteOutlined, EditOutlined, PlusCircleOutlined, SettingOutlined } from "@ant-design/icons";
import {
  useDeleteSignatureByUserIdMutation,
  useGetListSignatureActiveQuery,
  useGetListSignatureQuery
} from "@API/services/Signature.service";
import { SignatureDTO } from "@models/SignatureDTO";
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
  Spin,
  TableProps,
  Tooltip,
  Typography
} from "antd";
import { ColumnsType, FilterValue } from "antd/lib/table/interface";
import React, { useEffect, useMemo, useState } from "react";
import { useGetListUserAvailableQuery } from "~/API/services/UserApis.service";
import { useAuditColumns } from "~/hooks/useAuditColumns";
import { NewAndUpdateSignature, UpdateSignature } from "~/package/admin/features/signature";
import WithErrorBoundaryCustom from "~/units/errorBounDary/WithErrorBoundaryCustom";

const _Signature = () => {
  const { data: ListSignatureActive, isLoading: LoadingListSignatureActive } = useGetListSignatureActiveQuery({
    pageSize: 0,
    pageNumber: 0
  });
  const [deleteListSignatureByUserId, { isLoading: isLoadingDeleteListSignatureByUserId }] =
    useDeleteSignatureByUserIdMutation();
  const [isOpenModal, setIsOpenModal] = useState<boolean>(false);
  const [isOpenModalEdit, setIsOpenModalEdit] = useState<boolean>(false);
  const [id, setId] = useState<string | undefined>(undefined);
  const [userId, setUserId] = useState<string | undefined>(undefined);
  const [editingSignature, setEditingSignature] = useState<SignatureDTO | undefined>(undefined);
  //#region Table config
  const [selectedRowKeys, setSelectedRowKeys] = useState<React.Key[]>([]);
  const [filteredInfo, setFilteredInfo] = useState<Record<string, FilterValue | null>>({});
  const handleChange: TableProps<SignatureDTO>["onChange"] = (pagination, filters) => {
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
    data: listSignature,
    isLoading: LoadingListSignature,
    refetch: refetchListSignature
  } = useGetListSignatureQuery({ pageSize: 0, pageNumber: 0 });
  const { data: ListUser } = useGetListUserAvailableQuery({
    pageSize: 0,
    pageNumber: 0
  });
  const userSignatureCount = useMemo(() => {
    const map: Record<string, number> = {};
    (listSignature?.listPayload ?? []).forEach((sig) => {
      map[sig.userId] = (map[sig.userId] || 0) + 1;
    });
    return map;
  }, [listSignature]);

  const users = Array.isArray(ListUser?.listPayload) ? ListUser?.listPayload : [];
  const userMap = Object.fromEntries(users?.map((u: any) => [u.id, u]) ?? []);

  const safeListSignatureActive = Array.isArray(ListSignatureActive?.listPayload)
    ? ListSignatureActive?.listPayload ?? []
    : [];

  const auditColumns = useAuditColumns(safeListSignatureActive, filteredInfo);

  const menuAction = (record: SignatureDTO) => {
    return (
      <Menu>
        <Menu.Item
          key="1"
          icon={<EditOutlined />}
          onClick={() => {
            setId(record.id);
            setUserId(record.userId);
            setIsOpenModalEdit(true);
            setEditingSignature(record);
          }}
        >
          Chỉnh sửa
        </Menu.Item>
      </Menu>
    );
  };
  const columns: ColumnsType<SignatureDTO> = [
    {
      title: "Người dùng",
      dataIndex: "userId",
      key: "userId",
      render: (userId: string) => {
        const user = userMap[userId];

        const name = user?.fullName || "(Không có tên)";

        return (
          <Tooltip title={name}>
            <span>{name.length > 50 ? name.slice(0, 50) + "..." : name}</span>
          </Tooltip>
        );
      }
    },
    {
      title: "Số lượng chứ ký",
      dataIndex: "userId",
      key: "signatureCount",
      render: (userId: string) => userSignatureCount[userId] || 0
    },
    {
      title: "Loại",
      dataIndex: "typeSignature",
      key: "typeSignature",
      render: (type) => {
        switch (type) {
          case 1:
            return "Nội bộ";
          case 2:
            return "Online";
          default:
            return "-";
        }
      }
    },
    {
      title: "Chữ ký",
      dataIndex: "imageFile",
      key: "imageFile",
      render: (imgBase64: string | null) =>
        imgBase64 ? (
          <img
            src={`data:image/png;base64,${imgBase64}`}
            alt="chữ ký"
            style={{ width: 60, height: 40, objectFit: "contain" }}
          />
        ) : null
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

  const propsTable: TableProps<SignatureDTO> = {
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
    rowSelection: rowSelection,
    onChange: handleChange,
    dataSource: ListSignatureActive?.listPayload,
    loading: LoadingListSignatureActive,
    pagination: {
      total: ListSignatureActive?.totalElement,
      pageSize: 10,
      showSizeChanger: false,
      showTotal: (total, range) => `${range[0]}-${range[1]} of ${total} items`
    },
    size: "middle"
  };

  useEffect(() => {
    if (userId) {
      refetchListSignature();
    }
  }, [userId]);

  return (
    <Spin spinning={LoadingListSignatureActive || LoadingListSignature}>
      <ModalContent visible={isOpenModal} setVisible={setIsOpenModal} title={"Thêm mới"} width={"600px"}>
        <NewAndUpdateSignature setVisible={setIsOpenModal} id={id} userId={userId} Signature={editingSignature} />
      </ModalContent>
      <ModalContent visible={isOpenModalEdit} setVisible={setIsOpenModalEdit} title={"Chỉnh sửa"} width={"1000px"}>
        <UpdateSignature setVisible={setIsOpenModalEdit} userId={userId} Signature={editingSignature} />
      </ModalContent>
      <Row gutter={[24, 0]}>
        <Col xs={24} sm={24} md={24} lg={24} xl={24} className="mb-24">
          <Typography.Title level={2}> Chữ ký số </Typography.Title>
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
                setUserId(undefined);
                setIsOpenModal(true);
                setEditingSignature(undefined);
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
                  const result = await deleteListSignatureByUserId({
                    userIds: selectedRowKeys as string[]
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
                loading={isLoadingDeleteListSignatureByUserId}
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
    </Spin>
  );
};
export const Signature = WithErrorBoundaryCustom(_Signature);
