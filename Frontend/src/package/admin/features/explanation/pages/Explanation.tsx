import { EyeOutlined, PlusCircleOutlined } from "@ant-design/icons";
import {
  Button,
  Card,
  Checkbox,
  Col,
  Divider,
  Modal,
  Row,
  Select,
  Space,
  Spin,
  Table,
  TableColumnsType,
  Typography
} from "antd";
import { TableProps } from "antd/lib";
import { FilterValue } from "antd/lib/table/interface";
import { useState } from "react";
import { useTranslation } from "react-i18next";
import {
  useCloneExplanationTemplateMutation,
  useGetListExplanationTemplateQuery,
  useSetDefaultExplanationTemplateMutation
} from "~/API/services/Explanation.service";
import { useAuditColumns } from "~/hooks/useAuditColumns";
import type { ExplanationTemplate } from "~/models/explanation";
import { HandleError } from "~/package/admin/components";
import { DrawerContent } from "~/package/admin/components/DrawerContent/DrawerContent";
import WithErrorBoundaryCustom from "~/units/errorBounDary/WithErrorBoundaryCustom";
import { NewAndUpdateExplanationTemplate } from "../components/NewAndUpdateExplanationTemplate";

interface DocumentProps {
  type?: number;
}

const _Explanation = ({ type }: DocumentProps) => {
  const { t } = useTranslation();
  const [idTemplate, setIdTemplate] = useState<string>("");
  const [isModalOpen, setIsModalOpen] = useState(false);
  const [selectedTemplate, setSelectedTemplate] = useState<string | undefined>(undefined);

  const [filteredInfo, setFilteredInfo] = useState<Record<string, FilterValue | null>>({});
  const handleChange: TableProps<ExplanationTemplate>["onChange"] = (pagination, filters) => {
    setFilteredInfo(filters);
  };

  const [isOpenAddExplanationTemplate, setIsOpenAddExplanationTemplate] = useState<boolean>(false);
  const [cloneExplanationTemplate, { isLoading: LoadingCloneExplanationTemplate }] =
    useCloneExplanationTemplateMutation();

  const [setDefaultExplanationTemplate, { isLoading: LoadingSetDefaultExplanationTemplate }] =
    useSetDefaultExplanationTemplateMutation();

  // const [deleteExplanationTemplate, { isLoading: LoadingDeleteExplanationTemplate }] =
  //   useDeleteExplanationTemplateDetailByIdMutation();

  const handleChangeIsDefault = async (e: any, record: any) => {
    try {
      await setDefaultExplanationTemplate({ id: record.id }).unwrap();
    } catch (error: any) {
      await HandleError(error);
    } finally {
      refetchListExplanationTemplate();
    }
  };

  const [pagination, setPagination] = useState({
    current: 1,
    pageSize: 10
  });

  const {
    data: ListExplanationTemplate,
    isLoading: LoadingListExplanationTemplate,
    refetch: refetchListExplanationTemplate
  } = useGetListExplanationTemplateQuery({
    pageNumber: 0,
    pageSize: 0
  });
  const templateOptions =
    ListExplanationTemplate?.listPayload?.map((x) => ({
      label: x.name,
      value: x.id
    })) || [];
  const auditColumns = useAuditColumns(ListExplanationTemplate?.listPayload || [], filteredInfo);

  const columns: TableColumnsType<ExplanationTemplate> = [
    {
      title: "STT",
      key: "no",
      dataIndex: "no",
      width: 80,
      fixed: "left",
      className: "text-center",
      sorter: (a: any, b: any) => Number(a.no) - Number(b.no)
    },
    {
      title: "Tên mẫu thuyết minh",
      key: "name",
      dataIndex: "name",
      fixed: "left",
      width: 250,
      render: (text, record) => {
        return (
          <Button
            type="link"
            size="small"
            onClick={() => {
              setIdTemplate(record.id);
              setIsOpenAddExplanationTemplate(true);
            }}
          >
            <EyeOutlined />
            {text}
          </Button>
        );
      },
      sorter: (a, b) => a.name.localeCompare(b.name)
    },
    {
      title: "Mặc định",
      key: "isDefault",
      dataIndex: "isDefault",
      width: 80,
      align: "center",
      render: (value: boolean, record) => (
        <Checkbox checked={value} onChange={(e) => handleChangeIsDefault(e, record)} />
      )
    },
    ...auditColumns
    // {
    //   title: "Hành động",
    //   key: "action",
    //   dataIndex: "action",
    //   width: 150,
    //   align: "center",
    //   render: (text, record) => {
    //     return (
    //       <Popconfirm
    //         title={`Bạn có chắc chắn muốn xóa ${record.name} không?`}
    //         onConfirm={() => handleDeleteExplanationTemplate(record.id!)}
    //       >
    //         <Button danger type="default" size="small">
    //           <DeleteOutlined /> Xóa
    //         </Button>
    //       </Popconfirm>
    //     );
    //   }
    // }
  ];

  const propsTable: TableProps<ExplanationTemplate> = {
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
    loading: LoadingListExplanationTemplate,
    onChange: handleChange,
    dataSource: ListExplanationTemplate?.listPayload?.map((item, index) => ({
      ...item,
      no: index + 1
    })),
    size: "middle",
    pagination: {
      current: pagination.current,
      pageSize: pagination.pageSize,
      total: ListExplanationTemplate?.listPayload?.length || 0,
      showSizeChanger: true,
      onChange: (current, pageSize) => {
        setPagination({
          current,
          pageSize
        });
      },
      onShowSizeChange: (current, pageSize) => {
        setPagination({
          current,
          pageSize
        });
      },
      showTotal: (total, range) => `${range[0]}-${range[1]} of ${total} ${"Thuyết minh"}`
    }
  };
  // const handleDeleteExplanationTemplate = async (id: string) => {
  //   try {
  //     await deleteExplanationTemplate({ id }).unwrap();
  //   } catch (error: any) {
  //     await HandleError(error);
  //   } finally {
  //     refetchListExplanationTemplate();
  //   }
  // };
  const handleCloneExplanationTemplate = async (value: string) => {
    try {
      await cloneExplanationTemplate({ id: value }).unwrap();
    } catch (error: any) {
      await HandleError(error);
    } finally {
      refetchListExplanationTemplate();
      setIsModalOpen(false);
    }
  };

  // const handleDeleteExplanationTemplate = async (id: string) => {
  //   try {
  //     await deleteExplanationTemplate({ id }).unwrap();
  //   } catch (error: any) {
  //     await HandleError(error);
  //   } finally {
  //     refetchListExplanationTemplate();
  //   }
  // };
  return (
    <Spin
      spinning={
        LoadingListExplanationTemplate || LoadingCloneExplanationTemplate || LoadingSetDefaultExplanationTemplate
      }
    >
      <DrawerContent
        visible={isOpenAddExplanationTemplate}
        onClose={() => setIsOpenAddExplanationTemplate(false)}
        title="Bảng thuyết minh"
        width={"100%"}
      >
        <NewAndUpdateExplanationTemplate setVisible={setIsOpenAddExplanationTemplate} id={idTemplate} />
      </DrawerContent>

      <Modal
        title="Chọn mẫu"
        open={isModalOpen}
        onOk={() => {
          if (!selectedTemplate) return;
          handleCloneExplanationTemplate(selectedTemplate);
        }}
        onCancel={() => setIsModalOpen(false)}
        okText="Xác nhận"
        cancelText="Hủy"
      >
        <Select
          value={selectedTemplate}
          style={{ width: "100%" }}
          placeholder={t("Accountting-Balance-Sheet.select-template")}
          onChange={(value) => setSelectedTemplate(value)}
          options={templateOptions}
          loading={LoadingListExplanationTemplate || LoadingListExplanationTemplate}
        />
      </Modal>
      <Row gutter={[24, 0]}>
        <Col xs={24} sm={24} md={24} lg={24} xl={24} className="mb-24">
          <Typography.Title level={2}>Thông tin thuyết minh</Typography.Title>
          <Divider />
          <Space
            style={{
              marginBottom: 16
            }}
            wrap
          >
            <Button
              onClick={() => {
                setIsModalOpen(true);
                setSelectedTemplate(undefined);
              }}
              icon={<PlusCircleOutlined />}
              type="primary"
            >
              Thêm mới
            </Button>
            {/* <Button type="default" icon={<Icon icon="mdi:magnify" />}>
              Tìm kiếm
            </Button> */}
          </Space>
          <Card bordered={false} className="criclebox">
            <Table {...propsTable} />
          </Card>
        </Col>
      </Row>

      {/* Tab 2: General Journal Detail */}
      {/* <Tabs.TabPane tab="Mẫu bảng cân đối kế toán" key="2">
          <Row gutter={[24, 0]}>
            <Col xs={24} sm={24} md={24} lg={24} xl={24} className="mb-24">
              <Divider />
              <Space
                style={{
                  marginBottom: 16
                }}
                wrap
              >
                <Button
                  onClick={() => {
                    setIsModalOpen(true);
                    setIsOpenAddExplanationTemplateTemplate(true);
                  }}
                  icon={<PlusCircleOutlined />}
                  type="primary"
                >
                  Thêm mới mẫu
                </Button>

                <Button type="default" icon={<Icon icon="mdi:magnify" />}>
                  Tìm kiếm
                </Button>
              </Space>

              <Card bordered={false} className="criclebox">
                <Table {...propsTableTemplate} />
              </Card>
            </Col>
          </Row>
        </Tabs.TabPane> */}
    </Spin>
  );
};
export const Explanation = WithErrorBoundaryCustom(_Explanation);
