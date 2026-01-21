import {
  CheckOutlined,
  CloseOutlined,
  DeleteOutlined,
  EditOutlined,
  PlusOutlined,
  ReloadOutlined,
  SaveOutlined
} from "@ant-design/icons";
import WithErrorBoundaryCustom from "@units/errorBounDary/WithErrorBoundaryCustom";

import {
  Alert,
  Button,
  Card,
  Col,
  DatePicker,
  Divider,
  Form,
  Input,
  InputNumber,
  Popconfirm,
  Radio,
  Row,
  Select,
  Space,
  Spin,
  Switch,
  Table,
  TableColumnsType,
  Tabs,
  Tag,
  TreeSelect
} from "antd";
import TextArea from "antd/es/input/TextArea";
import { TableProps } from "antd/lib";
import { useEffect, useState } from "react";
import { useGetListAppQuery } from "~/API/services/App.service";
import {
  useDeleteAppFieldMutation,
  useGetAppFieldByAppIdQuery,
  useGetCustomAppFieldByAppIdQuery,
  useInsertAppFieldMutation
} from "~/API/services/AppField.service";
import { useGetListCategoriesQuery } from "~/API/services/Category.service";
import { useGetListCategoryItemQuery } from "~/API/services/CategoryItem.service";
import { useGetListFieldQuery } from "~/API/services/Field.service";
import { useGetListUnitQuery } from "~/API/services/UnitApis.service";
import { useGetListUserQuery } from "~/API/services/UserApis.service";
import { AppDTO } from "~/models/AppDTO";
import { AppFieldDTO } from "~/models/AppFieldDTO";
import { AppFieldTypeDTO } from "~/models/AppFieldTypeDTO";
import { CategoryDTO } from "~/models/CategoryDTO";
import { CategoryItemDTO } from "~/models/CategoryItemDTO";
import { FieldType, FieldTypeLabels } from "~/models/FieldTypeDTO";
import { UnitDTO } from "~/models/unitDto";
import { UserDTO } from "~/models/userDto";
import { HandleError, ModalContent } from "~/package/admin/components";
import { arrayToTree, renderTree } from "../../unit";
import { AutoDataLinkConfig } from "./AutoDataLinkConfig";
import { MappingConfig } from "./MappingConfig";
import PrinterApp from "./PrinterApp";
import { SectionContent } from "./SectionContent";
import { SecurityConfig } from "./SecurityConfig";
import { UpdateAppField } from "./UpdateAppField";
import { WorkflowConfig } from "./WorkflowConfig";

interface IProps {
  setVisible: (value: boolean) => void;
  appId?: string;
  type?: AppFieldTypeDTO;
  appData: AppDTO;
}

function _NewAndUpdateAppField(props: IProps) {
  const { appId, setVisible, type, appData } = props;
  const [form] = Form.useForm();
  const [id, setId] = useState<string | undefined>(undefined);
  const [fieldType, setFieldType] = useState<FieldType | undefined>(undefined);
  const [selectedRowKeys, setSelectedRowKeys] = useState<React.Key[]>([]);
  const [listUnitTree, setListUnitTree] = useState<UnitDTO[]>([]);
  const [isOpenAddData, setIsOpenAddData] = useState<boolean>(false);
  const [isAddingOption, setIsAddingOption] = useState(false);
  const categoryId = Form.useWatch("categoryId", form);
  const isMultiple = Form.useWatch("isMultiple", form);
  const [unitMode, setUnitMode] = useState<"creator" | "list">("creator");
  const [optionsState, setOptionsState] = useState<any[]>([]);
  const [newAppField, { isLoading: LoadingInsertAppField }] = useInsertAppFieldMutation();
  const [deleteAppField, { isLoading: LoadingDeleteAppField }] = useDeleteAppFieldMutation();
  const [activeKey, setActiveKey] = useState<string>("1");
  const [pagination, setPagination] = useState({
    current: 1,
    pageSize: 5
  });

  const onSelectChange = (newSelectedRowKeys: React.Key[]) => {
    setSelectedRowKeys(newSelectedRowKeys);
  };

  const rowSelection = {
    selectedRowKeys,
    onChange: onSelectChange
  };

  const { data: ListField, isLoading: LoadingListField } = useGetListFieldQuery({
    pageSize: 0,
    pageNumber: 0
  });

  const {
    data: ListAppField,
    isLoading: LoadingListAppField,
    isFetching: FetchingListAppField,
    refetch: refetchListAppField
  } = useGetAppFieldByAppIdQuery(
    { appId: appId! },
    {
      skip: !appId
    }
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
  const { data: ListCategoryItem } = useGetListCategoryItemQuery(
    {
      pageSize: 0,
      pageNumber: 0,
      categoryId: categoryId!
    },
    { skip: !categoryId }
  );

  const { refetch: refetchAppFieldByAppId } = useGetCustomAppFieldByAppIdQuery(
    {
      appId: appId!
    },
    {
      skip: !appId
    }
  );

  const { data: ListCategory, isLoading: LoadingListCategory } = useGetListCategoriesQuery({
    pageNumber: 0,
    pageSize: 0,
    searchTerm: ""
  });

  const columns: TableColumnsType<AppFieldDTO> = [
    {
      title: "Tên hiển thị",
      dataIndex: "name",
      key: "name",
      width: 100,
      fixed: "left"
    },
    {
      title: "Trường dữ liệu",
      dataIndex: "fieldId",
      key: "fieldId",
      render: (fieldId) => (
        <div style={{ whiteSpace: "break-spaces", width: "100%" }}>
          {fieldId ? FieldTypeLabels[ListField?.listPayload?.find((item) => item.id === fieldId)?.type ?? 1] : null}
        </div>
      )
    },
    {
      title: "Mã trường dữ liệu",
      dataIndex: "key",
      key: "key"
    },
    {
      title: "Bắt buộc",
      dataIndex: "isRequired",
      key: "isRequired",
      width: 20,
      render: (text) => (!text ? <Tag color={"error"}>Không</Tag> : <Tag color={"success"}>Có</Tag>)
    },
    {
      title: "Hiệu chỉnh",
      dataIndex: "Action",
      key: "Action",
      align: "center",
      width: "5%",
      fixed: "right",
      render: (_: any, record: any) => (
        <Space size="middle">
          <Button
            type="default"
            icon={<EditOutlined />}
            style={{ width: 35, height: 30, paddingLeft: 3, paddingTop: 3 }}
            onClick={() => {
              setId(record.id);
              setIsOpenAddData(true);
            }}
          />
        </Space>
      )
    }
  ];

  const propsTable: TableProps<AppFieldDTO> = {
    scroll: {
      x: "max-content"
    },
    bordered: true,
    rowKey: (record) => record.id,
    columns: columns.map((item) => ({
      ellipsis: true,
      width: 150,
      ...item
    })),
    rowSelection: rowSelection,
    dataSource: ListAppField?.listPayload,
    loading: LoadingListAppField,
    size: "middle",
    pagination: {
      current: pagination.current,
      pageSize: pagination.pageSize,
      total: ListAppField?.totalElement,
      showSizeChanger: true,
      onChange: (current, pageSize) => {
        setPagination({
          current,
          pageSize
        });
      },
      onShowSizeChange: (current, pageSize) => {
        setPagination({
          current,
          pageSize
        });
      },
      showTotal: (total, range) => `${range[0]}-${range[1]} of ${total} fields`
    }
  };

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

      const result = await newAppField({
        AppField: basePayload
      }).unwrap();

      if (result.success) {
        setId(undefined);
        setFieldType(undefined);
        form.resetFields();
      }

      await refetchAppFieldByAppId();
    } catch (error: any) {
      await HandleError(error);
    } finally {
      refetchListAppField();
    }
  };
  useEffect(() => {
    if (ListUnit?.listPayload) {
      setListUnitTree(arrayToTree(ListUnit.listPayload));
    }
  }, [ListUnit]);
  useEffect(() => {
    form.resetFields(["defaultValue"]);
  }, [fieldType]);
  const FormContent = () => (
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
              options={ListField?.listPayload
                ?.filter((item) => (type === AppFieldTypeDTO.Details ? ![FieldType.Details].includes(item.type) : true))
                .map((item) => ({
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
                <InputNumber
                  style={{ width: "100%" }}
                  min={-2147483648}
                  max={2147483647}
                  placeholder="Giá trị tối thiểu"
                />
              </Form.Item>
            </Col>

            <Col span={12}>
              <Form.Item name="max" label="Giá trị tối đa">
                <InputNumber
                  style={{ width: "100%" }}
                  min={-2147483648}
                  max={2147483647}
                  placeholder="Giá trị tối đa"
                />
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
                label="Có cho chọn nhiều dữ liệu hay không?"
                name="isMultiple"
                initialValue={false}
                rules={[{ required: true, message: "Vui lòng chọn có cho chọn nhiều dữ liệu hay không?" }]}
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

        {fieldType === FieldType.ListUser && (
          <>
            <Col span={24}>
              <Form.Item
                label="Có cho chọn nhiều dữ liệu hay không?"
                name="isMultiple"
                initialValue={false}
                valuePropName="checked"
                rules={[{ required: true, message: "Vui lòng chọn có cho chọn nhiều dữ liệu hay không?" }]}
              >
                <Switch checkedChildren="Có" unCheckedChildren="Không" />
              </Form.Item>
            </Col>
          </>
        )}

        {fieldType === FieldType.ListUnit && (
          <>
            <Col span={24}>
              <Form.Item
                label="Có cho chọn nhiều dữ liệu hay không?"
                name="isMultiple"
                initialValue={false}
                valuePropName="checked"
              >
                <Switch checkedChildren="Có" unCheckedChildren="Không" />
              </Form.Item>
            </Col>
          </>
        )}

        {fieldType === FieldType.Category && (
          <Col span={24}>
            <Form.Item
              name="categoryId"
              label="Chọn danh mục"
              rules={[{ required: true, message: "Vui lòng chọn danh mục" }]}
            >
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
              <DatePicker style={{ width: "100%" }} />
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

        <Col span={8}>
          <Form.Item name="isRequired" label="Bắt buộc hay không" valuePropName="checked" initialValue={false}>
            <Switch checkedChildren="Có" unCheckedChildren="Không" />
          </Form.Item>
        </Col>

        <Divider />

        <Col span={24}>
          <Form.Item>
            <Space style={{ float: "right" }}>
              <Button
                icon={<CloseOutlined />}
                htmlType="reset"
                onClick={() => {
                  setId(undefined);
                  form.resetFields();
                  setVisible(false);
                }}
              >
                Hủy
              </Button>
              <Button icon={<CheckOutlined />} type="primary" htmlType="submit" loading={LoadingInsertAppField}>
                Xác nhận
              </Button>
            </Space>
          </Form.Item>
        </Col>
      </Row>
    </Form>
  );

  const TableContent = () => (
    <>
      <Col span={24} style={{ paddingBottom: 20 }}>
        <Space>
          <Popconfirm
            title="Bạn có chắc chắn không ?"
            okText="Có"
            cancelText="Không"
            disabled={!(selectedRowKeys.length > 0)}
            onConfirm={async () => {
              try {
                const result = await deleteAppField({ listId: selectedRowKeys as string[] }).unwrap();
                if (result.success) {
                  await refetchAppFieldByAppId();
                  return setSelectedRowKeys([]);
                }
              } catch (e: any) {
                await HandleError(e);
              }
            }}
          >
            <Button
              danger
              type="primary"
              loading={LoadingDeleteAppField}
              disabled={!(selectedRowKeys.length > 0)}
              icon={<DeleteOutlined />}
            >
              Xóa {selectedRowKeys.length} mục
            </Button>
          </Popconfirm>
          <Button type="primary" icon={<ReloadOutlined />} onClick={() => refetchListAppField()}>
            Tải lại
          </Button>
        </Space>
      </Col>
      <Col span={24}>
        <Table {...propsTable} />
      </Col>
    </>
  );

  const AllContentAddNew = () => (
    <Row gutter={[16, 16]} align="stretch">
      <Col span={24}>
        <Alert
          message={
            <>
              Lưu ý: Khi đã cấu hình xong trường dữ liệu bạn cần <b>Nhóm trường dữ liệu</b> để sắp xếp và hiển thị cho
              người dùng nhìn thấy.
            </>
          }
          type="info"
          showIcon
        />
      </Col>
      <Col span={10}>
        <Card style={{ height: "100%" }}>
          <FormContent />
        </Card>
      </Col>

      <Col span={2} style={{ display: "flex", justifyContent: "center" }}>
        <Divider type="vertical" style={{ height: "100%" }} />
      </Col>

      <Col span={12}>
        <Card style={{ height: "100%" }}>
          <TableContent />
        </Card>
      </Col>

      <Divider orientation="left">Nhóm trường dữ liệu</Divider>
      <Col span={24}>
        <SectionContent appId={appId} />
      </Col>
    </Row>
  );

  return (
    <Spin
      spinning={
        LoadingListField ||
        LoadingListAppField ||
        LoadingListApp ||
        LoadingListCategory ||
        LoadingInsertAppField ||
        LoadingDeleteAppField ||
        FetchingListAppField
      }
    >
      <ModalContent
        visible={isOpenAddData}
        setVisible={setIsOpenAddData}
        title={"Chỉnh sửa trường dữ liệu"}
        width={"1000px"}
      >
        <UpdateAppField appFieldId={id} setVisible={setIsOpenAddData} appId={appId} />
      </ModalContent>

      <Tabs
        activeKey={activeKey}
        onChange={(key) => {
          setActiveKey(key);
        }}
        destroyInactiveTabPane={true}
        items={[
          {
            key: "1",
            label: "Cấu hình chung",
            children: <AllContentAddNew />
          },
          {
            key: "2",
            label: "Cấu hình quy trình",
            children: <WorkflowConfig appId={appId} setVisible={() => {}} />,
            disabled: type === AppFieldTypeDTO.Details
          },
          {
            key: "3",
            label: "Cấu hình phân quyền",
            children: <SecurityConfig appId={appId} setVisible={() => {}} />,
            disabled: type === AppFieldTypeDTO.Details
          },
          {
            key: "4",
            label: "Cấu hình sinh dữ liệu",
            children: <AutoDataLinkConfig appId={appId} />,
            disabled: type === AppFieldTypeDTO.Details
          },
          ...(appData?.isMapping
            ? [
                {
                  key: "5",
                  label: "Cấu hình ánh xạ sổ nhật ký",
                  children: <MappingConfig appId={appId} />
                }
              ]
            : []),
          {
            key: "6",
            label: "Cấu hình mẫu in",
            children: <PrinterApp id={appId} setVisible={() => {}} />,
            disabled: type === AppFieldTypeDTO.Details
          }
        ]}
      />
    </Spin>
  );
}
export const NewAndUpdateAppField = WithErrorBoundaryCustom(_NewAndUpdateAppField);
