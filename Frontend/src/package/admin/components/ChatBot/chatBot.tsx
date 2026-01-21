import logo from "@admin/asset/icon/images.jpg";
import { SendOutlined } from "@ant-design/icons";
import { useChatAIMutation } from "@API/services/ChatAI.service";
import { Avatar, Badge, Button, Input } from "antd";
import React, { useEffect, useRef, useState } from "react";
const ChatBot: React.FC = () => {
  const [open, setOpen] = useState(false);
  const [isLoading, setIsLoading] = useState(false);
  const [message, setMessage] = useState("");
  const [chat, setChat] = useState<{ role: string; text: string }[]>([]);
  const [unread, setUnread] = useState(0);
  const chatEndRef = useRef<HTMLDivElement | null>(null);
  const [sendChat] = useChatAIMutation();

  const sendMessage = async (msg?: string) => {
    const text = msg ?? message;
    if (!text.trim()) return;

    setChat((prev) => [...prev, { role: "user", text }]);
    setMessage("");
    setIsLoading(true);

    try {
      const res = await sendChat({ question: text }).unwrap();
      setChat((prev) => [...prev, { role: "bot", text: res.answer }]);
    } catch (err) {
      setChat((prev) => [...prev, { role: "bot", text: "Đã có lỗi xảy ra. Vui lòng thử lại." }]);
    }

    setIsLoading(false);
  };

  const suggestions = ["Hướng dẫn tạo văn bản trong phần mềm", "Kế toán trong phần mềm", "Các chức năng của phần mềm"];

  useEffect(() => {
    chatEndRef.current?.scrollIntoView({ behavior: "smooth" });
  }, [chat, open]);

  return (
    <>
      {/* Nút icon chat */}
      {!open && (
        <Badge count={unread} offset={[-2, 2]} style={{ backgroundColor: "red", boxShadow: "0 0 0 2px #fff" }}>
          <Button
            type="primary"
            shape="circle"
            size="large"
            icon={<Avatar src={logo} size="large" alt="Bot" />}
            style={{
              position: "fixed",
              bottom: 40,
              right: 40,
              width: 50,
              height: 50,
              zIndex: 1000,
              padding: 0,
              border: "none",
              boxShadow: "0 4px 12px rgba(0,0,0,0.3)",
              transition: "transform 0.2s, box-shadow 0.2s"
            }}
            onClick={() => {
              setOpen(true);
              setUnread(0);
            }}
            onMouseEnter={(e) => {
              const btn = e.currentTarget;
              btn.style.transform = "scale(1.1)";
              btn.style.boxShadow = "0 6px 16px rgba(0,0,0,0.4)";
            }}
            onMouseLeave={(e) => {
              const btn = e.currentTarget;
              btn.style.transform = "scale(1)";
              btn.style.boxShadow = "0 4px 12px rgba(0,0,0,0.3)";
            }}
          />
        </Badge>
      )}

      {/* Chat popup */}
      {open && (
        <div
          style={{
            position: "fixed",
            bottom: 24,
            right: 24,
            width: 360,
            height: 500,
            backgroundColor: "#fff",
            borderRadius: 8,
            boxShadow: "0 8px 24px rgba(0,0,0,0.2)",
            display: "flex",
            flexDirection: "column",
            overflow: "hidden",
            zIndex: 1000
          }}
        >
          {/* Header */}
          <div
            style={{
              padding: "10px 16px",
              backgroundColor: "#1890ff",
              color: "#fff",
              fontWeight: "bold",
              display: "flex",
              justifyContent: "space-between",
              alignItems: "center"
            }}
          >
            🤖 Chatbot AI
            <Button size="small" style={{ backgroundColor: "#fff", color: "#1890ff" }} onClick={() => setOpen(false)}>
              ✕
            </Button>
          </div>

          {/* Nội dung chat */}
          <div
            style={{
              flexGrow: 1,
              padding: 12,
              overflowY: "auto",
              backgroundColor: "#f5f5f5"
            }}
          >
            {chat.map((c, i) => (
              <div
                key={i}
                style={{
                  display: "flex",
                  justifyContent: c.role === "user" ? "flex-end" : "flex-start",
                  marginBottom: 8
                }}
              >
                <div
                  style={{
                    maxWidth: "70%",
                    padding: "8px 12px",
                    borderRadius: 16,
                    backgroundColor: c.role === "user" ? "#1890ff" : "#e6e6e6",
                    color: c.role === "user" ? "#fff" : "#000",
                    whiteSpace: "pre-wrap"
                  }}
                >
                  {c.text}
                </div>
              </div>
            ))}
            {isLoading && (
              <div style={{ display: "flex", justifyContent: "flex-start", marginBottom: 8 }}>
                <div
                  style={{
                    maxWidth: "70%",
                    padding: "8px 12px",
                    borderRadius: 16,
                    background: "#e6e6e6",
                    color: "#000",
                    fontStyle: "italic"
                  }}
                >
                  ...
                </div>
              </div>
            )}
            <div ref={chatEndRef} />
          </div>

          {/* Input chat */}
          <div style={{ padding: "8px", borderTop: "1px solid #ddd" }}>
            <div
              style={{
                marginBottom: 8,
                padding: "8px 10px",
                background: "#f0f5ff",
                borderRadius: 10,
                border: "1px solid #d6e4ff"
              }}
            >
              <div style={{ fontSize: 12, color: "#1d39c4", marginBottom: 6 }}>Gợi ý câu hỏi:</div>

              <div
                style={{
                  display: "flex",
                  gap: 8,
                  flexWrap: "wrap"
                }}
              >
                {suggestions.map((s, i) => (
                  <Button
                    key={i}
                    size="small"
                    style={{
                      borderRadius: 14,
                      background: "#fff",
                      border: "1px solid #91caff",
                      color: "#0958d9",
                      boxShadow: "0 2px 6px rgba(0,0,0,0.05)"
                    }}
                    onClick={() => sendMessage(s)}
                    disabled={isLoading}
                    onMouseEnter={(e) => (e.currentTarget.style.background = "#e6f4ff")}
                    onMouseLeave={(e) => (e.currentTarget.style.background = "#fff")}
                  >
                    {s}
                  </Button>
                ))}
              </div>
            </div>

            <Input.Search
              placeholder="Nhập tin nhắn..."
              enterButton={<SendOutlined />}
              value={message}
              disabled={isLoading}
              onChange={(e) => setMessage(e.target.value)}
              onSearch={() => sendMessage()}
            />
          </div>
        </div>
      )}
    </>
  );
};

export default ChatBot;
