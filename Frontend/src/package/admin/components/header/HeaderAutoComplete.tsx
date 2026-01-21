import { DataNavigate } from "@admin/components";
import { SearchOutlined, ZoomInOutlined } from "@ant-design/icons";
import WithErrorBoundaryCustom from "@units/errorBounDary/WithErrorBoundaryCustom";
import { Select, Spin, Typography } from "antd";
import { BaseSelectRef } from "rc-select";
import { useEffect, useRef, useState } from "react";
import { useNavigate } from "react-router-dom";

interface Props {
  fullWidth?: boolean;
  width?: string;
}

function _HeaderAutoComplete({ fullWidth = false, width = "380px" }: Props) {
  const navigate = useNavigate();
  const listTreeNavigation = DataNavigate();
  const focusSearchKeyRef = useRef<BaseSelectRef>(null);
  const [loading, setLoading] = useState(true);
  const [value, setValue] = useState(null);
  const renderTitle = (title: string) => (
    <Typography.Text type={"secondary"} strong>
      {title}
    </Typography.Text>
  );
  const renderItem = (index: number, title: string, link: string) => ({
    key: link,
    value: link,
    title: title,
    label: (
      <div
        role={link}
        tabIndex={index}
        key={link}
        style={{
          display: "flex",
          justifyContent: "space-between"
        }}
      >
        {title}
        <span>
          <ZoomInOutlined />
        </span>
      </div>
    ),
    link: link
  });
  const options = listTreeNavigation?.map((items) => {
    return {
      label: renderTitle(items?.navigation.menuName),
      options: items?.navigationsChild?.map((x, index) => renderItem(index, x?.menuName, x?.path))
    };
  });
  useEffect(() => {
    setLoading(false);

    function handleKeyDown(event: any) {
      if (event.ctrlKey && event.key === "k") {
        event.preventDefault();
        if (focusSearchKeyRef.current) focusSearchKeyRef.current.focus();
      }
    }

    window.addEventListener("keydown", handleKeyDown);
    return () => {
      window.removeEventListener("keydown", handleKeyDown);
    };
  }, []);

  return (
    <div className="HeaderAutoComplete">
      <Spin spinning={loading} size={"default"}>
        <Select
          ref={focusSearchKeyRef}
          showSearch
          size={"large"}
          style={{ width: fullWidth ? "100%" : width, height: 40 }}
          popupMatchSelectWidth={true}
          placeholder={
            <p>
              <SearchOutlined
                style={{
                  marginTop: 28
                }}
              />{" "}
              Tìm kiếm
            </p>
          }
          value={value}
          suffixIcon={
            <Typography.Text>
              <kbd>Ctrl</kbd>
              <kbd>k</kbd>
            </Typography.Text>
          }
          options={options}
          optionFilterProp={"title"}
          onSelect={(value, option: any) => {
            setValue(null);
            navigate(option.link);
          }}
        />
      </Spin>
    </div>
  );
}

export const HeaderAutoComplete = WithErrorBoundaryCustom(_HeaderAutoComplete);
