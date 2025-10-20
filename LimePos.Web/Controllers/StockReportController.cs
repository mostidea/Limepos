using iTextSharp.text;
using iTextSharp.text.pdf;
using LimePos.Infrastructure.Persistence;
using Microsoft.AspNetCore.Mvc;
using OfficeOpenXml;
using System.ComponentModel;
using System.IO;
using System.Linq;
using System.Reflection.Metadata;

namespace LimePos.Web.Controllers
{
    public class StockReportController : Controller
    {
        private readonly AppDbContext _context;

        public StockReportController(AppDbContext context)
        {
            _context = context;
        }

        // 📊 Ana Sayfa (Filtreli Rapor)
        public IActionResult CountDifference(DateTime? startDate, DateTime? endDate)
        {
            var query = _context.StockCounts.AsQueryable();

            if (!startDate.HasValue)
                startDate = DateTime.Today;

            if (!endDate.HasValue)
                endDate = DateTime.Today;

            var report = query
                .Select(x => new
                {
                    x.ProductName,
                    x.Category,
                    x.SystemQuantity,
                    x.CountedQuantity,
                    Difference = x.CountedQuantity - x.SystemQuantity,
                    x.CreatedAt
                })
                .OrderByDescending(x => x.CreatedAt)
                .ToList();

            ViewBag.StartDate = startDate?.ToString("yyyy-MM-dd");
            ViewBag.EndDate = endDate?.ToString("yyyy-MM-dd");

            return View(report);
        }

        // 📄 PDF Export
        public IActionResult ExportPdf()
        {
            var report = _context.StockCounts
                .Select(x => new
                {
                    x.ProductName,
                    x.Category,
                    x.SystemQuantity,
                    x.CountedQuantity,
                    Difference = x.CountedQuantity - x.SystemQuantity
                }).ToList();

            using var stream = new MemoryStream();
            var doc = new iTextSharp.text.Document(iTextSharp.text.PageSize.A4, 25, 25, 25, 25);

            var writer = PdfWriter.GetInstance(doc, stream);
            doc.Open();

            var titleFont = FontFactory.GetFont(FontFactory.HELVETICA_BOLD, 16);
            var cellFont = FontFactory.GetFont(FontFactory.HELVETICA, 10);

            doc.Add(new Paragraph("Sayım Farkı Raporu", titleFont));
            doc.Add(new Paragraph($"Tarih: {DateTime.Now:dd.MM.yyyy}\n\n"));

            var table = new PdfPTable(5) { WidthPercentage = 100 };
            table.AddCell("Ürün Adı");
            table.AddCell("Kategori");
            table.AddCell("Sistem Miktarı");
            table.AddCell("Sayım Miktarı");
            table.AddCell("Fark");

            foreach (var item in report)
            {
                table.AddCell(new Phrase(item.ProductName, cellFont));
                table.AddCell(new Phrase(item.Category, cellFont));
                table.AddCell(new Phrase(item.SystemQuantity.ToString("N2"), cellFont));
                table.AddCell(new Phrase(item.CountedQuantity.ToString("N2"), cellFont));
                table.AddCell(new Phrase(item.Difference.ToString("N2"), cellFont));
            }

            doc.Add(table);
            doc.Close();

            return File(stream.ToArray(), "application/pdf", $"SayimRaporu_{DateTime.Now:yyyyMMdd}.pdf");
        }

        public IActionResult ExportExcel()
        {
            using var package = new ExcelPackage();
            var worksheet = package.Workbook.Worksheets.Add("Sayım Farkı Raporu");

            worksheet.Cells[1, 1].Value = "Ürün Adı";
            worksheet.Cells[1, 2].Value = "Kategori";
            worksheet.Cells[1, 3].Value = "Sistem Miktarı";
            worksheet.Cells[1, 4].Value = "Sayım Miktarı";
            worksheet.Cells[1, 5].Value = "Fark";

            var report = _context.StockCounts.ToList();
            int row = 2;
            foreach (var item in report)
            {
                worksheet.Cells[row, 1].Value = item.ProductName;
                worksheet.Cells[row, 2].Value = item.Category;
                worksheet.Cells[row, 3].Value = item.SystemQuantity;
                worksheet.Cells[row, 4].Value = item.CountedQuantity;
                worksheet.Cells[row, 5].Value = item.CountedQuantity - item.SystemQuantity;
                row++;
            }

            worksheet.Cells.AutoFitColumns();

            string fileName = $"SayimRaporu_{DateTime.Now:ddMMyyyy_HHmm}.xlsx";
            var stream = new MemoryStream(package.GetAsByteArray());
            return File(stream,
                "application/vnd.openxmlformats-officedocument.spreadsheetml.sheet",
                fileName);
        }

    }
}
