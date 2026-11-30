# Quản Lý Kho Hàng - Warehouse Management System

Ứng dụng WinForms (.NET Framework 4.7.2) quản lý kho hàng với MySQL database.
Kiến trúc 3 tầng GUI → BUS → DAL → MySQL, có phân quyền, transaction khi xác nhận phiếu,
nhật ký người dùng và xuất báo cáo PDF/Excel.

## 📋 Tính năng chính

- **Đăng nhập & Phân quyền**: Tài khoản, vai trò, quyền hạn (Admin, Quản lý kho, Nhân viên kho)
- **Quản lý Danh mục**: Sản phẩm, Danh mục, Đơn vị tính
- **Quản lý Đối tác**: Nhà cung cấp, Khách hàng
- **Nhập/Xuất kho**: Tạo phiếu nháp, xác nhận (cập nhật tồn kho trong transaction), hủy phiếu
- **Tồn kho & Lịch sử**: Tồn kho thực tế, lịch sử biến động theo từng phiếu
- **Báo cáo & Thống kê**: KPI, biểu đồ nhập/xuất theo tháng, Top sản phẩm tồn, xuất Excel/PDF
- **Bảo mật**: Mật khẩu hash BCrypt, connection string tách riêng ở `DatabaseConfig.cs`
- **Admin**: Nhật ký người dùng, **lịch sử đăng nhập**, **đọc file log**, **hiệu năng nghiệp vụ**

## 🛠️ Yêu cầu hệ thống

| Thành phần | Phiên bản |
|-----------|-----------|
| Windows | 10/11 |
| .NET Framework | 4.7.2+ |
| Visual Studio | 2019/2022 (để mở Designer) |
| MySQL | 8.0 / MariaDB (XAMPP) |
| SAP Crystal Reports | Tùy chọn, chỉ cần cho nút **Crystal** (xem `docs/CrystalReports.md`) |

## 🚀 Hướng dẫn cài đặt

### 1. Cài đặt MySQL (XAMPP)
```text
Tải XAMPP: https://www.apachefriends.org/download.html
MySQL chạy port 3306, user root, mật khẩu rỗng
```

### 2. Tạo database
- **Cài mới:** Nhập [SQL/create_database.sql](SQL/create_database.sql) bằng tab **Import** của phpMyAdmin. Script tạo database `quanlykhohang`, dữ liệu mẫu và các đối tượng nhật ký.
- **Đã có database:** Sao lưu trước khi cập nhật. Nếu thiếu bảng hoặc quyền nhật ký, nhập [SQL/update_oop_logging.sql](SQL/update_oop_logging.sql). Không chạy lại script tạo dữ liệu mẫu.

### 3. Mở project
```text
Mở baitaplon.sln bằng Visual Studio 2019/2022 → Build Solution → F5
Tài khoản: admin / 123456
```

Nếu build bằng dòng lệnh:
```bash
dotnet build baitaplon.sln -c Release -p:GenerateResourceMSBuildArchitecture=x64 -p:GenerateResourceMSBuildRuntime=CurrentRuntime
```

### 4. Cấu hình kết nối (nếu khác mặc định)
Sửa `baitaplon/DatabaseConfig.cs`:
```csharp
public const string Server = "localhost";
public const int Port = 3306;
public const string Database = "quanlykhohang";
public const string User = "root";
public const string Password = "";
```

## 🔑 Tài khoản mặc định

| Username | Password | Vai trò |
|----------|----------|---------|
| admin | 123456 | Quản trị hệ thống (có quyền `XEM_NHAT_KY`) |
| quanly | 123456 | Quản lý kho |
| nhanvien | 123456 | Nhân viên kho |

## 🧭 Màn hình Admin: nhật ký, log, hiệu năng

Mở từ sidebar **📜 Nhật ký**, hoặc nút **📜 Nhật ký hệ thống** trong trang **🔑 Tài khoản** (chỉ hiện với tài khoản có quyền).

| Thành phần | Ý nghĩa |
|-----------|---------|
| Bộ lọc ngày + từ khóa | Lọc theo `ThoiGian`, `HanhDong`, `DoiTuong`, `TenDangNhap`, `ChiTiet` |
| **Người dùng** | Chọn một tài khoản để xem log sử dụng của riêng người đó |
| **Chỉ xem lịch sử đăng nhập** | Chỉ hiện các lần đăng nhập (thành công/thất bại), kèm thời gian xử lý |
| **📄 Đọc log file** | Đọc `bin/<config>/logs/log-yyyyMMdd.txt`, lọc theo user và khoảng ngày, lưu ra `.txt` |
| Bảng hiệu năng | Theo thao tác: số lần, TB, nhanh nhất, chậm nhất, số lỗi (ms) |
| **📥 Xuất Excel** | Xuất cả bảng nhật ký và bảng hiệu năng |

## 📁 Cấu trúc project

```
baitaplon/
├── DatabaseConfig.cs            # Cấu hình DB (tách riêng)
├── Models/                      # Thực thể + interface
│   ├── IEntity.cs, Interfaces.cs (IAuditable, IDoiTac, IPhieuChungTu)
│   ├── BaseEntity.cs            # lớp cơ sở (abstract)
│   └── NhaCungCap, KhachHang, SanPham, DanhMuc, DonViTinh, NhanVien, TaiKhoan, ...
├── DAL/                         # Tầng dữ liệu
│   ├── IRepository.cs, BaseRepository.cs
│   └── *DAL.cs (kể cả NhatKyHoatDongDAL)
├── BUS/                         # Tầng nghiệp vụ
│   ├── IServices.cs             # IAuthService, INhatKyService, IThongKeService, IPhieuChungTuBUS
│   └── *BUS.cs
├── Reports/                     # Xuất báo cáo
│   ├── IReportRenderer.cs       # hợp đồng bộ xuất
│   ├── PdfReportRenderer.cs     # PDF (iTextSharp)
│   ├── CrystalReportBridge.cs   # Crystal Reports qua reflection
│   ├── BaoCaoData.cs            # dữ liệu báo cáo trung lập
│   └── Crystal/BaoCao.xsd       # schema nguồn dữ liệu cho Crystal
├── GUI/                         # 18+ form WinForms
│   ├── FormDangNhap, FormMain, FormDashboard
│   ├── FormSanPham, FormDanhMuc, FormDonViTinh
│   ├── FormNhaCungCap, FormKhachHang
│   ├── FormNhapKho, FormXuatKho, FormTonKho
│   ├── FormBaoCao, FormNhanVien, FormTaiKhoanManager
│   ├── FormNhatKy                # nhật ký + hiệu năng (chỉ Admin)
│   └── FormXemLog                # đọc file log theo user
├── Helpers/                     # MessageHelper, UIHelper, FormatHelper, AppLogger
└── SQL/
    ├── create_database.sql      # schema + dữ liệu mẫu
    ├── update_oop_logging.sql   # nhật ký, view, stored procedure
    └── fix_encoding.sql
```

## 🧩 Đáp ứng yêu cầu đồ án

### Hướng đối tượng

| Yêu cầu | Cài đặt trong code |
|---------|--------------------|
| Interface (10) | `IEntity`, `IAuditable`, `IDoiTac`, `IPhieuChungTu`, `IRepository<T>`, `IAuthService`, `INhatKyService`, `IThongKeService`, `IPhieuChungTuBUS`, `IReportRenderer` |
| Kế thừa | `BaseEntity` (abstract) → NhaCungCap, KhachHang, SanPham, DanhMuc, DonViTinh, **NhanVien**, **TaiKhoan**; `BaseRepository` (abstract) → các DAL |
| Kết tập (has-a) | `PhieuNhap.ChiTietPhieuNhaps`, `PhieuXuat.ChiTietPhieuXuats`, `TaiKhoan.NhanVien`, `TaiKhoan.VaiTro`, `SanPham.DanhMuc`, `SanPham.DonViTinh`, `PhieuNhap.NhaCungCap`, `PhieuXuat.KhachHang` |
| Đa hình | `IPhieuChungTuBUS` do `PhieuNhapBUS`/`PhieuXuatBUS` cùng hiện thực; `IReportRenderer` do `PdfReportRenderer`/Crystal hiện thực |
| Đóng gói | Thuộc tính trong Models, BUS kiểm tra nghiệp vụ, GUI không chứa SQL |

### Chức năng & CSDL

| Yêu cầu | Cài đặt trong code |
|---------|--------------------|
| CRUD đầy đủ | Thêm/Sửa/Xem/Xóa mềm cho Sản phẩm, Danh mục, ĐVT, NCC, Khách hàng, Nhân viên, Tài khoản; phiếu nhập/xuất có Tạo/Sửa/Xác nhận/Hủy |
| Transaction | Xác nhận/Hủy phiếu dùng `BEGIN/COMMIT/ROLLBACK` + khóa dòng `FOR UPDATE`; chặn xuất vượt tồn |
| Truy vấn trong form | Lọc/tìm kiếm trên DataGridView ở từng form, khoảng ngày lấy mặc định từ dữ liệu thật trong DB |
| Truy vấn trong CSDL (View) | `v_TonKhoSanPham`, `v_PhieuNhapTongHop`, `v_PhieuXuatTongHop` |
| Truy vấn trong Procedure | `sp_GhiNhatKy`, `sp_LayNhatKy`, `sp_LayTonKho`, `sp_ThongKeNhapXuatTheoThang` |
| Báo cáo | `FormBaoCao` (biểu đồ + bảng), `FormTonKho`, `FormNhatKy`; xuất Excel (ClosedXML) và PDF (`IReportRenderer`) |
| Crystal Reports | Nút **💠 Crystal** + `CrystalReportBridge` (reflection, tự nạp SAP runtime) + `Reports/Crystal/BaoCao.xsd`; cần tạo `template.rpt` theo `docs/CrystalReports.md` |
| Kiến trúc 3 tầng | GUI → BUS → DAL → MySQL |

### Admin

| Yêu cầu | Cài đặt |
|---------|---------|
| Nhật ký người dùng | Bảng `NhatKyHoatDong` (ghi qua `sp_GhiNhatKy`), quyền `XEM_NHAT_KY`, `FormNhatKy` |
| Lịch sử đăng nhập | Bản ghi `HanhDong='Đăng nhập'` với `KetQua` THANH_CONG/THAT_BAI, có `MaTK`; lọc bằng checkbox trong `FormNhatKy` |
| Log sử dụng | File `bin/<config>/logs/log-yyyyMMdd.txt` + `FormXemLog` đọc/lọc theo user; ghi DB và file cùng lúc qua `Helpers/AppLogger.cs` |
| Hiệu năng nghiệp vụ | `Stopwatch` đo từng thao tác → `ThoiGianXuLyMs`; bảng thống kê TB/nhanh nhất/chậm nhất/số lỗi |
| Phân quyền | `XEM_NHAT_KY` chỉ gán cho vai trò Admin; kiểm tra lại ở BUS và GUI |

### Bảng phân công (gợi ý)

| Thành viên | Phụ trách | File chính |
|-----------|-----------|------------|
| Thành viên 1 | Tầng dữ liệu + SQL | `DAL/`, `SQL/` |
| Thành viên 2 | Nghiệp vụ, interface, model | `BUS/`, `Models/` |
| Thành viên 3 | Giao diện, báo cáo, nhật ký | `GUI/`, `Reports/`, `Helpers/` |
| Cả nhóm | Kiểm thử, viết báo cáo Word | `README.md`, `docs/` |

## ⚡ Các lưu ý quan trọng

1. **Transaction**: Xác nhận/Hủy phiếu nhập/xuất dùng MySQL Transaction (ACID)
2. **Kiểm tra tồn kho**: Không cho xuất vượt tồn kho hiện tại (row-level lock trong transaction)
3. **Mật khẩu**: Hash BCrypt, không lưu plain text
4. **Config DB**: Tách riêng trong `DatabaseConfig.cs`, không hardcode rải rác
5. **Visual Studio Designer**: Các form đều có `.Designer.cs`; riêng `FormXemLog` dựng bằng code nên không mở Designer
6. **Nhật ký**: bảng `NhatKyHoatDong` chỉ ghi thêm; bộ lọc ngày mặc định 30 ngày gần nhất

## 📦 Thư viện NuGet sử dụng

- `MySqlConnector` 2.3.7
- `BCrypt.Net-Next` 4.0.3
- `ClosedXML` 0.102.3 (Xuất Excel)
- `iTextSharp` 5.5.13.4 (Xuất PDF)
- `BouncyCastle.Cryptography` 2.4.0 (iTextSharp cần khi đóng file PDF)
- `System.IO.Packaging` 8.0.0
- `DocumentFormat.OpenXml` 3.0.2

## 🐛 Xử lý sự cố thường gặp

| Lỗi | Giải pháp |
|-----|-----------|
| "Không thể kết nối database" | Kiểm tra MySQL đang chạy, port 3306, thông tin trong `DatabaseConfig.cs` |
| Build error GenerateResource | Thêm `-p:GenerateResourceMSBuildArchitecture=x64 -p:GenerateResourceMSBuildRuntime=CurrentRuntime` |
| Designer không mở | Cài workload ".NET desktop development" trong Visual Studio |
| "Could not load file or assembly 'BouncyCastle.Cryptography'" | Thiếu DLL trong `bin`; kiểm tra reference `..\packages\BouncyCastle.Cryptography.2.4.0` |
| Không thấy menu **Nhật ký** | Tài khoản không có quyền `XEM_NHAT_KY` hoặc đang chạy bản exe cũ |
| Bấm Crystal báo thiếu runtime/mẫu | Cài SAP Crystal Reports runtime và thêm `Reports/Crystal/template.rpt` theo `docs/CrystalReports.md` |
| `bin\Debug\baitaplon.exe` bị khóa khi build | Đóng ứng dụng đang chạy rồi build lại |

## 🧪 Kiểm tra nhanh

```powershell
# Build Release rồi chạy self-check nhật ký (quyền + control của FormNhatKy)
powershell -NoProfile -ExecutionPolicy Bypass -File docs/Test-NhatKy.ps1
```

## 📄 Giấy phép

Dự án bài tập lớn - Môn Lập trình .NET

---

**Lưu ý**: Mật khẩu mặc định là `123456`. Nên đổi ngay sau khi đăng nhập lần đầu (trang Tài khoản → Đặt lại mật khẩu).
