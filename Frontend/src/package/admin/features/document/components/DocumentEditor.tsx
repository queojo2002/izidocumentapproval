import { SuperDoc } from "@harbour-enterprises/superdoc";
import "@harbour-enterprises/superdoc/style.css";
import { Button, notification } from "antd";
import PropTypes from "prop-types";
import { useEffect, useRef } from "react";
import { useUploadByFileNameMutation } from "~/API/services/AttachmentFile.Service";

type DocumentEditorProps = {
  initialData?: string | null;
  readOnly?: boolean;
  onEditorReady?: (editor: any) => void;
  fileName?: string;
  documentId?: string;
  attachmentId?: string;
  fileUniqueName?: string;
};

const DocumentEditor: React.FC<DocumentEditorProps> = ({
  initialData = null,
  readOnly = false,
  onEditorReady,
  fileUniqueName,
  fileName,
  documentId,
  attachmentId
}) => {
  const editorRef = useRef<any | null>(null);
  const [updateFile] = useUploadByFileNameMutation();

  useEffect(() => {
    const config: any = {
      selector: "#superdoc",
      toolbar: "#superdoc-toolbar",
      documentMode: readOnly ? "viewing" : "editing",
      pagination: true,
      rulers: true,
      onReady: () => {
        if (onEditorReady && editorRef.current) {
          onEditorReady(editorRef.current);
        }
      }
    };

    if (initialData) config.document = initialData;

    const editor = new SuperDoc(config);
    editorRef.current = editor;

    return () => {
      if (editorRef.current) {
        editorRef.current.destroy();
        editorRef.current = null;
      }
    };
  }, [initialData, readOnly, onEditorReady]);

  const handleSaveShortcut = async () => {
    try {
      if (!editorRef.current) return;

      const arrayBuffer = await editorRef.current.export("docx", { download: false });
      const blob = new Blob([arrayBuffer], {
        type: "application/vnd.openxmlformats-officedocument.wordprocessingml.document"
      });
      const file = new File([blob], fileName || "document.docx", { type: blob.type });
      const newDataNews = new FormData();
      newDataNews.append("Files", file);
      newDataNews.append("fileName", file.name);
      newDataNews.append("fileUniqueName", fileUniqueName || "");
      if (documentId) newDataNews.append("documentId", documentId);
      if (attachmentId) newDataNews.append("attachmentId", attachmentId);
      await updateFile(newDataNews as any).unwrap();
    } catch (err) {
      notification.error({ message: "Lỗi khi lưu file" });
      console.error(err);
    }
  };

  return (
    <div>
      <Button type="primary" onClick={handleSaveShortcut}>
        Lưu
      </Button>

      <div className="document-editor">
        <div id="superdoc-toolbar" className="toolbar" />
        <div id="superdoc" className="superdoc-container" />

        <style>{`
          .document-editor { 
            display: flex; 
            flex-direction: column; 
            height: 100%; 
            width: 100%; 
          }

          .toolbar { 
            flex: 0 0 auto; 
            border-bottom: 1px solid #eee; 
          }

          .superdoc-container { 
            flex: 1 1 auto; 
            overflow: auto; 
            display: flex; 
            justify-content: center; 
          }
        `}</style>
      </div>
    </div>
  );
};

DocumentEditor.propTypes = {
  initialData: PropTypes.string,
  readOnly: PropTypes.bool,
  onEditorReady: PropTypes.func,
  fileName: PropTypes.string,
  documentId: PropTypes.string,
  attachmentId: PropTypes.string,
  fileUniqueName: PropTypes.string
};

export default DocumentEditor;
