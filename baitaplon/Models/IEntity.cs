namespace baitaplon.Models
{
    /// <summary>
    /// Interface chung cho mọi đối tượng nghiệp vụ (OOP - Interface).
    /// </summary>
    public interface IEntity
    {
        /// <summary>Mã khóa chính (đa hình qua Id)</summary>
        int Id { get; }

        /// <summary>Tên hiển thị của đối tượng</summary>
        string DisplayName { get; }
    }
}
