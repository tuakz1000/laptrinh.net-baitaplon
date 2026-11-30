using System;

namespace baitaplon.Models
{
    /// <summary>
    /// Tài khoản đăng nhập. Kế thừa BaseEntity (OOP - Kế thừa).
    /// </summary>
    public class TaiKhoan : BaseEntity
    {
        public int MaTK { get; set; }
        public override int Id { get { return MaTK; } }
        public override string DisplayName { get { return TenDangNhap; } }

        public string TenDangNhap { get; set; }
        public string MatKhau { get; set; }
        public int? MaNV { get; set; }
        public int MaVaiTro { get; set; }

        // Navigation properties
        public string TenNhanVien { get; set; }
        public string TenVaiTro { get; set; }

        // Kết tập (has-a): tài khoản gắn với một nhân viên và một vai trò
        public NhanVien NhanVien { get; set; }
        public VaiTro VaiTro { get; set; }
    }
}
