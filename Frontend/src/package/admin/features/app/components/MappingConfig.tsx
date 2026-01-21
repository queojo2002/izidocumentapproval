import { DeleteOutlined, EyeOutlined } from "@ant-design/icons";
import {
  Alert,
  Button,
  Card,
  Col,
  Divider,
  Form,
  notification,
  Popconfirm,
  Row,
  Spin,
  Table,
  TableColumnsType,
  Tag
} from "antd";
import { TableProps } from "antd/lib";
import { useEffect, useState } from "react";
import { useGetListAppQuery } from "~/API/services/App.service";
import { useLazyGetAppFieldByAppIdQuery } from "~/API/services/AppField.service";
import { useGetListFieldQuery } from "~/API/services/Field.service";
import {
  useDeleteMappingColumnMutation,
  useGetListMappingColumnByAppIdQuery,
  useInsertMappingColumnMutation
} from "~/API/services/GeneralJournalsDraftApis.service";
import { AppDTO } from "~/models/AppDTO";
import { AppFieldDTO } from "~/models/AppFieldDTO";
import { FieldType, FieldTypeLabels } from "~/models/FieldTypeDTO";
import { MappingColumnDTO } from "~/models/MappingColumnDTO";
import { HandleError, ModalContent } from "~/package/admin/components";
import WithErrorBoundaryCustom from "~/units/errorBounDary/WithErrorBoundaryCustom";
import { FieldMappingConfigGeneralJournalsDraft } from "./FieldMappingConfigGeneralJournalsDraft";

interface AutoDataLinkConfigProps {
  appId?: string;
}

function _MappingConfig(props: AutoDataLinkConfigProps) {
  const { appId } = props;

  const [form] = Form.useForm();
  const [selectedApp, setSelectedApp] = useState<AppDTO | null>(null);
  const [isOpenModal, setIsOpenModal] = useState<boolean>(false);
  const [isOpenFieldMappingConfig, setIsOpenFieldMappingConfig] = useState<boolean>(false);
  const [fieldType, setFieldType] = useState<FieldType | null>(null);
  const [appFieldTargetId, setAppFieldTargetId] = useState<string | null>(null);

  const [selectedRowKeys, setSelectedRowKeys] = useState<React.Key[]>([]);
  const [selectedRowKeysModal, setSelectedRowKeysModal] = useState<React.Key[]>([]);

  // ⭐ LIST ID FIELD ĐANG ĐƯỢC ÁNH XẠ
  const [mappedIds, setMappedIds] = useState<string[]>([]);
  const [mappedFields, setMappedFields] = useState<AppFieldDTO[]>([]);

  const [insertMappingColumn, { isLoading: isInserting }] = useInsertMappingColumnMutation();
  const [deleteMappingColumn, { isLoading: isDeleteMappingColumn }] = useDeleteMappingColumnMutation();

  const { data: ListApp, isLoading: LoadingListApp } = useGetListAppQuery({
    pageNumber: 0,
    pageSize: 0
  });

  const { data: ListMappingColumnByAppId } = useGetListMappingColumnByAppIdQuery({ appId: appId! }, { skip: !appId });

  const mappingItems = (ListMappingColumnByAppId ?? []) as MappingColumnDTO[];

  const { data: ListField, isLoading: LoadingListField } = useGetListFieldQuery({
    pageSize: 0,
    pageNumber: 0
  });

  const [getListAppFieldByAppId, { data: ListAppField, isLoading: LoadingGetListAppFieldByAppId }] =
    useLazyGetAppFieldByAppIdQuery();

  const rowSelection = {
    selectedRowKeys,
    onChange: setSelectedRowKeys
  };

  const columns: TableColumnsType<AppFieldDTO> = [
    {
      title: "Tên hiển thị",
      dataIndex: "name",
      key: "name",
      align: "center"
    },
    {
      title: "Trường dữ liệu",
      dataIndex: "fieldId",
      key: "fieldId",
      render: (fieldId) => (
        <div style={{ whiteSpace: "break-spaces", width: "100%" }}>
          {fieldId ? FieldTypeLabels[ListField?.listPayload?.find((item) => item.id === fieldId)?.type ?? 1] : null}
        </div>
      )
    },
    {
      title: "Mã trường dữ liệu",
      dataIndex: "key",
      key: "key"
    },
    {
      title: "Bắt buộc",
      dataIndex: "isRequired",
      key: "isRequired",
      width: 50,
      render: (text) => (!text ? <Tag color={"error"}>Không</Tag> : <Tag color={"success"}>Có</Tag>)
    },
    {
      title: "Hiệu chỉnh",
      dataIndex: "Action",
      key: "Action",
      align: "center",
      render: (_, record) => (
        <Button
          type="default"
          icon={<EyeOutlined />}
          style={{ width: "100%", height: 30, paddingLeft: 3, paddingTop: 3 }}
          onClick={() => {
            setIsOpenFieldMappingConfig(true);
            setFieldType(record.field.type);
            setAppFieldTargetId(record.id);
          }}
        >
          Ánh xạ
        </Button>
      )
    }
  ];

  const columnsTable: TableColumnsType<AppFieldDTO> = [
    {
      title: "STT",
      dataIndex: "sort",
      key: "sort",
      align: "center",
      width: 40
    },
    {
      title: "Tên hiển thị",
      dataIndex: "name",
      key: "name"
    },
    {
      title: "Trường dữ liệu",
      dataIndex: "fieldId",
      key: "fieldId",
      render: (fieldId) => (
        <div style={{ whiteSpace: "break-spaces", width: "100%" }}>
          {fieldId ? FieldTypeLabels[ListField?.listPayload?.find((item) => item.id === fieldId)?.type ?? 1] : null}
        </div>
      )
    },
    {
      title: "Mã trường dữ liệu",
      dataIndex: "key",
      key: "key"
    },
    {
      title: "Bắt buộc",
      dataIndex: "isRequired",
      key: "isRequired",
      width: 50,
      render: (text) => (!text ? <Tag color={"error"}>Không</Tag> : <Tag color={"success"}>Có</Tag>)
    }
  ];

  const propsTableMapping: TableProps<AppFieldDTO> = {
    title: () => (
      <Alert message="Chọn các trường dữ liệu để ánh xạ" type="info" showIcon style={{ marginBottom: 16 }} />
    ),
    scroll: { x: "max-content" },
    bordered: true,
    rowKey: (record) => record.id,
    columns: columnsTable.map((item) => ({ ellipsis: true, width: 150, ...item })),
    rowSelection: {
      selectedRowKeys: selectedRowKeysModal,
      onChange: setSelectedRowKeysModal,
      getCheckboxProps: (record: AppFieldDTO) => ({
        disabled: mappedIds.includes(record.id)
      })
    },
    dataSource: ListAppField?.listPayload,
    loading: LoadingGetListAppFieldByAppId,
    size: "middle",
    pagination: { pageSize: 10 }
  };

  const propsTable: TableProps<AppFieldDTO> = {
    title: () => (
      <Alert message="Các trường dữ liệu đã được ánh xạ" type="info" showIcon style={{ marginBottom: 16 }} />
    ),
    scroll: { x: "max-content" },
    bordered: true,
    rowKey: (record) => record.id,
    columns: columns.map((item) => ({ ellipsis: true, width: 150, ...item })),
    rowSelection,
    dataSource: mappedFields,
    size: "middle",
    pagination: { pageSize: 10 }
  };

  useEffect(() => {
    if (ListAppField?.listPayload && mappingItems.length > 0) {
      const ids = mappingItems.map((x) => x.appFieldId!).filter(Boolean) as string[];
      setMappedIds(ids);

      const matched = ListAppField.listPayload.filter((f) => ids.includes(f.id));
      setMappedFields(matched);
    }
  }, [ListAppField, ListMappingColumnByAppId, mappingItems]);

  useEffect(() => {
    if (selectedApp) getListAppFieldByAppId({ appId: selectedApp.id });
  }, [selectedApp]);

  useEffect(() => {
    if (appId) {
      setSelectedApp(appId ? ListApp?.listPayload?.find((i) => i.id === appId) || null : null);
      form.resetFields();
    }
  }, [appId, ListApp]);

  return (
    <Spin spinning={LoadingListApp || LoadingGetListAppFieldByAppId || LoadingListField}>
      <ModalContent title="Thêm mới" visible={isOpenModal} setVisible={setIsOpenModal} width="800px">
        <Table {...propsTableMapping} />

        <Button
          type="primary"
          loading={isInserting}
          block
          size="middle"
          onClick={async () => {
            const selectedFields =
              ListAppField?.listPayload?.filter((item) => selectedRowKeysModal.includes(item.id)) || [];

            try {
              await Promise.all(
                selectedFields.map((field) =>
                  insertMappingColumn({
                    MappingColumn: {
                      appId: appId!,
                      appFieldId: field.id
                    }
                  }).unwrap()
                )
              );

              const newSelected = Array.from(new Set([...mappedIds, ...selectedFields.map((f) => f.id)]));

              setMappedIds(newSelected);

              const updatedMapped = ListAppField?.listPayload?.filter((field) => newSelected.includes(field.id)) ?? [];

              setMappedFields(updatedMapped);

              notification.success({
                message: "Thông báo",
                description: "Thêm cột ánh xạ thành công"
              });

              setSelectedRowKeysModal(newSelected);
              setSelectedRowKeys([]);
              setIsOpenModal(false);
            } catch (error: any) {
              await HandleError(error);
            }
          }}
        >
          Xác nhận
        </Button>
      </ModalContent>

      <ModalContent
        title="Ánh xạ trường dữ liệu"
        visible={isOpenFieldMappingConfig}
        setVisible={setIsOpenFieldMappingConfig}
        width="800px"
      >
        <FieldMappingConfigGeneralJournalsDraft
          setVisible={setIsOpenFieldMappingConfig}
          appId={appId!}
          appDataLinkConfigId=""
          fieldType={fieldType!}
          appFieldTargetId={appFieldTargetId!}
        />
      </ModalContent>

      <Row gutter={[24, 0]}>
        <Col span={6}>
          <Button
            type="primary"
            onClick={() => {
              setIsOpenModal(true);
              form.resetFields();
              setSelectedRowKeysModal(mappedIds);
            }}
            block
          >
            Thêm cột ánh xạ
          </Button>
        </Col>

        <Col span={18}>
          {selectedApp ? (
            <Card title={`Ứng dụng: ${selectedApp.appName}`}>
              <Popconfirm
                title="Bạn có chắc chắn không ?"
                okText="Có"
                cancelText="Không"
                disabled={!selectedRowKeys.length}
                onConfirm={async () => {
                  try {
                    const result = await deleteMappingColumn({
                      ids: selectedRowKeys as string[]
                    }).unwrap();

                    if (result.success) {
                      const remain = mappedIds.filter((id) => !selectedRowKeys.includes(id));
                      setMappedIds(remain);

                      const updatedMapped =
                        ListAppField?.listPayload?.filter((field) => remain.includes(field.id)) ?? [];

                      setMappedFields(updatedMapped);

                      setSelectedRowKeys([]);
                      setSelectedRowKeysModal(remain);
                    }
                  } catch (e: any) {
                    await HandleError(e);
                  }
                }}
              >
                <Button
                  danger
                  type="primary"
                  loading={isDeleteMappingColumn}
                  disabled={!selectedRowKeys.length}
                  icon={<DeleteOutlined />}
                >
                  Xóa {selectedRowKeys.length} mục
                </Button>
              </Popconfirm>

              <Table {...propsTable} />
              <Divider />
            </Card>
          ) : (
            <Card style={{ textAlign: "center" }}>CHỌN PHẦN ĐỂ CẤU HÌNH ÁNH XẠ TRƯỜNG DỮ LIỆU</Card>
          )}
        </Col>
      </Row>
    </Spin>
  );
}

export const MappingConfig = WithErrorBoundaryCustom(_MappingConfig);
