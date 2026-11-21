-- ============================================================
-- QUẢN LÝ KHO HÀNG - DATABASE SCHEMA
-- Database: quanlykhohang
-- MySQL 8 / MariaDB (XAMPP)
-- ============================================================

CREATE DATABASE IF NOT EXISTS `quanlykhohang` 
    CHARACTER SET utf8mb4 
    COLLATE utf8mb4_general_ci;

USE `quanlykhohang`;

-- ============================================================
-- 1. BẢNG VAI TRÒ (Roles)
-- ============================================================
CREATE TABLE IF NOT EXISTS `VaiTro` (
    `MaVaiTro` INT AUTO_INCREMENT PRIMARY KEY,
    `TenVaiTro` VARCHAR(50) NOT NULL UNIQUE,
    `MoTa` VARCHAR(255),
    `NgayTao` DATETIME DEFAULT CURRENT_TIMESTAMP
) ENGINE=InnoDB;

-- ============================================================
-- 2. BẢNG NHÂN VIÊN (Employees)
-- ============================================================
CREATE TABLE IF NOT EXISTS `NhanVien` (
    `MaNV` INT AUTO_INCREMENT PRIMARY KEY,
    `HoTen` VARCHAR(100) NOT NULL,
    `GioiTinh` VARCHAR(10),
    `NgaySinh` DATE,
    `SoDienThoai` VARCHAR(20),
    `Email` VARCHAR(100),
    `DiaChi` VARCHAR(255),
    `ChucVu` VARCHAR(50),
    `TrangThai` TINYINT DEFAULT 1 COMMENT '1=Đang làm, 0=Nghỉ việc',
    `NgayTao` DATETIME DEFAULT CURRENT_TIMESTAMP,
    `NgayCapNhat` DATETIME DEFAULT CURRENT_TIMESTAMP ON UPDATE CURRENT_TIMESTAMP
) ENGINE=InnoDB;

-- ============================================================
-- 3. BẢNG TÀI KHOẢN (Accounts)
-- ============================================================
CREATE TABLE IF NOT EXISTS `TaiKhoan` (
    `MaTK` INT AUTO_INCREMENT PRIMARY KEY,
    `TenDangNhap` VARCHAR(50) NOT NULL UNIQUE,
    `MatKhau` VARCHAR(255) NOT NULL COMMENT 'BCrypt hash',
    `MaNV` INT,
    `MaVaiTro` INT NOT NULL,
    `TrangThai` TINYINT DEFAULT 1 COMMENT '1=Hoạt động, 0=Khóa',
    `NgayTao` DATETIME DEFAULT CURRENT_TIMESTAMP,
    `NgayCapNhat` DATETIME DEFAULT CURRENT_TIMESTAMP ON UPDATE CURRENT_TIMESTAMP,
    FOREIGN KEY (`MaNV`) REFERENCES `NhanVien`(`MaNV`) ON UPDATE CASCADE,
    FOREIGN KEY (`MaVaiTro`) REFERENCES `VaiTro`(`MaVaiTro`) ON UPDATE CASCADE
) ENGINE=InnoDB;

-- ============================================================
-- 4. BẢNG QUYỀN (Permissions)
-- ============================================================
CREATE TABLE IF NOT EXISTS `Quyen` (
    `MaQuyen` INT AUTO_INCREMENT PRIMARY KEY,
    `TenQuyen` VARCHAR(100) NOT NULL UNIQUE,
    `MoTa` VARCHAR(255),
    `NhomQuyen` VARCHAR(50)
) ENGINE=InnoDB;

-- ============================================================
-- 5. BẢNG PHÂN QUYỀN (Role-Permission mapping)
-- ============================================================
CREATE TABLE IF NOT EXISTS `PhanQuyen` (
    `MaVaiTro` INT NOT NULL,
    `MaQuyen` INT NOT NULL,
    PRIMARY KEY (`MaVaiTro`, `MaQuyen`),
    FOREIGN KEY (`MaVaiTro`) REFERENCES `VaiTro`(`MaVaiTro`) ON DELETE CASCADE ON UPDATE CASCADE,
    FOREIGN KEY (`MaQuyen`) REFERENCES `Quyen`(`MaQuyen`) ON DELETE CASCADE ON UPDATE CASCADE
) ENGINE=InnoDB;

-- ============================================================
-- 6. BẢNG DANH MỤC (Categories)
-- ============================================================
CREATE TABLE IF NOT EXISTS `DanhMuc` (
    `MaDanhMuc` INT AUTO_INCREMENT PRIMARY KEY,
    `TenDanhMuc` VARCHAR(100) NOT NULL UNIQUE,
    `MoTa` VARCHAR(255),
    `TrangThai` TINYINT DEFAULT 1 COMMENT '1=Hoạt động, 0=Ẩn',
    `NgayTao` DATETIME DEFAULT CURRENT_TIMESTAMP
) ENGINE=InnoDB;

-- ============================================================
-- 7. BẢNG ĐƠN VỊ TÍNH (Units)
-- ============================================================
CREATE TABLE IF NOT EXISTS `DonViTinh` (
    `MaDVT` INT AUTO_INCREMENT PRIMARY KEY,
    `TenDVT` VARCHAR(50) NOT NULL UNIQUE,
    `MoTa` VARCHAR(255),
    `TrangThai` TINYINT DEFAULT 1
) ENGINE=InnoDB;

-- ============================================================
-- 8. BẢNG SẢN PHẨM (Products)
-- ============================================================
CREATE TABLE IF NOT EXISTS `SanPham` (
    `MaSP` INT AUTO_INCREMENT PRIMARY KEY,
    `MaSPCode` VARCHAR(50) NOT NULL UNIQUE COMMENT 'Mã sản phẩm hiển thị (SP001...)',
    `TenSP` VARCHAR(200) NOT NULL,
    `MaDanhMuc` INT,
    `MaDVT` INT,
    `GiaNhap` DECIMAL(18,2) DEFAULT 0,
    `GiaBan` DECIMAL(18,2) DEFAULT 0,
    `SoLuongTon` INT DEFAULT 0,
    `TonToiThieu` INT DEFAULT 10 COMMENT 'Mức tồn kho tối thiểu',
    `HinhAnh` VARCHAR(500) COMMENT 'Đường dẫn file ảnh',
    `MoTa` TEXT,
    `TrangThai` TINYINT DEFAULT 1 COMMENT '1=Đang KD, 0=Ngừng KD',
    `NgayTao` DATETIME DEFAULT CURRENT_TIMESTAMP,
    `NgayCapNhat` DATETIME DEFAULT CURRENT_TIMESTAMP ON UPDATE CURRENT_TIMESTAMP,
    FOREIGN KEY (`MaDanhMuc`) REFERENCES `DanhMuc`(`MaDanhMuc`) ON UPDATE CASCADE,
    FOREIGN KEY (`MaDVT`) REFERENCES `DonViTinh`(`MaDVT`) ON UPDATE CASCADE,
    INDEX `idx_sp_tensp` (`TenSP`),
    INDEX `idx_sp_danhmuc` (`MaDanhMuc`),
    INDEX `idx_sp_trangthai` (`TrangThai`)
) ENGINE=InnoDB;

-- ============================================================
-- 9. BẢNG NHÀ CUNG CẤP (Suppliers)
-- ============================================================
CREATE TABLE IF NOT EXISTS `NhaCungCap` (
    `MaNCC` INT AUTO_INCREMENT PRIMARY KEY,
    `TenNCC` VARCHAR(200) NOT NULL,
    `NguoiLienHe` VARCHAR(100),
    `SoDienThoai` VARCHAR(20),
    `Email` VARCHAR(100),
    `DiaChi` VARCHAR(255),
    `MoTa` TEXT,
    `TrangThai` TINYINT DEFAULT 1 COMMENT '1=Hoạt động, 0=Ngừng',
    `NgayTao` DATETIME DEFAULT CURRENT_TIMESTAMP,
    `NgayCapNhat` DATETIME DEFAULT CURRENT_TIMESTAMP ON UPDATE CURRENT_TIMESTAMP
) ENGINE=InnoDB;

-- ============================================================
-- 10. BẢNG KHÁCH HÀNG (Customers)
-- ============================================================
CREATE TABLE IF NOT EXISTS `KhachHang` (
    `MaKH` INT AUTO_INCREMENT PRIMARY KEY,
    `TenKH` VARCHAR(200) NOT NULL,
    `SoDienThoai` VARCHAR(20),
    `Email` VARCHAR(100),
    `DiaChi` VARCHAR(255),
    `MoTa` TEXT,
    `TrangThai` TINYINT DEFAULT 1,
    `NgayTao` DATETIME DEFAULT CURRENT_TIMESTAMP,
    `NgayCapNhat` DATETIME DEFAULT CURRENT_TIMESTAMP ON UPDATE CURRENT_TIMESTAMP
) ENGINE=InnoDB;

-- ============================================================
-- 11. BẢNG PHIẾU NHẬP KHO (Import Receipts)
-- ============================================================
CREATE TABLE IF NOT EXISTS `PhieuNhap` (
    `MaPhieuNhap` INT AUTO_INCREMENT PRIMARY KEY,
    `MaPhieuNhapCode` VARCHAR(50) NOT NULL UNIQUE COMMENT 'PN-20241001-001',
    `MaNCC` INT,
    `MaTK` INT COMMENT 'Người tạo phiếu',
    `NgayNhap` DATETIME DEFAULT CURRENT_TIMESTAMP,
    `TongTien` DECIMAL(18,2) DEFAULT 0,
    `GhiChu` TEXT,
    `TrangThai` TINYINT DEFAULT 0 COMMENT '0=Nháp, 1=Đã xác nhận, 2=Đã hủy',
    `NgayXacNhan` DATETIME,
    `NguoiXacNhan` INT COMMENT 'MaTK người xác nhận',
    `NgayTao` DATETIME DEFAULT CURRENT_TIMESTAMP,
    `NgayCapNhat` DATETIME DEFAULT CURRENT_TIMESTAMP ON UPDATE CURRENT_TIMESTAMP,
    FOREIGN KEY (`MaNCC`) REFERENCES `NhaCungCap`(`MaNCC`) ON UPDATE CASCADE,
    FOREIGN KEY (`MaTK`) REFERENCES `TaiKhoan`(`MaTK`) ON UPDATE CASCADE,
    FOREIGN KEY (`NguoiXacNhan`) REFERENCES `TaiKhoan`(`MaTK`) ON UPDATE CASCADE,
    INDEX `idx_pn_ngaynhap` (`NgayNhap`),
    INDEX `idx_pn_trangthai` (`TrangThai`),
    INDEX `idx_pn_ncc` (`MaNCC`)
) ENGINE=InnoDB;

-- ============================================================
-- 12. BẢNG CHI TIẾT PHIẾU NHẬP (Import Receipt Details)
-- ============================================================
CREATE TABLE IF NOT EXISTS `ChiTietPhieuNhap` (
    `MaCTPN` INT AUTO_INCREMENT PRIMARY KEY,
    `MaPhieuNhap` INT NOT NULL,
    `MaSP` INT NOT NULL,
    `SoLuong` INT NOT NULL,
    `DonGia` DECIMAL(18,2) NOT NULL,
    `ThanhTien` DECIMAL(18,2) NOT NULL,
    FOREIGN KEY (`MaPhieuNhap`) REFERENCES `PhieuNhap`(`MaPhieuNhap`) ON DELETE CASCADE ON UPDATE CASCADE,
    FOREIGN KEY (`MaSP`) REFERENCES `SanPham`(`MaSP`) ON UPDATE CASCADE,
    INDEX `idx_ctpn_phieu` (`MaPhieuNhap`),
    INDEX `idx_ctpn_sp` (`MaSP`)
) ENGINE=InnoDB;

-- ============================================================
-- 13. BẢNG PHIẾU XUẤT KHO (Export Receipts)
-- ============================================================
CREATE TABLE IF NOT EXISTS `PhieuXuat` (
    `MaPhieuXuat` INT AUTO_INCREMENT PRIMARY KEY,
    `MaPhieuXuatCode` VARCHAR(50) NOT NULL UNIQUE COMMENT 'PX-20241001-001',
    `MaKH` INT,
    `MaTK` INT COMMENT 'Người tạo phiếu',
    `NgayXuat` DATETIME DEFAULT CURRENT_TIMESTAMP,
    `TongTien` DECIMAL(18,2) DEFAULT 0,
    `GhiChu` TEXT,
    `TrangThai` TINYINT DEFAULT 0 COMMENT '0=Nháp, 1=Đã xác nhận, 2=Đã hủy',
    `NgayXacNhan` DATETIME,
    `NguoiXacNhan` INT COMMENT 'MaTK người xác nhận',
    `NgayTao` DATETIME DEFAULT CURRENT_TIMESTAMP,
    `NgayCapNhat` DATETIME DEFAULT CURRENT_TIMESTAMP ON UPDATE CURRENT_TIMESTAMP,
    FOREIGN KEY (`MaKH`) REFERENCES `KhachHang`(`MaKH`) ON UPDATE CASCADE,
    FOREIGN KEY (`MaTK`) REFERENCES `TaiKhoan`(`MaTK`) ON UPDATE CASCADE,
    FOREIGN KEY (`NguoiXacNhan`) REFERENCES `TaiKhoan`(`MaTK`) ON UPDATE CASCADE,
    INDEX `idx_px_ngayxuat` (`NgayXuat`),
    INDEX `idx_px_trangthai` (`TrangThai`),
    INDEX `idx_px_kh` (`MaKH`)
) ENGINE=InnoDB;

-- ============================================================
-- 14. BẢNG CHI TIẾT PHIẾU XUẤT (Export Receipt Details)
-- ============================================================
CREATE TABLE IF NOT EXISTS `ChiTietPhieuXuat` (
    `MaCTPX` INT AUTO_INCREMENT PRIMARY KEY,
    `MaPhieuXuat` INT NOT NULL,
    `MaSP` INT NOT NULL,
    `SoLuong` INT NOT NULL,
    `DonGia` DECIMAL(18,2) NOT NULL,
    `ThanhTien` DECIMAL(18,2) NOT NULL,
    FOREIGN KEY (`MaPhieuXuat`) REFERENCES `PhieuXuat`(`MaPhieuXuat`) ON DELETE CASCADE ON UPDATE CASCADE,
    FOREIGN KEY (`MaSP`) REFERENCES `SanPham`(`MaSP`) ON UPDATE CASCADE,
    INDEX `idx_ctpx_phieu` (`MaPhieuXuat`),
    INDEX `idx_ctpx_sp` (`MaSP`)
) ENGINE=InnoDB;

-- ============================================================
-- 15. BẢNG LỊCH SỬ TỒN KHO (Inventory History / Stock Movement)
-- ============================================================
CREATE TABLE IF NOT EXISTS `LichSuTonKho` (
    `MaLichSu` INT AUTO_INCREMENT PRIMARY KEY,
    `MaSP` INT NOT NULL,
    `LoaiGiaoDich` VARCHAR(20) NOT NULL COMMENT 'NHAP, XUAT, HUY_NHAP, HUY_XUAT, DIEU_CHINH',
    `SoLuongThayDoi` INT NOT NULL COMMENT 'Dương=tăng, Âm=giảm',
    `TonSauGiaoDich` INT NOT NULL,
    `MaPhieuNhap` INT,
    `MaPhieuXuat` INT,
    `MaTK` INT COMMENT 'Người thực hiện',
    `GhiChu` VARCHAR(500),
    `NgayTao` DATETIME DEFAULT CURRENT_TIMESTAMP,
    FOREIGN KEY (`MaSP`) REFERENCES `SanPham`(`MaSP`) ON UPDATE CASCADE,
    FOREIGN KEY (`MaPhieuNhap`) REFERENCES `PhieuNhap`(`MaPhieuNhap`) ON UPDATE CASCADE,
    FOREIGN KEY (`MaPhieuXuat`) REFERENCES `PhieuXuat`(`MaPhieuXuat`) ON UPDATE CASCADE,
    FOREIGN KEY (`MaTK`) REFERENCES `TaiKhoan`(`MaTK`) ON UPDATE CASCADE,
    INDEX `idx_lstk_sp` (`MaSP`),
    INDEX `idx_lstk_ngay` (`NgayTao`),
    INDEX `idx_lstk_loai` (`LoaiGiaoDich`)
) ENGINE=InnoDB;

-- ============================================================
-- DỮ LIỆU MẪU (Sample Data)
-- ============================================================

-- Vai trò
INSERT INTO `VaiTro` (`TenVaiTro`, `MoTa`) VALUES
('Admin', 'Quản trị hệ thống - Toàn quyền'),
('QuanLyKho', 'Quản lý kho - Quản lý nhập xuất, báo cáo'),
('NhanVienKho', 'Nhân viên kho - Nhập xuất hàng hóa');

-- Quyền
INSERT INTO `Quyen` (`TenQuyen`, `MoTa`, `NhomQuyen`) VALUES
('XEM_DASHBOARD', 'Xem tổng quan dashboard', 'Dashboard'),
('QUAN_LY_TAI_KHOAN', 'Quản lý tài khoản người dùng', 'Hệ thống'),
('QUAN_LY_NHAN_VIEN', 'Quản lý thông tin nhân viên', 'Hệ thống'),
('QUAN_LY_VAI_TRO', 'Quản lý vai trò và phân quyền', 'Hệ thống'),
('QUAN_LY_SAN_PHAM', 'Quản lý sản phẩm', 'Hàng hóa'),
('QUAN_LY_DANH_MUC', 'Quản lý danh mục sản phẩm', 'Hàng hóa'),
('QUAN_LY_DON_VI', 'Quản lý đơn vị tính', 'Hàng hóa'),
('QUAN_LY_NCC', 'Quản lý nhà cung cấp', 'Đối tác'),
('QUAN_LY_KHACH_HANG', 'Quản lý khách hàng', 'Đối tác'),
('TAO_PHIEU_NHAP', 'Tạo phiếu nhập kho', 'Nhập kho'),
('XAC_NHAN_PHIEU_NHAP', 'Xác nhận phiếu nhập kho', 'Nhập kho'),
('HUY_PHIEU_NHAP', 'Hủy phiếu nhập kho', 'Nhập kho'),
('XEM_PHIEU_NHAP', 'Xem danh sách phiếu nhập', 'Nhập kho'),
('TAO_PHIEU_XUAT', 'Tạo phiếu xuất kho', 'Xuất kho'),
('XAC_NHAN_PHIEU_XUAT', 'Xác nhận phiếu xuất kho', 'Xuất kho'),
('HUY_PHIEU_XUAT', 'Hủy phiếu xuất kho', 'Xuất kho'),
('XEM_PHIEU_XUAT', 'Xem danh sách phiếu xuất', 'Xuất kho'),
('XEM_TON_KHO', 'Xem tồn kho', 'Tồn kho'),
('BAO_CAO', 'Xem báo cáo thống kê', 'Báo cáo'),
('XUAT_EXCEL', 'Xuất dữ liệu ra Excel', 'Báo cáo'),
('XUAT_PDF', 'Xuất dữ liệu ra PDF', 'Báo cáo');

-- Phân quyền cho Admin (tất cả)
INSERT INTO `PhanQuyen` (`MaVaiTro`, `MaQuyen`)
SELECT 1, `MaQuyen` FROM `Quyen`;

-- Phân quyền cho Quản lý kho
INSERT INTO `PhanQuyen` (`MaVaiTro`, `MaQuyen`)
SELECT 2, `MaQuyen` FROM `Quyen` WHERE `TenQuyen` NOT IN ('QUAN_LY_TAI_KHOAN', 'QUAN_LY_VAI_TRO');

-- Phân quyền cho Nhân viên kho
INSERT INTO `PhanQuyen` (`MaVaiTro`, `MaQuyen`)
SELECT 3, `MaQuyen` FROM `Quyen` WHERE `TenQuyen` IN (
    'XEM_DASHBOARD', 'QUAN_LY_SAN_PHAM', 'QUAN_LY_DANH_MUC', 'QUAN_LY_DON_VI',
    'TAO_PHIEU_NHAP', 'XEM_PHIEU_NHAP', 'TAO_PHIEU_XUAT', 'XEM_PHIEU_XUAT', 
    'XEM_TON_KHO'
);

-- Nhân viên mẫu
INSERT INTO `NhanVien` (`HoTen`, `GioiTinh`, `SoDienThoai`, `Email`, `DiaChi`, `ChucVu`) VALUES
('Nguyễn Văn Admin', 'Nam', '0901234567', 'admin@kho.vn', 'Hà Nội', 'Quản trị viên'),
('Trần Thị Quản Lý', 'Nữ', '0912345678', 'quanly@kho.vn', 'TP.HCM', 'Quản lý kho'),
('Lê Văn Nhân Viên', 'Nam', '0923456789', 'nhanvien@kho.vn', 'Đà Nẵng', 'Nhân viên kho');

-- Tài khoản mẫu (mật khẩu: 123456 - BCrypt hash)
-- BCrypt hash of "123456"
INSERT INTO `TaiKhoan` (`TenDangNhap`, `MatKhau`, `MaNV`, `MaVaiTro`, `TrangThai`) VALUES
('admin', '$2a$11$lwnTecyne.PqdvcbgzqpiOR9ZRH2Lc8jOgqhs9nM4vRwhTA8PfFy2', 1, 1, 1),
('quanly', '$2a$11$lwnTecyne.PqdvcbgzqpiOR9ZRH2Lc8jOgqhs9nM4vRwhTA8PfFy2', 2, 2, 1),
('nhanvien', '$2a$11$lwnTecyne.PqdvcbgzqpiOR9ZRH2Lc8jOgqhs9nM4vRwhTA8PfFy2', 3, 3, 1);

-- Đơn vị tính
INSERT INTO `DonViTinh` (`TenDVT`, `MoTa`) VALUES
('Cái', 'Đơn vị đếm cái'),
('Chiếc', 'Đơn vị đếm chiếc'),
('Hộp', 'Đơn vị đóng hộp'),
('Thùng', 'Đơn vị đóng thùng'),
('Kg', 'Kilogram'),
('Lít', 'Lít'),
('Mét', 'Mét'),
('Bộ', 'Bộ/Combo'),
('Cuộn', 'Cuộn'),
('Gói', 'Gói');

-- Danh mục
INSERT INTO `DanhMuc` (`TenDanhMuc`, `MoTa`) VALUES
('Điện tử', 'Thiết bị điện tử, linh kiện'),
('Văn phòng phẩm', 'Đồ dùng văn phòng'),
('Thực phẩm', 'Thực phẩm, đồ uống'),
('Gia dụng', 'Đồ gia dụng'),
('Quần áo', 'Thời trang, quần áo'),
('Phụ kiện', 'Phụ kiện các loại'),
('Vật liệu', 'Vật liệu xây dựng, công nghiệp'),
('Khác', 'Các mặt hàng khác');

-- Nhà cung cấp
INSERT INTO `NhaCungCap` (`TenNCC`, `NguoiLienHe`, `SoDienThoai`, `Email`, `DiaChi`) VALUES
('Công ty TNHH ABC', 'Nguyễn Văn A', '0281234567', 'abc@email.com', '123 Lê Lợi, Q1, TP.HCM'),
('Công ty CP XYZ', 'Trần Văn B', '0241234567', 'xyz@email.com', '456 Trần Hưng Đạo, Hà Nội'),
('Công ty TNHH Phát Đạt', 'Lê Thị C', '0261234567', 'phatdat@email.com', '789 Nguyễn Huệ, Đà Nẵng'),
('Nhà phân phối Miền Nam', 'Phạm Văn D', '0291234567', 'miennam@email.com', '321 Võ Văn Tần, Q3, TP.HCM'),
('Công ty Thương mại Bắc Hà', 'Hoàng Văn E', '0231234567', 'bactha@email.com', '654 Điện Biên Phủ, Hải Phòng');

-- Khách hàng
INSERT INTO `KhachHang` (`TenKH`, `SoDienThoai`, `Email`, `DiaChi`) VALUES
('Cửa hàng Minh Anh', '0901111111', 'minhanh@email.com', '100 Nguyễn Trãi, Q5, TP.HCM'),
('Shop Hải Đăng', '0902222222', 'haidang@email.com', '200 Lý Tự Trọng, Q1, TP.HCM'),
('Đại lý Thanh Xuân', '0903333333', 'thanhxuan@email.com', '300 Giải Phóng, Hà Nội'),
('Siêu thị Mini Phước Lộc', '0904444444', 'phuocloc@email.com', '400 Cách Mạng T8, Q3, TP.HCM'),
('Công ty TNHH Hoa Sen', '0905555555', 'hoasen@email.com', '500 Hai Bà Trưng, Huế');

-- Sản phẩm mẫu
INSERT INTO `SanPham` (`MaSPCode`, `TenSP`, `MaDanhMuc`, `MaDVT`, `GiaNhap`, `GiaBan`, `SoLuongTon`, `TonToiThieu`, `MoTa`) VALUES
('SP001', 'Laptop Dell Inspiron 15', 1, 1, 15000000, 18000000, 25, 5, 'Laptop Dell Inspiron 15 inch, Core i5, 8GB RAM'),
('SP002', 'Chuột không dây Logitech M331', 1, 1, 250000, 350000, 100, 20, 'Chuột không dây Logitech M331 Silent'),
('SP003', 'Bàn phím cơ Razer BlackWidow', 1, 1, 1500000, 2000000, 30, 10, 'Bàn phím cơ gaming Razer BlackWidow'),
('SP004', 'Giấy A4 Double A', 2, 3, 55000, 75000, 200, 50, 'Giấy A4 80gsm 500 tờ'),
('SP005', 'Bút bi Thiên Long TL-027', 2, 3, 30000, 45000, 150, 30, 'Hộp 20 bút bi Thiên Long'),
('SP006', 'Nước suối Aquafina 500ml', 3, 4, 60000, 84000, 500, 100, 'Thùng 24 chai nước suối 500ml'),
('SP007', 'Mì Hảo Hảo tôm chua cay', 3, 4, 70000, 95000, 300, 80, 'Thùng 30 gói mì Hảo Hảo'),
('SP008', 'Nồi cơm điện Sunhouse 1.8L', 4, 1, 450000, 650000, 15, 5, 'Nồi cơm điện Sunhouse SHD8601 1.8L'),
('SP009', 'Áo thun nam basic', 5, 1, 80000, 150000, 200, 30, 'Áo thun nam cotton basic nhiều màu'),
('SP010', 'Cáp sạc USB-C 1m', 6, 1, 25000, 50000, 500, 50, 'Cáp sạc nhanh USB-C dài 1 mét'),
('SP011', 'Tai nghe Bluetooth Sony WH-1000XM5', 1, 1, 7000000, 8500000, 10, 3, 'Tai nghe chống ồn Sony WH-1000XM5'),
('SP012', 'Ổ cứng SSD Samsung 500GB', 1, 1, 1200000, 1600000, 40, 10, 'SSD Samsung 870 EVO 500GB SATA III'),
('SP013', 'Kẹp giấy 32mm', 2, 3, 8000, 12000, 300, 50, 'Hộp 100 kẹp giấy 32mm'),
('SP014', 'Dầu ăn Tường An 1L', 3, 2, 35000, 48000, 120, 30, 'Dầu ăn Tường An chai 1 lít'),
('SP015', 'Quạt điện Senko 40cm', 4, 1, 350000, 500000, 20, 5, 'Quạt đứng Senko 3 tốc độ 40cm');

-- Phiếu nhập mẫu (đã xác nhận)
INSERT INTO `PhieuNhap` (`MaPhieuNhapCode`, `MaNCC`, `MaTK`, `NgayNhap`, `TongTien`, `TrangThai`, `NgayXacNhan`, `NguoiXacNhan`, `GhiChu`) VALUES
('PN-20241001-001', 1, 1, '2024-10-01 09:00:00', 192500000, 1, '2024-10-01 09:30:00', 1, 'Nhập hàng điện tử đợt 1'),
('PN-20241015-001', 2, 2, '2024-10-15 10:00:00', 2850000, 1, '2024-10-15 10:30:00', 1, 'Nhập văn phòng phẩm'),
('PN-20241101-001', 3, 1, '2024-11-01 08:00:00', 12250000, 1, '2024-11-01 08:30:00', 1, 'Nhập hàng gia dụng');

INSERT INTO `ChiTietPhieuNhap` (`MaPhieuNhap`, `MaSP`, `SoLuong`, `DonGia`, `ThanhTien`) VALUES
(1, 1, 10, 15000000, 150000000),
(1, 2, 50, 250000, 12500000),
(1, 3, 20, 1500000, 30000000),
(2, 4, 30, 55000, 1650000),
(2, 5, 40, 30000, 1200000),
(3, 8, 10, 450000, 4500000),
(3, 15, 15, 350000, 5250000),
(3, 10, 100, 25000, 2500000);

-- Phiếu xuất mẫu (đã xác nhận)
INSERT INTO `PhieuXuat` (`MaPhieuXuatCode`, `MaKH`, `MaTK`, `NgayXuat`, `TongTien`, `TrangThai`, `NgayXacNhan`, `NguoiXacNhan`, `GhiChu`) VALUES
('PX-20241005-001', 1, 1, '2024-10-05 14:00:00', 36700000, 1, '2024-10-05 14:30:00', 1, 'Xuất hàng cho cửa hàng Minh Anh'),
('PX-20241020-001', 2, 2, '2024-10-20 11:00:00', 525000, 1, '2024-10-20 11:30:00', 1, 'Xuất VPP cho Shop Hải Đăng');

INSERT INTO `ChiTietPhieuXuat` (`MaPhieuXuat`, `MaSP`, `SoLuong`, `DonGia`, `ThanhTien`) VALUES
(1, 1, 2, 18000000, 36000000),
(1, 2, 2, 350000, 700000),
(2, 4, 5, 75000, 375000),
(2, 5, 2, 45000, 90000);

-- Lịch sử tồn kho mẫu (phản ánh đầy đủ các giao dịch từ phiếu mẫu)
-- Tồn kho ban đầu: SP1=17, SP2=52, SP3=10, SP4=175, SP5=112, SP8=5, SP15=5, SP10=400
INSERT INTO `LichSuTonKho` (`MaSP`, `LoaiGiaoDich`, `SoLuongThayDoi`, `TonSauGiaoDich`, `MaPhieuNhap`, `MaTK`, `GhiChu`, `NgayTao`) VALUES
(1, 'NHAP', 10, 27, 1, 1, 'Nhập từ PN-20241001-001', '2024-10-01 09:30:00'),
(2, 'NHAP', 50, 102, 1, 1, 'Nhập từ PN-20241001-001', '2024-10-01 09:30:00'),
(3, 'NHAP', 20, 30, 1, 1, 'Nhập từ PN-20241001-001', '2024-10-01 09:30:00'),
(4, 'NHAP', 30, 205, 2, 2, 'Nhập từ PN-20241015-001', '2024-10-15 10:30:00'),
(5, 'NHAP', 40, 152, 2, 2, 'Nhập từ PN-20241015-001', '2024-10-15 10:30:00'),
(8, 'NHAP', 10, 15, 3, 1, 'Nhập từ PN-20241101-001', '2024-11-01 08:30:00'),
(15, 'NHAP', 15, 20, 3, 1, 'Nhập từ PN-20241101-001', '2024-11-01 08:30:00'),
(10, 'NHAP', 100, 500, 3, 1, 'Nhập từ PN-20241101-001', '2024-11-01 08:30:00'),
(1, 'XUAT', -2, 25, NULL, 1, 'Xuất từ PX-20241005-001', '2024-10-05 14:30:00'),
(2, 'XUAT', -2, 100, NULL, 1, 'Xuất từ PX-20241005-001', '2024-10-05 14:30:00'),
(4, 'XUAT', -5, 200, NULL, 2, 'Xuất từ PX-20241020-001', '2024-10-20 11:30:00'),
(5, 'XUAT', -2, 150, NULL, 2, 'Xuất từ PX-20241020-001', '2024-10-20 11:30:00');



-- ============================================================
-- PHAN BO SUNG: NHAT KY / VIEW / STORED PROCEDURE (OOP & ADMIN)
-- ============================================================


-- ============================================================
-- BỔ SUNG CHO YÊU CẦU:
--  - Truy vấn trong CSDL: VIEW
--  - Truy vấn trong Procedure: STORED PROCEDURE
--  - Admin: nhật ký người dùng / log / hiệu năng nghiệp vụ
-- ============================================================

-- 1. BẢNG NHẬT KÝ HOẠT ĐỘNG (AUDIT LOG)
CREATE TABLE IF NOT EXISTS NhatKyHoatDong (
    MaNhatKy INT AUTO_INCREMENT PRIMARY KEY,
    MaTK INT NULL,
    TenDangNhap VARCHAR(50) NULL,
    HanhDong VARCHAR(120) NOT NULL,
    DoiTuong VARCHAR(120) NULL,
    ChiTiet VARCHAR(500) NULL,
    KetQua VARCHAR(20) NOT NULL DEFAULT 'THANH_CONG',
    ThoiGianXuLyMs INT NOT NULL DEFAULT 0 COMMENT 'Hiệu năng nghiệp vụ (mili-giây)',
    ThoiGian DATETIME NOT NULL DEFAULT CURRENT_TIMESTAMP,
    INDEX idx_nk_thoigian (ThoiGian),
    INDEX idx_nk_taikhoan (MaTK)
) ENGINE=InnoDB DEFAULT CHARSET=utf8mb4 COLLATE=utf8mb4_general_ci;

-- Quyền xem nhật ký (chỉ Admin)
INSERT IGNORE INTO Quyen (TenQuyen, MoTa, NhomQuyen)
VALUES ('XEM_NHAT_KY', 'Xem nhật ký hoạt động người dùng', 'Hệ thống');
INSERT IGNORE INTO PhanQuyen (MaVaiTro, MaQuyen)
SELECT 1, MaQuyen FROM Quyen WHERE TenQuyen = 'XEM_NHAT_KY';

-- 2. VIEW: truy vấn trong CSDL
CREATE OR REPLACE VIEW v_TonKhoSanPham AS
SELECT sp.MaSP, sp.MaSPCode, sp.TenSP,
       COALESCE(dm.TenDanhMuc, 'Chưa phân loại') AS TenDanhMuc,
       COALESCE(dvt.TenDVT, '') AS TenDVT,
       sp.SoLuongTon, sp.TonToiThieu, sp.GiaNhap, sp.GiaBan,
       (sp.SoLuongTon * sp.GiaNhap) AS GiaTriTon,
       CASE WHEN sp.SoLuongTon = 0 THEN 'Hết hàng'
            WHEN sp.SoLuongTon <= sp.TonToiThieu THEN 'Sắp hết'
            ELSE 'Đủ hàng' END AS TinhTrang
FROM SanPham sp
LEFT JOIN DanhMuc dm ON sp.MaDanhMuc = dm.MaDanhMuc
LEFT JOIN DonViTinh dvt ON sp.MaDVT = dvt.MaDVT
WHERE sp.TrangThai = 1;

CREATE OR REPLACE VIEW v_PhieuNhapTongHop AS
SELECT pn.MaPhieuNhap, pn.MaPhieuNhapCode, pn.NgayNhap, pn.TongTien, pn.TrangThai,
       ncc.TenNCC, tk.TenDangNhap AS NguoiTao
FROM PhieuNhap pn
LEFT JOIN NhaCungCap ncc ON pn.MaNCC = ncc.MaNCC
LEFT JOIN TaiKhoan tk ON pn.MaTK = tk.MaTK;

CREATE OR REPLACE VIEW v_PhieuXuatTongHop AS
SELECT px.MaPhieuXuat, px.MaPhieuXuatCode, px.NgayXuat, px.TongTien, px.TrangThai,
       kh.TenKH, tk.TenDangNhap AS NguoiTao
FROM PhieuXuat px
LEFT JOIN KhachHang kh ON px.MaKH = kh.MaKH
LEFT JOIN TaiKhoan tk ON px.MaTK = tk.MaTK;

-- 3. STORED PROCEDURES: truy vấn trong Procedure
DELIMITER $$

DROP PROCEDURE IF EXISTS sp_GhiNhatKy$$
CREATE PROCEDURE sp_GhiNhatKy(
    IN p_MaTK INT,
    IN p_TenDangNhap VARCHAR(50),
    IN p_HanhDong VARCHAR(120),
    IN p_DoiTuong VARCHAR(120),
    IN p_ChiTiet VARCHAR(500),
    IN p_KetQua VARCHAR(20),
    IN p_ThoiGianXuLyMs INT
)
BEGIN
    INSERT INTO NhatKyHoatDong
        (MaTK, TenDangNhap, HanhDong, DoiTuong, ChiTiet, KetQua, ThoiGianXuLyMs, ThoiGian)
    VALUES
        (p_MaTK, p_TenDangNhap, p_HanhDong, p_DoiTuong, p_ChiTiet, p_KetQua, p_ThoiGianXuLyMs, NOW());
END$$

DROP PROCEDURE IF EXISTS sp_LayNhatKy$$
CREATE PROCEDURE sp_LayNhatKy(
    IN p_TuNgay DATETIME,
    IN p_DenNgay DATETIME,
    IN p_TuKhoa VARCHAR(100)
)
BEGIN
    SELECT nk.MaNhatKy, nk.MaTK, nk.TenDangNhap, nk.HanhDong, nk.DoiTuong,
           nk.ChiTiet, nk.KetQua, nk.ThoiGianXuLyMs, nk.ThoiGian
    FROM NhatKyHoatDong nk
    WHERE (p_TuNgay IS NULL OR nk.ThoiGian >= p_TuNgay)
      AND (p_DenNgay IS NULL OR nk.ThoiGian < p_DenNgay)
      AND (p_TuKhoa IS NULL OR p_TuKhoa = ''
           OR nk.HanhDong LIKE CONCAT('%', p_TuKhoa, '%')
           OR nk.DoiTuong LIKE CONCAT('%', p_TuKhoa, '%')
           OR nk.TenDangNhap LIKE CONCAT('%', p_TuKhoa, '%')
           OR nk.ChiTiet LIKE CONCAT('%', p_TuKhoa, '%'))
    ORDER BY nk.ThoiGian DESC
    LIMIT 1000;
END$$

DROP PROCEDURE IF EXISTS sp_LayTonKho$$
CREATE PROCEDURE sp_LayTonKho()
BEGIN
    SELECT * FROM v_TonKhoSanPham ORDER BY TenSP;
END$$

DROP PROCEDURE IF EXISTS sp_ThongKeNhapXuatTheoThang$$
CREATE PROCEDURE sp_ThongKeNhapXuatTheoThang(IN p_Nam INT)
BEGIN
    SELECT m.Thang,
           COALESCE(n.TongNhap, 0) AS TongNhap,
           COALESCE(x.TongXuat, 0) AS TongXuat
    FROM (SELECT 1 AS Thang UNION SELECT 2 UNION SELECT 3 UNION SELECT 4
          UNION SELECT 5 UNION SELECT 6 UNION SELECT 7 UNION SELECT 8
          UNION SELECT 9 UNION SELECT 10 UNION SELECT 11 UNION SELECT 12) m
    LEFT JOIN (SELECT MONTH(NgayNhap) AS Thang, SUM(TongTien) AS TongNhap
               FROM PhieuNhap WHERE YEAR(NgayNhap)=p_Nam AND TrangThai=1
               GROUP BY MONTH(NgayNhap)) n ON m.Thang = n.Thang
    LEFT JOIN (SELECT MONTH(NgayXuat) AS Thang, SUM(TongTien) AS TongXuat
               FROM PhieuXuat WHERE YEAR(NgayXuat)=p_Nam AND TrangThai=1
               GROUP BY MONTH(NgayXuat)) x ON m.Thang = x.Thang
    ORDER BY m.Thang;
END$$

DELIMITER ;
