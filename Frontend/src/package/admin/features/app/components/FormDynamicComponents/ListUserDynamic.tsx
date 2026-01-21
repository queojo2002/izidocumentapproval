import { Select, Spin } from "antd";
import { useGetAllUsersQuery } from "~/API/services/AppField.service";
import { UserDTO } from "~/models/userDto";
import WithErrorBoundaryCustom from "~/units/errorBounDary/WithErrorBoundaryCustom";

function _ListUserDynamic(props: any) {
  const { isMultiple, value, onChange, disabled } = props;

  const { data: ListUsers, isLoading: LoadingListUsers } = useGetAllUsersQuery();

  return (
    <Spin spinning={LoadingListUsers}>
      <Select
        style={{ width: "100%" }}
        allowClear
        mode={isMultiple ? "multiple" : undefined}
        showSearch
        placeholder="Chọn người dùng"
        optionFilterProp="children"
        filterOption={(input, option) => String(option?.label).toLowerCase().includes(input.toLowerCase())}
        loading={LoadingListUsers}
        options={ListUsers?.listPayload
          ?.filter((user: UserDTO) => user.isLocked === false && user.isActive === true)
          .map((user: UserDTO) => ({
            label: user.fullName + " - " + user.email,
            value: user.id
          }))}
        value={value}
        onChange={onChange}
        disabled={disabled}
      />
    </Spin>
  );
}

export const ListUserDynamic = WithErrorBoundaryCustom(_ListUserDynamic);
