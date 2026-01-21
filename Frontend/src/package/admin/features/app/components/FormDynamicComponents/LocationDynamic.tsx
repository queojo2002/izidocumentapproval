import { Select, Spin } from "antd";
import { useGetAllProvincesWithWardsQuery } from "~/API/services/AppField.service";
import WithErrorBoundaryCustom from "~/units/errorBounDary/WithErrorBoundaryCustom";

interface LocationDynamicProps {
  type: "province" | "ward";
  value?: string;
  onChange?: (value: string | undefined) => void;
  provinceId?: string;
  disabled?: boolean;
}

function _LocationDynamic(props: LocationDynamicProps) {
  const { type, value, onChange, provinceId, disabled } = props;

  const { data: ListProvincesWithWards, isLoading: LoadingListProvincesWithWards } = useGetAllProvincesWithWardsQuery();

  const options =
    type === "province"
      ? ListProvincesWithWards?.listPayload?.map((item: any) => ({
          label: item.nameProvince,
          value: item.id
        }))
      : ListProvincesWithWards?.listPayload
          ?.find((item: any) => item.id === provinceId)
          ?.wards?.map((item: any) => ({
            label: item.nameWard,
            value: item.id
          })) ?? [];

  return (
    <Spin spinning={LoadingListProvincesWithWards}>
      <Select showSearch allowClear value={value} onChange={onChange} options={options} disabled={disabled} />
    </Spin>
  );
}

export const LocationDynamic = WithErrorBoundaryCustom(_LocationDynamic);
