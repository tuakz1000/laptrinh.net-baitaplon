using System;
using System.Collections.Generic;
using System.Data;
using MySqlConnector;
using baitaplon.Models;

namespace baitaplon.DAL
{
    public class NhatKyHoatDongDAL : BaseRepository
    {
        public bool Ghi(NhatKyHoatDong nk)
        {
            try
            {
                Execute("CALL sp_GhiNhatKy(@MaTK, @Ten, @HanhDong, @DoiTuong, @ChiTiet, @KetQua, @Ms)",
                    new MySqlParameter("@MaTK", (object)nk.MaTK ?? DBNull.Value),
                    new MySqlParameter("@Ten", GioiHan(nk.TenDangNhap, 50)),
                    new MySqlParameter("@HanhDong", GioiHan(nk.HanhDong, 120)),
                    new MySqlParameter("@DoiTuong", GioiHan(nk.DoiTuong, 120)),
                    new MySqlParameter("@ChiTiet", GioiHan(nk.ChiTiet, 500)),
                    new MySqlParameter("@KetQua", GioiHan(nk.KetQua, 20)),
                    new MySqlParameter("@Ms", nk.ThoiGianXuLyMs));
                return true;
            }
            catch { return false; }
        }

        private static string GioiHan(string text, int max)
        {
            if (string.IsNullOrEmpty(text)) return "";
            if (text.Length <= max) return text;
            if (char.IsHighSurrogate(text[max - 1])) max--;
            return text.Substring(0, max);
        }

        public List<NhatKyHoatDong> GetAll(DateTime tu, DateTime den, string tuKhoa,
            int? maTK, string tenDangNhap, bool chiDangNhap)
        {
            string where = BuildFilter(tu, den, tuKhoa, maTK, tenDangNhap, chiDangNhap, out var p);
            var rows = Query("SELECT * FROM NhatKyHoatDong" + where +
                " ORDER BY ThoiGian DESC, MaNhatKy DESC LIMIT 1000", p);
            var list = new List<NhatKyHoatDong>();
            foreach (DataRow r in rows.Rows)
            {
                list.Add(new NhatKyHoatDong
                {
                    MaNhatKy = ToInt(r["MaNhatKy"]),
                    MaTK = r.IsNull("MaTK") ? (int?)null : ToInt(r["MaTK"]),
                    TenDangNhap = r["TenDangNhap"].ToString(),
                    HanhDong = r["HanhDong"].ToString(),
                    DoiTuong = r["DoiTuong"].ToString(),
                    ChiTiet = r["ChiTiet"].ToString(),
                    KetQua = r["KetQua"].ToString(),
                    ThoiGianXuLyMs = ToInt(r["ThoiGianXuLyMs"]),
                    ThoiGian = Convert.ToDateTime(r["ThoiGian"])
                });
            }
            return list;
        }

        public DataTable GetHieuSuat(DateTime tu, DateTime den, string tuKhoa,
            int? maTK, string tenDangNhap, bool chiDangNhap)
        {
            string where = BuildFilter(tu, den, tuKhoa, maTK, tenDangNhap, chiDangNhap, out var p);
            return Query(@"SELECT HanhDong, COUNT(*) AS SoLan,
                                  ROUND(AVG(ThoiGianXuLyMs),1) AS TrungBinhMs,
                                  MIN(ThoiGianXuLyMs) AS NhanhNhatMs,
                                  MAX(ThoiGianXuLyMs) AS ChamNhatMs,
                                  SUM(CASE WHEN KetQua='THAT_BAI' THEN 1 ELSE 0 END) AS SoLoi
                           FROM NhatKyHoatDong" + where + " GROUP BY HanhDong ORDER BY SoLan DESC, HanhDong", p);
        }

        internal static string BuildFilter(DateTime tu, DateTime den, string tuKhoa,
            int? maTK, string tenDangNhap, bool chiDangNhap, out MySqlParameter[] parameters)
        {
            string sql = " WHERE ThoiGian >= @Tu AND ThoiGian < @Den";
            var p = new List<MySqlParameter>
            {
                new MySqlParameter("@Tu", tu.Date), new MySqlParameter("@Den", den.Date.AddDays(1))
            };
            if (chiDangNhap) sql += " AND HanhDong = 'Đăng nhập'";
            if (maTK.HasValue)
            {
                sql += " AND (MaTK = @MaTK OR (MaTK IS NULL AND HanhDong = 'Đăng nhập' AND KetQua = 'THAT_BAI' AND TenDangNhap = @Ten))";
                p.Add(new MySqlParameter("@MaTK", maTK.Value));
                p.Add(new MySqlParameter("@Ten", tenDangNhap ?? ""));
            }
            if (!string.IsNullOrWhiteSpace(tuKhoa))
            {
                sql += @" AND (LOCATE(@Kw, HanhDong) > 0 OR LOCATE(@Kw, DoiTuong) > 0
                           OR LOCATE(@Kw, TenDangNhap) > 0 OR LOCATE(@Kw, ChiTiet) > 0)";
                p.Add(new MySqlParameter("@Kw", tuKhoa.Trim()));
            }
            parameters = p.ToArray();
            return sql;
        }
    }
}
