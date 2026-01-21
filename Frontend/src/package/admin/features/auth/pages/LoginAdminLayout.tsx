import { HandleError } from "@admin/components";
import { LoginOutlined, MailOutlined, UnlockOutlined } from "@ant-design/icons";
import { useLoginMutation } from "@API/services/AuthApis.service";
import WithErrorBoundaryCustom from "@units/errorBounDary/WithErrorBoundaryCustom";
import { Button, Card, Col, Form, Input, Layout, Row, Switch, Typography } from "antd";
import { useLocation, useNavigate } from "react-router-dom";
import { InformationCompany } from "~/globalVariable";
import { setCookie } from "~/units";

const { Footer, Content } = Layout;

function _LoginAdminLayout() {
  const location = useLocation();
  const navigate = useNavigate();
  const [login, { isLoading }] = useLoginMutation();
  const onFinish = async (values: { email: string; password: string }) => {
    try {
      const result = await login({ user: values }).unwrap();
      const { from } = location.state || { from: "/admin/dashboard" };

      if (!result) return;
      if (result.success) {
        const storedReturnUrl = localStorage.getItem("returnUrl");
        localStorage.removeItem("returnUrl");
        setCookie("jwt", result.payload.data, 1);
        // Lưu result vào sessionStorage để sử dụng ở các trang khác
        sessionStorage.setItem("authResult", JSON.stringify(result.payload.roleList));

        return storedReturnUrl ? navigate(storedReturnUrl) : navigate(from);
      }
    } catch (e: any) {
      await HandleError(e);
    }
  };

  return (
    <Layout
      className="layout-default layout-signin"
      style={{
        minHeight: "100vh", // Dãn full màn hình
        display: "flex",
        flexDirection: "column"
      }}
    >
      <Content
        className="signin"
        style={{
          flex: 1, // Cho phép content chiếm toàn bộ chiều cao còn lại
          display: "flex",
          backgroundColor: "#f5f5f5",
          height: "100%",
          paddingTop: "0px"
        }}
      >
        <Row style={{ flex: 1, width: "100%" }} gutter={[0, 0]}>
          {/* Cột trái */}
          <Col
            xs={0}
            sm={0}
            md={14}
            lg={17}
            xl={17}
            style={{
              background: "linear-gradient(135deg, #c9ebff, #f2faff)",
              display: "flex",
              justifyContent: "center",
              alignItems: "center",
              overflow: "hidden" // tránh ảnh tràn
            }}
          >
            <img
              src="/images/banner-Login.png"
              alt="banner"
              style={{
                width: "100%",
                height: "100%",
                objectFit: "cover" // ảnh bao phủ toàn bộ khung
              }}
            />
          </Col>

          {/* Cột phải */}
          <Col
            xs={24}
            sm={24}
            md={10}
            lg={7}
            xl={7}
            style={{
              display: "flex",
              justifyContent: "center",
              backgroundColor: "#fff"
            }}
          >
            <Card
              bordered={false}
              style={{
                width: "100%",
                borderRadius: "0px",
                boxShadow: "0 8px 24px rgba(0,0,0,0.12)",
                padding: "10px 24px"
              }}
            >
              <Typography.Title
                level={2}
                style={{
                  textAlign: "center",
                  marginBottom: 8,
                  fontWeight: 700,
                  color: "#1f1f1f"
                }}
              >
                Đăng nhập
              </Typography.Title>

              <Typography.Text
                style={{
                  display: "block",
                  color: "#8c8c8c",
                  textAlign: "center",
                  marginBottom: 24
                }}
              >
                Nhập email và mật khẩu của bạn để đăng nhập
              </Typography.Text>

              <Form onFinish={onFinish} layout="vertical" size="large">
                <Form.Item name="email" rules={[{ required: true, message: "Vui lòng nhập tên đăng nhập!" }]}>
                  <Input placeholder="Email" prefix={<MailOutlined />} autoComplete="off" />
                </Form.Item>

                <Form.Item name="password" rules={[{ required: true, message: "Vui lòng nhập mật khẩu!" }]}>
                  <Input.Password placeholder="Mật khẩu" prefix={<UnlockOutlined />} autoComplete="off" />
                </Form.Item>

                <Form.Item>
                  <Switch defaultChecked={true} style={{ marginRight: 5 }} />
                  Lưu mật khẩu
                </Form.Item>

                <Form.Item>
                  <Button type="primary" htmlType="submit" block loading={isLoading} icon={<LoginOutlined />}>
                    Đăng nhập
                  </Button>
                </Form.Item>
              </Form>
            </Card>
          </Col>
        </Row>
      </Content>
      <Footer>
        {}
        <p className="copyright">
          Copyright {InformationCompany.yearCopyRight} by <span>{InformationCompany.englishName}</span>.{" "}
        </p>
      </Footer>
    </Layout>
  );
}

export const LoginAdminLayout = WithErrorBoundaryCustom(_LoginAdminLayout);
