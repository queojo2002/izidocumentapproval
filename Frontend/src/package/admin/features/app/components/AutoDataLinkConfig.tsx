/* eslint-disable react-hooks/exhaustive-deps */
import { CloseOutlined, EyeOutlined, PlusOutlined } from "@ant-design/icons";
import {
  Alert,
  Button,
  Card,
  Col,
  Divider,
  Form,
  List,
  message,
  Popconfirm,
  Row,
  Select,
  Space,
  Spin,
  Table,
  TableColumnsType,
  Tag
} from "antd";
import { TableProps } from "antd/lib";
import { useEffect, useState } from "react";
import { useGetListAppQuery } from "~/API/services/App.service";
import {
  useDeleteAppDataLinkConfigMutation,
  useGetListAppDataLinkConfigBySourceAppIdQuery,
  useInsertAppDataLinkConfigMutation
} from "~/API/services/AppDataLinkConfig.service";
import { useLazyGetAppFieldByAppIdQuery } from "~/API/services/AppField.service";
import { useGetListFieldQuery } from "~/API/services/Field.service";
import { AppDataLinkConfigDTO } from "~/models/AppDataLinkConfigDTO";
import { AppDTO } from "~/models/AppDTO";
import { AppFieldDTO } from "~/models/AppFieldDTO";
import { AppFieldTypeDTO } from "~/models/AppFieldTypeDTO";
import { FieldType, FieldTypeLabels } from "~/models/FieldTypeDTO";
import { HandleError, ModalContent } from "~/package/admin/components";
import WithErrorBoundaryCustom from "~/units/errorBounDary/WithErrorBoundaryCustom";
import { FieldMappingConfig } from "./FieldMappingConfig";

interface AutoDataLinkConfigProps {
  appId?: string;
}

function _AutoDataLinkConfig(props: AutoDataLinkConfigProps) {
  const { appId } = props;

  const [form] = Form.useForm();
  const [selectedApp, setSelectedApp] = useState<AppDTO | null>(null);
  const [isOpenModal, setIsOpenModal] = useState<boolean>(false);
  const [isOpenFieldMappingConfig, setIsOpenFieldMappingConfig] = useState<boolean>(false);
  const [fieldType, setFieldType] = useState<FieldType | null>(null);
  const [appDataLinkConfigId, setAppDataLinkConfigId] = useState<string | null>(null);
  const [appFieldTargetId, setAppFieldTargetId] = useState<string | null>(null);

  const [insertDataLinkConfig, { isLoading: LoadingInsertDataLinkConfig }] = useInsertAppDataLinkConfigMutation();
  const [deleteAppDataLinkConfig, { isLoading: LoadingDeleteAppDataLinkConfig }] = useDeleteAppDataLinkConfigMutation();

  const { data: ListApp, isLoading: LoadingListApp } = useGetListAppQuery({
    pageNumber: 0,
    pageSize: 0
  });

  const { data: ListField, isLoading: LoadingListField } = useGetListFieldQuery({
    pageSize: 0,
    pageNumber: 0
  });

  const {
    data: ListAppDataLinkConfig,
    isLoading: LoadingListAppDataLinkConfig,
    refetch: refetchListAppDataLinkConfig
  } = useGetListAppDataLinkConfigBySourceAppIdQuery({ sourceAppId: appId! });

  const [getListAppFieldByAppId, { data: ListAppField, isLoading: LoadingGetListAppFieldByAppId }] =
    useLazyGetAppFieldByAppIdQuery();

  const onFinish = async (values: any) => {
    if (appId && values.targetAppId) {
      if (appId === values.targetAppId) {
        message.error("Không thể chọn cùng ứng dụng");
        return;
      }
    }

    try {
      const res = await insertDataLinkConfig({
        AppDataLinkConfig: {
          sourceAppId: appId!,
          targetAppId: values.targetAppId
        }
      }).unwrap();
      if (res.success) {
        setIsOpenModal(false);
        setSelectedApp(null);
        refetchListAppDataLinkConfig();
        form.resetFields();
      }
    } catch (error: any) {
      await HandleError(error);
    }
  };

  const handleSelectApp = (app: AppDTO) => {
    setSelectedApp(app);
  };

  const handleDeleteAppDataLinkConfig = async (app: AppDataLinkConfigDTO) => {
    try {
      const res = await deleteAppDataLinkConfig({
        ids: [app.id]
      }).unwrap();
      if (res.success) {
        setAppDataLinkConfigId(null);
        setAppFieldTargetId(null);
        setSelectedApp(null);
        form.resetFields();
        refetchListAppDataLinkConfig();
      }
    } catch (error: any) {
      await HandleError(error);
    }
  };

  const columns: TableColumnsType<AppFieldDTO> = [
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

  const propsTable: TableProps<AppFieldDTO> = {
    title: () => (
      <Alert message="Các trường dữ liệu chưa được ánh xạ" type="info" showIcon style={{ marginBottom: 16 }} />
    ),

    scroll: {
      x: "max-content"
    },
    bordered: true,
    rowKey: (record: AppFieldDTO) => record.id,
    columns: columns.map((item) => ({
      ellipsis: true,
      width: 150,
      ...item
    })),
    dataSource: ListAppField?.listPayload,
    loading: LoadingGetListAppFieldByAppId,
    size: "middle",
    pagination: {
      pageSize: 5
    }
  };

  useEffect(() => {
    if (selectedApp) {
      getListAppFieldByAppId({ appId: selectedApp.id });
    }
  }, [getListAppFieldByAppId, selectedApp]);

  useEffect(() => {
    if (appId) {
      setSelectedApp(null);
      form.resetFields();
    }
  }, [appId]);

  return (
    <Spin
      spinning={
        LoadingListApp ||
        LoadingListAppDataLinkConfig ||
        LoadingDeleteAppDataLinkConfig ||
        LoadingGetListAppFieldByAppId ||
        LoadingListField
      }
    >
      <ModalContent title={"Thêm mới"} visible={isOpenModal} setVisible={setIsOpenModal} width={"800px"}>
        <Form onFinish={onFinish} layout="vertical" form={form}>
          <Form.Item
            label="Chọn ứng dụng"
            name="targetAppId"
            rules={[{ required: true, message: "Vui lòng chọn ứng dụng" }]}
          >
            <Select
              options={
                ListApp?.listPayload
                  ?.filter((item) => item.type === AppFieldTypeDTO.App)
                  .map((item) => ({ label: item.appName, value: item.id })) || []
              }
              placeholder="Chọn ứng dụng"
            />
          </Form.Item>

          <Form.Item>
            <Space style={{ float: "right" }}>
              <Button
                type="default"
                htmlType="button"
                onClick={() => setIsOpenModal(false)}
                icon={<CloseOutlined />}
                loading={LoadingInsertDataLinkConfig}
              >
                Hủy
              </Button>
              <Button type="primary" htmlType="submit" icon={<PlusOutlined />} loading={LoadingInsertDataLinkConfig}>
                Xác nhận
              </Button>
            </Space>
          </Form.Item>
        </Form>
      </ModalContent>

      <ModalContent
        title={"Ánh xạ trường dữ liệu"}
        visible={isOpenFieldMappingConfig}
        setVisible={setIsOpenFieldMappingConfig}
        width={"800px"}
      >
        <FieldMappingConfig
          setVisible={setIsOpenFieldMappingConfig}
          appId={appId!}
          appDataLinkConfigId={appDataLinkConfigId!}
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
              setSelectedApp(null);
              form.resetFields();
            }}
            block
          >
            Thêm ứng dụng
          </Button>
          <List
            style={{ marginTop: 16, maxHeight: 300, overflowY: "auto" }}
            bordered
            dataSource={ListAppDataLinkConfig?.listPayload || []}
            renderItem={(item) => (
              <List.Item
                style={{
                  cursor: "pointer",
                  background: selectedApp?.id === item?.targetApp?.id ? "#e6f7ff" : undefined,
                  display: "flex",
                  justifyContent: "space-between",
                  alignItems: "center"
                }}
                onClick={() => {
                  handleSelectApp(item.targetApp!);
                  setAppDataLinkConfigId(item.id);
                }}
                key={item.targetApp?.id}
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
                  title={item?.targetApp?.appName}
                >
                  {item?.targetApp?.appName?.length && item?.targetApp?.appName?.length > 30
                    ? item?.targetApp?.appName?.slice(0, 30) + "..."
                    : item?.targetApp?.appName}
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
                  <Popconfirm
                    title="Bạn có chắc chắn muốn xóa không?"
                    onConfirm={() => handleDeleteAppDataLinkConfig(item)}
                    okText="Xóa"
                    cancelText="Hủy"
                  >
                    <Button size="small" type="link" danger loading={LoadingDeleteAppDataLinkConfig}>
                      Xóa
                    </Button>
                  </Popconfirm>
                </span>
              </List.Item>
            )}
          />
        </Col>
        <Col span={18}>
          {selectedApp ? (
            <Card title={`Ứng dụng: ${selectedApp.appName}`}>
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

export const AutoDataLinkConfig = WithErrorBoundaryCustom(_AutoDataLinkConfig);
