using QuestPDF.Fluent;
using QuestPDF.Helpers;
using QuestPDF.Infrastructure;
namespace Affärssystem
{
    public class ReceiptDocument : IDocument
    {
        private readonly List<Product> _products;

        public ReceiptDocument(List<Product> products)
        {
            _products = products;
        }

        public DocumentMetadata GetMetadata() => DocumentMetadata.Default;

        public void Compose(IDocumentContainer container)
        {
            container.Page(page =>
            {
                page.Size(PageSizes.A4);
                page.Margin(2, Unit.Centimetre);
                page.Content().Column(column =>
                {
                    column.Item().Text("Receipt").FontSize(20).Bold();
                    column.Item().Text($"Date: {DateTime.Now}");
                    column.Item().LineHorizontal(1);

                    foreach (var product in _products)
                    {
                        column.Item().Text($"{product.Name} - {product.Price} x {product.NumberOfItems}");
                    }

                    column.Item().LineHorizontal(1);
                    column.Item().Text($"Total: {_products.Sum(p => p.Price * p.NumberOfItems)}").Bold();
                });
            });
        }
    }
}

// Generate the PDF
// var receipt = new ReceiptDocument(csvReadWrite.Products);
// receipt.GeneratePdf("Receipt.pdf");
