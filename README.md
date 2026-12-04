# BÀI 6.8: HỆ THỐNG QUẢN LÝ BÀN BIDA & DỊCH VỤ GIẢI TRÍ (BILLIARDS CLUB MANAGEMENT SYSTEM)

## Thông tin sinh viên
- **Họ và tên:** Đỗ Việt Hoàng
- **Mã sinh viên (MSV):** `24810310199`
- **Môn học:** Lập trình .NET (Windows Forms — Kiến trúc 3-Tier & SQL Server)
- **Link Video chạy Demo (YouTube / Google Drive):** _(Cập nhật link video demo sau khi quay màn hình)_

---

## 1. Giới thiệu & Kiến trúc 3-Tier

Hệ thống **Billiards Club Management System** được xây dựng theo đúng kiến trúc phân tầng **3-Tier (DTO – DAL – BUS – GUI)** kết hợp **ADO.NET (`Microsoft.Data.SqlClient`)**, đáp ứng trọn vẹn nghiệp vụ quản lý câu lạc bộ Bida thực tế:

- **Sơ đồ Bàn trực quan động (`FlowLayoutPanel` + `Timer`):** Tự động sinh thẻ bàn từ bảng `BanBida`, hiển thị màu trạng thái theo quy chuẩn:
  - **Trống:** Xanh lá (`#28A745`)
  - **Đang chơi:** Cam đỏ (`#DC3545`) kèm đồng hồ đếm giờ `HH:mm:ss` cập nhật theo thời gian thực mỗi giây
  - **Bảo trì:** Xám (`#6C757D`), vô hiệu hóa thao tác mở bàn
  - Hỗ trợ **Mở bàn**, **Chuyển bàn** (đảo trạng thái 2 bàn trong giao dịch), và bật/tắt **Bảo trì**.
- **Gọi Đồ uống / Đồ ăn / Thuê Phụ kiện (Disconnected Model):** Sử dụng `SqlDataAdapter` đổ dữ liệu `ChiTietHoaDon` vào `DataTable` gắn lên `DataGridView` (`AutoGenerateColumns = false`); tự động cộng dồn số lượng khi gọi trùng món, kiểm tra tồn kho với nhóm `Đồ ăn`/`Đồ uống` (không giới hạn tồn với nhóm `Phụ kiện`), hỗ trợ giảm số lượng (`-1`) và xóa món trước khi thanh toán.
- **Tính tiền & Thanh toán an toàn (`SqlTransaction`):**
  - Hỗ trợ 2 quy tắc tính giờ: **Làm tròn theo block 15 phút (tối thiểu 15 phút = 0.25 giờ)** hoặc **Tính chính xác từng phút**, hỗ trợ giảm giá VIP / Giờ vàng (%).
  - Thực thi giao dịch ACID trong `HoaDonDAL.CheckoutWithTransaction`:
    1. Chốt `GioKetThuc`, `TienGioChoi`, `TienDichVu`, `GiamGia`, `TrangThai = 1` trên bảng `HoaDon`.
    2. Duyệt `ChiTietHoaDon` trừ `TonKho` trên `MenuDichVu` (tự động **bỏ qua** nếu `LoaiDV = N'Phụ kiện'`).
    3. Cập nhật `BanBida.TrangThai = N'Trống'`.
    4. Gọi `transaction.Commit()` khi thành công hoặc `transaction.Rollback()` an toàn khi có lỗi.
- **Phân hệ Báo cáo & Thống kê Kinh doanh (`frmStatistics`):**
  - **Tab 1 — Cơ cấu Doanh thu & Hiệu suất Bàn:** 4 thẻ KPI tổng quan, Biểu đồ cột chồng doanh thu theo ngày (Tiền giờ vs. Dịch vụ), Biểu đồ tròn tỷ trọng doanh thu theo loại bàn (`Pool`, `Carom`, `Snooker`), bảng `dgvHieuSuatBan` và nút **Xuất Excel/CSV**.
  - **Tab 2 — Top Dịch vụ, Khung giờ & Cảnh báo Tồn kho:** Biểu đồ thanh ngang **Top 5 dịch vụ bán chạy nhất**, Biểu đồ cột **Phân bố lượt khách theo khung giờ** (`Sáng: 08h–12h`, `Chiều: 12h–18h`, `Tối: 18h–24h`), bảng `dgvCanhBaoTonKho` lọc mặt hàng `Đồ ăn`/`Đồ uống` có `TonKho <= 10` tô màu đỏ nổi bật bằng sự kiện `CellFormatting` kèm nút **Xuất Phiếu Nhập Kho (CSV)**.
- **Quản lý Menu Dịch vụ & Nhập kho (`frmQuanLyMenu`):** Thêm, sửa, xóa và nhập kho nhanh cho `MenuDichVu`.

---

## 2. Cấu trúc thư mục

```text
btapngay12_4/
├── .gitignore
├── README.md
├── Database/
│   └── ScriptDB.sql                      # Script SQL Server tạo CSDL BilliardsDB (4 bảng + dữ liệu mẫu)
├── docs/
│   ├── 01_so_do_ban.png                  # Sơ đồ bàn trực quan (Trống / Đang chơi / Đếm giờ / Bảo trì)
│   ├── 02_goi_dich_vu.png                # Gọi đồ uống, phụ kiện & DataGridView (Disconnected DataTable)
│   ├── 03_thanh_toan.png                 # Hộp thoại xác nhận thanh toán & tính tiền tự động (SqlTransaction)
│   ├── 04_bao_cao_doanh_thu.png          # Báo cáo cơ cấu doanh thu, biểu đồ & hiệu suất bàn
│   └── 05_canh_bao_ton_kho.png           # Top 5 dịch vụ bán chạy, khung giờ & cảnh báo tồn kho <= 10
└── src/
    ├── BilliardsClub.sln
    ├── DTO/                              # BanBidaDTO, MenuDichVuDTO, HoaDonDTO, ChiTietHoaDonDTO, ThongKeDTOs
    ├── DAL/                              # DBConnection, BanBidaDAL, MenuDichVuDAL, HoaDonDAL (SqlTransaction), ThongKeDAL
    ├── BUS/                              # BanBidaBUS, MenuDichVuBUS, HoaDonBUS, ThongKeBUS
    └── GUI/                              # frmMain, frmThanhToan, frmStatistics, frmQuanLyMenu, Controls/BilliardsCharts
```

---

## 3. Hướng dẫn cài đặt CSDL & chạy ứng dụng

### Yêu cầu môi trường
- **.NET 8.0 SDK** (`net8.0-windows`)
- **Visual Studio 2022** (hoặc .NET CLI)
- **SQL Server / SQL Server Express / LocalDB** (ứng dụng tự động kết nối `.\SQLEXPRESS`, `(localdb)\MSSQLLocalDB` hoặc `.` với CSDL `BilliardsDB`; nếu chưa chạy script CSDL vẫn hỗ trợ chế độ dữ liệu mô phỏng In-Memory để kiểm thử ngay).

### Bước 1: Khởi tạo CSDL SQL Server
Mở **SQL Server Management Studio (SSMS)** và thực thi toàn bộ file [`Database/ScriptDB.sql`](Database/ScriptDB.sql) để tạo CSDL `BilliardsDB` cùng 4 bảng (`BanBida`, `MenuDichVu`, `HoaDon`, `ChiTietHoaDon`) và dữ liệu mẫu.

### Bước 2: Build & Chạy chương trình
Mở `src/BilliardsClub.sln` bằng Visual Studio 2022, đặt `BilliardsClub.GUI` làm Startup Project và nhấn **F5**, hoặc chạy bằng dòng lệnh:

```powershell
dotnet build src/BilliardsClub.sln
dotnet run --project src/GUI/BilliardsClub.GUI.csproj
```

---

## 4. Ảnh chụp màn hình chức năng thực tế

### 4.1. Sơ đồ Bàn Bida trực quan (Trống / Đang chơi kèm đếm giờ / Bảo trì)
![Sơ đồ bàn trực quan](docs/01_so_do_ban.png)

### 4.2. Gọi Đồ uống / Phụ kiện & Hóa đơn bàn đang chơi (Disconnected DataTable)
![Gọi đồ uống và dịch vụ](docs/02_goi_dich_vu.png)

### 4.3. Form Xác nhận Thanh toán & Tính tiền tự động (`SqlTransaction`)
![Xác nhận thanh toán](docs/03_thanh_toan.png)

### 4.4. Báo cáo Cơ cấu Doanh thu (Tiền giờ vs. Dịch vụ) & Hiệu suất khai thác từng bàn
![Báo cáo cơ cấu doanh thu và hiệu suất bàn](docs/04_bao_cao_doanh_thu.png)

### 4.5. Thống kê Top 5 Dịch vụ bán chạy, Khung giờ & Cảnh báo Tồn kho (`TonKho <= 10`)
![Thống kê dịch vụ bán chạy và cảnh báo tồn kho](docs/05_canh_bao_ton_kho.png)
