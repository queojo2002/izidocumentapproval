import { useGetListCategoryItemQuery } from "@API/services/CategoryItem.service";
import {
  GetFileDocument,
  useGetAllAttachmentFilesByIdDocumentQuery,
  useGetDocumentByIdQuery,
  useGetListAllDocumentQuery,
  useGetListDiscussionByIdDocumentQuery,
  useGetListLinkDocumentQuery,
  useGetListReceivingDepartmentDocumentQuery,
  useInsertDiscussionMutation,
  useInsertLinkDocumentMutation
} from "@API/services/Document.service";
import { useGetAllListDocumentInternalTextQuery } from "@API/services/DocumentsInternalText.service";
import { useGetListProfileQuery } from "@API/services/Profile.service";
import { useGetListUnitQuery } from "@API/services/UnitApis.service";
import { useGetListUserQuery } from "@API/services/UserApis.service";
import { EnvironmentOutlined, ReloadOutlined } from "@ant-design/icons";
import { Icon } from "@iconify/react";
import {
  Button,
  Card,
  Col,
  Divider,
  Form,
  Input,
  Row,
  Select,
  Space,
  Spin,
  Table,
  TableColumnsType,
  TableProps,
  Tabs,
  Tag,
  TreeSelect,
  Typography
} from "antd";
import dayjs from "dayjs";
import React, { useEffect, useState } from "react";
import { useTranslation } from "react-i18next";
import { useGetListByIdDocumentInternalQuery } from "~/API/services/TaskManagement.service";
import { AttachmentFileDTO } from "~/models/AttachmentFileDTO";
import { DiscussionDTO } from "~/models/discussionDTO";
import { DocumentDTO } from "~/models/documentDTO";
import { DocumentsInternalTextDTO } from "~/models/documentsInternalTextDTO";
import { LinkDocumentDTO } from "~/models/linkDocumentDTO";
import TaskManagement from "~/models/taskDTO";
import { UnitDTO } from "~/models/unitDto";
import { UserDTO } from "~/models/userDto";
import { HandleError, ModalContent } from "~/package/admin/components";
import { DrawerContent } from "~/package/admin/components/DrawerContent/DrawerContent";
import { DOCUMENT_TYPE } from "~/units/constants";
import { getProgressColor, getStatusColor, ProgressBar, TaskUserMappingsShow } from "../../task";
import { arrayToTree } from "../../unit";
import { renderTree } from "../../unit/components/renderTree";
const { Title, Text, Link } = Typography;

interface IProps {
  id?: string;
  setVisible: (v: boolean) => void;
}

export function LinkDocument(props: IProps) {
  const { id } = props;
  const { t } = useTranslation();
  const [form] = Form.useForm();
  const [formComment] = Form.useForm();
  const [formLink] = Form.useForm();
  const departmentId = Form.useWatch("departmentId", formComment);
  const [comments, setComments] = useState<DiscussionDTO[]>([]);
  const [listUnitTree, setListUnitTree] = useState<UnitDTO[]>([]);
  const [filteredUsers, setFilteredUsers] = useState<UserDTO[]>([]);
  const [openForwardModal, setOpenForwardModal] = useState(false);
  const [openLinkModal, setOpenLinkModal] = useState(false);
  const [canSubmit, setCanSubmit] = useState(false);
  const [selectedRowKeys, setSelectedRowKeys] = useState<React.Key[]>([]);
  const [document, setDocument] = useState<any | null>(null);
  const [receiveMethod, setReceiveMethod] = useState<string>("");
  const [documentId, setDocumentId] = useState<string>("");
  const [linkDocument, setLinkDocument] = useState<boolean>(false);

  const { data: ListProfile } = useGetListProfileQuery({ pageSize: 0, pageNumber: 0 });
  const { data: ListUser } = useGetListUserQuery({ pageSize: 0, pageNumber: 0 });
  const { data: ListUnit, isLoading: LoadingListUnit } = useGetListUnitQuery({ pageSize: 0, pageNumber: 0 });

  const { data: ListCategoryTextbook } = useGetListCategoryItemQuery({
    categoryId: "AB9E9B0F-2ED1-4B2D-87B1-9C1FD532F597"!
  });
  const { data: ListCategoryItem } = useGetListCategoryItemQuery({
    categoryId: "08BC8892-DF93-438F-9337-248BE955D6C5"!
  });
  const { data: ListCategoryDensity } = useGetListCategoryItemQuery({
    categoryId: "AAAEC441-54DF-4AB0-9519-90B5A75DA7B7"!
  });
  const { data: ListCategoryUrgency } = useGetListCategoryItemQuery({
    categoryId: "B3248242-4BD8-4CAA-92AA-3B613C8AA0B7"!
  });
  const { data: ListGetAllAttachmentFilesByIdDocument, isLoading: LoadingGetAllAttachmentFilesByIdDocument } =
    useGetAllAttachmentFilesByIdDocumentQuery({
      pageNumber: 0,
      pageSize: 0,
      idDocument: id!
    });

  const { data: ListDocument, isLoading: LoadingListDocument } = useGetListAllDocumentQuery({
    pageNumber: 0,
    pageSize: 0
  });

  const { data: ListDiscussionByIdDocument, isLoading: LoadingListDiscussionByIdDocument } =
    useGetListDiscussionByIdDocumentQuery({
      pageNumber: 0,
      pageSize: 0,
      idDocument: id!
    });
  const { data: ListReceivingDepartmentDocument } = useGetListReceivingDepartmentDocumentQuery({
    pageNumber: 0,
    pageSize: 0,
    idDocument: id!
  });

  const { data: ListAllDocumentInternalText, isLoading: LoadingListAllDocumentInternalText } =
    useGetAllListDocumentInternalTextQuery({
      pageNumber: 0,
      pageSize: 0
    });

  const { data: Document, isLoading: LoadingDocument } = useGetDocumentByIdQuery({
    id: id!
  });

  const { data: ListLinkDocument, isLoading: LoadingListLinkDocument } = useGetListLinkDocumentQuery({
    pageNumber: 0,
    pageSize: 0,
    idDocument: id!
  });

  const {
    data: ListTask,
    isLoading: LoadingListTask,
    refetch: refetchListTask
  } = useGetListByIdDocumentInternalQuery(
    {
      pageNumber: 0,
      pageSize: 0,
      idDocumentInternal: id!
    },
    {
      skip: !id
    }
  );

  const [insertDiscussion, { isLoading: LoadingInsertDiscussion }] = useInsertDiscussionMutation();
  const [insertDocumentForwarding, { isLoading: LoadingInsertDocumentForwarding }] = useInsertLinkDocumentMutation();
  const onSelectChange = (newSelectedRowKeys: React.Key[]) => {
    setSelectedRowKeys(newSelectedRowKeys);
  };
  const rowSelection = {
    selectedRowKeys,
    onChange: onSelectChange
  };
  const selectedUnits = ListReceivingDepartmentDocument?.listPayload?.map((x: any) => x.departmentId) || [];
  const unitNames =
    selectedUnits
      .map((id: string) => {
        const unit = ListUnit?.listPayload?.find((u: any) => u.id === id);
        return unit?.unitName;
      })
      .filter(Boolean) || [];

  const columns: TableColumnsType<AttachmentFileDTO> = [
    { title: "Tên tệp", dataIndex: "fileName", key: "fileName" },
    { title: "Đã tạo", dataIndex: "created", key: "created", render: (text) => dayjs(text).format("DD-MM-YYYY") },
    {
      title: "Chi tiết",
      key: "action",
      render: (_: any, record) => (
        <Button
          type="primary"
          size="small"
          href={GetFileDocument(record.id)}
          target="_blank"
          download={record.fileName}
          style={{ backgroundColor: "#1890ff", borderColor: "#1890ff" }}
        >
          Tải xuống
        </Button>
      )
    }
  ];

  const propsTable: TableProps<AttachmentFileDTO> = {
    scroll: {
      x: "max-content"
    },
    bordered: true,
    rowKey: (record: any) => record.id,
    columns: columns.map((item) => ({
      ellipsis: true,
      width: 150,
      ...item
    })),
    rowSelection: {
      ...rowSelection,
      checkStrictly: true
    },
    loading: LoadingGetAllAttachmentFilesByIdDocument,
    dataSource: ListGetAllAttachmentFilesByIdDocument?.listPayload,
    size: "middle",
    pagination: {
      total: ListGetAllAttachmentFilesByIdDocument?.totalElement,
      pageSize: 10,
      showSizeChanger: false,
      showTotal: (total: any, range: any) => `${range[0]}-${range[1]} of ${total} items`
    }
  };

  const onFinish = async (values: DiscussionDTO) => {
    values.idDocument = id ?? "";
    try {
      const result = await insertDiscussion(values as any).unwrap();
      if (result.success) {
        setComments((prev) => [...prev, { ...values, id: result.payload?.id, created: new Date() }]);
        form.resetFields();
      }
    } catch (e: any) {
      await HandleError(e);
    }
  };

  const onValuesChange = (changedValues: any, allValues: any) => {
    setCanSubmit(!!allValues.message && allValues.message.trim() !== "");
  };

  const handleForwardDocument = async (values: LinkDocumentDTO) => {
    values.documentId = id ?? "";
    try {
      const res = await insertDocumentForwarding(values).unwrap();

      if (res.success) {
        formComment.resetFields();
        setOpenLinkModal(false);
      }
    } catch (error: any) {
      await HandleError(error);
    }
  };

  const renderCellTask = React.useCallback(
    (task: TaskManagement, columnKey: React.Key) => {
      const cellValue = task[columnKey as keyof TaskManagement];

      switch (columnKey) {
        case "name":
          return (
            <Button
              style={{
                marginLeft: 15
              }}
              type="link"
              className="flex cursor-pointer items-center"
            >
              {task.parentTaskId == null ? (
                <Icon
                  icon="solar:suitcase-linear"
                  height={20}
                  width={20}
                  color={getProgressColor(task.modified, task.toDate, task.status, "I")}
                  className="text-gray-500"
                />
              ) : task.type === 1 ? (
                <Icon
                  icon="solar:checklist-minimalistic-outline"
                  height={20}
                  width={20}
                  color={getProgressColor(task.modified, task.toDate, task.status, "I")}
                  className="text-gray-500"
                />
              ) : (
                <Icon
                  icon="solar:clipboard-text-linear"
                  height={20}
                  width={20}
                  color={getProgressColor(task.modified, task.toDate, task.status, "I")}
                  className="text-gray-500"
                />
              )}
              <span className="ml-2">{task.name}</span>
            </Button>
          );
        case "status":
          return (
            <Button type="link" className="cursor-pointer">
              <Tag
                color={getStatusColor(task.modified, task.toDate, task.status)}
                key={task.status}
                style={{
                  textTransform: "uppercase",
                  fontWeight: "bold",
                  width: "100px",
                  textAlign: "center"
                }}
              >
                {t(`Task.${task.status}`)}
              </Tag>
            </Button>
          );
        case "range_date":
          return (
            <span>{`${dayjs(task.fromDate).format("DD/MM/YYYY")} - ${dayjs(task.toDate).format("DD/MM/YYYY")}`}</span>
          );
        case "taskDepartmentMappings":
          return <TaskUserMappingsShow mappings={task.taskDepartmentMappings} size="medium" />;
        case "percentCompleted":
          return (
            <div className="cursor-pointer">
              <ProgressBar
                progress={task.percentCompleted}
                progressText={task.percentCompleted ? task.percentCompleted.toString() + "%" : "0%"}
                color={getProgressColor(task.modified, task.toDate, task.status, "C")}
                borderColor={getProgressColor(task.modified, task.toDate, task.status, "B")}
              />
            </div>
          );
        default:
          return (
            <Button type="link" className="cursor-pointer">
              {cellValue}
            </Button>
          );
      }
    },
    [ListTask?.listPayload]
  );

  const onLoadData = async (expanded: any, record: any) => {
    if (expanded && record.children.length === 0) {
      try {
        //setTasksTest((prevTasks) => updateTreeData(prevTasks, record.id, mockData));
      } catch (error) {
        console.error("Error fetching child tasks:", error);
      }
    }
  };

  const headerColumns: TableColumnsType<TaskManagement> = [
    {
      title: t("Task.name"),
      key: "name",
      dataIndex: "name",
      width: "20%",
      align: "left",
      render: (text, record) => renderCellTask(record, "name"),
      fixed: "left"
    },
    {
      title: t("Task.status"),
      key: "status",
      dataIndex: "status",
      width: 100,
      align: "center",
      className: "text-center",
      render: (text, record) => renderCellTask(record, "status")
    },
    {
      title: t("Task.range_date"),
      key: "range_date",
      dataIndex: "range_date",
      width: 150,
      className: "text-left",
      align: "center",
      render: (text, record) => renderCellTask(record, "range_date")
    },
    {
      title: t("Task.users_intask"),
      key: "taskDepartmentMappings",
      width: 200,
      dataIndex: "taskDepartmentMappings",
      render: (text, record) => renderCellTask(record, "taskDepartmentMappings")
    },
    {
      title: t("Task.percentCompleted"),
      key: "percentCompleted",
      dataIndex: "percentCompleted",
      width: "250px",
      render: (text, record) => renderCellTask(record, "percentCompleted")
    }
  ];

  const propsTableTask: TableProps<TaskManagement> = {
    rowKey: (record) => record.id,
    scroll: { x: "max-content" },
    columns: headerColumns,
    dataSource: ListTask?.listPayload,
    expandable: {
      onExpand: (expanded, record) => onLoadData(expanded, record),
      defaultExpandedRowKeys: ["0"]
    },
    onRow: (record) => ({
      onDoubleClick: () => {
        //setIsOpenTaskDetailsModal(true);
      }
    }),
    loading: LoadingListTask,
    pagination: false,
    bordered: true,
    sticky: { offsetHeader: 0 },
    showSorterTooltip: false,
    size: "middle"
  };

  useEffect(() => {
    if (ListUnit?.listPayload) {
      setListUnitTree(arrayToTree(ListUnit.listPayload));
    }
  }, [ListUnit]);

  useEffect(() => {
    if (departmentId) {
      const users = ListUser?.listPayload?.filter((u: UserDTO) => u.unitId === departmentId);
      setFilteredUsers(users || []);
      form.setFieldsValue({ userId: undefined });
    } else {
      setFilteredUsers([]);
      form.setFieldsValue({ userId: undefined });
    }
  }, [departmentId, ListUser, form]);

  useEffect(() => {
    if (Document) {
      setDocument(Document.payload);
      setReceiveMethod(
        [
          (Document?.payload as any)?.isDirect ? "Trực tiếp" : "",
          (Document?.payload as any)?.isEmail ? "Email" : "",
          (Document?.payload as any)?.isFax ? "Fax" : "",
          (Document?.payload as any)?.isPostOffice ? "Bưu điện" : ""
        ]
          .filter(Boolean)
          .join(", ")
      );
    }
  }, [Document]);

  return (
    <Spin
      spinning={
        LoadingListDiscussionByIdDocument ||
        LoadingListDocument ||
        LoadingDocument ||
        LoadingListUnit ||
        LoadingListLinkDocument ||
        LoadingListAllDocumentInternalText
      }
    >
      <ModalContent
        visible={openForwardModal}
        setVisible={setOpenForwardModal}
        title="Chuyển tiếp tài liệu"
        width="500px"
      >
        <Form form={formComment} layout="vertical" onFinish={handleForwardDocument}>
          <Form.Item
            name="departmentId"
            label="Phòng ban"
            rules={[{ required: true, message: "Vui lòng chọn phòng ban!" }]}
          >
            <TreeSelect
              placeholder="Chọn phòng ban "
              loading={LoadingListUnit}
              showSearch
              treeNodeFilterProp="title"
              treeLine
              treeData={renderTree(listUnitTree)}
              allowClear
            />
          </Form.Item>

          <Form.Item
            name="modifiedById"
            label="Người xử lý"
            rules={[{ required: true, message: "Vui lòng chọn người xử lý!" }]}
          >
            <Select placeholder="Chọn người xử lý" disabled={!departmentId}>
              {filteredUsers.map((p: UserDTO) => (
                <Select.Option key={p.id} value={p.id}>
                  {p.fullName}
                </Select.Option>
              ))}
            </Select>
          </Form.Item>

          <Form.Item style={{ textAlign: "right" }}>
            <Space>
              <Button onClick={() => setOpenForwardModal(false)}>Hủy</Button>
              <Button type="primary" htmlType="submit" loading={LoadingInsertDocumentForwarding}>
                Chuyển tiếp
              </Button>
            </Space>
          </Form.Item>
        </Form>
      </ModalContent>

      <DrawerContent
        title={"Liên kết tài liệu"}
        open={linkDocument}
        onClose={() => setLinkDocument(false)}
        width={"100%"}
      >
        <LinkDocument setVisible={setLinkDocument} id={documentId} />
      </DrawerContent>

      <ModalContent visible={openLinkModal} setVisible={setOpenLinkModal} title="Liên kết tài liệu" width="500px">
        <Form form={formLink} layout="vertical" onFinish={handleForwardDocument}>
          <Form.Item
            name="referenceDocumentIds"
            label="Tài liệu liên kết"
            rules={[{ required: true, message: "Vui lòng chọn tài liệu liên kết!" }]}
          >
            <Select
              mode="multiple"
              placeholder="Chọn tài liệu liên kết"
              loading={LoadingListDocument || LoadingListAllDocumentInternalText}
              showSearch
              optionFilterProp="children"
              allowClear
            >
              {ListAllDocumentInternalText?.listPayload
                ?.filter((p: DocumentsInternalTextDTO) => p.id !== id)
                ?.map((p: DocumentsInternalTextDTO) => (
                  <Select.Option key={`internal-${p.id}`} value={p.id}>
                    {p.referenceNumber}
                  </Select.Option>
                ))}

              {ListDocument?.listPayload
                ?.filter((p: DocumentDTO) => p.id !== id)
                ?.map((p: DocumentDTO) => (
                  <Select.Option key={`doc-${p.id}`} value={p.id}>
                    {p.referenceNumber}
                  </Select.Option>
                ))}
            </Select>
          </Form.Item>
          <Form.Item style={{ textAlign: "right" }}>
            <Space>
              <Button onClick={() => setOpenLinkModal(false)}>Hủy</Button>
              <Button type="primary" htmlType="submit">
                Liên kết
              </Button>
            </Space>
          </Form.Item>
        </Form>
      </ModalContent>

      <div style={{ padding: 16 }}>
        <div style={{ display: "flex", justifyContent: "space-between", marginBottom: 16 }}>
          <Title level={5} style={{ margin: 0, marginLeft: 24 }}>
            {document?.description}
          </Title>
        </div>

        <Card bordered style={{ borderRadius: 8 }}>
          <Row gutter={32}>
            {/* Cột trái */}
            <Col span={12}>
              <Space direction="vertical" size="small">
                <Text>
                  <strong>Từ:</strong> <Link>{document?.sendingDepartmentName}</Link>
                </Text>
                <Text>
                  <strong>Ngày văn bản:</strong> {dayjs(document?.documentDate).format("DD-MM-YYYY")}
                </Text>
                <Text>
                  <strong>Số tham chiếu:</strong> {document?.referenceNumber}
                </Text>
                <Text>
                  <strong>Ngày đến:</strong> {dayjs(document?.arrivalDate).format("DD-MM-YYYY")}
                </Text>
                <Text>
                  <strong>Số đến:</strong> {document?.arrivalNumber}
                </Text>
                <Text>
                  <strong>Sổ đăng ký:</strong>{" "}
                  {ListCategoryTextbook?.listPayload?.find((x) => x.id === document?.registryId)?.name}
                </Text>
                <Text>
                  <strong>Loại văn bản:</strong>{" "}
                  {ListCategoryItem?.listPayload?.find((x) => x.id === document?.documentTypeId)?.name}
                </Text>
                <Text>
                  <strong>Hình thức nhận:</strong> {receiveMethod || ""}
                </Text>
              </Space>
            </Col>

            {/* Cột phải */}
            <Col span={12}>
              <Space direction="vertical" size="small">
                <Text>
                  <strong>Hồ sơ:</strong> {ListProfile?.listPayload?.find((x) => x.id === document?.profileId)?.name}
                </Text>
                <Text>
                  <strong>Mức độ bảo mật:</strong>{" "}
                  {ListCategoryDensity?.listPayload?.find((x) => x.id === document?.securityLevelId)?.name}
                </Text>
                <Text>
                  <strong>Bản bộ:</strong> {document?.banBo}
                </Text>
                <Text>
                  <strong>Số trang:</strong> {document?.pageCount}
                </Text>
                <Text>
                  <strong>Mức độ khẩn cấp:</strong>{" "}
                  {ListCategoryUrgency?.listPayload?.find((x) => x.id === document?.urgencyLevelId)?.name}
                </Text>
                <Text>
                  <strong>Trạng thái:</strong>{" "}
                  <Tag color={"yellow"} style={{ marginLeft: 8 }}>
                    {document?.workflowInstances?.nameStatus}
                  </Tag>
                </Text>
                <Text>
                  <strong>Tạo bởi:</strong> {document?.createdByFullName}
                </Text>
                <Space>
                  <strong>Danh sách tài liệu liên kết:</strong>{" "}
                  {(() => {
                    if (!ListLinkDocument?.listPayload || ListLinkDocument?.listPayload.length === 0) {
                      return (
                        <Button size="small" onClick={() => setOpenLinkModal(true)}>
                          Liên kết tài liệu
                        </Button>
                      );
                    }

                    const firstItem = ListLinkDocument.listPayload[0];

                    let ids: string[] = [];
                    if (Array.isArray(firstItem.referenceDocumentIds)) {
                      ids = firstItem.referenceDocumentIds;
                    } else if (typeof firstItem.referenceDocumentIds === "string") {
                      try {
                        ids = JSON.parse(firstItem.referenceDocumentIds);
                      } catch {
                        ids = [];
                      }
                    }

                    return (
                      <>
                        {ids.map((id, idx) => {
                          const doc =
                            ListDocument?.listPayload?.find((p: any) => p.id === id) ||
                            ListAllDocumentInternalText?.listPayload?.find((p: any) => p.id === id);

                          return (
                            <span key={id}>
                              <Button
                                type="link"
                                onClick={() => {
                                  setDocumentId(id);
                                  setLinkDocument(true);
                                }}
                              >
                                {doc ? doc.referenceNumber : id}
                              </Button>
                              {idx < ids.length - 1 && ", "}
                            </span>
                          );
                        })}
                      </>
                    );
                  })()}
                </Space>
              </Space>
            </Col>
          </Row>

          <Divider />

          {/* Danh sách tệp đính kèm */}
          <Spin spinning={LoadingGetAllAttachmentFilesByIdDocument}>
            <Title level={5}>Tệp đính kèm</Title>
            <Table style={{ marginTop: 8 }} {...propsTable} />
          </Spin>
          <Divider />

          {/* Tabs */}
          <Tabs
            defaultActiveKey="1"
            items={[
              {
                key: "1",
                label: "Kiểm toán",
                children: (
                  <div>
                    {document?.workflowHistories?.length > 0 && (
                      <div>
                        {document.workflowHistories.map((history: any, index: any) => (
                          <div
                            key={history.id || index}
                            style={{
                              display: "flex",
                              alignItems: "flex-start",
                              padding: "8px",
                              borderBottom: "1px solid #eee",
                              justifyContent: "space-between"
                            }}
                          >
                            <div style={{ display: "flex", gap: 8 }}>
                              <div style={{ fontSize: 12, color: "#888", minWidth: 120 }}>
                                {dayjs(history.createdDate).format("DD/MM/YYYY HH:mm:ss")}
                              </div>
                              <div>
                                <div
                                  style={{
                                    width: 32,
                                    height: 32,
                                    borderRadius: "50%",
                                    backgroundColor: "#ccc",
                                    display: "flex",
                                    alignItems: "center",
                                    justifyContent: "center",
                                    marginBottom: 4
                                  }}
                                >
                                  <span style={{ color: "#fff" }}>
                                    {ListUser?.listPayload?.find((x) => x.id === history.idUser)?.fullName?.charAt(0) ??
                                      "?"}
                                  </span>
                                </div>
                              </div>
                              <div>
                                <div style={{ fontWeight: "bold" }}>
                                  {ListUser?.listPayload?.find((x) => x.id === history.idUser)?.fullName || "Không rõ"}
                                </div>
                                <div>
                                  {history.message
                                    ? history.message.length > 100
                                      ? history.message.substring(0, 100) + "..."
                                      : history.message
                                    : ""}
                                </div>
                              </div>
                            </div>
                            <div style={{ fontSize: 12, color: "#a15d00" }}>{history.action}</div>
                          </div>
                        ))}
                      </div>
                    )}
                  </div>
                )
              },
              {
                key: "2",
                label: "Đến",
                children: (
                  <Card>
                    <div style={{ display: "flex", justifyContent: "space-between", alignItems: "center" }}>
                      <Text strong>
                        <EnvironmentOutlined style={{ color: "#1890ff", marginRight: 6 }} />
                        {unitNames.length > 0 ? unitNames.join(", ") : "Không có đơn vị"}
                      </Text>
                    </div>
                    <div style={{ textAlign: "right", marginTop: 8 }}>
                      <Text type="secondary">
                        Gửi bởi: {ListUser?.listPayload?.find((x) => x.id === document?.createdById)?.fullName} <br />
                      </Text>
                    </div>
                  </Card>
                )
              },
              {
                key: "3",
                label: "Ý kiến",
                children: (
                  <div>
                    <div>
                      {(ListDiscussionByIdDocument?.listPayload?.length
                        ? ListDiscussionByIdDocument.listPayload
                        : comments
                      ).map((c: any, index: number) => (
                        <div key={c.id ?? index} style={{ padding: 8, borderBottom: "1px solid #eee" }}>
                          <div>
                            <b>{c.createdByFullName ?? "Bạn"}</b>
                          </div>
                          <div>{c.message}</div>
                          <div style={{ fontSize: "12px", color: "#888" }}>{dayjs(c.created).format("DD-MM-YYYY")}</div>
                        </div>
                      ))}
                    </div>
                    <Form form={form} onFinish={onFinish} onValuesChange={onValuesChange}>
                      <Form.Item name="message">
                        <Input.TextArea rows={3} placeholder="Viết một ý kiến" />
                      </Form.Item>
                      <Form.Item>
                        <Button
                          type="primary"
                          htmlType="submit"
                          disabled={!canSubmit}
                          loading={LoadingInsertDiscussion}
                        >
                          Đăng bình luận
                        </Button>
                      </Form.Item>
                    </Form>
                  </div>
                )
              },
              ...(document?.type === DOCUMENT_TYPE.INTERNAL
                ? [
                    {
                      key: "4",
                      label: "Công việc",
                      children: (
                        <div>
                          <Button
                            icon={<ReloadOutlined />}
                            style={{ marginBottom: 12 }}
                            onClick={() => refetchListTask()}
                          >
                            Tải lại
                          </Button>
                          <Table {...propsTableTask} />
                        </div>
                      )
                    }
                  ]
                : [])
            ]}
          />
        </Card>
      </div>
    </Spin>
  );
}
