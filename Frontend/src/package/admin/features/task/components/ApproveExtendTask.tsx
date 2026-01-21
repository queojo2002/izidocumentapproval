"use client";

import { CheckOutlined, CloseOutlined } from "@ant-design/icons";
import { Icon } from "@iconify/react";
import { Button, Col, DatePicker, Divider, Form, Row, Space, Spin } from "antd";
import TextArea from "antd/es/input/TextArea";
import dayjs from "dayjs";
import React, { useEffect, useState } from "react";
import { useApproveExtendTaskManagementMutation } from "~/API/services/TaskManagement.service";
import { useGetListUserQuery } from "~/API/services/UserApis.service";
import TaskManagement from "~/models/taskDTO";
import { UserDTO } from "~/models/userDto";
import { HandleError } from "~/package/admin/components";
import CONSTANTS from "~/units/constants";
import WithErrorBoundaryCustom from "~/units/errorBounDary/WithErrorBoundaryCustom";
import { handleDownloadDocumentFile } from "../../document/components/DownloadFile";
import { getProgressColor, ProgressBar } from "./ProgressBar";

interface ApproveExtendTaskProps {
  task: TaskManagement;
  currentUser: UserDTO | null;
  refetch: () => void;
  setVisible: (visible: boolean) => void;
  setSelectedTask: (task: TaskManagement | null) => void;
}

const _ApproveExtendTask: React.FC<ApproveExtendTaskProps> = (props) => {
  const { task, refetch, setVisible, setSelectedTask } = props;

  const [form] = Form.useForm();
  const [isApproved, setIsApproved] = useState(false);

  const { data: ListUser, isLoading: LoadingGetListUser } = useGetListUserQuery({
    pageSize: 0,
    pageNumber: 0
  });
  const [approveExtendTaskManagement, { isLoading: LoadingApproveExtendTaskManagement }] =
    useApproveExtendTaskManagementMutation();

  const onFinish = async (values: any) => {
    try {
      const res = await approveExtendTaskManagement({
        TaskExtendApprove: {
          ...values,
          taskManagementId: task?.id,
          isApproved: isApproved ?? false,
          approverExtendToDate: values.approverExtendToDate
            ? dayjs(values.approverExtendToDate).format(CONSTANTS.DATE_TIME_FORMAT_API)
            : null
        }
      }).unwrap();
      if (res.success) {
        refetch();
        setVisible(false);
        setSelectedTask(null);
      }
    } catch (error: any) {
      await HandleError(error);
    } finally {
      form.resetFields();
    }
  };

  useEffect(() => {
    if (task) {
      form.resetFields();
    }
  }, [task]);

  return (
    <Spin spinning={LoadingApproveExtendTaskManagement || LoadingGetListUser}>
      <Form form={form} onFinish={onFinish}>
        <Row gutter={[16, 0]} justify="space-between">
          <Col span={18}>
            <Form.Item label={"Tên công việc"}>
              <b>{task.name}</b>
            </Form.Item>
          </Col>
          <Col span={4}>
            <ProgressBar
              progress={task?.percentCompleted}
              progressText={
                task?.status + " - " + (task?.percentCompleted ? task?.percentCompleted.toString() + "%" : "0" + "%")
              }
              color={getProgressColor(task?.fromDate, task?.toDate, task?.status, "C")}
              borderColor={getProgressColor(task?.fromDate, task?.toDate, task?.status, "B")}
            />
          </Col>

          <Col span={24}>
            <Form.Item label={"Người xử lý  "}>
              <b>{ListUser?.listPayload?.find((user: UserDTO) => user.id === task.mainAssigneeId)?.fullName}</b>
            </Form.Item>
          </Col>
          <Col span={24}>
            <Form.Item label={"Nội dung gia hạn"}>
              <b>{task?.taskExtends[0]?.note}</b>
            </Form.Item>
          </Col>
          <Col span={24}>
            <Form.Item label={"Gia hạn đến ngày"}>
              <b>{dayjs(task?.taskExtends[0]?.toDate).format(CONSTANTS.DATE_FORMAT)}</b>
            </Form.Item>
          </Col>
          <Col span={24}>
            <Form.Item
              initialValue={dayjs(task?.taskExtends[0]?.toDate || dayjs())}
              label={"Cho phép gia hạn đến ngày"}
              name="approverExtendToDate"
              rules={[{ required: true, message: "Vui lòng nhập ngày gia hạn" }]}
            >
              <DatePicker style={{ width: "100%" }} format={CONSTANTS.DATE_FORMAT} />
            </Form.Item>
          </Col>

          <Col span={24}>
            <Form.Item
              required
              name="approverNote"
              label={"Nội dung"}
              rules={[{ required: true, message: "Vui lòng nhập nội dung" }]}
            >
              <TextArea rows={4} />
            </Form.Item>
          </Col>

          <Col span={24}>
            <Form.Item label={"Tệp đính kèm"}>
              {task?.taskExtends &&
              task.taskExtends.length > 0 &&
              task.taskExtends[0]?.taskExtendAttachmentMappings &&
              task.taskExtends[0].taskExtendAttachmentMappings.length > 0 ? (
                task.taskExtends[0].taskExtendAttachmentMappings.map((item, index) => (
                  <div key={index} className="flex items-center ">
                    <span>{item.fileName}</span>
                    <Icon
                      icon="solar:download-minimalistic-outline"
                      onClick={() => handleDownloadDocumentFile(item.attachmentFileId, item.fileName)}
                      style={{
                        cursor: "pointer",
                        color: "#007bff",
                        marginLeft: 10
                      }}
                    />
                  </div>
                ))
              ) : (
                <b>Không có tệp đính kèm</b>
              )}
            </Form.Item>
          </Col>
        </Row>
        <Divider />
        <Row justify="end">
          <Space>
            <Button
              key="back"
              onClick={() => {
                setVisible(false);
              }}
              icon={<CloseOutlined />}
            >
              Đóng
            </Button>

            <Button
              key="check_extend"
              type="primary"
              icon={<CheckOutlined />}
              loading={LoadingApproveExtendTaskManagement}
              onClick={() => {
                setIsApproved(true);
                form.submit();
              }}
            >
              Duyệt
            </Button>

            <Button
              key="over"
              type="primary"
              loading={LoadingApproveExtendTaskManagement}
              danger
              onClick={() => {
                setIsApproved(false);
                form.submit();
              }}
              icon={<CloseOutlined />}
            >
              Không duyệt
            </Button>
          </Space>
        </Row>
      </Form>
    </Spin>
  );
};

export const ApproveExtendTask = WithErrorBoundaryCustom(_ApproveExtendTask);
