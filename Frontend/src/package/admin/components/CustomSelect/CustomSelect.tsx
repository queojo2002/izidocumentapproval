import { Avatar, Select, Spin } from "antd";
import React from "react";
import { useGetListUnitQuery } from "~/API/services/UnitApis.service";

interface User {
  id: string;
  fullName: string;
  email: string;
  unitName?: string;
}

interface Props {
  users?: User[];
  value?: string;
  onChange?: (value: string) => void;
  placeholder?: string;
}

const CustomSelect: React.FC<Props> = ({ users = [], value, onChange, placeholder }: Props) => {
  const { data: ListUnit, isLoading: LoadingListUnit } = useGetListUnitQuery({
    pageSize: 0,
    pageNumber: 0
  });

  return (
    <Spin spinning={LoadingListUnit}>
      <Select
        showSearch
        placeholder={placeholder || "Chọn người dùng"}
        value={value}
        onChange={onChange}
        optionLabelProp="label"
        style={{ width: "100%" }}
        filterOption={(input: any, option: any) => (option?.label ?? "").toLowerCase().includes(input.toLowerCase())}
      >
        {users.map((item: any) => {
          const unitName =
            ListUnit?.listPayload?.find((unit: any) => unit.id === item.unitId)?.unitName || "Không xác định";
          const initials = item.fullName
            ?.split(" ")
            ?.slice(-2)
            ?.map((w: any) => w[0])
            ?.join("")
            ?.toUpperCase();

          return (
            <Select.Option key={item.id} value={item.id} label={`${item.fullName} - ${item.email} - ${unitName}`}>
              <div style={{ display: "flex", alignItems: "center", gap: 10 }}>
                <Avatar
                  style={{
                    backgroundColor: "#fa8c16",
                    verticalAlign: "middle"
                  }}
                >
                  {initials}
                </Avatar>
                <div style={{ lineHeight: 1.3 }}>
                  <div style={{ fontWeight: 600, color: "#000" }}>{item.fullName}</div>
                  <div style={{ fontSize: 12, color: "#555" }}>{item.email}</div>
                  <div style={{ fontSize: 12, color: "#999" }}>{unitName}</div>
                </div>
              </div>
            </Select.Option>
          );
        })}
      </Select>
    </Spin>
  );
};

export default CustomSelect;
