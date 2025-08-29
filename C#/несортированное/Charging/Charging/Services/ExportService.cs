using Charging.Models;
using PdfSharp.Pdf;
using PdfSharp.Drawing;
using System.Collections.Generic;
using ClosedXML.Excel;

namespace Charging.Services
{
    public static class ExportService
    {
        public static void ExportToPdf(List<Equipment> equipment, string filePath)
        {
            var document = new PdfDocument();
            var page = document.AddPage();
            var gfx = XGraphics.FromPdfPage(page);
            var titleFont = new XFont("Arial", 16, XFontStyle.Bold);
            var headerFont = new XFont("Arial", 12, XFontStyle.Bold);
            var regularFont = new XFont("Arial", 10);

            // Заголовок
            gfx.DrawString("Отчет по зарядке оборудования", titleFont, XBrushes.Black,
                new XRect(0, 20, page.Width, page.Height), XStringFormats.TopCenter);

            // Заголовки таблицы
            int yPos = 60;
            gfx.DrawString("№", headerFont, XBrushes.Black, 50, yPos);
            gfx.DrawString("Наименование", headerFont, XBrushes.Black, 80, yPos);
            gfx.DrawString("Дата зарядки", headerFont, XBrushes.Black, 250, yPos);
            gfx.DrawString("Статус", headerFont, XBrushes.Black, 400, yPos);

            yPos += 20;

            // Данные
            int index = 1;
            foreach (var item in equipment)
            {
                gfx.DrawString(index.ToString(), regularFont, XBrushes.Black, 50, yPos);
                gfx.DrawString(item.Name, regularFont, XBrushes.Black, 80, yPos);
                gfx.DrawString(item.NextChargeDate.ToShortDateString(), regularFont, XBrushes.Black, 250, yPos);
                gfx.DrawString(item.IsOverdue ? "ПРОСРОЧЕНО" : item.NeedsCharging ? "Требует зарядки" : "ОК",
                    regularFont,
                    item.IsOverdue ? XBrushes.Red : item.NeedsCharging ? XBrushes.Orange : XBrushes.Green,
                    400, yPos);

                yPos += 20;
                index++;

                if (yPos > page.Height - 50)
                {
                    page = document.AddPage();
                    gfx = XGraphics.FromPdfPage(page);
                    yPos = 20;
                }
            }

            document.Save(filePath);
        }

        public static void ExportToExcel(List<Equipment> equipment, string filePath)
        {
            using (var workbook = new XLWorkbook())
            {
                var worksheet = workbook.Worksheets.Add("Оборудование");

                // Заголовки
                worksheet.Cell(1, 1).Value = "№";
                worksheet.Cell(1, 2).Value = "Категория";
                worksheet.Cell(1, 3).Value = "Наименование";
                worksheet.Cell(1, 4).Value = "Модель";
                worksheet.Cell(1, 5).Value = "Последняя зарядка";
                worksheet.Cell(1, 6).Value = "Следующая зарядка";
                worksheet.Cell(1, 7).Value = "Статус";

                // Стиль заголовков
                var headerRange = worksheet.Range(1, 1, 1, 7);
                headerRange.Style.Font.Bold = true;
                headerRange.Style.Fill.BackgroundColor = XLColor.LightGray;

                // Данные
                int row = 2;
                foreach (var item in equipment)
                {
                    worksheet.Cell(row, 1).Value = row - 1;
                    worksheet.Cell(row, 2).Value = item.Category;
                    worksheet.Cell(row, 3).Value = item.Name;
                    worksheet.Cell(row, 4).Value = item.Model;
                    worksheet.Cell(row, 5).Value = item.LastChargeDate;
                    worksheet.Cell(row, 6).Value = item.NextChargeDate;

                    var statusCell = worksheet.Cell(row, 7);
                    statusCell.Value = item.IsOverdue ? "ПРОСРОЧЕНО" : item.NeedsCharging ? "Требует зарядки" : "ОК";

                    if (item.IsOverdue)
                        statusCell.Style.Font.FontColor = XLColor.Red;
                    else if (item.NeedsCharging)
                        statusCell.Style.Font.FontColor = XLColor.Orange;
                    else
                        statusCell.Style.Font.FontColor = XLColor.Green;

                    row++;
                }

                // Автоширина колонок
                worksheet.Columns().AdjustToContents();

                workbook.SaveAs(filePath);
            }
        }
    }
}