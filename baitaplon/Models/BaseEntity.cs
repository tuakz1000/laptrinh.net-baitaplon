using System;

namespace baitaplon.Models
{
    /// <summary>
    /// Lớp cơ sở cho các thực thể nghiệp vụ (OOP - Kế thừa).
    /// Mọi đối tượng kế thừa đều có mã, tên hiển thị, trạng thái và ngày tạo/cập nhật.
    /// </summary>
    public abstract class BaseEntity : IEntity, IAuditable
    {
        public abstract int Id { get; }
        public abstract string DisplayName { get; }

        public int TrangThai { get; set; }
        public DateTime NgayTao { get; set; }
        public DateTime NgayCapNhat { get; set; }

        protected BaseEntity()
        {
            TrangThai = 1;
            NgayTao = DateTime.Now;
            NgayCapNhat = DateTime.Now;
        }
    }
}
