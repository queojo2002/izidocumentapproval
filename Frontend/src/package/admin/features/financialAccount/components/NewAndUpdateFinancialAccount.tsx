import { HandleError } from "@admin/components";
import { CloseOutlined, DeleteOutlined, EditOutlined, PlusOutlined, SaveOutlined } from "@ant-design/icons";
import { FinancialAccountDTO } from "@models/FinancialAccountDTO";
import WithErrorBoundaryCustom from "@units/errorBounDary/WithErrorBoundaryCustom";
import { Button, Col, Divider, Form, Input, Row, Space, Spin, Table } from "antd";
import { useEffect, useState } from "react";
import {
  useGetFinancialAccountByIdQuery,
  useInsertListFinancialAccountMutation,
  useUpdateFinancialAccountMutation
} from "~/API/services/FinancialAccountApis.service";

interface IProps {
  setVisible: (value: boolean) => void;
  id?: string;
  getFinancialAccount?: any;
}

interface ChildAccount {
  key: string;
  accountNo: string;
  accountName: string;
  description?: string;
  isEditing?: boolean;
}

function _NewAndUpdateFinancialAccount(props: IProps) {
  const { setVisible, id, getFinancialAccount } = props;

  const { data: FinancialAccount, isLoading: LoadingFinancialAccount } = useGetFinancialAccountByIdQuery(
    { id: id! },
    { skip: !id }
  );

  const [newFinancialAccount] = useInsertListFinancialAccountMutation();
  const [updateFinancialAccount] = useUpdateFinancialAccountMutation();
  const [formRef] = Form.useForm();

  const [childAccounts, setChildAccounts] = useState<ChildAccount[]>([]);

  useEffect(() => {
    const data = getFinancialAccount || FinancialAccount?.payload;

    if (id && data) {
      formRef.setFieldsValue(data);

      // Set vào bảng child
      setChildAccounts(
        data.children?.map((c: any) => ({
          key: c.id || Math.random().toString(),
          id: c.id,
          accountNo: c.accountNo,
          accountName: c.accountName,
          description: c.description,
          isEditing: false
        })) ?? []
      );
    } else {
      formRef.resetFields();
      setChildAccounts([]);
    }
  }, [id, getFinancialAccount, FinancialAccount, formRef]);

  // Thêm child
  const handleAddChild = () => {
    setChildAccounts([
      ...childAccounts,
      { key: Math.random().toString(), accountNo: "", accountName: "", description: "", isEditing: true }
    ]);
  };

  // Sửa child
  const handleEdit = (key: string) => {
    setChildAccounts(childAccounts.map((item) => (item.key === key ? { ...item, isEditing: !item.isEditing } : item)));
  };

  // Xóa child
  const handleDelete = (key: string) => {
    setChildAccounts(childAccounts.filter((item) => item.key !== key));
  };

  // Lưu thay đổi child
  const handleSaveChild = (key: string, field: keyof ChildAccount, value: string) => {
    setChildAccounts(childAccounts.map((item) => (item.key === key ? { ...item, [field]: value } : item)));
  };

  const columns = [
    {
      title: "STT",
      dataIndex: "index",
      render: (_: any, __: any, index: number) => index + 1
    },
    {
      title: "Số tài khoản",
      dataIndex: "accountNo",
      render: (text: string, record: ChildAccount) =>
        record.isEditing ? (
          <Input defaultValue={text} onChange={(e) => handleSaveChild(record.key, "accountNo", e.target.value)} />
        ) : (
          text
        )
    },
    {
      title: "Tên tài khoản",
      dataIndex: "accountName",
      render: (text: string, record: ChildAccount) =>
        record.isEditing ? (
          <Input defaultValue={text} onChange={(e) => handleSaveChild(record.key, "accountName", e.target.value)} />
        ) : (
          text
        )
    },
    {
      title: "Mô tả",
      dataIndex: "description",
      render: (text: string, record: ChildAccount) =>
        record.isEditing ? (
          <Input defaultValue={text} onChange={(e) => handleSaveChild(record.key, "description", e.target.value)} />
        ) : (
          text
        )
    },
    {
      title: "Chức năng",
      dataIndex: "actions",
      render: (_: any, record: ChildAccount) => (
        <Space>
          <Button icon={<EditOutlined />} size="small" onClick={() => handleEdit(record.key)}>
            {record.isEditing ? "Xong" : "Sửa"}
          </Button>
          <Button icon={<DeleteOutlined />} danger size="small" onClick={() => handleDelete(record.key)}>
            Xóa
          </Button>
        </Space>
      )
    }
  ];

  const onFinish = async (values: FinancialAccountDTO) => {
    try {
      if (!values.parentFinanceAccountId) {
        values.parentFinanceAccountId = null;
      }

      const payload: Partial<FinancialAccountDTO> = {
        id: id ?? "00000000-0000-0000-0000-000000000000",
        accountNo: values.accountNo,
        accountName: values.accountName,
        description: values.description,
        parentFinanceAccountId: getFinancialAccount?.parentFinanceAccountId ?? null,
        children: childAccounts.map(
          (c): FinancialAccountDTO => ({
            id: (c as any).id ?? "00000000-0000-0000-0000-000000000000",
            accountNo: c.accountNo,
            accountName: c.accountName,
            description: c.description ?? null,
            parentFinanceAccountId: id ?? null,
            no: 0,
            created: new Date(),
            modified: new Date(),
            createdById: null,
            modifiedById: null,
            createdBy: null,
            modifiedBy: null,
            createdByFullName: null,
            modifiedByFullName: null,
            children: []
          })
        )
      };

      const result = id
        ? await updateFinancialAccount({
            FinancialAccount: payload
          }).unwrap()
        : await newFinancialAccount({
            FinancialAccount: payload
          }).unwrap();

      if (result.success) {
        setVisible(false);
        formRef.resetFields();
        setChildAccounts([]);
      }
    } catch (e: any) {
      await HandleError(e);
    }
  };

  return (
    <div className="NewAndUpdateFinancialAccount">
      <Spin spinning={LoadingFinancialAccount}>
        <Row>
          <Col span={24}>
            <Form form={formRef} layout="vertical" onFinish={onFinish}>
              <Row gutter={16}>
                <Col span={12}>
                  <Form.Item
                    label="Số tài khoản"
                    name="accountNo"
                    rules={[{ required: true, message: "Nhập số tài khoản!" }]}
                  >
                    <Input />
                  </Form.Item>
                </Col>
                <Col span={12}>
                  <Form.Item
                    label="Tên tài khoản"
                    name="accountName"
                    rules={[{ required: true, message: "Nhập tên tài khoản!" }]}
                  >
                    <Input />
                  </Form.Item>
                </Col>
              </Row>

              <Form.Item label="Mô tả" name="description">
                <Input.TextArea rows={2} />
              </Form.Item>

              <Divider />

              <h3>Danh sách tài khoản con</h3>
              <Button type="primary" icon={<PlusOutlined />} onClick={handleAddChild} style={{ marginBottom: 8 }}>
                Thêm
              </Button>
              <Table rowKey="key" columns={columns} dataSource={childAccounts} pagination={false} />

              <Space style={{ marginTop: 16 }}>
                <Button onClick={() => setVisible(false)} icon={<CloseOutlined />}>
                  Đóng
                </Button>
                <Button type="primary" onClick={() => formRef.submit()} icon={<SaveOutlined />}>
                  Lưu
                </Button>
              </Space>
            </Form>
          </Col>
        </Row>
      </Spin>
    </div>
  );
}

export const NewAndUpdateFinancialAccount = WithErrorBoundaryCustom(_NewAndUpdateFinancialAccount);
