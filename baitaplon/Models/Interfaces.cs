using System;

namespace baitaplon.Models
{
    /// <summary>
    /// Đối tượng có trạng thái + dấu thời gian (OOP - Interface).
    /// BaseEntity hiện thực interface này nên mọi entity đều dùng được.
    /// </summary>
    public interface IAuditable
    {
        int TrangThai { get; set; }
        DateTime NgayTao { get; set; }
        DateTime NgayCapNhat { get; set; }
    }

    /// <summary>
    /// Đối tác (nhà cung cấp / khách hàng) - dùng chung cho combobox, báo cáo (OOP - Interface).
    /// </summary>
    public interface IDoiTac : IEntity
    {
        string SoDienThoai { get; }
        string Email { get; }
    }

    /// <summary>
    /// Hợp đồng chung của phiếu nhập / phiếu xuất (OOP - Interface + Kết tập).
    /// Nhờ vậy in phiếu, kiểm tra trạng thái chỉ cần một kiểu tham số.
    /// </summary>
    public interface IPhieuChungTu : IAuditable
    {
        string SoPhieu { get; }
        DateTime NgayLap { get; }
        decimal TongTien { get; }
        /// <summary>Số dòng chi tiết (kết tập: phiếu chứa danh sách chi tiết)</summary>
        int SoDongChiTiet { get; }
        bool DaXacNhan { get; }
    }
}
