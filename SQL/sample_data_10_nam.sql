-- ============================================================
-- DỮ LIỆU MẪU 10 NĂM (2017-2026)
-- Sinh phiếu nhập/xuất, chi tiết phiếu, lịch sử tồn kho,
-- nhật ký hoạt động (kể cả lịch sử đăng nhập) cho từng tháng.
--
-- Cách chạy (phpMyAdmin): mở database `quanlykhohang` -> tab SQL ->
-- dán toàn bộ nội dung file này -> Go.
-- Hoặc dòng lệnh: mysql -uroot quanlykhohang < sample_data_10_nam.sql
--
-- An toàn: script CHỈ BỔ SUNG, không xóa/sửa dữ liệu hiện có.
-- Nếu đã từng chạy, tự bỏ qua (tránh sinh trùng lặp).
-- ============================================================

USE quanlykhohang;

DELIMITER $$

DROP PROCEDURE IF EXISTS sp_TaoDuLieuMau10Nam$$
CREATE PROCEDURE sp_TaoDuLieuMau10Nam(IN p_TuNam INT, IN p_SoNam INT)
proc: BEGIN
    DECLARE v_Nam INT;
    DECLARE v_Thang INT;
    DECLARE v_SoNhap INT;
    DECLARE v_SoXuat INT;
    DECLARE v_i INT;
    DECLARE v_j INT;
    DECLARE v_SoDong INT;
    DECLARE v_MaPhieu INT;
    DECLARE v_MaSP INT;
    DECLARE v_SoLuong INT;
    DECLARE v_MaTK INT;
    DECLARE v_Ton INT;
    DECLARE v_ToiThieu INT;
    DECLARE v_Draft INT;
    DECLARE v_GiaNhap DECIMAL(18,2);
    DECLARE v_GiaBan DECIMAL(18,2);
    DECLARE v_TongTien DECIMAL(18,2);
    DECLARE v_Ngay DATETIME;
    DECLARE v_Code VARCHAR(50);
    DECLARE v_SoDangNhap INT;

    -- Chống chạy 2 lần: đã có phiếu code PN-<năm bắt đầu>-... thì bỏ qua
    IF EXISTS (SELECT 1 FROM PhieuNhap
               WHERE MaPhieuNhapCode LIKE CONCAT('PN-', p_TuNam, '%')) THEN
        SELECT CONCAT('Đã có dữ liệu mẫu từ năm ', p_TuNam, ' - bỏ qua, không sinh thêm.') AS ThongBao;
        LEAVE proc;
    END IF;

    -- Bộ đếm mã phiếu, khởi tạo từ số phiếu hiện có để tránh trùng UNIQUE
    SELECT COUNT(*) + 1 INTO @seqNhap FROM PhieuNhap;
    SELECT COUNT(*) + 1 INTO @seqXuat FROM PhieuXuat;

    SET v_Nam = p_TuNam;
    years: WHILE v_Nam < p_TuNam + p_SoNam DO
        SET v_Thang = 1;
        months: WHILE v_Thang <= 12 DO

            -- ===== Lịch sử đăng nhập trong tháng (2-5 lần) =====
            SET v_SoDangNhap = 2 + FLOOR(RAND() * 4);
            SET v_i = 0;
            WHILE v_i < v_SoDangNhap DO
                SET v_MaTK = 1 + FLOOR(RAND() * 3);
                SET v_Ngay = TIMESTAMP(MAKEDATE(v_Nam, 1)
                            + INTERVAL (v_Thang - 1) MONTH
                            + INTERVAL FLOOR(RAND() * 28) DAY)
                            + INTERVAL (7 + FLOOR(RAND() * 11)) HOUR
                            + INTERVAL FLOOR(RAND() * 60) MINUTE;
                IF RAND() < 0.85 THEN
                    INSERT INTO NhatKyHoatDong
                        (MaTK, TenDangNhap, HanhDong, DoiTuong, ChiTiet, KetQua, ThoiGianXuLyMs, ThoiGian)
                    VALUES (v_MaTK,
                            (SELECT TenDangNhap FROM TaiKhoan WHERE MaTK = v_MaTK),
                            'Đăng nhập', 'Hệ thống', 'Đăng nhập thành công',
                            'THANH_CONG', 30 + FLOOR(RAND() * 120), v_Ngay);
                ELSE
                    -- Lần đăng nhập thất bại: không gán MaTK, ghi đúng TenDangNhap
                    INSERT INTO NhatKyHoatDong
                        (MaTK, TenDangNhap, HanhDong, DoiTuong, ChiTiet, KetQua, ThoiGianXuLyMs, ThoiGian)
                    VALUES (NULL, 'admin', 'Đăng nhập', 'Hệ thống',
                            'Sai tên đăng nhập hoặc mật khẩu',
                            'THAT_BAI', 40 + FLOOR(RAND() * 100), v_Ngay);
                END IF;
                SET v_i = v_i + 1;
            END WHILE;

            -- ===== PHIẾU NHẬP: 2-4 phiếu/tháng =====
            SET v_SoNhap = 2 + FLOOR(RAND() * 3);
            SET v_i = 0;
            WHILE v_i < v_SoNhap DO
                SET v_MaTK = 1 + FLOOR(RAND() * 3);
                SET v_Ngay = TIMESTAMP(MAKEDATE(v_Nam, 1)
                            + INTERVAL (v_Thang - 1) MONTH
                            + INTERVAL FLOOR(RAND() * 28) DAY)
                            + INTERVAL (8 + FLOOR(RAND() * 9)) HOUR
                            + INTERVAL FLOOR(RAND() * 60) MINUTE;
                SET @seqNhap = @seqNhap + 1;
                SET v_Code = CONCAT('PN-', DATE_FORMAT(v_Ngay, '%Y%m%d'), '-S', LPAD(@seqNhap, 4, '0'));
                -- 10% phiếu nháp (không cập nhật tồn kho), còn lại đã xác nhận
                SET v_Draft = IF(RAND() < 0.10, 0, 1);

                INSERT INTO PhieuNhap
                    (MaPhieuNhapCode, MaNCC, MaTK, NgayNhap, TongTien, TrangThai,
                     NgayXacNhan, NguoiXacNhan, GhiChu)
                VALUES (v_Code, 1 + FLOOR(RAND() * 5), v_MaTK, v_Ngay, 0, v_Draft,
                        IF(v_Draft = 1, v_Ngay + INTERVAL 30 MINUTE, NULL),
                        IF(v_Draft = 1, v_MaTK, NULL),
                        CONCAT('Nhập hàng tháng ', v_Thang, '/', v_Nam, ' (dữ liệu mẫu)'));
                SET v_MaPhieu = LAST_INSERT_ID();

                -- 1-4 dòng chi tiết
                SET v_SoDong = 1 + FLOOR(RAND() * 4);
                SET v_j = 0;
                WHILE v_j < v_SoDong DO
                    SELECT MaSP, GiaNhap INTO v_MaSP, v_GiaNhap
                    FROM SanPham WHERE TrangThai = 1 ORDER BY RAND() LIMIT 1;
                    SET v_SoLuong = 5 + FLOOR(RAND() * 80);
                    INSERT INTO ChiTietPhieuNhap
                        (MaPhieuNhap, MaSP, SoLuong, DonGia, ThanhTien)
                    VALUES (v_MaPhieu, v_MaSP, v_SoLuong, v_GiaNhap, v_SoLuong * v_GiaNhap);
                    IF v_Draft = 1 THEN
                        UPDATE SanPham SET SoLuongTon = SoLuongTon + v_SoLuong WHERE MaSP = v_MaSP;
                        INSERT INTO LichSuTonKho
                            (MaSP, LoaiGiaoDich, SoLuongThayDoi, TonSauGiaoDich,
                             MaPhieuNhap, MaTK, GhiChu, NgayTao)
                        VALUES (v_MaSP, 'NHAP', v_SoLuong,
                                (SELECT SoLuongTon FROM SanPham WHERE MaSP = v_MaSP),
                                v_MaPhieu, v_MaTK, CONCAT('Nhập từ ', v_Code),
                                v_Ngay + INTERVAL 30 MINUTE);
                    END IF;
                    SET v_j = v_j + 1;
                END WHILE;

                -- Tổng tiền = tổng thành tiền các dòng
                SELECT COALESCE(SUM(ThanhTien), 0) INTO v_TongTien
                FROM ChiTietPhieuNhap WHERE MaPhieuNhap = v_MaPhieu;
                UPDATE PhieuNhap SET TongTien = v_TongTien WHERE MaPhieuNhap = v_MaPhieu;

                -- Nhật ký cho thao tác tạo phiếu
                INSERT INTO NhatKyHoatDong
                    (MaTK, TenDangNhap, HanhDong, DoiTuong, ChiTiet, KetQua, ThoiGianXuLyMs, ThoiGian)
                VALUES (v_MaTK, (SELECT TenDangNhap FROM TaiKhoan WHERE MaTK = v_MaTK),
                        'Tạo phiếu nhập', v_Code,
                        CONCAT('Tổng tiền: ', FORMAT(v_TongTien, 0), IF(v_Draft = 1, ' - đã xác nhận', ' - nháp')),
                        'THANH_CONG', 100 + FLOOR(RAND() * 900), v_Ngay);
                SET v_i = v_i + 1;
            END WHILE;

            -- ===== PHIẾU XUẤT: 1-3 phiếu/tháng, chỉ xuất khi còn đủ tồn =====
            SET v_SoXuat = 1 + FLOOR(RAND() * 3);
            SET v_i = 0;
            WHILE v_i < v_SoXuat DO
                SET v_MaTK = 1 + FLOOR(RAND() * 3);
                SET v_Ngay = TIMESTAMP(MAKEDATE(v_Nam, 1)
                            + INTERVAL (v_Thang - 1) MONTH
                            + INTERVAL FLOOR(RAND() * 28) DAY)
                            + INTERVAL (8 + FLOOR(RAND() * 9)) HOUR
                            + INTERVAL FLOOR(RAND() * 60) MINUTE;
                SET @seqXuat = @seqXuat + 1;
                SET v_Code = CONCAT('PX-', DATE_FORMAT(v_Ngay, '%Y%m%d'), '-S', LPAD(@seqXuat, 4, '0'));
                SET v_Draft = IF(RAND() < 0.10, 0, 1);

                INSERT INTO PhieuXuat
                    (MaPhieuXuatCode, MaKH, MaTK, NgayXuat, TongTien, TrangThai,
                     NgayXacNhan, NguoiXacNhan, GhiChu)
                VALUES (v_Code, 1 + FLOOR(RAND() * 5), v_MaTK, v_Ngay, 0, v_Draft,
                        IF(v_Draft = 1, v_Ngay + INTERVAL 30 MINUTE, NULL),
                        IF(v_Draft = 1, v_MaTK, NULL),
                        CONCAT('Xuất hàng tháng ', v_Thang, '/', v_Nam, ' (dữ liệu mẫu)'));
                SET v_MaPhieu = LAST_INSERT_ID();

                -- 1-3 dòng chi tiết, mỗi dòng chỉ chọn SP còn tồn trên mức tối thiểu
                SET v_SoDong = 1 + FLOOR(RAND() * 3);
                SET v_j = 0;
                WHILE v_j < v_SoDong DO
                    IF EXISTS (SELECT 1 FROM SanPham
                               WHERE TrangThai = 1 AND SoLuongTon > TonToiThieu) THEN
                        SELECT MaSP, SoLuongTon, TonToiThieu, GiaBan
                            INTO v_MaSP, v_Ton, v_ToiThieu, v_GiaBan
                        FROM SanPham
                        WHERE TrangThai = 1 AND SoLuongTon > TonToiThieu
                        ORDER BY RAND() LIMIT 1;
                        -- Chỉ xuất tối đa phần dư trên mức tồn tối thiểu
                        SET v_SoLuong = 1 + FLOOR(RAND() * (v_Ton - v_ToiThieu - 1));
                        IF v_SoLuong < 1 THEN
                            SET v_SoLuong = 1;
                        END IF;
                        INSERT INTO ChiTietPhieuXuat
                            (MaPhieuXuat, MaSP, SoLuong, DonGia, ThanhTien)
                        VALUES (v_MaPhieu, v_MaSP, v_SoLuong, v_GiaBan, v_SoLuong * v_GiaBan);
                        IF v_Draft = 1 THEN
                            UPDATE SanPham SET SoLuongTon = SoLuongTon - v_SoLuong WHERE MaSP = v_MaSP;
                            INSERT INTO LichSuTonKho
                                (MaSP, LoaiGiaoDich, SoLuongThayDoi, TonSauGiaoDich,
                                 MaPhieuXuat, MaTK, GhiChu, NgayTao)
                            VALUES (v_MaSP, 'XUAT', -v_SoLuong,
                                    (SELECT SoLuongTon FROM SanPham WHERE MaSP = v_MaSP),
                                    v_MaPhieu, v_MaTK, CONCAT('Xuất từ ', v_Code),
                                    v_Ngay + INTERVAL 30 MINUTE);
                        END IF;
                    END IF;
                    SET v_j = v_j + 1;
                END WHILE;

                SELECT COALESCE(SUM(ThanhTien), 0) INTO v_TongTien
                FROM ChiTietPhieuXuat WHERE MaPhieuXuat = v_MaPhieu;
                UPDATE PhieuXuat SET TongTien = v_TongTien WHERE MaPhieuXuat = v_MaPhieu;

                INSERT INTO NhatKyHoatDong
                    (MaTK, TenDangNhap, HanhDong, DoiTuong, ChiTiet, KetQua, ThoiGianXuLyMs, ThoiGian)
                VALUES (v_MaTK, (SELECT TenDangNhap FROM TaiKhoan WHERE MaTK = v_MaTK),
                        'Tạo phiếu xuất', v_Code,
                        CONCAT('Tổng tiền: ', FORMAT(v_TongTien, 0), IF(v_Draft = 1, ' - đã xác nhận', ' - nháp')),
                        'THANH_CONG', 100 + FLOOR(RAND() * 900), v_Ngay);
                SET v_i = v_i + 1;
            END WHILE;

            SET v_Thang = v_Thang + 1;
        END WHILE months;
        SET v_Nam = v_Nam + 1;
    END WHILE years;

    -- Tổng kết số dòng đã sinh
    SELECT (SELECT COUNT(*) FROM PhieuNhap WHERE MaPhieuNhapCode LIKE '%-S%') AS SoPhieuNhap,
           (SELECT COUNT(*) FROM PhieuXuat WHERE MaPhieuXuatCode LIKE '%-S%') AS SoPhieuXuat,
           (SELECT COUNT(*) FROM ChiTietPhieuNhap c
             JOIN PhieuNhap p ON p.MaPhieuNhap = c.MaPhieuNhap
            WHERE p.MaPhieuNhapCode LIKE '%-S%') AS SoDongNhap,
           (SELECT COUNT(*) FROM ChiTietPhieuXuat c
             JOIN PhieuXuat p ON p.MaPhieuXuat = c.MaPhieuXuat
            WHERE p.MaPhieuXuatCode LIKE '%-S%') AS SoDongXuat,
           (SELECT COUNT(*) FROM NhatKyHoatDong) AS SoNhatKy;
END$$

DELIMITER ;

-- Sinh dữ liệu 10 năm: 2017 -> 2026
CALL sp_TaoDuLieuMau10Nam(2017, 10);

-- Xóa procedure sau khi chạy xong (giữ database gọn)
DROP PROCEDURE IF EXISTS sp_TaoDuLieuMau10Nam;
