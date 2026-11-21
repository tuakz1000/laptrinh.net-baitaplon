USE quanlykhohang;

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
