using System;

namespace baitaplon.Models
{
    /// <summary>
    /// Khách hàng. Kế thừa BaseEntity, hiện thực IEntity (OOP - Interface/Kế thừa).
    /// </summary>
    public class KhachHang : BaseEntity, IDoiTac
    {
        public int MaKH { get; set; }
        public override int Id { get { return MaKH; } }
        public override string DisplayName { get { return TenKH; } }

        public string TenKH { get; set; }
        public string SoDienThoai { get; set; }
        public string Email { get; set; }
        public string DiaChi { get; set; }
        public string MoTa { get; set; }
    }
}
