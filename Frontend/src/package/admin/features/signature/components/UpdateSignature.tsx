import { DeleteOutlined, PlusCircleOutlined } from "@ant-design/icons";
import WithErrorBoundaryCustom from "@units/errorBounDary/WithErrorBoundaryCustom";
import { Button, Col, Form, message, Popconfirm, Radio, Row, Space, Spin, Table } from "antd";
import { useEffect, useState } from "react";
import {
  useDeleteSignatureMutation,
  useGetListSignatureByUserIdQuery,
  useInsertSignatureMutation,
  useSetDefaultSignatureTemplateMutation
} from "~/API/services/Signature.service";
import { SignatureDTO } from "~/models/SignatureDTO";
import { HandleError, ModalContent } from "~/package/admin/components";
import { NewAndUpdateSignature } from "./NewAndUpdateSignature";

interface IProps {
  userId?: string;
  setVisible: (v: boolean) => void;
  Signature?: any;
}
function _UpdateSignature(props: IProps) {
  const { userId, setVisible, Signature } = props;
  const [isOpenModal, setIsOpenModal] = useState<boolean>(false);
  const [id, setId] = useState<string | undefined>(undefined);
  const [editingSignature] = useState<SignatureDTO | undefined>(undefined);
  const [form] = Form.useForm();

  const [insertSignature, { isLoading: loadingInsert }] = useInsertSignatureMutation();
  const [deleteSignature, { isLoading: loadingDelete }] = useDeleteSignatureMutation();

  const {
    data: listSignature,
    isLoading: LoadingListSignature,
    refetch: refetchListSignature
  } = useGetListSignatureByUserIdQuery({ userId: userId! }, { skip: !userId });
  const [setSignatureActive, { isLoading: LoadingSetSignatureActive }] = useSetDefaultSignatureTemplateMutation();

  const handleSetActive = async (id: string) => {
    try {
      await setSignatureActive({ id }).unwrap(); // call API update isActive
      refetchListSignature(); // reload table
    } catch (err) {
      message.error("Cập nhật chữ ký thất bại");
    }
  };
  const handleDeleteSignature = async (id: string) => {
    try {
      await deleteSignature({
        idSignature: [id]
      }).unwrap();
    } catch (e: any) {
      await HandleError(e);
    } finally {
      refetchListSignature();
    }
  };

  const onFinish = async (payload: any) => {
    try {
      const res = await insertSignature(payload).unwrap();
      if (res.success) {
        form.resetFields();
        setVisible(false);
      }
    } catch (error: any) {
      await HandleError(error);
    }
  };

  useEffect(() => {
    if (userId) {
      form.setFieldsValue(Signature);
      refetchListSignature();
    } else {
      form.resetFields();
    }
  }, [userId, Signature, form]);
  useEffect(() => {
    if (!isOpenModal) {
      refetchListSignature();
    }
  }, [isOpenModal]);

  return (
    <Spin spinning={LoadingListSignature || LoadingSetSignatureActive}>
      <Form layout="vertical" form={form} onFinish={onFinish} initialValues={{ Signature: 1 }}>
        <ModalContent visible={isOpenModal} setVisible={setIsOpenModal} title={"Thêm mới"} width={"600px"}>
          <NewAndUpdateSignature setVisible={setIsOpenModal} id={id} userId={userId} Signature={editingSignature} />
        </ModalContent>
        <Row gutter={16}>
          <Col span={24}>
            <Space
              style={{
                marginBottom: 16
              }}
              wrap
            >
              <Button
                loading={loadingInsert}
                onClick={() => {
                  setId(undefined);
                  setIsOpenModal(true);
                }}
                icon={<PlusCircleOutlined />}
                type="primary"
              >
                Thêm chữ ký
              </Button>
            </Space>
          </Col>
          <Col span={24}>
            <Table
              columns={[
                {
                  title: "Ảnh chữ ký",
                  dataIndex: "imageFile",
                  key: "imageFile",
                  render: (file: string) => <img src={`data:image/png;base64,${file}`} style={{ width: 100 }} />
                },
                {
                  title: "Loại chữ ký",
                  dataIndex: "typeSignature",
                  key: "typeSignature",
                  render: (val) => (val === 1 ? "Nội bộ" : "Online")
                },

                {
                  title: "Đang được sử dụng",
                  dataIndex: "isActive",
                  key: "isActive",
                  render: (val, record) => <Radio checked={val} onChange={() => handleSetActive(record.id)} />
                },
                {
                  title: "Hiệu chỉnh",
                  dataIndex: "ActionOne",
                  width: "30%",
                  align: "center",
                  render: (_, record) => (
                    <Space size={8}>
                      <Popconfirm
                        title={`Xóa chữ ký này?`}
                        onConfirm={() => handleDeleteSignature(record.id)}
                        okText="Xóa"
                        cancelText="Hủy"
                      >
                        <Button
                          type="link"
                          danger
                          loading={loadingDelete}
                          style={{ width: "100%" }}
                          icon={<DeleteOutlined />}
                        >
                          Xóa
                        </Button>
                      </Popconfirm>
                    </Space>
                  )
                }
              ]}
              dataSource={listSignature?.listPayload || []}
              rowKey="id"
            />
          </Col>
        </Row>
      </Form>
    </Spin>
  );
}
export const UpdateSignature = WithErrorBoundaryCustom(_UpdateSignature);
