"use client";

import {
  CalendarOutlined,
  CheckOutlined,
  CloseOutlined,
  FileTextOutlined,
  PlayCircleOutlined,
  UploadOutlined
} from "@ant-design/icons";
import { Button, Col, DatePicker, Divider, Form, Radio, Row, Space, Spin, Switch, Upload } from "antd";
import TextArea from "antd/es/input/TextArea";
import dayjs from "dayjs";
import React, { useEffect, useState } from "react";
import { useTranslation } from "react-i18next";
import {
  useExtendTaskManagementMutation,
  useGetTaskManagementByIdQuery,
  useLazyGetHistoryTaskManagementQuery,
  useProcessTaskManagementMutation,
  useUpdateTaskManagementStatusMutation
} from "~/API/services/TaskManagement.service";
import { useAttachmentActions } from "~/hooks/useAttachmentActions";
import TaskManagement from "~/models/taskDTO";
import { HandleError } from "~/package/admin/components";
import CONSTANTS, { TASK_STATUS } from "~/units/constants";
import WithErrorBoundaryCustom from "~/units/errorBounDary/WithErrorBoundaryCustom";
import { uploadFiles } from "~/units/helpers";
import { ProgressBar, getProgressColor } from "./ProgressBar";

interface TaskProcessProps {
  id: string;
  setVisible: (visible: boolean) => void;
  refetch: () => void;
  setSelectedTask: (task: TaskManagement | null) => void;
  typeActionTask: string;
}

const _TaskProcess: React.FC<TaskProcessProps> = (props) => {
  const { id, setVisible, refetch, setSelectedTask, typeActionTask } = props;
  const { t } = useTranslation();
  const [form] = Form.useForm();
  const { attachments, setAttachments, handleUploadChange, handleRemove, beforeUpload, handleDownload } =
    useAttachmentActions(100, true);

  const [isExtended, setIsExtended] = useState(false);

  const {
    data: TaskManagement,
    isLoading: LoadingGetTaskManagement,
    refetch: refetchTaskManagement
  } = useGetTaskManagementByIdQuery({ id: id }, { skip: !id });

  const [getHistoryTaskManagement, { isLoading: LoadingGetHistoryTaskManagement }] =
    useLazyGetHistoryTaskManagementQuery();

  const [processTaskManagement, { isLoading: LoadingProcessTaskManagement }] = useProcessTaskManagementMutation();
  const [extendTaskManagement, { isLoading: LoadingExtendTaskManagement }] = useExtendTaskManagementMutation();
  const [updateTaskManagementStatus, { isLoading: LoadingUpdateTaskManagementStatus }] =
    useUpdateTaskManagementStatusMutation();

  const onFinish = async (values: any) => {
    try {
      let listAttachmentId: string[] = [];

      if (attachments.length > 0) {
        const uploadResult = await uploadFiles(attachments.filter((item: any) => item.originFileObj));

        listAttachmentId = uploadResult?.listPayload?.map((item: any) => item.id);
        const listAttachmentIdOld = attachments
          .filter((item: any) => item.id && !item.originFileObj)
          .map((item: any) => item.id);

        values.attachmentFileIds = [...listAttachmentId, ...listAttachmentIdOld];
      } else {
        values.attachmentFileIds = [];
      }

      if (isExtended && TaskManagement?.payload?.taskExtends.length === 0) {
        const resExtend = await extendTaskManagement({
          TaskManagement: {
            id: TaskManagement?.payload?.id,
            taskManagementId: TaskManagement?.payload?.id,
            ...values
          }
        }).unwrap();
        if (resExtend.success) {
          setVisible(false);
          form.resetFields();
        }
      } else {
        const resProcess = await processTaskManagement({
          TaskManagement: {
            id: TaskManagement?.payload?.id,
            ...values
          }
        }).unwrap();
        if (resProcess.success) {
          setVisible(false);
        }
      }
    } catch (error: any) {
      await HandleError(error);
    } finally {
      setSelectedTask(null);
      refetch();
      refetchTaskManagement();
      getHistoryTaskManagement({
        id: TaskManagement?.payload?.id || "",
        pageSize: 0,
        pageNumber: 0
      });
    }
  };

  const onFinishOver = async () => {
    try {
      const res = await updateTaskManagementStatus({
        TaskManagement: {
          id: TaskManagement?.payload?.id,
          status: TASK_STATUS.COMPLETED
        }
      }).unwrap();
      if (res.success) {
        setVisible(false);
        setSelectedTask(null);
        refetch();
      }
    } catch (error: any) {
      await HandleError(error);
    } finally {
      refetch();
      refetchTaskManagement();
      getHistoryTaskManagement({
        id: TaskManagement?.payload?.id || "",
        pageSize: 0,
        pageNumber: 0
      });
    }
  };

  useEffect(() => {
    setAttachments([]);
  }, [TaskManagement, typeActionTask]);

  useEffect(() => {
    if (TaskManagement) {
      if (TaskManagement?.payload?.taskExtends.length > 0) {
        setIsExtended(true);

        form.setFieldsValue({
          ...TaskManagement?.payload,
          toDate: TaskManagement?.payload?.taskExtends[0].toDate
            ? dayjs(TaskManagement?.payload?.taskExtends[0].toDate)
            : null
        });
      } else {
        setIsExtended(false);

        form.setFieldsValue({
          ...TaskManagement?.payload,
          toDate: null
        });
      }
      setAttachments([]);
    }
  }, [TaskManagement, typeActionTask]);

  return (
    <Spin
      spinning={
        LoadingProcessTaskManagement ||
        LoadingExtendTaskManagement ||
        LoadingGetTaskManagement ||
        LoadingGetHistoryTaskManagement
      }
    >
      <Form form={form} onFinish={onFinish}>
        <Row gutter={[16, 0]} justify="space-between">
          <Col span={18}>
            <Form.Item label={"Tên công việc"}>
              <b>{TaskManagement?.payload?.name}</b>
            </Form.Item>
          </Col>
          <Col span={4}>
            <ProgressBar
              progress={TaskManagement?.payload?.percentCompleted || 0}
              progressText={
                TaskManagement?.payload?.status +
                " - " +
                (TaskManagement?.payload?.percentCompleted
                  ? TaskManagement?.payload?.percentCompleted.toString() + "%"
                  : "0" + "%")
              }
              color={getProgressColor(
                TaskManagement?.payload?.fromDate,
                TaskManagement?.payload?.toDate,
                TaskManagement?.payload?.status || "",
                "C"
              )}
              borderColor={getProgressColor(
                TaskManagement?.payload?.fromDate,
                TaskManagement?.payload?.toDate,
                TaskManagement?.payload?.status || "",
                "B"
              )}
            />
          </Col>

          <Col span={12}>
            <Form.Item label={"Người giao"}>
              <b>{TaskManagement?.payload?.createdByFullName}</b>
            </Form.Item>
          </Col>
          <Col span={12}>
            <Form.Item label={"Trong khoảng"}>
              <b>
                {dayjs(TaskManagement?.payload?.fromDate).format("DD/MM/YYYY")} -{" "}
                {dayjs(TaskManagement?.payload?.toDate).format("DD/MM/YYYY")}
              </b>
            </Form.Item>
          </Col>
          <Col span={12}>
            <Form.Item label={"Gia hạn"}>
              <Switch
                checked={isExtended}
                disabled={
                  (TaskManagement?.payload?.taskExtends?.length && TaskManagement?.payload?.taskExtends?.length > 0) ||
                  false
                }
                onChange={() => {
                  setIsExtended(!isExtended);
                }}
              />
            </Form.Item>
          </Col>
          <Col hidden={!isExtended} span={12}>
            <Form.Item
              required
              name="toDate"
              label={"Ngày gia hạn"}
              rules={[{ required: isExtended, message: "Vui lòng nhập ngày gia hạn" }]}
            >
              <DatePicker
                disabled={
                  (TaskManagement?.payload?.taskExtends?.length && TaskManagement?.payload?.taskExtends?.length > 0) ||
                  false
                }
                style={{ width: "100%" }}
                format={CONSTANTS.DATE_FORMAT}
              />
            </Form.Item>
          </Col>
          <Col span={24}>
            <Form.Item
              required
              name="content"
              label={"Nội dung"}
              rules={[{ required: true, message: "Vui lòng nhập nội dung" }]}
            >
              <TextArea rows={4} />
            </Form.Item>
          </Col>
          <Col span={24}>
            <Form.Item name="percentCompleted" label={"Mức hoàn thành"}>
              <Radio.Group>
                <Radio value={10}>10%</Radio>
                <Radio value={25}>25%</Radio>
                <Radio value={50}>50%</Radio>
                <Radio value={75}>75%</Radio>
                <Radio value={100}>100%</Radio>
              </Radio.Group>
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
        </Row>
        <Divider />
        <Row justify="end">
          <Space>
            <Button key="back" onClick={() => setVisible(false)} icon={<CloseOutlined />}>
              Đóng
            </Button>
            {isExtended &&
              TaskManagement?.payload?.taskExtends &&
              TaskManagement?.payload?.taskExtends?.length === 0 && (
                <>
                  <Button
                    key="check_extend"
                    type="primary"
                    icon={<CalendarOutlined />}
                    loading={LoadingExtendTaskManagement}
                    onClick={() => {
                      form.submit();
                    }}
                  >
                    Gia hạn
                  </Button>
                </>
              )}

            {(!isExtended ||
              (TaskManagement?.payload?.taskExtends && TaskManagement?.payload?.taskExtends?.length > 0)) && (
              <>
                <Button
                  key="over"
                  type="primary"
                  loading={LoadingUpdateTaskManagementStatus}
                  onClick={() => onFinishOver()}
                  icon={<CheckOutlined />}
                >
                  Kết thúc
                </Button>
              </>
            )}

            {(!isExtended ||
              (TaskManagement?.payload?.taskExtends && TaskManagement?.payload?.taskExtends?.length > 0)) && (
              <>
                <Button
                  key="process"
                  type="primary"
                  loading={LoadingProcessTaskManagement}
                  onClick={() => {
                    form.submit();
                  }}
                  icon={TaskManagement?.payload?.type === 1 ? <PlayCircleOutlined /> : <FileTextOutlined />}
                >
                  {TaskManagement?.payload?.type === 1 ? "Xử lý" : "Báo cáo"}
                </Button>
              </>
            )}
          </Space>
        </Row>
      </Form>
    </Spin>
  );
};

export const TaskProcess = WithErrorBoundaryCustom(_TaskProcess);
