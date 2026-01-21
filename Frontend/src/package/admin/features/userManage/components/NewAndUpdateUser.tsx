import { HandleError } from "@admin/components";
import { arrayToTree, renderTree } from "@admin/features/unit";
import { CheckCircleOutlined } from "@ant-design/icons";
import { useGetListUnitAvailableQuery } from "@API/services/UnitApis.service";
import {
  useCreateUserMutation,
  useForgotPasswordMutation,
  useGetUserByIdQuery,
  useUpdateUserMutation
} from "@API/services/UserApis.service";
import { useGetListUserTypeQuery } from "@API/services/UserType.service";
import WithErrorBoundaryCustom from "@units/errorBounDary/WithErrorBoundaryCustom";
import {
  Button,
  Checkbox,
  Col,
  DatePicker,
  Form,
  Input,
  message,
  Popconfirm,
  Row,
  Select,
  Space,
  Spin,
  Table,
  Tooltip,
  TreeSelect
} from "antd";
import dayjs from "dayjs";
import { useEffect, useState } from "react";
import { UnitDTO } from "~/models/unitDto";
import { UserDTO } from "~/models/userDto";
import { flattenTree } from "~/package/admin/components/utils/arrayToTree";

interface NewAndUpdateUserProps {
  setVisible: (value: boolean) => void;
  idUser?: string;
}

function _NewAndUpdateUser(props: NewAndUpdateUserProps) {
  const { setVisible, idUser } = props;
  const [addUser, { isLoading: isLoadingInsertUser }] = useCreateUserMutation();
  const { data: ListUnit, isLoading: isLoadingListUnit } = useGetListUnitAvailableQuery({ pageSize: 0, pageNumber: 0 });
  const { data: ListUserType, isLoading: isLoadingListUserType } = useGetListUserTypeQuery({
    pageSize: 0,
    pageNumber: 0
  });
  const { data, isLoading } = useGetUserByIdQuery({ id: idUser }, { skip: !idUser });
  const [updateUser, { isLoading: isLoadingUpdateUser }] = useUpdateUserMutation();
  const [forGotPassword, { isLoading: isLoadingForgotPassword }] = useForgotPasswordMutation();
  const [formRef] = Form.useForm();
  const arrayToTreeSelect = arrayToTree(ListUnit?.listPayload ?? []);
  const [selectedUnits, setSelectedUnits] = useState<UnitDTO[]>([]);
  const [headUnitId, setHeadUnitId] = useState<string | null>(null);

  useEffect(() => {
    formRef.resetFields();
    if (data?.payload && idUser) {
      const units = data.payload.userUnitList || ([] as any[]);
      formRef.setFieldsValue({
        ...data?.payload,
        birthDay: data?.payload?.birthDay ? dayjs(data?.payload?.birthDay) : null,
        userUnitList: data?.payload?.userUnitList?.map((u: any) => u.id) || [],
        userTypeList: data?.payload?.userTypeList?.map((u: any) => u.id) || []
      });

      setSelectedUnits(
        units.map((u: any) => ({
          ...u,
          id: u.id,
          unitName: u.unitName,
          unitCode: u.unitCode,
          isHeadCount: u.isHeadCount
        }))
      );
      const headUnit = units.find((u: any) => u.isHeadCount);
      setHeadUnitId(headUnit ? headUnit.id : null);
    } else {
      formRef.resetFields();
      setSelectedUnits([]);
    }
  }, [data?.payload, formRef, idUser]);

  const onfinish = async (values: UserDTO) => {
    try {
      if (values.birthDay) {
        values.birthDay = dayjs(values.birthDay).format("YYYY-MM-DD");
      }
      if (!headUnitId) {
        message.warning("Vui lòng chọn phòng ban chính!");
        return;
      }
      values.unitId = headUnitId;

      const userTypeListFull =
        ListUserType?.listPayload
          ?.filter((ut) => values.userTypeList?.includes(ut.id))
          ?.map((ut) => ({
            id: ut.id,
            typeName: ut.typeName,
            typeCode: ut.typeCode
          })) || [];

      const userUnitListFull =
        ListUnit?.listPayload
          ?.filter((ut) => values.userUnitList?.includes(ut.id))
          ?.map((ut) => ({
            id: ut.id,
            unitName: ut.unitName,
            unitCode: ut.unitCode,
            isHeadCount: ut.id === headUnitId ? true : false
          })) || [];
      const newData = new FormData();

      Object.entries(values).forEach(([key, value]) => {
        if (key !== "userTypeList" && key !== "userUnitList") {
          newData.append(key, value ?? "");
        }
      });

      newData.append("isActive", "true");
      newData.append("userTypeList", JSON.stringify(userTypeListFull));
      newData.append("UserUnitList", JSON.stringify(userUnitListFull));

      const result = idUser
        ? await updateUser({ user: newData as Partial<UserDTO> }).unwrap()
        : await addUser({ user: newData as Partial<UserDTO> }).unwrap();
      if (result.success) {
        setVisible(false);
      }
    } catch (error: any) {
      await HandleError(error);
    }
  };

  return (
    <div className="NewAndUpdateUser">
      <Spin spinning={isLoading} size="large">
        <Form onFinish={onfinish} layout={"horizontal"} labelCol={{ span: 4 }} form={formRef}>
          <Form.Item name={"id"} />
          <Row>
            <Col xs={24} sm={24} md={24} lg={24} xl={24}>
              <Form.Item
                label="Họ và tên"
                name="fullName"
                rules={[
                  {
                    required: true,
                    message: "Vui lòng nhập họ và tên"
                  }
                ]}
              >
                <Input />
              </Form.Item>
              <Form.Item
                label="Tên đăng nhập"
                name="userName"
                rules={[
                  {
                    required: true,
                    message: "Vui lòng nhập tên đăng nhập"
                  }
                ]}
              >
                <Input />
              </Form.Item>
              <Form.Item
                label="Ngày tháng năm sinh"
                name="birthDay"
                rules={[
                  {
                    required: true,
                    message: "Vui lòng nhập mã nhân viên"
                  }
                ]}
              >
                <DatePicker style={{ width: "100%" }} format="DD/MM/YYYY" placeholder="00/00/0000" />
              </Form.Item>

              <Form.Item
                label="Email"
                name="email"
                rules={[
                  {
                    required: true,
                    message: "Vui lòng nhập email"
                  },
                  {
                    type: "email",
                    message: "Email không hợp lệ"
                  }
                ]}
              >
                <Input />
              </Form.Item>
              <Form.Item
                label="Mật khẩu"
                name="password"
                rules={
                  idUser
                    ? []
                    : [
                        {
                          required: true,
                          message: "Vui lòng nhập mật khẩu"
                        },
                        {
                          min: 8,
                          message: "Mật khẩu phải có ít nhất 8 ký tự"
                        },
                        {
                          pattern: /(?=.*[a-z])/,
                          message: "Mật khẩu phải chứa ít nhất một chữ cái viết thường"
                        },
                        {
                          pattern: /(?=.*[A-Z])/,
                          message: "Mật khẩu phải chứa ít nhất một chữ cái viết hoa"
                        },
                        {
                          pattern: /(?=.*\d)/,
                          message: "Mật khẩu phải chứa ít nhất một chữ số"
                        },
                        {
                          pattern: /(?=.*[!@#$%^&*])/,
                          message: "Mật khẩu phải chứa ít nhất một ký tự đặc biệt"
                        }
                      ]
                }
                hidden={!!idUser}
              >
                <Input.Password allowClear />
              </Form.Item>

              <Form.Item
                label="Số điện thoại"
                name="phone"
                rules={[
                  { required: true, message: "Vui lòng nhập số điện thoại" },
                  { max: 15, message: "Số điện thoại không được vượt quá 15 ký tự" }
                ]}
              >
                <Input allowClear />
              </Form.Item>
              <Form.Item label="Địa chỉ" name="address">
                <Input.TextArea rows={3} allowClear />
              </Form.Item>
              <Form.Item label="Ghi chú" name="description">
                <Input.TextArea rows={3} allowClear />
              </Form.Item>

              <Form.Item
                name={"userUnitList"}
                label="Chọn phòng ban"
                rules={[
                  {
                    required: true,
                    message: "Vui lòng chọn phòng ban"
                  }
                ]}
              >
                <TreeSelect
                  placeholder={"Chọn phòng ban"}
                  loading={isLoadingListUnit}
                  showSearch
                  treeNodeFilterProp={"title"}
                  maxTagCount={"responsive"}
                  treeLine={true}
                  treeData={renderTree(arrayToTreeSelect)}
                  style={{ height: "auto" }}
                  multiple
                  value={formRef.getFieldValue("userUnitList")}
                  onChange={(values) => {
                    formRef.setFieldValue("userUnitList", values);
                    const allUnits = flattenTree(arrayToTreeSelect);

                    setSelectedUnits((prev) => {
                      const selected = allUnits.filter((item) => values.includes(item.id));

                      return selected.map((unit) => {
                        const old = prev.find((p) => p.id === unit.id);
                        return {
                          ...unit,
                          isHeadCount: old?.isHeadCount ?? false
                        };
                      });
                    });

                    if (headUnitId && !values.includes(headUnitId)) {
                      setHeadUnitId(null);
                    }
                  }}
                />
              </Form.Item>
              <Form.Item style={{ marginLeft: "240px" }}>
                <Table
                  dataSource={selectedUnits}
                  rowKey="value"
                  pagination={false}
                  size="small"
                  columns={[
                    {
                      title: "Tên phòng ban",
                      dataIndex: "unitName",
                      key: "unitName",
                      render: (_, record) => {
                        if (record.isHeadCount) {
                          return <span style={{ fontWeight: "bold" }}>{record.unitName}</span>;
                        }
                        return <span>{record.unitName}</span>;
                      }
                    },
                    {
                      title: "Phòng ban chính",
                      key: "isHeadCount",
                      render: (_, record) => (
                        <Checkbox
                          checked={record.isHeadCount === true}
                          onChange={() => {
                            setHeadUnitId(record.id);
                            setSelectedUnits((prev) =>
                              prev.map((u) => ({
                                ...u,
                                isHeadCount: u.id === record.id
                              }))
                            );
                          }}
                        />
                      )
                    }
                  ]}
                />
              </Form.Item>

              <Form.Item
                label="Loại người dùng"
                name="userTypeList"
                rules={[
                  {
                    required: true,
                    message: "Vui lòng chọn loại người dùng"
                  }
                ]}
              >
                <Select
                  mode="multiple"
                  loading={isLoadingListUserType}
                  options={ListUserType?.listPayload?.map((userType) => ({
                    label: `${userType.typeName} - ${userType.typeCode}`,
                    value: userType.id
                  }))}
                  showSearch
                  optionFilterProp={"label"}
                />
              </Form.Item>

              {/* <Form.Item name={"positions"} label="Chức danh người dùng">
                <Select allowClear showSearch placeholder={"Chọn chức danh"}>
                  <Select.Option value="VCQL">Viên chức quản lý</Select.Option>
                  <Select.Option value="VCGV">Viên chức giáo viên</Select.Option>
                  <Select.Option value="VCNV">Viên chức nhân viên</Select.Option>
                  <Select.Option value="LDHD">Lao động hợp đồng</Select.Option>
                </Select>
              </Form.Item> */}

              <Form.Item style={{ textAlign: "end" }}>
                <Space direction="horizontal" wrap>
                  <Tooltip placement="leftTop" title={"Mật khẩu làm mới mặc định là Admin@1234"}>
                    <Popconfirm
                      title="Bạn có chắc chắn không ?"
                      okText="Có"
                      cancelText="Không"
                      onConfirm={async () => {
                        try {
                          if (!data?.payload?.email) return;
                          await forGotPassword({
                            email: data?.payload?.email,
                            newPassword: "Admin@1234"
                          });
                        } catch (e: any) {
                          await HandleError(e);
                        }
                      }}
                    >
                      <Button loading={isLoadingForgotPassword} type="default" hidden={!idUser}>
                        Làm mới mật khẩu
                      </Button>
                    </Popconfirm>
                  </Tooltip>
                  <Button
                    type="primary"
                    htmlType="submit"
                    loading={isLoadingInsertUser || isLoadingUpdateUser}
                    icon={<CheckCircleOutlined />}
                  >
                    Lưu
                  </Button>
                </Space>
              </Form.Item>
            </Col>
          </Row>
        </Form>
      </Spin>
    </div>
  );
}

export const NewAndUpdateUser = WithErrorBoundaryCustom(_NewAndUpdateUser);
