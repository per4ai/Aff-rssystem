
using System;
using System.Collections.Generic;
using System.Linq;

namespace Affärssystem
{
    public class Receipt
    {
        public DateTime ReceiptDate { get; set; } = DateTime.Now; // Auto-implemented property with default value
        public List<Product> Products { get; set; } // Auto-implemented property

        public int TotalAmount => Products.Sum(p => p.Price * p.NumberOfItems); // Inline property

        public Receipt(List<Product> products)
        {
            Products = products;
        }
        

        public override string ToString()
        {
            var receipt = new System.Text.StringBuilder();
            receipt.AppendLine("                           - Kvitto -           ");
            receipt.AppendLine("                 - Affärsystem för alla -       ");
            receipt.AppendLine($"                   {ReceiptDate:yyyy-MM-dd HH:mm:ss}             ");
            receipt.AppendLine("--------------------------------------------------------------");
            receipt.AppendLine("Produkt             Antal     Pris              Totalt");
            receipt.AppendLine("--------------------------------------------------------------");
            foreach (var product in Products)
            {
                receipt.AppendLine($"{product.Name,-20}");
                receipt.AppendLine($"{product.NumberOfItems,30} x {product.Price,10}   =   {product.Price * product.NumberOfItems,10}");

            }
            receipt.AppendLine("-------------------------------------------------------------");
            receipt.AppendLine($"Totalsum: {TotalAmount,48}");
            return receipt.ToString();
        }


    }
}
