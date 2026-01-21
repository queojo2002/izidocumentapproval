/* eslint-disable react-hooks/exhaustive-deps */
import { CloseOutlined, PlusOutlined } from "@ant-design/icons";
import { Button, Form, Select, Space, Spin } from "antd";
import { useEffect } from "react";
import {
  useGetListGeneralJournalsDraftByFieldQuery,
  useInsertGeneralJournalsDraftMappingMutation,
  useGetLinkMappingByGeneralJournalsDraftQuery,
  useUpdateGeneralJournalsDraftMappingMutation
} from "~/API/services/GeneralJournalsDraftApis.service";
import { useGetListAppFieldQuery } from "~/API/services/AppField.service";
import { FieldType } from "~/models/FieldTypeDTO";
import WithErrorBoundaryCustom from "~/units/errorBounDary/WithErrorBoundaryCustom";
import { GeneralJournalsDraftMappingDTO } from "~/models/GeneralJournalsDraftMappingDTO";

interface FieldMappingConfigProps {
  setVisible: (visible: boolean) => void;
  appId: string;
  appDataLinkConfigId: string;
  fieldType: FieldType;
  appFieldTargetId: string;
}

function _FieldMappingConfigGeneralJournalsDraft(props: FieldMappingConfigProps) {
  const { setVisible, appId, appDataLinkConfigId, fieldType, appFieldTargetId } = props;
  const [form] = Form.useForm();

  const { data: ListGeneralJournalsDraftByField, isLoading: LoadingListGeneralJournalsDraftByField } =
    useGetListGeneralJournalsDraftByFieldQuery({
      pageNumber: 0,
      pageSize: 0
    });
  const { data: ListAppField, isLoading: LoadingListAppField } = useGetListAppFieldQuery({
    pageNumber: 0,
    pageSize: 0
  });
  const {
    data: AppDataLinkMapping,
    isLoading: LoadingAppDataLinkMapping,
    refetch: refetchAppDataLinkMapping
  } = useGetLinkMappingByGeneralJournalsDraftQuery(
    {
      appDataLinkConfigId: appId,
      appFieldTargetId: appFieldTargetId
    },
    {
      skip: !appId || !appFieldTargetId
    }
  );
  const [insertAppDataLinkMapping, { isLoading: LoadingInsertAppDataLinkMapping }] =
    useInsertGeneralJournalsDraftMappingMutation();
  const [updateAppDataLinkMapping, { isLoading: LoadingUpdateAppDataLinkMapping }] =
    useUpdateGeneralJournalsDraftMappingMutation();
  useEffect(() => {
    if (appDataLinkConfigId) {
      form.resetFields();
    }
  }, [appDataLinkConfigId]);

  const handleSubmit = async (values: any) => {
    const payload: Partial<GeneralJournalsDraftMappingDTO> = {
      appId: appId,
      appFieldId: appFieldTargetId,
      appFiledKey: ListAppField?.listPayload?.find((item) => item.id === appFieldTargetId)?.key || null,
      generalJournalsDraftByFieldId: values.generalJournalsDraftByFieldId,
      generalJournalsDraftByFieldCode:
        ListGeneralJournalsDraftByField?.listPayload?.find((item) => item.id === values.generalJournalsDraftByFieldId)
          ?.generalJournalsDraftFieldCode || null,
      id: AppDataLinkMapping?.payload ? AppDataLinkMapping?.payload.id : undefined
    };
    try {
      const res =
        AppDataLinkMapping?.payload && AppDataLinkMapping.payload.id !== "00000000-0000-0000-0000-000000000000"
          ? await updateAppDataLinkMapping({
              GeneralJournalsDraftMapping: payload
            }).unwrap()
          : await insertAppDataLinkMapping({
              GeneralJournalsDraftMapping: payload
            }).unwrap();
      if (res.success) {
        refetchAppDataLinkMapping();
        setVisible(false);
      }
    } catch (error: any) {
      console.error("Error inserting General Journals Draft Mapping:", error);
    }
  };

  useEffect(() => {
    if (AppDataLinkMapping?.payload) {
      form.setFieldsValue({
        generalJournalsDraftByFieldId: AppDataLinkMapping?.payload.generalJournalsDraftByFieldId
      });
    } else {
      form.resetFields();
    }
  }, [AppDataLinkMapping, appDataLinkConfigId, appFieldTargetId]);

  return (
    <Spin spinning={LoadingListGeneralJournalsDraftByField || LoadingAppDataLinkMapping || LoadingListAppField}>
      <Form form={form} layout="vertical" onFinish={handleSubmit}>
        <Form.Item label="Chọn trường dữ liệu cần ánh xạ" name="generalJournalsDraftByFieldId">
          <Select
            allowClear
            options={
              ListGeneralJournalsDraftByField?.listPayload
                ?.filter((item) => item.type.toString() === fieldType.toString())
                .map((item) => ({
                  label: item.generalJournalsDraftName + " - " + item.generalJournalsDraftFieldCode,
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
              loading={LoadingInsertAppDataLinkMapping || LoadingUpdateAppDataLinkMapping}
              icon={<CloseOutlined />}
            >
              Hủy
            </Button>
            <Button
              type="primary"
              htmlType="submit"
              loading={LoadingInsertAppDataLinkMapping || LoadingUpdateAppDataLinkMapping}
              icon={<PlusOutlined />}
            >
              Xác nhận
            </Button>
          </Space>
        </Form.Item>
      </Form>
    </Spin>
  );
}

export const FieldMappingConfigGeneralJournalsDraft = WithErrorBoundaryCustom(_FieldMappingConfigGeneralJournalsDraft);
