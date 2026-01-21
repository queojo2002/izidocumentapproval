import { CloseOutlined, EditOutlined, PlusOutlined, UploadOutlined } from "@ant-design/icons";
import {
  Button,
  Col,
  DatePicker,
  Divider,
  Form,
  Input,
  InputNumber,
  Modal,
  Radio,
  Row,
  Select,
  Space,
  Spin,
  Upload,
  message
} from "antd";
import dayjs from "dayjs";
import { useEffect, useState } from "react";
import { useTranslation } from "react-i18next";
import { useGetListCategoryItemQuery } from "~/API/services/CategoryItem.service";
import {
  useAssignTaskManagementMutation,
  useGetTaskManagementByIdQuery,
  useInsertTaskManagementMutation,
  useLazyGetHistoryTaskManagementQuery,
  useUpdateTaskManagementMutation
} from "~/API/services/TaskManagement.service";
import { useGetListUserQuery } from "~/API/services/UserApis.service";
import { useAttachmentActions } from "~/hooks/useAttachmentActions";
import { CategoryItemDTO } from "~/models/CategoryItemDTO";
import TaskManagement, { TaskDepartmentMapping } from "~/models/taskDTO";
import { UserDTO } from "~/models/userDto";
import { HandleError } from "~/package/admin/components";
import CONSTANTS, { TYPE_ACTION_TASK } from "~/units/constants";
import WithErrorBoundaryCustom from "~/units/errorBounDary/WithErrorBoundaryCustom";
import { mapAttachmentToUploadFile, uploadFiles } from "~/units/helpers";

interface IProps {
  setVisible: (value: boolean) => void;
  id?: string;
  currentUser: UserDTO | null;
  refetch: () => void;
  type: string;
  setSelectedTask: (task: TaskManagement | null) => void;
  typeActionTask: string;
  documentId?: string;
  documentInternalTextId?: string;
  appId?: string;
  itemId?: string;
  documentInternalText?: any;
}

function _NewAndUpdateTask(props: IProps) {
  const {
    id,
    setVisible,
    currentUser,
    refetch,
    type,
    setSelectedTask,
    typeActionTask,
    documentId,
    documentInternalTextId,
    documentInternalText,
    appId,
    itemId
  } = props;
  const { t } = useTranslation();
  const { Option } = Select;
  const [form] = Form.useForm();
  const today = dayjs();

  const { attachments, setAttachments, handleUploadChange, handleRemove, beforeUpload, handleDownload } =
    useAttachmentActions(100, true);

  const [loading, setLoading] = useState<boolean>(false);

  const { data: TaskManagement, isLoading: LoadingGetTaskManagement } = useGetTaskManagementByIdQuery(
    { id: id! },
    { skip: !id }
  );
  const { data: ListCategoryItems, isLoading: LoadingListCategoryItems } = useGetListCategoryItemQuery({
    categoryId: "d3041759-1018-45bd-b6ea-28e8e15d2452",
    pageNumber: 0,
    pageSize: 0
  });
  const [getHistoryTaskManagement, { isLoading: LoadingGetHistoryTaskManagement }] =
    useLazyGetHistoryTaskManagementQuery();

  const { data: ListUser, isLoading: LoadingGetListUser } = useGetListUserQuery({ pageSize: 0, pageNumber: 0 });

  const [insertTaskManagement, { isLoading: LoadingInsertTaskManagement }] = useInsertTaskManagementMutation();
  const [updateTaskManagement, { isLoading: LoadingUpdateTaskManagement }] = useUpdateTaskManagementMutation();
  const [assignTaskManagement, { isLoading: LoadingAssignTaskManagement }] = useAssignTaskManagementMutation();

  const onFinish = async (values: any) => {
    try {
      setLoading(true);
      const payload = id ? { id, ...values } : values;
      let listAttachmentId: string[] = [];

      if (attachments.length > 0) {
        const uploadResult = await uploadFiles(attachments.filter((item: any) => item.originFileObj));

        listAttachmentId = uploadResult?.listPayload?.map((item: any) => item.id);
        const listAttachmentIdOld = attachments
          .filter((item: any) => item.id && !item.originFileObj)
          .map((item: any) => item.id);

        payload.attachmentFileIds = [...listAttachmentId, ...listAttachmentIdOld];
      } else {
        payload.attachmentFileIds = [];
      }

      payload.fromDate = dayjs(values.fromDate).format("YYYY-MM-DD");
      payload.toDate = dayjs(values.toDate).format("YYYY-MM-DD");

      if (type === TYPE_ACTION_TASK.EDIT_TASK || type === TYPE_ACTION_TASK.EDIT_PROJECT) {
        const res = await updateTaskManagement({
          TaskManagement: payload
        }).unwrap();
        if (res.success) {
          setVisible(false);
          setSelectedTask(null);
          form.resetFields();
          setAttachments([]);
        }
      } else if (type === TYPE_ACTION_TASK.ADD) {
        if (documentId) {
          payload.documentId = documentId;
        } else if (documentInternalTextId) {
          payload.documentInternalTextId = documentInternalTextId;
        }

        const res = await insertTaskManagement({ TaskManagement: payload }).unwrap();
        if (res.success) {
          setSelectedTask(null);
          form.resetFields();
          setAttachments([]);
          setVisible(false);
        }
      } else if (type === TYPE_ACTION_TASK.ASSIGN_TASK) {
        if (appId) {
          payload.appId = appId;
        }
        if (itemId) {
          payload.itemId = itemId;
        }
        const res = await assignTaskManagement({ TaskManagement: payload }).unwrap();
        if (res.message.includes("quá 8 giờ làm việc")) {
          Modal.confirm({
            title: "Cảnh báo quá tải",
            content: "Người này đã vượt quá 8 giờ làm việc trong ngày. Bạn có muốn tiếp tục giao việc không?",
            okText: "Vẫn giao",
            cancelText: "Hủy",
            onOk: async () => {
              payload.force = true;
              const forceRes = await assignTaskManagement({
                TaskManagement: payload
              }).unwrap();

              if (forceRes.success) {
                message.success("Giao việc thành công");
                setSelectedTask(null);
                form.resetFields();
                form.setFieldsValue({ id });
                setVisible(false);
                setAttachments([]);
              }
            }
          });
          return;
        }
        if (res.success) {
          setSelectedTask(null);
          form.resetFields();
          form.setFieldsValue({ id });
          setVisible(false);
          setAttachments([]);
        }
      }
    } catch (e: any) {
      await HandleError(e);
    } finally {
      refetch();
      getHistoryTaskManagement({
        id: TaskManagement?.payload?.id || "",
        pageSize: 0,
        pageNumber: 0
      });
      setAttachments([]);
      setLoading(false);
    }
  };

  useEffect(() => {
    if (TaskManagement && id) {
      const taskDepartmentUserIds: string[] | null =
        TaskManagement?.payload?.taskDepartmentMappings && TaskManagement.payload.taskDepartmentMappings.length > 0
          ? TaskManagement.payload.taskDepartmentMappings
              .filter((item: TaskDepartmentMapping) => item.userId && item.isCoordinated === true)
              .map((item: TaskDepartmentMapping) => item.userId as string)
          : null;

      if (type === TYPE_ACTION_TASK.EDIT_TASK || type === TYPE_ACTION_TASK.EDIT_PROJECT) {
        form.setFieldsValue({
          ...TaskManagement?.payload,
          fromDate: TaskManagement?.payload?.fromDate ? dayjs(TaskManagement?.payload?.fromDate) : null,
          toDate: TaskManagement?.payload?.toDate ? dayjs(TaskManagement?.payload?.toDate) : null,
          taskDepartmentMappings: taskDepartmentUserIds
        });

        if (
          TaskManagement?.payload?.taskAttachmentMappings &&
          TaskManagement?.payload?.taskAttachmentMappings.length > 0
        ) {
          const mappedFiles = mapAttachmentToUploadFile(
            TaskManagement?.payload?.taskAttachmentMappings.map((item: any) => {
              return {
                ...item,
                id: item.attachmentFileId
              };
            })
          );
          setAttachments(mappedFiles);
        } else {
          setAttachments([]);
        }
      } else if (type === TYPE_ACTION_TASK.ASSIGN_TASK) {
        form.resetFields();
        form.setFieldsValue({
          id: TaskManagement?.payload?.id
        });
        setAttachments([]);
      }

      // if (documentInternalText && documentInternalTextId) {
      //   const mappedFiles = mapAttachmentToUploadFile(
      //     documentInternalText?.documentAttachmentMapping.map((item: any) => {
      //       return {
      //         ...item,
      //         id: item.attachmentFileId
      //       };
      //     })
      //   );
      //   setAttachments(mappedFiles);
      // } else {
      //   setAttachments([]);
      // }
    } else {
      form.resetFields();
      setAttachments([]);
    }
  }, [TaskManagement, form, id, type, typeActionTask, documentInternalText, documentInternalTextId]);

  return (
    <Spin
      spinning={
        LoadingGetListUser ||
        LoadingGetTaskManagement ||
        LoadingGetHistoryTaskManagement ||
        LoadingListCategoryItems ||
        loading
      }
    >
      <Form
        layout={"vertical"}
        labelCol={{ span: 24 }}
        wrapperCol={{ span: 24 }}
        form={form}
        onFinish={onFinish}
        initialValues={{ required: true }}
      >
        <Form.Item name="id" hidden />

        <Row gutter={16}>
          <Col span={12}>
            <Form.Item
              name="name"
              label={
                typeActionTask === TYPE_ACTION_TASK.ADD || type === TYPE_ACTION_TASK.EDIT_PROJECT
                  ? t("Task.projectName")
                  : t("Task.taskName")
              }
              rules={[{ required: true, message: "Vui lòng nhập tên công việc" }]}
            >
              <Input />
            </Form.Item>
          </Col>

          <Col span={12}>
            <Form.Item
              name="type"
              label={
                typeActionTask === TYPE_ACTION_TASK.ADD || type === TYPE_ACTION_TASK.EDIT_PROJECT
                  ? t("Task.projectType")
                  : t("Task.taskType")
              }
              rules={[{ required: true, message: "Vui lòng chọn loại công việc" }]}
              initialValue={1}
            >
              <Select>
                <Option value={1}>Công việc</Option>
                <Option value={2}>Báo cáo</Option>
              </Select>
            </Form.Item>
          </Col>

          <Col span={12}>
            <Form.Item
              name="mainAssigneeId"
              label="Thực hiện chính"
              rules={[{ required: true, message: "Vui lòng chọn người thực hiện chính" }]}
              initialValue={currentUser?.id}
            >
              <Select placeholder="Chọn người thực hiện chính">
                {ListUser?.listPayload?.map((item: UserDTO) => (
                  <Select.Option key={item.id} value={item.id}>
                    {item.fullName}
                  </Select.Option>
                ))}
              </Select>
            </Form.Item>
          </Col>

          <Col span={12}>
            <Form.Item name="taskDepartmentMappings" label="Hỗ trợ">
              <Select mode="multiple" placeholder="Chọn người hỗ trợ" allowClear>
                {ListUser?.listPayload?.map((item: UserDTO) => (
                  <Select.Option key={item.id} value={item.id}>
                    {item.fullName}
                  </Select.Option>
                ))}
              </Select>
            </Form.Item>
          </Col>

          <Col span={12}>
            <Form.Item
              name="fromDate"
              label="Ngày bắt đầu"
              rules={[{ required: true, message: "Vui lòng chọn ngày bắt đầu" }]}
              initialValue={today}
            >
              <DatePicker style={{ width: "100%" }} format={CONSTANTS.DATE_FORMAT} placeholder="00/00/0000" />
            </Form.Item>
          </Col>

          <Col span={12}>
            <Form.Item
              name="toDate"
              label="Ngày kết thúc"
              rules={[{ required: true, message: "Vui lòng chọn ngày kết thúc" }]}
              initialValue={today}
            >
              <DatePicker style={{ width: "100%" }} format={CONSTANTS.DATE_FORMAT} placeholder="00/00/0000" />
            </Form.Item>
          </Col>

          <Col span={12}>
            <Form.Item
              style={{ paddingTop: 5 }}
              name="hour"
              label="Số giờ"
              tooltip="Nếu không điền số giờ thì mặc định sẽ là 8h/ngày"
            >
              <InputNumber style={{ width: "100%" }} min={0} />
            </Form.Item>
          </Col>

          <Col span={12}>
            <Form.Item name="classifyId" label="Phân loại">
              <Select placeholder="Chọn phân loại" allowClear>
                {ListCategoryItems?.listPayload?.map((item: CategoryItemDTO) => (
                  <Select.Option key={item.id} value={item.id}>
                    {item.name}
                  </Select.Option>
                ))}
              </Select>
            </Form.Item>
          </Col>

          <Col span={24}>
            <Form.Item
              name="criticalLevel"
              label="Mức độ quan trọng"
              rules={[{ required: true, message: "Vui lòng chọn mức độ quan trọng" }]}
              initialValue={1}
            >
              <Radio.Group>
                <Radio value={1}>Bình thường</Radio>
                <Radio value={2}>Quan trọng</Radio>
                <Radio value={3}>Rất quan trọng</Radio>
                <Radio value={4}>Không quan trọng</Radio>
                <Radio value={5}>Thiết yếu</Radio>
              </Radio.Group>
            </Form.Item>
          </Col>

          <Col span={24}>
            <Form.Item name="content" label="Nội dung" rules={[{ required: true, message: "Vui lòng nhập nội dung" }]}>
              <Input.TextArea rows={4} />
            </Form.Item>
          </Col>

          <Col span={24}>
            <Form.Item label={t("Task.attach_file")}>
              <Upload
                action={undefined}
                beforeUpload={beforeUpload}
                fileList={attachments}
                onChange={handleUploadChange}
                onRemove={handleRemove}
                onDownload={handleDownload}
                onPreview={handleDownload}
                multiple={true}
              >
                <Button>
                  <UploadOutlined /> {t("Task.upload")}
                </Button>
              </Upload>
            </Form.Item>
          </Col>
          <Divider />

          <Col span={24}>
            <Form.Item>
              <Space style={{ float: "right" }}>
                <Button
                  htmlType="reset"
                  icon={<CloseOutlined />}
                  loading={
                    LoadingGetListUser ||
                    LoadingGetTaskManagement ||
                    LoadingInsertTaskManagement ||
                    LoadingUpdateTaskManagement ||
                    LoadingAssignTaskManagement
                  }
                >
                  Hủy
                </Button>
                <Button
                  type="primary"
                  htmlType="submit"
                  loading={
                    LoadingGetListUser ||
                    LoadingGetTaskManagement ||
                    LoadingInsertTaskManagement ||
                    LoadingUpdateTaskManagement ||
                    LoadingAssignTaskManagement
                  }
                  icon={id ? <EditOutlined /> : <PlusOutlined />}
                >
                  {type === TYPE_ACTION_TASK.EDIT_TASK || type === TYPE_ACTION_TASK.EDIT_PROJECT
                    ? "Cập nhật"
                    : type === TYPE_ACTION_TASK.ADD
                    ? "Xác nhận thêm mới"
                    : type === TYPE_ACTION_TASK.ASSIGN_TASK
                    ? "Xác nhận giao công việc"
                    : "Xác nhận thêm mới"}
                </Button>
              </Space>
            </Form.Item>
          </Col>
        </Row>
      </Form>
    </Spin>
  );
}

export const NewAndUpdateTask = WithErrorBoundaryCustom(_NewAndUpdateTask);
