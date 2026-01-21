export const TableSchemas = {
  M06: {
    tables: [
      {
        id: "561efa2d-047d-4d3c-a10f-b3b67a52a19a",
        title: "Các giao dịch phi tiền tệ",
        columns: [
          { key: "ChiTieu", title: "Chỉ tiêu", editable: true },
          { key: "CuoiNam", title: "Cuối năm", editable: true },
          { key: "DauNam", title: "Đầu năm", editable: true }
        ]
      },
      {
        id: "7f8a9f84-3430-4f6f-ba6d-9f8e0b8962a6",
        title: "Tổng giá trị cổ phiếu",
        columns: [
          { key: "ChiTieu", title: "Chỉ tiêu", editable: true },
          {
            key: "CuoiNam",
            title: "Cuối năm",
            children: [
              { key: "GiaGoc_CuoiNam", title: "Giá gốc", editable: true },
              { key: "GiaTriHopLy_CuoiNam", title: "Giá trị hợp lý", editable: true },
              { key: "DuPhong_CuoiNam", title: "Dự phòng", editable: true }
            ]
          },
          {
            key: "DauNam",
            title: "Đầu năm",
            children: [
              { key: "GiaGoc_DauNam", title: "Giá gốc", editable: true },
              { key: "GiaTriHopLy_DauNam", title: "Giá trị hợp lý", editable: true },
              { key: "DuPhong_DauNam", title: "Dự phòng", editable: true }
            ]
          }
        ]
      },
      {
        id: "580b94db-a812-4dce-9a45-a897f4b74951",
        title: "b) Đầu tư nắm giữ đến ngày đáo hạn",
        columns: [
          { key: "ChiTieu", title: "Chỉ tiêu", editable: true },
          {
            key: "CuoiNam",
            title: "Cuối năm",
            children: [
              { key: "GiaGoc_CuoiNam", title: "Giá gốc", editable: true },
              { key: "GiaTriGhiSo_CuoiNam", title: "Giá trị ghi sổ", editable: true }
            ]
          },
          {
            key: "DauNam",
            title: "Đầu năm",
            children: [
              { key: "GiaGoc_DauNam", title: "Giá gốc", editable: true },
              { key: "GiaTriGhiSo_DauNam", title: "Giá trị ghi sổ", editable: true }
            ]
          }
        ]
      },
      {
        id: "bb3e9b2d-a0cd-4a67-b7b5-97616e12703c",
        title:
          "c) Đầu tư góp vốn vào đơn vị khác (chi tiết theo từng khoản đầu tư theo tỷ lệ vốn nắm giữ và tỷ lệ quyền biểu quyết)",
        columns: [
          { key: "ChiTieu", title: "Chỉ tiêu", editable: true },
          {
            key: "CuoiNam",
            title: "Cuối năm",
            children: [
              { key: "GiaGoc_CuoiNam", title: "Giá gốc", editable: true },
              { key: "DuPhong_CuoiNam", title: "Dự phòng", editable: true },
              { key: "GiaTriHopLy_CuoiNam", title: "Giá trị hợp lý", editable: true }
            ]
          },
          {
            key: "DauNam",
            title: "Đầu năm",
            children: [
              { key: "GiaGoc_DauNam", title: "Giá gốc", editable: true },
              { key: "DuPhong_DauNam", title: "Dự phòng", editable: true },
              { key: "GiaTriHopLy_DauNam", title: "Giá trị hợp lý", editable: true }
            ]
          }
        ]
      },
      {
        id: "1d550c9c-ab4f-46b1-8e84-040350cf0b17",
        title: "03. Phải thu của khách hàng",
        columns: [
          { key: "ChiTieu", title: "Chỉ tiêu", editable: true },
          { key: "CuoiNam", title: "Cuối năm", editable: true },
          { key: "DauNam", title: "Đầu năm", editable: true }
        ]
      },
      {
        id: "545d77f1-6cd5-4378-a86c-314bc3e2fc2e",
        title: "Phải thu khác",
        columns: [
          { key: "ChiTieu", title: "Chỉ tiêu", editable: true },
          {
            key: "CuoiNam",
            title: "Cuối năm",
            children: [
              { key: "GiaTri_CuoiNam", title: "Giá trị", editable: true },
              { key: "DuPhong_CuoiNam", title: "Dự phòng", editable: true }
            ]
          },
          {
            key: "DauNam",
            title: "Đầu năm",
            children: [
              { key: "GiaTri_DauNam", title: "Giá trị", editable: true },
              { key: "DuPhong_DauNam", title: "Dự phòng", editable: true }
            ]
          }
        ]
      },
      {
        id: "9d6b5a9f-2b72-4631-b0ef-b66e638f956a",
        title: "05. Tài sản thiếu chờ xử lý (Chi tiết từng loại tài sản thiếu)",
        columns: [
          { key: "ChiTieu", title: "Chỉ tiêu", editable: true },
          {
            key: "CuoiNam",
            title: "Cuối năm",
            children: [
              { key: "SoLuong_CuoiNam", title: "Số lượng", editable: true },
              { key: "GiaTri_CuoiNam", title: "Giá trị", editable: true }
            ]
          },
          {
            key: "DauNam",
            title: "Đầu năm",
            children: [
              { key: "SoLuong_DauNam", title: "Số lượng", editable: true },
              { key: "GiaTri_DauNam", title: "Giá trị", editable: true }
            ]
          }
        ]
      },
      {
        id: "72706241-7250-47b8-ba25-aeb3083e65f4",
        title: "Nợ xấu",
        columns: [
          { key: "ChiTieu", title: "Chỉ tiêu", editable: true },
          {
            key: "CuoiNam",
            title: "Cuối năm",
            children: [
              { key: "GiaGoc_CuoiNam", title: "Giá gốc", editable: true },
              { key: "GiaTriThuHoi_CuoiNam", title: "Giá trị có thể thu hồi", editable: true },
              { key: "DoiTuongNo_CuoiNam", title: "Đối tượng nợ", editable: true }
            ]
          },
          {
            key: "DauNam",
            title: "Đầu năm",
            children: [
              { key: "GiaGoc_DauNam", title: "Giá gốc", editable: true },
              { key: "GiaTriThuHoi_DauNam", title: "Giá trị có thể thu hồi", editable: true },
              { key: "DoiTuongNo_DauNam", title: "Đối tượng nợ", editable: true }
            ]
          }
        ]
      },
      {
        id: "5af08670-da52-4cc2-8a8c-de97982f0d3c",
        title: "Hàng tồn kho",
        columns: [
          { key: "ChiTieu", title: "Chỉ tiêu", editable: true },
          {
            key: "CuoiNam",
            title: "Cuối năm",
            children: [
              { key: "GiaGoc_CuoiNam", title: "Giá gốc", editable: true },
              { key: "DuPhong_CuoiNam", title: "Dự phòng", editable: true }
            ]
          },
          {
            key: "DauNam",
            title: "Đầu năm",
            children: [
              { key: "GiaGoc_DauNam", title: "Giá gốc", editable: true },
              { key: "DuPhong_DauNam", title: "Dự phòng", editable: true }
            ]
          }
        ]
      },
      {
        id: "47956edc-84a1-4524-9568-df50826b4f21",
        title: "Tài sản dở dang dài hạn",
        columns: [
          { key: "ChiTieu", title: "Chỉ tiêu", editable: true },
          {
            key: "CuoiNam",
            title: "Cuối năm",
            children: [
              { key: "GiaGoc_CuoiNam", title: "Giá gốc", editable: true },
              { key: "GiaTriThuHoi_CuoiNam", title: "Giá trị có thể thu hồi", editable: true }
            ]
          },
          {
            key: "DauNam",
            title: "Đầu năm",
            children: [
              { key: "GiaGoc_DauNam", title: "Giá gốc", editable: true },
              { key: "GiaTriThuHoi_DauNam", title: "Giá trị có thể thu hồi", editable: true }
            ]
          }
        ]
      },
      {
        id: "bfeff898-fe0b-47ac-82c7-7ba638987bd3",
        title: "Tài sản dở dang dài hạn",
        columns: [
          { key: "ChiTieu", title: "Chỉ tiêu", editable: true },
          { key: "CuoiNam", title: "Cuối năm", editable: true },
          { key: "DauNam", title: "Đầu năm", editable: true }
        ]
      },
      {
        id: "cbc46f40-3dcc-4238-b891-845433a4754b",
        title: "Tăng, giảm tài sản cố định hữu hình",
        columns: [
          { key: "KhoanMuc", title: "Khoản mục", editable: true },
          { key: "NhaCua", title: "Nhà cửa, vật kiến trúc", editable: true },
          { key: "MayMoc", title: "Máy móc, thiết bị", editable: true },
          { key: "PhuongTienVanTai", title: "Phương thiện vận tải, truyền dẫn", editable: true },
          { key: "ThietBi", title: "Thiết bị, dụng cụ quản lý", editable: true },
          { key: "CayLauNam", title: "Cây lâu năm, súc vật làm việc cho sản phẩm", editable: true },
          { key: "TaiSanCoDinh", title: "Tài sản cố định hữu hình khác", editable: true },
          { key: "TongCong", title: "Tổng cộng", editable: true }
        ]
      },
      {
        id: "0e90767e-a28e-4bae-8191-6e154e029ff6",
        title: "Tăng, giảm tài sản cố định vô hình",
        columns: [
          { key: "KhoanMuc", title: "Khoản mục", editable: true },
          { key: "QuyenSuDungDat", title: "Quyền sử dụng đất", editable: true },
          { key: "QuyenPhatHanh", title: "Quyền phát hành", editable: true },
          { key: "BanQuyenBangSangChe", title: "Bản quyền, bằng sáng chế", editable: true },
          { key: "NhanHieuHangHoa", title: "Nhãn hiệu hàng hóa", editable: true },
          { key: "PhanMemMayTinh", title: "Phần mềm máy tính", editable: true },
          { key: "GiayPhepNhuongQuyen", title: "Giấy phép và giấy phép nhượng quyền", editable: true },
          { key: "TSCDVoHinhKhac", title: "TSCĐ vô hình khác", editable: true },
          { key: "TongCong", title: "Tổng cộng", editable: true }
        ]
      },
      {
        id: "174905da-55ac-4346-b38e-af18a33687e4",
        title: "Tăng, giảm tài sản cố định thuê tài chính",
        columns: [
          { key: "KhoanMuc", title: "Khoản mục", editable: true },
          { key: "NhaCua", title: "Nhà cửa, vật kiến trúc", editable: true },
          { key: "MayMoc", title: "Máy móc, thiết bị", editable: true },
          { key: "PhuongTienVanTai", title: "Phương tiện vận tải, truyền dẫn", editable: true },
          { key: "ThietBiQuanLy", title: "Thiết bị, dụng cụ quản lý", editable: true },
          { key: "TaiSanCoDinhHuuHinhKhac", title: "Tài sản cố định hữu hình khác", editable: true },
          { key: "TaiSanCoDinhVoHinh", title: "Tài sản cố định vô hình", editable: true },
          { key: "TongCong", title: "Tổng cộng", editable: true }
        ]
      },
      {
        id: "f12b849e-84c4-4ced-af3e-3ca16aaa601e",
        title: "Tăng, giảm bất động sản đầu tư",
        columns: [
          { key: "KhoanMuc", title: "Khoản mục", editable: true },
          { key: "SoDauNam", title: "Số đầu năm", editable: true },
          { key: "GiamTrongNam", title: "Giảm trong năm", editable: true },
          { key: "TangTrongNam", title: "Tăng trong năm", editable: true },
          { key: "SoCuoiNam", title: "Số cuối năm", editable: true }
        ]
      },
      {
        id: "3b0b7e8e-d884-4dfc-b72f-691209e776b3",
        title: "Chi phí trả trước",
        columns: [
          { key: "ChiTieu", title: "Chỉ tiêu", editable: true },
          { key: "CuoiNam", title: "Cuối năm", editable: true },
          { key: "DauNam", title: "Đầu năm", editable: true }
        ]
      },
      {
        id: "CA12BE66-AB27-41BB-B3AC-0694E8290A45",
        title: "Tài sản khác",
        columns: [
          { key: "ChiTieu", title: "Chỉ tiêu", editable: true },
          { key: "CuoiNam", title: "Cuối năm", editable: true },
          { key: "DauNam", title: "Đầu năm", editable: true }
        ]
      },
      {
        id: "2D1773A2-5AF4-4EDE-8B1F-FF8928A52807",
        title: "Vay và nợ thuê tài chính",
        columns: [
          { key: "ChiTieu", title: "Chỉ tiêu", editable: true },
          {
            key: "CuoiNam",
            title: "Cuối năm",
            children: [
              { key: "GiaTri_CuoiNam", title: "Giá trị", editable: true },
              { key: "KhongTraNo_CuoiNam", title: "Số không có khả năng trả nợ", editable: true }
            ]
          },
          {
            key: "TrongNam",
            title: "Trong năm",
            children: [
              { key: "Tang_TrongNam", title: "Tăng", editable: true },
              { key: "Giam_TrongNam", title: "Giảm", editable: true }
            ]
          },
          {
            key: "DauNam",
            title: "Đầu năm",
            children: [
              { key: "GiaTri_DauNam", title: "Giá trị", editable: true },
              { key: "KhongTraNo_DauNam", title: "Số không có khả năng trả nợ", editable: true }
            ]
          }
        ]
      },
      {
        id: "1F5A8D69-A578-467E-8C78-848F982AC496",
        title: "Các khoản nợ thuê tài chính",
        columns: [
          { key: "ThoiHan", title: "Thời hạn", editable: true },
          {
            key: "NamNay",
            title: "Năm nay",
            children: [
              { key: "TongThanhToan_NamNay", title: "Tổng khoản Thanh toán tiền thuê tài chính", editable: true },
              { key: "TraLaiThue_NamNay", title: "Trả tiền lãi thuê", editable: true },
              { key: "TraNoGoc_NamNay", title: "Trả nợ gốc", editable: true }
            ]
          },
          {
            key: "NamTruoc",
            title: "Năm trước",
            children: [
              { key: "TongThanhToan_NamTruoc", title: "Tổng khoản Thanh toán tiền thuê tài chính", editable: true },
              { key: "TraLaiThue_NamTruoc", title: "Trả tiền lãi thuê", editable: true },
              { key: "TraNoGoc_NamTruoc", title: "Trả nợ gốc", editable: true }
            ]
          }
        ]
      },
      {
        id: "D8D319AB-56BB-435F-81BC-A8243A275AA3",
        title: "Số vay và nợ thuê tài chính quá hạn chưa thanh toán",
        columns: [
          { key: "ChiTieu", title: "Chỉ tiêu", editable: true },
          {
            key: "CuoiNam",
            title: "Cuối năm",
            children: [
              { key: "Goc_CuoiNam", title: "Gốc", editable: true },
              { key: "Lai_CuoiNam", title: "Lãi", editable: true }
            ]
          },
          {
            key: "DauNam",
            title: "Đầu năm",
            children: [
              { key: "Goc_DauNam", title: "Gốc", editable: true },
              { key: "Lai_DauNam", title: "Lãi", editable: true }
            ]
          }
        ]
      }
    ]
  },
  M07: {
    title: "Các khoản đầu tư tài chính",
    tables: [
      {
        id: "c35786cf-85e3-43d1-aeef-92e519e5bdce",
        title: "1",
        columns: [
          { key: "ChiTieu", title: "Chỉ tiêu", editable: true },
          { key: "NamNay", title: "Năm nay", editable: true },
          { key: "NamTruoc", title: "Năm trước", editable: true }
        ]
      },
      {
        id: "de644763-2209-40e0-827a-0a7d3da5783a",
        title: "2",
        columns: [
          { key: "ChiTieu", title: "Chỉ tiêu", editable: true },
          { key: "NamNay", title: "Năm nay", editable: true },
          { key: "NamTruoc", title: "Năm trước", editable: true }
        ]
      },
      {
        id: "7259417c-f4bc-4544-84c9-d492cd806e8e",
        title: "3",
        columns: [
          { key: "ChiTieu", title: "Chỉ tiêu", editable: true },
          { key: "NamNay", title: "Năm nay", editable: true },
          { key: "NamTruoc", title: "Năm trước", editable: true }
        ]
      },
      {
        id: "982b011d-f373-40fa-8494-595fb4749fb6",
        title: "4",
        columns: [
          { key: "ChiTieu", title: "Chỉ tiêu", editable: true },
          { key: "NamNay", title: "Năm nay", editable: true },
          { key: "NamTruoc", title: "Năm trước", editable: true }
        ]
      },
      {
        id: "69ef77f1-0454-48e3-9364-708d4b7cafd0",
        title: "5",
        columns: [
          { key: "ChiTieu", title: "Chỉ tiêu", editable: true },
          { key: "NamNay", title: "Năm nay", editable: true },
          { key: "NamTruoc", title: "Năm trước", editable: true }
        ]
      },
      {
        id: "15480515-3bea-44b9-8e70-e7cfd26f9b41",
        title: "6",
        columns: [
          { key: "ChiTieu", title: "Chỉ tiêu", editable: true },
          { key: "NamNay", title: "Năm nay", editable: true },
          { key: "NamTruoc", title: "Năm trước", editable: true }
        ]
      },
      {
        id: "87ebf02f-9a2d-4978-8364-5d3c85dd1eb2",
        title: "7",
        columns: [
          { key: "ChiTieu", title: "Chỉ tiêu", editable: true },
          { key: "NamNay", title: "Năm nay", editable: true },
          { key: "NamTruoc", title: "Năm trước", editable: true }
        ]
      },
      {
        id: "c330ab99-0ec6-4cca-8b2f-c2c6f45aff5a",
        title: "8",
        columns: [
          { key: "ChiTieu", title: "Chỉ tiêu", editable: true },
          { key: "NamNay", title: "Năm nay", editable: true },
          { key: "NamTruoc", title: "Năm trước", editable: true }
        ]
      },
      {
        id: "46a62549-8145-4754-807a-c2ebd6c06fdc",
        title: "9",
        columns: [
          { key: "ChiTieu", title: "Chỉ tiêu", editable: true },
          { key: "NamNay", title: "Năm nay", editable: true },
          { key: "NamTruoc", title: "Năm trước", editable: true }
        ]
      },
      {
        id: "9afae2e3-18c0-4283-8341-2da5c7b5ea41",
        title: "10",
        columns: [
          { key: "ChiTieu", title: "Chỉ tiêu", editable: true },
          { key: "NamNay", title: "Năm nay", editable: true },
          { key: "NamTruoc", title: "Năm trước", editable: true }
        ]
      },
      {
        id: "da06dabb-7c09-428e-a94f-1f52cb020a9f",
        title: "11",
        columns: [
          { key: "ChiTieu", title: "Chỉ tiêu", editable: true },
          { key: "NamNay", title: "Năm nay", editable: true },
          { key: "NamTruoc", title: "Năm trước", editable: true }
        ]
      }
    ]
  },
  M08: {
    title: "Các khoản đầu tư tài chính",
    tables: [
      {
        id: "839333ca-c469-4e67-b3bd-8b0247814e95",
        title:
          "1.  Các giao dịch không bằng tiền ảnh hưởng đến báo cáo lưu chuyển tiền tệ và các khoản tiền do doanh nghiệp nắm giữ nhưng không được sử dụng",
        columns: [
          { key: "ChiTieu", title: "Chỉ tiêu", editable: true },
          { key: "NamNay", title: "Năm nay", editable: true },
          { key: "NamTruoc", title: "Năm trước", editable: true }
        ]
      }
    ]
  }
};
