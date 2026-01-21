import {
  Checkbox,
  Col,
  Collapse,
  DatePicker,
  Divider,
  Form,
  Input,
  InputNumber,
  message,
  Radio,
  Row,
  Select,
  Spin
} from "antd";
import dayjs from "dayjs";
import { saveAs } from "file-saver";
import { useEffect, useState } from "react";
import { useParams } from "react-router-dom";
import { useGetAppByAppIdQuery, useGetAppByIdQuery } from "~/API/services/App.service";
import { useLazyGetAppFieldByAppCodeQuery } from "~/API/services/AppField.service";
import { useGetListCategoryItemQuery } from "~/API/services/CategoryItem.service";
import { AppFieldWithSectionDTO } from "~/models/AppFieldCustomDTO";
import { AppFieldDTO } from "~/models/AppFieldDTO";
import { FieldType } from "~/models/FieldTypeDTO";
import { HandleError, normFile, UploadAnyFileForm } from "~/package/admin/components";
import { EditableDynamicTable } from "~/package/admin/components/Editable/EditableDynamicTable";
import { CustomUploadFileDragAnyFile } from "~/package/admin/components/UploadService/CustomUploadFileDragAnyFile";
import { ACTION_ITEM } from "~/units/constants";
import WithErrorBoundaryCustom from "~/units/errorBounDary/WithErrorBoundaryCustom";
import { normalizeUploadedFiles } from "~/units/normalizeUploadedFiles";
import { CategoryListDynamic } from "./FormDynamicComponents/CategoryListDynamic";
import { ListUnitDynamic } from "./FormDynamicComponents/ListUnitDynamic";
import { ListUserDynamic } from "./FormDynamicComponents/ListUserDynamic";
import { LocationDynamic } from "./FormDynamicComponents/LocationDynamic";
import { LookupDynamic } from "./FormDynamicComponents/LookupDynamic";
interface IProps {
  //   appFieldCustomData?: AppFieldCustomDTO;
  //   idTableNew?: string;
  //   appId?: string;
  action?: number | null;
}

const _AppViewOnTab: React.FC<IProps> = ({ action }) => {
  const { appId, idTableNew } = useParams<{ appId: string; idTableNew: string }>();
  const [form] = Form.useForm();
  const [, setIsEdit] = useState<boolean>(false);
  const [selectedProvinces, setSelectedProvinces] = useState<Record<string, string | undefined>>({});
  const [isSaveDraft] = useState<boolean>(false);

  const [activeTab] = useState<number>(1);

  const { data: ListAppByAppId } = useGetAppByIdQuery({
    idApp: appId ?? ""
  });
  const [getAppFieldByAppCode, { data: AppFieldByAppCode }] = useLazyGetAppFieldByAppCodeQuery();

  // const refetchAppFieldByAppCode = () => getAppFieldByAppCode({ appCode: appCode!, typeGet: activeTab });

  useEffect(() => {
    if (ListAppByAppId?.payload?.id) {
      getAppFieldByAppCode({ appCode: ListAppByAppId?.payload.appCode!, typeGet: activeTab });
    }
  }, [ListAppByAppId]);
  const appFieldCustomData = AppFieldByAppCode?.payload;

  const firstCategoryId = appFieldCustomData?.appFields?.find((x) => x.categoryId)?.categoryId ?? "";

  const { data: ListCategoryItems } = useGetListCategoryItemQuery({
    categoryId: firstCategoryId,
    pageNumber: 0,
    pageSize: 0
  });

  const {
    data: dataByIdTableNew,
    isLoading: LoadingDataByIdTableNew,
    refetch: refetchDataByIdTableNew
  } = useGetAppByAppIdQuery(
    { appId: appId!, idTableNew: idTableNew! },
    {
      skip: !appId || !idTableNew
    }
  );

  //
  const onFinish = async (payload: any) => {
    try {
      payload.Status = isSaveDraft || (appId && idTableNew) ? 0 : 1;

      if (payload.Attachment) {
        const fileList = payload.Attachment;
        if (!Array.isArray(fileList) || fileList.length === 0) {
          payload.Attachment = null;
        } else {
          const hasInvalid = fileList.some((item) => item.status !== "done");
          if (hasInvalid) {
            message.error("Có tệp chưa tải lên xong hoặc bị lỗi.");
            return;
          }
          payload.Attachment = normalizeUploadedFiles(fileList);
        }
      } else {
        payload.Attachment = null;
      }

      for (const { key } of appFieldCustomData?.appFields?.filter((item) => item.field.type === FieldType.File) || []) {
        const fileList = payload[key];
        if (!Array.isArray(fileList) || fileList.length === 0) continue;

        const hasInvalid = fileList.some((item) => item.status !== "done");
        if (hasInvalid) {
          message.error("Có tệp chưa tải lên xong hoặc bị lỗi.");
          return;
        }

        payload[key] = normalizeUploadedFiles(fileList);
      }
      for (const item of appFieldCustomData?.appFields || []) {
        const { key, field } = item;
        const type = field.type;
        const value = payload[key];
        if (type === FieldType.Category) {
          const valueCategory = ListCategoryItems?.listPayload?.find((x) => x.value === value)?.id;
          payload[`Id_${key}`] = valueCategory;
        }

        if (type !== FieldType.Details || !Array.isArray(value)) {
          continue;
        }

        for (const detailItem of item.appFieldsDetails || []) {
          const { key: detailKey, field: detailField } = detailItem;
          const detailType = detailField.type;

          if (detailType !== FieldType.File && detailType !== FieldType.DateTime) {
            continue;
          }

          for (const row of value) {
            const detailValue = row[detailKey];
            if (detailType === FieldType.DateTime) {
              if (detailValue) {
                row[detailKey] = dayjs(detailValue).format("YYYY-MM-DD HH:mm:ss");
              }
            } else if (detailType === FieldType.File) {
              if (!Array.isArray(detailValue) || detailValue.length === 0) continue;

              const hasInvalid = detailValue.some((file: any) => file.status !== "done");
              if (hasInvalid) {
                message.error("Có tệp trong bảng chi tiết chưa tải lên xong hoặc bị lỗi.");
                return;
              }

              row[detailKey] = normalizeUploadedFiles(detailValue);
            }
          }
        }
      }
    } catch (error: any) {
      await HandleError(error);
    } finally {
      if (appId && idTableNew) {
        await refetchDataByIdTableNew();
      }
    }
  };

  const getFileType = (fileName: string) => {
    if (!fileName) return "";
    const extension = fileName?.split(".").pop()?.toLowerCase() ?? "";
    switch (extension) {
      case "pdf":
        return "application/pdf";
      case "doc":
      case "docx":
        return "application/msword";
      case "xls":
      case "xlsx":
        return "application/vnd.ms-excel";
      case "png":
      case "jpg":
      case "jpeg":
        return "image/jpeg";
      default:
        return "application/octet-stream";
    }
  };

  const isDateObject = (v: any) =>
    v instanceof Date || (v && typeof v === "object" && typeof v.isValid === "function" && v.isValid());

  const calculateFormula = (formula: string, values: Record<string, any>): number | null => {
    try {
      const matches = [...formula.matchAll(/\[(.*?)\]/g)].map((m) => m[1]);

      let parsed = formula;
      matches.forEach((key) => {
        const rawValue = values[key];
        let value: number;

        if (rawValue && isDateObject(rawValue)) {
          value = dayjs(rawValue).startOf("day").diff(dayjs("1970-01-01"), "day");
        } else {
          value = Number(rawValue) || 0;
        }

        parsed = parsed.replaceAll(`[${key}]`, value.toString());
      });

      const result = eval(parsed);
      if (isNaN(result)) return null;

      const rounded = Math.round(result * 100) / 100;

      return rounded;
    } catch {
      return null;
    }
  };

  const onValuesChange = (_: any, allValues: Record<string, any>) => {
    const tempValues = { ...allValues };
    // Tính toàn bộ field.type === Calculate (ngoài Details)
    appFieldCustomData?.appFields.forEach((item) => {
      const { key, field, expression } = item;

      if (field.type === FieldType.Calculate && expression) {
        const value = calculateFormula(expression, tempValues);
        tempValues[key] = value;
        form.setFieldsValue({ [key]: value });
      }
    });

    // Tính cho field.type === Details
    appFieldCustomData?.appFields.forEach((item) => {
      const { key, field } = item;

      if (field.type === FieldType.Details) {
        const list = allValues[key];

        const newList = list.map((rowItem: any) => {
          const tempItem = { ...rowItem };

          appFieldCustomData?.appFields.forEach((f) => {
            f.appFieldsDetails?.forEach((detailField) => {
              const {
                field: { type },
                expression,
                key: detailKey
              } = detailField;

              if (type === FieldType.Calculate && expression) {
                const calcResult = calculateFormula(expression, tempItem);
                tempItem[detailKey] = calcResult;
              }
            });
          });

          return tempItem;
        });

        form.setFieldsValue({ [key]: newList });
      }
    });
  };

  useEffect(() => {
    if (dataByIdTableNew && idTableNew && appFieldCustomData?.appFields) {
      form.resetFields();
      form.setFieldsValue({ Title: dataByIdTableNew?.payload?.data?.Title });

      appFieldCustomData?.appFields?.forEach((item: AppFieldDTO) => {
        const { key, field, isMultiple } = item;
        const { type } = field;

        let value = dataByIdTableNew?.payload.data[key];

        if (type === FieldType.DateTime && value) {
          value = dayjs(value);
          form.setFieldsValue({ [key]: value });
        } else if (type === FieldType.Checkbox) {
          value = JSON.parse(value);
          form.setFieldsValue({ [key]: value });
        } else if (type === FieldType.Lookup && value) {
          if (Array.isArray(value)) {
            form.setFieldsValue({ [key]: value.map((v: any) => v.Id) });
          } else {
            form.setFieldsValue({ [key]: value });
          }
        } else if (type === FieldType.File && value) {
          value = JSON.parse(value);

          const fileList = normalizeUploadedFiles(value).map((file: any) => ({
            uid: `${file.asset_id}`,
            name: file.name,
            idFile: file.asset_id,
            status: "done",
            url: file.url,
            type: getFileType(file.name),
            originalFileName: file.name,
            originalFileId: file.asset_id,
            asset_id: file.asset_id
          }));

          form.setFieldsValue({ [key]: fileList });
        } else if (type === FieldType.Details) {
          if (!Array.isArray(value)) return;
          const newValue = value.map((item: any) => JSON.parse(JSON.stringify(item)));

          item.appFieldsDetails?.forEach((detailItem: AppFieldDTO) => {
            const { key: detailKey, field } = detailItem;
            const { type: detailType } = field;

            newValue.forEach((item: any) => {
              if (detailType === FieldType.DateTime && item[detailKey]) {
                item[detailKey] = dayjs(item[detailKey]);
              } else if (detailType === FieldType.Checkbox && item[detailKey]) {
                item[detailKey] = JSON.parse(item[detailKey]);
              } else if (detailType === FieldType.Lookup && item[detailKey]) {
                if (Array.isArray(item[detailKey])) {
                  item[detailKey] = item[detailKey].map((v: any) => v.Id);
                }
              } else if (detailType === FieldType.File && item[detailKey]) {
                const fileList = normalizeUploadedFiles(JSON.parse(item[detailKey])).map((file: any) => ({
                  uid: `${file.asset_id}`,
                  name: file.name,
                  idFile: file.asset_id,
                  status: "done",
                  url: file.url,
                  type: getFileType(file.name),
                  originalFileName: file.name,
                  originalFileId: file.asset_id
                }));

                item[detailKey] = fileList;
              } else if (detailType === FieldType.ListUser) {
                if (typeof item[detailKey] === "string" && item[detailKey].trim().startsWith("[")) {
                  item[detailKey] = JSON.parse(item[detailKey]);
                }
              } else if (detailType === FieldType.ListUnit) {
                if (typeof item[detailKey] === "string" && item[detailKey].trim().startsWith("[")) {
                  item[detailKey] = JSON.parse(item[detailKey]);
                }
              } else if (detailType === FieldType.Location) {
                const jsonValue = JSON.parse(item[detailKey]);
                setSelectedProvinces((prev) => ({ ...prev, [key]: jsonValue.province }));
                item[detailKey] = jsonValue;
              }
            });
          });

          form.setFieldsValue({ [key]: newValue });
        } else if (type === FieldType.ListUnit) {
          if (typeof value === "string" && value.trim().startsWith("[")) {
            value = JSON.parse(value);
          } else if (value === "null" && isMultiple) {
            value = [];
          }
          form.setFieldsValue({ [key]: value });
        } else if (type === FieldType.ListUser) {
          if (typeof value === "string" && value.trim().startsWith("[")) {
            value = JSON.parse(value);
          } else if (value === "null" && isMultiple) {
            value = [];
          }
          form.setFieldsValue({ [key]: value });
        } else if (type === FieldType.Location) {
          const jsonValue = JSON.parse(value);
          value = jsonValue;
          setSelectedProvinces((prev) => ({ ...prev, [key]: jsonValue.province }));
          form.setFieldsValue({ [key]: value });
        } else {
          form.setFieldsValue({ [key]: value });
        }
      });

      if (dataByIdTableNew?.payload?.data["Attachment"]) {
        const fileList = normalizeUploadedFiles(JSON.parse(dataByIdTableNew?.payload?.data["Attachment"])).map(
          (file: any) => ({
            uid: `${file.asset_id}`,
            name: file.name,
            idFile: file.asset_id,
            status: "done",
            url: file.url,
            type: getFileType(file.name),
            originalFileName: file.name,
            originalFileId: file.asset_id
          })
        );
        form.setFieldsValue({ Attachment: fileList });
      }
    } else {
      form.resetFields();
    }
  }, [appFieldCustomData?.appFields, dataByIdTableNew, form, idTableNew]);

  return (
    <div>
      <label style={{ fontSize: 24 }}>
        {dataByIdTableNew?.payload?.data.ReferenceCode} - {appFieldCustomData?.app.appName}
      </label>
      <Divider></Divider>
      <Spin spinning={LoadingDataByIdTableNew}>
        <Form
          layout="vertical"
          labelCol={{ span: 24 }}
          wrapperCol={{ span: 24 }}
          form={form}
          onFinish={onFinish}
          onValuesChange={onValuesChange}
          initialValues={{ required: true }}
        >
          <Row gutter={16}>
            <Form.Item name="appId" label="App ID" initialValue={appId} hidden />

            <Col span={24}>
              <Form.Item name="Title" label="Tiêu đề phiếu" rules={[{ max: 250, message: "Tiêu đề tối đa 250 ký tự" }]}>
                <Input readOnly placeholder="Nhập tiêu đề cho phiếu..." maxLength={250} />
              </Form.Item>
            </Col>

            {appFieldCustomData?.appFieldsWithSections?.map((fieldWithSection: AppFieldWithSectionDTO) => {
              const { appFieldSection, appFields } = fieldWithSection;

              return (
                <Collapse
                  defaultActiveKey={[appFieldSection.id]}
                  key={appFieldSection.id}
                  style={{ width: "100%", marginBottom: 16, marginLeft: 8, marginRight: 8, padding: 0 }}
                >
                  <Collapse.Panel
                    header={appFieldSection.name}
                    key={appFieldSection.id}
                    style={{ width: "100%", padding: 0 }}
                  >
                    {appFields.map((item: AppFieldDTO) => {
                      const {
                        key,
                        name,
                        options,
                        maxLength,
                        min,
                        max,
                        picker,
                        appFieldsDetails,
                        appIdLookup,
                        isMultiple,
                        categoryId,
                        isLinked
                      } = item;
                      const { type, description } = item.field;
                      const commonProps = { name: key, label: name, tooltip: description };

                      switch (type) {
                        case FieldType.Email:
                          return (
                            <Col span={24} key={key}>
                              <Form.Item {...commonProps}>
                                <Input readOnly type="email" maxLength={250} placeholder="Nhập email..." />
                              </Form.Item>
                            </Col>
                          );
                        case FieldType.Phone:
                          return (
                            <Col span={24} key={key}>
                              <Form.Item
                                {...commonProps}
                                rules={[
                                  {
                                    pattern: /^[0-9]{10,11}$/,
                                    message: "Số điện thoại không hợp lệ (10-11 số)"
                                  }
                                ]}
                              >
                                <Input readOnly type="tel" maxLength={11} placeholder="Nhập số điện thoại..." />
                              </Form.Item>
                            </Col>
                          );
                        case FieldType.Dropdown:
                          return (
                            <Col span={24} key={key}>
                              <Form.Item {...commonProps}>
                                <Select disabled={action === ACTION_ITEM.SEEN_DETAIL}>
                                  {options?.map((option: any) => (
                                    <Select.Option key={option.id} value={option.value}>
                                      {option.label}
                                    </Select.Option>
                                  ))}
                                </Select>
                              </Form.Item>
                            </Col>
                          );
                        case FieldType.Radio:
                          return (
                            <Col span={24} key={key}>
                              <Form.Item {...commonProps}>
                                <Radio.Group disabled={action === ACTION_ITEM.SEEN_DETAIL}>
                                  {options?.map((option: any) => (
                                    <Radio key={option.id} value={option.value}>
                                      {option.label}
                                    </Radio>
                                  ))}
                                </Radio.Group>
                              </Form.Item>
                            </Col>
                          );
                        case FieldType.Checkbox:
                          return (
                            <Col span={24} key={key}>
                              <Form.Item {...commonProps}>
                                <Checkbox.Group
                                  options={options?.map((option: any) => ({
                                    label: option.label,
                                    value: option.value
                                  }))}
                                  disabled={action === ACTION_ITEM.SEEN_DETAIL}
                                />
                              </Form.Item>
                            </Col>
                          );
                        case FieldType.DateTime:
                          return (
                            <Col span={24} key={key}>
                              <Form.Item {...commonProps}>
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
                                  style={{ width: "100%" }}
                                  placeholder="Chọn ngày giờ..."
                                  picker={picker as any}
                                  disabled={action === ACTION_ITEM.SEEN_DETAIL}
                                />
                              </Form.Item>
                            </Col>
                          );
                        case FieldType.Text:
                          return (
                            <Col span={24} key={key}>
                              <Form.Item {...commonProps}>
                                <Input
                                  readOnly
                                  type="text"
                                  maxLength={maxLength ?? 0}
                                  placeholder={`Nhập nội dung của ${item.name} vào đây`}
                                />
                              </Form.Item>
                            </Col>
                          );
                        case FieldType.Number:
                          return (
                            <Col span={24} key={key}>
                              <Form.Item {...commonProps}>
                                <InputNumber
                                  readOnly
                                  min={min ?? -2147483648}
                                  max={max ?? 2147483647}
                                  placeholder={`Nhập giá trị của ${item.name} vào đây`}
                                  style={{ width: "100%" }}
                                />
                              </Form.Item>
                            </Col>
                          );
                        case FieldType.TextArea:
                          return (
                            <Col span={24} key={key}>
                              <Form.Item {...commonProps}>
                                <Input.TextArea
                                  readOnly
                                  rows={4}
                                  maxLength={maxLength ?? 0}
                                  placeholder={`Nhập nội dung của ${item.name} vào đây`}
                                  style={{ width: "100%" }}
                                />
                              </Form.Item>
                            </Col>
                          );
                        case FieldType.File:
                          return (
                            <Col span={24} key={key}>
                              <Form.Item
                                {...commonProps}
                                rules={[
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
                              >
                                <UploadAnyFileForm multiple />
                              </Form.Item>
                            </Col>
                          );
                        case FieldType.Percent:
                          return (
                            <Col span={24} key={key}>
                              <Form.Item {...commonProps}>
                                <InputNumber
                                  readOnly
                                  min={0}
                                  max={999.99}
                                  addonAfter="%"
                                  placeholder="Nhập giá trị của %"
                                  style={{ width: "100%" }}
                                  precision={2}
                                  step={0.01}
                                />
                              </Form.Item>
                            </Col>
                          );
                        case FieldType.Currency:
                          return (
                            <Col span={24} key={key}>
                              <Form.Item {...commonProps}>
                                <InputNumber
                                  readOnly
                                  max={Number.MAX_SAFE_INTEGER}
                                  placeholder="Nhập giá trị của VND"
                                  style={{ width: "100%" }}
                                  precision={2}
                                  formatter={(value) => `${value}`.replace(/\B(?=(\d{3})+(?!\d))/g, ",")}
                                  parser={(value) => Number(value?.replace(/\$\s?|(,*)/g, ""))}
                                  addonAfter="VND"
                                />
                              </Form.Item>
                            </Col>
                          );
                        case FieldType.Decimal:
                          return (
                            <Col span={24} key={key}>
                              <Form.Item {...commonProps}>
                                <InputNumber readOnly stringMode style={{ width: "100%" }} placeholder="Nhập giá trị" />
                              </Form.Item>
                            </Col>
                          );
                        case FieldType.Category:
                          return (
                            <Col span={24} key={key}>
                              <Form.Item {...commonProps}>
                                <CategoryListDynamic
                                  categoryId={categoryId ?? ""}
                                  disabled={action === ACTION_ITEM.SEEN_DETAIL}
                                />
                              </Form.Item>
                            </Col>
                          );
                        case FieldType.Calculate:
                          return (
                            <Col span={24} key={key}>
                              <Form.Item {...commonProps} name={key}>
                                <InputNumber
                                  stringMode
                                  style={{ width: "100%", color: "blue" }}
                                  disabled
                                  formatter={(value) => `${value}`.replace(/\B(?=(\d{3})+(?!\d))/g, ",")}
                                  parser={(value) => Number(value?.replace(/\$\s?|(,*)/g, ""))}
                                />
                              </Form.Item>
                            </Col>
                          );
                        case FieldType.Location:
                          return (
                            <Col span={24}>
                              <Collapse defaultActiveKey={[key]} style={{ width: "100%", marginBottom: 16 }}>
                                <Collapse.Panel header={name} key={key} style={{ width: "100%" }}>
                                  <Row gutter={16}>
                                    <Col span={!selectedProvinces[key] ? 24 : 12}>
                                      <Form.Item {...commonProps} name={[key, "province"]} label="Tỉnh/Thành phố">
                                        <LocationDynamic
                                          type="province"
                                          value={selectedProvinces[key]}
                                          onChange={(value: any) => {
                                            setSelectedProvinces((prev) => ({ ...prev, [key]: value }));
                                            form.setFieldsValue({ [key]: { ward: undefined } });
                                          }}
                                        />
                                      </Form.Item>
                                    </Col>
                                    <Col span={12}>
                                      <Form.Item
                                        {...commonProps}
                                        name={[key, "ward"]}
                                        label="Phường/Xã"
                                        rules={[
                                          {
                                            required: item.isRequired || !!selectedProvinces[key],
                                            message: `Vui lòng chọn Phường/Xã`
                                          }
                                        ]}
                                        hidden={!selectedProvinces[key]}
                                      >
                                        <LocationDynamic
                                          type="ward"
                                          provinceId={selectedProvinces[key]}
                                          disabled={!selectedProvinces[key] || action === ACTION_ITEM.SEEN_DETAIL}
                                        />
                                      </Form.Item>
                                    </Col>
                                  </Row>
                                </Collapse.Panel>
                              </Collapse>
                            </Col>
                          );
                        case FieldType.Details:
                          return (
                            <Col span={24} key={key}>
                              <Collapse defaultActiveKey={[key]} style={{ width: "100%", marginBottom: 16 }}>
                                <Collapse.Panel header={name} key={key} style={{ width: "100%" }}>
                                  <Form.List {...commonProps} name={key} initialValue={[]}>
                                    {(fields, { add, remove }) => (
                                      <EditableDynamicTable
                                        dataDynamic={fields}
                                        appFieldsDetails={appFieldsDetails ?? []}
                                        form={form}
                                        add={add}
                                        remove={remove}
                                        parentName={key}
                                        setIsEdit={setIsEdit}
                                        viewOnly
                                        isLinked={isLinked ?? false}
                                      />
                                    )}
                                  </Form.List>
                                </Collapse.Panel>
                              </Collapse>
                            </Col>
                          );
                        case FieldType.ListUser:
                          return (
                            <Col span={24} key={key}>
                              <Form.Item {...commonProps}>
                                <ListUserDynamic
                                  isMultiple={isMultiple ?? false}
                                  value={form.getFieldValue(key)}
                                  onChange={(value: any) => form.setFieldsValue({ [key]: value })}
                                  disabled={action === ACTION_ITEM.SEEN_DETAIL}
                                />
                              </Form.Item>
                            </Col>
                          );
                        case FieldType.ListUnit:
                          return (
                            <Col span={24} key={key}>
                              <Form.Item {...commonProps}>
                                <ListUnitDynamic
                                  isMultiple={isMultiple ?? false}
                                  value={form.getFieldValue(key)}
                                  onChange={(value: any) => form.setFieldsValue({ [key]: value })}
                                  disabled={action === ACTION_ITEM.SEEN_DETAIL}
                                />
                              </Form.Item>
                            </Col>
                          );
                        case FieldType.Lookup:
                          return (
                            <Col span={24} key={key}>
                              <Form.Item {...commonProps} name={key} initialValue={null}>
                                <LookupDynamic
                                  appIdLookup={appIdLookup ?? undefined}
                                  isMultiple={isMultiple ?? false}
                                  value={form.getFieldValue(key)}
                                  onChange={(value) => form.setFieldsValue({ [key]: value })}
                                  disabled={action === ACTION_ITEM.SEEN_DETAIL}
                                />
                              </Form.Item>
                            </Col>
                          );
                        default:
                          return null;
                      }
                    })}
                  </Collapse.Panel>
                </Collapse>
              );
            })}

            {appFieldCustomData?.app?.hasAttachment && (
              <Col span={24}>
                <Form.Item
                  label="Tệp đính kèm"
                  name={"Attachment"}
                  getValueFromEvent={normFile}
                  valuePropName="fileList"
                >
                  <CustomUploadFileDragAnyFile
                    multiple
                    onDownload={(file) => {
                      saveAs(file.url!, file.name);
                    }}
                  />
                </Form.Item>
              </Col>
            )}
          </Row>
        </Form>
      </Spin>
    </div>
  );
};

export const AppViewOnTab = WithErrorBoundaryCustom(_AppViewOnTab);
