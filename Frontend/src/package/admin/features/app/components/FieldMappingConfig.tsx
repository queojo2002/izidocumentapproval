/* eslint-disable react-hooks/exhaustive-deps */
import { CloseOutlined, PlusOutlined } from "@ant-design/icons";
import { Button, Form, Select, Space, Spin } from "antd";
import { useEffect } from "react";
import {
  useGetLinkMappingByConfigAndTargetFieldQuery,
  useInsertAppDataLinkMappingMutation
} from "~/API/services/AppDataLinkMapping.service";
import { useGetAppFieldByAppIdQuery } from "~/API/services/AppField.service";
import { FieldType } from "~/models/FieldTypeDTO";
import { HandleError } from "~/package/admin/components";
import WithErrorBoundaryCustom from "~/units/errorBounDary/WithErrorBoundaryCustom";

interface FieldMappingConfigProps {
  setVisible: (visible: boolean) => void;
  appId: string;
  appDataLinkConfigId: string;
  fieldType: FieldType;
  appFieldTargetId: string;
}

function _FieldMappingConfig(props: FieldMappingConfigProps) {
  const { setVisible, appId, appDataLinkConfigId, fieldType, appFieldTargetId } = props;
  const [form] = Form.useForm();

  const { data: ListAppField, isLoading: LoadingListAppField } = useGetAppFieldByAppIdQuery(
    { appId: appId! },
    {
      skip: !appId
    }
  );
  const {
    data: AppDataLinkMapping,
    isLoading: LoadingAppDataLinkMapping,
    refetch: refetchAppDataLinkMapping
  } = useGetLinkMappingByConfigAndTargetFieldQuery(
    {
      appDataLinkConfigId: appDataLinkConfigId,
      appFieldTargetId: appFieldTargetId
    },
    {
      skip: !appDataLinkConfigId || !appFieldTargetId
    }
  );

  const [insertAppDataLinkMapping, { isLoading: LoadingInsertAppDataLinkMapping }] =
    useInsertAppDataLinkMappingMutation();

  useEffect(() => {
    if (appDataLinkConfigId) {
      form.resetFields();
    }
  }, [appDataLinkConfigId]);

  const handleSubmit = async (values: any) => {
    const payload = {
      appDataLinkConfigId: appDataLinkConfigId,
      appFieldSourceId: values.appFieldId,
      appFieldTargetId: appFieldTargetId
    };
    try {
      const res = await insertAppDataLinkMapping({
        AppDataLinkMapping: payload
      }).unwrap();
      if (res.success) {
        refetchAppDataLinkMapping();
        form.resetFields();
        setVisible(false);
      }
    } catch (error: any) {
      await HandleError(error);
    }
  };

  useEffect(() => {
    if (
      AppDataLinkMapping?.payload &&
      AppDataLinkMapping?.payload.appFieldSourceId !== "00000000-0000-0000-0000-000000000000"
    ) {
      form.setFieldsValue({
        appFieldId: AppDataLinkMapping?.payload.appFieldSourceId
      });
    } else {
      form.resetFields();
    }
  }, [AppDataLinkMapping, appDataLinkConfigId, appFieldTargetId]);

  return (
    <Spin spinning={LoadingListAppField || LoadingAppDataLinkMapping}>
      <Form form={form} layout="vertical" onFinish={handleSubmit}>
        <Form.Item label="Chọn trường dữ liệu cần ánh xạ" name="appFieldId">
          <Select
            allowClear
            options={
              ListAppField?.listPayload
                ?.filter((item) => item.field.type === fieldType)
                .map((item) => ({
                  label: item.name + " - " + item.key,
                  value: item.id
                })) || []
            }
          />
        </Form.Item>
        <Form.Item>
          <Space style={{ float: "right" }}>
            <Button
              type="default"
              onClick={() => setVisible(false)}
              loading={LoadingInsertAppDataLinkMapping}
              icon={<CloseOutlined />}
            >
              Hủy
            </Button>
            <Button type="primary" htmlType="submit" loading={LoadingInsertAppDataLinkMapping} icon={<PlusOutlined />}>
              Xác nhận
            </Button>
          </Space>
        </Form.Item>
      </Form>
    </Spin>
  );
}

export const FieldMappingConfig = WithErrorBoundaryCustom(_FieldMappingConfig);
