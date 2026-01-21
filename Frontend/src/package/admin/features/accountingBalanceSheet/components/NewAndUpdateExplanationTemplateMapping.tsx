import {
  CloseOutlined,
  EditOutlined,
  HolderOutlined,
  MoreOutlined,
  PlusOutlined,
  SaveOutlined
} from "@ant-design/icons";
import { closestCenter, DndContext, DragEndEvent } from "@dnd-kit/core";
import { arrayMove, SortableContext, useSortable, verticalListSortingStrategy } from "@dnd-kit/sortable";
import { CSS } from "@dnd-kit/utilities";
import { Icon } from "@iconify/react";
import WithErrorBoundaryCustom from "@units/errorBounDary/WithErrorBoundaryCustom";
import {
  Button,
  Checkbox,
  Col,
  Dropdown,
  Form,
  Input,
  Menu,
  Modal,
  Popconfirm,
  Row,
  Select,
  Space,
  Spin,
  Table,
  Tabs,
  Tooltip
} from "antd";
import TextArea from "antd/es/input/TextArea";
import { useCallback, useEffect, useState } from "react";
import {
  useDeleteExplanationTemplateMappingByIdMutation,
  useGetListTabAndDataQuery,
  useGetTabByIndexCodeQuery,
  useUpSertExplanationTemplateMappingMutation
} from "~/API/services/ExplanationTemplateMapping.service";
import { ExplanationTemplateMapping } from "~/models/explanation";
import { HandleError } from "~/package/admin/components";
import DndTable from "~/package/admin/components/DndTable/DndTable";
import {
  addChild,
  buildLevels,
  flattenTree,
  getAncestorChain,
  rebuildIndex
} from "~/package/admin/components/utils/arrayToTree";
import { uuidv4 } from "~/units/helpers";

function parseSubTable(subTable: string | object | null): {
  schema: any[];
  data: any[];
} {
  if (!subTable) return { schema: [], data: [] };

  try {
    const parsed = typeof subTable === "string" ? JSON.parse(subTable) : subTable;
    return {
      schema: parsed.schema || [],
      data: parsed.data || []
    };
  } catch (e) {
    console.error("parseSubTable error:", e);
    return { schema: [], data: [] };
  }
}

function EditableSubTable({
  module,
  tableId,
  schema,
  value = [],
  onChange
}: {
  module: string | null;
  tableId: string | null;
  schema: any;
  value?: any[];
  onChange?: (v: any[]) => void;
}) {
  const [data, setData] = useState<Array<any>>(Array.isArray(value) ? value : []);

  const triggerChange = (newData: any[]) => {
    setData(newData);
    onChange?.(newData);
  };

  const addRow = () => {
    const newRow: any = { key: Date.now().toString() };
    schema?.columns?.forEach((c: any) => {
      if (!c.children) {
        newRow[c.key] = "";
      } else {
        c.children.forEach((child: any) => {
          newRow[child.key] = "";
        });
      }
    });
    triggerChange([...data, newRow]);
  };

  const deleteRow = (rowKey: string) => {
    const newData = data.filter((row) => row.key !== rowKey);
    triggerChange(newData);
  };

  return (
    <div style={{ padding: 8, border: "1px solid #eee", borderRadius: 6 }}>
      <Button size="small" onClick={addRow} style={{ marginBottom: 8 }}>
        + Thêm dòng
      </Button>
      <Table
        size="small"
        bordered
        pagination={false}
        dataSource={data}
        rowKey="key"
        columns={[
          ...(schema?.columns?.map((col: any) => {
            if (col.children) {
              return {
                title: col.title,
                align: "center" as const,
                children: col.children.map((child: any) => ({
                  title: child.title,
                  align: "center" as const,
                  dataIndex: child.key,
                  key: child.key,
                  render: (_: any, record: any, index: number) => (
                    <Input
                      size="small"
                      value={record[child.key]}
                      onChange={(e) => {
                        const newData = [...data];
                        newData[index][child.key] = e.target.value;
                        triggerChange(newData);
                      }}
                    />
                  )
                }))
              };
            }
            return {
              title: col.title,
              align: "center" as const,
              dataIndex: col.key,
              key: col.key,
              render: (_: any, record: any, index: number) => (
                <Input
                  size="small"
                  value={record[col.key]}
                  onChange={(e) => {
                    const newData = [...data];
                    newData[index][col.key] = e.target.value;
                    triggerChange(newData);
                  }}
                />
              )
            };
          }) || []),
          {
            title: "Thao tác",
            key: "action",
            align: "center" as const,
            render: (_: any, record: any) => (
              <Button danger size="small" onClick={() => deleteRow(record.key)}>
                Xóa
              </Button>
            )
          }
        ]}
      />
    </div>
  );
}

export enum TabType {
  M01 = "M01",
  M02 = "M02",
  M03 = "M03",
  M04 = "M04",
  M05 = "M05",
  M06 = "M06",
  M07 = "M07",
  M08 = "M08",
  M09 = "M09"
}

interface IProps {
  id: string;
  indexCode: string;
  setVisible: (v: boolean) => void;
}

function _NewAndUpdateExplanationTemplateMapping(props: IProps) {
  const { setVisible, id, indexCode } = props;
  const [form] = Form.useForm();
  const [isDefault] = useState(false);
  const [dataExplanationTemplateMapping, setDataExplanationTemplateMapping] = useState<ExplanationTemplateMapping[]>(
    []
  );
  const [tabItems, setTabItems] = useState<any[]>([]);
  const [name] = useState<string>();
  const [idParent, setIdParent] = useState<string>("");
  const [editingTabId, setEditingTabId] = useState<string | null>(null);

  const {
    data: ListTabAndData,
    isLoading: LoadingListTabAndData,
    refetch: refetchListTabAndData
  } = useGetListTabAndDataQuery({ idReport: id, indexCode: indexCode }, { skip: !indexCode || !id });

  const {
    data: TabByIndexCode,
    isLoading: LoadingTabByIndexCode,
    refetch: refetchTabByIndexCode
  } = useGetTabByIndexCodeQuery({ idReport: id, indexCode: indexCode }, { skip: !indexCode || !id });

  const [upSertExplanationTemplateMapping, { isLoading: LoadingUpSertExplanationTemplateMapping }] =
    useUpSertExplanationTemplateMappingMutation();

  const [deleteExplanationTemplateMappingById, { isLoading: LoadingDeleteExplanationTemplateMappingById }] =
    useDeleteExplanationTemplateMappingByIdMutation();

  const onFinish = async () => {
    try {
      const ExplanationTemplateDetails = [
        ...flattenTree(dataExplanationTemplateMapping),
        ...tabItems.map((tab) => ({
          id: tab.key,
          index: tab.index,
          name: tab.name
        }))
      ];

      const updatePayload = {
        id: id,
        name: name,
        ExplanationTemplateDetails
      };
      await upSertExplanationTemplateMapping(updatePayload);
      setVisible(false);
    } catch (error: any) {
      await HandleError(error);
    } finally {
      refetchListTabAndData();
      refetchTabByIndexCode();
    }
  };

  const handleInputChange = useCallback(
    (value: any, key: keyof ExplanationTemplateMapping, uid?: string | null) => {
      if (!uid) return;

      setDataExplanationTemplateMapping((prev) => updateNodeByUid(prev, uid, key, value));
    },
    [setDataExplanationTemplateMapping]
  );

  const renderCell = useCallback(
    (ExplanationTemplateMapping: ExplanationTemplateMapping, columnKey: keyof ExplanationTemplateMapping) => {
      const cellValue = ExplanationTemplateMapping[columnKey];
      // const schema = getTableSchema(ExplanationTemplateMapping.subTable);
      const { schema, data } = parseSubTable(ExplanationTemplateMapping.subTable);
      switch (columnKey) {
        case "indexCode":
          return (
            <Input
              readOnly={isDefault}
              value={cellValue as string}
              onChange={(e) => handleInputChange(e.target.value, columnKey, ExplanationTemplateMapping.uid)}
              style={{ fontWeight: ExplanationTemplateMapping.isBold ? "bold" : "normal" }}
            />
          );
        case "name":
          if (ExplanationTemplateMapping.rowType === "table") {
            return (
              <EditableSubTable
                schema={schema}
                module={ExplanationTemplateMapping.type}
                tableId={ExplanationTemplateMapping.id}
                value={data}
                onChange={(newData) =>
                  handleInputChange(
                    JSON.stringify({ schema, data: newData }),
                    "subTable",
                    ExplanationTemplateMapping.uid
                  )
                }
              />
            );
          }

          return (
            <TextArea
              readOnly={isDefault}
              value={cellValue as string}
              onChange={(e) => handleInputChange(e.target.value, columnKey, ExplanationTemplateMapping.uid)}
              style={{ fontWeight: ExplanationTemplateMapping.isBold ? "bold" : "normal" }}
              autoSize={{ minRows: 1, maxRows: 10 }}
            />
          );
        case "isBold":
          return (
            <div
              style={{
                display: "flex",
                justifyContent: "center",
                alignItems: "center",
                height: "100%"
              }}
            >
              <Checkbox
                disabled={isDefault}
                checked={cellValue as boolean}
                onChange={(e) => handleInputChange(e.target.checked, columnKey, ExplanationTemplateMapping.uid)}
              />
            </div>
          );
        case "description":
          return (
            <Input
              readOnly={isDefault}
              value={cellValue as string}
              onChange={(e) => handleInputChange(e.target.value, columnKey, ExplanationTemplateMapping.uid)}
            />
          );

        default:
          return cellValue;
      }
    },
    [isDefault]
  );
  const updateNodeByUid = (
    nodes: ExplanationTemplateMapping[],
    uid: string,
    key: keyof ExplanationTemplateMapping,
    value: any
  ): ExplanationTemplateMapping[] => {
    return nodes.map((node) => {
      if (node.uid === uid) {
        return { ...node, [key]: value };
      }
      if (node.children && node.children.length > 0) {
        return {
          ...node,
          children: updateNodeByUid(node.children, uid, key, value)
        };
      }

      return node;
    });
  };
  const handleAddChild = (parentId: string) => {
    const type: "text" | "table" = "text";
    setDataExplanationTemplateMapping((prev) => {
      const newData = addChild(prev, parentId, {
        id: null,
        uid: uuidv4(),
        idReport: id,
        idParent: parentId,
        idExplanationTemplate: id,
        type: null,
        index: 0,
        indexCode: "",
        description: "",
        name: "",
        maSo: "",
        explanationDetailName: "",
        partOf: "",
        isBold: false,
        isDefault: false,
        created: "",
        modified: "",
        createdById: null,
        modifiedById: null,
        createdBy: "",
        modifiedBy: "",
        createdByFullName: "",
        modifiedByFullName: "",
        rowType: type,
        subTable: null
      });
      return rebuildIndex(newData);
    });
  };

  const [editingParentId, setEditingParentId] = useState<string>(); // uid đang sửa
  const [tempParentId, setTempParentId] = useState<string | null>(null); // id cha tạm thời

  const handleEditParent = (uid: string, currentParentId: string | null) => {
    setEditingParentId(uid);
    setTempParentId(currentParentId);
  };
  function updateParentByUid(tree: any[], uid: string, newParentId: string | null): any[] {
    return tree.map((node) => {
      if (node.uid === uid) {
        return { ...node, idParent: newParentId };
      }

      return {
        ...node,
        children: node.children ? updateParentByUid(node.children, uid, newParentId) : []
      };
    });
  }

  const handleSaveParent = async (uid: string, newParentId: string | null) => {
    if (!tempParentId) return;
    setDataExplanationTemplateMapping((prev) => updateParentByUid(prev, uid, newParentId));

    setEditingParentId("");
    setTempParentId(null);
  };

  const columns: any[] = [
    {
      title: "Hiệu chỉnh",
      dataIndex: "uid",
      key: "uid",
      width: 160,
      align: "center",
      render: (_: any, record: any) => {
        if (record.rowType === "table") return null;

        const hideDelete = record.indexCode === indexCode;

        return (
          <Space>
            {!hideDelete && (
              <Tooltip title="sửa">
                <Button type="link" onClick={() => handleEditParent(record.uid, record.idParent)}>
                  Sửa
                </Button>
              </Tooltip>
            )}
            {!hideDelete && (
              <Popconfirm title="Bạn có chắc chắn muốn xóa dòng này không?" onConfirm={() => handleDelete(record.uid)}>
                <Icon icon="solar:trash-bin-trash-bold" style={{ cursor: "pointer" }} />
              </Popconfirm>
            )}

            <Tooltip title="Thêm con">
              <PlusOutlined style={{ cursor: "pointer" }} onClick={() => handleAddChild(record.uid)} />
            </Tooltip>
          </Space>
        );
      }
    },

    {
      title: "Tên cột",
      dataIndex: "name",
      key: "name",
      render: (_: any, record: any) => {
        const content = renderCell(record, "name");
        return (
          <div style={{ paddingLeft: `${(record.level || 0) * 24}px` }}>
            {Array.isArray(content) ? JSON.stringify(content) : content}
          </div>
        );
      }
    },
    {
      title: "Bôi đậm",
      dataIndex: "isBold",
      key: "isBold",
      width: 100,
      render: (_: any, record: any) => renderCell(record, "isBold")
    },
    {
      title: "Mô tả",
      dataIndex: "description",
      key: "description",

      render: (_: any, record: any) => renderCell(record, "description")
    }
  ];
  function removeByUid(tree: any[], uid: string): any[] {
    return tree
      .filter((node) => node.uid !== uid) // loại bỏ node nếu trùng uid
      .map((node) => ({
        ...node,
        children: node.children ? removeByUid(node.children, uid) : []
      }));
  }
  const handleDelete = async (rowKey: string) => {
    try {
      const node = flattenTree(dataExplanationTemplateMapping).find((item) => item.uid === rowKey);

      if (!node) return;

      if (!node.id) {
        setDataExplanationTemplateMapping((prev) => removeByUid(prev, rowKey));
        return;
      }

      const result = await deleteExplanationTemplateMappingById({ id: rowKey }).unwrap();
      if (result.success) {
        const newDataSource = dataExplanationTemplateMapping.filter((item) => item.uid !== rowKey);
        setDataExplanationTemplateMapping(newDataSource);
      }
      refetchListTabAndData();
    } catch (error: any) {
      await HandleError(error);
    }
  };

  function cleanEmptyChildren(node: any) {
    if (node.children && node.children.length > 0) {
      return {
        ...node,
        children: node.children.map(cleanEmptyChildren)
      };
    } else {
      const { children, ...rest } = node;
      return rest;
    }
  }
  useEffect(() => {
    if (ListTabAndData) {
      const dataWithUid = (ListTabAndData?.listPayload || []).map((item: any) => ({
        ...item,
        uid: item.id || uuidv4(),
        subTable: item.subTable
      }));

      const withLevels = buildLevels(dataWithUid).map(cleanEmptyChildren);

      setDataExplanationTemplateMapping(withLevels);
    } else {
      setDataExplanationTemplateMapping([]);
    }
  }, [ListTabAndData]);
  const flatData = flattenTree(dataExplanationTemplateMapping);
  const commonChildren = (
    <DndTable
      rowkey="uid"
      scroll={{ y: "calc(100vh - 485px)", x: "max-content" }}
      dataSource={flatData}
      columns={columns}
      deleteRow={!isDefault ? handleDelete : undefined}
      loading={LoadingListTabAndData}
    />
  );

  const SortableTabLabel = ({ id, children }: { id: string; children: React.ReactNode }) => {
    const { attributes, listeners, setNodeRef, transform, transition } = useSortable({ id });

    const style: React.CSSProperties = {
      transform: transform ? CSS.Transform.toString(transform) : undefined,
      transition,
      display: "flex",
      alignItems: "center",
      gap: 6
    };

    return (
      <div ref={setNodeRef} style={style}>
        {/* Handle drag */}
        <span
          {...attributes}
          {...listeners}
          style={{
            cursor: "grab",
            display: "inline-flex",
            alignItems: "center",
            padding: "0 2px"
          }}
        >
          <HolderOutlined />
        </span>

        {/* Nội dung tab */}
        <div style={{ flex: 1, minWidth: 0 }}>{children}</div>
      </div>
    );
  };

  useEffect(() => {
    if (TabByIndexCode?.payload) {
      setTabItems([
        {
          key: TabByIndexCode.payload.id,
          name: TabByIndexCode.payload.name,
          index: TabByIndexCode.payload.index
        }
      ]);
    }
  }, [TabByIndexCode]);

  useEffect(() => {
    if (TabByIndexCode?.payload) {
      const newTabItems = [
        {
          key: TabByIndexCode.payload.id,
          name: TabByIndexCode.payload.name,
          index: TabByIndexCode.payload.index
        }
      ];
      setTabItems(newTabItems);

      if (!idParent || idParent !== TabByIndexCode.payload.id) {
        setIdParent(TabByIndexCode.payload.id!);
      }
    } else {
      setTabItems([]);
      setIdParent("");
    }
  }, [TabByIndexCode, idParent]);

  const onDragEnds = (event: DragEndEvent) => {
    const { active, over } = event;
    if (!over || active.id === over.id) return;

    setTabItems((prev) => {
      const oldIndex = prev.findIndex((i) => i.key === active.id);
      const newIndex = prev.findIndex((i) => i.key === over.id);
      return arrayMove(prev, oldIndex, newIndex);
    });
  };
  const editTab = (id: string | null) => {
    if (!id) return;
    setEditingTabId(id);
  };

  const deleteTab = async (id: string | null) => {
    if (!id) return;
    try {
      await deleteExplanationTemplateMappingById({ id }).unwrap();
      refetchTabByIndexCode();
    } catch (error: any) {
      await HandleError(error);
    }
  };

  const ancestors = getAncestorChain(dataExplanationTemplateMapping, editingParentId);

  return (
    <Spin
      spinning={
        LoadingTabByIndexCode ||
        LoadingListTabAndData ||
        LoadingUpSertExplanationTemplateMapping ||
        LoadingDeleteExplanationTemplateMappingById
      }
    >
      <Modal
        title="Chọn cha mới"
        open={!!editingParentId}
        onCancel={() => setEditingParentId("")}
        onOk={() => {
          if (editingParentId) handleSaveParent(editingParentId, tempParentId);
        }}
      >
        <Select
          style={{ width: "100%" }}
          value={tempParentId ?? undefined}
          onChange={(val) => setTempParentId(val)}
          options={ancestors
            .filter((item) => item.rowType !== "table" && item.id !== editingParentId)
            .map((item) => ({
              value: item.id,
              label: item.name
            }))}
        />
      </Modal>
      <Form layout="vertical" form={form} onFinish={onFinish}>
        <div style={{ background: "#fff" }}>
          <Row gutter={16}>
            <Col span={24}>
              <DndContext collisionDetection={closestCenter} onDragEnd={onDragEnds}>
                <SortableContext items={tabItems.map((t) => t.key)} strategy={verticalListSortingStrategy}>
                  <Tabs
                    tabPosition="left"
                    activeKey={idParent}
                    onChange={(key) => setIdParent(key)}
                    items={tabItems.map((tab) => ({
                      key: tab.key,
                      label: (
                        <SortableTabLabel id={tab.key}>
                          {editingTabId === tab.key ? (
                            <Input
                              size="small"
                              autoFocus
                              defaultValue={tab.name}
                              onBlur={(e) => {
                                const newName = e.target.value.trim();
                                if (newName && newName !== tab.name) {
                                  setTabItems((prev) =>
                                    prev.map((t) => (t.key === tab.key ? { ...t, name: newName } : t))
                                  );
                                }
                                setEditingTabId(null);
                              }}
                              onPressEnter={(e) => (e.target as HTMLInputElement).blur()}
                              onKeyDown={(e) => {
                                if (e.key === "Escape") {
                                  setEditingTabId(null);
                                }
                              }}
                            />
                          ) : (
                            <>
                              <Dropdown
                                trigger={["click"]}
                                overlay={
                                  <Menu
                                    onClick={({ key }) => {
                                      if (key === "edit") {
                                        editTab(tab.key);
                                      } else if (key === "delete") {
                                        deleteTab(tab.key);
                                      }
                                    }}
                                    items={[{ key: "edit", icon: <EditOutlined />, label: "Sửa" }]}
                                  />
                                }
                              >
                                <MoreOutlined
                                  onClick={(e) => e.stopPropagation()}
                                  style={{ marginLeft: 6, cursor: "pointer" }}
                                />
                              </Dropdown>

                              <Tooltip title={tab.name}>
                                <b
                                  style={{
                                    display: "inline-block",
                                    maxWidth: "220px",
                                    whiteSpace: "nowrap",
                                    overflow: "hidden",
                                    textOverflow: "ellipsis",
                                    verticalAlign: "bottom"
                                  }}
                                >
                                  {tab.name}
                                </b>
                              </Tooltip>
                            </>
                          )}
                        </SortableTabLabel>
                      ),
                      children: <div>{commonChildren}</div>
                    }))}
                  />
                </SortableContext>
              </DndContext>
            </Col>
          </Row>

          <Row justify="end" style={{ marginTop: 24 }}>
            <Button
              onClick={() => setVisible(false)}
              style={{ marginRight: 8 }}
              icon={<CloseOutlined />}
              loading={LoadingListTabAndData}
            >
              Hủy
            </Button>
            <Button type="primary" htmlType="submit" icon={<SaveOutlined />} loading={LoadingListTabAndData}>
              Lưu
            </Button>
          </Row>
        </div>
      </Form>
    </Spin>
  );
}

export const NewAndUpdateExplanationTemplateMapping = WithErrorBoundaryCustom(_NewAndUpdateExplanationTemplateMapping);
