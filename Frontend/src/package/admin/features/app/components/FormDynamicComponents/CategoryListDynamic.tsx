import { Select, Spin } from "antd";
import { useGetListCategoryItemQuery } from "~/API/services/CategoryItem.service";
import { CategoryItemDTO } from "~/models/CategoryItemDTO";
import WithErrorBoundaryCustom from "~/units/errorBounDary/WithErrorBoundaryCustom";

function _CategoryListDynamic(props: any) {
  const { categoryId, value, onChange, disabled } = props;

  const { data: ListCategoryItems, isLoading: LoadingListCategoryItems } = useGetListCategoryItemQuery({
    categoryId: categoryId,
    pageNumber: 0,
    pageSize: 0
  });

  return (
    <Spin spinning={LoadingListCategoryItems}>
      <Select
        showSearch
        options={ListCategoryItems?.listPayload?.map((item: CategoryItemDTO) => ({
          label: item.name,
          value: item.value
        }))}
        value={value}
        onChange={onChange}
        disabled={disabled}
      />
    </Spin>
  );
}

export const CategoryListDynamic = WithErrorBoundaryCustom(_CategoryListDynamic);
