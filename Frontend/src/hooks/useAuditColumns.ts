import { ColumnsType } from "antd/es/table";
import dayjs from "dayjs";

export function useAuditColumns<
  T extends {
    created?: string | Date | null;
    modified?: string | Date | null;
    createdByFullName?: string | null;
    modifiedByFullName?: string | null;
  }
>(data: T[], filteredInfo?: Record<string, any>): ColumnsType<T> {
  return [
    {
      title: "Đã tạo",
      dataIndex: "created",
      key: "created",
      align: "center",
      filters: [...new Set(data?.map((item) => (item.created ? dayjs(item.created).format("DD-MM-YYYY") : "")))].map(
        (d) => ({
          text: d === "" ? "Chưa có" : d,
          value: d
        })
      ),
      filteredValue: filteredInfo?.created || null,
      onFilter: (value: any, record) => {
        if (value === "") return !record.created;
        return record.created ? dayjs(record.created).format("DD-MM-YYYY") === value : false;
      },
      render: (text) => (text ? dayjs(text).format("DD-MM-YYYY HH:mm") : "")
    },
    {
      title: "Đã sửa đổi",
      dataIndex: "modified",
      key: "modified",
      align: "center",
      filters: [...new Set(data?.map((item) => (item.modified ? dayjs(item.modified).format("DD-MM-YYYY") : "")))].map(
        (d) => ({
          text: d === "" ? "Chưa có " : d,
          value: d
        })
      ),
      filteredValue: filteredInfo?.modified || null,
      onFilter: (value: any, record) => {
        if (value === "") return !record.modified;
        return record.modified ? dayjs(record.modified).format("DD-MM-YYYY") === value : false;
      },
      render: (text) => (text ? dayjs(text).format("DD-MM-YYYY HH:mm") : "")
    },
    {
      title: "Tạo bởi",
      dataIndex: "createdByFullName",
      key: "createdByFullName",
      align: "center"
    },
    {
      title: "Sửa đổi bởi",
      dataIndex: "modifiedByFullName",
      key: "modifiedByFullName",
      align: "center"
    }
  ];
}
