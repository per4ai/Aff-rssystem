using QuestPDF.Fluent;
using QuestPDF.Helpers;
using QuestPDF.Infrastructure;
using System.Collections.Generic;

namespace Affärssystem
{
    public class PdfGenerator
    {
        public static void GenerateReceiptPdf(string filePath, List<Product> products)
        {
            var receipt = new Receipt(products);

            var document = Document.Create(container =>
            {
                container.Page(page =>
                {
                    page.Size(PageSizes.A4);
                    page.Margin(2, Unit.Centimetre);
                    page.Content().Column(column =>
                    {
                        column.Item().Text("Receipt").FontSize(20).Bold();
                        column.Item().Text($"Date: {receipt.ReceiptDate}");
                        column.Item().LineHorizontal(1);

                        foreach (var product in receipt.Products)
                        {
                            column.Item().Text($"{product.Name} - {product.Price} x {product.NumberOfItems}");
                        }

                        column.Item().LineHorizontal(1);
                        column.Item().Text($"Total: {receipt.TotalAmount}").Bold();
                    });
                });
            });

            document.GeneratePdf(filePath);
        }
    }
}
