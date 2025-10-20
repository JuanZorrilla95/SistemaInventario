using ClosedXML.Excel;
using iTextSharp.text;
using iTextSharp.text.pdf;
using SistemaInventario.Models;

namespace SistemaInventario.Services
{
    public class ExportService
    {
        // Exporta productos a Excel
        public byte[] ExportarProductosExcel(List<Producto> productos)
        {
            using var workbook = new XLWorkbook();
            var worksheet = workbook.Worksheets.Add("Productos");

    
            worksheet.Cell(1, 1).Value = "ID";
            worksheet.Cell(1, 2).Value = "Nombre";
            worksheet.Cell(1, 3).Value = "Descripción";
            worksheet.Cell(1, 4).Value = "Categoría";
            worksheet.Cell(1, 5).Value = "Precio";
            worksheet.Cell(1, 6).Value = "Stock";
            worksheet.Cell(1, 7).Value = "Fecha Registro";

            var headerRange = worksheet.Range("A1:G1");
            headerRange.Style.Font.Bold = true;
            headerRange.Style.Fill.BackgroundColor = XLColor.LightBlue;
            headerRange.Style.Alignment.Horizontal = XLAlignmentHorizontalValues.Center;

            // Datos
            int row = 2;
            foreach (var producto in productos)
            {
                worksheet.Cell(row, 1).Value = producto.Id;
                worksheet.Cell(row, 2).Value = producto.Nombre;
                worksheet.Cell(row, 3).Value = producto.Descripcion ?? "";
                worksheet.Cell(row, 4).Value = producto.Categoria?.Nombre ?? "";
                worksheet.Cell(row, 5).Value = producto.Precio;
                worksheet.Cell(row, 6).Value = producto.Stock;
                worksheet.Cell(row, 7).Value = producto.FechaRegistro.ToString("dd/MM/yyyy");

                // Resaltar stock bajo
                if (producto.Stock <= 10)
                {
                    worksheet.Range($"A{row}:G{row}").Style.Fill.BackgroundColor = XLColor.LightPink;
                }

                row++;
            }

            // Ajustar columnas
            worksheet.Columns().AdjustToContents();

            using var stream = new MemoryStream();
            workbook.SaveAs(stream);
            return stream.ToArray();
        }

        // Exporta productos a PDF
        public byte[] ExportarProductosPDF(List<Producto> productos)
        {
            using var stream = new MemoryStream();
            var document = new Document(PageSize.A4.Rotate());
            PdfWriter.GetInstance(document, stream);

            document.Open();

            var titleFont = FontFactory.GetFont(FontFactory.HELVETICA_BOLD, 18);
            var title = new Paragraph("Reporte de Productos\n\n", titleFont);
            title.Alignment = Element.ALIGN_CENTER;
            document.Add(title);

            // Fecha del reporte
            var dateFont = FontFactory.GetFont(FontFactory.HELVETICA, 10);
            var date = new Paragraph($"Generado el: {DateTime.Now:dd/MM/yyyy HH:mm}\n\n", dateFont);
            date.Alignment = Element.ALIGN_RIGHT;
            document.Add(date);

            // Tabla
            var table = new PdfPTable(7);
            table.WidthPercentage = 100;
            table.SetWidths(new float[] { 1f, 3f, 3f, 2f, 2f, 1.5f, 2f });

            // Encabezados
            var headerFont = FontFactory.GetFont(FontFactory.HELVETICA_BOLD, 10, BaseColor.White);
            var headerCells = new[] { "ID", "Nombre", "Descripción", "Categoría", "Precio", "Stock", "Fecha" };

            foreach (var header in headerCells)
            {
                var cell = new PdfPCell(new Phrase(header, headerFont));
                cell.BackgroundColor = new BaseColor(52, 152, 219);
                cell.HorizontalAlignment = Element.ALIGN_CENTER;
                cell.Padding = 5;
                table.AddCell(cell);
            }

            // Datos
            var dataFont = FontFactory.GetFont(FontFactory.HELVETICA, 9);
            foreach (var producto in productos)
            {
                table.AddCell(new Phrase(producto.Id.ToString(), dataFont));
                table.AddCell(new Phrase(producto.Nombre, dataFont));
                table.AddCell(new Phrase(producto.Descripcion ?? "", dataFont));
                table.AddCell(new Phrase(producto.Categoria?.Nombre ?? "", dataFont));
                table.AddCell(new Phrase($"${producto.Precio:N2}", dataFont));

                var stockCell = new PdfPCell(new Phrase(producto.Stock.ToString(), dataFont));
                if (producto.Stock <= 10)
                {
                    stockCell.BackgroundColor = new BaseColor(255, 200, 200);
                }
                table.AddCell(stockCell);

                table.AddCell(new Phrase(producto.FechaRegistro.ToString("dd/MM/yyyy"), dataFont));
            }

            document.Add(table);

            // Total de productos
            var totalFont = FontFactory.GetFont(FontFactory.HELVETICA_BOLD, 12);
            var total = new Paragraph($"\n\nTotal de productos: {productos.Count}", totalFont);
            document.Add(total);

            document.Close();

            return stream.ToArray();
        }

        // Exportar categorías a Excel
        public byte[] ExportarCategoriasExcel(List<Categoria> categorias)
        {
            using var workbook = new XLWorkbook();
            var worksheet = workbook.Worksheets.Add("Categorías");

            // Encabezados
            worksheet.Cell(1, 1).Value = "ID";
            worksheet.Cell(1, 2).Value = "Nombre";
            worksheet.Cell(1, 3).Value = "Descripción";
            worksheet.Cell(1, 4).Value = "Cantidad de Productos";

            var headerRange = worksheet.Range("A1:D1");
            headerRange.Style.Font.Bold = true;
            headerRange.Style.Fill.BackgroundColor = XLColor.LightGreen;
            headerRange.Style.Alignment.Horizontal = XLAlignmentHorizontalValues.Center;

            // Datos
            int row = 2;
            foreach (var categoria in categorias)
            {
                worksheet.Cell(row, 1).Value = categoria.Id;
                worksheet.Cell(row, 2).Value = categoria.Nombre;
                worksheet.Cell(row, 3).Value = categoria.Descripcion ?? "";
                worksheet.Cell(row, 4).Value = categoria.Productos?.Count ?? 0;
                row++;
            }

            worksheet.Columns().AdjustToContents();

            using var stream = new MemoryStream();
            workbook.SaveAs(stream);
            return stream.ToArray();
        }
    }
}