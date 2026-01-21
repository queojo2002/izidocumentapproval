import { CommentOutlined, DeleteOutlined, EditOutlined, LikeFilled, LikeOutlined } from "@ant-design/icons";
import { Avatar, Button, Card, Empty, Popconfirm, Space, Spin, Typography } from "antd";
import dayjs from "dayjs";
import { useState } from "react";
import ReactQuill from "react-quill";
import "react-quill/dist/quill.snow.css";
import { CommentItemDTO } from "~/models/CommentItemDTO";

interface CommentProps {
  comments: CommentItemDTO[];
  onAdd: (content: string) => void;
  onReply: (parentId: string, content: string) => void;
  onEdit: (id: string, content: string) => void;
  onDelete: (id: string) => void;
  onLike: (id: string) => void;
  loading: boolean;
  currentUserId: string;
}

export default function CommentTaskComponent({
  comments,
  onAdd,
  onReply,
  onEdit,
  onDelete,
  onLike,
  loading,
  currentUserId
}: CommentProps) {
  const { Text } = Typography;

  const [newComment, setNewComment] = useState("");
  const [editing, setEditing] = useState<Record<string, string>>({});
  const [replying, setReplying] = useState<Record<string, string>>({});
  const [replyId, setReplyId] = useState<string | null>(null);
  const [editId, setEditId] = useState<string | null>(null);

  // RENDER COMMENT ITEM
  const renderItem = (c: CommentItemDTO, level = 0): JSX.Element => {
    return (
      <div key={c.id} style={{ marginLeft: level * 32, marginTop: 12 }}>
        <Card size="small" style={{ borderRadius: 8 }}>
          <Space align="start" style={{ width: "100%" }}>
            <Avatar src={c.avatar}>{c.author?.charAt(0)}</Avatar>

            <div style={{ width: "100%" }}>
              <Text strong>{c.author ?? "Unknown"}</Text>
              <Text type="secondary" style={{ fontSize: 12, marginLeft: 8 }}>
                {dayjs(c.createdAt).format("DD/MM/YYYY HH:mm:ss")}
              </Text>

              {editId === c.id ? (
                <div>
                  <ReactQuill
                    style={{
                      marginTop: 4,
                      marginRight: 4,
                      maxWidth: "100%",
                      width: "100%",
                      overflow: "hidden",
                      wordBreak: "break-word",
                      overflowWrap: "anywhere"
                    }}
                    value={editing[c.id]}
                    onChange={(value: string) => setEditing((prev) => ({ ...prev, [c.id]: value }))}
                    modules={{
                      toolbar: [
                        [{ header: [1, 2, false] }],
                        ["bold", "italic", "underline", "strike", "blockquote"],
                        [{ list: "ordered" }, { list: "bullet" }],
                        [{ indent: "-1" }, { indent: "+1" }], // outdent/indent
                        [{ color: [] }, { background: [] }], // dropdown with standard colors
                        [{ font: [] }],
                        [{ align: [] }],
                        ["clean"]
                      ]
                    }}
                  />
                  <Space style={{ marginTop: 6 }}>
                    <Button
                      type="primary"
                      size="small"
                      onClick={() => {
                        onEdit(c.id, editing[c.id]);
                        setEditId(null);
                      }}
                    >
                      Lưu
                    </Button>
                    <Button
                      size="small"
                      onClick={() => {
                        setEditId(null);
                      }}
                    >
                      Hủy
                    </Button>
                  </Space>
                </div>
              ) : (
                <div
                  className="preview-html"
                  style={{
                    marginTop: 4,
                    marginRight: 4,
                    maxWidth: "100%",
                    width: "100%",
                    overflow: "hidden",
                    wordBreak: "break-word",
                    overflowWrap: "anywhere"
                  }}
                  dangerouslySetInnerHTML={{ __html: c.content }}
                />
              )}

              {/* ACTIONS */}
              {editId !== c.id && (
                <Space size="middle" style={{ marginTop: 8 }}>
                  <span style={{ cursor: "pointer" }} onClick={() => onLike(c.id)}>
                    {c.isLiked ? <LikeFilled /> : <LikeOutlined />} {c.likes}
                  </span>

                  <span
                    style={{ cursor: "pointer" }}
                    onClick={() => {
                      setReplyId(c.id);
                    }}
                  >
                    <CommentOutlined /> Trả lời
                  </span>

                  {currentUserId === c.authorId && (
                    <span
                      style={{ cursor: "pointer" }}
                      onClick={() => {
                        setEditId(c.id);
                        setEditing((prev) => ({ ...prev, [c.id]: c.content }));
                        setReplyId(null);
                      }}
                    >
                      <EditOutlined /> Sửa
                    </span>
                  )}

                  {currentUserId === c.authorId && (
                    <Popconfirm title="Xóa bình luận?" onConfirm={() => onDelete(c.id)}>
                      <span style={{ cursor: "pointer", color: "red" }}>
                        <DeleteOutlined /> Xóa
                      </span>
                    </Popconfirm>
                  )}
                </Space>
              )}

              {/* REPLY INPUT */}
              {replyId === c.id && (
                <div style={{ marginTop: 10 }}>
                  <ReactQuill
                    style={{
                      marginTop: 4,
                      marginRight: 4,
                      maxWidth: "100%",
                      width: "100%",
                      overflow: "hidden",
                      wordBreak: "break-word",
                      overflowWrap: "anywhere"
                    }}
                    value={replying[c.id] || ""}
                    onChange={(value: string) => setReplying((prev) => ({ ...prev, [c.id]: value }))}
                    modules={{
                      toolbar: [
                        [{ header: [1, 2, false] }],
                        ["bold", "italic", "underline", "strike", "blockquote"],
                        [{ list: "ordered" }, { list: "bullet" }],
                        [{ indent: "-1" }, { indent: "+1" }],
                        [{ color: [] }, { background: [] }],
                        [{ font: [] }],
                        [{ align: [] }],
                        ["clean"]
                      ]
                    }}
                  />
                  <Space style={{ marginTop: 6 }}>
                    <Button
                      type="primary"
                      size="small"
                      onClick={() => {
                        if (!replying[c.id]?.trim()) return;
                        onReply(c.id, replying[c.id]);
                        setReplying((prev) => ({ ...prev, [c.id]: "" }));
                        setReplyId(null);
                      }}
                    >
                      Gửi
                    </Button>
                    <Button size="small" onClick={() => setReplyId(null)}>
                      Hủy
                    </Button>
                  </Space>
                </div>
              )}
            </div>
          </Space>
        </Card>

        {c.replies.map((child) => renderItem(child, level + 1))}
      </div>
    );
  };

  return (
    <Spin spinning={loading} style={{ width: "100%", margin: "auto" }}>
      <Card style={{ borderRadius: 12, width: "100%" }}>
        <Space direction="vertical" style={{ width: "100%" }}>
          <ReactQuill
            value={newComment}
            onChange={setNewComment}
            modules={{
              toolbar: [
                [{ header: [1, 2, false] }],
                ["bold", "italic", "underline", "strike", "blockquote"],
                [{ list: "ordered" }, { list: "bullet" }],
                [{ indent: "-1" }, { indent: "+1" }],
                [{ color: [] }, { background: [] }],
                [{ font: [] }],
                [{ align: [] }],
                ["clean"]
              ]
            }}
          />

          <Button
            style={{ marginTop: 12 }}
            type="primary"
            onClick={() => {
              if (!newComment || !newComment.replace(/<(.|\n)*?>/g, "").trim()) return;
              onAdd(newComment);
              setNewComment("");
            }}
          >
            Gửi bình luận
          </Button>
        </Space>
      </Card>

      <div style={{ marginTop: 20 }}>
        {comments && comments.length > 0 ? (
          comments.map((c) => renderItem(c))
        ) : (
          <Empty description="Không có bình luận" />
        )}
      </div>
    </Spin>
  );
}
