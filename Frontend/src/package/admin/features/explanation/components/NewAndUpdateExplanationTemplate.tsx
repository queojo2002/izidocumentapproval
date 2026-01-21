import {
  CloseOutlined,
  DeleteOutlined,
  EditOutlined,
  FileExcelOutlined,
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
  Divider,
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
import { useCallback, useEffect, useRef, useState } from "react";
import {
  GetFileExcelExplanationTemplateExcel,
  useDeleteExplanationTemplateDetailByIdMutation,
  useGetExplanationTemplateByIdQuery,
  useGetListExplanationTemplateDetailByTypeQuery,
  useGetListTabExplanationTemplateDetailByTemplateQuery,
  useUpSertExplanationTemplateDetailMutation
} from "~/API/services/Explanation.service";
import { ExplanationTemplateDetail } from "~/models/explanation";
import { HandleError } from "~/package/admin/components";
import DndTable from "~/package/admin/components/DndTable/DndTable";
import { uuidv4 } from "~/units/helpers";
import { addChild, buildLevels, flattenTree, rebuildIndex } from "../utils/arrayToTree";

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
  setVisible: (v: boolean) => void;
}

function _NewAndUpdateExplanationTemplate(props: IProps) {
  const { setVisible, id } = props;
  const [form] = Form.useForm();
  const [isDefault] = useState(false);
  const [dataExplanationTemplateDetail, setDataExplanationTemplateDetail] = useState<ExplanationTemplateDetail[]>([]);
  const [tabItems, setTabItems] = useState<any[]>([]);
  const [name, setName] = useState<string>();
  const [idParent, setIdParent] = useState<string>("");
  const [editingTabId, setEditingTabId] = useState<string | null>(null);
  const [loadingExport, setLoadingExport] = useState(false);

  const { data: ExplanationTemplate, isLoading: LoadingExplanationTemplate } = useGetExplanationTemplateByIdQuery(
    {
      id: id!
    },
    {
      skip: !id
    }
  );

  const {
    data: ExplanationTemplateDetailByType,
    isLoading: LoadingListExplanationTemplateDetailByType,
    refetch: refetchExplanationTemplateDetailByType
  } = useGetListExplanationTemplateDetailByTypeQuery(
    { idExplanationTemplate: id, idParent: idParent },
    { skip: !id || !idParent }
  );

  const {
    data: TabExplanationTemplateDetailByTemplate,
    isLoading: LoadingListTabExplanationTemplateDetailByTemplate,
    refetch: refetchListTabExplanationTemplateDetailByTemplate
  } = useGetListTabExplanationTemplateDetailByTemplateQuery({ idExplanationTemplate: id }, { skip: !id });

  const [upSertExplanationTemplateDetail, { isLoading: LoadingUpSertExplanationTemplateDetail }] =
    useUpSertExplanationTemplateDetailMutation();

  const [deleteExplanationTemplateDetailById, { isLoading: LoadingDeleteExplanationTemplateDetailById }] =
    useDeleteExplanationTemplateDetailByIdMutation();

  const onFinish = async () => {
    try {
      const ExplanationTemplateDetails = [
        ...flattenTree(dataExplanationTemplateDetail),

        ...tabItems.map((tab, idx) => ({
          id: tab.key,
          name: tab.name,
          indexCode: tab.indexCode,
          index: idx + 1
        }))
      ];

      const updatePayload = {
        id: id,
        name: name,
        ExplanationTemplateDetails
      };
      await upSertExplanationTemplateDetail(updatePayload);
    } catch (error: any) {
      await HandleError(error);
    } finally {
      refetchExplanationTemplateDetailByType();
    }
  };

  const handleExport = async () => {
    try {
      setLoadingExport(true);
      const res = await GetFileExcelExplanationTemplateExcel(id!);
      const data = res?.data as Blob;
      const file = new Blob([data]);
      const a = document.createElement("a");
      a.href = window.URL.createObjectURL(file);
      a.download = `BaoCao_ThuyetMinh_${Date.now()}.xlsx`;
      a.click();
    } catch (error: any) {
      await HandleError(error);
    } finally {
      setLoadingExport(false);
    }
  };
  const updateNodeByUid = (
    nodes: ExplanationTemplateDetail[],
    uid: string,
    key: keyof ExplanationTemplateDetail,
    value: any
  ): ExplanationTemplateDetail[] => {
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
  const handleInputChange = useCallback(
    (value: any, key: keyof ExplanationTemplateDetail, uid?: string | null) => {
      if (!uid) return;

      setDataExplanationTemplateDetail((prev) => updateNodeByUid(prev, uid, key, value));
    },
    [setDataExplanationTemplateDetail]
  );

  const renderCell = useCallback(
    (explanationTemplateDetail: ExplanationTemplateDetail, columnKey: keyof ExplanationTemplateDetail) => {
      const cellValue = explanationTemplateDetail[columnKey];
      // const schema = getTableSchema(explanationTemplateDetail.subTable);
      const { schema, data } = parseSubTable(explanationTemplateDetail.subTable);
      switch (columnKey) {
        case "index":
          return (
            <Input
              readOnly={isDefault}
              value={cellValue as string}
              onChange={(e) => handleInputChange(e.target.value, columnKey, explanationTemplateDetail.uid)}
              style={{
                fontWeight: explanationTemplateDetail.isBold ? "bold" : "normal",
                fontStyle: explanationTemplateDetail.isitali ? "italic" : "normal"
              }}
            />
          );
        case "indexCode":
          return (
            <Input
              readOnly={isDefault}
              value={cellValue as string}
              onChange={(e) => handleInputChange(e.target.value, columnKey, explanationTemplateDetail.uid)}
              style={{
                fontWeight: explanationTemplateDetail.isBold ? "bold" : "normal",
                fontStyle: explanationTemplateDetail.isitali ? "italic" : "normal"
              }}
            />
          );
        case "name":
          if (explanationTemplateDetail.rowType === "table") {
            return (
              <EditableSubTable
                schema={schema}
                module={explanationTemplateDetail.type}
                tableId={explanationTemplateDetail.id}
                value={data}
                onChange={(newData) =>
                  handleInputChange(
                    JSON.stringify({ schema, data: newData }),
                    "subTable",
                    explanationTemplateDetail.uid
                  )
                }
              />
            );
          }

          return (
            <TextArea
              readOnly={isDefault}
              value={cellValue as string}
              onChange={(e) => handleInputChange(e.target.value, columnKey, explanationTemplateDetail.uid)}
              style={{
                fontWeight: explanationTemplateDetail.isBold ? "bold" : "normal",
                fontStyle: explanationTemplateDetail.isitali ? "italic" : "normal"
              }}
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
                onChange={(e) => handleInputChange(e.target.checked, columnKey, explanationTemplateDetail.uid)}
              />
            </div>
          );
        case "isitali":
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
                onChange={(e) => handleInputChange(e.target.checked, columnKey, explanationTemplateDetail.uid)}
              />
            </div>
          );
        case "description":
          return (
            <TextArea
              readOnly={isDefault}
              value={cellValue as string}
              onChange={(e) => handleInputChange(e.target.value, columnKey, explanationTemplateDetail.uid)}
              style={{
                fontWeight: explanationTemplateDetail.isBold ? "bold" : "normal",
                fontStyle: explanationTemplateDetail.isitali ? "italic" : "normal"
              }}
              autoSize={{ minRows: 1, maxRows: 10 }}
            />
          );

        default:
          return cellValue;
      }
    },
    [isDefault]
  );
  const handleAddChild = (parentId: string) => {
    const type: "text" | "table" = "text";
    setDataExplanationTemplateDetail((prev) => {
      const newData = addChild(prev, parentId, {
        id: null,
        uid: uuidv4(),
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
        isitali: false,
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

  const [editingParentId, setEditingParentId] = useState<string | null>(null); // uid đang sửa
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
    setDataExplanationTemplateDetail((prev) => updateParentByUid(prev, uid, newParentId));
    setEditingParentId(null);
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
        return (
          <Space>
            <Space>
              <Tooltip title="sửa">
                <Button type="link" onClick={() => handleEditParent(record.uid, record.idParent)}>
                  Sửa
                </Button>
              </Tooltip>
            </Space>

            {/* Xóa */}
            <Popconfirm title="Bạn có chắc chắn muốn xóa dòng này không?" onConfirm={() => handleDelete(record.uid)}>
              <Icon icon="solar:trash-bin-trash-bold" style={{ cursor: "pointer" }} />
            </Popconfirm>

            {/* Thêm con */}
            <Tooltip title="Thêm con">
              <PlusOutlined style={{ cursor: "pointer" }} onClick={() => handleAddChild(record.uid)} />
            </Tooltip>
          </Space>
        );
      }
    },
    {
      title: "STT",
      dataIndex: "index",
      key: "index",
      width: 100,
      align: "center",
      render: (_: any, record: any) => renderCell(record, "index")
    },
    {
      title: "Mã",
      dataIndex: "indexCode",
      key: "indexCode",
      width: 100,
      align: "center",
      render: (_: any, record: any) => {
        if (record.rowType === "table") {
          return null;
        }
        return renderCell(record, "indexCode");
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
      title: "In nghiêng",
      dataIndex: "isitali",
      key: "isitali",
      width: 100,
      render: (_: any, record: any) => renderCell(record, "isitali")
    },
    {
      title: "Mô tả",
      dataIndex: "description",
      key: "description",

      render: (_: any, record: any) => renderCell(record, "description")
    }
  ];

  // Thêm dòng
  const handleAddRow = (type: "text" | "table", _rowKey: string, index: number) => {
    const newData: ExplanationTemplateDetail = {
      id: null,
      uid: uuidv4(),
      idParent: idParent,
      idExplanationTemplate: id,
      type: null,
      index: 0,
      indexCode: "",
      description: "",
      name: "",
      maSo: "",
      explanationDetailName: "",
      partOf: "",
      isitali: false,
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
      subTable: type === "table" ? [] : null
    };
    if (index === -1) {
      newData.index = dataExplanationTemplateDetail.length + 1;
    }
    newData.index = dataExplanationTemplateDetail.length + 1;
    const newDataSource = [...dataExplanationTemplateDetail];
    newDataSource.splice(index + 1, 0, newData);
    newDataSource.forEach((item, i) => {
      item.index = i + 1;
    });
    setDataExplanationTemplateDetail(newDataSource);
  };

  function deleteNodeByUid(tree: any[], uid: string): any[] {
    return tree
      .filter((node) => node.uid !== uid)
      .map((node) => ({
        ...node,
        children: node.children ? deleteNodeByUid(node.children, uid) : []
      }));
  }
  const handleDelete = async (rowKey: string) => {
    try {
      const node = flattenTree(dataExplanationTemplateDetail).find((item) => item.uid === rowKey);

      if (!node) return;

      if (!node.id) {
        setDataExplanationTemplateDetail((prev) => deleteNodeByUid(prev, rowKey));
        return;
      }

      const result = await deleteExplanationTemplateDetailById({ id: rowKey }).unwrap();
      if (result.success) {
        const newDataSource = dataExplanationTemplateDetail.filter((item) => item.uid !== rowKey);
        setDataExplanationTemplateDetail(newDataSource);
      }
      refetchExplanationTemplateDetailByType();
    } catch (error: any) {
      await HandleError(error);
    }
  };

  const onDragEnd = ({ active, over }: DragEndEvent) => {
    if (active.id !== over?.id) {
      setDataExplanationTemplateDetail((prevState) => {
        const activeIndex = prevState.findIndex((record) => record.uid === active?.id);
        const overIndex = prevState.findIndex((record) => record.uid === over?.id);
        const newState = arrayMove(prevState, activeIndex, overIndex);
        return newState.map((item, index) => ({
          ...item,
          index: index + 1
        }));
      });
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
    if (ExplanationTemplateDetailByType) {
      const dataWithUid = (ExplanationTemplateDetailByType?.listPayload || []).map((item) => ({
        ...item,
        uid: item.id || uuidv4(),
        subTable: item.subTable
      }));

      const withLevels = buildLevels(dataWithUid).map(cleanEmptyChildren);

      setDataExplanationTemplateDetail(withLevels);
    } else {
      setDataExplanationTemplateDetail([]);
    }
  }, [ExplanationTemplateDetailByType]);
  const commonChildren = (
    <DndTable
      rowkey="uid"
      scroll={{ y: "calc(100vh - 485px)", x: "max-content" }}
      dataSource={dataExplanationTemplateDetail}
      columns={columns}
      addRow={!isDefault ? (rowKey, index) => handleAddRow("text", rowKey, index) : undefined}
      deleteRow={!isDefault ? handleDelete : undefined}
      onDragEnd={!isDefault ? onDragEnd : undefined}
      loading={LoadingListExplanationTemplateDetailByType}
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
    if (TabExplanationTemplateDetailByTemplate?.listPayload) {
      setTabItems(
        TabExplanationTemplateDetailByTemplate.listPayload.map((tab: any) => ({
          key: tab.id,
          name: tab.name,
          indexCode: tab.indexCode
        }))
      );
    }
  }, [TabExplanationTemplateDetailByTemplate]);

  useEffect(() => {
    if (id && ExplanationTemplate) {
      form.setFieldsValue(ExplanationTemplate.payload);
      setName(ExplanationTemplate.payload.name);
    } else {
      form.resetFields();
    }
  }, [id, form, ExplanationTemplate]);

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
  const handleAddTab = () => {
    const newTabId = uuidv4();

    const newTab = {
      key: newTabId,
      name: ""
    };

    setTabItems((prev) => [...prev, newTab]);
    setIdParent(newTabId);
    setEditingTabId(newTabId);
  };

  const deleteTab = async (id: string | null) => {
    if (!id) return;
    try {
      await deleteExplanationTemplateDetailById({ id }).unwrap();
      refetchListTabExplanationTemplateDetailByTemplate();
    } catch (error: any) {
      await HandleError(error);
    }
  };

  const wrapperRef = useRef<HTMLDivElement>(null);

  useEffect(() => {
    function handleClickOutside(e: MouseEvent) {
      if (wrapperRef.current && !wrapperRef.current.contains(e.target as Node)) {
        const nameInput = wrapperRef.current.querySelector<HTMLInputElement>('[data-field="name"]');
        const codeInput = wrapperRef.current.querySelector<HTMLInputElement>('[data-field="code"]');

        const newName = nameInput?.value.trim();
        const newCode = codeInput?.value.trim();

        setTabItems((prev) =>
          prev.map((t) =>
            t.key === editingTabId
              ? {
                  ...t,
                  ...(newName && newName !== t.name ? { name: newName } : {}),
                  ...(newCode && newCode !== t.indexCode ? { indexCode: newCode } : {})
                }
              : t
          )
        );

        setEditingTabId(null);
      }
    }

    document.addEventListener("mousedown", handleClickOutside);
    return () => document.removeEventListener("mousedown", handleClickOutside);
  }, [editingTabId, setTabItems]);
  return (
    <Spin
      spinning={
        LoadingListTabExplanationTemplateDetailByTemplate ||
        LoadingListExplanationTemplateDetailByType ||
        LoadingUpSertExplanationTemplateDetail ||
        LoadingDeleteExplanationTemplateDetailById ||
        LoadingExplanationTemplate
      }
    >
      <Modal
        title="Chọn cha mới"
        open={!!editingParentId}
        onCancel={() => setEditingParentId(null)}
        onOk={() => {
          if (editingParentId) handleSaveParent(editingParentId, tempParentId);
        }}
      >
        <Select
          style={{ width: "100%" }}
          value={tempParentId ?? undefined}
          onChange={(val) => setTempParentId(val)}
          options={[
            ...tabItems
              .filter((tab) => tab.key === idParent)
              .map((tab) => ({
                value: tab.key,
                label: tab.name
              })),

            // danh sách dòng chi tiết
            ...dataExplanationTemplateDetail
              .filter((item) => item.rowType !== "table")
              .map((item) => ({
                value: item.uid,
                label: item.name
              }))
          ]}
        />
      </Modal>
      <Form layout="vertical" form={form} onFinish={onFinish}>
        <div style={{ padding: 24, background: "#fff" }}>
          <h2>THÔNG TIN MẪU BẢNG THUYẾT MINH</h2>
          <Row gutter={16}>
            <Col span={12}>
              <Form.Item
                name="name"
                label="Tên bảng thuyết minh"
                rules={[{ required: true, message: "Nhập tên bảng thuyết minh" }]}
              >
                <Input onChange={(e) => setName(e.target.value)} placeholder="Nhập tên bảng thuyết minh" />
              </Form.Item>
            </Col>
          </Row>

          <Divider />

          <Row gutter={16}>
            <Col span={24}>
              <Space style={{ marginBottom: 16 }}>
                <Button type="primary" onClick={() => handleAddTab()}>
                  + Thêm tab
                </Button>
                <Button
                  type="default"
                  htmlType="button"
                  icon={<FileExcelOutlined />}
                  onClick={handleExport}
                  style={{
                    backgroundColor: "#52c41a",
                    color: "#fff",
                    border: "1px solid #52c41a"
                  }}
                  loading={loadingExport}
                >
                  Xuất Excel
                </Button>
                <Button type="dashed" onClick={() => handleAddRow("table", uuidv4(), -1)}>
                  + Thêm dòng (Bảng)
                </Button>
              </Space>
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
                            <div ref={wrapperRef} style={{ display: "flex", gap: 8 }}>
                              <Input
                                size="small"
                                autoFocus
                                defaultValue={tab.name}
                                placeholder="Tên"
                                data-field="name"
                                onPressEnter={(e) => (e.target as HTMLInputElement).blur()}
                                onKeyDown={(e) => e.key === "Escape" && setEditingTabId(null)}
                              />
                              <Input
                                size="small"
                                defaultValue={tab.indexCode}
                                placeholder="Mã"
                                data-field="code"
                                onPressEnter={(e) => (e.target as HTMLInputElement).blur()}
                                onKeyDown={(e) => e.key === "Escape" && setEditingTabId(null)}
                              />
                            </div>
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
                                    items={[
                                      { key: "edit", icon: <EditOutlined />, label: "Sửa" },
                                      { key: "delete", icon: <DeleteOutlined style={{ color: "red" }} />, label: "Xóa" }
                                    ]}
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
                      children: (
                        <>
                          <Button type="primary" onClick={() => handleAddRow("text", uuidv4(), -1)}>
                            + Thêm dòng
                          </Button>
                          {commonChildren}
                        </>
                      )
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
              loading={LoadingListExplanationTemplateDetailByType}
            >
              Hủy
            </Button>
            <Button
              type="primary"
              htmlType="submit"
              icon={<SaveOutlined />}
              loading={LoadingListExplanationTemplateDetailByType}
            >
              Lưu
            </Button>
          </Row>
        </div>
      </Form>
    </Spin>
  );
}

export const NewAndUpdateExplanationTemplate = WithErrorBoundaryCustom(_NewAndUpdateExplanationTemplate);
