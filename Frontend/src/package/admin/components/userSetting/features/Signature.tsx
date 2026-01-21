import { HandleError, ModalContent } from "@admin/components";
import { DeleteOutlined, PlusCircleOutlined } from "@ant-design/icons";
import { useGetUserQuery } from "@API/services/UserApis.service";
import WithErrorBoundaryCustom from "@units/errorBounDary/WithErrorBoundaryCustom";
import { Button, Card, Col, Divider, Form, Popconfirm, Radio, Row, Space, Spin, Table, Typography } from "antd";
import { useEffect, useMemo, useState } from "react";
import {
  useDeleteSignatureMutation,
  useGetListSignatureByUserIdQuery,
  useGetListSignatureQuery,
  useInsertSignatureMutation,
  useSetDefaultSignatureTemplateMutation
} from "~/API/services/Signature.service";
import { SignatureDTO } from "~/models/SignatureDTO";
import { NewAndUpdateSignature } from "~/package/admin/features/signature";

function _Signature() {
  const { data, isLoading } = useGetUserQuery({ fetch: false });
  const [isOpenModal, setIsOpenModal] = useState<boolean>(false);
  const [id, setId] = useState<string | undefined>(undefined);
  const [editingSignature, setEditingSignature] = useState<SignatureDTO | undefined>(undefined);
  const [form] = Form.useForm();

  const userId = data?.payload.data.id;

  const [insertSignature, { isLoading: loadingInsert }] = useInsertSignatureMutation();
  const [deleteSignature, { isLoading: loadingDelete }] = useDeleteSignatureMutation();

  const {
    data: listSignatureByUserId,
    isLoading: LoadingListSignatureByUserId,
    refetch: refetchListSignatureByUserId
  } = useGetListSignatureByUserIdQuery({ userId: userId! }, { skip: !userId });
  const { data: listSignature, isLoading: LoadingListSignature } = useGetListSignatureQuery({
    pageSize: 0,
    pageNumber: 0
  });

  const [setSignatureActive, { isLoading: LoadingSetSignatureActive }] = useSetDefaultSignatureTemplateMutation();

  const hasSignature = useMemo(() => {
    if (!userId) return false;

    const list = Array.isArray(listSignature?.listPayload) ? listSignature?.listPayload : [];

    return list?.some((sig) => sig.userId === userId);
  }, [userId, listSignature]);

  const handleSetActive = async (id: string) => {
    try {
      await setSignatureActive({ id }).unwrap(); // call API update isActive
      refetchListSignatureByUserId(); // reload table
    } catch (err: any) {
      await HandleError(err);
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
      refetchListSignatureByUserId();
    }
  };

  const onFinish = async (payload: any) => {
    try {
      const res = await insertSignature(payload).unwrap();
      if (res.success) {
        form.resetFields();
      }
    } catch (error: any) {
      await HandleError(error);
    }
  };

  useEffect(() => {
    if (userId) {
      form.setFieldsValue(Signature);
      refetchListSignatureByUserId();
    } else {
      form.resetFields();
    }
  }, [userId, Signature, form]);

  useEffect(() => {
    if (!isOpenModal) {
      refetchListSignatureByUserId();
    }
  }, [isOpenModal]);
  return (
    <div className="Signature">
      <Spin spinning={isLoading || LoadingListSignatureByUserId || LoadingSetSignatureActive || LoadingListSignature}>
        <Card bordered={false} className="criclebox h-full">
          <Typography.Title level={4}>Chữ ký số</Typography.Title>
          <Divider />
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
                  {userId &&
                    (hasSignature ? (
                      <Button
                        loading={loadingInsert}
                        onClick={() => {
                          setId(undefined);
                          setIsOpenModal(true);
                          setEditingSignature(undefined);
                        }}
                        icon={<PlusCircleOutlined />}
                        type="primary"
                      >
                        Thêm chữ ký
                      </Button>
                    ) : (
                      <Typography.Text type="warning" strong>
                        Người dùng chưa được phép tạo chữ ký số
                      </Typography.Text>
                    ))}
                </Space>
              </Col>
              <Col span={24}>
                <Table
                  scroll={{
                    x: "max-content"
                  }}
                  bordered={true}
                  rowKey="id"
                  size="middle"
                  columns={[
                    {
                      title: "Ảnh chữ ký",
                      dataIndex: "imageFile",
                      key: "imageFile",
                      responsive: ["xs", "sm", "md", "lg", "xl"],
                      render: (file: string) => <img src={`data:image/png;base64,${file}`} style={{ width: 100 }} />
                    },
                    {
                      title: "Loại chữ ký",
                      dataIndex: "typeSignature",
                      key: "typeSignature",
                      responsive: ["xs", "sm", "md", "lg", "xl"],
                      render: (val) => (val === 1 ? "Nội bộ" : "Online")
                    },

                    {
                      title: "Đang được sử dụng",
                      dataIndex: "isActive",
                      key: "isActive",
                      responsive: ["xs", "sm", "md", "lg", "xl"],
                      render: (val, record) => <Radio checked={val} onChange={() => handleSetActive(record.id)} />
                    },
                    {
                      title: "Hiệu chỉnh",
                      dataIndex: "ActionOne",
                      width: "30%",
                      align: "center",
                      responsive: ["xs", "sm", "md", "lg", "xl"],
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
                  dataSource={listSignatureByUserId?.listPayload || []}
                />
              </Col>
            </Row>
          </Form>
        </Card>
      </Spin>
    </div>
  );
}

export const Signature = WithErrorBoundaryCustom(_Signature);
