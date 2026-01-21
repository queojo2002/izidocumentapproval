import { DeleteOutlined, EditOutlined, PlusOutlined, ReloadOutlined } from "@ant-design/icons";
import WithErrorBoundaryCustom from "~/units/errorBounDary/WithErrorBoundaryCustom";
import { Button, Col, Form, Space, Spin, Table, TableColumnsType, Popconfirm } from "antd";
import { TableProps } from "antd/lib";
import { useEffect, useState } from "react";
import { CategoryItemDTO } from "~/models/CategoryItemDTO";
import {
  useGetListCategoryItemQuery,
  useInsertCategoryItemMutation,
  useUpdateCategoryItemMutation,
  useDeleteCategoryItemMutation
} from "~/API/services/CategoryItem.service";
import { CategoryItemFormModal } from "./CategoryItemFormModal";

interface IProps {
  setVisible: (v: boolean) => void;
  categoryId?: string;
  visible: boolean;
  code?: string;
}

function _NewAndUpdateCategoryItem(props: IProps) {
  const { code, categoryId, visible } = props;

  const [form] = Form.useForm();
  const [selectedRowKeys, setSelectedRowKeys] = useState<React.Key[]>([]);
  const [editingItem, setEditingItem] = useState<CategoryItemDTO | null>(null);
  const [formModalVisible, setFormModalVisible] = useState(false);

  // API hooks
  const {
    data: itemsData,
    isLoading: loadingItems,
    refetch: refetchItems
  } = useGetListCategoryItemQuery(
    { categoryId: categoryId || "", pageNumber: 1, pageSize: 100 },
    { skip: !visible || !categoryId }
  );
  const [insertCategoryItem, { isLoading: loadingInsert }] = useInsertCategoryItemMutation();
  const [updateCategoryItem, { isLoading: loadingUpdate }] = useUpdateCategoryItemMutation();
  const [deleteCategoryItem, { isLoading: loadingDelete }] = useDeleteCategoryItemMutation();

  const loading = loadingItems || loadingInsert || loadingUpdate || loadingDelete;

  useEffect(() => {
    if (visible && categoryId) {
      refetchItems();
      setEditingItem(null);
      setSelectedRowKeys([]);
      form.resetFields();
    }
    // eslint-disable-next-line
  }, [visible, categoryId]);

  const onSelectChange = (newSelectedRowKeys: React.Key[]) => {
    setSelectedRowKeys(newSelectedRowKeys);
  };

  const rowSelection = {
    selectedRowKeys,
    onChange: onSelectChange
  };

  const handleEdit = (item: CategoryItemDTO) => {
    setEditingItem(item);
    setFormModalVisible(true);
  };

  const handleAddNew = () => {
    setEditingItem(null);
    setFormModalVisible(true);
  };

  const handleBatchDelete = async () => {
    await Promise.all(
      selectedRowKeys.map((id) => deleteCategoryItem({ categoryId: categoryId!, itemId: id as string }))
    );
    refetchItems();
    setSelectedRowKeys([]);
  };

  const handleFinish = async (values: any) => {
    if (editingItem) {
      await updateCategoryItem({
        categoryId: categoryId!,
        itemId: editingItem.id,
        item: {
          ...editingItem,
          ...values
        }
      }).unwrap();
    } else {
      await insertCategoryItem({
        categoryId: categoryId!,
        item: values
      }).unwrap();
    }
    setFormModalVisible(false);
    setEditingItem(null);
    refetchItems();
  };

  const columns: TableColumnsType<CategoryItemDTO> = [
    {
      title: "Mã trường",
      dataIndex: "code",
      key: "code",
      align: "center"
    },
    {
      title: "Tên hiển thị",
      dataIndex: "name",
      key: "name",
      align: "center"
    },
    {
      title: "Giá trị",
      dataIndex: "value",
      key: "value",
      align: "center"
    },
    {
      title: "Hiệu chỉnh",
      key: "action",
      align: "center",
      render: (_: any, record: CategoryItemDTO) => (
        <Space>
          <Button
            type="default"
            icon={<EditOutlined />}
            style={{ width: 35, height: 30, paddingLeft: 3, paddingTop: 3 }}
            onClick={() => handleEdit(record)}
          />
        </Space>
      )
    }
  ];

  const propsTable: TableProps<CategoryItemDTO> = {
    scroll: { x: "max-content" },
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
    loading: loading,
    dataSource: itemsData?.listPayload || [],
    size: "middle",
    pagination: {
      pageSize: 10
    }
  };

  const TableContent = () => (
    <>
      <Col span={24} style={{ paddingBottom: 20 }}>
        <Space>
          <Popconfirm
            title="Bạn có chắc chắn muốn xóa các trường đã chọn?"
            okText="Có"
            cancelText="Không"
            disabled={!(selectedRowKeys.length > 0)}
            onConfirm={handleBatchDelete}
          >
            <Button
              danger
              type="primary"
              loading={loading}
              disabled={!(selectedRowKeys.length > 0)}
              icon={<DeleteOutlined />}
            >
              Xóa {selectedRowKeys.length} mục
            </Button>
          </Popconfirm>
          <Button type="primary" icon={<ReloadOutlined />} onClick={refetchItems}>
            Tải lại
          </Button>
          <Button type="primary" icon={<PlusOutlined />} onClick={handleAddNew}>
            Thêm trường mới
          </Button>
        </Space>
      </Col>
      <Col span={24}>
        <Table {...propsTable} />
      </Col>
    </>
  );

  return (
    <Spin spinning={loading}>
      <TableContent />
      <CategoryItemFormModal
        open={formModalVisible}
        onCancel={() => setFormModalVisible(false)}
        onFinish={handleFinish}
        loading={loadingInsert || loadingUpdate}
        editingItem={editingItem}
        code={code}
      />
    </Spin>
  );
}
export const NewAndUpdateCategoryItem = WithErrorBoundaryCustom(_NewAndUpdateCategoryItem);
