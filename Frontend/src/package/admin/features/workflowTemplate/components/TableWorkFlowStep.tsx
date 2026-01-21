import {
  useDeleteWorkflowStepMutation,
  useGetListWorkflowStepByIdTemplateQuery,
  useUpdateOrderWorkflowStepMutation
} from "@API/services/WorkflowStepApis.service";
import { HandleError } from "@admin/components";
import { DrawerContent } from "@admin/components/DrawerContent/DrawerContent";
import { CheckOutlined, DeleteOutlined, EditOutlined, PlusOutlined } from "@ant-design/icons";
import { DragEndEvent } from "@dnd-kit/core";
import { arrayMove } from "@dnd-kit/sortable";
import { WorkflowStepDTO } from "@models/workflowStepDTO";
import WithErrorBoundaryCustom from "@units/errorBounDary/WithErrorBoundaryCustom";
import { Button, Card, Popconfirm, Space, Spin, Tag } from "antd";
import { ColumnsType } from "antd/lib/table/interface";
import { useEffect, useState } from "react";
import DndTable from "~/package/admin/components/DndTable/DndTable";
import { WORKFLOW_STEP_STATUS } from "~/units/constants";
import { NewAndUpdateWorkFlowStep } from "./NewAndUpdateWorkFlowStep";

interface IProps {
  idWorkflowTemplate?: string;
}

function _TableWorkFlowStep(props: IProps) {
  const { idWorkflowTemplate } = props;

  const [isOpenModal, setIsOpenModal] = useState<boolean>(false);
  const [id, setId] = useState<string | undefined>(undefined);
  const [listWorkflowStep, setListWorkflowStep] = useState<WorkflowStepDTO[]>([]);

  const {
    data: ListWorkflowStep,
    isLoading: LoadingListWorkflowStep,
    refetch: refetchListWorkflowStep
  } = useGetListWorkflowStepByIdTemplateQuery(
    { idTemplate: idWorkflowTemplate!, pageSize: 0, pageNumber: 0 },
    { skip: !idWorkflowTemplate }
  );
  const [deleteWorkflowStep, { isLoading: LoadingDeleteWorkflowStep }] = useDeleteWorkflowStepMutation();
  const [updateOrderWorkflowStep, { isLoading: LoadingUpdateOrderWorkflowStep }] = useUpdateOrderWorkflowStepMutation();

  const handleDeleteWorkflowStep = async (id: string) => {
    try {
      await deleteWorkflowStep({
        idWorkflowStep: [id]
      }).unwrap();
    } catch (e: any) {
      await HandleError(e);
    } finally {
      refetchListWorkflowStep();
    }
  };

  const onDragEnd = ({ active, over }: DragEndEvent) => {
    if (active.id !== over?.id) {
      setListWorkflowStep((prevState) => {
        const activeIndex = prevState.findIndex((record) => record.id === active?.id);
        const overIndex = prevState.findIndex((record) => record.id === over?.id);
        return arrayMove(prevState, activeIndex, overIndex);
      });
      setListWorkflowStep((prevState) => prevState.map((item, index) => ({ ...item, stepOrder: index + 1 })));
    }
  };

  const onHandleSaveOrder = async () => {
    try {
      await updateOrderWorkflowStep({ workflowSteps: listWorkflowStep });
    } catch (error: any) {
      await HandleError(error);
    } finally {
      refetchListWorkflowStep();
    }
  };

  const columns: ColumnsType<WorkflowStepDTO> = [
    {
      title: "Thứ tự bước",
      dataIndex: "stepOrder",
      key: "stepOrder",
      width: "5%",
      align: "center"
    },
    {
      title: "Tên bước",
      dataIndex: "stepName",
      key: "stepName",
      width: "40%",
      align: "center"
    },
    {
      title: "Số ngày hạn",
      dataIndex: "dueDays",
      key: "dueDays",
      width: "10%",
      align: "center"
    },
    {
      title: "Loại bước",
      dataIndex: "status",
      key: "status",
      width: "25%",
      align: "center",
      render: (text) => {
        switch (text) {
          case WORKFLOW_STEP_STATUS.ALL_USER:
            return <Tag color={"purple-inverse"}>Người dùng tự chọn</Tag>;
          case WORKFLOW_STEP_STATUS.UNIT:
            return <Tag color={"green-inverse"}>Đơn vị/Phòng ban</Tag>;
          case WORKFLOW_STEP_STATUS.ROLE:
            return <Tag color={"red-inverse"}>Quyền xử lý</Tag>;
          case WORKFLOW_STEP_STATUS.USER:
            return <Tag color={"blue-inverse"}>Chỉ định người xử lý</Tag>;
          case WORKFLOW_STEP_STATUS.UNIT_AND_ROLE:
            return <Tag color={"pink-inverse"}>Đơn vị phòng ban và Quyền người dùng</Tag>;
          default:
            return <Tag color={"purple-inverse"}>Người dùng tự chọn</Tag>;
        }
      }
    },
    {
      title: "Hiệu chỉnh",
      dataIndex: "ActionOne",
      width: "30%",
      align: "center",
      render: (_, record) => (
        <Space size={8}>
          <Button
            icon={<EditOutlined />}
            type="link"
            style={{ width: "100%" }}
            onClick={() => {
              setId(record.id);
              setIsOpenModal(true);
            }}
          >
            Chỉnh sửa
          </Button>
          <Popconfirm
            title={`Xóa bước "${record.stepName}"?`}
            onConfirm={() => handleDeleteWorkflowStep(record.id)}
            okText="Xóa"
            cancelText="Hủy"
          >
            <Button
              type="link"
              danger
              loading={LoadingDeleteWorkflowStep}
              style={{ width: "100%" }}
              icon={<DeleteOutlined />}
            >
              Xóa
            </Button>
          </Popconfirm>
        </Space>
      )
    }
  ];

  useEffect(() => {
    if (ListWorkflowStep) {
      setListWorkflowStep(ListWorkflowStep.listPayload || []);
    }
  }, [ListWorkflowStep]);

  return (
    <Spin spinning={LoadingListWorkflowStep || LoadingDeleteWorkflowStep || LoadingUpdateOrderWorkflowStep}>
      <DrawerContent
        open={isOpenModal}
        onClose={() => setIsOpenModal(false)}
        title={id ? "Chỉnh sửa quy trình các bước" : "Thêm mới quy trình các bước"}
        afterOpenChange={(visible) => {
          if (!visible) {
            setId(undefined);
          }
        }}
        width={"600px"}
      >
        <NewAndUpdateWorkFlowStep
          setVisible={setIsOpenModal}
          idWorkFlowStep={id}
          idWorkFlowTemplate={idWorkflowTemplate}
        />
      </DrawerContent>
      <Card bordered={false} className="criclebox" title={"Thêm mới quy trình các bước"}>
        <DndTable
          rowkey="id"
          dataSource={listWorkflowStep}
          columns={columns as any}
          scroll={{ x: "max-content" }}
          onDragEnd={onDragEnd}
        />

        <Space style={{ marginTop: 16, float: "right" }}>
          <Button
            type="primary"
            icon={<PlusOutlined />}
            onClick={() => {
              setIsOpenModal(true);
            }}
          >
            Thêm mới bước
          </Button>
          <Button type="primary" icon={<CheckOutlined />} onClick={onHandleSaveOrder}>
            Lưu thứ tự bước
          </Button>
        </Space>
      </Card>
    </Spin>
  );
}

export const TableWorkFlowStep = WithErrorBoundaryCustom(_TableWorkFlowStep);
