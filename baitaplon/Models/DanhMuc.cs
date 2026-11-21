using System;

namespace baitaplon.Models
{
    /// <summary>
    /// Danh mục sản phẩm. Kế thừa BaseEntity, hiện thực IEntity (OOP - Interface/Kế thừa).
    /// </summary>
    public class DanhMuc : BaseEntity
    {
        public int MaDanhMuc { get; set; }
        public override int Id { get { return MaDanhMuc; } }
        public override string DisplayName { get { return TenDanhMuc; } }

        public string TenDanhMuc { get; set; }
        public string MoTa { get; set; }
    }
}
