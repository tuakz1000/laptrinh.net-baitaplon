using System;

namespace baitaplon.Models
{
    /// <summary>
    /// Sản phẩm. Kế thừa BaseEntity, hiện thực IEntity (OOP - Interface/Kế thừa).
    /// </summary>
    public class SanPham : BaseEntity
    {
        public int MaSP { get; set; }
        public override int Id { get { return MaSP; } }
        public override string DisplayName { get { return TenSP; } }

        public string MaSPCode { get; set; }
        public string TenSP { get; set; }
        public int? MaDanhMuc { get; set; }
        public int? MaDVT { get; set; }
        public decimal GiaNhap { get; set; }
        public decimal GiaBan { get; set; }
        public int SoLuongTon { get; set; }
        public int TonToiThieu { get; set; }
        public string HinhAnh { get; set; }
        public string MoTa { get; set; }

        // Navigation properties
        public string TenDanhMuc { get; set; }
        public string TenDVT { get; set; }

        // Kết tập (has-a): sản phẩm thuộc một danh mục và một đơn vị tính
        public DanhMuc DanhMuc { get; set; }
        public DonViTinh DonViTinh { get; set; }
    }
}
