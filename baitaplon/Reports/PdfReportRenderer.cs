using System;
using System.IO;
using iTextSharp.text;
using iTextSharp.text.pdf;

namespace baitaplon.Reports
{
    /// <summary>Bộ xuất PDF bằng iTextSharp (IReportRenderer).</summary>
    public class PdfReportRenderer : IReportRenderer
    {
        public string DinhDang { get { return "PDF"; } }
        public string MoRong { get { return ".pdf"; } }
        public bool SanSang { get { return true; } }

        public void Xuat(BangBaoCao bc, string duongDan)
        {
            BaseFont bf = BaseFont.CreateFont(@"C:\Windows\Fonts\arial.ttf", BaseFont.IDENTITY_H, BaseFont.EMBEDDED);
            Font fTieuDe = new Font(bf, 14, Font.BOLD);
            Font fPhuDe = new Font(bf, 9);
            Font fDau = new Font(bf, 9, Font.BOLD);
            Font fO = new Font(bf, 9);

            using (FileStream fs = new FileStream(duongDan, FileMode.Create))
            {
                Document doc = new Document(PageSize.A4.Rotate(), 24, 24, 24, 24);
                PdfWriter.GetInstance(doc, fs);
                doc.Open();

                Paragraph t = new Paragraph(bc.TieuDe, fTieuDe) { Alignment = Element.ALIGN_CENTER, SpacingAfter = 6f };
                doc.Add(t);
                if (!string.IsNullOrEmpty(bc.PhuDe))
                    doc.Add(new Paragraph(bc.PhuDe, fPhuDe) { Alignment = Element.ALIGN_CENTER, SpacingAfter = 12f });

                PdfPTable table = new PdfPTable(Math.Max(1, bc.Cot.Count)) { WidthPercentage = 100 };
                float[] w = new float[bc.Cot.Count];
                for (int i = 0; i < bc.Cot.Count; i++) w[i] = bc.Cot[i].TyLe;
                if (w.Length > 1) table.SetWidths(w);

                foreach (CotBaoCao c in bc.Cot)
                {
                    PdfPCell cell = new PdfPCell(new Phrase(c.TieuDe, fDau))
                    {
                        BackgroundColor = new BaseColor(25, 118, 210),
                        HorizontalAlignment = Element.ALIGN_CENTER,
                        Padding = 5
                    };
                    cell.Phrase.Font.Color = BaseColor.WHITE;
                    table.AddCell(cell);
                }
                foreach (string[] dong in bc.Dong)
                {
                    for (int i = 0; i < bc.Cot.Count; i++)
                    {
                        string giaTri = i < dong.Length ? dong[i] : "";
                        table.AddCell(new PdfPCell(new Phrase(giaTri ?? "", fO))
                        {
                            Padding = 4,
                            HorizontalAlignment = bc.Cot[i].CanPhai ? Element.ALIGN_RIGHT : Element.ALIGN_LEFT
                        });
                    }
                }
                doc.Add(table);
                doc.Add(new Paragraph("Xuất lúc " + DateTime.Now.ToString("dd/MM/yyyy HH:mm"), fPhuDe)
                {
                    Alignment = Element.ALIGN_RIGHT,
                    SpacingBefore = 12f
                });
                doc.Close();
            }
        }
    }
}
