USE quanlykhohang;

-- ============================================================
-- SỬA LỖI ENCODING (dữ liệu bị double-encoded) TRONG DATABASE
-- ============================================================

-- VaiTro
UPDATE VaiTro SET MoTa='Quản trị hệ thống - Toàn quyền' WHERE MaVaiTro=1;
UPDATE VaiTro SET MoTa='Quản lý kho - Quản lý nhập xuất, báo cáo' WHERE MaVaiTro=2;
UPDATE VaiTro SET MoTa='Nhân viên kho - Nhập xuất hàng hóa' WHERE MaVaiTro=3;

-- Quyen
UPDATE Quyen SET MoTa='Xem tổng quan dashboard', NhomQuyen='Dashboard' WHERE MaQuyen=1;
UPDATE Quyen SET MoTa='Quản lý tài khoản người dùng', NhomQuyen='Hệ thống' WHERE MaQuyen=2;
UPDATE Quyen SET MoTa='Quản lý thông tin nhân viên', NhomQuyen='Hệ thống' WHERE MaQuyen=3;
UPDATE Quyen SET MoTa='Quản lý vai trò và phân quyền', NhomQuyen='Hệ thống' WHERE MaQuyen=4;
UPDATE Quyen SET MoTa='Quản lý sản phẩm', NhomQuyen='Hàng hóa' WHERE MaQuyen=5;
UPDATE Quyen SET MoTa='Quản lý danh mục sản phẩm', NhomQuyen='Hàng hóa' WHERE MaQuyen=6;
UPDATE Quyen SET MoTa='Quản lý đơn vị tính', NhomQuyen='Hàng hóa' WHERE MaQuyen=7;
UPDATE Quyen SET MoTa='Quản lý nhà cung cấp', NhomQuyen='Đối tác' WHERE MaQuyen=8;
UPDATE Quyen SET MoTa='Quản lý khách hàng', NhomQuyen='Đối tác' WHERE MaQuyen=9;
UPDATE Quyen SET MoTa='Tạo phiếu nhập kho', NhomQuyen='Nhập kho' WHERE MaQuyen=10;
UPDATE Quyen SET MoTa='Xác nhận phiếu nhập kho', NhomQuyen='Nhập kho' WHERE MaQuyen=11;
UPDATE Quyen SET MoTa='Hủy phiếu nhập kho', NhomQuyen='Nhập kho' WHERE MaQuyen=12;
UPDATE Quyen SET MoTa='Xem danh sách phiếu nhập', NhomQuyen='Nhập kho' WHERE MaQuyen=13;
UPDATE Quyen SET MoTa='Tạo phiếu xuất kho', NhomQuyen='Xuất kho' WHERE MaQuyen=14;
UPDATE Quyen SET MoTa='Xác nhận phiếu xuất kho', NhomQuyen='Xuất kho' WHERE MaQuyen=15;
UPDATE Quyen SET MoTa='Hủy phiếu xuất kho', NhomQuyen='Xuất kho' WHERE MaQuyen=16;
UPDATE Quyen SET MoTa='Xem danh sách phiếu xuất', NhomQuyen='Xuất kho' WHERE MaQuyen=17;
UPDATE Quyen SET MoTa='Xem tồn kho', NhomQuyen='Tồn kho' WHERE MaQuyen=18;
UPDATE Quyen SET MoTa='Xem báo cáo thống kê', NhomQuyen='Báo cáo' WHERE MaQuyen=19;
UPDATE Quyen SET MoTa='Xuất dữ liệu ra Excel', NhomQuyen='Báo cáo' WHERE MaQuyen=20;
UPDATE Quyen SET MoTa='Xuất dữ liệu ra PDF', NhomQuyen='Báo cáo' WHERE MaQuyen=21;

-- NhanVien
UPDATE NhanVien SET HoTen='Nguyễn Văn Admin', GioiTinh='Nam', DiaChi='Hà Nội', ChucVu='Quản trị viên' WHERE MaNV=1;
UPDATE NhanVien SET HoTen='Trần Thị Quản Lý', GioiTinh='Nữ', DiaChi='TP.HCM', ChucVu='Quản lý kho' WHERE MaNV=2;
UPDATE NhanVien SET HoTen='Lê Văn Nhân Viên', GioiTinh='Nam', DiaChi='Đà Nẵng', ChucVu='Nhân viên kho' WHERE MaNV=3;

-- DonViTinh
UPDATE DonViTinh SET TenDVT='Cái', MoTa='Đơn vị đếm cái' WHERE MaDVT=1;
UPDATE DonViTinh SET TenDVT='Chiếc', MoTa='Đơn vị đếm chiếc' WHERE MaDVT=2;
UPDATE DonViTinh SET TenDVT='Hộp', MoTa='Đơn vị đóng hộp' WHERE MaDVT=3;
UPDATE DonViTinh SET TenDVT='Thùng', MoTa='Đơn vị đóng thùng' WHERE MaDVT=4;
UPDATE DonViTinh SET TenDVT='Kg', MoTa='Kilogram' WHERE MaDVT=5;
UPDATE DonViTinh SET TenDVT='Lít', MoTa='Lít' WHERE MaDVT=6;
UPDATE DonViTinh SET TenDVT='Mét', MoTa='Mét' WHERE MaDVT=7;
UPDATE DonViTinh SET TenDVT='Bộ', MoTa='Bộ/Combo' WHERE MaDVT=8;
UPDATE DonViTinh SET TenDVT='Cuộn', MoTa='Cuộn' WHERE MaDVT=9;
UPDATE DonViTinh SET TenDVT='Gói', MoTa='Gói' WHERE MaDVT=10;

-- DanhMuc
UPDATE DanhMuc SET TenDanhMuc='Điện tử', MoTa='Thiết bị điện tử, linh kiện' WHERE MaDanhMuc=1;
UPDATE DanhMuc SET TenDanhMuc='Văn phòng phẩm', MoTa='Đồ dùng văn phòng' WHERE MaDanhMuc=2;
UPDATE DanhMuc SET TenDanhMuc='Thực phẩm', MoTa='Thực phẩm, đồ uống' WHERE MaDanhMuc=3;
UPDATE DanhMuc SET TenDanhMuc='Gia dụng', MoTa='Đồ gia dụng' WHERE MaDanhMuc=4;
UPDATE DanhMuc SET TenDanhMuc='Quần áo', MoTa='Thời trang, quần áo' WHERE MaDanhMuc=5;
UPDATE DanhMuc SET TenDanhMuc='Phụ kiện', MoTa='Phụ kiện các loại' WHERE MaDanhMuc=6;
UPDATE DanhMuc SET TenDanhMuc='Vật liệu', MoTa='Vật liệu xây dựng, công nghiệp' WHERE MaDanhMuc=7;
UPDATE DanhMuc SET TenDanhMuc='Khác', MoTa='Các mặt hàng khác' WHERE MaDanhMuc=8;

-- NhaCungCap
UPDATE NhaCungCap SET TenNCC='Công ty TNHH ABC', NguoiLienHe='Nguyễn Văn A', DiaChi='123 Lê Lợi, Q1, TP.HCM' WHERE MaNCC=1;
UPDATE NhaCungCap SET TenNCC='Công ty CP XYZ', NguoiLienHe='Trần Văn B', DiaChi='456 Trần Hưng Đạo, Hà Nội' WHERE MaNCC=2;
UPDATE NhaCungCap SET TenNCC='Công ty TNHH Phát Đạt', NguoiLienHe='Lê Thị C', DiaChi='789 Nguyễn Huệ, Đà Nẵng' WHERE MaNCC=3;
UPDATE NhaCungCap SET TenNCC='Nhà phân phối Miền Nam', NguoiLienHe='Phạm Văn D', DiaChi='321 Võ Văn Tần, Q3, TP.HCM' WHERE MaNCC=4;
UPDATE NhaCungCap SET TenNCC='Công ty Thương mại Bắc Hà', NguoiLienHe='Hoàng Văn E', DiaChi='654 Điện Biên Phủ, Hải Phòng' WHERE MaNCC=5;

-- KhachHang
UPDATE KhachHang SET TenKH='Cửa hàng Minh Anh', DiaChi='100 Nguyễn Trãi, Q5, TP.HCM' WHERE MaKH=1;
UPDATE KhachHang SET TenKH='Shop Hải Đăng', DiaChi='200 Lý Tự Trọng, Q1, TP.HCM' WHERE MaKH=2;
UPDATE KhachHang SET TenKH='Đại lý Thanh Xuân', DiaChi='300 Giải Phóng, Hà Nội' WHERE MaKH=3;
UPDATE KhachHang SET TenKH='Siêu thị Mini Phước Lộc', DiaChi='400 Cách Mạng T8, Q3, TP.HCM' WHERE MaKH=4;
UPDATE KhachHang SET TenKH='Công ty TNHH Hoa Sen', DiaChi='500 Hai Bà Trưng, Huế' WHERE MaKH=5;

-- SanPham
UPDATE SanPham SET TenSP='Laptop Dell Inspiron 15', MoTa='Laptop Dell Inspiron 15 inch, Core i5, 8GB RAM' WHERE MaSP=1;
UPDATE SanPham SET TenSP='Chuột không dây Logitech M331', MoTa='Chuột không dây Logitech M331 Silent' WHERE MaSP=2;
UPDATE SanPham SET TenSP='Bàn phím cơ Razer BlackWidow', MoTa='Bàn phím cơ gaming Razer BlackWidow' WHERE MaSP=3;
UPDATE SanPham SET TenSP='Giấy A4 Double A', MoTa='Giấy A4 80gsm 500 tờ' WHERE MaSP=4;
UPDATE SanPham SET TenSP='Bút bi Thiên Long TL-027', MoTa='Hộp 20 bút bi Thiên Long' WHERE MaSP=5;
UPDATE SanPham SET TenSP='Nước suối Aquafina 500ml', MoTa='Thùng 24 chai nước suối 500ml' WHERE MaSP=6;
UPDATE SanPham SET TenSP='Mì Hảo Hảo tôm chua cay', MoTa='Thùng 30 gói mì Hảo Hảo' WHERE MaSP=7;
UPDATE SanPham SET TenSP='Nồi cơm điện Sunhouse 1.8L', MoTa='Nồi cơm điện Sunhouse SHD8601 1.8L' WHERE MaSP=8;
UPDATE SanPham SET TenSP='Áo thun nam basic', MoTa='Áo thun nam cotton basic nhiều màu' WHERE MaSP=9;
UPDATE SanPham SET TenSP='Cáp sạc USB-C 1m', MoTa='Cáp sạc nhanh USB-C dài 1 mét' WHERE MaSP=10;
UPDATE SanPham SET TenSP='Tai nghe Bluetooth Sony WH-1000XM5', MoTa='Tai nghe chống ồn Sony WH-1000XM5' WHERE MaSP=11;
UPDATE SanPham SET TenSP='Ổ cứng SSD Samsung 500GB', MoTa='SSD Samsung 870 EVO 500GB SATA III' WHERE MaSP=12;
UPDATE SanPham SET TenSP='Kẹp giấy 32mm', MoTa='Hộp 100 kẹp giấy 32mm' WHERE MaSP=13;
UPDATE SanPham SET TenSP='Dầu ăn Tường An 1L', MoTa='Dầu ăn Tường An chai 1 lít' WHERE MaSP=14;
UPDATE SanPham SET TenSP='Quạt điện Senko 40cm', MoTa='Quạt đứng Senko 3 tốc độ 40cm' WHERE MaSP=15;

-- PhieuNhap
UPDATE PhieuNhap SET GhiChu='Nhập hàng điện tử đợt 1' WHERE MaPhieuNhap=1;
UPDATE PhieuNhap SET GhiChu='Nhập văn phòng phẩm' WHERE MaPhieuNhap=2;
UPDATE PhieuNhap SET GhiChu='Nhập hàng gia dụng' WHERE MaPhieuNhap=3;

-- PhieuXuat
UPDATE PhieuXuat SET GhiChu='Xuất hàng cho cửa hàng Minh Anh' WHERE MaPhieuXuat=1;
UPDATE PhieuXuat SET GhiChu='Xuất VPP cho Shop Hải Đăng' WHERE MaPhieuXuat=2;

-- LichSuTonKho: xóa dữ liệu lỗi và chèn lại đúng encoding
DELETE FROM LichSuTonKho;
INSERT INTO LichSuTonKho (MaSP, LoaiGiaoDich, SoLuongThayDoi, TonSauGiaoDich, MaPhieuNhap, MaTK, GhiChu, NgayTao) VALUES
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
