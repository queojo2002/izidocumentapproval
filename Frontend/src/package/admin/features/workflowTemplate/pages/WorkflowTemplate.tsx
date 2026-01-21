import { HandleError, ModalContent } from "@admin/components";
import DragAndDropTable from "@admin/components/DragAndDropTable/DragAndDropTable";
import { AuditOutlined, DeleteOutlined, EditOutlined, PlusCircleOutlined, SettingOutlined } from "@ant-design/icons";
import {
  useDeleteWorkflowTemplateMutation,
  useGetListWorkflowTemplateQuery
} from "@API/services/WorkflowTemplateApis.service";
import { WorkflowTemplateDTO } from "@models/workflowTemplateDTO";
import WithErrorBoundaryCustom from "@units/errorBounDary/WithErrorBoundaryCustom";
import { Button, Card, Col, Divider, Dropdown, Menu, Popconfirm, Row, Space, TableProps, Typography } from "antd";
import { ColumnsType, FilterValue } from "antd/lib/table/interface";
import React, { useState } from "react";
import { useAuditColumns } from "~/hooks/useAuditColumns";
import { NewAndUpdateWorkFlow } from "../components/NewAndUpdateWorkFlow";

function _WorkflowTemplate() {
  const [isOpenModal, setIsOpenModal] = useState<boolean>(false);
  const [id, setId] = useState<string | undefined>(undefined);
  const [selectedRowKeys, setSelectedRowKeys] = useState<React.Key[]>([]);
  const [filteredInfo, setFilteredInfo] = useState<Record<string, FilterValue | null>>({});
  const [isOpenSelectType, setIsOpenSelectType] = useState(false);
  const [workflowType, setWorkflowType] = useState<"TEMPLATE" | "FREE" | undefined>(undefined);

  const handleChange: TableProps<WorkflowTemplateDTO>["onChange"] = (pagination, filters) => {
    setFilteredInfo(filters);
  };

  const onSelectChange = (newSelectedRowKeys: React.Key[]) => {
    setSelectedRowKeys(newSelectedRowKeys);
  };

  const rowSelection = {
    selectedRowKeys,
    onChange: onSelectChange
  };

  const { data: ListWorkFlowTemplate, isLoading: isLoadingWorkFlowTemplate } = useGetListWorkflowTemplateQuery({
    pageSize: 0,
    pageNumber: 0
  });

  const [DeleteWorkflowTemplate, { isLoading: isLoadingDeleteWorkflowTemplate }] = useDeleteWorkflowTemplateMutation();

  const menuAction = (record: WorkflowTemplateDTO) => {
    return (
      <Menu>
        <Menu.Item
          key="1"
          icon={<EditOutlined />}
          onClick={() => {
            setId(record.id);
            setIsOpenModal(true);
            if (record.freedom == true) {
              setWorkflowType("FREE");
            } else setWorkflowType("TEMPLATE");
          }}
        >
          Chỉnh sửa
        </Menu.Item>
      </Menu>
    );
  };

  const auditColumns = useAuditColumns(ListWorkFlowTemplate?.listPayload || [], filteredInfo);

  const columns: ColumnsType<WorkflowTemplateDTO> = [
    {
      title: "Tên quy trình",
      dataIndex: "workflowName",
      key: "workflowName",
      render: (text) => (
        <Space>
          <AuditOutlined />
          <Typography.Text strong>{text}</Typography.Text>
        </Space>
      ),
      align: "left"
    },
    {
      title: "Mã quy trình",
      dataIndex: "workflowCode",
      key: "workflowCode",
      align: "left"
    },
    {
      title: "Loại quy trình",
      dataIndex: "freedom",
      key: "freedom",
      align: "left",
      render(freedom: any) {
        if (freedom == true) {
          return <text>Quy trình tự do</text>;
        } else return <text>Quy trình chuẩn</text>;
      }
    },
    ...auditColumns,
    {
      title: "Hiệu chỉnh",
      dataIndex: "Action",
      key: "Action",
      fixed: "right",
      align: "left",
      render: (_, record) => (
        <Dropdown overlay={menuAction(record)} trigger={["click"]} placement={"bottomCenter"}>
          <SettingOutlined style={{ fontSize: 20 }} />
        </Dropdown>
      ),
      width: "8%"
    }
  ];
  const propsTable: TableProps<WorkflowTemplateDTO> = {
    scroll: {
      x: "max-content"
    },
    bordered: true,
    rowKey: (record) => record.id,
    columns: columns.map((item) => ({
      ellipsis: true,
      width: 150,
      ...item
    })),
    onChange: handleChange,
    dataSource: ListWorkFlowTemplate?.listPayload,
    loading: isLoadingWorkFlowTemplate,
    rowSelection,
    pagination: {
      total: ListWorkFlowTemplate?.listPayload?.length ?? 0,
      pageSize: 10,
      showSizeChanger: false,
      showTotal: (total, range) => `${range[0]}-${range[1]} of ${total} items`
    },
    size: "middle"
  };

  return (
    <div className="WorkflowTemplate">
      <ModalContent
        visible={isOpenModal}
        setVisible={setIsOpenModal}
        title={id ? "Chỉnh sửa quy trình" : "Thêm mới quy trình"}
        afterClose={() => setId(undefined)}
        width={!id ? "45%" : "60%"}
      >
        <NewAndUpdateWorkFlow idWorkflowTemplate={id} setIsOpenModal={setIsOpenModal} workflowType={workflowType} />
      </ModalContent>
      <ModalContent visible={isOpenSelectType} setVisible={setIsOpenSelectType} title="Chọn loại quy trình" width="40%">
        <Row gutter={16}>
          <Col span={12}>
            <Card
              hoverable
              onClick={() => {
                setWorkflowType("TEMPLATE");
                setIsOpenSelectType(false);
                setIsOpenModal(true);
              }}
            >
              <Typography.Title level={5}>📋 Quy trình chuẩn</Typography.Title>
              <Typography.Text>
                Các bước cố định theo vai trò / phòng ban. Khi đi qua hết tất cả bước duyệt thì kết thúc quy trình
              </Typography.Text>
            </Card>
          </Col>

          <Col span={12}>
            <Card
              hoverable
              onClick={() => {
                setWorkflowType("FREE");
                setIsOpenSelectType(false);
                setIsOpenModal(true);
              }}
            >
              <Typography.Title level={5}>🔄 Quy trình tự do</Typography.Title>
              <Typography.Text>
                Người gửi tự chọn người xử lý từng bước. khi phiếu được gửi trở lại người tạo thì kết thúc quy trình
              </Typography.Text>
            </Card>
          </Col>
        </Row>
      </ModalContent>

      <Row gutter={[24, 0]}>
        <Col xs={24} sm={24} md={24} lg={24} xl={24} className="mb-24">
          <Typography.Title level={2}> Quản lý quy trình </Typography.Title>
          <Divider />
          <Space
            style={{
              marginBottom: 16
            }}
            wrap
          >
            <Button
              onClick={() => {
                setId(undefined);
                setWorkflowType(undefined);
                setIsOpenSelectType(true);
              }}
              icon={<PlusCircleOutlined />}
              type="primary"
            >
              Thêm mới
            </Button>
            <Popconfirm
              title="Bạn có chắc chắn không ?"
              okText="Có"
              cancelText="Không"
              disabled={!(selectedRowKeys.length > 0)}
              onConfirm={async () => {
                try {
                  const result = await DeleteWorkflowTemplate({
                    idWorkflowTemplate: selectedRowKeys as string[]
                  }).unwrap();
                  if (result.success) return setSelectedRowKeys([]);
                } catch (e: any) {
                  await HandleError(e);
                }
              }}
            >
              <Button
                danger
                type="primary"
                loading={isLoadingDeleteWorkflowTemplate}
                disabled={!(selectedRowKeys.length > 0)}
                icon={<DeleteOutlined />}
              >
                Xóa {selectedRowKeys.length} mục
              </Button>
            </Popconfirm>
          </Space>
          <Card bordered={false} className="criclebox">
            <DragAndDropTable {...propsTable} />
          </Card>
        </Col>
      </Row>
    </div>
  );
}

export const WorkflowTemplate = WithErrorBoundaryCustom(_WorkflowTemplate);
