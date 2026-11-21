using System;

namespace baitaplon.Models
{
    /// <summary>
    /// Đơn vị tính. Kế thừa BaseEntity, hiện thực IEntity (OOP - Interface/Kế thừa).
    /// </summary>
    public class DonViTinh : BaseEntity
    {
        public int MaDVT { get; set; }
        public override int Id { get { return MaDVT; } }
        public override string DisplayName { get { return TenDVT; } }

        public string TenDVT { get; set; }
        public string MoTa { get; set; }
    }
}
