using ClosedXML.Excel;
using Inventory.Model;
using System.IO;

namespace Inventory.Services
{
    public class ExcelImportExportService
    {
        public void ExportToExcel(List<InventoryItem> items, string filePath)
        {
            using var workbook = new XLWorkbook();
            var worksheet = workbook.Worksheets.Add("Inventory");

            worksheet.Cell(1, 1).Value = "Inventory Number";
            worksheet.Cell(1, 2).Value = "Name";
            worksheet.Cell(1, 3).Value = "Serial Number";
            worksheet.Cell(1, 4).Value = "Location";
            worksheet.Cell(1, 5).Value = "Responsible";
            worksheet.Cell(1, 6).Value = "Contacts";
            worksheet.Cell(1, 7).Value = "Comment";
            worksheet.Cell(1, 8).Value = "Price";

            var headerRange = worksheet.Range(1, 1, 1, 8);
            headerRange.Style.Font.Bold = true;
            headerRange.Style.Fill.BackgroundColor = XLColor.LightBlue;
            headerRange.Style.Alignment.Horizontal = XLAlignmentHorizontalValues.Center;

            int row = 2;

            foreach (var item in items)
            {
                worksheet.Cell(row, 1).Value = item.InventoryNumber;
                worksheet.Cell(row, 2).Value = item.Name;
                worksheet.Cell(row, 3).Value = item.SerialNumber;
                worksheet.Cell(row, 4).Value = item.Location;
                worksheet.Cell(row, 5).Value = item.Responsible;
                worksheet.Cell(row, 6).Value = item.Contacts;
                worksheet.Cell(row, 7).Value = item.Comment;
                worksheet.Cell(row, 8).Value = item.Price;
                row++;
            }

            worksheet.Columns().AdjustToContents();
            workbook.SaveAs(filePath);
        }

        public List<InventoryItem> ImportFromExcel(string filePath)
        {
            var items = new List<InventoryItem>();

            if (!File.Exists(filePath))
            {
                throw new FileNotFoundException("Excel file not found", filePath);
            }
            // Відкриваємо файл Excel і переглядаємо дані
            using (var workbook = new XLWorkbook(filePath))
            {
                var worksheet = workbook.Worksheet(1);

                if (worksheet == null)
                {
                    throw new InvalidOperationException("Excel file does not contain any worksheets");
                }

                var range = worksheet.RangeUsed();

                if (range == null)
                {
                    return items;
                }

                var rows = range.RowsUsed().Skip(1);
                // Читаємо дані з кожного рядка і створюємо об'єкти InventoryItem

                foreach (var row in rows)
                {
                    var item = new InventoryItem
                    {
                        InventoryNumber = row.Cell(1).GetString().Trim(),
                        Name = row.Cell(2).GetString().Trim(),
                        SerialNumber = row.Cell(3).GetString().Trim(),
                        Location = row.Cell(4).GetString().Trim(),
                        Responsible = row.Cell(5).GetString().Trim(),
                        Contacts = row.Cell(6).GetString().Trim(),
                        Comment = row.Cell(7).GetString().Trim(),
                        Price = row.Cell(8).GetValue<decimal>()
                    };
                    // Перевіряємо, що обов'язкові поля не пусті
                    if (!string.IsNullOrWhiteSpace(item.InventoryNumber) &&
                        !string.IsNullOrWhiteSpace(item.Name))
                    {
                        items.Add(item);
                    }
                }
            }

            return items;
        }

        public bool IsValidExcelFile(string filePath)
        {
            if (!File.Exists(filePath))
            {
                return false;
            }

            var extension = Path.GetExtension(filePath).ToLower();
            return extension == ".xlsx" || extension == ".xls";
        }
    }
}
