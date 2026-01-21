import { DownloadOutlined, PrinterOutlined } from "@ant-design/icons";
import { Button, Space, Spin } from "antd";
import { useEffect, useState } from "react";
import DocViewer, { DocViewerRenderers, IDocument } from "react-doc-viewer";
import WithErrorBoundaryCustom from "~/units/errorBounDary/WithErrorBoundaryCustom";

interface FileViewerProps {
  fileUrl: string;
  fileName: string;
}

function _WordViewer(props: FileViewerProps) {
  const { fileUrl, fileName } = props;

  const [documents, setDocuments] = useState<IDocument[]>([]);

  const getDocumentType = (ext: string) => {
    if (["pdf"].includes(ext)) return "pdf";
    else if (["doc", "docx"].includes(ext)) return "doc";
    else if (["xls", "xlsx"].includes(ext)) return "xls";
    else if (["ppt", "pptx"].includes(ext)) return "ppt";
    else if (["jpg", "jpeg", "png", "gif"].includes(ext)) return "image";
    else return "doc";
  };

  const handlePrint = () => {
    if (!fileUrl) return;
    window.open(`https://view.officeapps.live.com/op/view.aspx?src=${fileUrl}`, "_blank");
  };

  const handleDownload = () => {
    if (!fileUrl) return;
    const a = document.createElement("a");
    a.href = fileUrl;
    a.download = fileName;
    a.click();
  };

  useEffect(() => {
    if (fileName) {
      const ext = fileName.split(".").pop()?.toLowerCase() ?? "";

      const documents: IDocument[] = [
        {
          uri: fileUrl,
          fileType: getDocumentType(ext)
        }
      ];
      setDocuments(documents);
    }
  }, [fileName]);

  useEffect(() => {
    return () => {
      setDocuments([]);
    };
  }, []);

  return (
    <Spin spinning={!fileUrl}>
      <Space direction="vertical" style={{ width: "100%" }} size="large">
        <Space style={{ float: "right" }}>
          <Button type="primary" icon={<DownloadOutlined />} onClick={handleDownload}>
            Tải xuống
          </Button>
          <Button type="primary" icon={<PrinterOutlined />} onClick={handlePrint}>
            In
          </Button>
        </Space>
        <DocViewer
          style={{
            height: "80vh"
          }}
          pluginRenderers={DocViewerRenderers}
          documents={documents}
          config={{
            header: {
              disableFileName: true,
              disableHeader: true
            }
          }}
        />
      </Space>
    </Spin>
  );
}

export const WordViewer = WithErrorBoundaryCustom(_WordViewer);
