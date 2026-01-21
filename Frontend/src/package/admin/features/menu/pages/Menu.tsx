import {
  DeleteOutlined,
  EditOutlined,
  EyeOutlined,
  HolderOutlined,
  PlusCircleOutlined,
  SecurityScanOutlined
} from "@ant-design/icons";
import { DndContext, DragEndEvent, PointerSensor, useSensor, useSensors } from "@dnd-kit/core";
import { restrictToVerticalAxis } from "@dnd-kit/modifiers";
import { arrayMove, SortableContext, useSortable, verticalListSortingStrategy } from "@dnd-kit/sortable";
import { CSS } from "@dnd-kit/utilities";
import { Icon } from "@iconify/react";
import {
  Button,
  Card,
  Col,
  Divider,
  message,
  notification,
  Popconfirm,
  Row,
  RowProps,
  Space,
  Spin,
  Table,
  TableColumnsType,
  TableProps,
  Tooltip,
  Typography
} from "antd";
import React, { useContext, useEffect, useState } from "react";
import { useGetListAnalystQuery } from "~/API/services/Analyst.service";
import { useGetListAppQuery } from "~/API/services/App.service";
import { useDeleteMenuMutation, useSortMappingMenuMutation } from "~/API/services/Menu.service";
import { useGetListAllMappingMenuQuery, useGetListMappingMenuByUserQuery } from "~/API/services/Navigation.service";
import { MappingMenuDTO } from "~/models/MappingMenuDTO";
import { HandleError, ModalContent } from "~/package/admin/components";
import { RowContextProps } from "~/package/admin/components/DndTable/DndTable";
import WithErrorBoundaryCustom from "~/units/errorBounDary/WithErrorBoundaryCustom";
import { NewAndUpdateApp } from "../../app";
import { NewAndUpdateMenu } from "../components/NewAndUpdateMenu";
import { SecurityMenuConfig } from "../components/SecurityMenuConfig";

const _Menu = () => {
  const [id, setId] = useState<string | undefined>(undefined);
  const [idMenu, setidMenu] = useState<string | undefined>(undefined);
  const [typeMenu, setTypeMenu] = useState<number | undefined>(0);
  const [idApp, setIdApp] = useState<string | undefined>(undefined);
  const [isOpenAddMenu, setIsOpenAddMenu] = useState<boolean>(false);
  const [isOpenViewApp, setIsOpenViewApp] = useState<boolean>(false);
  const [isOpenSecurityMenuConfig, setIsOpenSecurityMenuConfig] = useState<boolean>(false);
  const [dataSource, setDataSource] = useState<MappingMenuDTO[]>([]);
  const [isReordered, setIsReordered] = useState(false);
  const rowContext = React.createContext<RowContextProps>({});

  const { refetch: refetchMappingListMenu } = useGetListMappingMenuByUserQuery({ pageSize: 0, pageNumber: 0 });
  const { refetch: refetchAllMappingListMenu } = useGetListAllMappingMenuQuery({ pageSize: 0, pageNumber: 0 });

  const {
    data: ListMappingMenu,
    isLoading: LoadingListMappingMenu,
    refetch
  } = useGetListAllMappingMenuQuery({
    pageNumber: 0,
    pageSize: 0
  });
  const { data: ListApp, isLoading: LoadingListApp } = useGetListAppQuery({ pageNumber: 0, pageSize: 0 });

  const { data: ListAnalyst, isLoading: LoadingListAnalyst } = useGetListAnalystQuery({ pageNumber: 0, pageSize: 0 });

  const [deleteMenu, { isLoading: LoadingDeleteMenu }] = useDeleteMenuMutation();
  const [sortMenu, { isLoading: LoadingSortMenu }] = useSortMappingMenuMutation();

  const DragHandle: React.FC = () => {
    const { setActivatorNodeRef, listeners } = useContext(rowContext);
    return (
      <Button
        type="text"
        size="small"
        icon={<HolderOutlined />}
        style={{ cursor: "move" }}
        ref={setActivatorNodeRef}
        {...listeners}
      />
    );
  };

  const sensors = useSensors(
    useSensor(PointerSensor, {
      activationConstraint: {
        distance: 1
      }
    })
  );

  const RowDrag = (props: RowProps) => {
    const { attributes, listeners, setNodeRef, transform, transition, isDragging } = useSortable({
      id: (props as any)["data-row-key"]
    });
    const style: React.CSSProperties = {
      ...props.style,
      transform: CSS.Translate.toString(transform),
      transition,
      cursor: "move",
      ...(isDragging ? { position: "relative", zIndex: 9999 } : {})
    };

    return <tr {...props} ref={setNodeRef} style={style} {...attributes} {...listeners} />;
  };

  const onDragEnd = async ({ active, over }: DragEndEvent) => {
    if (active.id === over?.id) return;

    const findNode = (nodes: MappingMenuDTO[], id: string): MappingMenuDTO | null => {
      for (const node of nodes) {
        if (node.id === id) return node;
        if (node.children) {
          const found = findNode(node.children, id);
          if (found) return found;
        }
      }
      return null;
    };

    const activeNode = findNode(dataSource, String(active.id));
    const overNode = findNode(dataSource, String(over?.id));

    if (activeNode?.idParent !== overNode?.idParent) {
      notification.warning({
        message: "Cảnh báo",
        type: "warning",
        placement: "top",
        description: "Không thể kéo menu sang cấp khác!"
      });
      return;
    }

    if (active.id !== over?.id) {
      setDataSource((prev) => {
        const updateNodeChildren: any = (nodes: MappingMenuDTO[], activeId: string, overId: string) => {
          return nodes?.map((node) => {
            if (node.children) {
              const activeIndex = node.children.findIndex((c) => c.id === activeId);
              const overIndex = node.children.findIndex((c) => c.id === overId);
              if (activeIndex >= 0 && overIndex >= 0) {
                const updatedChildren = arrayMove(node.children, activeIndex, overIndex);
                return { ...node, children: updatedChildren };
              }
              return { ...node, children: updateNodeChildren(node.children, activeId, overId) };
            }
            return node;
          });
        };

        // Update root level
        const activeRootIndex = prev.findIndex((i: MappingMenuDTO) => i.id === active.id);
        const overRootIndex = prev.findIndex((i: MappingMenuDTO) => i.id === over?.id);
        if (activeRootIndex >= 0 && overRootIndex >= 0) {
          return arrayMove(prev, activeRootIndex, overRootIndex);
        }

        const result = updateNodeChildren(prev, active.id, over?.id ?? "");

        return result;
      });
      setIsReordered(true);
    }
  };

  const columns: TableColumnsType<MappingMenuDTO> = [
    {
      key: "sort",
      dataIndex: "sort",
      align: "center",
      width: 80,
      render: () => <DragHandle />
    },
    {
      title: "Tên menu",
      dataIndex: "menuName",
      key: "menuName",
      align: "left"
    },
    {
      title: "Loại Menu",
      dataIndex: "typeMenu",
      key: "typeMenu",
      width: 150,
      render: (text) => (
        <Tooltip title={text === 1 ? "Menu hệ thống" : "Menu ứng dụng"}>
          {text === 1 ? "Menu hệ thống" : "Menu ứng dụng"}
        </Tooltip>
      )
    },
    {
      title: "Đường dẫn",
      dataIndex: "url",
      key: "url",
      width: 150,
      render: (text) => (
        <Tooltip title={text}>{text ? (text.length > 40 ? text.slice(0, 40) + "..." : text) : ""}</Tooltip>
      )
    },

    {
      title: "Ứng dụng",
      dataIndex: "appId",
      key: "appId",
      width: 150,
      render: (text) => (
        <div>
          {text && ListApp?.listPayload?.find((app) => app.id === text)?.appName}
          {text && (
            <Button
              type="link"
              size="small"
              onClick={() => {
                setIsOpenViewApp(true);
                setIdApp(text);
              }}
            >
              <EyeOutlined />
            </Button>
          )}
        </div>
      )
    },
    {
      title: "Báo cáo",
      dataIndex: "analystId",
      key: "analystId",
      render: (text) => (
        <div>{text && ListAnalyst?.listPayload?.find((analyst) => analyst.id === text)?.analystName}</div>
      )
    },
    {
      title: "Hiệu chỉnh",
      key: "action",
      fixed: "right",
      width: "15%",
      align: "center",
      render: (_, record) => (
        <Space size="middle">
          <Button
            disabled={record.idParent === null || record.typeMenu === 1}
            hidden={record.idParent === null || record.typeMenu === 1}
            type="default"
            icon={<SecurityScanOutlined />}
            style={{ width: 35, height: "auto", paddingLeft: 3, paddingTop: 3 }}
            onClick={() => {
              setIsOpenSecurityMenuConfig(true);
              setidMenu(record.idMenu);
            }}
          />

          <Button
            type="default"
            icon={<EditOutlined />}
            style={{ width: 35, height: "auto", paddingLeft: 3, paddingTop: 3 }}
            onClick={() => {
              setIsOpenAddMenu(true);
              setId(record.id);
              setidMenu(record.idMenu);
              setTypeMenu(record.typeMenu);
            }}
          />

          <Popconfirm
            title="Bạn có chắc muốn xóa menu này?"
            onConfirm={handleDeleteMenu(record.id)}
            okText="Xóa"
            cancelText="Hủy"
          >
            <Button
              hidden={record.typeMenu === 1}
              type="default"
              icon={<DeleteOutlined />}
              style={{ width: 35, height: "auto", paddingLeft: 3, paddingTop: 3 }}
            />
          </Popconfirm>
        </Space>
      )
    }
  ];

  const isLoading = LoadingListApp || LoadingListAnalyst || LoadingSortMenu || LoadingDeleteMenu;

  const propsTable: TableProps<MappingMenuDTO> = {
    scroll: {
      x: "max-content"
    },
    expandIconColumnIndex: 1,
    bordered: true,
    rowKey: (record) => record.id,
    columns: columns.map((item) => ({
      ellipsis: true,
      width: 150,
      align: "center",
      ...item
    })),
    components: {
      body: {
        row: RowDrag
      }
    },
    dataSource: dataSource,
    loading: isLoading,
    size: "middle",
    pagination: {
      total: ListMappingMenu?.totalElement ?? 0,
      showTotal: (total, range) => `${range[0]}-${range[1]} of ${total} menus`
    }
  };

  const handleSortMenu = async () => {
    const getFlatData = (nodes: MappingMenuDTO[], result: MappingMenuDTO[] = []): MappingMenuDTO[] => {
      for (const node of nodes) {
        result.push(node);
        if (node.children) {
          getFlatData(node.children, result);
        }
      }
      return result;
    };

    const flatData = getFlatData(dataSource);
    const order = flatData?.map((item, index) => ({
      id: item.id,
      sort: index + 1
    }));

    try {
      const result = await sortMenu({
        Menu: order
      }).unwrap();
      if (result.success) {
        setIsReordered(false);
      }
    } catch (e: any) {
      await HandleError(e);
    } finally {
      refetch();
      refetchMappingListMenu();
    }
  };

  const handleDeleteMenu = (id: string) => async () => {
    try {
      await deleteMenu({ listId: [id] }).unwrap();
    } catch (error: any) {
      await HandleError(error);
    } finally {
      refetch();
      refetchMappingListMenu();
    }
  };

  useEffect(() => {
    if (isReordered) {
      handleSortMenu();
    }
  }, [isReordered]);

  useEffect(() => {
    if (!LoadingListMappingMenu && ListMappingMenu) {
      setDataSource(ListMappingMenu?.listPayload ?? []);
    }
  }, [LoadingListMappingMenu, ListMappingMenu]);

  return (
    <Spin spinning={isLoading || LoadingSortMenu || LoadingListMappingMenu}>
      <ModalContent
        visible={isOpenAddMenu}
        setVisible={setIsOpenAddMenu}
        title={id ? "Chỉnh sửa Menu" : "Thêm mới Menu"}
        width={"1000px"}
      >
        <NewAndUpdateMenu
          setVisible={setIsOpenAddMenu}
          id={id}
          refetch={refetch}
          isLoading={refetchAllMappingListMenu}
          typeMenu={typeMenu}
          idMenu={idMenu}
        />
      </ModalContent>

      <ModalContent visible={isOpenViewApp} setVisible={setIsOpenViewApp} title="Thông tin ứng dụng" width={"1000px"}>
        <NewAndUpdateApp setVisible={setIsOpenViewApp} id={idApp} />
      </ModalContent>

      <ModalContent
        visible={isOpenSecurityMenuConfig}
        setVisible={setIsOpenSecurityMenuConfig}
        title="Cấu hình Phân quyền"
        width={"1000px"}
      >
        <SecurityMenuConfig setVisible={setIsOpenSecurityMenuConfig} menuId={idMenu} />
      </ModalContent>
      <Row gutter={[24, 0]}>
        <Col xs={24} sm={24} md={24} lg={24} xl={24} className="mb-24">
          <Typography.Title level={2}> Quản lý Menu </Typography.Title>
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
                setIsOpenAddMenu(true);
              }}
              icon={<PlusCircleOutlined />}
              type="primary"
            >
              Thêm mới
            </Button>

            <Button
              type="default"
              icon={<Icon icon="mdi:magnify" />}
              onClick={() => {
                message.info("Chức năng đang phát triển");
              }}
            >
              Tìm kiếm
            </Button>
          </Space>
          <Card bordered={false} className="criclebox">
            <DndContext sensors={sensors} modifiers={[restrictToVerticalAxis]} onDragEnd={onDragEnd}>
              <SortableContext
                items={dataSource.flatMap((node) => [node.id, ...(node.children ?? []).map((child) => child.id)])}
                strategy={verticalListSortingStrategy}
              >
                <Table {...propsTable} />
              </SortableContext>
            </DndContext>
          </Card>
        </Col>
      </Row>
    </Spin>
  );
};

export const Menu = WithErrorBoundaryCustom(_Menu);
