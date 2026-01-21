import { CheckOutlined, CloseOutlined, PlusOutlined } from "@ant-design/icons";
import WithErrorBoundaryCustom from "@units/errorBounDary/WithErrorBoundaryCustom";
import { Button, Col, Form, Row, Select, Space, Spin, Upload } from "antd";
import ImgCrop from "antd-img-crop";
import { Option } from "antd/lib/mentions";
import { useEffect, useState } from "react";
import {
  useGetListSignatureActiveQuery,
  useInsertSignatureMutation,
  useUpdateSignatureMutation
} from "~/API/services/Signature.service";
import { useGetListUserAvailableQuery } from "~/API/services/UserApis.service";
import { HandleError } from "~/package/admin/components";

interface IProps {
  id?: string;
  userId?: string;
  setVisible: (v: boolean) => void;
  Signature?: any;
}

function _NewAndUpdateSignature(props: IProps) {
  const { id, setVisible, userId, Signature } = props;
  const [form] = Form.useForm();
  const [fileList, setFileList] = useState<any[]>([]);

  const { data: ListSignatureActive, isLoading: LoadingListSignatureActive } = useGetListSignatureActiveQuery({
    pageSize: 0,
    pageNumber: 0
  });

  const [insertSignature, { isLoading: loadingInsert }] = useInsertSignatureMutation();
  const [updateSignature, { isLoading: loadingUpdate }] = useUpdateSignatureMutation();
  const { data: ListUser, isLoading: LoadingListUser } = useGetListUserAvailableQuery({
    pageSize: 0,
    pageNumber: 0
  });

  const toBase64 = (file: File | Blob) =>
    new Promise<string>((resolve, reject) => {
      const reader = new FileReader();
      reader.readAsDataURL(file);
      reader.onload = () => resolve(String(reader.result));
      reader.onerror = (error) => reject(error);
    });

  const onFinish = async (payload: any) => {
    try {
      if (id) {
        const res = await updateSignature({
          id,
          Signature: { ...payload }
        }).unwrap();
        if (res.success) setVisible(false);
        else form.setFieldsValue(Signature);
      } else {
        if (payload.imageFile?.length > 0) {
          const file = payload.imageFile[0].originFileObj || payload.imageFile[0];
          const base64 = await toBase64(file);
          payload.imageFile = base64.split(",")[1];
        }
        payload.isActive = !userId;

        const res = await insertSignature(payload).unwrap();
        if (res.success) {
          form.resetFields();
          setVisible(false);
        }
      }
    } catch (error: any) {
      await HandleError(error);
    }
  };
  // Giả sử SignatureList là danh sách chữ ký hiện có
  const existingUserIds = ListSignatureActive?.listPayload?.map((sig) => sig.userId) || [];

  // Tạo options cho Select
  const userOptions =
    ListUser?.listPayload?.map((user) => ({
      label: user.fullName,
      value: user.id,
      disabled: existingUserIds.includes(user.id) // nếu đã có chữ ký → disable
    })) || [];

  useEffect(() => {
    if (userId) form.setFieldsValue({ userId });
  }, [userId]);

  return (
    <Spin spinning={LoadingListUser || LoadingListSignatureActive}>
      <Form layout="vertical" form={form} onFinish={onFinish}>
        <Row gutter={16}>
          <Col span={24}>
            <Form.Item label="Người dùng" name="userId">
              <Select placeholder="Chọn người dùng" style={{ height: 40 }} options={userOptions} disabled={!!userId} />
            </Form.Item>
          </Col>

          <Col span={24}>
            <Form.Item
              name="typeSignature"
              label="Loại chữ ký"
              rules={[{ required: true, message: "Vui lòng chọn loại chữ ký" }]}
            >
              <Select placeholder="Chọn loại">
                <Option value="1">Nội bộ</Option>
                <Option value="2">Online</Option>
              </Select>
            </Form.Item>
          </Col>

          <Col span={24}>
            <Form.Item
              name="imageFile"
              label="Upload chữ ký"
              valuePropName="fileList" // bind fileList vào form
              getValueFromEvent={(e: any) => e.fileList}
              rules={[{ required: true, message: "Vui lòng tải lên ảnh chữ ký" }]}
            >
              <ImgCrop rotationSlider aspect={2}>
                <Upload
                  accept="image/*"
                  listType="picture-card"
                  maxCount={1}
                  onChange={({ fileList }) => {
                    setFileList(fileList); // update state để thumbnail hiện
                    form.setFieldValue("imageFile", fileList); // update form value
                  }}
                  fileList={fileList}
                >
                  <div>Upload</div>
                </Upload>
              </ImgCrop>
            </Form.Item>
          </Col>

          <Col span={24}>
            <Form.Item>
              <Space style={{ float: "right" }}>
                <Button onClick={() => setVisible(false)} icon={<CloseOutlined />}>
                  Hủy
                </Button>
                <Button
                  type="primary"
                  htmlType="submit"
                  loading={loadingInsert || loadingUpdate}
                  icon={id ? <CheckOutlined /> : <PlusOutlined />}
                >
                  {id ? "Cập nhật" : "Thêm mới"}
                </Button>
              </Space>
            </Form.Item>
          </Col>
        </Row>
      </Form>
    </Spin>
  );
}

export const NewAndUpdateSignature = WithErrorBoundaryCustom(_NewAndUpdateSignature);
