import { Spin, TreeSelect } from "antd";
import { useEffect, useState } from "react";
import { useGetListUnitAvailableQuery } from "~/API/services/UnitApis.service";
import { UnitDTO } from "~/models/unitDto";
import WithErrorBoundaryCustom from "~/units/errorBounDary/WithErrorBoundaryCustom";
import { arrayToTree, renderTree } from "../../../unit";

function _ListUnitDynamic(props: any) {
  const { isMultiple, value, onChange, disabled } = props;

  const [listUnitTree, setListUnitTree] = useState<UnitDTO[]>([]);

  const { data: ListUnit, isLoading: LoadingListUnit } = useGetListUnitAvailableQuery({
    pageSize: 0,
    pageNumber: 0
  });

  useEffect(() => {
    if (ListUnit?.listPayload) {
      setListUnitTree(arrayToTree(ListUnit.listPayload));
    }
  }, [ListUnit]);

  return (
    <Spin spinning={LoadingListUnit}>
      <TreeSelect
        showCheckedStrategy={TreeSelect.SHOW_PARENT}
        placeholder={"Chọn đơn vị"}
        loading={LoadingListUnit}
        showSearch
        treeNodeFilterProp="title"
        maxTagCount="responsive"
        treeLine
        treeData={renderTree(listUnitTree)}
        style={{ height: 40 }}
        treeCheckable={isMultiple}
        value={value}
        onChange={onChange}
        disabled={disabled}
      />
    </Spin>
  );
}

export const ListUnitDynamic = WithErrorBoundaryCustom(_ListUnitDynamic);
