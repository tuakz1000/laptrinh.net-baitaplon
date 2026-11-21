using System;
using System.Collections.Generic;
using System.Data;
using MySqlConnector;
using baitaplon.Models;

namespace baitaplon.DAL
{
    /// <summary>
    /// Truy cập nhật ký hoạt động. Dùng Stored Procedure (truy vấn trong Procedure).
    /// Kế thừa BaseRepository (OOP - Kế thừa).
    /// </summary>
    public class NhatKyHoatDongDAL : BaseRepository
    {
        /// <summary>Ghi nhật ký qua procedure sp_GhiNhatKy</summary>
        public bool Ghi(NhatKyHoatDong nk)
        {
            try
            {
                Execute("CALL sp_GhiNhatKy(@MaTK, @Ten, @HanhDong, @DoiTuong, @ChiTiet, @KetQua, @Ms)",
                    new MySqlParameter("@MaTK", (object)nk.MaTK ?? DBNull.Value),
                    new MySqlParameter("@Ten", (object)nk.TenDangNhap ?? DBNull.Value),
                    new MySqlParameter("@HanhDong", CatNgan(nk.HanhDong, 120)),
                    new MySqlParameter("@DoiTuong", (object)CatNgan(nk.DoiTuong, 120) ?? DBNull.Value),
                    new MySqlParameter("@ChiTiet", (object)CatNgan(nk.ChiTiet, 500) ?? DBNull.Value),
                    new MySqlParameter("@KetQua", CatNgan(nk.KetQua, 20)),
                    new MySqlParameter("@Ms", nk.ThoiGianXuLyMs));
                return true;
            }
            catch
            {
                return false; // Ghi log thất bại không được làm gián đoạn nghiệp vụ
            }
        }

        /// <summary>Lấy nhật ký qua procedure sp_LayNhatKy</summary>
        public List<NhatKyHoatDong> GetAll(DateTime? tuNgay, DateTime? denNgay, string tuKhoa)
        {
            var list = new List<NhatKyHoatDong>();
            try
            {
                object den = denNgay.HasValue ? (object)denNgay.Value.Date.AddDays(1) : DBNull.Value;
                DataTable dt = Query("CALL sp_LayNhatKy(@Tu, @Den, @Kw)",
                    new MySqlParameter("@Tu", tuNgay.HasValue ? (object)tuNgay.Value.Date : DBNull.Value),
                    new MySqlParameter("@Den", den),
                    new MySqlParameter("@Kw", string.IsNullOrWhiteSpace(tuKhoa) ? (object)"" : tuKhoa.Trim()));

                foreach (DataRow r in dt.Rows)
                {
                    list.Add(new NhatKyHoatDong
                    {
                        MaNhatKy = ToInt(r["MaNhatKy"]),
                        MaTK = r["MaTK"] == DBNull.Value ? (int?)null : Convert.ToInt32(r["MaTK"]),
                        TenDangNhap = r["TenDangNhap"] == DBNull.Value ? "" : r["TenDangNhap"].ToString(),
                        HanhDong = r["HanhDong"].ToString(),
                        DoiTuong = r["DoiTuong"] == DBNull.Value ? "" : r["DoiTuong"].ToString(),
                        ChiTiet = r["ChiTiet"] == DBNull.Value ? "" : r["ChiTiet"].ToString(),
                        KetQua = r["KetQua"].ToString(),
                        ThoiGianXuLyMs = ToInt(r["ThoiGianXuLyMs"]),
                        ThoiGian = Convert.ToDateTime(r["ThoiGian"])
                    });
                }
            }
            catch
            {
                // trả về danh sách rỗng nếu chưa cài procedure
            }
            return list;
        }

        /// <summary>Thống kê hiệu năng nghiệp vụ theo từng thao tác</summary>
        public DataTable GetHieuSuat(DateTime? tuNgay, DateTime? denNgay)
        {
            string sql = @"SELECT HanhDong, COUNT(*) AS SoLan,
                                  ROUND(AVG(ThoiGianXuLyMs),1) AS TrungBinhMs,
                                  MIN(ThoiGianXuLyMs) AS NhanhNhatMs,
                                  MAX(ThoiGianXuLyMs) AS ChamNhatMs,
                                  SUM(CASE WHEN KetQua='THAT_BAI' THEN 1 ELSE 0 END) AS SoLoi
                           FROM NhatKyHoatDong WHERE 1=1";
            var p = new List<MySqlParameter>();
            if (tuNgay.HasValue) { sql += " AND ThoiGian >= @Tu"; p.Add(new MySqlParameter("@Tu", tuNgay.Value.Date)); }
            if (denNgay.HasValue) { sql += " AND ThoiGian < @Den"; p.Add(new MySqlParameter("@Den", denNgay.Value.Date.AddDays(1))); }
            sql += " GROUP BY HanhDong ORDER BY SoLan DESC";
            return Query(sql, p.ToArray());
        }
    }
}
