import { Spin } from "antd";
import { useEffect, useRef, useState } from "react";
import { PreviewWord } from "~/API/services/App.service";
import { HandleError } from "~/package/admin/components";

interface PreviewWordContentProps {
  appId: string;
  idTableNew: string;
}

const PreviewWordContent = ({ appId, idTableNew }: PreviewWordContentProps) => {
  const [loading, setLoading] = useState(false);
  const pdfUrlRef = useRef<string | null>(null);

  const handlePreview = async () => {
    if (!appId || !idTableNew || pdfUrlRef.current) return;

    setLoading(true);
    try {
      const response = await PreviewWord(appId, idTableNew);

      const blob = response?.data as Blob;

      pdfUrlRef.current = URL.createObjectURL(blob);
    } catch (error: any) {
      await HandleError(error);
    } finally {
      setLoading(false);
    }
  };

  useEffect(() => {
    handlePreview();

    return () => {
      if (pdfUrlRef.current) {
        URL.revokeObjectURL(pdfUrlRef.current);
        pdfUrlRef.current = null;
      }
    };
  }, [appId, idTableNew]);

  return (
    <Spin spinning={loading}>
      <iframe
        src={pdfUrlRef.current ?? ""}
        style={{
          width: "100%",
          height: "calc(100vh - 120px)",
          border: "1px solid #ddd"
        }}
        title="PDF Preview"
      />
    </Spin>
  );
};

export default PreviewWordContent;
