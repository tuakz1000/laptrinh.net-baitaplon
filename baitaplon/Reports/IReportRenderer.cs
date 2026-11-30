namespace baitaplon.Reports
{
    /// <summary>
    /// Hợp đồng xuất báo cáo (OOP - Interface). PDF và Crystal cùng hiện thực interface này
    /// nên nút in chỉ cần làm việc với IReportRenderer.
    /// </summary>
    public interface IReportRenderer
    {
        /// <summary>Tên định dạng, dùng cho hộp thoại lưu file.</summary>
        string DinhDang { get; }

        string MoRong { get; }

        /// <summary>Bộ xuất này có dùng được trên máy hiện tại không.</summary>
        bool SanSang { get; }

        void Xuat(BangBaoCao baoCao, string duongDan);
    }
}
