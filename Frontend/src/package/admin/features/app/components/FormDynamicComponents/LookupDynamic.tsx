/* eslint-disable react-hooks/exhaustive-deps */
import { EyeOutlined } from "@ant-design/icons";
import { Button, Select, Spin, Table, Tooltip } from "antd";
import { ColumnType } from "antd/es/table";
import { TableProps } from "antd/lib";
import dayjs from "dayjs";
import { useEffect, useMemo, useState } from "react";
import { useLazyGetDataInAppQuery } from "~/API/services/App.service";
import { useGetListUserQuery } from "~/API/services/UserApis.service";

interface LookupDynamicProps {
  appIdLookup?: string;
  isMultiple?: boolean;
  value?: string | string[];
  onChange?: (value: string | string[]) => void;
  disabled?: boolean;
}

export const LookupDynamic: React.FC<LookupDynamicProps> = (props: LookupDynamicProps) => {
  const { appIdLookup, isMultiple, value, onChange, disabled } = props;

  const [dataInTable, setDataInTable] = useState<any[]>([]);

  const selectedIds = useMemo<string[]>(() => {
    if (Array.isArray(value)) return value;

    if (typeof value === "string") {
      if (value.trim().startsWith("[")) {
        try {
          return JSON.parse(value);
        } catch {
          return [];
        }
      }
      return value ? [value] : [];
    }

    return [];
  }, [value]);

  const [getDataInApp, { isLoading: LoadingDataInApp, data: dataApp }] = useLazyGetDataInAppQuery();

  const { data: ListUser, isLoading: LoadingListUser } = useGetListUserQuery({
    pageSize: 0,
    pageNumber: 0
  });

  const columns: ColumnType<any>[] = [
    {
      title: "Mã phiếu",
      dataIndex: "ReferenceCode",
      key: "ReferenceCode",
      width: "15%",
      render: (referenceCode: any, record: any) => (
        <div
          style={{
            whiteSpace: "break-spaces",
            width: "100%",
            display: "flex",
            alignItems: "left",
            justifyContent: "left"
          }}
        >
          <Button
            type="link"
            size="small"
            icon={<EyeOutlined />}
            onClick={() => {
              if (record?.Id) {
                const host = window.location.origin;
                const url = `${host}/admin/appView/${appIdLookup}/${record.Id}`;
                window.open(url, "_blank");
              }
            }}
          >
            {referenceCode ? (referenceCode.length > 25 ? referenceCode.slice(0, 25) + "..." : referenceCode) : ""}
          </Button>
        </div>
      )
    },
    {
      title: "Tiêu đề phiếu",
      dataIndex: "Title",
      key: "Title",
      width: "25%",
      render: (title: any) => (
        <Tooltip title={title}>
          <span>{title ? (title.length > 80 ? title.slice(0, 80) + "..." : title) : ""}</span>
        </Tooltip>
      )
    },
    {
      title: "Người tạo dữ liệu",
      dataIndex: "createdBy",
      key: "createdBy",
      filters: ListUser?.listPayload?.map((x) => ({ text: x.fullName, value: x.id })),
      onFilter: (value, record) => record.CreatedBy === value,
      render: (_: any, record: any) => (
        <div style={{ whiteSpace: "break-spaces", width: "100%" }}>
          {ListUser?.listPayload?.find((x) => x.id === record.CreatedBy)?.fullName}
        </div>
      )
    },
    {
      title: "Ngày tạo dữ liệu",
      dataIndex: "CreatedAt",
      key: "CreatedAt",
      render: (createdAt: any) => (
        <div style={{ whiteSpace: "break-spaces", width: "100%" }}>
          {createdAt && dayjs(createdAt).format("DD-MM-YYYY HH:mm:ss")}
        </div>
      )
    }
  ];

  const propsTable: TableProps<any> = {
    scroll: {
      x: "max-content"
    },
    bordered: true,
    rowKey: (record: any) => record.Id,
    columns: columns.map((item) => ({
      ellipsis: true,
      align: "left",
      ...item
    })),
    dataSource: dataInTable,
    loading: LoadingDataInApp || LoadingListUser,
    size: "small",
    pagination: {
      pageSize: 10,
      showSizeChanger: true,
      showTotal: (total, range) => `${range[0]}-${range[1]} of ${total} items`
    }
  };

  useEffect(() => {
    if (appIdLookup) {
      getDataInApp({ appFilter: { appId: appIdLookup, type: 1 } });
    }
  }, [appIdLookup]);

  useEffect(() => {
    if (selectedIds && selectedIds.length > 0 && dataApp?.payload?.data) {
      setDataInTable(dataApp?.payload?.data?.filter((r: any) => selectedIds.includes(r.Id)) ?? []);
    } else {
      setDataInTable([]);
    }
  }, [selectedIds, dataApp]);

  return (
    <Spin spinning={LoadingDataInApp}>
      <Select
        mode={isMultiple ? "multiple" : undefined}
        options={dataApp?.payload?.data?.map((r: any) => ({
          label: r.ReferenceCode + " - " + r.Title,
          value: r.Id
        }))}
        value={selectedIds}
        onChange={onChange}
        style={{ width: "100%", marginBottom: 12 }}
        disabled={disabled}
      />
      <Table {...propsTable} />
    </Spin>
  );
};
