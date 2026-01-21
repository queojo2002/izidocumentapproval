/* eslint-disable react-hooks/exhaustive-deps */
import { Button, Col, Row, Space, Spin, Table, Tag } from "antd";
import { useEffect, useState } from "react";
import { useLazyGetDataInAppQuery } from "~/API/services/App.service";
import { DrawerContent } from "~/package/admin/components/DrawerContent/DrawerContent";
import { Dummy } from "~/package/admin/components/Editable/EditableFormItem";

interface LookupTableDynamicProps {
  appIdLookup?: string;
  isMultiple?: boolean;
  value?: string | string[];
  onChange?: (value: string | string[]) => void;
  label?: string;
  typeView?: string;
}

export const LookupTableDynamic: React.FC<LookupTableDynamicProps> = (props: LookupTableDynamicProps) => {
  const { appIdLookup, isMultiple, value, onChange, label, typeView } = props;

  const [open, setOpen] = useState(false);
  const [selectedRows, setSelectedRows] = useState<any[]>([]);
  const [selectedConfirm, setSelectedConfirm] = useState<any[]>([]);

  const selectedIds = Array.isArray(value)
    ? value
    : value && typeof value === "string" && value.trim().startsWith("[")
    ? JSON.parse(value)
    : value
    ? [value]
    : [];

  const [getDataInApp, { isLoading: LoadingDataInApp, data: dataApp }] = useLazyGetDataInAppQuery();

  const columns = dataApp?.payload?.appFields?.map((f: any) => ({
    title: f.name,
    dataIndex: f.key,
    key: f.key,
    align: "center" as const,
    width: 100,
    ellipsis: true,
    render: (text: any, record: any) => {
      return (
        <Dummy
          value={record[f.key]}
          fieldType={f.field.type}
          options={f.options ?? []}
          picker={f.picker ?? undefined}
          fileList={f.fileList ?? []}
        />
      );
    }
  }));

  const handleConfirm = () => {
    const ids = selectedRows.map((r: any) => r.Id);
    onChange?.(isMultiple ? ids : ids[0]);
    setSelectedConfirm(selectedRows);
    setOpen(false);
  };

  useEffect(() => {
    const selected = dataApp?.payload?.data?.filter((r: any) => selectedIds.includes(r.Id));
    setSelectedRows(selected ?? []);
    setSelectedConfirm(selected ?? []);
  }, [value, dataApp]);

  useEffect(() => {
    if (appIdLookup) {
      getDataInApp({ appFilter: { appId: appIdLookup, type: 1 } });
    }
  }, [appIdLookup]);

  const handleDisabled = () => {
    if (typeView === "view") return false;
    if (typeView === "edit") return false;
    if (typeView === "add") return false;
    return true;
  };

  return (
    <Spin spinning={LoadingDataInApp}>
      <Space direction="vertical" style={{ width: "100%" }}>
        <Button onClick={() => setOpen(true)} block disabled={handleDisabled()}>
          {(() => {
            if (typeView === "view") {
              return "Xem dữ liệu";
            } else if (typeView === "edit") {
              return "Chỉnh sửa dữ liệu";
            } else if (typeView === "add") {
              return "Thêm dữ liệu";
            }
            return label || "Chọn dữ liệu ";
          })()}
        </Button>

        {selectedConfirm.length > 0 && <Tag color="blue">Đã chọn: {selectedConfirm.length}</Tag>}
      </Space>

      <DrawerContent
        title={`Chọn dữ liệu từ ứng dụng ${dataApp?.payload?.app?.appName}`}
        open={open}
        onClose={() => {
          setOpen(false);
          setSelectedRows(selectedConfirm);
        }}
        width={1000}
      >
        <Row gutter={[16, 24]}>
          <Col span={24}>
            <Table
              rowKey={(record) => record.Id}
              rowSelection={{
                type: isMultiple ? "checkbox" : "radio",
                selectedRowKeys: selectedRows.map((r: any) => r.Id),
                onChange: (_, rows) => {
                  setSelectedRows(Array.isArray(rows) ? rows : [rows]);
                }
              }}
              columns={columns}
              dataSource={dataApp?.payload?.data ?? []}
              pagination={{ pageSize: 10 }}
              scroll={{ x: "max-content" }}
            />
          </Col>
          <Col span={24}>
            <Button onClick={handleConfirm} block type="primary">
              Xác nhận
            </Button>
          </Col>
        </Row>
      </DrawerContent>
    </Spin>
  );
};
