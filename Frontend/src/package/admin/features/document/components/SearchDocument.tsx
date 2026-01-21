import { useGetListCategoryItemQuery } from "@API/services/CategoryItem.service";
import { useSearchDocumentMutation } from "@API/services/Document.service";
import { useGetListProfileQuery } from "@API/services/Profile.service";
import { useGetListUnitQuery } from "@API/services/UnitApis.service";
import { Icon } from "@iconify/react";
import { Button, Col, DatePicker, Form, Input, Row, Select, TreeSelect } from "antd";
import { useEffect, useState } from "react";
import { useGetListConfidentialLevelQuery } from "~/API/services/ConfidentialLevel.service";
import { useGetListDocumentTypeQuery } from "~/API/services/DocumentType.service";
import { useGetListUrgencyLevelQuery } from "~/API/services/UrgencyLevel.service";
import { SearchDocumentRequest } from "~/models/SearchDocumentRequest";
import { UnitDTO } from "~/models/unitDto";
import { arrayToTree } from "../../unit";
import { renderTree } from "../../unit/components/renderTree";
interface IProps {
  setVisible: (visible: boolean) => void;
  onSearchResult?: (res: any) => void;
  type?: number;
}

export function SearchDocument(props: IProps) {
  const { setVisible, onSearchResult, type } = props;
  const [form] = Form.useForm();
  const [searchDocument, { isLoading: LoadingSearchDocument }] = useSearchDocumentMutation();
  const { data: ListUnit, isLoading: LoadingListUnit } = useGetListUnitQuery({ pageSize: 0, pageNumber: 0 });
  const { data: ListProfile, isLoading: LoadingListProfile } = useGetListProfileQuery({ pageSize: 0, pageNumber: 0 });
  const { data: ListCategoryItem, isLoading: LoadingListCategoryItem } = useGetListDocumentTypeQuery({
    pageNumber: 0,
    pageSize: 0
  });
  const { data: ListCategoryDensity, isLoading: LoadingListCategoryDensity } = useGetListConfidentialLevelQuery({
    pageSize: 0,
    pageNumber: 0
  });
  const { data: ListCategoryUrgency, isLoading: LoadingListCategoryUrgency } = useGetListUrgencyLevelQuery({
    pageSize: 0,
    pageNumber: 0
  });
  const { data: ListCategoryTextbook, isLoading: LoadingListCategoryTextbook } = useGetListCategoryItemQuery({
    categoryId: "AB9E9B0F-2ED1-4B2D-87B1-9C1FD532F597"!
  });
  const [listUnitTree, setListUnitTree] = useState<UnitDTO[]>([]);
  useEffect(() => {
    if (ListUnit?.listPayload) {
      setListUnitTree(arrayToTree(ListUnit.listPayload));
    }
  }, [ListUnit]);
  const handleSearch = async () => {
    const values = form.getFieldsValue();

    const receivingDepartments = values.receivingDepartments ?? null;
    const payload: SearchDocumentRequest = {
      registryId: values.registryId ?? null,
      referenceNumber: values.referenceNumber ?? null,
      arrivalNumber: values.arrivalNumber ?? null,
      documentTypeId: values.documentTypeId ?? null,
      profileId: values.profileId ?? null,
      securityLevelId: values.securityLevelId ?? null,
      urgencyLevelId: values.urgencyLevelId ?? null,
      banBo: values.banBo === "" || values.banBo === undefined ? null : Number(values.banBo),
      arrivalDateFrom: values.arrivalDateFrom ? values.arrivalDateFrom.toISOString() : null,
      arrivalDateTo: values.arrivalDateTo ? values.arrivalDateTo.toISOString() : null,
      receivingDepartments: receivingDepartments ?? null,
      type: type
    };
    const isEmptyFilter = Object.values(payload).every((v) => v === null || v === undefined);
    try {
      if (isEmptyFilter) {
        setVisible(false);
        onSearchResult?.(null);
      } else {
        const res = await searchDocument(payload).unwrap();
        setVisible(false);
        onSearchResult?.(res);
      }
    } catch (e) {
      console.error("search error:", e);
    }
  };

  const handleReset = () => {
    form.resetFields();
  };

  return (
    <Form form={form} layout="vertical">
      <Row gutter={16}>
        {type !== 0 && (
          <Col span={16}>
            <Form.Item label="Đơn vị soạn thảo" name="receivingDepartments">
              <TreeSelect
                placeholder="Chọn phòng ban"
                loading={LoadingListUnit}
                showSearch
                treeNodeFilterProp="title"
                treeLine
                treeData={renderTree(listUnitTree)}
                allowClear
              />
            </Form.Item>
          </Col>
        )}

        <Col span={8}>
          <Form.Item label="Số đăng ký" name="registryId">
            <Select placeholder="Chọn sổ đăng ký" loading={LoadingListCategoryTextbook} allowClear>
              {ListCategoryTextbook?.listPayload?.map((item: any) => (
                <Select.Option key={item.id} value={item.id}>
                  {item.name}
                </Select.Option>
              ))}
            </Select>
          </Form.Item>
        </Col>
        <Col span={8}>
          <Form.Item label="Loại văn bản" name="documentTypeId">
            <Select placeholder="Chọn loại văn bản" loading={LoadingListCategoryItem} allowClear>
              {ListCategoryItem?.listPayload?.map((item: any) => (
                <Select.Option key={item.id} value={item.id}>
                  {item.name}
                </Select.Option>
              ))}
            </Select>
          </Form.Item>
        </Col>
        {type !== 1 && type !== 2 && (
          <Col span={8}>
            <Form.Item label="Số đến" name="arrivalNumber">
              <Input placeholder="Nhập số đến" />
            </Form.Item>
          </Col>
        )}

        <Col span={8}>
          <Form.Item label="Hồ sơ" name="profileId">
            <Select placeholder="Chọn hồ sơ" loading={LoadingListProfile} allowClear>
              {ListProfile?.listPayload?.map((item: any) => (
                <Select.Option key={item.id} value={item.id}>
                  {item.name}
                </Select.Option>
              ))}
            </Select>
          </Form.Item>
        </Col>
        <Col span={8}>
          <Form.Item label="Số tham chiếu" name="referenceNumber">
            <Input placeholder="Nhập số tham chiếu" />
          </Form.Item>
        </Col>

        <Col span={8}>
          <Form.Item label="Mức độ bảo mật" name="securityLevelId">
            <Select placeholder="Chọn mức độ bảo mật" loading={LoadingListCategoryDensity} allowClear>
              {ListCategoryDensity?.listPayload?.map((item: any) => (
                <Select.Option key={item.id} value={item.id}>
                  {item.name}
                </Select.Option>
              ))}
            </Select>
          </Form.Item>
        </Col>
        <Col span={8}>
          <Form.Item label="Mức độ khẩn cấp" name="urgencyLevelId">
            <Select placeholder="Chọn mức độ khẩn cấp" loading={LoadingListCategoryUrgency} allowClear>
              {ListCategoryUrgency?.listPayload?.map((item: any) => (
                <Select.Option key={item.id} value={item.id}>
                  {item.name}
                </Select.Option>
              ))}
            </Select>
          </Form.Item>
        </Col>
        <Col span={8}>
          <Form.Item label="Bản bộ" name="banBo">
            <Input type="number" placeholder="Nhập bản bộ" />
          </Form.Item>
        </Col>
        {type !== 1 && type !== 2 && (
          <Col span={8}>
            <Form.Item label="Ngày đến (từ)" name="arrivalDateFrom">
              <DatePicker format="DD/MM/YYYY" style={{ width: "100%" }} />
            </Form.Item>
          </Col>
        )}
        {type !== 1 && type !== 2 && (
          <Col span={8}>
            <Form.Item label="Ngày đến (đến)" name="arrivalDateTo">
              <DatePicker format="DD/MM/YYYY" style={{ width: "100%" }} />
            </Form.Item>
          </Col>
        )}
      </Row>

      <div style={{ display: "flex", justifyContent: "flex-end", marginTop: 16 }}>
        <Button onClick={handleReset} style={{ marginRight: 8 }} icon={<Icon icon="mdi:refresh" />}>
          Đặt lại
        </Button>
        <Button
          type="primary"
          onClick={handleSearch}
          loading={LoadingSearchDocument}
          icon={<Icon icon="mdi:magnify" />}
        >
          Tìm kiếm
        </Button>
      </div>
    </Form>
  );
}
