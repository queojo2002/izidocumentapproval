import { HandleError, ModalContent } from "@admin/components";
import { DeleteOutlined, DownloadOutlined, EditOutlined, EyeOutlined, PlusCircleOutlined } from "@ant-design/icons";
import {
  useDeleteDocumentTemplateDataMutation,
  useGetDocumentStorageStatisticsQuery,
  useGetListDocumentTemplateDataQuery
} from "@API/services/DocumentTemplateData.service";
import { Icon } from "@iconify/react";
import { Button, Card, Col, Divider, Popconfirm, Row, Space, Spin, Table, TableProps, Tooltip, Typography } from "antd";
import Search from "antd/es/input/Search";
import { ColumnsType, FilterValue } from "antd/lib/table/interface";
import dayjs from "dayjs";
import React, { useState } from "react";
import { useTranslation } from "react-i18next";
import { useGetUserQuery } from "~/API/services/UserApis.service";
import { AttachmentFileDTO } from "~/models/AttachmentFileDTO";
import { DocumentTemplateDataDTO } from "~/models/documentTemplateDataDTO";
import WithErrorBoundaryCustom from "~/units/errorBounDary/WithErrorBoundaryCustom";
import { handleDownloadDocumentFile } from "../../document/components/DownloadFile";
import { NewAndUpdateDocumentTemplate } from "../components/NewAndUpdateDocumentTemplate";

const _DocumentTemplate = () => {
  const { t } = useTranslation();
  const [isOpenModal, setIsOpenModal] = useState<boolean>(false);
  const [id, setId] = useState<string | undefined>(undefined);
  const [selectedRowKeys, setSelectedRowKeys] = useState<React.Key[]>([]);
  const [filteredInfo, setFilteredInfo] = useState<Record<string, FilterValue | null>>({});
  const [isPreviewLoading, setIsPreviewLoading] = useState(false);

  const { data: ListDocumentTemplate, isLoading: LoadingListDocumentTemplate } = useGetListDocumentTemplateDataQuery({
    pageSize: 0,
    pageNumber: 0
  });

  const {
    data: DocumentStorageStatistics,
    isLoading: LoadingDocumentStorageStatistics,
    refetch: refetchDocumentStorageStatistics,
    isFetching: isFetchingDocumentStorageStatistics
  } = useGetDocumentStorageStatisticsQuery();

  const [deleteListDocumentTemplate, { isLoading: isLoadingDeleteListDocumentTemplate }] =
    useDeleteDocumentTemplateDataMutation();

  const { data: User } = useGetUserQuery({ fetch: true });
  const handleChange: TableProps<DocumentTemplateDataDTO>["onChange"] = (pagination, filters) => {
    setFilteredInfo(filters);
  };
  const onSelectChange = (newSelectedRowKeys: React.Key[]) => {
    setSelectedRowKeys(newSelectedRowKeys);
  };
  const rowSelection = {
    selectedRowKeys,
    onChange: onSelectChange
  };

  const columns: ColumnsType<DocumentTemplateDataDTO> = [
    {
      title: t("Document-Storage-Statistics.name"),
      dataIndex: "name",
      key: "name",
      align: "left",
      render: (text) => (
        <Tooltip title={text}>
          <span>{text ? (text.length > 50 ? text.slice(0, 50) + "..." : text) : ""}</span>
        </Tooltip>
      )
    },
    {
      title: "Tên tệp",
      dataIndex: "attachmentFile",
      key: "attachmentFile",
      align: "left",
      render: (record) => <Typography.Text>{record?.fileDisplayName ?? ""}</Typography.Text>
    },
    {
      title: "Loại",
      dataIndex: "type",
      key: "type",
      align: "left",
      render: (type) => <Typography.Text>{type ? t(`Document-Storage-Statistics.${type}`) : ""}</Typography.Text>
    },
    // {
    //   title: "Kích thước",
    //   dataIndex: "attachmentFile",
    //   key: "attachmentFile",
    //   align: "left",
    //   render: (record) => <Typography.Text>{record?.size ? (record?.size / 1000).toFixed(0) : ""} MB</Typography.Text>
    // },
    {
      title: "Mô tả ",
      dataIndex: "description",
      key: "description",
      align: "left"
    },
    {
      title: "Ngày tạo",
      dataIndex: "created",
      key: "created",
      align: "center",
      render: (text) => dayjs(text).format("DD-MM-YYYY HH:mm")
    },
    {
      title: "Ngày sửa",
      dataIndex: "modified",
      key: "modified",
      align: "center",
      filters: ListDocumentTemplate?.listPayload?.map((item) => {
        const d = item.created ? dayjs(item.created).format("DD-MM-YYYY HH:mm") : "";
        return { text: d, value: d };
      }),
      filteredValue: filteredInfo?.created || null,
      filterSearch: true,
      onFilter: (value: any, record) => (record?.created || "").toString().startsWith(value),
      render: (text) => (text ? dayjs(text).format("DD-MM-YYYY HH:mm") : "")
    },
    {
      title: "Hiệu chỉnh",
      dataIndex: "Action",
      key: "Action",
      fixed: "right",
      width: "15%",
      align: "center",
      render: (_, record) => (
        <Space>
          {User?.payload?.isAdmin && (
            <Tooltip title="Chỉnh sửa">
              <Button
                type="primary"
                onClick={() => {
                  setId(record?.id);
                  setIsOpenModal(true);
                }}
                icon={<EditOutlined style={{ paddingLeft: 5, paddingTop: 5 }} />}
              />
            </Tooltip>
          )}
          <Tooltip title="Xem tài liệu mẫu">
            <Button
              style={{ backgroundColor: "#e6f7ff", color: "#1890ff", border: "1px solid #1890ff" }}
              onClick={() => handlePreviewFile(record?.attachmentFile)}
              icon={<EyeOutlined style={{ paddingLeft: 5, paddingTop: 5 }} />}
            />
          </Tooltip>
          <Tooltip title="Tải xuống">
            <Button
              style={{ backgroundColor: "#fffbe6", color: "#faad14", border: "1px solid #faad14" }}
              onClick={() =>
                handleDownloadDocumentFile(record?.attachmentFile?.id, record?.attachmentFile?.fileDisplayName ?? "")
              }
              icon={<DownloadOutlined style={{ paddingLeft: 5, paddingTop: 5 }} />}
            />
          </Tooltip>
        </Space>
      )
    }
  ];

  const propsTable: TableProps<DocumentTemplateDataDTO> = {
    scroll: {
      x: "max-content"
    },
    bordered: true,
    rowKey: (record) => record?.id,
    columns: columns.map((item) => ({
      ellipsis: true,
      width: 150,
      ...item
    })),
    rowSelection: rowSelection,
    dataSource: ListDocumentTemplate?.listPayload,
    onChange: handleChange,
    loading: LoadingListDocumentTemplate,
    pagination: {
      total: ListDocumentTemplate?.totalElement,
      pageSize: 10,
      showSizeChanger: false,
      showTotal: (total, range) => `${range[0]}-${range[1]} of ${total} items`
    },
    size: "middle"
  };

  const handlePreviewFile = async (file: AttachmentFileDTO) => {
    setIsPreviewLoading(true);
    const ext = file.fileUniqueName?.split(".").pop()?.toLowerCase() ?? "";
    try {
      if (["doc", "docx", "xls", "xlsx"].includes(ext) && file?.linkDownload) {
        window.open(
          `https://view.officeapps.live.com/op/view.aspx?src=${encodeURIComponent(file?.linkDownload ?? "")}`,
          "_blank"
        );
      } else {
        window.open(file?.linkDownload ?? "", "_blank");
      }
    } catch (error: any) {
      await HandleError(error);
    } finally {
      setIsPreviewLoading(false);
    }
  };

  return (
    <Spin
      spinning={
        LoadingListDocumentTemplate ||
        isLoadingDeleteListDocumentTemplate ||
        isPreviewLoading ||
        LoadingDocumentStorageStatistics ||
        isFetchingDocumentStorageStatistics
      }
    >
      <ModalContent
        visible={isOpenModal}
        setVisible={setIsOpenModal}
        title={id ? "Chỉnh sửa" : "Thêm mới"}
        width={"600px"}
      >
        <NewAndUpdateDocumentTemplate
          setVisible={setIsOpenModal}
          id={id}
          refetchDocumentStorageStatistics={refetchDocumentStorageStatistics}
        />
      </ModalContent>

      <Row gutter={[24, 16]}>
        <Col xs={24} sm={24} md={24} lg={24} xl={24} className="mb-24">
          <Typography.Title level={2}>Tài liệu mẫu</Typography.Title>
          <Divider />

          <Card bordered={false} className="criclebox">
            <Row align="middle" justify="space-between" gutter={[16, 16]} style={{ marginBottom: 16 }}>
              <Col xs={24} sm={24} md={12} lg={6}>
                <Typography.Title level={3} style={{ margin: 0, fontSize: 20 }}>
                  Thống kê tài liệu mẫu
                </Typography.Title>
              </Col>

              <Col xs={24} sm={24} md={12} lg={12}>
                <Row gutter={[16, 16]} justify="end">
                  {/* Tổng dung lượng */}
                  <Col xs={24} sm={12} md={12} lg={8}>
                    <div style={{ textAlign: "right" }}>
                      <Typography.Text strong>{t("Document-Storage-Statistics.total-size")}:</Typography.Text>
                      <div>{DocumentStorageStatistics?.payload?.totalDriveSizeGB?.toFixed(2) || 0} GB</div>
                    </div>
                  </Col>

                  {/* Dung lượng còn trống */}
                  <Col xs={24} sm={12} md={12} lg={8}>
                    <div style={{ textAlign: "right" }}>
                      <Typography.Text strong>{t("Document-Storage-Statistics.free-size")}:</Typography.Text>
                      <div>{DocumentStorageStatistics?.payload?.freeDriveSizeGB?.toFixed(2) || 0} GB</div>
                    </div>
                  </Col>

                  {/* Dung lượng đã sử dụng */}
                  <Col xs={24} sm={12} md={12} lg={8}>
                    <div style={{ textAlign: "right" }}>
                      <Typography.Text strong>{t("Document-Storage-Statistics.used-size")}:</Typography.Text>
                      <div>
                        {DocumentStorageStatistics?.payload?.types
                          ?.reduce((sum: number, item: any) => sum + item.totalSize, 0)
                          ?.toFixed(2) || 0}{" "}
                        GB
                      </div>
                    </div>
                  </Col>
                </Row>
              </Col>
            </Row>

            <Divider />

            <Row gutter={[16, 16]}>
              {DocumentStorageStatistics?.payload?.types?.map((item: any) => (
                <Col xs={24} sm={24} md={12} lg={8} xl={8}>
                  <Card>
                    <div style={{ display: "flex", justifyContent: "space-between", alignItems: "center" }}>
                      <div style={{ display: "flex", alignItems: "center", gap: 8 }}>
                        <div
                          style={{
                            backgroundColor: item.color,
                            justifyContent: "center",
                            alignItems: "center",
                            padding: 6,
                            borderRadius: 4
                          }}
                        >
                          <Icon icon={item.icon} fontSize={24} color="white" style={{ paddingTop: 6 }} />
                        </div>
                        <div style={{ textAlign: "left", display: "flex", flexDirection: "column", gap: 4 }}>
                          <Typography.Text style={{ fontWeight: "bold" }}>
                            {t(`Document-Storage-Statistics.${item.label}`)}
                          </Typography.Text>
                          <div>
                            {item.usedPercentage}% {t("Document-Storage-Statistics.used-percentage")}
                          </div>
                        </div>
                      </div>
                      <div style={{ textAlign: "right" }}>
                        <div>
                          {item.totalFiles} {t("Document-Storage-Statistics.file")}
                        </div>
                        <div>{item.totalSize} GB</div>
                      </div>
                    </div>
                  </Card>
                </Col>
              ))}
            </Row>
          </Card>
        </Col>

        <Col xs={24} sm={24} md={24} lg={24} xl={24} className="mb-24">
          <Card bordered={false} className="criclebox">
            <Row align="middle" justify="space-between" gutter={[16, 16]} style={{ marginBottom: 16 }}>
              <Col xs={24} sm={24} md={12} lg={6}>
                <Typography.Title level={3} style={{ margin: 0, fontSize: 20 }}>
                  Danh sách tài liệu mẫu
                </Typography.Title>
              </Col>

              <Row gutter={[8, 8]} justify="end">
                <Col xs={24} sm={24} md={12} lg={12}>
                  <Search placeholder="Tìm kiếm" size="large" enterButton style={{ width: "100%" }} />
                </Col>

                <Col xs={24} sm={24} md={6} lg={6}>
                  <Button
                    disabled={!User?.payload?.isAdmin}
                    type="primary"
                    icon={<PlusCircleOutlined />}
                    onClick={() => setIsOpenModal(true)}
                    style={{ width: "100%" }}
                  >
                    Tải lên
                  </Button>
                </Col>

                <Col xs={24} sm={24} md={6} lg={6}>
                  {User?.payload?.isAdmin && (
                    <Popconfirm
                      title="Bạn có chắc chắn không ?"
                      okText="Có"
                      cancelText="Không"
                      disabled={!(selectedRowKeys.length > 0)}
                      onConfirm={async () => {
                        try {
                          const result = await deleteListDocumentTemplate({
                            ids: selectedRowKeys as string[]
                          }).unwrap();
                          if (result.success) return setSelectedRowKeys([]);
                        } catch (e: any) {
                          await HandleError(e);
                        } finally {
                          await refetchDocumentStorageStatistics();
                        }
                      }}
                    >
                      <Button
                        danger
                        type="primary"
                        loading={isLoadingDeleteListDocumentTemplate}
                        disabled={
                          !(selectedRowKeys.length > 0) ||
                          !User?.payload?.roleList?.some((item) => item.isAdmin === true)
                        }
                        icon={<DeleteOutlined />}
                      >
                        Xóa {selectedRowKeys.length} mục
                      </Button>
                    </Popconfirm>
                  )}
                </Col>
              </Row>
            </Row>
            <Divider />
            <Table {...propsTable} />
          </Card>
        </Col>
      </Row>
    </Spin>
  );
};
export const DocumentTemplate = WithErrorBoundaryCustom(_DocumentTemplate);
