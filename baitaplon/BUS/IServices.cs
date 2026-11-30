using System;
using System.Collections.Generic;
using System.Data;
using baitaplon.Models;

namespace baitaplon.BUS
{
    /// <summary>Hợp đồng nghiệp vụ đăng nhập (OOP - Interface).</summary>
    public interface IAuthService
    {
        TaiKhoan DangNhap(string tenDangNhap, string matKhau);
    }

    /// <summary>Hợp đồng nhật ký người dùng / log / hiệu năng nghiệp vụ (OOP - Interface).</summary>
    public interface INhatKyService
    {
        bool Ghi(NhatKyHoatDong nk);
        List<NhatKyHoatDong> GetAll(DateTime tu, DateTime den, string tuKhoa,
            int? maTK, string tenDangNhap, bool chiDangNhap);
        DataTable GetHieuSuat(DateTime tu, DateTime den, string tuKhoa,
            int? maTK, string tenDangNhap, bool chiDangNhap);
    }

    /// <summary>Hợp đồng thống kê phục vụ báo cáo (OOP - Interface).</summary>
    public interface IThongKeService
    {
        DataTable GetThongKeNhapXuatTheoThang(int nam);
        DataTable GetTonKhoTuView();
        DataTable GetTopSanPhamTonKho(int top);
    }

    /// <summary>Hợp đồng phiếu nhập/xuất dùng chung (OOP - Interface + Đa hình).</summary>
    public interface IPhieuChungTuBUS
    {
        IPhieuChungTu GetPhieu(int maPhieu);
        void XacNhanPhieu(int maPhieu);
        void HuyPhieu(int maPhieu);
    }
}
