using System;
using System.IO;
using System.Reflection;
using System.Text;

namespace baitaplon.Reports
{
    /// <summary>
    /// Cầu nối Crystal Reports (SAP Crystal Reports runtime cho .NET).
    /// Runtime được nạp bằng reflection nên project vẫn build/chạy bình thường
    /// khi máy chưa cài SAP Crystal Reports.
    ///
    /// Cách dùng đầy đủ:
    ///   1. Cài "SAP Crystal Reports, developer version for Microsoft Visual Studio".
    ///   2. Mở file Reports/Crystal/template.rpt bằng Crystal Reports designer.
    ///   3. Nguồn dữ liệu: DataSet "BaoCao", một DataTable cột Cot0..CotN
    ///      (xem Reports/README_Crystal.txt để biết cách bind).
    ///   4. Bấm "💠 Crystal" trên màn hình Báo cáo.
    /// </summary>
    public static class CrystalReportBridge
    {
        public const string DuongDanMau = @"Reports\Crystal\template.rpt";

        private static Assembly _engine;

        public static bool SanSang()
        {
            return TimEngine() != null;
        }

        public static bool CoMau()
        {
            return File.Exists(Path.Combine(AppDomain.CurrentDomain.BaseDirectory, DuongDanMau));
        }

        /// <summary>
        /// Xuất file báo cáo bằng Crystal. Trả null nếu thành công,
        /// ngược lại trả về lý do để GUI hiển thị.
        /// </summary>
        public static string Xuat(BangBaoCao bc, string duongDan)
        {
            if (!SanSang())
                return "Máy chưa cài SAP Crystal Reports runtime.\n" +
                       "Tải: https://www.sap.com/crystal-reports → Visual Studio download.";
            if (!CoMau())
                return "Chưa có file mẫu Crystal tại " + DuongDanMau + ".\n" +
                       "Xem Reports/README_Crystal.txt để tạo mẫu bằng Crystal designer.";

            try
            {
                Assembly engine = _engine;
                Type docType = engine.GetType("CrystalDecisions.CrystalReports.Engine.ReportDocument", true);
                object doc = Activator.CreateInstance(docType);
                try
                {
                    docType.GetMethod("Load", new[] { typeof(string) }).Invoke(doc,
                        new object[] { Path.Combine(AppDomain.CurrentDomain.BaseDirectory, DuongDanMau) });

                    docType.GetMethod("SetDataSource", new[] { typeof(System.Data.DataSet) }).Invoke(doc,
                        new object[] { new System.Data.DataSet("CrystalData") { Tables = { bc.ToDataTable() } } });

                    Type fmtType = docType.GetProperty("ExportOptions").PropertyType
                        .GetProperty("ExportFormatType").PropertyType;
                    object pdfFormat = Enum.Parse(fmtType, "PortableDocFormat");

                    docType.GetMethod("ExportToDisk", new[] { fmtType, typeof(string) }).Invoke(doc,
                        new object[] { pdfFormat, duongDan });
                    return null;
                }
                finally
                {
                    try { docType.GetMethod("Close", Type.EmptyTypes).Invoke(doc, null); }
                    finally { ((IDisposable)doc).Dispose(); }
                }
            }
            catch (Exception ex)
            {
                return "Crystal Report lỗi: " + (ex.InnerException ?? ex).Message;
            }
        }

        private static Assembly TimEngine()
        {
            if (_engine != null) return _engine;
            foreach (string ten in new[]
            {
                "CrystalDecisions.CrystalReports.Engine, Version=13.0.2000.0, Culture=neutral, PublicKeyToken=692fbea5521e1304",
                "CrystalDecisions.CrystalReports.Engine, Version=13.0.3500.0, Culture=neutral, PublicKeyToken=692fbea5521e1304",
                "CrystalDecisions.CrystalReports.Engine, Version=13.0.4000.0, Culture=neutral, PublicKeyToken=692fbea5521e1304",
                "CrystalDecisions.CrystalReports.Engine"
            })
            {
                try
                {
                    _engine = Assembly.Load(ten);
                    return _engine;
                }
                catch { }
            }
            return null;
        }

        /// <summary>Hướng dẫn hiển thị cho người dùng khi thiếu runtime/mẫu.</summary>
        public static string MoTa()
        {
            var sb = new StringBuilder();
            sb.AppendLine("Crystal Reports: " + (SanSang() ? "đã có runtime" : "chưa cài runtime"));
            sb.AppendLine("File mẫu template.rpt: " + (CoMau() ? "có" : "chưa có"));
            sb.AppendLine();
            sb.AppendLine("Cột dữ liệu mẫu: " + string.Join(", ", "Cot0..CotN"));
            return sb.ToString();
        }
    }
}
