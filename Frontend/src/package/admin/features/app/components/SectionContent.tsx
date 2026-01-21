import {
  CloseOutlined,
  DownCircleOutlined,
  EditOutlined,
  PlusOutlined,
  ReloadOutlined,
  SaveOutlined,
  UpCircleOutlined
} from "@ant-design/icons";
import { Button, Card, Divider, Form, Input, InputNumber, List, Modal, Space, Table, Tag } from "antd";
import TextArea from "antd/es/input/TextArea";
import { ColumnsType } from "antd/es/table";
import { TableProps } from "antd/lib";
import React, { useEffect, useState } from "react";
import {
  useDeleteAppFieldSectionMutation,
  useGetListAppFieldSectionByAppIdQuery,
  useGetListAppFieldSectionFieldsUnusedQuery,
  useGetListAppFieldSectionFieldsUsedQuery,
  useInsertAppFieldSectionMutation,
  useRemoveFieldsInSectionMutation,
  useUpdateAppFieldSectionMutation,
  useUpdateFieldsInSectionMutation,
  useUpdateSortAppFieldSectionFieldMutation
} from "src/API/services/AppFieldSection.service";
import { AppFieldSectionDTO } from "src/models/AppFieldSectionDTO";
import { AppFieldDTO } from "~/models/AppFieldDTO";
import { HandleError, ModalContent } from "~/package/admin/components";

interface SectionContentProps {
  appId?: string;
}

export const SectionContent: React.FC<SectionContentProps> = (props: SectionContentProps) => {
  const { appId } = props;

  const [form] = Form.useForm();

  const [selectedSection, setSelectedSection] = useState<AppFieldSectionDTO | null>(null);
  const [isModalOpen, setIsModalOpen] = useState(false);
  const [isModalOpenSort, setIsModalOpenSort] = useState(false);
  const [dataForm, setDataForm] = useState<AppFieldSectionDTO>({
    id: "",
    appId: "",
    name: "",
    sort: 0,
    description: ""
  });
  const [selectedFieldIdsDataSource, setSelectedFieldIdsDataSource] = useState<string[]>([]);
  const [selectedFieldIdsData, setSelectedFieldIdsData] = useState<string[]>([]);

  // Lấy danh sách section
  const { data: sectionData, refetch: refetchSections } = useGetListAppFieldSectionByAppIdQuery(
    { appId: appId! },
    { skip: !appId }
  );

  const { data: appFieldSectionFieldsUsedData, refetch: refetchAppFieldSectionFieldsUsed } =
    useGetListAppFieldSectionFieldsUsedQuery(
      { appFieldSectionId: selectedSection?.id || "" },
      { skip: !selectedSection }
    );

  const { data: appFieldSectionFieldsUnusedData, refetch: refetchAppFieldSectionFieldsUnused } =
    useGetListAppFieldSectionFieldsUnusedQuery({ appId: appId! }, { skip: !appId });

  const [updateSortAppFieldSectionField] = useUpdateSortAppFieldSectionFieldMutation();

  const [insertAppFieldSection, { isLoading: isAddingSection }] = useInsertAppFieldSectionMutation();
  const [updateAppFieldSection] = useUpdateAppFieldSectionMutation();
  const [deleteAppFieldSection] = useDeleteAppFieldSectionMutation();
  const [updateFieldsInSection] = useUpdateFieldsInSectionMutation();
  const [removeFieldsInSection] = useRemoveFieldsInSectionMutation();

  const sections = sectionData?.listPayload || [];

  const handleAddSection = async () => {
    if (!dataForm.name.trim() || !appId) return;
    if (selectedSection) {
      // Edit mode
      await updateAppFieldSection({
        AppFieldSection: {
          id: dataForm.id,
          name: dataForm.name,
          sort: dataForm.sort,
          description: dataForm.description
        }
      });
    } else {
      // Add mode
      await insertAppFieldSection({
        AppFieldSection: {
          appId: appId!,
          name: dataForm.name,
          sort: dataForm.sort,
          description: dataForm.description
        }
      }).unwrap();
    }
    setDataForm({
      id: "",
      appId: appId!,
      name: "",
      sort: 0,
      description: ""
    });
    refetchSections();
    setIsModalOpen(false);
    setSelectedSection(null);
  };

  const handleSelectSection = (section: AppFieldSectionDTO) => {
    setSelectedSection(section);
  };

  const handleSaveFieldsToSection = async () => {
    if (!selectedSection) return;
    try {
      await updateFieldsInSection({
        appFieldSectionId: selectedSection.id,
        appFieldIds: selectedFieldIdsDataSource
      }).unwrap();
      if (selectedSection) {
        refetchAppFieldSectionFieldsUsed?.();
        refetchAppFieldSectionFieldsUnused?.();
      }
      setSelectedFieldIdsDataSource([]);
    } catch (error: any) {
      await HandleError(error);
    }
  };

  const handleRemoveFieldsFromSection = async () => {
    if (!selectedSection) return;
    try {
      await removeFieldsInSection({
        appFieldSectionId: selectedSection.id,
        appFieldIds: selectedFieldIdsData
      }).unwrap();
      if (selectedSection) {
        refetchAppFieldSectionFieldsUsed?.();
        refetchAppFieldSectionFieldsUnused?.();
      }
      setSelectedFieldIdsData([]);
    } catch (error: any) {
      await HandleError(error);
    }
  };

  // Sửa section
  const handleEditSection = (section: AppFieldSectionDTO) => {
    setDataForm(section);
    setSelectedSection(section);
    setIsModalOpen(true);
    form.setFieldsValue(section);
  };

  // Xóa section
  const handleDeleteSection = async (section: AppFieldSectionDTO) => {
    Modal.confirm({
      title: `Xác nhận xóa phần "${section.name}"?`,
      content: "Thao tác này không thể hoàn tác!",
      okText: "Xóa",
      okType: "danger",
      cancelText: "Hủy",
      onOk: async () => {
        try {
          await deleteAppFieldSection({ ids: [section.id] });
          refetchSections();
          if (selectedSection) {
            refetchAppFieldSectionFieldsUsed?.();
            refetchAppFieldSectionFieldsUnused?.();
          }
          if (selectedSection?.id === section.id) setSelectedSection(null);
        } catch (error: any) {
          await HandleError(error);
        }
      }
    });
  };

  const onSelectChangeDataSource = (newSelectedRowKeys: React.Key[]) => {
    setSelectedFieldIdsDataSource(newSelectedRowKeys as string[]);
  };

  const onSelectChangeData = (newSelectedRowKeys: React.Key[]) => {
    setSelectedFieldIdsData(newSelectedRowKeys as string[]);
  };

  const rowSelection = {
    selectedRowKeys: selectedFieldIdsDataSource,
    onChange: onSelectChangeDataSource
  };

  const rowSelectionData = {
    selectedRowKeys: selectedFieldIdsData,
    onChange: onSelectChangeData
  };

  const handleUpdateSort = async (values: any) => {
    try {
      await updateSortAppFieldSectionField({
        appFieldSectionFieldId: values.appFieldSectionFieldId,
        sort: values.sort
      });
      refetchAppFieldSectionFieldsUsed?.();
      setIsModalOpenSort(false);
    } catch (error: any) {
      await HandleError(error);
    }
  };

  const columnsDataSource: ColumnsType<AppFieldDTO> = [
    {
      title: "Tên trường",
      dataIndex: "name",
      key: "name",
      ellipsis: true,
      align: "center",
      render: (text: string, record: AppFieldDTO) => {
        return <span>{record.name}</span>;
      }
    },
    {
      title: "Mã trường",
      dataIndex: "key",
      key: "key",
      ellipsis: true,
      render: (text: string, record: AppFieldDTO) => {
        return <span>{record.key}</span>;
      }
    },
    {
      title: "Bắt buộc",
      dataIndex: "isRequired",
      key: "isRequired",
      render: (text: boolean, record: AppFieldDTO) => {
        return <span>{record.isRequired ? "Có" : "Không"}</span>;
      }
    }
  ];

  const propsTableDataSource: TableProps<AppFieldDTO> = {
    rowKey: (record: AppFieldDTO) => record.id,
    columns: columnsDataSource,
    dataSource: appFieldSectionFieldsUnusedData?.listPayload || [],
    rowSelection: rowSelection,
    pagination: {
      pageSize: 10
    },
    size: "small",
    style: { marginBottom: 16 },
    bordered: true
  };

  const columnsData: ColumnsType<AppFieldDTO> = [
    {
      title: "STT",
      dataIndex: "sortAFSF",
      key: "sortAFSF",
      align: "center",
      width: 80
    },
    {
      title: "Tên trường",
      dataIndex: "name",
      key: "name"
    },
    {
      title: "Mã trường",
      dataIndex: "key",
      key: "key"
    },
    {
      title: "Bắt buộc",
      dataIndex: "isRequired",
      key: "isRequired",
      render: (text: boolean) => (text ? <Tag color="success">Có</Tag> : <Tag color="error">Không</Tag>)
    },
    {
      title: "Hiệu chỉnh",
      dataIndex: "Action",
      key: "Action",
      align: "center",
      render: (_: any, record: any) => (
        <Space size="middle">
          <Button
            style={{ width: 35, height: 30, paddingLeft: 3, paddingTop: 3 }}
            type="default"
            icon={<EditOutlined />}
            onClick={() => {
              form.setFieldsValue({ appFieldSectionFieldId: record.appFieldSectionFieldId, sort: record.sortAFSF });
              setIsModalOpenSort(true);
            }}
          />
        </Space>
      )
    }
  ];

  const propsTableData: TableProps<AppFieldDTO> = {
    rowKey: (record: AppFieldDTO) => record.id,
    columns: columnsData.map((column) => ({
      ...column,
      align: "left"
    })),
    dataSource: appFieldSectionFieldsUsedData?.listPayload || [],
    rowSelection: rowSelectionData,
    pagination: {
      pageSize: 10
    },
    size: "small",
    style: { marginBottom: 16 },
    bordered: true
  };

  useEffect(() => {
    if (appId) {
      setSelectedFieldIdsDataSource([]);
      setSelectedFieldIdsData([]);
      setSelectedSection(null);
    }
  }, [appId]);

  return (
    <div style={{ display: "flex", gap: 24 }}>
      <ModalContent
        title="Cập nhật số thứ tự"
        visible={isModalOpenSort}
        setVisible={setIsModalOpenSort}
        width={"500px"}
      >
        <Form onFinish={handleUpdateSort} layout="vertical" form={form}>
          <Form.Item name="appFieldSectionFieldId" hidden>
            <Input />
          </Form.Item>
          <Form.Item label="Số thứ tự" name="sort" rules={[{ required: true, message: "Vui lòng nhập số thứ tự" }]}>
            <InputNumber style={{ width: "100%" }} min={0} max={1000000} />
          </Form.Item>
          <Form.Item>
            <Space style={{ float: "right" }}>
              <Button
                type="default"
                htmlType="button"
                onClick={() => setIsModalOpenSort(false)}
                icon={<CloseOutlined />}
              >
                Hủy
              </Button>
              <Button type="primary" htmlType="submit" icon={<SaveOutlined />}>
                Cập nhật
              </Button>
            </Space>
          </Form.Item>
        </Form>
      </ModalContent>
      {/* Bên trái: Danh sách section */}
      <div style={{ flex: 6 }}>
        <Button
          type="primary"
          onClick={() => {
            setIsModalOpen(true);
            setSelectedSection(null);
            setDataForm({
              id: "",
              appId: appId!,
              name: "",
              sort: 0,
              description: ""
            });
            form.resetFields();
          }}
          block
        >
          Thêm nhóm trường dữ liệu
        </Button>
        <List
          style={{ marginTop: 16 }}
          bordered
          dataSource={sections}
          renderItem={(item) => (
            <List.Item
              style={{
                cursor: "pointer",
                background: selectedSection?.id === item.id ? "#e6f7ff" : undefined,
                display: "flex",
                justifyContent: "space-between",
                alignItems: "center"
              }}
              onClick={() => handleSelectSection(item)}
            >
              <span
                style={{
                  maxWidth: 180,
                  wordBreak: "break-word",
                  whiteSpace: "pre-line",
                  overflow: "hidden",
                  textOverflow: "ellipsis",
                  display: "inline-block",
                  verticalAlign: "middle"
                }}
                title={item.name}
              >
                {item.name.length > 30 ? item.name.slice(0, 30) + "..." : item.name}
              </span>
              <span
                style={{ display: "flex", gap: 8 }}
                onClick={(e) => e.stopPropagation()}
                role="button"
                tabIndex={0}
                onKeyDown={(e) => {
                  if (e.key === "Enter" || e.key === " ") e.stopPropagation();
                }}
              >
                <Button size="small" type="link" onClick={() => handleEditSection(item)}>
                  Sửa
                </Button>
                <Button size="small" type="link" danger onClick={() => handleDeleteSection(item)}>
                  Xóa
                </Button>
              </span>
            </List.Item>
          )}
        />
      </div>
      {/* Bên phải: Quản lý field trong section */}
      <div style={{ flex: 18 }}>
        {selectedSection ? (
          <Card title={`Nhóm trường dữ liệu: ${selectedSection.name}`}>
            <Table {...propsTableDataSource} />
            <Divider />
            <Space style={{ alignItems: "center", justifyContent: "center" }}>
              <Button
                style={{ backgroundColor: "#f0f2f5" }}
                type="default"
                icon={<ReloadOutlined />}
                onClick={() => {
                  refetchAppFieldSectionFieldsUsed?.();
                  refetchAppFieldSectionFieldsUnused?.();
                }}
              >
                Tải lại
              </Button>
              <Button
                type="default"
                icon={<UpCircleOutlined />}
                onClick={handleRemoveFieldsFromSection}
                danger
                disabled={selectedFieldIdsData.length === 0}
              >
                Xóa {selectedFieldIdsData.length} trường
              </Button>
              <Button
                type="primary"
                icon={<DownCircleOutlined />}
                onClick={handleSaveFieldsToSection}
                disabled={selectedFieldIdsDataSource.length === 0}
              >
                Thêm {selectedFieldIdsDataSource.length} trường
              </Button>
            </Space>
            <Divider />
            <Table {...propsTableData} />
          </Card>
        ) : (
          <Card style={{ textAlign: "center" }}>CHỌN PHẦN ĐỂ CẤU HÌNH TRƯỜNG DỮ LIỆU</Card>
        )}
      </div>
      {/* Modal thêm/sửa section */}
      <ModalContent
        title={selectedSection ? "Sửa nhóm trường dữ liệu" : "Thêm nhóm trường dữ liệu"}
        visible={isModalOpen}
        setVisible={setIsModalOpen}
        width={"800px"}
      >
        <Form onFinish={handleAddSection} layout="vertical" form={form}>
          <Form.Item
            label="Tên nhóm trường dữ liệu"
            name="name"
            rules={[{ required: true, message: "Vui lòng nhập tên nhóm trường dữ liệu" }]}
          >
            <Input
              placeholder="Tên nhóm trường dữ liệu"
              value={dataForm.name}
              onChange={(e) => setDataForm({ ...dataForm, name: e.target.value })}
            />
          </Form.Item>

          <Form.Item label="Mô tả" name="description">
            <TextArea
              placeholder="Mô tả"
              value={dataForm.description}
              onChange={(e) => setDataForm({ ...dataForm, description: e.target.value })}
              rows={4}
            />
          </Form.Item>

          <Form.Item
            label="Số thứ tự"
            name="sort"
            rules={[{ required: true, message: "Vui lòng nhập số thứ tự" }]}
            initialValue={0}
          >
            <InputNumber
              placeholder="Số thứ tự"
              value={dataForm.sort}
              onChange={(value) => setDataForm({ ...dataForm, sort: value || 0 })}
              style={{ width: "100%" }}
            />
          </Form.Item>

          <Form.Item>
            <Space style={{ float: "right" }}>
              <Button
                type="primary"
                htmlType="submit"
                loading={isAddingSection}
                icon={selectedSection ? <SaveOutlined /> : <PlusOutlined />}
              >
                {selectedSection ? "Cập nhật" : "Thêm"}
              </Button>
              <Button type="default" htmlType="button" onClick={() => setIsModalOpen(false)} icon={<CloseOutlined />}>
                Hủy
              </Button>
            </Space>
          </Form.Item>
        </Form>
      </ModalContent>
    </div>
  );
};
