import { HandleError } from "@admin/components";
import DragAndDropTable from "@admin/components/DragAndDropTable/DragAndDropTable";
import { DeleteOutlined, EditOutlined, EyeOutlined, PlusCircleOutlined, SettingOutlined } from "@ant-design/icons";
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
  Tag,
  Tooltip,
  Typography
} from "antd";
import { ColumnsType, FilterValue } from "antd/lib/table/interface";
import React, { useState } from "react";
import { useDeleteAnnouncementMutation, useGetListAnnouncementQuery } from "~/API/services/Announcement.service";
import { useAuditColumns } from "~/hooks/useAuditColumns";
import { AnnouncementDTO } from "~/models/AnnouncementDTO";
import { DrawerContent } from "~/package/admin/components/DrawerContent/DrawerContent";
import WithErrorBoundaryCustom from "~/units/errorBounDary/WithErrorBoundaryCustom";
import { NewAndUpdateAnnouncement } from "../components/NewAndUpdateAnnouncement";
import { PreviewAnnouncement } from "../components/PreviewAnnouncement";

const _AnnouncementPage = () => {
  const [isOpenModal, setIsOpenModal] = useState<boolean>(false);
  const [id, setId] = useState<string | undefined>(undefined);
  const [isOpenPreview, setIsOpenPreview] = useState<boolean>(false);
  const [filteredInfo, setFilteredInfo] = useState<Record<string, FilterValue | null>>({});
  const [selectedRowKeys, setSelectedRowKeys] = useState<React.Key[]>([]);

  const {
    data: ListAnnouncement,
    isLoading: LoadingListAnnouncement,
    isFetching: FetchingListAnnouncement,
    refetch: refetchListAnnouncement
  } = useGetListAnnouncementQuery({
    pageSize: 0,
    pageNumber: 0
  });

  const [deleteListAnnouncement, { isLoading: LoadingDeleteListAnnouncement }] = useDeleteAnnouncementMutation();

  const handleChange: TableProps<AnnouncementDTO>["onChange"] = (pagination, filters) => {
    setFilteredInfo(filters);
  };

  const onSelectChange = (newSelectedRowKeys: React.Key[]) => {
    setSelectedRowKeys(newSelectedRowKeys);
  };
  const rowSelection = {
    selectedRowKeys,
    onChange: onSelectChange
  };
  const menuAction = (record: AnnouncementDTO) => {
    return (
      <Menu>
        <Menu.Item
          key="1"
          icon={<EditOutlined />}
          onClick={() => {
            setId(record.id);
            setIsOpenModal(true);
          }}
        >
          Chỉnh sửa
        </Menu.Item>
        <Menu.Item
          key="2"
          icon={<EyeOutlined />}
          onClick={() => {
            setId(record.id);
            setIsOpenPreview(true);
          }}
        >
          Xem trước
        </Menu.Item>
      </Menu>
    );
  };

  const auditColumns = useAuditColumns(ListAnnouncement?.listPayload || [], filteredInfo);

  const columns: ColumnsType<AnnouncementDTO> = [
    {
      title: "STT",
      dataIndex: "sort",
      key: "sort",
      width: 80,
      align: "center",
      render: (text) => (
        <Tooltip title={text}>
          <span>{text ? (text.length > 50 ? text.slice(0, 50) + "..." : text) : ""}</span>
        </Tooltip>
      )
    },
    {
      title: "Tiêu đề",
      dataIndex: "title",
      key: "title",
      width: "30%",
      render: (text) => (
        <Tooltip title={text}>
          <span>{text ? (text.length > 70 ? text.slice(0, 70) + "..." : text) : ""}</span>
        </Tooltip>
      )
    },
    {
      title: "Trạng thái",
      dataIndex: "isActive",
      key: "isActive",
      render: (active: boolean) => (active ? <Tag color="green">Đã bật</Tag> : <Tag color="red">Đã tắt</Tag>)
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
      width: "8%",
      align: "center"
    }
  ];

  const propsTable: TableProps<AnnouncementDTO> = {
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
    dataSource: ListAnnouncement?.listPayload,
    loading: LoadingListAnnouncement || FetchingListAnnouncement,
    pagination: {
      total: ListAnnouncement?.totalElement,
      pageSize: 10,
      showSizeChanger: false,
      showTotal: (total, range) => `${range[0]}-${range[1]} of ${total} items`
    },
    size: "middle"
  };

  return (
    <Spin spinning={LoadingListAnnouncement || LoadingDeleteListAnnouncement || FetchingListAnnouncement}>
      <DrawerContent
        visible={isOpenModal}
        onClose={() => setIsOpenModal(false)}
        title={id ? "Chỉnh sửa thông báo" : "Thêm mới thông báo"}
        width={"100%"}
      >
        <NewAndUpdateAnnouncement
          setVisible={setIsOpenModal}
          id={id}
          refetchListAnnouncement={refetchListAnnouncement}
        />
      </DrawerContent>

      <PreviewAnnouncement id={id} visible={isOpenPreview} setVisible={setIsOpenPreview} />

      <Row gutter={[24, 0]}>
        <Col xs={24} sm={24} md={24} lg={24} xl={24} className="mb-24">
          <Typography.Title level={2}>Thông báo</Typography.Title>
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
                  const result = await deleteListAnnouncement({
                    ids: selectedRowKeys as string[]
                  }).unwrap();
                  if (result.success) return setSelectedRowKeys([]);
                } catch (e: any) {
                  await HandleError(e);
                } finally {
                  refetchListAnnouncement();
                }
              }}
            >
              <Button
                danger
                type="primary"
                loading={LoadingDeleteListAnnouncement}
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
export const AnnouncementPage = WithErrorBoundaryCustom(_AnnouncementPage);
