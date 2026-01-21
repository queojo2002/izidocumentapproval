import { CheckOutlined, CloseOutlined, DeleteOutlined, DownloadOutlined, ReloadOutlined } from "@ant-design/icons";
import { Button, Col, Divider, Form, Popconfirm, Row, Space, Spin, Tag } from "antd";
import TextArea from "antd/es/input/TextArea";
import { ColumnType } from "antd/es/table";
import { Table, TableProps } from "antd/lib";
import dayjs from "dayjs";
import { useEffect, useState } from "react";
import {
  useDeleteAppFileMutation,
  useGetAppFileByAppQuery,
  useInsertAppFileMutation
} from "~/API/services/App.service";
import { useGetListUserQuery } from "~/API/services/UserApis.service";
import { AppFileDTO } from "~/models/AppFileDTO";
import { HandleError, normFile } from "~/package/admin/components";
import { CustomUploadFileDragAnyFile } from "~/package/admin/components/UploadService/CustomUploadFileDragAnyFile";

interface IProps {
  setVisible: (value: boolean) => void;
  appId: string;
  itemId: string;
}

export function AppFileDynamic(props: IProps) {
  const { setVisible, appId, itemId } = props;
  const [form] = Form.useForm();

  const [note, setNote] = useState<string>("");
  const [selectedRowKeys, setSelectedRowKeys] = useState<React.Key[]>([]);
  const [insertAppFile, { isLoading: isLoadingInsertAppFile }] = useInsertAppFileMutation();
  const [deleteAppFile, { isLoading: isLoadingDeleteAppFile }] = useDeleteAppFileMutation();

  const {
    data: ListAppFile,
    isLoading: isLoadingListAppFile,
    refetch: refetchListAppFile
  } = useGetAppFileByAppQuery(
    {
      pageSize: 0,
      pageNumber: 0,
      appId: appId,
      itemId: itemId
    },
    {
      skip: !appId || !itemId
    }
  );

  const { data: ListUser, isLoading: isLoadingListUser } = useGetListUserQuery({
    pageSize: 0,
    pageNumber: 0
  });

  const rowSelection = {
    selectedRowKeys,
    onChange: (selectedRowKeys: React.Key[]) => {
      setSelectedRowKeys(selectedRowKeys);
    }
  };

  const handleDelete = async (ids: string[]) => {
    try {
      const result = await deleteAppFile({ ids: ids }).unwrap();

      if (result.success) {
        setSelectedRowKeys([]);
        refetchListAppFile();
      }
    } catch (error: any) {
      await HandleError(error);
    }
  };

  const handleDownload = async (fileAttachments: string) => {
    try {
      const attachment = JSON.parse(fileAttachments);
      const url = attachment.url;
      const fileName = attachment.name || "downloaded_file";

      const response = await fetch(url, { mode: "cors" });
      if (!response.ok) throw new Error("Download failed");

      const blob = await response.blob();

      const link = document.createElement("a");
      link.href = window.URL.createObjectURL(blob);
      link.download = fileName;
      document.body.appendChild(link);
      link.click();
      document.body.removeChild(link);
      window.URL.revokeObjectURL(link.href);
    } catch (error: any) {
      await HandleError(error);
    }
  };

  const onFinish = async (values: any) => {
    try {
      let attachment = null;
      if (values?.attachment?.[0]?.originFileObj instanceof File && values?.attachment?.[0]?.response) {
        const { name } = values?.attachment?.[0]?.originFileObj;
        const { secure_url, asset_id } = values?.attachment?.[0]?.response;
        attachment = {
          name: name,
          url: secure_url,
          asset_id: asset_id?.toString() ?? null
        };
      }

      const result = await insertAppFile({
        AppFile: {
          appId: appId,
          itemId: itemId,
          note: values?.note,
          fileAttachments: JSON.stringify(attachment)
        }
      }).unwrap();

      if (result.success) {
        form.resetFields();
        setSelectedRowKeys([]);
        setNote("");
        refetchListAppFile();
      }
    } catch (error: any) {
      await HandleError(error);
    }
  };

  const columns: ColumnType<AppFileDTO>[] = [
    {
      title: "Tên tệp",
      dataIndex: "fileAttachments",
      key: "fileAttachments",
      width: 200,
      render: (text: string) => {
        const attachment = JSON.parse(text);
        if (attachment?.name) {
          return <Tag color="blue">{attachment.name}</Tag>;
        } else {
          return <Tag color="default">Không có tệp đính kèm</Tag>;
        }
      }
    },
    {
      title: "Mô tả",
      dataIndex: "note",
      key: "note",
      width: 200,
      render: (text: string) => {
        return text ? (text.toString().length > 40 ? text.toString().slice(0, 40) + "..." : text) : "";
      }
    },
    {
      title: "Người tạo",
      dataIndex: "createdBy",
      key: "createdBy",
      render: (text: string) => {
        const user = ListUser?.listPayload?.find((user: any) => user.id === text);
        return user?.fullName ?? "";
      }
    },
    {
      title: "Ngày tạo",
      dataIndex: "createdDate",
      key: "createdDate",
      render: (text: string) => {
        return text ? dayjs(text).format("DD/MM/YYYY HH:mm") : "";
      }
    },
    {
      title: "Ngày cập nhật",
      dataIndex: "updatedAt",
      key: "updatedAt",
      render: (text: string) => {
        return text ? dayjs(text).format("DD/MM/YYYY HH:mm") : "    ";
      }
    },
    {
      title: "Hành động",
      dataIndex: "action",
      key: "action",
      render: (text: string, record: any) => {
        return (
          <Space size={10}>
            <Button
              danger
              type="default"
              onClick={() => handleDelete([record.id])}
              icon={<DeleteOutlined />}
              loading={isLoadingDeleteAppFile}
            >
              Xóa
            </Button>
            <Button
              type="primary"
              onClick={() => handleDownload(record.fileAttachments)}
              icon={<DownloadOutlined />}
              hidden={!record.fileAttachments || record?.fileAttachments === "null"}
            >
              Tải xuống
            </Button>
          </Space>
        );
      }
    }
  ];

  const propsTable: TableProps<AppFileDTO> = {
    scroll: {
      x: "max-content"
    },
    rowSelection: {
      ...rowSelection,
      checkStrictly: true
    },
    bordered: true,
    rowKey: (record: any) => record.id,
    columns: columns.map((item) => ({
      ellipsis: true,
      align: "center",
      ...item
    })),
    dataSource: ListAppFile?.listPayload ?? [],
    pagination: false
  };

  useEffect(() => {
    if (appId && itemId) {
      form.resetFields();
      setNote("");
      setSelectedRowKeys([]);
    }
  }, [appId, itemId, form]);

  return (
    <Spin spinning={isLoadingListAppFile || isLoadingListUser}>
      <Form form={form} onFinish={onFinish}>
        <Row gutter={[16, 16]}>
          <Col span={24}>
            <Space style={{ marginBottom: 16 }}>
              <Popconfirm
                title="Bạn có chắc chắn không ?"
                okText="Có"
                cancelText="Không"
                disabled={!(selectedRowKeys.length > 0)}
                onConfirm={() => handleDelete(selectedRowKeys as string[])}
              >
                <Button
                  danger
                  type="primary"
                  disabled={!(selectedRowKeys.length > 0)}
                  icon={<DeleteOutlined />}
                  loading={isLoadingDeleteAppFile}
                >
                  Xóa {selectedRowKeys.length} mục
                </Button>
              </Popconfirm>
              <Button type="default" icon={<ReloadOutlined />} onClick={() => refetchListAppFile()}>
                Làm mới
              </Button>
            </Space>

            <Table {...propsTable} style={{ marginBottom: 16 }} />
          </Col>
          <Divider />
          <Col span={12}>
            <Form.Item
              name={"attachment"}
              getValueFromEvent={normFile}
              valuePropName="fileList"
              rules={[
                //{ required: true, message: "Vui lòng chọn tệp đính kèm" },
                {
                  validator: (_, value) => {
                    if (value && value.length > 0) {
                      const hasInvalid = value.some((item: any) => item.status !== "done");
                      if (hasInvalid) {
                        return Promise.reject(new Error("Có tệp chưa tải lên xong hoặc bị lỗi."));
                      }
                      return Promise.resolve();
                    }
                    return Promise.resolve();
                  }
                }
              ]}
            >
              <CustomUploadFileDragAnyFile multiple={false} />
            </Form.Item>
          </Col>
          <Col span={12}>
            <Form.Item name={"note"} rules={[{ required: true, message: "Vui lòng nhập mô tả" }]}>
              <TextArea
                rows={7}
                placeholder="Nhập mô tả vào đây"
                value={note}
                onChange={(e) => setNote(e.target.value)}
              />
            </Form.Item>
          </Col>
          <Divider />
          <Col span={24}>
            <Space style={{ float: "right" }}>
              <Button
                type="default"
                onClick={() => setVisible(false)}
                icon={<CloseOutlined />}
                loading={isLoadingInsertAppFile}
              >
                Hủy
              </Button>
              <Button type="primary" htmlType="submit" icon={<CheckOutlined />} loading={isLoadingInsertAppFile}>
                Xác nhận
              </Button>
            </Space>
          </Col>
        </Row>
      </Form>
    </Spin>
  );
}
