import { CloseOutlined, SearchOutlined } from "@ant-design/icons";
import { Button, Col, DatePicker, Form, Input, Row, Select, Space, Spin } from "antd";
import dayjs from "dayjs";
import React, { useState } from "react";
import { useTranslation } from "react-i18next";
import { useGetListAppQuery } from "~/API/services/App.service";
import { useGetListMappingMenuByUserQuery } from "~/API/services/Navigation.service";
import { useGetListUserQuery } from "~/API/services/UserApis.service";
import { SearchTaskDTO } from "~/models/searchTaskDTO";
import { UserDTO } from "~/models/userDto";
import { HandleError } from "~/package/admin/components";
import CONSTANTS, { TASK_STATUS, TASK_TAB } from "~/units/constants";
import WithErrorBoundaryCustom from "~/units/errorBounDary/WithErrorBoundaryCustom";

interface SearchTaskProps {
  setVisible: (visible: boolean) => void;
  setSearchTask: (searchTask: SearchTaskDTO) => void;
  handleSearchTask: (payload: SearchTaskDTO) => void;
}

const _SearchTask: React.FC<SearchTaskProps> = (props) => {
  const { setVisible, setSearchTask, handleSearchTask } = props;
  const { t } = useTranslation();
  const [form] = Form.useForm();
  const [loading, setLoading] = useState(false);

  const {
    data: ListUser,
    isLoading: LoadingListUser,
    isFetching: FetchingListUser
  } = useGetListUserQuery({
    pageSize: 0,
    pageNumber: 0
  });

  const { data: ListMappingMenu, isLoading: LoadingListMappingMenu } = useGetListMappingMenuByUserQuery({
    pageSize: 0,
    pageNumber: 0
  });
  const { data: ListApp, isLoading: LoadingListApp } = useGetListAppQuery({
    pageSize: 0,
    pageNumber: 0
  });
  const appList = (ListMappingMenu?.listPayload ?? [])
    .flatMap((item) => item.children ?? [])
    .filter((child) => child.appId) // chỉ lấy app có appId
    .map((child) => ({
      id: child.appId,
      name: child.menuName
    }));
  const allApps = appList.map((child) => {
    const appInfo = ListApp?.listPayload?.find((a: any) => a.id === child.id);
    return {
      id: child.id,
      name: appInfo?.appName ?? "Không tìm thấy tên app"
    };
  });

  const onFinish = async (values: SearchTaskDTO) => {
    try {
      setLoading(true);
      const payload: SearchTaskDTO = {
        ...values,
        fromDate: values.fromDate ? dayjs(values.fromDate).format(CONSTANTS.DATE_TIME_FORMAT_API) : undefined,
        toDate: values.toDate ? dayjs(values.toDate).format(CONSTANTS.DATE_TIME_FORMAT_API) : undefined
      };
      await handleSearchTask(payload);

      setSearchTask(payload);
      setVisible(false);
    } catch (error: any) {
      await HandleError(error);
    } finally {
      setLoading(false);
    }
  };

  return (
    <Spin spinning={LoadingListUser || FetchingListUser || loading || LoadingListMappingMenu || LoadingListApp}>
      <Form layout="vertical" form={form} onFinish={onFinish}>
        <Row gutter={[16, 0]}>
          <Col span={24}>
            <Form.Item name="name" label={t("Task.taskName")}>
              <Input />
            </Form.Item>
          </Col>
          <Col span={24}>
            <Form.Item name="status" label={t("Task.status")}>
              <Select allowClear>
                {/* Trạng thái tiến độ */}
                <Select.Option value={TASK_STATUS.NEW}>{t("Task.New")}</Select.Option>
                <Select.Option value={TASK_STATUS.VIEWED}>{t("Task.Viewed")}</Select.Option>
                <Select.Option value={TASK_STATUS.IN_PROCESS}>{t("Task.In Process")}</Select.Option>
                <Select.Option value={TASK_STATUS.COMPLETED}>{t("Task.Completed")}</Select.Option>
                {/* Tổng hợp theo bộ lọc riêng */}
                <Select.Option value={TASK_TAB.NOT_COMPLETED}>{t("Task.notCompleted")}</Select.Option>
                <Select.Option value={TASK_TAB.DONE_ON_TIME}>{t("Task.doneOnTime")}</Select.Option>
                <Select.Option value={TASK_TAB.DONE_EARLY}>{t("Task.doneEarly")}</Select.Option>
                <Select.Option value={TASK_TAB.DONE_LATE}>{t("Task.doneLate")}</Select.Option>
                {/* Theo phân quyền hoặc sở hữu */}
                <Select.Option value={TASK_TAB.ASSIGNED_BY_ME}>{t("Task.assignedByMe")}</Select.Option>
                <Select.Option value={TASK_TAB.MY_DEPARTMENT_TASK}>{t("Task.myDepartmentTask")}</Select.Option>
              </Select>
            </Form.Item>
          </Col>
          <Col span={12}>
            <Form.Item name="fromDate" label={t("Task.fromDate")}>
              <DatePicker style={{ width: "100%" }} allowClear format={CONSTANTS.DATE_FORMAT} />
            </Form.Item>
          </Col>
          <Col span={12}>
            <Form.Item name="toDate" label={t("Task.toDate")}>
              <DatePicker style={{ width: "100%" }} allowClear format={CONSTANTS.DATE_FORMAT} />
            </Form.Item>
          </Col>
          <Col span={24}>
            <Form.Item name="mainAssigneeId" label={t("Task.userAssigned")}>
              <Select allowClear>
                {ListUser?.listPayload?.map((item: UserDTO) => (
                  <Select.Option key={item.id} value={item.id}>
                    {item.fullName + " - " + item.email + " - " + item.phone}
                  </Select.Option>
                ))}
              </Select>
            </Form.Item>
          </Col>
          <Col span={24}>
            <Form.Item name="userCoordinatedIds" label={t("Task.userCoordinated")}>
              <Select mode="multiple" allowClear>
                {ListUser?.listPayload?.map((item: UserDTO) => (
                  <Select.Option key={item.id} value={item.id}>
                    {item.fullName + " - " + item.email + " - " + item.phone}
                  </Select.Option>
                ))}
              </Select>
            </Form.Item>
          </Col>
          <Col span={24}>
            <Form.Item name="appTaskId" label={t("Task.appTaskId")}>
              <Select allowClear>
                {allApps.map((app) => (
                  <Select.Option key={app.id} value={app.id}>
                    {app.name}
                  </Select.Option>
                ))}
              </Select>
            </Form.Item>
          </Col>
          <Col span={24}>
            <Form.Item>
              <Space style={{ float: "right" }}>
                <Button
                  htmlType="reset"
                  icon={<CloseOutlined />}
                  loading={LoadingListUser || FetchingListUser}
                  onClick={() => {
                    form.resetFields();
                  }}
                >
                  {t("Task.reset")}
                </Button>
                <Button type="primary" htmlType="submit" loading={loading} icon={<SearchOutlined />}>
                  {t("Task.search")}
                </Button>
              </Space>
            </Form.Item>
          </Col>
        </Row>
      </Form>
    </Spin>
  );
};

export const SearchTask = WithErrorBoundaryCustom(_SearchTask);
