using System;
using System.Collections.Generic;
using System.Data;
using baitaplon.DAL;
using baitaplon.Models;

namespace baitaplon.BUS
{
    /// <summary>
    /// Nghiệp vụ nhật ký hoạt động / lịch sử đăng nhập / hiệu năng nghiệp vụ.
    /// Hiện thực INhatKyService (OOP - Interface).
    /// </summary>
    public class NhatKyHoatDongBUS : INhatKyService
    {
        private readonly NhatKyHoatDongDAL _dal = new NhatKyHoatDongDAL();

        public bool Ghi(NhatKyHoatDong nk)
        {
            return _dal.Ghi(nk);
        }

        private static void KiemTraQuyen(DateTime tu, DateTime den)
        {
            if (TaiKhoanBUS.CurrentUser == null || !TaiKhoanBUS.HasPermission("XEM_NHAT_KY"))
                throw new UnauthorizedAccessException("Bạn không có quyền xem nhật ký hệ thống.");
            if (tu.Date > den.Date) throw new ArgumentException("Từ ngày phải nhỏ hơn hoặc bằng Đến ngày.");
        }

        public List<NhatKyHoatDong> GetAll(DateTime tu, DateTime den, string tuKhoa,
            int? maTK, string tenDangNhap, bool chiDangNhap)
        {
            KiemTraQuyen(tu, den);
            return _dal.GetAll(tu, den, tuKhoa, maTK, tenDangNhap, chiDangNhap);
        }

        public DataTable GetHieuSuat(DateTime tu, DateTime den, string tuKhoa,
            int? maTK, string tenDangNhap, bool chiDangNhap)
        {
            KiemTraQuyen(tu, den);
            return _dal.GetHieuSuat(tu, den, tuKhoa, maTK, tenDangNhap, chiDangNhap);
        }
    }
}
