# IZI Document Approval Management System

Hệ thống quản lý phê duyệt tài liệu IZI - Ứng dụng web quản lý và phê duyệt tài liệu với quy trình làm việc (workflow) linh hoạt.

## 📋 Mô tả

IZI Document Approval Management System là một hệ thống quản lý tài liệu và phê duyệt toàn diện, được xây dựng bằng React và TypeScript. Hệ thống hỗ trợ quản lý các loại tài liệu (văn bản đến, văn bản đi, văn bản nội bộ), quy trình phê duyệt đa cấp, và các tính năng tài chính/kế toán.

## ✨ Tính năng chính

### 📄 Quản lý Tài liệu
- **Văn bản đến (Incoming Documents)**: Quản lý các văn bản nhận được từ bên ngoài
- **Văn bản đi (Outgoing Documents)**: Quản lý các văn bản gửi đi
- **Văn bản nội bộ (Internal Documents)**: Quản lý các văn bản nội bộ
- Xem trước và xử lý tài liệu (PDF, Word, Excel, v.v.)
- Quản lý đính kèm và tệp tin
- Tìm kiếm và lọc tài liệu

### 🔄 Quy trình Phê duyệt (Workflow)
- Tạo và quản lý mẫu quy trình phê duyệt
- Phê duyệt đa cấp với nhiều bước
- Ủy quyền phê duyệt
- Yêu cầu chỉnh sửa
- Theo dõi lịch sử phê duyệt
- Trạng thái: Nháp, Chờ phê duyệt, Yêu cầu chỉnh sửa, Đã gán, Từ chối, Hoàn thành

### 💼 Quản lý Tác vụ
- Tạo và quản lý tác vụ
- Gán tác vụ cho người dùng/đơn vị
- Theo dõi tiến độ tác vụ
- Quản lý dự án

### 💰 Tính năng Tài chính/Kế toán
- Sổ cái tổng hợp (General Journal)
- Bảng cân đối kế toán (Balance Sheet)
- Báo cáo lưu chuyển tiền tệ (Cash Flow)
- Kế hoạch tài chính (Financial Plan)
- Quản lý tài khoản tài chính

### 👥 Quản lý Người dùng & Phân quyền
- Quản lý người dùng
- Quản lý vai trò (Roles)
- Quản lý đơn vị/Phòng ban
- Phân quyền chi tiết

### 🌐 Đa ngôn ngữ
- Hỗ trợ tiếng Việt và tiếng Anh
- Chuyển đổi ngôn ngữ dễ dàng

## 🛠️ Công nghệ sử dụng

### Core
- **React** 18.2.0
- **TypeScript** 5.0.4
- **Vite** 4.3.9 - Build tool và dev server

### UI Framework
- **Ant Design (antd)** 5.8.3 - Component library
- **Tailwind CSS** 3.0.2 - Utility-first CSS framework
- **@ant-design/pro-form** - Form components
- **@ant-design/plots** - Data visualization

### State Management
- **Redux Toolkit** 1.9.5
- **React Redux** 8.1.1
- **Redux Saga** 1.2.3
- **Redux Logger** 3.0.6

### Routing
- **React Router DOM** 6.14.0

### HTTP Client
- **Axios** 1.4.0

### Real-time Communication
- **@microsoft/signalr** 10.0.0 - Real-time notifications

### Rich Text Editors
- **React Quill** 2.0.0
- **Braft Editor** 2.3.9

### Document Viewers
- **@react-pdf-viewer/core** 3.12.0
- **react-doc-viewer** 0.1.14

### Internationalization
- **i18next** 25.4.0
- **react-i18next** 15.7.0
- **i18next-browser-languagedetector** 8.2.0

### Utilities
- **dayjs** 1.11.9 - Date manipulation
- **lodash** 4.17.21 - Utility functions
- **file-saver** 2.0.5 - File download
- **dompurify** 3.3.0 - HTML sanitization

### Drag & Drop
- **@dnd-kit/core** 6.0.8
- **@dnd-kit/sortable** 7.0.2
- **react-beautiful-dnd** 13.1.1
- **react-draggable** 4.4.5

### Code Quality
- **ESLint** 8.41.0
- **Prettier** 2.8.8
- **TypeScript ESLint** 5.59.7

## 📦 Cài đặt

### Yêu cầu hệ thống
- **Node.js** >= 16.x
- **Yarn** >= 1.22.22 (hoặc npm)

### Các bước cài đặt

1. **Clone repository**
```bash
git clone <repository-url>
cd Frontend
```

2. **Cài đặt dependencies**
```bash
yarn install
# hoặc
npm install
```

3. **Cấu hình môi trường**
   - Tạo file `config.js` trong thư mục `public/` với cấu hình API endpoint và các biến môi trường cần thiết

4. **Chạy ứng dụng ở chế độ development**
```bash
yarn dev
# hoặc
npm run dev
```

Ứng dụng sẽ chạy tại `http://localhost:3000`

## 🚀 Scripts có sẵn

- `yarn dev` - Chạy development server và tự động mở trình duyệt
- `yarn build` - Build ứng dụng cho production
- `yarn preview` - Preview build production
- `yarn lint` - Kiểm tra lỗi ESLint
- `yarn lint:fix` - Tự động sửa lỗi ESLint
- `yarn prettier` - Kiểm tra format code
- `yarn prettier:fix` - Tự động format code
- `yarn format` - Format code và fix lint (chạy cả prettier và lint)

## 📁 Cấu trúc thư mục

```
Frontend/
├── public/                 # Static files
├── src/
│   ├── admin/             # Admin components và utilities
│   ├── API/               # API services và HTTP client
│   │   ├── http/          # Axios configuration
│   │   └── services/      # API service files
│   ├── app/               # Redux store và root saga
│   ├── hooks/             # Custom React hooks
│   ├── i18n/              # Internationalization config
│   ├── messages/          # Translation files (en.json, vi.json)
│   ├── models/            # TypeScript interfaces và types
│   ├── package/           # Feature packages
│   │   └── admin/         # Admin features
│   │       ├── components/ # Reusable components
│   │       ├── features/   # Feature modules
│   │       └── routes/     # Route components
│   ├── Routes/            # Route configuration
│   ├── styles/            # Global styles
│   ├── units/             # Utilities và helpers
│   ├── AppRoot.tsx        # Root component
│   ├── main.tsx           # Entry point
│   └── index.css          # Global CSS
├── .eslintrc              # ESLint configuration
├── .prettierrc            # Prettier configuration
├── tailwind.config.cjs    # Tailwind CSS configuration
├── tsconfig.json          # TypeScript configuration
├── vite.config.ts         # Vite configuration
└── package.json           # Dependencies và scripts
```

## 🔧 Cấu hình

### TypeScript Path Aliases
Dự án sử dụng path aliases để import dễ dàng hơn:
- `~/*` → `src/*`
- `@admin/*` → `src/package/admin/*`
- `@client/*` → `src/package/client/*`
- `@units/*` → `src/units/*`
- `@models/*` → `src/models/*`
- `@hooks/*` → `src/hooks/*`
- `@API/*` → `src/API/*`

### Vite Configuration
- Port: 3000
- Plugins: React, TypeScript paths

## 🌍 Internationalization

Hệ thống hỗ trợ đa ngôn ngữ với i18next:
- Tiếng Việt (vi)
- Tiếng Anh (en)

Translation files nằm trong `src/messages/`

## 📝 Code Style

Dự án sử dụng:
- **ESLint** cho code linting
- **Prettier** cho code formatting
- **TypeScript** strict mode

Chạy `yarn format` trước khi commit để đảm bảo code style nhất quán.

## 🧪 Testing

(Chưa có test setup - có thể thêm sau)

## 📄 License

MIT License

## 👤 Author

DPD TECH

## 🤝 Đóng góp

Mọi đóng góp đều được chào đón! Vui lòng tạo issue hoặc pull request.

## 📞 Liên hệ

Nếu có bất kỳ câu hỏi nào, vui lòng liên hệ qua email: ducln339@gmail.com

---

**Lưu ý**: Đảm bảo đã cấu hình file `config.js` trong thư mục `public/` với các thông tin API endpoint và cấu hình cần thiết trước khi chạy ứng dụng.

