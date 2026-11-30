using System;
using System.Diagnostics;
using System.IO;
using System.Text;
using baitaplon.BUS;
using baitaplon.Models;

namespace baitaplon.Helpers
{
    /// <summary>
    /// Ghi log nghiệp vụ (file log) + nhật ký người dùng (DB) + đo hiệu năng.
    /// Gọi từ GUI/BUS mỗi khi có thao tác quan trọng.
    /// </summary>
    public static class AppLogger
    {
        private static readonly object Khoa = new object();
        private static readonly NhatKyHoatDongBUS Bus = new NhatKyHoatDongBUS();

        private static string ThuMucLog
        {
            get { return Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "logs"); }
        }

        /// <summary>Ghi ra file log văn bản theo ngày (log địa phương).</summary>
        public static void GhiLogTep(string capDo, string hanhDong, string chiTiet)
        {
            GhiLogTepCho(TaiKhoanBUS.CurrentUser?.TenDangNhap, capDo, hanhDong, chiTiet);
        }

        private static void GhiLogTepCho(string ten, string capDo, string hanhDong, string chiTiet)
        {
            try
            {
                lock (Khoa)
                {
                    if (!Directory.Exists(ThuMucLog)) Directory.CreateDirectory(ThuMucLog);
                    string file = Path.Combine(ThuMucLog, "log-" + DateTime.Now.ToString("yyyyMMdd") + ".txt");
                    string nguoiDung = string.IsNullOrEmpty(ten) ? "(chưa đăng nhập)" : MotDong(CatNgan(ten, 50));
                    string dong = string.Format("{0:dd/MM/yyyy HH:mm:ss}\t{1}\t{2}\t{3}\t{4}",
                        DateTime.Now, capDo, nguoiDung, hanhDong, MotDong(CatNgan(chiTiet, 500)));
                    File.AppendAllText(file, dong + Environment.NewLine, Encoding.UTF8);
                }
            }
            catch
            {
                // Không được làm lỗi nghiệp vụ vì lỗi ghi log
            }
        }

        /// <summary>Ghi nhật ký vào database (qua stored procedure) và file log.</summary>
        public static void GhiNhatKy(string hanhDong, string doiTuong, string chiTiet, string ketQua, int thoiGianMs)
        {
            TaiKhoan tk = TaiKhoanBUS.CurrentUser;
            var nk = new NhatKyHoatDong
            {
                MaTK = tk == null ? (int?)null : tk.MaTK,
                TenDangNhap = tk == null ? "" : tk.TenDangNhap,
                HanhDong = hanhDong,
                DoiTuong = doiTuong,
                ChiTiet = chiTiet,
                KetQua = ketQua,
                ThoiGianXuLyMs = thoiGianMs < 0 ? 0 : thoiGianMs,
                ThoiGian = DateTime.Now
            };
            Bus.Ghi(nk);
            GhiLogTep(ketQua, hanhDong, chiTiet + " | " + thoiGianMs + "ms");
        }

        /// <summary>Ghi nhật ký cho một tài khoản xác định (dùng khi chưa đặt CurrentUser, VD đăng nhập sai).</summary>
        public static void GhiNhatKyThuocVe(int? maTK, string tenDangNhap, string hanhDong,
            string doiTuong, string chiTiet, string ketQua, int thoiGianMs)
        {
            var nk = new NhatKyHoatDong
            {
                MaTK = maTK,
                TenDangNhap = tenDangNhap,
                HanhDong = hanhDong,
                DoiTuong = doiTuong,
                ChiTiet = chiTiet,
                KetQua = ketQua,
                ThoiGianXuLyMs = thoiGianMs < 0 ? 0 : thoiGianMs,
                ThoiGian = DateTime.Now
            };
            Bus.Ghi(nk);
            GhiLogTepCho(tenDangNhap, ketQua, hanhDong, CatNgan(chiTiet, 500) + " | " + nk.ThoiGianXuLyMs + "ms");
        }

        public static void ThanhCong(string hanhDong, string doiTuong, string chiTiet, int thoiGianMs)
        {
            GhiNhatKy(hanhDong, doiTuong, chiTiet, "THANH_CONG", thoiGianMs);
        }

        public static void ThatBai(string hanhDong, string doiTuong, string chiTiet, int thoiGianMs)
        {
            GhiNhatKy(hanhDong, doiTuong, chiTiet, "THAT_BAI", thoiGianMs);
        }

        /// <summary>
        /// Bọc một thao tác nghiệp vụ: tự đo thời gian (Stopwatch) và ghi nhật ký.
        /// </summary>
        public static T Do<T>(string hanhDong, string doiTuong, string chiTiet, Func<T> thaoTac)
        {
            Stopwatch sw = Stopwatch.StartNew();
            try
            {
                T ketQua = thaoTac();
                sw.Stop();
                ThanhCong(hanhDong, doiTuong, chiTiet, (int)sw.ElapsedMilliseconds);
                return ketQua;
            }
            catch
            {
                sw.Stop();
                ThatBai(hanhDong, doiTuong, chiTiet, (int)sw.ElapsedMilliseconds);
                throw;
            }
        }

        /// <summary>Phiên bản không trả kết quả của Do&lt;T&gt;.</summary>
        public static void Do(string hanhDong, string doiTuong, string chiTiet, Action thaoTac)
        {
            Do<object>(hanhDong, doiTuong, chiTiet, () => { thaoTac(); return null; });
        }

        private static string MotDong(string text)
        {
            return text.Replace((char)13, ' ').Replace((char)10, ' ').Replace((char)9, ' ');
        }

        private static string CatNgan(string text, int max)
        {
            if (string.IsNullOrEmpty(text)) return "";
            return text.Length <= max ? text : text.Substring(0, max) + "...";
        }
    }
}
