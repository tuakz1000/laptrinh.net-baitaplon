using System;

namespace baitaplon.Models
{
    /// <summary>
    /// Nhật ký hoạt động người dùng (Audit log) - chỉ Admin xem.
    /// Cũng lưu thời gian xử lý để đánh giá hiệu năng nghiệp vụ.
    /// </summary>
    public class NhatKyHoatDong
    {
        public int MaNhatKy { get; set; }
        public int? MaTK { get; set; }
        public string TenDangNhap { get; set; }
        public string HanhDong { get; set; }
        public string DoiTuong { get; set; }
        public string ChiTiet { get; set; }
        public string KetQua { get; set; }
        public int ThoiGianXuLyMs { get; set; }
        public DateTime ThoiGian { get; set; }
    }
}
