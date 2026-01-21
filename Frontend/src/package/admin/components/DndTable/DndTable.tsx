import { HolderOutlined } from "@ant-design/icons";
import type { DragEndEvent } from "@dnd-kit/core";
import { DndContext } from "@dnd-kit/core";
import type { SyntheticListenerMap } from "@dnd-kit/core/dist/hooks/utilities";
import { restrictToVerticalAxis } from "@dnd-kit/modifiers";
import { SortableContext, useSortable, verticalListSortingStrategy } from "@dnd-kit/sortable";
import { CSS } from "@dnd-kit/utilities";
import { Icon } from "@iconify/react";
import type { TableColumnsType } from "antd";
import { Button, Dropdown, Menu, Popconfirm, Table } from "antd";
import React, { useContext, useMemo } from "react";
import { useTranslation } from "react-i18next";

// Định nghĩa RowContext và RowContextProps
const RowContext = React.createContext<RowContextProps>({});

export interface RowContextProps {
  setActivatorNodeRef?: (element: HTMLElement | null) => void;
  listeners?: SyntheticListenerMap;
  rowKey?: string;
  addRow?: (rowKey: string, index: number) => void;
  deleteRow?: (rowKey: string, index: number) => void;
  dataSource?: any[];
  rowkey?: string;
  canShowContextMenu?: boolean;
  canDrag?: boolean;
  hasPagination?: boolean;
}

// Component DragHandle để hỗ trợ kéo thả
export const DragHandle: React.FC = () => {
  const { setActivatorNodeRef, listeners, canDrag } = useContext(RowContext);

  // Chỉ hiển thị nút kéo thả nếu canDrag là true
  if (!canDrag) {
    return null;
  }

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

// Định nghĩa props cho Row
interface RowProps extends React.HTMLAttributes<HTMLTableRowElement> {
  "data-row-key": string;
}

// Định nghĩa props cho DndTable
interface DndTableProps {
  dataSource: any[];
  columns: TableColumnsType<any>;
  loading?: boolean;
  onDragEnd?: (event: DragEndEvent) => void; // Đặt onDragEnd là tùy chọn
  scroll?: { x?: number | string | true; y?: number | string };
  rowkey: string;
  addRow?: (rowKey: string, index: number) => void;
  deleteRow?: (rowKey: string, index: number) => void;
  hasPagination?: boolean;
}

// Component Row để xử lý từng hàng trong bảng
const Row: React.FC<RowProps> = (props) => {
  const { t } = useTranslation();
  const { canDrag } = useContext(RowContext);
  const { attributes, listeners, setNodeRef, setActivatorNodeRef, transform, transition, isDragging } = useSortable({
    id: props["data-row-key"],
    disabled: !canDrag
  });

  const style: React.CSSProperties = {
    ...props.style,
    transform: canDrag ? CSS.Translate.toString(transform) : undefined,
    transition: canDrag ? transition : undefined,
    ...(isDragging && canDrag ? { position: "relative", zIndex: 9999 } : {})
  };

  const { addRow, deleteRow, dataSource, rowkey, canShowContextMenu, hasPagination } = useContext(RowContext);

  const currentIndex = rowkey ? dataSource?.findIndex((item) => item[rowkey] === props["data-row-key"]) ?? -1 : -1;

  const handleAddRow = (rowKey: string) => {
    if (!addRow) {
      return;
    }
    addRow(rowKey, currentIndex);
  };

  const handleDeleteRow = (rowKey: string) => {
    if (!deleteRow || currentIndex === -1) {
      return;
    }
    deleteRow(rowKey, currentIndex);
  };

  const contextValue = useMemo<RowContextProps>(
    () => ({
      setActivatorNodeRef,
      listeners,
      rowKey: props["data-row-key"],
      addRow,
      deleteRow,
      dataSource,
      rowkey,
      canShowContextMenu,
      canDrag,
      hasPagination
    }),
    [
      props,
      setActivatorNodeRef,
      listeners,
      addRow,
      deleteRow,
      dataSource,
      rowkey,
      canShowContextMenu,
      canDrag,
      hasPagination
    ]
  );

  const menu = (
    <Menu>
      <Menu.Item
        key="add"
        onClick={() => handleAddRow(props["data-row-key"])}
        aria-label="Thêm dòng"
        icon={<Icon icon="solar:add-circle-bold-duotone" />}
      >
        {t("Common.add_row")}
      </Menu.Item>
      <Menu.Item key="delete" aria-label="Xóa dòng" icon={<Icon icon="solar:trash-bin-minimalistic-2-outline" />}>
        <Popconfirm
          title={t("Common.confirm-delete-row") || "Bạn có chắc muốn xóa dòng này?"}
          okText={t("Common.OK") || "Có"}
          cancelText={t("Common.cancel") || "Không"}
          onConfirm={() => handleDeleteRow(props["data-row-key"])}
        >
          <span>{t("Common.delete_row")}</span>
        </Popconfirm>
      </Menu.Item>
    </Menu>
  );

  return (
    <RowContext.Provider value={contextValue}>
      {canShowContextMenu ? (
        <Dropdown overlay={menu} trigger={["contextMenu"]}>
          <tr {...props} ref={setNodeRef} style={style} {...attributes} />
        </Dropdown>
      ) : (
        <tr {...props} ref={setNodeRef} style={style} {...attributes} />
      )}
    </RowContext.Provider>
  );
};

const DndTable: React.FC<DndTableProps> = ({
  dataSource,
  columns,
  loading,
  onDragEnd,
  scroll,
  rowkey,
  addRow,
  deleteRow,
  hasPagination
}) => {
  const canShowContextMenu = !!(addRow && deleteRow);
  const canDrag = !!onDragEnd;

  const contextValue = useMemo(
    () => ({
      dataSource,
      rowkey,
      addRow,
      deleteRow,
      canShowContextMenu,
      canDrag
    }),
    [dataSource, rowkey, addRow, deleteRow, canShowContextMenu, canDrag]
  );

  const finalColumns = canDrag
    ? [
        {
          title: "",
          key: "drag",
          width: 50,
          render: () => <DragHandle />
        },
        ...columns
      ]
    : columns;

  return (
    <DndContext modifiers={[restrictToVerticalAxis]} onDragEnd={onDragEnd}>
      <SortableContext
        items={dataSource.map((i) => i[rowkey])}
        strategy={verticalListSortingStrategy}
        disabled={!canDrag}
      >
        <RowContext.Provider value={contextValue}>
          <Table<any>
            rowClassName={(record) => (record.isBold ? "bold-row" : "")}
            rowKey={rowkey}
            components={{ body: { row: Row } }}
            columns={finalColumns}
            dataSource={dataSource}
            loading={loading}
            scroll={scroll}
            pagination={hasPagination ? { pageSize: 10 } : false}
            showSorterTooltip={false}
          />
        </RowContext.Provider>
      </SortableContext>
    </DndContext>
  );
};

export default DndTable;
