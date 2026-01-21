import { CheckOutlined, CloseOutlined, DeleteOutlined, PlusOutlined, SaveOutlined } from "@ant-design/icons";
import WithErrorBoundaryCustom from "@units/errorBounDary/WithErrorBoundaryCustom";
import {
  Button,
  Col,
  DatePicker,
  Divider,
  Form,
  Input,
  InputNumber,
  Radio,
  Row,
  Select,
  Space,
  Spin,
  Switch,
  Table,
  TreeSelect
} from "antd";
import TextArea from "antd/lib/input/TextArea";
import dayjs from "dayjs";
import { useEffect, useState } from "react";
import { useGetListAppQuery } from "~/API/services/App.service";
import {
  useGetAppFieldByIdQuery,
  useGetCustomAppFieldByAppIdQuery,
  useUpdateAppFieldMutation
} from "~/API/services/AppField.service";
import { useGetListCategoriesQuery } from "~/API/services/Category.service";
import { useGetListCategoryItemQuery } from "~/API/services/CategoryItem.service";
import { useGetListFieldQuery } from "~/API/services/Field.service";
import { useGetListUnitQuery } from "~/API/services/UnitApis.service";
import { useGetListUserQuery } from "~/API/services/UserApis.service";
import { AppFieldTypeDTO } from "~/models/AppFieldTypeDTO";
import { CategoryDTO } from "~/models/CategoryDTO";
import { CategoryItemDTO } from "~/models/CategoryItemDTO";
import { FieldType, FieldTypeLabels } from "~/models/FieldTypeDTO";
import { UnitDTO } from "~/models/unitDto";
import { UserDTO } from "~/models/userDto";
import { HandleError } from "~/package/admin/components";
import { arrayToTree, renderTree } from "../../unit";

interface IProps {
  setVisible: (value: boolean) => void;
  appFieldId?: string;
  appId?: string;
}

function _UpdateAppField(props: IProps) {
  const { appFieldId, setVisible, appId } = props;
  const [form] = Form.useForm();
  const [isAddingOption, setIsAddingOption] = useState(false);
  const categoryId = Form.useWatch("categoryId", form);
  const isMultiple = Form.useWatch("isMultiple", form);
  const [unitMode, setUnitMode] = useState<"creator" | "list">("creator");
  const [optionsState, setOptionsState] = useState<any[]>([]);
  const [listUnitTree, setListUnitTree] = useState<UnitDTO[]>([]);
  const [id, setId] = useState<string | undefined>(undefined);
  const [fieldType, setFieldType] = useState<FieldType | undefined>(undefined);
  const [updateAppField, { isLoading: LoadingUpdateAppField }] = useUpdateAppFieldMutation();

  const { data: ListField, isLoading: LoadingListField } = useGetListFieldQuery({
    pageSize: 0,
    pageNumber: 0
  });

  const { data: AppField, isLoading: LoadingAppField } = useGetAppFieldByIdQuery(
    { idAppField: appFieldId! },
    {
      skip: !appFieldId
    }
  );
  const { data: ListCategoryItem } = useGetListCategoryItemQuery(
    {
      pageSize: 0,
      pageNumber: 0,
      categoryId: categoryId!
    },
    { skip: !categoryId }
  );
  const { data: ListApp, isLoading: LoadingListApp } = useGetListAppQuery({
    pageSize: 0,
    pageNumber: 0
  });
  const { data: ListUser, isLoading: LoadingListUsers } = useGetListUserQuery({
    pageSize: 0,
    pageNumber: 0
  });
  const { data: ListUnit, isLoading: LoadingListUnit } = useGetListUnitQuery({
    pageSize: 0,
    pageNumber: 0
  });
  const { refetch: refetchAppFieldByAppId } = useGetCustomAppFieldByAppIdQuery(
    {
      appId: appId!
    },
    {
      skip: !appId
    }
  );

  const { data: ListCategory, isLoading: LoadingListCategory } = useGetListCategoriesQuery({
    pageSize: 0,
    pageNumber: 0,
    searchTerm: ""
  });

  const onFinish = async (payload: any) => {
    try {
      let defaultValue = payload.defaultValue;
      if (Array.isArray(defaultValue)) {
        defaultValue = defaultValue.map((x: any) => x?.value ?? x).join(", ");
      }
      if (unitMode === "creator" && fieldType === FieldType.ListUnit) {
        defaultValue = "CreatorUnit";
      }
      const basePayload = {
        ...payload,
        appId: appId,
        defaultValue: defaultValue,
        sort: payload.sort === "" ? 0 : parseInt(payload.sort as string, 10) || 0,
        options: payload.options
          ? payload.options.map((option: any) => ({
              ...option,
              sortOrder: option.sortOrder === "" ? 0 : parseInt(option.sortOrder as string, 10) || 0
            }))
          : []
      };

      const result = await updateAppField({
        AppField: {
          ...basePayload,
          id
        }
      }).unwrap();

      if (result.success) {
        setId(undefined);
        setFieldType(undefined);
        form.resetFields();
        await refetchAppFieldByAppId();
        setVisible(false);
      }
    } catch (error: any) {
      await HandleError(error);
    }
  };

  useEffect(() => {
    if (appFieldId && AppField) {
      form.setFieldsValue(AppField?.payload);
      setFieldType(AppField?.payload?.field?.type);
      setId(AppField?.payload?.id);
      const isDup = AppField.payload.isDuplicate !== null && AppField.payload.isDuplicate !== undefined;
      let value: any = AppField.payload.defaultValue;
      const multiple = AppField?.payload?.isMultiple;
      if (multiple) {
        setUnitMode("list");
      }
      if (FieldType.ListUser === AppField.payload.field.type) {
        if (multiple) {
          if (typeof value === "string" && value.includes(",")) {
            value = value.split(",").map((x) => x.trim());
          } else if (value) {
            value = [value];
          } else {
            value = [];
          }
        } else {
          if (Array.isArray(value)) {
            value = value[0] ?? null;
          }
        }
      } else if (FieldType.DateTime === AppField.payload.field.type) {
        value = AppField.payload.defaultValue ? dayjs(AppField.payload.defaultValue) : null;
      } else if (FieldType.ListUnit === AppField.payload.field.type) {
        if (multiple) {
          if (typeof value === "string" && value.includes(",")) {
            value = value.split(",").map((x) => x.trim());
          } else if (value) {
            value = [value];
          } else {
            value = [];
          }
        } else {
          if (Array.isArray(value)) {
            value = value[0] ?? null;
          }
        }
      } else if (
        FieldType.Dropdown === AppField.payload.field.type ||
        FieldType.Radio === AppField.payload.field.type ||
        FieldType.Checkbox === AppField.payload.field.type
      ) {
        const options = AppField.payload.options;
        setOptionsState(options);
      }
      form.setFieldsValue({
        ...AppField.payload,
        duplicate: isDup,
        isDuplicate: isDup ? AppField.payload.isDuplicate : null,
        defaultValue: value
      });
    } else {
      form.resetFields();
    }
  }, [AppField, appFieldId, form]);
  useEffect(() => {
    if (ListUnit?.listPayload) {
      setListUnitTree(arrayToTree(ListUnit.listPayload));
    }
  }, [ListUnit]);
  return (
    <Spin spinning={LoadingListField || LoadingAppField || LoadingListApp || LoadingListCategory}>
      <Form
        layout={"vertical"}
        labelCol={{ span: 24 }}
        wrapperCol={{ span: 24 }}
        form={form}
        onFinish={onFinish}
        initialValues={{ required: true }}
      >
        <Row gutter={16}>
          <Form.Item name="appId" label="App ID" initialValue={appId} hidden />

          <Col span={24}>
            <Form.Item
              name="fieldId"
              label="Trường dữ liệu"
              rules={[{ required: true, message: "Vui lòng chọn trường dữ liệu" }]}
            >
              <Select
                disabled
                options={ListField?.listPayload?.map((item) => ({
                  label: (
                    <>
                      Tên trường dữ liệu: <span style={{ color: "red" }}>{item.name}</span> ----- Loại trường dữ liệu:{" "}
                      <span style={{ color: "green" }}>{FieldTypeLabels[item.type]}</span>
                    </>
                  ),
                  value: item.id
                }))}
                onChange={(value) => {
                  setFieldType(ListField?.listPayload?.find((item) => item.id === value)?.type);
                }}
              />
            </Form.Item>
          </Col>

          <Col span={24}>
            <Form.Item
              name="name"
              label="Tên hiển thị"
              rules={[{ required: true, message: "Vui lòng nhập tên hiển thị" }]}
            >
              <Input placeholder="Ví dụ: Tên khách hàng" />
            </Form.Item>
          </Col>

          {fieldType === FieldType.Text && (
            <Col span={24}>
              <Form.Item
                name="maxLength"
                label="Số ký tự tối đa"
                rules={[{ required: true, message: "Vui lòng nhập số ký tự tối đa" }]}
                initialValue={250}
              >
                <InputNumber style={{ width: "100%" }} min={1} max={4000} />
              </Form.Item>
            </Col>
          )}

          {fieldType === FieldType.Number && (
            <>
              <Col span={12}>
                <Form.Item name="min" label="Giá trị tối thiểu">
                  <InputNumber style={{ width: "100%" }} min={-2147483648} max={2147483647} />
                </Form.Item>
              </Col>

              <Col span={12}>
                <Form.Item name="max" label="Giá trị tối đa">
                  <InputNumber style={{ width: "100%" }} min={-2147483648} max={2147483647} />
                </Form.Item>
              </Col>
            </>
          )}

          {(fieldType === FieldType.Radio || fieldType === FieldType.Checkbox || fieldType === FieldType.Dropdown) && (
            <Col span={24}>
              <Form.List name="options">
                {(fields, { add, remove }) => {
                  const handleAdd = () => {
                    const newOptions = form.getFieldValue("options") || [];
                    setOptionsState(newOptions);
                    setIsAddingOption(false);
                  };
                  const handleRemove = (indexToRemove: number) => {
                    remove(indexToRemove);
                    const currentOptions = form.getFieldValue("options") || [];
                    const newOptions = currentOptions.map((item: any, index: number) => ({
                      ...item,
                      sortOrder: index + 1
                    }));
                    form.setFieldsValue({ options: newOptions });
                    setOptionsState(newOptions);
                  };

                  return (
                    <>
                      <Table dataSource={fields} rowKey="key" pagination={false} bordered size="small">
                        <Table.Column
                          title="Tên hiển thị"
                          dataIndex="label"
                          align="center"
                          render={(_, __, index) => (
                            <Form.Item
                              name={[index, "label"]}
                              rules={[{ required: true, message: "Vui lòng nhập tên hiển thị" }]}
                            >
                              <Input />
                            </Form.Item>
                          )}
                        />
                        <Table.Column
                          title="Giá trị"
                          dataIndex="value"
                          align="center"
                          render={(_, __, index) => (
                            <Form.Item
                              name={[index, "value"]}
                              rules={[{ required: true, message: "Vui lòng nhập giá trị" }]}
                            >
                              <Input />
                            </Form.Item>
                          )}
                        />
                        <Table.Column
                          title="Thứ tự"
                          dataIndex="sortOrder"
                          align="center"
                          width={90}
                          render={(_, __, index) => (
                            <Form.Item name={[index, "sortOrder"]}>
                              <InputNumber min={1} style={{ width: "100%" }} />
                            </Form.Item>
                          )}
                        />
                        <Table.Column
                          title="Hành động"
                          key="action"
                          align="center"
                          render={(_, __, index) => (
                            <Space>
                              <Button
                                style={{ paddingLeft: 5, paddingBottom: -5 }}
                                danger
                                icon={<DeleteOutlined />}
                                onClick={() => handleRemove(index)}
                              />
                              <Button
                                type="primary"
                                style={{ paddingLeft: 5, paddingBottom: -5 }}
                                icon={<SaveOutlined />}
                                disabled={!isAddingOption || index !== fields.length - 1}
                                onClick={() => handleAdd()}
                              />
                            </Space>
                          )}
                        />
                      </Table>

                      <Button
                        onClick={() => {
                          const currentOptions = form.getFieldValue("options") || [];
                          add({
                            label: "",
                            value: "",
                            sortOrder: currentOptions.length + 1
                          });
                          setIsAddingOption(true);
                        }}
                        icon={<PlusOutlined />}
                        style={{ marginTop: 20, marginBottom: 20 }}
                        disabled={isAddingOption}
                      >
                        Thêm lựa chọn
                      </Button>
                    </>
                  );
                }}
              </Form.List>
            </Col>
          )}

          {fieldType === FieldType.DateTime && (
            <Col span={24}>
              <Form.Item name="picker" label="Chọn kiểu ngày tháng" initialValue="date">
                <Select
                  options={[
                    { label: "Date (Ngày tháng năm)", value: "date" },
                    { label: "Month (Tháng)", value: "month" },
                    { label: "Quarter (Quý)", value: "quarter" },
                    { label: "Time (Giờ phút giây)", value: "time" },
                    { label: "Week (Tuần)", value: "week" },
                    { label: "Year (Năm)", value: "year" }
                  ]}
                />
              </Form.Item>
            </Col>
          )}

          {fieldType === FieldType.Decimal && (
            <>
              <Col span={24}>
                <Form.Item name="precision" label="Số chữ số thập phân" initialValue={18}>
                  <InputNumber min={1} max={38} style={{ width: "100%" }} />
                </Form.Item>
              </Col>
              <Col span={24}>
                <Form.Item name="scale" label="Số chữ số sau dấu phẩy" initialValue={2}>
                  <InputNumber min={0} max={38} style={{ width: "100%" }} />
                </Form.Item>
              </Col>
            </>
          )}

          {fieldType === FieldType.Calculate && (
            <>
              <Col span={24}>
                <Form.Item
                  name="expression"
                  label="Nhập công thức tính toán (Hỗ trợ các phép tính: +, -, *, /)"
                  rules={[{ required: true, message: "Vui lòng nhập công thức tính toán" }]}
                  tooltip="Mã các column bạn có thể lấy ở bên Tab Danh sách trường dữ liệu"
                >
                  <TextArea placeholder="Ví dụ: [COLUMN_1] + [COLUMN_2] + [COLUMN_3]" rows={3} />
                </Form.Item>
              </Col>
            </>
          )}

          {fieldType === FieldType.Details && (
            <>
              <Col span={24}>
                <Form.Item
                  name="appIdDetails"
                  label="Chọn ứng dụng chi tiết cần hiển thị"
                  initialValue={[]}
                  rules={[{ required: true, message: "Vui lòng chọn ứng dụng chi tiết cần hiển thị" }]}
                >
                  <Select
                    options={ListApp?.listPayload
                      ?.filter((item) => item.type === AppFieldTypeDTO.Details)
                      .map((item) => ({
                        label: item.appName + " - " + item.appCode,
                        value: item.id
                      }))}
                  />
                </Form.Item>
              </Col>
              <Col span={24} hidden>
                <Form.Item
                  hidden
                  name="isLinked"
                  label="Bật chế độ liên kết"
                  valuePropName="checked"
                  initialValue={false}
                  tooltip="Nếu chọn có thì khi dữ liệu của ứng dụng đích được thêm từ ứng dụng nguồn thì dữ liệu của ứng dụng đích sẽ ở chế độ liên kết"
                >
                  <Switch checkedChildren="Có" unCheckedChildren="Không" />
                </Form.Item>
              </Col>
            </>
          )}
          {fieldType === FieldType.ListUser && (
            <Col span={24}>
              <Form.Item name="defaultValue" label="Người dùng mặc định">
                <Select
                  style={{ width: "100%" }}
                  allowClear
                  mode={isMultiple ? "multiple" : undefined}
                  showSearch
                  placeholder="Chọn người dùng"
                  optionFilterProp="children"
                  filterOption={(input, option) => String(option?.children).toLowerCase().includes(input.toLowerCase())}
                  loading={LoadingListUsers}
                >
                  <Select.OptGroup label="Người tạo phiếu">
                    <Select.Option value="CreatorUser">Người tạo phiếu</Select.Option>
                  </Select.OptGroup>

                  <Select.OptGroup label="Người dùng hệ thống">
                    {ListUser?.listPayload?.map((item: UserDTO) => (
                      <Select.Option key={item.id} value={item.id}>
                        {item.fullName} — {item.email}
                      </Select.Option>
                    ))}
                  </Select.OptGroup>
                </Select>
              </Form.Item>
            </Col>
          )}

          {fieldType === FieldType.ListUnit && (
            <Col span={24}>
              <Form.Item label="Đơn vị mặc định">
                <Radio.Group
                  value={unitMode}
                  onChange={(e) => {
                    setUnitMode(e.target.value);
                    if (e.target.value === "creator") {
                      form.setFieldsValue({
                        defaultValue: "CreatorUnit"
                      });
                    } else {
                      form.setFieldsValue({
                        defaultValue: undefined
                      });
                    }
                  }}
                >
                  <Radio value="creator">Đơn vị người tạo</Radio>
                  <Radio value="list">Danh sách đơn vị</Radio>
                </Radio.Group>
              </Form.Item>

              {unitMode === "list" && (
                <Form.Item
                  name="defaultValue"
                  label="Chọn đơn vị"
                  rules={[{ required: true, message: "Vui lòng chọn đơn vị" }]}
                >
                  <TreeSelect
                    placeholder="Chọn đơn vị"
                    loading={LoadingListUnit}
                    showSearch
                    treeNodeFilterProp="title"
                    maxTagCount="responsive"
                    treeLine
                    treeData={renderTree(listUnitTree)}
                    style={{ height: 40, width: "100%" }}
                    treeCheckable={isMultiple}
                    treeCheckStrictly={isMultiple}
                    multiple={isMultiple}
                    allowClear
                  />
                </Form.Item>
              )}
            </Col>
          )}
          {fieldType === FieldType.Lookup && (
            <>
              <Col span={24}>
                <Form.Item
                  name="appIdLookup"
                  label="Chọn ứng dụng đích"
                  initialValue={[]}
                  rules={[{ required: true, message: "Vui lòng chọn ứng dụng đích" }]}
                >
                  <Select
                    options={ListApp?.listPayload
                      ?.filter((item) => item.type === AppFieldTypeDTO.App)
                      .map((item) => ({
                        label: item.appName + " - " + item.appCode,
                        value: item.id
                      }))}
                  />
                </Form.Item>
              </Col>

              <Col span={24}>
                <Form.Item
                  name="isMultiple"
                  label="Có cho chọn nhiều dữ liệu hay không?"
                  valuePropName="checked"
                  rules={[{ required: true, message: "Vui lòng chọn có cho chọn nhiều dữ liệu hay không?" }]}
                >
                  <Switch checkedChildren="Có" unCheckedChildren="Không" />
                </Form.Item>
              </Col>
            </>
          )}

          {fieldType === FieldType.ListUser && (
            <>
              <Col span={24}>
                <Form.Item label="Có cho chọn nhiều dữ liệu hay không?" name="isMultiple" initialValue={false}>
                  <Switch checkedChildren="Có" unCheckedChildren="Không" />
                </Form.Item>
              </Col>
            </>
          )}

          {fieldType === FieldType.ListUnit && (
            <>
              <Col span={24}>
                <Form.Item name="isMultiple" label="Có cho chọn nhiều dữ liệu hay không?" valuePropName="checked">
                  <Switch checkedChildren="Có" unCheckedChildren="Không" />
                </Form.Item>
              </Col>
            </>
          )}

          {fieldType === FieldType.Category && (
            <Col span={24}>
              <Form.Item name="categoryId" label="Chọn danh mục" initialValue={[]}>
                <Select
                  options={ListCategory?.listPayload?.map((item: CategoryDTO) => ({
                    label: item.categoryName + " - " + item.categoryCode,
                    value: item.id
                  }))}
                />
              </Form.Item>
            </Col>
          )}

          <Col span={24}>
            <Form.Item name="sort" label="Số thứ tự" initialValue={0} hidden>
              <InputNumber min={0} style={{ width: "100%" }} />
            </Form.Item>
          </Col>
          {fieldType === FieldType.Text && (
            <Col span={24}>
              <Form.Item name="defaultValue" label="Giá trị mặc định">
                <Input placeholder="Nhập giá trị mặc định" />
              </Form.Item>
            </Col>
          )}

          {fieldType === FieldType.Phone && (
            <Col span={24}>
              <Form.Item name="defaultValue" label="Giá trị mặc định">
                <Input placeholder="Nhập giá trị mặc định" />
              </Form.Item>
            </Col>
          )}
          {fieldType === FieldType.Email && (
            <Col span={24}>
              <Form.Item name="defaultValue" label="Giá trị mặc định">
                <Input placeholder="Nhập giá trị mặc định" />
              </Form.Item>
            </Col>
          )}
          {fieldType === FieldType.TextArea && (
            <Col span={24}>
              <Form.Item name="defaultValue" label="Giá trị mặc định">
                <TextArea placeholder="Nhập giá trị mặc định" />
              </Form.Item>
            </Col>
          )}

          {/* NUMBER */}
          {fieldType === FieldType.Number && (
            <Col span={24}>
              <Form.Item name="defaultValue" label="Giá trị mặc định">
                <InputNumber style={{ width: "100%" }} />
              </Form.Item>
            </Col>
          )}

          {/* DECIMAL */}
          {fieldType === FieldType.Decimal && (
            <Col span={24}>
              <Form.Item name="defaultValue" label="Giá trị mặc định">
                <InputNumber style={{ width: "100%" }} />
              </Form.Item>
            </Col>
          )}

          {/* DATETIME */}
          {fieldType === FieldType.DateTime && (
            <Col span={24}>
              <Form.Item name="defaultValue" label="Ngày mặc định">
                <DatePicker style={{ width: "100%" }} format="DD-MM-YYYY" />
              </Form.Item>
            </Col>
          )}

          {/* RADIO / DROPDOWN / CHECKBOX */}
          {(fieldType === FieldType.Radio || fieldType === FieldType.Checkbox || fieldType === FieldType.Dropdown) && (
            <Col span={24}>
              <Form.Item name="defaultValue" label="Giá trị mặc định">
                <Select
                  mode={fieldType === FieldType.Checkbox ? "multiple" : undefined}
                  options={optionsState.map((o: any) => ({
                    label: o?.label,
                    value: o?.value
                  }))}
                />
              </Form.Item>
            </Col>
          )}

          {/* CATEGORY */}
          {fieldType === FieldType.Category && (
            <Col span={24}>
              <Form.Item name="defaultValue" label="Giá trị mặc định danh mục">
                <Select
                  options={ListCategoryItem?.listPayload?.map((item: CategoryItemDTO) => ({
                    label: item.name + " - " + item.value,
                    value: item.value
                  }))}
                />
              </Form.Item>
            </Col>
          )}

          <Col span={12}>
            <Form.Item name="isRequired" label="Bắt buộc hay không" valuePropName="checked" initialValue={false}>
              <Switch checkedChildren="Có" unCheckedChildren="Không" />
            </Form.Item>
          </Col>

          <Divider />

          <Col span={24}>
            <Form.Item>
              <Space style={{ float: "right" }}>
                <Button
                  htmlType="reset"
                  onClick={() => {
                    setVisible(false);
                    setId(undefined);
                    setFieldType(undefined);
                    form.resetFields();
                  }}
                  icon={<CloseOutlined />}
                >
                  Hủy
                </Button>
                <Button icon={<CheckOutlined />} type="primary" htmlType="submit" loading={LoadingUpdateAppField}>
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
export const UpdateAppField = WithErrorBoundaryCustom(_UpdateAppField);
