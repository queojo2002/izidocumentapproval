import { CloseOutlined, EditOutlined, MinusOutlined, PlusOutlined, SaveOutlined } from "@ant-design/icons";
import {
  Button,
  Checkbox,
  DatePicker,
  Input,
  InputNumber,
  message,
  Popconfirm,
  Radio,
  Select,
  Space,
  Table,
  Tooltip
} from "antd";
import { FormInstance } from "antd/lib";
import * as React from "react";
import { useState } from "react";
import { useGetAppByIdQuery } from "~/API/services/App.service";
import { AppFieldDTO } from "~/models/AppFieldDTO";
import { FieldType } from "~/models/FieldTypeDTO";
import { ListUnitDynamic, ListUserDynamic, LocationDynamic, LookupDynamic } from "../../features/app";
import { CategoryListDynamic } from "../../features/app/components/FormDynamicComponents/CategoryListDynamic";
import { normFile, UploadAnyFileForm } from "../UploadService";
import { EditableFormItem } from "./EditableFormItem";
interface EditableDynamicTableProps {
  dataDynamic: any[];
  appFieldsDetails: AppFieldDTO[];
  isLinked: boolean;
  form: FormInstance;
  add: () => void;
  remove: (index: number) => void;
  parentName: string;
  setIsEdit: (value: boolean) => void;
  viewOnly?: boolean;
}

export const EditableDynamicTable: React.FC<EditableDynamicTableProps> = (props) => {
  const { dataDynamic, appFieldsDetails, form, add, remove, parentName, setIsEdit, viewOnly } = props;

  const [editingIndex, setEditingIndex] = useState<number | undefined>(undefined);
  const [isNewAppFieldDetail, setIsNewAppFieldDetail] = useState<boolean>(false);
  const { data: ListAppByAppId } = useGetAppByIdQuery({
    idApp: appFieldsDetails[0]?.appId ?? ""
  });

  const addAppFieldDetail = () => {
    add();
    setEditingIndex(dataDynamic.length);
    setIsNewAppFieldDetail(true);
    setIsEdit(true);
  };

  const onSave = (index: number) => {
    const fieldNames = appFieldsDetails.map((f) => [parentName, index, f.key]);

    appFieldsDetails.forEach((f) => {
      if (f.field.type === FieldType.Location) {
        fieldNames.push([parentName, index, f.key, "province"]);
        fieldNames.push([parentName, index, f.key, "ward"]);
      } else if (f.field.type === FieldType.Category) {
        fieldNames.push([parentName, index, f.key]);
        fieldNames.push([parentName, index, `Id_${f.key}`]);
      } else {
        fieldNames.push([parentName, index, f.key]);
      }
    });

    form
      .validateFields(fieldNames)
      .then(() => {
        setIsNewAppFieldDetail(false);
        setEditingIndex(undefined);
        setIsEdit(false);
      })
      .catch((error: any) => {
        console.log(error.errorFields);
      });
  };

  const onCancel = (index: number) => {
    if (isNewAppFieldDetail) {
      remove(index);
    } else {
      form.resetFields([[index, "key"]]);
    }

    setIsNewAppFieldDetail(false);
    setEditingIndex(undefined);
    setIsEdit(false);
  };
  const columns = [
    ...appFieldsDetails.map((item) => ({
      title: item.name,
      key: item.key,
      dataIndex: item.key,
      width: 125,
      render: (value: any, row: any, index: number) => {
        const { name, options, maxLength, min, max, picker, isMultiple, appIdLookup, categoryId } = item;
        const { type } = item.field;
        switch (type) {
          case FieldType.Email:
            return (
              <EditableFormItem
                name={[index, item.key]}
                editing={index === editingIndex}
                className={"ant-form-item-no-bottom-margin"}
                rules={[{ required: item.isRequired, message: `Vui lòng nhập ${name}` }]}
                fieldType={type}
              >
                <Input style={{ width: "250px" }} type="email" maxLength={250} placeholder="Nhập email..." />
              </EditableFormItem>
            );
          case FieldType.Phone:
            return (
              <EditableFormItem
                name={[index, item.key]}
                editing={index === editingIndex}
                className={"ant-form-item-no-bottom-margin"}
                rules={[
                  { required: item.isRequired, message: "Vui lòng nhập số điện thoại" },
                  {
                    pattern: /^[0-9]{10,11}$/,
                    message: "Số điện thoại không hợp lệ (10-11 số)"
                  }
                ]}
                fieldType={type}
              >
                <Input style={{ width: "250px" }} type="tel" maxLength={11} placeholder="Nhập số điện thoại..." />
              </EditableFormItem>
            );
          case FieldType.Dropdown:
            return (
              <EditableFormItem
                name={[index, item.key]}
                editing={index === editingIndex}
                className={"ant-form-item-no-bottom-margin"}
                rules={[{ required: item.isRequired, message: `Vui lòng chọn ${name}` }]}
                fieldType={type}
                options={options}
              >
                <Select>
                  {options?.map((option: any) => (
                    <Select.Option key={option.id} value={option.value}>
                      {option.label}
                    </Select.Option>
                  ))}
                </Select>
              </EditableFormItem>
            );
          case FieldType.Radio:
            return (
              <EditableFormItem
                name={[index, item.key]}
                editing={index === editingIndex}
                className={"ant-form-item-no-bottom-margin"}
                rules={[{ required: item.isRequired, message: `Vui lòng chọn ${name}` }]}
                fieldType={type}
                options={options}
              >
                <Radio.Group>
                  {options?.map((option: any) => (
                    <Radio key={option.id} value={option.value}>
                      {option.label}
                    </Radio>
                  ))}
                </Radio.Group>
              </EditableFormItem>
            );
          case FieldType.Checkbox:
            return (
              <EditableFormItem
                name={[index, item.key]}
                editing={index === editingIndex}
                className={"ant-form-item-no-bottom-margin"}
                rules={[{ required: item.isRequired, message: `Vui lòng chọn ${name}` }]}
                fieldType={type}
                options={options}
              >
                <Checkbox.Group
                  options={options?.map((option: any) => ({
                    label: option.label,
                    value: option.value
                  }))}
                />
              </EditableFormItem>
            );
          case FieldType.DateTime:
            return (
              <EditableFormItem
                name={[index, item.key]}
                editing={index === editingIndex}
                className={"ant-form-item-no-bottom-margin"}
                rules={[{ required: item.isRequired, message: `Vui lòng chọn ${name}` }]}
                fieldType={type}
                picker={picker ?? undefined}
              >
                <DatePicker
                  format={
                    picker === "date"
                      ? "DD-MM-YYYY"
                      : picker === "time"
                      ? "HH:mm:ss"
                      : picker === "year"
                      ? "YYYY"
                      : picker === "month"
                      ? "MM-YYYY"
                      : picker === "quarter"
                      ? "Q-YYYY"
                      : "DD-MM-YYYY HH:mm:ss"
                  }
                  style={{ width: "250px" }}
                  placeholder="Chọn ngày giờ..."
                  picker={picker as any}
                />
              </EditableFormItem>
            );
          case FieldType.Text:
            return (
              <EditableFormItem
                name={[index, item.key]}
                editing={index === editingIndex}
                className={"ant-form-item-no-bottom-margin"}
                rules={[{ required: item.isRequired, message: "Vui lòng nhập" }]}
                fieldType={type}
              >
                <Input
                  style={{ width: "250px" }}
                  type="text"
                  maxLength={maxLength ?? 0}
                  placeholder={`Nhập nội dung của ${item.name} vào đây`}
                />
              </EditableFormItem>
            );
          case FieldType.Number:
            return (
              <EditableFormItem
                name={[index, item.key]}
                editing={index === editingIndex}
                className={"ant-form-item-no-bottom-margin"}
                rules={[{ required: item.isRequired, message: `Vui lòng nhập ${name}` }]}
                fieldType={type}
              >
                <InputNumber
                  min={min ?? -2147483648}
                  max={max ?? 2147483647}
                  placeholder={`Nhập giá trị của ${item.name} vào đây`}
                  style={{ width: "150px" }}
                />
              </EditableFormItem>
            );
          case FieldType.TextArea:
            return (
              <EditableFormItem
                name={[index, item.key]}
                editing={index === editingIndex}
                className={"ant-form-item-no-bottom-margin"}
                rules={[{ required: item.isRequired, message: "Vui lòng nhập" }]}
                fieldType={type}
              >
                <Input.TextArea
                  rows={4}
                  maxLength={maxLength ?? 0}
                  placeholder={`Nhập nội dung của ${item.name} vào đây`}
                />
              </EditableFormItem>
            );
          case FieldType.File:
            return (
              <EditableFormItem
                name={[index, item.key]}
                editing={index === editingIndex}
                className={"ant-form-item-no-bottom-margin"}
                rules={[
                  { required: item.isRequired, message: "Vui lòng chọn" },
                  {
                    validator: (_, value) => {
                      if (value && value.length > 0) {
                        const hasInvalid = value.some((item: any) => item.status !== "done");
                        if (hasInvalid) {
                          return Promise.reject(new Error("Có tệp chưa tải lên xong hoặc bị lỗi."));
                        }
                        return Promise.resolve();
                      }
                      return Promise.resolve();
                    }
                  }
                ]}
                getValueFromEvent={normFile}
                valuePropName="fileList"
                fieldType={type}
              >
                <UploadAnyFileForm multiple />
              </EditableFormItem>
            );
          case FieldType.Percent:
            return (
              <EditableFormItem
                name={[index, item.key]}
                editing={index === editingIndex}
                className={"ant-form-item-no-bottom-margin"}
                rules={[{ required: item.isRequired, message: "Vui lòng nhập" }]}
                fieldType={type}
              >
                <InputNumber
                  min={0}
                  max={999.99}
                  addonAfter="%"
                  placeholder="Nhập giá trị của %"
                  style={{ width: "150px" }}
                  precision={2}
                  step={0.01}
                />
              </EditableFormItem>
            );
          case FieldType.Currency:
            return (
              <EditableFormItem
                name={[index, item.key]}
                editing={index === editingIndex}
                className={"ant-form-item-no-bottom-margin"}
                rules={[{ required: item.isRequired, message: "Vui lòng nhập" }]}
                fieldType={type}
              >
                <InputNumber
                  max={Number.MAX_SAFE_INTEGER}
                  placeholder="Nhập giá trị của VND"
                  style={{ width: 200 }}
                  precision={2}
                  formatter={(value) => `${value}`.replace(/\B(?=(\d{3})+(?!\d))/g, ",")}
                  parser={(value) => Number(value?.replace(/\$\s?|(,*)/g, ""))}
                  addonAfter="VND"
                />
              </EditableFormItem>
            );
          case FieldType.Decimal:
            return (
              <EditableFormItem
                name={[index, item.key]}
                editing={index === editingIndex}
                className={"ant-form-item-no-bottom-margin"}
                rules={[{ required: item.isRequired, message: "Vui lòng nhập" }]}
                fieldType={type}
              >
                <InputNumber stringMode style={{ width: "250px" }} placeholder="Nhập giá trị" />
              </EditableFormItem>
            );
          case FieldType.Calculate:
            return (
              <EditableFormItem
                name={[index, item.key]}
                editing={index === editingIndex}
                className={"ant-form-item-no-bottom-margin"}
                rules={[{ required: item.isRequired, message: "Vui lòng nhập" }]}
                fieldType={type}
              >
                <InputNumber
                  stringMode
                  style={{ width: "250px" }}
                  disabled
                  formatter={(value) => `${value}`.replace(/\B(?=(\d{3})+(?!\d))/g, ",")}
                  parser={(value) => Number(value?.replace(/\$\s?|(,*)/g, ""))}
                />
              </EditableFormItem>
            );
          case FieldType.Lookup:
            return (
              <EditableFormItem
                name={[index, item.key]}
                editing={index === editingIndex}
                className={"ant-form-item-no-bottom-margin"}
                initialValue={null}
                rules={[{ required: item.isRequired, message: `Vui lòng chọn ${name}` }]}
                fieldType={type}
              >
                <LookupDynamic
                  appIdLookup={appIdLookup ?? undefined}
                  isMultiple={isMultiple ?? false}
                  value={form.getFieldValue([parentName, index, item.key])}
                  onChange={(value) => form.setFieldValue([parentName, index, item.key], value)}
                />
              </EditableFormItem>
            );
          case FieldType.ListUser:
            return (
              <EditableFormItem
                name={[index, item.key]}
                editing={index === editingIndex}
                className={"ant-form-item-no-bottom-margin"}
                rules={[{ required: item.isRequired, message: `Vui lòng chọn ${name}` }]}
                fieldType={type}
              >
                <ListUserDynamic
                  isMultiple={isMultiple ?? false}
                  value={form.getFieldValue([parentName, index, item.key])}
                  onChange={(value: any) => form.setFieldValue([parentName, index, item.key], value)}
                />
              </EditableFormItem>
            );
          case FieldType.ListUnit:
            return (
              <EditableFormItem
                name={[index, item.key]}
                editing={index === editingIndex}
                className={"ant-form-item-no-bottom-margin"}
                rules={[{ required: item.isRequired, message: `Vui lòng chọn ${name}` }]}
                fieldType={type}
              >
                <ListUnitDynamic
                  isMultiple={isMultiple ?? false}
                  value={form.getFieldValue([parentName, index, item.key])}
                  onChange={(value: any) => form.setFieldValue([parentName, index, item.key], value)}
                />
              </EditableFormItem>
            );
          case FieldType.Category:
            return (
              <EditableFormItem
                name={[index, item.key]}
                editing={index === editingIndex}
                className={"ant-form-item-no-bottom-margin"}
                rules={[{ required: item.isRequired, message: `Vui lòng chọn ${name}` }]}
                fieldType={type}
                categoryId={categoryId ?? ""}
              >
                <CategoryListDynamic
                  categoryId={categoryId ?? ""}
                  value={form.getFieldValue([parentName, index, item.key])}
                  onChange={(value: any) => form.setFieldValue([parentName, index, item.key], value)}
                />
              </EditableFormItem>
            );
          case FieldType.Location:
            return (
              <>
                <EditableFormItem
                  name={[index, item.key, "province"]}
                  editing={index === editingIndex}
                  className={"ant-form-item-no-bottom-margin"}
                  rules={[{ required: item.isRequired, message: `Vui lòng chọn ${name}` }]}
                  fieldType={type}
                  typeLocation="province"
                >
                  <LocationDynamic
                    type="province"
                    value={form.getFieldValue([parentName, index, item.key, "province"])}
                    onChange={(value: any) => {
                      form.setFieldValue([parentName, index, item.key, "province"], value);
                      form.setFieldValue([parentName, index, item.key, "ward"], undefined);
                    }}
                    disabled={viewOnly}
                  />
                </EditableFormItem>
                <EditableFormItem
                  name={[index, item.key, "ward"]}
                  editing={index === editingIndex}
                  className={"ant-form-item-no-bottom-margin"}
                  rules={[{ required: item.isRequired, message: `Vui lòng chọn ${name}` }]}
                  fieldType={type}
                  hidden={!form.getFieldValue([parentName, index, item.key, "province"])}
                  typeLocation="ward"
                  provinceId={form.getFieldValue([parentName, index, item.key, "province"])}
                >
                  <LocationDynamic
                    type="ward"
                    provinceId={form.getFieldValue([parentName, index, item.key, "province"])}
                    onChange={(value: any) => {
                      form.setFields([
                        {
                          name: [parentName, index, item.key, "ward"],
                          value: value
                        }
                      ]);
                    }}
                    disabled={!form.getFieldValue([parentName, index, item.key, "province"]) || viewOnly}
                  />
                </EditableFormItem>
              </>
            );
        }
      }
    })),
    // ...(isLinked
    //   ? [
    //       {
    //         title: "Trạng thái liên kết",
    //         dataIndex: "IsLinked",
    //         key: "IsLinked",
    //         width: 100,
    //         align: "center",
    //         render: (value: any, record: any, index: number) => {
    //           const isLinked = form.getFieldValue([parentName, index, "IsLinked"]);
    //           return isLinked && isLinked === true ? (
    //             <Tag color="green">Đã liên kết</Tag>
    //           ) : (
    //             <Tag color="red">Chưa liên kết</Tag>
    //           );
    //         }
    //       }
    //     ]
    //   : []),
    {
      title: "Hành động",
      dataIndex: "action",
      width: "4%",
      align: "center",
      fixed: "right",
      render: (value: any, row: any, index: number) => {
        if (index === editingIndex) {
          return (
            <Space direction="horizontal" style={{ width: "100%", justifyContent: "center" }}>
              <Tooltip title="Lưu dữ liệu">
                <Button
                  icon={<SaveOutlined />}
                  type={"primary"}
                  style={{ paddingLeft: 5, paddingTop: 3 }}
                  onClick={() => onSave(index)}
                />
              </Tooltip>
              <Tooltip title="Hủy thao tác">
                <Button
                  style={{ paddingLeft: 4, paddingTop: 4 }}
                  icon={<CloseOutlined />}
                  onClick={() => onCancel(index)}
                />
              </Tooltip>
            </Space>
          );
        } else {
          return (
            <Space direction="horizontal" style={{ width: "100%", justifyContent: "center" }}>
              <Button
                icon={<EditOutlined />}
                style={{ paddingLeft: 4, paddingTop: 3 }}
                disabled={editingIndex !== undefined || viewOnly}
                onClick={() => {
                  setEditingIndex(index);
                  setIsEdit(true);
                }}
              />
              <Popconfirm title="Are you sure？" okText="Yes" cancelText="No" onConfirm={() => remove(index)}>
                <Button
                  danger
                  style={{ paddingLeft: 5, paddingTop: 3 }}
                  icon={<MinusOutlined />}
                  type={"primary"}
                  disabled={editingIndex !== undefined || viewOnly}
                />
              </Popconfirm>
            </Space>
          );
        }
      }
    }
  ];

  return (
    <Table
      scroll={{ x: "max-content" }}
      dataSource={dataDynamic}
      pagination={false}
      columns={columns as any}
      footer={() => (
        <Space direction="horizontal" style={{ width: "100%", justifyContent: "start" }}>
          <Button
            onClick={() => {
              if (ListAppByAppId?.payload.status === 0) {
                message.warning(
                  `Ứng dụng ${ListAppByAppId?.payload.appName} đã bị khóa, không thể thêm mới trường dữ liệu`
                );
                return;
              }
              addAppFieldDetail();
            }}
            disabled={editingIndex !== undefined || viewOnly}
          >
            <PlusOutlined /> Thêm mới
          </Button>
        </Space>
      )}
      summary={() => {
        // if (!appFieldsDetails.find((f) => f.field.type === FieldType.Calculate)) {
        //   return;
        // }
        const values = form.getFieldsValue()?.[parentName] || [];

        return (
          <Table.Summary.Row>
            {columns.map((col, colIndex) => {
              const appField = appFieldsDetails.find((f) => f.key === col.dataIndex);

              if (appField?.field?.type === FieldType.Currency) {
                if (Array.isArray(values) && values.length === 0) {
                  return <Table.Summary.Cell key={colIndex} index={colIndex} />;
                }
                const total = values.reduce((sum: number, row: any) => sum + (Number(row?.[col.dataIndex]) || 0), 0);

                return (
                  <Table.Summary.Cell key={colIndex} index={colIndex}>
                    <strong>
                      Tổng:{" "}
                      {Number(total)
                        .toFixed(2)
                        .replace(/\B(?=(\d{3})+(?!\d))/g, ",")}
                    </strong>
                  </Table.Summary.Cell>
                );
              } else if (appField?.field?.type === FieldType.Calculate) {
                if (Array.isArray(values) && values.length === 0) {
                  return <Table.Summary.Cell key={colIndex} index={colIndex} />;
                }
                const total = values.reduce((sum: number, row: any) => sum + (Number(row?.[col.dataIndex]) || 0), 0);

                return (
                  <Table.Summary.Cell key={colIndex} index={colIndex}>
                    <strong>
                      Tổng:{" "}
                      {Number(total)
                        .toFixed(2)
                        .replace(/\B(?=(\d{3})+(?!\d))/g, ",")}
                    </strong>
                  </Table.Summary.Cell>
                );
              }

              return <Table.Summary.Cell key={colIndex} index={colIndex} />;
            })}
          </Table.Summary.Row>
        );
      }}
    />
  );
};
