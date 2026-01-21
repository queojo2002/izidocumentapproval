import { DownloadOutlined, EyeOutlined } from "@ant-design/icons";
import { Button, Form, Tooltip } from "antd";
import { FormItemProps } from "antd/lib/form";
import dayjs from "dayjs";
import * as React from "react";
import { useGetAllProvincesWithWardsQuery } from "~/API/services/AppField.service";
import { useGetListCategoryItemQuery } from "~/API/services/CategoryItem.service";
import { useGetListUnitQuery } from "~/API/services/UnitApis.service";
import { useGetListUserQuery } from "~/API/services/UserApis.service";
import { FieldType } from "~/models/FieldTypeDTO";

interface EditableFormItemProps extends FormItemProps {
  readonly editing: boolean;
  readonly fieldType: FieldType;
  readonly picker?: string;
  readonly options?: any;
  readonly value?: any;
  readonly typeLocation?: string;
  readonly provinceId?: string;
  readonly categoryId?: string;
}

export const EditableFormItem: React.FC<EditableFormItemProps> = (props) => {
  const { editing, ...rest } = props;
  return <Form.Item {...rest}>{editing ? props.children : <Dummy {...props} />}</Form.Item>;
};

interface DummyProps {
  readonly value?: any;
  readonly options?: any;
  readonly fieldType?: FieldType;
  readonly picker?: string;
  readonly fileList?: any;
  readonly typeLocation?: string;
  readonly provinceId?: string;
  readonly categoryId?: string;
  readonly categoryItemId?: string;
}

export const Dummy: React.FC<DummyProps> = (props) => {
  switch (props.fieldType ?? "") {
    case FieldType.Calculate:
      return <DummyCalculate {...props} />;
    case FieldType.Percent:
      return <DummyPercent {...props} />;
    case FieldType.Decimal:
      return <DummyDecimal {...props} />;
    case FieldType.Currency:
      return <DummyCurrency {...props} />;
    case FieldType.File:
      return <DummyFile {...props} />;
    case FieldType.Text:
    case FieldType.TextArea:
    case FieldType.Email:
    case FieldType.Phone:
      return <DummyText {...props} />;
    case FieldType.Number:
      return <DummyNumber {...props} />;
    case FieldType.DateTime:
      return <DummyDate {...props} />;
    case FieldType.Checkbox:
      return <DummyCheckbox {...props} />;
    case FieldType.Radio:
      return <DummyRadio {...props} />;
    case FieldType.Dropdown:
      return <DummySelect {...props} />;
    case FieldType.Lookup:
      return <DummyLookup {...props} />;
    case FieldType.ListUser:
      return <DummyListUser {...props} />;
    case FieldType.ListUnit:
      return <DummyListUnit {...props} />;
    case FieldType.Location:
      return <DummyLocation {...props} />;
    case FieldType.Category:
      return <DummyCategory {...props} />;
    default:
      return (
        <div style={{ paddingLeft: 6 }}>
          <Button type="link" icon={<EyeOutlined />} />
        </div>
      );
  }
};

export const DummyCalculate: React.FC<DummyProps> = (props) => (
  <div style={{ paddingLeft: 6 }}>
    {props.value
      ? Number(props.value)
          .toFixed(2)
          .replace(/\B(?=(\d{3})+(?!\d))/g, ",")
      : 0}
  </div>
);

export const DummyPercent: React.FC<DummyProps> = (props) => (
  <div style={{ paddingLeft: 6 }}>{props.value ? Number(props.value).toFixed(2) + "%" : 0}</div>
);

export const DummyDecimal: React.FC<DummyProps> = (props) => (
  <div style={{ paddingLeft: 6 }}>{props.value ? Number(props.value).toFixed(2) : 0}</div>
);

export const DummyCurrency: React.FC<DummyProps> = (props) => (
  <div style={{ paddingLeft: 6 }}>
    {props.value
      ? Number(props.value)
          .toFixed(0)
          .replace(/\B(?=(\d{3})+(?!\d))/g, ",")
      : 0}
  </div>
);

export const DummyFile: React.FC<DummyProps> = (props) => {
  if (!props.fileList) return <div style={{ paddingLeft: 6 }}>Chưa có file</div>;
  return props.fileList.map((item: any) => {
    return (
      <Tooltip key={item.idFile} title={item.name}>
        <Button style={{ height: "100%" }} type="link" icon={<DownloadOutlined />} />
      </Tooltip>
    );
  });
};

export const DummyText: React.FC<DummyProps> = (props) => (
  <div style={{ paddingLeft: 6 }}>
    {props.value ? (props.value.length > 100 ? props.value.substring(0, 100) + "..." : props.value.toString()) : ""}
  </div>
);

export const DummyNumber: React.FC<DummyProps> = (props) => (
  <div style={{ paddingLeft: 6 }}>
    {props.value
      ? Number(props.value)
          .toFixed(0)
          .replace(/\B(?=(\d{3})+(?!\d))/g, ",")
      : 0}
  </div>
);

export const DummyDate: React.FC<DummyProps> = (props) => (
  <div style={{ paddingLeft: 6 }}>
    {props.value
      ? dayjs(props.value).format(
          props.picker === "date"
            ? "DD-MM-YYYY"
            : props.picker === "time"
            ? "HH:mm:ss"
            : props.picker === "year"
            ? "YYYY"
            : props.picker === "month"
            ? "MM-YYYY"
            : props.picker === "quarter"
            ? "Q-YYYY"
            : "DD-MM-YYYY HH:mm:ss"
        )
      : ""}
  </div>
);

export const DummyCheckbox: React.FC<DummyProps> = (props) => {
  const { value, options } = props;

  let values: string[] = [];

  try {
    if (Array.isArray(value)) {
      values = value;
    } else if (typeof value === "string") {
      if (value.trim().startsWith("[")) {
        values = JSON.parse(value);
      } else {
        values = [value];
      }
    }
  } catch (e) {
    console.warn("Lỗi khi parse value:", value);
  }

  const displayLabels = options
    ?.filter((option: any) => values.includes(option.value))
    .map((option: any) => option.label)
    .join(", ");

  return <div style={{ paddingLeft: 6 }}>{displayLabels || ""}</div>;
};

export const DummyRadio: React.FC<DummyProps> = (props) => (
  <div style={{ paddingLeft: 6 }}>
    {props.value ? props.options?.find((option: any) => option.value === props.value)?.label || "" : ""}
  </div>
);

export const DummySelect: React.FC<DummyProps> = (props) => (
  <div style={{ paddingLeft: 6 }}>
    {props.value ? props.options?.find((option: any) => option.value === props.value)?.label || "" : ""}
  </div>
);

export const DummyLookup: React.FC<DummyProps> = ({ value }) => {
  let display = "";

  try {
    if (value) {
      if (typeof value === "string") {
        const trimmed = value.trim();
        if (trimmed.startsWith("[")) {
          const parsed = JSON.parse(trimmed);
          if (Array.isArray(parsed)) {
            display = `Có ${parsed.length} dữ liệu`;
          }
        } else {
          display = "Có 1 dữ liệu";
        }
      } else if (Array.isArray(value)) {
        display = `Có ${value.length} dữ liệu`;
      } else {
        display = "Có 1 dữ liệu";
      }
    }
  } catch (err) {
    display = "Dữ liệu không hợp lệ";
  }

  return <div style={{ paddingLeft: 6 }}>{display}</div>;
};

export const DummyListUser: React.FC<DummyProps> = (props) => {
  const { data: listUser } = useGetListUserQuery({ pageNumber: 0, pageSize: 0 });
  const { value } = props;

  const displayIsArray = Array.isArray(value) ? value : [value];

  const display = displayIsArray.map((item: any) => {
    const user = listUser?.listPayload?.find((user: any) => user.id === item);
    return user?.fullName;
  });

  const displayNotArray = listUser?.listPayload?.find((user: any) => user.id === value)?.fullName;

  return <div style={{ paddingLeft: 6 }}>{displayIsArray ? display.join(", ") : displayNotArray}</div>;
};

export const DummyListUnit: React.FC<DummyProps> = (props) => {
  const { data: listUnit } = useGetListUnitQuery({ pageNumber: 0, pageSize: 0 });
  const { value } = props;

  const displayIsArray = Array.isArray(value) ? value : [value];

  const display = displayIsArray.map((item: any) => {
    const unit = listUnit?.listPayload?.find((unit: any) => unit.id === item);
    return unit?.unitName;
  });

  const displayNotArray = listUnit?.listPayload?.find((unit: any) => unit.id === value)?.unitName;

  return <div style={{ paddingLeft: 6 }}>{displayIsArray ? display.join(", ") : displayNotArray}</div>;
};

export const DummyLocation: React.FC<DummyProps> = (props) => {
  const { value, typeLocation, provinceId } = props;
  const { data: ListProvincesWithWards, isLoading: LoadingListProvincesWithWards } = useGetAllProvincesWithWardsQuery();

  if (LoadingListProvincesWithWards) return <div style={{ paddingLeft: 6 }}>Loading...</div>;

  if (typeLocation === "province") {
    const province = ListProvincesWithWards?.listPayload?.find((province: any) => province.id === value);
    return <div style={{ paddingLeft: 6 }}>{province?.nameProvince}</div>;
  } else {
    const province = ListProvincesWithWards?.listPayload?.find((province: any) => province.id === provinceId);
    const ward = province?.wards?.find((ward: any) => ward.id === value);

    return <div style={{ paddingLeft: 6 }}>{ward?.nameWard}</div>;
  }
};

export const DummyCategory: React.FC<DummyProps> = (props) => {
  const { value, categoryId } = props;
  const { data: ListCategoryItems } = useGetListCategoryItemQuery({
    categoryId: categoryId ?? "",
    pageNumber: 0,
    pageSize: 0
  });
  const categoryItem = ListCategoryItems?.listPayload?.find((option: any) => option.value === value);

  return <div style={{ paddingLeft: 6 }}>{categoryItem?.name}</div>;
};
