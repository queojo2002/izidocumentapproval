import { ModalContent } from "@admin/components";
import { CopyOutlined } from "@ant-design/icons";
import WithErrorBoundaryCustom from "@units/errorBounDary/WithErrorBoundaryCustom";
import { Card, Col, Divider, message, Row, Space, TableProps, Typography } from "antd";
import { ColumnsType } from "antd/lib/table/interface";
import dayjs from "dayjs";
import { useState } from "react";

import DragAndDropTable from "@admin/components/DragAndDropTable/DragAndDropTable";
import { useGetAllListTrialRegistrationsQuery } from "~/API/services/TrialRegistrations.service";
import { TrialRegistrationsDTO } from "~/models/trialRegistrationsDTO";
import { DetailTrialRegistrations } from "../components/DetailTrialRegistrations";

function _TrialRegistrations() {
  const { data: ListTrialRegistrations, isLoading: LoadingListTrialRegistrations } =
    useGetAllListTrialRegistrationsQuery({
      pageSize: 0,
      pageNumber: 0
    });

  const [isOpenModal, setIsOpenModal] = useState<boolean>(false);
  const [id, setId] = useState<string | undefined>(undefined);
  //const [selectedRowKeys, setSelectedRowKeys] = useState<React.Key[]>([]);

  // const onSelectChange = (newSelectedRowKeys: React.Key[]) => {
  //   setSelectedRowKeys(newSelectedRowKeys);
  // };
  // const rowSelection = {
  //   selectedRowKeys,
  //   onChange: onSelectChange
  // };
  //   const menuAction = (record: TrialRegistrationsDTO) => {
  //     return (
  //       <Menu>
  //         <Menu.Item
  //           key="1"
  //           icon={<EditOutlined />}
  //           onClick={() => {
  //             setId(record.id);
  //             setIsOpenModal(true);
  //           }}
  //         >
  //           Chỉnh sửa
  //         </Menu.Item>
  //       </Menu>
  //     );
  //   };
  const columns: ColumnsType<TrialRegistrationsDTO> = [
    {
      title: "Họ tên",
      dataIndex: "lastName",
      key: "lastName",
      render: (_, record) => (
        <Typography.Link
          style={{ whiteSpace: "nowrap" }}
          onClick={() => {
            setId(record.id);
            setIsOpenModal(true);
          }}
        >
          {record.firstName + " " + record.lastName}
        </Typography.Link>
      )
    },
    {
      title: "Loại hình kinh doanh",
      dataIndex: "businessType",
      key: "businessType",
      render: (text) => (
        <Typography.Text style={{ whiteSpace: "nowrap" }}>
          {text === 0 ? "Doanh nghiệp" : "Hộ kinh doanh"}
        </Typography.Text>
      )
    },
    {
      title: "CCCD",
      dataIndex: "cccd",
      key: "cccd",
      render: (text) => <Typography.Text style={{ whiteSpace: "nowrap" }}>{text || "-"}</Typography.Text>
    },
    {
      title: "Email",
      dataIndex: "email",
      key: "email",
      width: 200,
      render: (text, record) => (
        <Space size={10}>
          <Typography.Link
            target="_blank"
            style={{
              whiteSpace: "nowrap",
              overflow: "hidden",
              textOverflow: "ellipsis",
              display: "inline-block",
              maxWidth: 160
            }}
            onClick={() => {
              navigator.clipboard.writeText(record.email);
              message.success("Đã copy email");
            }}
          >
            {text}
          </Typography.Link>
          <CopyOutlined
            onClick={() => {
              navigator.clipboard.writeText(record.email);
              message.success("Đã copy email");
            }}
          />
        </Space>
      )
    },
    {
      title: "Tên sản phẩm",
      dataIndex: "product",
      key: "product",
      width: 150,
      render: (text) => <Typography.Text style={{ whiteSpace: "nowrap" }}>{text}</Typography.Text>
    },
    {
      title: "Ngày tạo",
      dataIndex: "createdAt",
      key: "createdAt",
      render: (text) => dayjs(text).format("DD-MM-YYYY")
    }
    // {
    //   title: "Hiệu chỉnh",
    //   dataIndex: "Action",
    //   key: "Action",
    //   fixed: "right",
    //   width: "8%",
    //   render: (_, record) => (
    //     <Dropdown overlay={menuAction(record)} trigger={["click"]} placement="bottomCenter">
    //       <SettingOutlined style={{ fontSize: 20 }} />
    //     </Dropdown>
    //   )
    // }
  ];

  const propsTable: TableProps<TrialRegistrationsDTO> = {
    scroll: {
      x: 800
    },
    bordered: true,
    rowKey: (record) => record.id,
    columns: columns.map((item) => ({
      ellipsis: true,
      width: 150,
      ...item
    })),
    //rowSelection: rowSelection,
    dataSource: ListTrialRegistrations?.listPayload,
    //onChange: handleChange,
    loading: LoadingListTrialRegistrations,
    pagination: {
      total: ListTrialRegistrations?.totalElement,
      pageSize: 10,
      showSizeChanger: false,
      showTotal: (total, range) => `${range[0]}-${range[1]} of ${total} items`
    },
    size: "middle"
  };

  return (
    <div className={"unit"}>
      <ModalContent visible={isOpenModal} setVisible={setIsOpenModal} title={"Chi tiết người dùng thử"} width={"800px"}>
        <DetailTrialRegistrations setVisible={setIsOpenModal} id={id} />
      </ModalContent>
      <Row gutter={[24, 0]}>
        <Col xs={24} sm={24} md={24} lg={24} xl={24} className="mb-24">
          <Typography.Title level={2}> Danh sách dùng thử </Typography.Title>
          <Divider />
          <Space
            style={{
              marginBottom: 16
            }}
            wrap
          >
            {/* <Button
              onClick={() => {
                setId(undefined);
                setIsOpenModal(true);
              }}
              icon={<PlusCircleOutlined />}
              type="primary"
            >
              Thêm mới
            </Button> */}
            {/* <Popconfirm
              title="Bạn có chắc chắn không ?"
              okText="Có"
              cancelText="Không"
              disabled={!(selectedRowKeys.length > 0)}
              onConfirm={async () => {
                try {
                  const result = await deleteListUserType({ idUserType: selectedRowKeys as string[] }).unwrap();
                  if (result.success) return setSelectedRowKeys([]);
                } catch (e: any) {
                  await HandleError(e);
                }
              }}
            >
              <Button
                danger
                type="primary"
                loading={isLoadingDeleteListUserType}
                disabled={!(selectedRowKeys.length > 0)}
                icon={<DeleteOutlined />}
              >
                Xóa {selectedRowKeys.length} mục
              </Button>
            </Popconfirm> */}
          </Space>
          <Card bordered={false} className="criclebox">
            <DragAndDropTable {...propsTable} />
          </Card>
        </Col>
      </Row>
    </div>
  );
}
export const TrialRegistrations = WithErrorBoundaryCustom(_TrialRegistrations);
