using System;
using System.Collections.Generic;
using System.Data;

namespace baitaplon.Reports
{
    /// <summary>Một cột của bảng báo cáo.</summary>
    public class CotBaoCao
    {
        public string TieuDe { get; set; }
        public float TyLe { get; set; }          // tỉ lệ độ rộng cột
        public bool CanPhai { get; set; }

        public CotBaoCao(string tieuDe, float tyLe, bool canPhai = false)
        {
            TieuDe = tieuDe;
            TyLe = tyLe;
            CanPhai = canPhai;
        }
    }

    /// <summary>
    /// Dữ liệu báo cáo trung lập: mọi bộ xuất (PDF / Crystal) đều nhận cùng một kiểu.
    /// </summary>
    public class BangBaoCao
    {
        public string TieuDe { get; set; }
        public string PhuDe { get; set; }
        public List<CotBaoCao> Cot { get; set; }
        public List<string[]> Dong { get; set; }

        public BangBaoCao()
        {
            Cot = new List<CotBaoCao>();
            Dong = new List<string[]>();
        }

        /// <summary>Chuyển sang DataTable khi cần gán nguồn dữ liệu cho Crystal Report.</summary>
        public DataTable ToDataTable(string tenBang = "BaoCao")
        {
            var dt = new DataTable(tenBang);
            for (int i = 0; i < 4; i++)
                dt.Columns.Add("Cot" + i, typeof(string));
            foreach (string[] dong in Dong)
            {
                var row = dt.NewRow();
                for (int i = 0; i < 4; i++)
                    row[i] = i < dong.Length ? (dong[i] ?? "") : "";
                dt.Rows.Add(row);
            }
            return dt;
        }
    }
}
