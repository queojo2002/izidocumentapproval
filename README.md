# IZI Document Approval Management System

Hệ thống quản lý phê duyệt tài liệu IZI - Ứng dụng web quản lý và phê duyệt tài liệu với quy trình làm việc (workflow) linh hoạt, được xây dựng với kiến trúc Full-Stack hiện đại.

## 📋 Mô tả

IZI Document Approval Management System là một hệ thống quản lý tài liệu và phê duyệt toàn diện, được xây dựng với:
- **Backend**: .NET 6.0 Web API với kiến trúc Clean Architecture
- **Frontend**: React 18 + TypeScript + Vite
- **Database**: SQL Server

Hệ thống hỗ trợ quản lý các loại tài liệu (văn bản đến, văn bản đi, văn bản nội bộ), quy trình phê duyệt đa cấp, và các tính năng tài chính/kế toán.

## ✨ Tính năng chính

### 📄 Quản lý Tài liệu
- **Văn bản đến (Incoming Documents)**: Quản lý các văn bản nhận được từ bên ngoài
- **Văn bản đi (Outgoing Documents)**: Quản lý các văn bản gửi đi
- **Văn bản nội bộ (Internal Documents)**: Quản lý các văn bản nội bộ
- Xem trước và xử lý tài liệu (PDF, Word, Excel, v.v.)
- Quản lý đính kèm và tệp tin
- Tìm kiếm tài liệu với Lucene.NET
- Upload file lên Cloudinary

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
- Nhắc nhở tác vụ tự động

### 💰 Tính năng Tài chính/Kế toán
- Sổ cái tổng hợp (General Journal)
- Bảng cân đối kế toán (Balance Sheet)
- Báo cáo lưu chuyển tiền tệ (Cash Flow)
- Kế hoạch tài chính (Financial Plan)
- Quản lý tài khoản tài chính
- Báo cáo tự động theo lịch

### 👥 Quản lý Người dùng & Phân quyền
- Quản lý người dùng
- Quản lý vai trò (Roles)
- Quản lý đơn vị/Phòng ban
- Phân quyền chi tiết
- Xác thực JWT Bearer

### 🔔 Thông báo & Giao tiếp
- Thông báo real-time với SignalR
- Gửi email tự động
- Đọc email từ hộp thư
- Bình luận trên tài liệu

### 🤖 AI & Tìm kiếm
- Tìm kiếm thông minh với HuggingFace
- Chat AI với OpenAI/Groq
- Tìm kiếm full-text với Lucene.NET

### 🌐 Đa ngôn ngữ
- Hỗ trợ tiếng Việt và tiếng Anh
- Chuyển đổi ngôn ngữ dễ dàng

## 🏗️ Kiến trúc hệ thống

```
izidocumentapproval/
├── Backend/                    # .NET 6.0 Web API
│   └── IziDocumentApproval/
│       ├── IZI.DA.API/         # API Controllers
│       ├── IZI.DA.Application/ # Application Layer
│       │   ├── DTOs/           # Data Transfer Objects
│       │   ├── Interfaces/    # Application Interfaces
│       │   └── Services/       # Application Services
│       ├── IZI.DA.Domain.Core/ # Domain Entities
│       ├── IZI.DA.Infrastructure/ # Data Access Layer
│       └── IZI.DA.Presentation.WebApi/ # Web API Project
├── Frontend/                   # React + TypeScript + Vite
│   ├── src/
│   │   ├── admin/             # Admin components
│   │   ├── API/               # API services
│   │   ├── package/admin/     # Admin features
│   │   └── ...
│   └── ...
├── Database/                   # SQL Server scripts
│   ├── IziDocumentApprovalSQL2022.sql
│   └── ...
└── Documents/                  # Tài liệu hướng dẫn
```

## 🛠️ Công nghệ sử dụng

### Backend (.NET 6.0)

#### Core Framework
- **.NET 6.0** - Runtime và framework
- **ASP.NET Core Web API** - API framework
- **Entity Framework Core** - ORM

#### Authentication & Security
- **JWT Bearer Authentication** - Xác thực token
- **BCrypt.Net** - Mã hóa mật khẩu

#### Real-time Communication
- **SignalR** - Real-time notifications và comments

#### Document Processing
- **Aspose.Words** - Xử lý Word documents
- **EPPlus** - Xử lý Excel files
- **iTextSharp** - Xử lý PDF
- **PDFsharp-MigraDoc** - Tạo PDF
- **QuestPDF** - Tạo PDF documents
- **MiniWord** - Tạo Word documents

#### Search & AI
- **Lucene.NET** - Full-text search engine
- **OpenAI** - AI integration
- **HuggingFace** - AI models

#### Email
- **MailKit** - Gửi và đọc email

#### Cloud Storage
- **CloudinaryDotNet** - Cloud file storage

#### Validation & Logging
- **FluentValidation** - Input validation
- **Serilog** - Structured logging

#### API Documentation
- **Swashbuckle (Swagger)** - API documentation

### Frontend (React + TypeScript)

#### Core
- **React** 18.2.0
- **TypeScript** 5.0.4
- **Vite** 4.3.9 - Build tool và dev server

#### UI Framework
- **Ant Design (antd)** 5.8.3 - Component library
- **Tailwind CSS** 3.0.2 - Utility-first CSS framework
- **@ant-design/pro-form** - Form components
- **@ant-design/plots** - Data visualization

#### State Management
- **Redux Toolkit** 1.9.5
- **React Redux** 8.1.1
- **Redux Saga** 1.2.3
- **Redux Logger** 3.0.6

#### Routing
- **React Router DOM** 6.14.0

#### HTTP Client
- **Axios** 1.4.0

#### Real-time Communication
- **@microsoft/signalr** 10.0.0 - Real-time notifications

#### Rich Text Editors
- **React Quill** 2.0.0
- **Braft Editor** 2.3.9

#### Document Viewers
- **@react-pdf-viewer/core** 3.12.0
- **react-doc-viewer** 0.1.14

#### Internationalization
- **i18next** 25.4.0
- **react-i18next** 15.7.0
- **i18next-browser-languagedetector** 8.2.0

#### Utilities
- **dayjs** 1.11.9 - Date manipulation
- **lodash** 4.17.21 - Utility functions
- **file-saver** 2.0.5 - File download
- **dompurify** 3.3.0 - HTML sanitization

#### Drag & Drop
- **@dnd-kit/core** 6.0.8
- **@dnd-kit/sortable** 7.0.2
- **react-beautiful-dnd** 13.1.1
- **react-draggable** 4.4.5

#### Code Quality
- **ESLint** 8.41.0
- **Prettier** 2.8.8
- **TypeScript ESLint** 5.59.7

### Database
- **SQL Server** 2019/2022

## 📦 Cài đặt

### Yêu cầu hệ thống

#### Backend
- **.NET 6.0 SDK** hoặc cao hơn
- **SQL Server** 2019 hoặc 2022
- **Visual Studio 2022** (khuyến nghị) hoặc **Visual Studio Code**

#### Frontend
- **Node.js** >= 16.x
- **Yarn** >= 1.22.22 (hoặc npm)

### Các bước cài đặt

#### 1. Clone repository
```bash
git clone <repository-url>
cd izidocumentapproval
```

#### 2. Cài đặt Database

1. Mở SQL Server Management Studio
2. Tạo database mới hoặc restore từ file backup:
   - Sử dụng file `Database/IziDocumentApproval.bak` để restore
   - Hoặc chạy script `Database/IziDocumentApprovalSQL2022.sql` để tạo database

#### 3. Cấu hình Backend

1. Mở solution `Backend/IziDocumentApproval/IziDocumentApproval.sln` trong Visual Studio
2. Cập nhật connection string trong `Backend/IziDocumentApproval/IZI.DA.Presentation.WebApi/appsettings.json`:
```json
{
  "ConnectionStrings": {
    "DBConnection": "Data Source=YOUR_SERVER;Initial Catalog=IziDocumentApproval;Integrated Security=True;Trust Server Certificate=True"
  }
}
```

3. Cấu hình các settings khác:
   - SMTP settings (email)
   - Cloudinary settings (nếu sử dụng)
   - OpenAI/Groq API keys (nếu sử dụng AI)
   - HuggingFace API token (nếu sử dụng)

4. Restore NuGet packages:
```bash
cd Backend/IziDocumentApproval
dotnet restore
```

5. Build và chạy Backend:
```bash
dotnet build
dotnet run --project IZI.DA.Presentation.WebApi
```

Backend API sẽ chạy tại `https://localhost:5001` hoặc `http://localhost:5000`

#### 4. Cấu hình Frontend

1. Di chuyển vào thư mục Frontend:
```bash
cd Frontend
```

2. Cài đặt dependencies:
```bash
yarn install
# hoặc
npm install
```

3. Tạo file `public/config.js` với cấu hình API:
```javascript
window.globalVariable = {
  urlServerApi: "http://localhost:5000", // URL của Backend API
  // Các cấu hình khác...
};
```

4. Chạy ứng dụng ở chế độ development:
```bash
yarn dev
# hoặc
npm run dev
```

Frontend sẽ chạy tại `http://localhost:3000`

## 🚀 Scripts có sẵn

### Backend
- `dotnet build` - Build solution
- `dotnet run --project IZI.DA.Presentation.WebApi` - Chạy API
- `dotnet test` - Chạy unit tests (nếu có)

### Frontend
- `yarn dev` - Chạy development server và tự động mở trình duyệt
- `yarn build` - Build ứng dụng cho production
- `yarn preview` - Preview build production
- `yarn lint` - Kiểm tra lỗi ESLint
- `yarn lint:fix` - Tự động sửa lỗi ESLint
- `yarn prettier` - Kiểm tra format code
- `yarn prettier:fix` - Tự động format code
- `yarn format` - Format code và fix lint (chạy cả prettier và lint)

## 📁 Cấu trúc thư mục chi tiết

### Backend
```
Backend/IziDocumentApproval/
├── IZI.DA.API/                    # API Controllers
├── IZI.DA.Application/             # Application Layer
│   ├── DTOs/                      # Data Transfer Objects
│   ├── Interfaces/                # Application Interfaces
│   └── Services/                  # Application Services
├── IZI.DA.Application.Args/        # Request Arguments
├── IZI.DA.Application.Dto/        # DTOs và Enums
├── IZI.DA.Application.Implement/  # Implementation
│   ├── Hubs/                      # SignalR Hubs
│   ├── Repositories/              # Repository implementations
│   └── Services/                  # Service implementations
├── IZI.DA.Application.Interface/  # Application Interfaces
├── IZI.DA.Application.Queries/    # Query handlers
├── IZI.DA.Application.Utilities/  # Utilities
├── IZI.DA.Domain.Core/            # Domain Entities
├── IZI.DA.Domain.Kernel/         # Domain Kernel (Constants, Utils)
├── IZI.DA.Infrastructure/         # Infrastructure Layer
│   ├── Migrations/                # EF Core Migrations
│   └── Repositories/              # Repository base
├── IZI.DA.Presentation/           # Presentation Layer
├── IZI.DA.Presentation.Shared/    # Shared Presentation
├── IZI.DA.Presentation.Validation/ # Validation
└── IZI.DA.Presentation.WebApi/    # Web API Project
    ├── Controllers/               # API Controllers
    ├── Middleware/                # Custom Middleware
    ├── Attachments/               # File storage
    └── appsettings.json           # Configuration
```

### Frontend
```
Frontend/
├── public/                        # Static files
├── src/
│   ├── admin/                     # Admin components và utilities
│   ├── API/                       # API services và HTTP client
│   │   ├── http/                  # Axios configuration
│   │   └── services/              # API service files
│   ├── app/                       # Redux store và root saga
│   ├── hooks/                     # Custom React hooks
│   ├── i18n/                      # Internationalization config
│   ├── messages/                  # Translation files (en.json, vi.json)
│   ├── models/                    # TypeScript interfaces và types
│   ├── package/                   # Feature packages
│   │   └── admin/                 # Admin features
│   │       ├── components/        # Reusable components
│   │       ├── features/          # Feature modules
│   │       └── routes/            # Route components
│   ├── Routes/                    # Route configuration
│   ├── styles/                    # Global styles
│   ├── units/                     # Utilities và helpers
│   ├── AppRoot.tsx                # Root component
│   ├── main.tsx                   # Entry point
│   └── index.css                  # Global CSS
├── .eslintrc                      # ESLint configuration
├── .prettierrc                    # Prettier configuration
├── tailwind.config.cjs            # Tailwind CSS configuration
├── tsconfig.json                  # TypeScript configuration
├── vite.config.ts                 # Vite configuration
└── package.json                   # Dependencies và scripts
```

## 🔧 Cấu hình

### Backend Configuration

File `appsettings.json` chứa các cấu hình:
- **ConnectionStrings**: Database connection
- **JWT**: Authentication settings
- **SMTP**: Email configuration
- **Cloudinary**: Cloud storage (nếu sử dụng)
- **OpenAI/Groq**: AI API keys
- **HuggingFace**: AI model configuration
- **CORS**: Allowed origins
- **Serilog**: Logging configuration

### Frontend Configuration

#### TypeScript Path Aliases
Dự án sử dụng path aliases để import dễ dàng hơn:
- `~/*` → `src/*`
- `@admin/*` → `src/package/admin/*`
- `@client/*` → `src/package/client/*`
- `@units/*` → `src/units/*`
- `@models/*` → `src/models/*`
- `@hooks/*` → `src/hooks/*`
- `@API/*` → `src/API/*`

#### Vite Configuration
- Port: 3000
- Plugins: React, TypeScript paths

#### API Configuration
File `public/config.js` chứa:
- `urlServerApi`: Backend API URL

## 🔐 Authentication & Authorization

- **JWT Bearer Token** authentication
- Token được lưu trong cookie
- Middleware xác thực tự động
- Phân quyền dựa trên roles và permissions

## 📡 API Endpoints

Backend cung cấp RESTful API với Swagger documentation:
- Development: `https://localhost:5001/swagger`
- Production: `{api-url}/swagger`

## 🌍 Internationalization

Hệ thống hỗ trợ đa ngôn ngữ với i18next:
- Tiếng Việt (vi)
- Tiếng Anh (en)

Translation files nằm trong `Frontend/src/messages/`

## 📝 Code Style

### Backend
- **C# Coding Conventions**
- **Clean Architecture** principles
- **SOLID** principles

### Frontend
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

## 📚 Tài liệu tham khảo

Tài liệu hướng dẫn chi tiết có trong thư mục `Documents/HuongDan/`:
- Hướng dẫn sử dụng hệ thống
- Hướng dẫn triển khai
- Tài liệu kỹ thuật

## 🤝 Đóng góp

Mọi đóng góp đều được chào đón! Vui lòng tạo issue hoặc pull request.

## 📞 Liên hệ

Nếu có bất kỳ câu hỏi nào, vui lòng liên hệ qua email: ducln339@gmail.com

## 🚨 Lưu ý quan trọng

1. **Database**: Đảm bảo SQL Server đã được cài đặt và cấu hình đúng
2. **Connection String**: Cập nhật connection string trong `appsettings.json` trước khi chạy Backend
3. **API Configuration**: Cấu hình `public/config.js` trong Frontend để trỏ đến đúng Backend API
4. **Environment Variables**: Một số cấu hình nhạy cảm nên được đặt trong environment variables thay vì hardcode
5. **CORS**: Cấu hình CORS trong Backend để cho phép Frontend kết nối
6. **File Storage**: Cấu hình đường dẫn lưu file trong `appsettings.json` (PathSaveFile)
7. **Email**: Cấu hình SMTP settings để sử dụng tính năng gửi email

---

**Phiên bản**: 1.0.0  
**Cập nhật lần cuối**: 2025
