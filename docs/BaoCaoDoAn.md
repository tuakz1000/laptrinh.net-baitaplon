# BÁO CÁO ĐỒ ÁN
## HỆ THỐNG QUẢN LÝ KHO HÀNG (WinForms + MySQL)

> Tài liệu này dùng làm nội dung chuyển sang file Word theo template của môn học.
> Mã nguồn tương ứng nằm trong thư mục `baitaplon/` và script CSDL trong `SQL/`.

---

# CHƯƠNG 1. GIỚI THIỆU

## 1.1. Lý do chọn đề tài
Nhu cầu quản lý hàng hóa trong kho đòi hỏi theo dõi chính xác số lượng nhập, xuất và tồn kho.
Một hệ thống phần mềm giúp giảm sai sót so với ghi chép thủ công, đồng thời cung cấp báo cáo
nhanh cho người quản lý.

## 1.2. Mục tiêu
- Xây dựng ứng dụng desktop quản lý kho hàng theo mô hình 3 tầng.
- Thực hiện đầy đủ CRUD cho danh mục, đối tác, nhân viên, tài khoản.
- Quản lý phiếu nhập/xuất kho có xác nhận và cập nhật tồn kho bằng transaction.
- Cung cấp báo cáo, thống kê và xuất Excel/PDF.
- Có phân quyền và nhật ký hoạt động cho Admin.

## 1.3. Phạm vi
- Quản lý một kho hàng (không quản lý nhiều chi nhánh).
- Đăng nhập nội bộ, phân quyền theo vai trò: Admin, Quản lý kho, Nhân viên kho.
- Không xử lý hóa đơn thanh toán trực tuyến.

## 1.4. Công nghệ sử dụng
| Thành phần | Công nghệ |
|-----------|-----------|
| Giao diện | WinForms, .NET Framework 4.7.2 |
| Ngôn ngữ | C# |
| CSDL | MySQL (XAMPP), InnoDB |
| Truy cập dữ liệu | MySqlConnector 2.3.7 |
| Mã hóa mật khẩu | BCrypt.Net-Next |
| Xuất báo cáo | ClosedXML (Excel), iTextSharp (PDF) |

## 1.5. Tài khoản mặc định
| Tên đăng nhập | Mật khẩu | Vai trò |
|---|---|---|
| admin | 123456 | Admin |
| quanly | 123456 | Quản lý kho |
| nhanvien | 123456 | Nhân viên kho |

---

# CHƯƠNG 2. MÔ HÌNH HỆ THỐNG

## 2.1. Kiến trúc 3 tầng

```
Người dùng
   │
   ▼
┌───────────────────────────────┐
│ GUI (WinForms Forms)          │  FormDangNhap, FormMain, FormSanPham, ...
├───────────────────────────────┤
│ BUS (Business Logic)          │  SanPhamBUS, PhieuNhapBUS, ...
├───────────────────────────────┤
│ DAL (Data Access)             │  SanPhamDAL, PhieuNhapDAL, ...
├───────────────────────────────┤
│ MySQL (quanlykhohang)         │  Table / View / Stored Procedure
└───────────────────────────────┘
```

- **GUI** chỉ hiển thị và nhận thao tác, không chứa câu SQL.
- **BUS** kiểm tra nghiệp vụ (validation, quy tắc tồn kho, transaction).
- **DAL** thực thi truy vấn, ánh xạ dữ liệu sang Model.

## 2.2. Sơ đồ lớp hướng đối tượng

```
            ┌──────────────┐
            │  «interface» │
            │   IEntity    │
            └──────┬───────┘
                   │ implements
            ┌──────▼───────┐
            │  BaseEntity  │  (abstract)
            │  + Id        │
            │  + DisplayName│
            │  + TrangThai │
            │  + NgayTao   │
            └──────┬───────┘
      ┌────────┬────┴─────┬──────────┬────────────┐
      ▼        ▼          ▼          ▼            ▼
 NhaCungCap KhachHang  SanPham   DanhMuc     DonViTinh
```

```
            ┌─────────────────┐
            │ «interface»     │
            │ IRepository<T>  │
            └────────┬────────┘
                     │
            ┌────────▼────────┐
            │ BaseRepository  │ (abstract, dùng chung Query/Scalar/Execute)
            └────────┬────────┘
      ┌────────┬─────┴─────┬──────────┬────────────┐
      ▼        ▼           ▼          ▼            ▼
 NhaCungCapDAL KhachHangDAL SanPhamDAL DanhMucDAL DonViTinhDAL
```

- **Interface**: `IEntity`, `IRepository<T>`.
- **Kế thừa**: `BaseEntity`, `BaseRepository`.
- **Kết tập**: `PhieuNhap.ChiTietPhieuNhaps`, `PhieuXuat.ChiTietPhieuXuats` (quan hệ has-a).

## 2.3. Sơ đồ use case (mức tổng quát)

```
                    ┌─────────────────────────────┐
                    │       HỆ THỐNG KHO          │
                    │                             │
  Admin ───────────►│ Đăng nhập                   │
  Quản lý kho ─────►│ Quản lý sản phẩm/danh mục   │
  Nhân viên kho ───►│ Quản lý NCC/khách hàng      │
                    │ Lập phiếu nhập/xuất         │
                    │ Xác nhận / hủy phiếu        │
                    │ Xem tồn kho & lịch sử       │
                    │ Báo cáo, xuất Excel/PDF     │
  Admin ───────────►│ Quản lý nhân viên/tài khoản │
  Admin ───────────►│ Xem nhật ký & hiệu năng     │
                    └─────────────────────────────┘
```

## 2.4. Mô hình dữ liệu

### Bảng chính
| Bảng | Ý nghĩa |
|------|---------|
| VaiTro, Quyen, PhanQuyen | Phân quyền |
| TaiKhoan | Tài khoản đăng nhập |
| NhanVien | Nhân viên |
| DanhMuc, DonViTinh | Danh mục sản phẩm |
| SanPham | Sản phẩm và tồn kho |
| NhaCungCap, KhachHang | Đối tác |
| PhieuNhap, ChiTietPhieuNhap | Phiếu nhập và chi tiết |
| PhieuXuat, ChiTietPhieuXuat | Phiếu xuất và chi tiết |
| LichSuTonKho | Lịch sử biến động tồn kho |
| NhatKyHoatDong | Nhật ký người dùng (Admin) |

### View (truy vấn trong CSDL)
- `v_TonKhoSanPham`: tồn kho kèm danh mục, ĐVT, tình trạng.
- `v_PhieuNhapTongHop`, `v_PhieuXuatTongHop`: phiếu kèm tên đối tác, người tạo.

### Stored Procedure (truy vấn trong Procedure)
- `sp_GhiNhatKy`: ghi log hoạt động.
- `sp_LayNhatKy`: lọc nhật ký theo ngày/từ khóa.
- `sp_LayTonKho`: lấy tồn kho từ view.
- `sp_ThongKeNhapXuatTheoThang`: thống kê 12 tháng.

## 2.5. Luồng nghiệp vụ chính

### Xác nhận phiếu nhập
1. Người dùng chọn phiếu nháp → bấm **Xác nhận**.
2. BUS kiểm tra trạng thái phiếu.
3. DAL mở transaction, khóa dòng sản phẩm (`FOR UPDATE`).
4. Cộng `SoLuongTon`, ghi `LichSuTonKho`.
5. Cập nhật trạng thái phiếu = 1, commit.

### Xác nhận phiếu xuất
1. Kiểm tra tồn kho trước khi xác nhận (không cho xuất vượt tồn).
2. Transaction khóa dòng, trừ tồn, ghi lịch sử.
3. Commit hoặc rollback nếu lỗi.

## 2.6. Phân quyền
| Quyền | Admin | Quản lý kho | Nhân viên kho |
|-------|:---:|:---:|:---:|
| Quản lý tài khoản | ✔ |  |  |
| Quản lý nhân viên | ✔ | ✔ |  |
| Xem nhật ký | ✔ |  |  |
| Quản lý sản phẩm | ✔ | ✔ | ✔ |
| Lập/xác nhận phiếu | ✔ | ✔ | Tạo phiếu |
| Báo cáo | ✔ | ✔ |  |

---

# CHƯƠNG 3. CÀI ĐẶT – KIỂM THỬ

## 3.1. Cấu trúc mã nguồn
```
baitaplon/
├── Models/        # IEntity, BaseEntity, các entity
├── DAL/           # IRepository, BaseRepository, các DAL
├── BUS/           # Nghiệp vụ
├── GUI/           # 17+ form WinForms
├── Helpers/       # MessageHelper, UIHelper, AppLogger
├── DatabaseConfig.cs
└── SQL/
    ├── create_database.sql
    ├── fix_encoding.sql
    └── update_oop_logging.sql
```

## 3.2. Cài đặt
1. Cài XAMPP, bật MySQL (port 3306).
2. Chạy `SQL/create_database.sql` (đã bao gồm view + procedure + bảng nhật ký).
3. Mở `baitaplon.sln` bằng Visual Studio, build và chạy.
4. Đăng nhập bằng `admin / 123456`.

## 3.3. Kết quả kiểm thử
| Chức năng | Kết quả |
|-----------|---------|
| Đăng nhập đúng/sai | Hiển thị thông báo, ghi nhật ký |
| CRUD sản phẩm, NCC, khách hàng | Thêm/sửa/xóa mềm thành công |
| Tạo phiếu nhập, xác nhận | Tồn kho tăng, có lịch sử |
| Tạo phiếu xuất vượt tồn | Bị chặn kèm thông báo |
| Báo cáo tháng | Lấy dữ liệu từ stored procedure |
| Xuất Excel/PDF | File tạo thành công |
| Nhật ký + hiệu năng | Hiển thị log, ms xử lý, lọc theo ngày |

## 3.4. Bảng phân công
| Thành viên | Nội dung | Sản phẩm |
|-----------|----------|----------|
| Thành viên 1 | Thiết kế CSDL, DAL, stored procedure | `SQL/`, `DAL/` |
| Thành viên 2 | Nghiệp vụ, model, phân quyền | `BUS/`, `Models/` |
| Thành viên 3 | Giao diện, báo cáo, nhật ký | `GUI/`, `Helpers/` |
| Cả nhóm | Kiểm thử, viết báo cáo | Tài liệu, README |

## 3.5. Hướng phát triển
- Quản lý nhiều kho, nhiều chi nhánh.
- Quét mã vạch/QR khi nhập xuất.
- Sao lưu tự động và phân tích hiệu năng nâng cao.
- Xuất báo cáo theo mẫu Word/PDF tùy chỉnh.
