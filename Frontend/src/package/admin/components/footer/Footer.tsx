import { Col, Layout, Row } from "antd";
import DOMPurify from "dompurify";
import { useGetGeneralInformationByIdQuery } from "~/API/services/GeneralInformation.service";

export function Footer() {
  const { Footer: AntFooter } = Layout;
  const { data: GeneralInformationById } = useGetGeneralInformationByIdQuery();
  return (
    <AntFooter>
      <Row className="just">
        <Col xs={24} md={12} lg={12}>
          <div
            className="copyright"
            dangerouslySetInnerHTML={{
              __html: DOMPurify.sanitize(GeneralInformationById?.payload.copyright || "")
            }}
          ></div>
        </Col>
        <Col xs={24} md={12} lg={12}>
          <div className="footer-menu">
            <ul>
              {/* <li className="nav-item">
                <a
                  href="#pablo"
                  className="nav-link text-muted"
                  target="_blank"
                >
                  NOTE
                </a>
              </li>
              <li className="nav-item">
                <a
                  href="#pablo"
                  className="nav-link text-muted"
                  target="_blank"
                >
                  About Us
                </a>
              </li>
              <li className="nav-item">
                <a
                  href="#pablo"
                  className="nav-link text-muted"
                  target="_blank"
                >
                  Blog
                </a>
              </li>
              <li className="nav-item">
                <a
                  href="#pablo"
                  className="nav-link pe-0 text-muted"
                  target="_blank"
                >
                  License
                </a>
              </li> */}
            </ul>
          </div>
        </Col>
      </Row>
    </AntFooter>
  );
}
