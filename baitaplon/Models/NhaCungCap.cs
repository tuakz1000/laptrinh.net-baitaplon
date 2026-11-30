using System;

namespace baitaplon.Models
{
    /// <summary>
    /// Nhà cung cấp. Kế thừa BaseEntity, hiện thực IEntity (OOP - Interface/Kế thừa).
    /// </summary>
    public class NhaCungCap : BaseEntity, IDoiTac
    {
        public int MaNCC { get; set; }
        public override int Id { get { return MaNCC; } }
        public override string DisplayName { get { return TenNCC; } }

        public string TenNCC { get; set; }
        public string NguoiLienHe { get; set; }
        public string SoDienThoai { get; set; }
        public string Email { get; set; }
        public string DiaChi { get; set; }
        public string MoTa { get; set; }
    }
}
