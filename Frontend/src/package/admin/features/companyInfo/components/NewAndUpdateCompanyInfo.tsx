import { CloseOutlined, PlusOutlined } from "@ant-design/icons";
import WithErrorBoundaryCustom from "@units/errorBounDary/WithErrorBoundaryCustom";
import { Button, Col, DatePicker, Divider, Form, Input, Row, Select, Space, Spin } from "antd";
import dayjs from "dayjs";
import { useEffect } from "react";
import { useInsertCompanyInfoMutation, useUpdateCompanyInfoMutation } from "~/API/services/CompanyInfoApis.service";
import { useGetListUserAvailableQuery } from "~/API/services/UserApis.service";
import { HandleError } from "~/package/admin/components";

interface IProps {
  id?: string;
  setVisible: (v: boolean) => void;
  CompanyInfo?: any;
}
function _NewAndUpdateCompanyInfo(props: IProps) {
  const { id, setVisible, CompanyInfo } = props;
  const [form] = Form.useForm();
  const [insertCompanyInfo, { isLoading: loadingInsert }] = useInsertCompanyInfoMutation();
  const [updateCompanyInfo, { isLoading: loadingUpdate }] = useUpdateCompanyInfoMutation();
  const { data: ListUser, isLoading: LoadingListUser } = useGetListUserAvailableQuery({
    pageSize: 0,
    pageNumber: 0
  });
  useEffect(() => {
    if (id && CompanyInfo) {
      form.setFieldsValue({
        ...CompanyInfo,
        reportingDate: CompanyInfo.reportingDate ? dayjs(CompanyInfo.reportingDate) : null
      });
    } else {
      form.resetFields();
    }
  }, [id, CompanyInfo, form]);

  const onFinish = async (payload: any) => {
    try {
      if (id) {
        const res = await updateCompanyInfo({
          id,
          CompanyInfo: {
            ...payload
          }
        }).unwrap();

        if (res.success) {
          setVisible(false);
        } else {
          form.setFieldsValue(CompanyInfo);
        }
      } else {
        const res = await insertCompanyInfo(payload).unwrap();
        if (res.success) {
          form.resetFields();
          setVisible(false);
        }
      }
    } catch (error: any) {
      await HandleError(error);
    }
  };

  return (
    <Spin spinning={loadingInsert || loadingUpdate || LoadingListUser}>
      <Form layout="vertical" form={form} onFinish={onFinish}>
        <Divider orientation="left" orientationMargin={0}>
          Thông tin
        </Divider>
        <Row gutter={16}>
          <Col span={8}>
            <Form.Item
              name="companyName"
              label="Tên công ty"
              rules={[{ required: true, message: "Vui lòng nhập tên công ty" }]}
            >
              <Input placeholder="Nhập tên công ty" />
            </Form.Item>
          </Col>
          <Col span={8}>
            <Form.Item
              name="taxNo"
              label="Mã số thuế"
              rules={[{ required: true, message: "Vui lòng nhập mã số thuế" }]}
            >
              <Input placeholder="Nhập mã số thuế" />
            </Form.Item>
          </Col>
          <Col span={8}>
            <Form.Item
              name="phoneNumber"
              label="Số điện thoại"
              rules={[{ required: true, message: "Vui lòng nhập số điện thoại" }]}
            >
              <Input placeholder="Nhập số điện thoại" />
            </Form.Item>
          </Col>

          <Col span={8}>
            <Form.Item
              name="ceoName"
              label="Giám đốc"
              rules={[{ required: true, message: "Vui lòng nhập tên giám đốc" }]}
            >
              <Select
                placeholder="Chọn giám đốc"
                options={ListUser?.listPayload?.map((x) => ({ label: x.fullName, value: x.fullName })) || []}
              >
                {/* Map danh sách kế toán ở đây */}
              </Select>
            </Form.Item>
          </Col>
          <Col span={8}>
            <Form.Item
              name="accountantName"
              label="Kế toán trưởng"
              rules={[{ required: true, message: "Vui lòng chọn kế toán trưởng" }]}
            >
              <Select
                placeholder="Chọn kế toán trưởng"
                options={ListUser?.listPayload?.map((x) => ({ label: x.fullName, value: x.fullName })) || []}
              >
                {/* Map danh sách kế toán ở đây */}
              </Select>
            </Form.Item>
          </Col>
          <Col span={8}>
            <Form.Item name="totalEmployees" label="Tổng số nhân viên">
              <Input type="number" placeholder="Nhập tổng số nhân viên" />
            </Form.Item>
          </Col>

          <Col span={8}>
            <Form.Item name="address" label="Địa chỉ">
              <Input placeholder="Nhập địa chỉ" />
            </Form.Item>
          </Col>
          <Col span={16}>
            <Form.Item name="fullAddress" label="Địa chỉ đầy đủ">
              <Input placeholder="Nhập địa chỉ đầy đủ" />
            </Form.Item>
          </Col>
          <Col span={12}>
            <Form.Item name="businessSector" label="Ngành nghề">
              <Input placeholder="Nhập ngành nghề" />
            </Form.Item>
          </Col>

          <Col span={12}>
            <Form.Item name="positionName" label="Chức danh">
              <Input placeholder="Nhập chức danh" />
            </Form.Item>
          </Col>
          <Col span={12}>
            <Form.Item name="ownershipForm" label="Hình thức sở hữu vốn">
              <Input placeholder="Nhập hình thức sở hữu vốn" />
            </Form.Item>
          </Col>
          <Col span={12}>
            <Form.Item name="regulatoryAgency" label="Cơ quan quản lý">
              <Input placeholder="Nhập cơ quan quản lý" />
            </Form.Item>
          </Col>
        </Row>

        <Divider orientation="left" orientationMargin={0}>
          Kế toán
        </Divider>
        <Row gutter={16}>
          <Col span={8}>
            <Form.Item name="preparedByName" label="Người lập biểu, kế toán">
              <Input placeholder="Nhập tên người lập biểu" />
            </Form.Item>
          </Col>
          <Col span={8}>
            <Form.Item name="reportingPeriod" label="Ký kế toán">
              <Input placeholder="Nhập ký kế toán" />
            </Form.Item>
          </Col>
          <Col span={8}>
            <Form.Item name="reportingPeriodAbbreviation" label="Kỳ kế toán viết tắt">
              <Input placeholder="Nhập ký viết tắt" />
            </Form.Item>
          </Col>
          <Col span={8}>
            <Form.Item name="accountingMethod" label="Hình thức kế toán">
              <Input placeholder="Nhập hình thức kế toán" />
            </Form.Item>
          </Col>

          <Col span={8}>
            <Form.Item
              name="reportingDate"
              label="Ngày kế toán"
              rules={[{ required: true, message: "Vui lòng chọn ngày" }]}
            >
              <DatePicker style={{ width: "100%" }} />
            </Form.Item>
          </Col>
          <Col span={8}>
            <Form.Item name="reportingDateInWords" label="Ngày kế toán (bằng chữ)">
              <Input placeholder="Nhập ngày bằng chữ" />
            </Form.Item>
          </Col>
        </Row>

        <Form.Item style={{ textAlign: "right" }}>
          <Space>
            <Button onClick={() => setVisible(false)} icon={<CloseOutlined />}>
              Hủy
            </Button>
            <Button type="primary" htmlType="submit" loading={loadingInsert || loadingUpdate} icon={<PlusOutlined />}>
              Thêm mới
            </Button>
          </Space>
        </Form.Item>
      </Form>
    </Spin>
  );
}
export const NewAndUpdateCompanyInfo = WithErrorBoundaryCustom(_NewAndUpdateCompanyInfo);
