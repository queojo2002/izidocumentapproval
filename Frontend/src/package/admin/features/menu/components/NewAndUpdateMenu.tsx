/* eslint-disable react-hooks/exhaustive-deps */
import * as Icons from "@ant-design/icons";
import { CheckOutlined, CloseOutlined } from "@ant-design/icons";
import { useGetListAppQuery } from "@API/services/App.service";
import WithErrorBoundaryCustom from "@units/errorBounDary/WithErrorBoundaryCustom";
import { Button, Col, Divider, Form, Input, Radio, Row, Select, Space, Spin, Switch, Tag, TreeSelect } from "antd";
import { useEffect, useState } from "react";
import { useGetListAnalystQuery } from "~/API/services/Analyst.service";
import {
  useGetMappingMenuByIdQuery,
  useInsertMenuMutation,
  useUpdateMappingMenuMutation
} from "~/API/services/Menu.service";
import { useGetListAllMappingMenuQuery, useGetListMappingMenuByUserQuery } from "~/API/services/Navigation.service";
import { AppFieldTypeDTO } from "~/models/AppFieldTypeDTO";
import { HandleError } from "~/package/admin/components";
import { renderTreeMappingMenu } from "../../unit";
interface IProps {
  setVisible: (value: boolean) => void;
  id?: string;
  idMenu?: string;
  typeMenu?: number;
  refetch: () => void;
  isLoading: () => void;
}

const TYPE_ADD_APP = 1;
const TYPE_ADD_REPORT = 2;
const TYPE_ADD_URL = 3;

function _NewAndUpdateMenu(props: IProps) {
  const { id, setVisible, typeMenu, idMenu } = props;
  const [form] = Form.useForm();

  const [parentId, setParentId] = useState<string | undefined>(undefined);
  const [type, setType] = useState<1 | 2 | 3 | 0>(0);
  const [customUrl, setCustomUrl] = useState<boolean>(false);
  const iconNames = Object.keys(Icons).filter((key) => key.endsWith("Outlined"));
  const { data: ListApp, isLoading: LoadingListApp } = useGetListAppQuery({ pageNumber: 0, pageSize: 0 });
  const { data: ListAnalyst, isLoading: LoadingListAnalyst } = useGetListAnalystQuery({ pageNumber: 0, pageSize: 0 });
  const { data: ListMenu, isLoading: LoadingListMenu } = useGetListAllMappingMenuQuery({ pageSize: 0, pageNumber: 0 });
  const { data: Menu, isLoading: LoadingMenu } = useGetMappingMenuByIdQuery({ idMenu: id! }, { skip: !id });
  const { refetch: refetchListMenuByUser } = useGetListMappingMenuByUserQuery({ pageSize: 0, pageNumber: 0 });
  const [newMenu, { isLoading: LoadingInsertMenu }] = useInsertMenuMutation();
  const [updateMenu, { isLoading: LoadingUpdateMenu }] = useUpdateMappingMenuMutation();

  const onFinish = async (payload: any) => {
    try {
      if (id) {
        const res = await updateMenu({
          Menu: {
            ...payload,
            id,
            idMenu,
            typeMenu: typeMenu
          }
        }).unwrap();
        if (res.success) {
          setVisible(false);
          props.refetch();
          refetchListMenuByUser();
        } else {
          form.setFieldsValue(Menu?.payload);

          if (Menu && Menu?.payload?.idParent) {
            setParentId(Menu?.payload?.idParent);
          } else {
            setParentId(undefined);
          }
        }
      } else {
        const resNew = await newMenu({ Menu: payload }).unwrap();
        if (resNew.success) {
          setType(0);
          setCustomUrl(false);
          setParentId(undefined);
          props.isLoading();
          form.resetFields();
          setVisible(false);
          refetchListMenuByUser();
        }
      }
    } catch (error: any) {
      await HandleError(error);
    }
  };

  useEffect(() => {
    // Reset trước khi gán lại
    form.resetFields();
    setType(0);
    setCustomUrl(false);
    setParentId(undefined);
    if (!id || LoadingMenu || LoadingListApp || LoadingListAnalyst || !Menu || !ListApp || !ListAnalyst) {
      return;
    }

    const data = Menu.payload;

    requestAnimationFrame(() => {
      form.setFieldsValue(data);

      if (data.url) {
        form.setFieldValue("url", data.url);
      }

      if (data.appId) {
        setType(TYPE_ADD_APP);
        setCustomUrl(true);
        form.setFieldValue("typeOption", TYPE_ADD_APP);
        form.setFieldValue("customUrl", true);
      } else if (data.analystId) {
        setType(TYPE_ADD_REPORT);
        setCustomUrl(true);
        form.setFieldValue("typeOption", TYPE_ADD_REPORT);
        form.setFieldValue("customUrl", true);
      } else if (data.url) {
        setType(TYPE_ADD_URL);
        setCustomUrl(true);
        form.setFieldValue("typeOption", TYPE_ADD_URL);
        form.setFieldValue("customUrl", true);
      } else {
        form.setFieldValue("typeOption", 0);
        setCustomUrl(false);
      }

      setParentId(data.idParent ?? undefined);
    });
  }, [id, Menu, LoadingMenu, ListApp, LoadingListApp, ListAnalyst, LoadingListAnalyst]);

  return (
    <Spin
      spinning={
        LoadingMenu || LoadingUpdateMenu || LoadingInsertMenu || LoadingListMenu || LoadingListApp || LoadingListAnalyst
      }
    >
      <Form
        layout={"vertical"}
        labelCol={{ span: 24 }}
        wrapperCol={{ span: 24 }}
        form={form}
        onFinish={onFinish}
        initialValues={{ isActive: true }}
      >
        <Row gutter={16}>
          <Col span={24}>
            <Form.Item name="menuName" label="Tên menu" rules={[{ required: true, message: "Vui lòng nhập tên menu" }]}>
              <Input maxLength={500} style={{ width: "100%", height: 40 }} />
            </Form.Item>
          </Col>

          <Col span={24}>
            <Form.Item name="idParent" label="Chọn menu cha" tooltip="Nếu là menu cha thì không cần chọn">
              <TreeSelect
                disabled={!!id}
                allowClear
                placeholder={"Chọn menu cha"}
                loading={LoadingListMenu}
                showSearch
                treeNodeFilterProp={"title"}
                maxTagCount={"responsive"}
                treeLine={true}
                style={{ height: 40 }}
                treeData={renderTreeMappingMenu(ListMenu?.listPayload || [])}
                onChange={(value) => {
                  form.setFieldsValue({
                    parentId: value,
                    appId: undefined,
                    url: undefined,
                    isActivated: 1
                  });
                  setParentId(value);
                }}
              />
            </Form.Item>
          </Col>

          {parentId && (
            <Col span={12}>
              <Form.Item
                name="typeOption"
                label="Loại cần áp dụng"
                rules={[{ required: true, message: "Vui lòng chọn loại cần áp dụng" }]}
                hidden={!parentId}
              >
                <Radio.Group
                  disabled={typeMenu === 1}
                  onChange={(e) => {
                    const value = e.target.value;
                    setType(value);

                    //Bắt buộc set customUrl = true nếu là link liên kết
                    if (value === TYPE_ADD_URL) {
                      setCustomUrl(true);
                      form.setFieldValue("customUrl", true);
                    } else {
                      setCustomUrl(false);
                      form.setFieldValue("customUrl", false);
                    }

                    // Reset các trường phụ
                    form.setFieldsValue({
                      url: undefined,
                      appId: undefined,
                      analystId: undefined
                    });
                  }}
                >
                  <Radio value={TYPE_ADD_APP}>Thêm ứng dụng</Radio>
                  <Radio value={TYPE_ADD_REPORT}>Thêm báo cáo</Radio>
                  {typeMenu === 2 ? (
                    <Radio value={TYPE_ADD_URL}>Thêm link liên kết</Radio>
                  ) : (
                    <Radio value={TYPE_ADD_URL}>Thêm đường dẫn</Radio>
                  )}
                </Radio.Group>
              </Form.Item>
            </Col>
          )}

          {(type === TYPE_ADD_APP || type === TYPE_ADD_REPORT || type === TYPE_ADD_URL) && parentId && (
            <Col span={12}>
              <Form.Item
                name="customUrl"
                hidden={type === TYPE_ADD_URL}
                label="Tùy chỉnh URL hay không?"
                initialValue={false}
                valuePropName="checked"
              >
                <Switch onChange={(e) => setCustomUrl(e)} />
              </Form.Item>
            </Col>
          )}

          {(customUrl || type === TYPE_ADD_URL) && parentId && (
            <Col span={24}>
              <Form.Item
                name="url"
                label={
                  typeMenu === 1
                    ? "Nhập đường dẫn"
                    : type === TYPE_ADD_URL && typeMenu === 2
                    ? "Nhập link liên kết"
                    : "Tùy chỉnh URL"
                }
                tooltip={
                  type === TYPE_ADD_URL
                    ? "Nếu muốn gán ứng dụng cho menu thì chọn ứng dụng"
                    : "Có thể bỏ trống. Ví dụ về tùy chỉnh url: danh-sach-khach-hang"
                }
                hidden={!(customUrl || type === TYPE_ADD_URL)}
                rules={[{ required: true, message: "Vui lòng nhập URL" }]}
              >
                <Input maxLength={255} style={{ width: "100%", height: 40 }} disabled={typeMenu === 1} />
              </Form.Item>
            </Col>
          )}

          {type === TYPE_ADD_APP && parentId && (
            <Col span={24}>
              <Form.Item
                name="appId"
                label="Chọn ứng dụng"
                tooltip="Nếu muốn gán ứng dụng cho menu thì chọn ứng dụng"
                rules={[{ required: true, message: "Vui lòng chọn ứng dụng" }]}
              >
                <Select
                  allowClear
                  showSearch
                  filterOption={(input, option) => (option?.label ?? "").toLowerCase().includes(input.toLowerCase())}
                  style={{ width: "100%", height: 40 }}
                  placeholder="Chọn ứng dụng"
                  options={ListApp?.listPayload
                    ?.filter((item) => item.type === AppFieldTypeDTO.App)
                    .map((app) => ({
                      label: app.appName + " - " + app.appCode,
                      value: app.id
                    }))}
                />
              </Form.Item>
            </Col>
          )}

          {type === TYPE_ADD_REPORT && parentId && (
            <Col span={24}>
              <Form.Item
                name="analystId"
                label="Chọn báo cáo"
                rules={[{ required: true, message: "Vui lòng chọn báo cáo" }]}
              >
                <Select
                  allowClear
                  showSearch
                  style={{ width: "100%", height: 40 }}
                  placeholder="Chọn báo cáo"
                  options={ListAnalyst?.listPayload
                    ?.filter((analyst) => analyst.status === 1)
                    .map((analyst) => ({
                      label: analyst.analystName + " - " + analyst.analystCode,
                      value: analyst.id
                    }))}
                  disabled={LoadingListAnalyst}
                />
              </Form.Item>
            </Col>
          )}
          {parentId && (
            <Col span={24}>
              <Form.Item
                name="icon"
                label="Chọn biểu tượng (icon)"
                tooltip="Icon hiển thị trong menu. Ví dụ: FileAddOutlined"
                rules={[{ required: true, message: "Vui lòng chọn icon" }]}
              >
                <Select
                  showSearch
                  placeholder="Chọn icon"
                  style={{ width: "100%", height: 40 }}
                  optionLabelProp="label"
                  filterOption={(input, option) =>
                    String(option?.label ?? "")
                      .toLowerCase()
                      .includes(input.toLowerCase())
                  }
                >
                  {iconNames.map((name) => {
                    const IconComponent = (Icons as any)[name];
                    return (
                      <Select.Option key={name} value={name} label={name}>
                        <Space>
                          <IconComponent style={{ fontSize: 18 }} />
                          {name}
                        </Space>
                      </Select.Option>
                    );
                  })}
                </Select>
              </Form.Item>
            </Col>
          )}

          <Col span={24}>
            <Form.Item name="isActivated" label="Trạng thái" initialValue={1}>
              <Select style={{ width: "100%", height: "40px" }}>
                <Select.Option value={0}>
                  <Tag color="red">Chưa hoạt động</Tag>
                </Select.Option>
                <Select.Option value={1}>
                  <Tag color="green">Hoạt động</Tag>
                </Select.Option>
              </Select>
            </Form.Item>
          </Col>

          <Divider />

          <Col span={24}>
            <Form.Item>
              <Space style={{ float: "right" }}>
                <Button icon={<CloseOutlined />} htmlType="reset">
                  Hủy
                </Button>
                <Button icon={<CheckOutlined />} type="primary" htmlType="submit">
                  Xác nhận
                </Button>
              </Space>
            </Form.Item>
          </Col>
        </Row>
      </Form>
    </Spin>
  );
}
export const NewAndUpdateMenu = WithErrorBoundaryCustom(_NewAndUpdateMenu);
