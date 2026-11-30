namespace baitaplon.Models
{
    /// <summary>
    /// Nhân viên. Kế thừa BaseEntity (OOP - Kế thừa), hiện thực IEntity + IAuditable.
    /// </summary>
    public class NhanVien : BaseEntity
    {
        public int MaNV { get; set; }
        public override int Id { get { return MaNV; } }
        public override string DisplayName { get { return HoTen; } }

        public string HoTen { get; set; }
        public string GioiTinh { get; set; }
        public System.DateTime? NgaySinh { get; set; }
        public string SoDienThoai { get; set; }
        public string Email { get; set; }
        public string DiaChi { get; set; }
        public string ChucVu { get; set; }
    }
}
