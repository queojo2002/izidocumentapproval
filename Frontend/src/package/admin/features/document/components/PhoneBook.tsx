import { PlusOutlined } from "@ant-design/icons";
import { Button, Space, Table, Tabs } from "antd";
import type { ColumnsType } from "antd/es/table";
import React, { useEffect, useState } from "react";
import { useGetListPartnerQuery } from "~/API/services/Partner.service";
import { PartnerDTO } from "~/models/PartnerDTO";
import { ModalContent } from "~/package/admin/components";
import { NewReceivingPlace } from "./NewReceivingPlace";

interface IProps {
  setVisible: (visible: boolean) => void;
  onSelectContacts: (contacts: PartnerDTO[]) => void;
  selectedContacts?: PartnerDTO[];
}

export function PhoneBook({ setVisible, onSelectContacts, selectedContacts }: IProps) {
  const [selectedRowKeys, setSelectedRowKeys] = useState<React.Key[]>([]);
  const [activeTab, setActiveTab] = useState("1");
  const [isOpenNewReceivingPlace, setIsOpenNewReceivingPlace] = useState(false);

  const { data: ListPartner, isLoading: LoadingListPartner } = useGetListPartnerQuery({
    pageSize: 0,
    pageNumber: 0
  });

  const listData = ListPartner?.listPayload ?? [];

  useEffect(() => {
    if (selectedContacts && selectedContacts.length > 0) {
      setSelectedRowKeys(selectedContacts.map((c) => c.id));
    }
  }, [selectedContacts]);

  const columns: ColumnsType<PartnerDTO> = [
    { title: "Tên đối tác", dataIndex: "name" },
    {
      title: "Địa chỉ",
      dataIndex: "address",
      render: (text) => (text && text.length > 50 ? `${text.substring(0, 50)}...` : text)
    },
    { title: "Email liên hệ", dataIndex: "email" },
    { title: "Số điện thoại liên hệ", dataIndex: "phoneNumber" }
  ];

  const rowSelection = {
    selectedRowKeys,

    onChange: (newKeys: React.Key[]) => setSelectedRowKeys(newKeys)
  };

  const filteredData =
    activeTab === "1" ? listData : listData.filter((item: PartnerDTO) => selectedRowKeys.includes(item.id));

  return (
    <div>
      <ModalContent
        visible={isOpenNewReceivingPlace}
        setVisible={setIsOpenNewReceivingPlace}
        title="Thêm mới nơi nhận"
        width="700px"
      >
        <NewReceivingPlace setVisible={setIsOpenNewReceivingPlace} />
      </ModalContent>

      <div style={{ display: "flex", justifyContent: "space-between", marginBottom: 8 }}>
        <Tabs
          activeKey={activeTab}
          onChange={setActiveTab}
          items={[
            { key: "1", label: "Đối tác" },
            { key: "2", label: `Đối tác đã chọn (${selectedRowKeys.length})` }
          ]}
        />
        <Button type="primary" icon={<PlusOutlined />} onClick={() => setIsOpenNewReceivingPlace(true)}>
          Thêm đối tác mới
        </Button>
      </div>
      <Table
        loading={LoadingListPartner}
        rowKey={(record) => record.id}
        rowSelection={rowSelection}
        columns={columns}
        dataSource={filteredData}
        pagination={{ pageSize: 5, showSizeChanger: false }}
        size="middle"
        bordered
        scroll={{ x: "max-content" }}
      />

      <div style={{ textAlign: "left", marginTop: 8 }}>
        <span>Tổng số: {filteredData?.length ?? 0}</span>
      </div>
      <div style={{ display: "flex", justifyContent: "flex-end", marginTop: 16 }}>
        <Space>
          <Button onClick={() => setVisible(false)}>Hủy bỏ</Button>
          <Button
            type="primary"
            onClick={() => {
              const selectedContacts = listData.filter((d) => selectedRowKeys.includes(d.id));
              onSelectContacts(selectedContacts);

              setVisible(false);
            }}
          >
            Lưu
          </Button>
        </Space>
      </div>
    </div>
  );
}
