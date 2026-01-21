import { HandleError } from "@admin/components";
import { Button, DatePicker, Form, Select, Space, Spin } from "antd";
import dayjs from "dayjs";
import { useEffect } from "react";
import { useGetListAppQuery } from "~/API/services/App.service";
import { useInsertDelegateMutation, useUpdateDelegateMutation } from "~/API/services/Delegate.Service";
import { useGetListMappingMenuByUserQuery } from "~/API/services/Navigation.service";
import { useGetListUserQuery } from "~/API/services/UserApis.service";

const { RangePicker } = DatePicker;

function getMenusHasApp(menuList: any[]): any[] {
  const result: any[] = [];

  function traverse(list: any[]) {
    for (const menu of list) {
      if (menu.appId) {
        result.push(menu);
      }

      if (menu.children && menu.children.length > 0) {
        traverse(menu.children);
      }
    }
  }

  traverse(menuList);
  return result;
}

export function NewAndUpdateDelegate({ setVisible, delegate, fromUserId, onSuccess }: any) {
  const [form] = Form.useForm();

  const { data: listApp } = useGetListAppQuery({ pageNumber: 0, pageSize: 0 });
  const { data: listUser } = useGetListUserQuery({ pageNumber: 0, pageSize: 0 });

  const { data: ListMappingMenu, isLoading: LoadingListMappingMenu } = useGetListMappingMenuByUserQuery({
    pageSize: 0,
    pageNumber: 0
  });

  const menusHasApp = getMenusHasApp(ListMappingMenu?.listPayload ?? []);

  const apps = Array.isArray(listApp?.listPayload) ? listApp?.listPayload : [];
  const appMap = Object.fromEntries(apps?.map((u: any) => [u.id, u]) ?? []);
  const [insertDelegate, { isLoading }] = useInsertDelegateMutation();
  const [updateDelegate] = useUpdateDelegateMutation();

  const onFinish = async (values: any) => {
    try {
      const payload = {
        appId: values.appId,
        fromUserId,
        toUserId: values.toUserId,
        fromDate: values.dateRange[0],
        toDate: values.dateRange[1]
      };
      if (delegate) {
        await updateDelegate({ id: delegate.id, delegate: payload }).unwrap();
        onSuccess();
        setVisible(false);
        form.resetFields();
      } else {
        await insertDelegate(payload).unwrap();
        onSuccess();
        setVisible(false);
        form.resetFields();
      }
    } catch (err: any) {
      await HandleError(err);
    }
  };

  useEffect(() => {
    if (delegate) {
      form.setFieldsValue({
        ...delegate,
        dateRange: [
          delegate.fromDate ? dayjs(delegate.fromDate) : null,
          delegate.toDate ? dayjs(delegate.toDate) : null
        ]
      });
    } else {
      form.resetFields();
    }
  }, [delegate, form]);

  return (
    <Spin spinning={LoadingListMappingMenu}>
      <Form layout="vertical" form={form} onFinish={onFinish}>
        <Form.Item name="appId" label="Ứng dụng" rules={[{ required: true, message: "Chọn ứng dụng" }]}>
          <Select placeholder="Chọn ứng dụng">
            {menusHasApp.map((menu) => (
              <Select.Option key={menu.appId} value={menu.appId}>
                {appMap[menu.appId].appName || "(Không xác định)"}
              </Select.Option>
            ))}
          </Select>
        </Form.Item>

        <Form.Item
          name="toUserId"
          label="Người được ủy quyền"
          rules={[{ required: true, message: "Chọn người được ủy quyền" }]}
        >
          <Select showSearch placeholder="Chọn người">
            {listUser?.listPayload?.map((u: any) => (
              <Select.Option key={u.id} value={u.id}>
                {u.fullName}
              </Select.Option>
            ))}
          </Select>
        </Form.Item>

        <Form.Item name="dateRange" label="Thời gian ủy quyền" rules={[{ required: true, message: "Chọn thời gian" }]}>
          <RangePicker style={{ width: "100%" }} format="DD/MM/YYYY" />
        </Form.Item>

        <Space style={{ width: "100%", justifyContent: "flex-end" }}>
          <Button onClick={() => setVisible(false)}>Hủy</Button>
          <Button type="primary" htmlType="submit" loading={isLoading}>
            Lưu
          </Button>
        </Space>
      </Form>
    </Spin>
  );
}
