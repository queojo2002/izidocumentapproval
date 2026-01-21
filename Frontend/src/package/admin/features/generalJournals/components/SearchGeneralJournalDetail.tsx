import { ReloadOutlined, SearchOutlined } from "@ant-design/icons";
import WithErrorBoundaryCustom from "@units/errorBounDary/WithErrorBoundaryCustom";
import { Button, Col, DatePicker, Divider, Form, Input, Row, Select, Spin, TreeSelect } from "antd";
import { useEffect, useState } from "react";
import { useGetListObjectMasterQuery } from "~/API/services/ObjectMaster.service";
import { useGetListUnitQuery } from "~/API/services/UnitApis.service";
import { SearchGeneralJournalDetailArgs } from "~/models/generalJournal";
import { UnitDTO } from "~/models/unitDto";
import { arrayToTree, renderTree } from "../../unit";

interface IProps {
  setVisible: (v: boolean) => void;
  searchGeneralJournalDetail: SearchGeneralJournalDetailArgs;
  setSearchGeneralJournalDetail: (v: SearchGeneralJournalDetailArgs) => void;
  initialSearchGeneralJournalDetail: SearchGeneralJournalDetailArgs;
}
function _SearchGeneralJournalDetail(props: IProps) {
  const { RangePicker } = DatePicker;

  const { setVisible, searchGeneralJournalDetail, setSearchGeneralJournalDetail, initialSearchGeneralJournalDetail } =
    props;
  const [form] = Form.useForm();
  const [listUnitTree, setListUnitTree] = useState<UnitDTO[]>([]);

  const { data: ListObjectMaster, isLoading: LoadingListObjectMaster } = useGetListObjectMasterQuery({
    pageSize: 0,
    pageNumber: 0
  });

  const { data: ListUnit, isLoading: LoadingListUnit } = useGetListUnitQuery({
    pageSize: 0,
    pageNumber: 0
  });

  const onFinish = async (values: any) => {
    setSearchGeneralJournalDetail({
      ...searchGeneralJournalDetail,
      ...values,
      fromDateOfPeriod: values.dateOfPeriod?.[0] || null,
      toDateOfPeriod: values.dateOfPeriod?.[1] || null,
      fromDocumentDate: values.documentDate?.[0] || null,
      toDocumentDate: values.documentDate?.[1] || null,
      pageNumber: 1
    });
    setVisible(false);
  };

  useEffect(() => {
    if (ListUnit?.listPayload) {
      setListUnitTree(arrayToTree(ListUnit.listPayload));
    }
  }, [ListUnit]);

  return (
    <Spin spinning={LoadingListUnit || LoadingListObjectMaster}>
      <Form form={form} layout="horizontal" onFinish={onFinish}>
        <Divider />
        <Row gutter={[24, 0]}>
          <Col span={24}>
            <Form.Item name="documentNo" label={"Số chứng từ"}>
              <Input />
            </Form.Item>
          </Col>

          <Col span={12}>
            <Form.Item
              name="debitAccounts"
              label={"Tài khoản nợ"}
              tooltip="Tài khoản nợ (Có thể nhập nhiều tài khoản phân tách nhau bằng dấu phẩy)"
            >
              <Input />
            </Form.Item>
          </Col>

          <Col span={12}>
            <Form.Item
              name="creditAccounts"
              label={"Tài khoản có"}
              tooltip="Tài khoản có (Có thể nhập nhiều tài khoản phân tách nhau bằng dấu phẩy)"
            >
              <Input />
            </Form.Item>
          </Col>

          <Col span={24}>
            <Form.Item label={"Chọn đơn vị/phòng ban/công ty"} name="departmentId">
              <TreeSelect
                showSearch
                allowClear
                treeLine
                showCheckedStrategy={TreeSelect.SHOW_PARENT}
                placeholder={"Chọn đơn vị"}
                loading={LoadingListUnit}
                treeNodeFilterProp="title"
                maxTagCount="responsive"
                treeData={renderTree(listUnitTree)}
              />
            </Form.Item>
          </Col>

          <Col span={24}>
            <Form.Item label={"Chọn đối tượng"} name="objectMasterId">
              <Select
                allowClear
                options={ListObjectMaster?.listPayload?.map((item) => ({ label: item.name, value: item.id }))}
              />
            </Form.Item>
          </Col>

          <Col span={24}>
            <Form.Item name="dateOfPeriod" label={"Ngày trong kỳ"}>
              <RangePicker allowClear format="DD/MM/YYYY" style={{ width: "100%" }} />
            </Form.Item>
          </Col>

          <Col span={24}>
            <Form.Item label={"Ngày chứng từ"} name="documentDate">
              <RangePicker allowClear format="DD/MM/YYYY" style={{ width: "100%" }} />
            </Form.Item>
          </Col>
        </Row>
        <Divider />

        <Row justify="end" style={{ marginTop: 24 }}>
          <Button
            type="default"
            htmlType="reset"
            onClick={() => {
              form.resetFields();
              setSearchGeneralJournalDetail(initialSearchGeneralJournalDetail);
              setVisible(false);
            }}
            style={{ marginRight: 8 }}
            icon={<ReloadOutlined />}
          >
            Đặt lại
          </Button>
          <Button
            type="primary"
            htmlType="submit"
            icon={<SearchOutlined />}
            loading={LoadingListUnit || LoadingListObjectMaster}
          >
            Tìm kiếm
          </Button>
        </Row>
      </Form>
    </Spin>
  );
}
export const SearchGeneralJournalDetail = WithErrorBoundaryCustom(_SearchGeneralJournalDetail);
