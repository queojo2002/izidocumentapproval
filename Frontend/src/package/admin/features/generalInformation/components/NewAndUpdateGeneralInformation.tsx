import WithErrorBoundaryCustom from "@units/errorBounDary/WithErrorBoundaryCustom";
import { Button, Card, Col, Divider, Form, Input, Modal, Row, Spin, Typography, Upload } from "antd";
import { useEffect, useRef, useState } from "react";
import ReactCrop from "react-image-crop";
import "react-image-crop/dist/ReactCrop.css";
import {
  useGetGeneralInformationByIdQuery,
  useUpdateGeneralInformationMutation
} from "~/API/services/GeneralInformation.service";
import { HandleError } from "~/package/admin/components";

function _NewAndUpdateGeneralInformation() {
  const [form] = Form.useForm();
  const [fileList, setFileList] = useState<any[]>([]);
  const [fileListFavicon, setFileListFavicon] = useState<any[]>([]);
  const [htmlContent, setHtmlContent] = useState("");
  const [src, setSrc] = useState<string>("");
  const [type, setType] = useState<string>("");
  const [cropOpen, setCropOpen] = useState(false);
  const [crop, setCrop] = useState<any>({
    unit: "px",
    x: 50,
    y: 50,
    width: 200,
    height: 100
  });
  const imgRef = useRef<HTMLImageElement | null>(null);
  const [updateGeneralInformation, { isLoading: loadingUpdateGeneralInformation }] =
    useUpdateGeneralInformationMutation();
  const {
    data: GeneralInformationById,
    isLoading: loadingGeneralInformationById,
    refetch
  } = useGetGeneralInformationByIdQuery();

  const toBase64 = (file: File | Blob) =>
    new Promise<string>((resolve, reject) => {
      const reader = new FileReader();
      reader.readAsDataURL(file);
      reader.onload = () => resolve(String(reader.result));
      reader.onerror = (error) => reject(error);
    });

  const handleSubmit = async (payload: any) => {
    try {
      const id = GeneralInformationById?.payload.id;
      const submitData = { ...payload };

      if (submitData.logo && submitData.logo.length > 0 && submitData.logo[0].originFileObj) {
        const file = submitData.logo[0].originFileObj as File;
        const base64 = await toBase64(file);
        submitData.logo = base64.split(",")[1];
      } else {
        delete submitData.logo;
      }
      if (submitData.favicon && submitData.favicon.length > 0 && submitData.favicon[0].originFileObj) {
        const file = submitData.favicon[0].originFileObj as File;
        const base64 = await toBase64(file);
        submitData.favicon = base64.split(",")[1];
      } else {
        delete submitData.favicon;
      }

      await updateGeneralInformation({
        id: id!,
        generalInformation: submitData
      }).unwrap();
    } catch (error: any) {
      await HandleError(error);
    }
  };
  const [previewOpen, setPreviewOpen] = useState(false);
  const [previewImage, setPreviewImage] = useState("");

  const handlePreview = async (file: any) => {
    if (!file.url && !file.preview && file.originFileObj) {
      file.preview = await toBase64(file.originFileObj);
    }

    setPreviewImage(file.url || file.preview);
    setPreviewOpen(true);
  };

  const handleCropDone = async (type: string) => {
    if (!imgRef.current || !crop.width || !crop.height) return;

    const image = imgRef.current;
    const canvas = document.createElement("canvas");

    const scaleX = image.naturalWidth / image.width;
    const scaleY = image.naturalHeight / image.height;

    canvas.width = crop.width;
    canvas.height = crop.height;

    const ctx = canvas.getContext("2d")!;
    ctx.drawImage(
      image,
      crop.x * scaleX,
      crop.y * scaleY,
      crop.width * scaleX,
      crop.height * scaleY,
      0,
      0,
      crop.width,
      crop.height
    );

    canvas.toBlob((blob) => {
      if (!blob) return;

      const file = new File([blob], "logo.png", { type: "image/png" });

      const newFile = {
        uid: "-1",
        name: file.name,
        status: "done",
        originFileObj: file,
        url: URL.createObjectURL(file)
      };

      setFileList([newFile]);
      form.setFieldValue(type, [newFile]);

      setCropOpen(false);
      setSrc("");
    });
  };

  useEffect(() => {
    if (GeneralInformationById?.payload.id) {
      form.setFieldsValue(GeneralInformationById.payload);
      refetch();
    } else {
      form.resetFields();
    }
  }, [GeneralInformationById, form]);
  useEffect(() => {
    if (GeneralInformationById?.payload?.logo) {
      const base64 = GeneralInformationById.payload.logo;

      const file: any = {
        uid: "-1",
        name: "logo.png",
        status: "done",
        url: `data:image/png;base64,${base64}`
      };

      setFileList([file]);
      form.setFieldValue("logo", [file]);
    }
  }, [GeneralInformationById]);
  useEffect(() => {
    if (GeneralInformationById?.payload?.favicon) {
      const base64 = GeneralInformationById.payload.favicon;

      const file: any = {
        uid: "-1",
        name: "favicon.png",
        status: "done",
        url: `data:image/png;base64,${base64}`
      };

      setFileListFavicon([file]);
      form.setFieldValue("favicon", [file]);
    }
  }, [GeneralInformationById]);

  return (
    <Spin spinning={loadingUpdateGeneralInformation || loadingGeneralInformationById}>
      <Form form={form} layout="vertical" onFinish={handleSubmit}>
        <Modal open={previewOpen} footer={null} onCancel={() => setPreviewOpen(false)}>
          <img alt="logo" style={{ width: "100%" }} src={previewImage} />
        </Modal>

        <Modal
          open={cropOpen}
          maskClosable={false}
          keyboard={false}
          onOk={() => handleCropDone(type)}
          onCancel={() => {
            setCropOpen(false);
            setSrc("");
          }}
        >
          <ReactCrop
            crop={crop}
            onChange={(c) => setCrop(c)}
            aspect={undefined} // 👈 KHÔNG khóa
          >
            <img ref={imgRef} src={src} style={{ maxWidth: "100%" }} alt="" />
          </ReactCrop>
        </Modal>

        <Typography.Title level={2}>Thông tin công ty</Typography.Title>
        <Divider />
        <Card bordered={false} className="criclebox">
          <Row gutter={[24, 0]}>
            <Col span={12}>
              <Form.Item
                label="Tên công ty"
                name="organizationName"
                rules={[{ required: true, message: "Vui lòng nhập tên đơn vị" }]}
              >
                <Input placeholder="Nhập tên đơn vị" />
              </Form.Item>
            </Col>

            <Col span={12}>
              <Form.Item label="Mã số thuế" name="taxCode">
                <Input placeholder="Nhập mã số thuế" />
              </Form.Item>
            </Col>

            <Col span={12}>
              <Form.Item label="Số tài khoản" name="bankAccount">
                <Input placeholder="Nhập số tài khoản" />
              </Form.Item>
            </Col>

            <Col span={12}>
              <Form.Item label="Số điện thoại" name="phone">
                <Input placeholder="Nhập số điện thoại" />
              </Form.Item>
            </Col>

            <Col span={12}>
              <Form.Item label="Email" name="email" rules={[{ type: "email", message: "Email không hợp lệ" }]}>
                <Input placeholder="Nhập email" />
              </Form.Item>
            </Col>

            <Col span={12}>
              <Form.Item label="Giờ làm việc" name="workingTime">
                <Input placeholder="Ví dụ: 8:00 - 17:30" />
              </Form.Item>
            </Col>

            <Col span={24}>
              <Form.Item label="Địa chỉ" name="address">
                <Input.TextArea placeholder="Nhập địa chỉ" />
              </Form.Item>
            </Col>
            <Col span={24}>
              <Form.Item label="Copyright" name="copyright">
                <Input.TextArea
                  value={htmlContent}
                  onChange={(e) => setHtmlContent(e.target.value)}
                  placeholder="© 2025 Company name"
                />
              </Form.Item>
            </Col>

            <Col span={12}>
              <Form.Item
                name="logo"
                label="Upload logo"
                valuePropName="fileList" // bind fileList vào form
                getValueFromEvent={(e: any) => e.fileList}
                rules={[{ required: true, message: "Vui lòng tải lên ảnh logo" }]}
              >
                <Upload
                  accept="image/*"
                  listType="picture-card"
                  maxCount={1}
                  beforeUpload={(fileList) => {
                    const reader = new FileReader();
                    reader.onload = () => {
                      setSrc(reader.result as string);
                      setCropOpen(true);
                    };
                    setType("logo");
                    reader.readAsDataURL(fileList);
                    return false;
                  }}
                  onPreview={handlePreview}
                  onChange={({ fileList }) => {
                    setFileList(fileList);
                    form.setFieldValue("logo", fileList);
                  }}
                  fileList={fileList}
                >
                  <div>Upload</div>
                </Upload>
                {/* </ReactCrop> */}
              </Form.Item>
            </Col>
            <Col span={12}>
              <Form.Item
                name="favicon"
                label="Upload favicon"
                valuePropName="fileList"
                getValueFromEvent={(e: any) => e.fileList}
                rules={[{ required: true, message: "Vui lòng tải lên ảnh favicon" }]}
              >
                {/* <ImgCrop aspect={1.4}> */}
                <Upload
                  accept="image/*"
                  listType="picture-card"
                  maxCount={1}
                  beforeUpload={(fileList) => {
                    const reader = new FileReader();
                    reader.onload = () => {
                      setSrc(reader.result as string);
                      setCropOpen(true);
                    };
                    setType("favicon");
                    reader.readAsDataURL(fileList);
                    return false;
                  }}
                  onPreview={handlePreview}
                  onChange={({ fileList }) => {
                    setFileListFavicon(fileList);
                    form.setFieldValue("favicon", fileList);
                  }}
                  fileList={fileListFavicon}
                >
                  <div>Upload</div>
                </Upload>
                {/* </ImgCrop> */}
              </Form.Item>
            </Col>
          </Row>

          <Row justify="end" gutter={8}>
            <Col>
              <Button>Xóa</Button>
            </Col>
            <Col>
              <Button type="primary" htmlType="submit">
                Lưu
              </Button>
            </Col>
          </Row>
        </Card>
      </Form>
    </Spin>
  );
}

export const NewAndUpdateGeneralInformation = WithErrorBoundaryCustom(_NewAndUpdateGeneralInformation);
