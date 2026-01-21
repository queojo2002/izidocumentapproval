import { BellOutlined } from "@ant-design/icons";
import { useGetListNotificationQuery } from "@API/services/Notification.service";
import WithErrorBoundaryCustom from "@units/errorBounDary/WithErrorBoundaryCustom";
import { Avatar, Badge, Button, Drawer, List } from "antd";
import { Fragment, useEffect, useState } from "react";
import { useNavigate } from "react-router-dom";

function _HeaderDrawNotification() {
  const navigate = useNavigate();
  const [openNotification, setOpenNotification] = useState(false);
  const dataNotification = {
    message: []
  };

  const { data: ListNotification, isLoading: LoadingListNotification } = useGetListNotificationQuery({
    pageSize: 0,
    pageNumber: 0
  });

  const menuNotification = (
    <List
      loading={LoadingListNotification}
      min-width="100%"
      className="header-notifications-dropdown "
      itemLayout="horizontal"
      dataSource={ListNotification?.listPayload || []}
      renderItem={(item: any) => (
        <List.Item
          onClick={() => navigate(`/admin/quan-ly-phu-tung/${item?.id}`)}
          key={item?.id}
          style={{ background: "#fafafa", paddingLeft: 5, cursor: "pointer" }}
        >
          <List.Item.Meta
            avatar={<Avatar shape="square" src={item?.avatar} />}
            title={item?.title}
            description={item?.description}
          />
        </List.Item>
      )}
    />
  );

  useEffect(() => {
    if (dataNotification?.message?.length && dataNotification?.message?.length > 0) {
      document.title = `(${dataNotification?.message?.length}) Thông báo`;
    }
  }, [dataNotification?.message]);

  return (
    <Fragment>
      <Button
        type={"link"}
        className="ant-dropdown-link"
        onClick={(e) => {
          e.preventDefault();
          setOpenNotification(true);
        }}
      >
        <Badge size="small" count={dataNotification?.message?.length}>
          <BellOutlined
            style={{
              color: JSON.parse(localStorage.getItem("setting") || "")?.PrimaryColor
            }}
          />
        </Badge>
      </Button>

      <Drawer
        title={
          <>
            <BellOutlined
              style={{
                color: JSON.parse(localStorage.getItem("setting") || "")?.PrimaryColor
              }}
            />{" "}
            Thông báo
          </>
        }
        placement={"right"}
        onClose={() => {
          setOpenNotification(false);
        }}
        open={openNotification}
        mask={true}
      >
        <div className="notification">{menuNotification}</div>
      </Drawer>
    </Fragment>
  );
}

export const HeaderDrawNotification = WithErrorBoundaryCustom(_HeaderDrawNotification);
