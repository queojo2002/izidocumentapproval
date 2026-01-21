import { GetFileDocument, useGetAllAttachmentFilesByIdDocumentQuery } from "@API/services/Document.service";
import { useGetListUnitQuery } from "@API/services/UnitApis.service";
import { useGetListUserQuery } from "@API/services/UserApis.service";
import { FileOutlined } from "@ant-design/icons";
import { Button, Checkbox, Col, DatePicker, Form, Input, Row, Select, Space, Switch, TreeSelect, Upload } from "antd";
import { useEffect, useState } from "react";
import { useInsertTaskManagementMutation } from "~/API/services/TaskManagement.service";
import TaskManagement from "~/models/taskDTO";
import { UnitDTO } from "~/models/unitDto";
import { UserDTO } from "~/models/userDto";
import { HandleError, normFile } from "~/package/admin/components";
import { arrayToTree } from "../../unit";
import { renderTree } from "../../unit/components/renderTree";
interface IProps {
  id?: string;
  setVisible: (v: boolean) => void;
  document?: any;
  refetchTask: () => void;
}

export function CreateJob(props: IProps) {
  const { id, setVisible, document, refetchTask } = props;
  const [form] = Form.useForm();
  const departmentId = Form.useWatch("departmentId", form);
  const [listUnitTree, setListUnitTree] = useState<UnitDTO[]>([]);
  const [filteredUsers, setFilteredUsers] = useState<UserDTO[]>([]);
  const { data: ListUnit, isLoading: LoadingListUnit } = useGetListUnitQuery({ pageSize: 0, pageNumber: 0 });
  const { data: ListGetAllAttachmentFilesByIdDocument } = useGetAllAttachmentFilesByIdDocumentQuery({
    pageNumber: 0,
    pageSize: 0,
    idDocument: id!
  });
  const { data: ListUser } = useGetListUserQuery({ pageSize: 0, pageNumber: 0 });
  const [insertTaskManagement, { isLoading: loadingInsertTaskManagement }] = useInsertTaskManagementMutation();
  useEffect(() => {
    if (ListUnit?.listPayload) {
      setListUnitTree(arrayToTree(ListUnit.listPayload));
    }
  }, [ListUnit]);
  useEffect(() => {
    if (id && document) {
      if (ListGetAllAttachmentFilesByIdDocument?.listPayload?.length) {
        const files = ListGetAllAttachmentFilesByIdDocument.listPayload.map((img: any, index: number) => ({
          uid: `-${index + 1}`,
          name: img.fileName,
          status: "done",
          url: GetFileDocument(img.id)
        }));

        form.setFieldsValue({ Files: files });
      }
    } else {
      form.resetFields();
    }
  }, [id, document, form, ListGetAllAttachmentFilesByIdDocument]);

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
  const onFinish = async (values: TaskManagement) => {
    values.idDocumentInternal = document.id;
    try {
      const { taskRoles, ...rest } = values;
      const payload: TaskManagement = {
        ...rest,
        taskRoles: ["IsProcessed", "IsCoordinated", "IsViewed"].filter((role) => taskRoles?.includes(role)),
        taskDepartmentMappings: []
      };
      let listAttachmentId: string[] = [];

      if (ListGetAllAttachmentFilesByIdDocument?.listPayload) {
        listAttachmentId = ListGetAllAttachmentFilesByIdDocument?.listPayload?.map((item: any) => item.id);

        payload.attachmentFileIds = listAttachmentId;
      }
      const res = await insertTaskManagement({ TaskManagement: payload }).unwrap();
      if (res.success) {
        form.resetFields();
        setVisible(false);
        refetchTask();
      }
    } catch (error: any) {
      await HandleError(error);
    }
  };

  return (
    <Form form={form} layout="vertical" onFinish={onFinish}>
      <Form.Item label="Tên công việc" name="name" rules={[{ required: true, message: "Vui lòng nhập tên công việc" }]}>
        <Input />
      </Form.Item>
      <Row gutter={16}>
        <Col span={12}>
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
        </Col>
        <Col span={12}>
          <Form.Item
            name="mainAssigneeId"
            label="Quy trình người dùng"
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
        </Col>
      </Row>

      {/* Checkbox */}
      <Form.Item label=" " name="taskRoles">
        <Checkbox.Group
          options={[
            { label: "Xử lý", value: "IsProcessed" },
            { label: "Kết hợp", value: "IsCoordinated" },
            { label: "Để biết", value: "IsViewed" }
          ]}
        />
      </Form.Item>
      {/* Nội dung */}
      <Form.Item label="Nội dung" name="content">
        <Input.TextArea rows={4} />
      </Form.Item>

      {/* Từ ngày - Đến ngày - Yêu cầu báo cáo - Gửi thư */}
      <Row gutter={16}>
        <Col span={6}>
          <Form.Item label="Từ ngày" name="fromDate">
            <DatePicker style={{ width: "100%" }} />
          </Form.Item>
        </Col>
        <Col span={6}>
          <Form.Item label="Đến ngày" name="toDate">
            <DatePicker style={{ width: "100%" }} />
          </Form.Item>
        </Col>
        <Col span={6}>
          <Form.Item label="Yêu cầu báo cáo" name="isReportRequest" valuePropName="checked">
            <Switch />
          </Form.Item>
        </Col>
        <Col span={6}>
          <Form.Item label="Gửi thư" name="isSendMail" valuePropName="checked">
            <Switch />
          </Form.Item>
        </Col>
      </Row>

      {/* Upload */}
      <Form.Item label="Tải tài liệu" name="Files" getValueFromEvent={normFile} valuePropName="fileList">
        <Upload.Dragger
          multiple={false}
          maxCount={10}
          itemRender={(originNode, file) => {
            const isPdf = file.name?.toLowerCase().endsWith(".pdf");
            if (isPdf) {
              return (
                <a
                  href={file.url}
                  target="_blank"
                  rel="noopener noreferrer"
                  style={{ display: "flex", alignItems: "center" }}
                >
                  <FileOutlined style={{ color: "red", marginRight: 8 }} />
                  {file.name}
                </a>
              );
            }
            // Nếu là ảnh hoặc file khác, dùng render mặc định
            return originNode;
          }}
        >
          <p className="ant-upload-drag-icon">
            <FileOutlined />
          </p>
          <p className="ant-upload-text">Kéo & thả hoặc click để tải tài liệu</p>
        </Upload.Dragger>
      </Form.Item>

      {/* Footer */}
      <Form.Item>
        <Space style={{ float: "right" }}>
          <Button onClick={() => setVisible(false)}>Hủy</Button>
          <Button type="primary" htmlType="submit" loading={loadingInsertTaskManagement}>
            {id ? "Cập nhật" : "Tạo"}
          </Button>
        </Space>
      </Form.Item>
    </Form>
  );
}
