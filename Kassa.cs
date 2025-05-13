using System;
using System.Collections.Generic;
using System.ComponentModel;

using System.Data;
using System.Drawing;
using System.Drawing.Printing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using Microsoft.VisualBasic;
using QuestPDF.Fluent;
using QuestPDF.Infrastructure;

namespace Affärssystem
{

    /// <summary>Kassan ska innehålla en simulering med ständigt nya kunder 
    /// som dycker upp med en rimligt randomizerad köplista i kundkorg och 
    /// står man i kassan så ska teoretiskt alla produkter köpas i kundkorgen 
    /// eller produktlistan. Alternativt så kan det bli en manuell Produktlista 
    /// som kryssas för med ett klick på knappen "Lägg till" så ska 
    /// produkten läggas till i kundkorgen. Och sedan ett köp på samtliga produkter.
    /// 
    /// En daglig försäljning ska kunnas ta fram och köpt varor registreras direkt i Lagret.
    ///
    public partial class Kassa : Form
    {
        private CSVReadWrite csvReadWrite;

        private List<Product> customerTrolley = new List<Product>();

        private Receipt receipt;

        private PrintDocument printDocument = new PrintDocument();

        private bool? isRefundMode = null; // Tracks the mode of the current trolley

        // ******************************************
        public Kassa(CSVReadWrite csvReadWrite)
        {
            InitializeComponent(); // Removed the argument 'GetV()' as InitializeComponent does not take any arguments.  
            this.csvReadWrite = csvReadWrite;
            // MessageBox.Show($"Products in Kassa: {csvReadWrite.Products.Count}");
            // csvReadWrite.InitializeCategories();

            // Initialize categories if not already initialized
            if (csvReadWrite.Categories == null || !csvReadWrite.Categories.Any())
            {
                csvReadWrite.InitializeCategories();
            }
            {
                csvReadWrite.InitializeCategories();
            }

            // Load the product list  
            LoadProducts();
        }

        // *************************************************
        // LoadProducts()
        private void LoadProducts()
        {
            // MessageBox.Show("LoadProducts called");

            // Create a DataTable to hold the product data
            DataTable productDataTable = new DataTable();

            // Define the columns
            productDataTable.Columns.Add("Id", typeof(int));
            productDataTable.Columns.Add("Name", typeof(string));
            productDataTable.Columns.Add("Price", typeof(int));
            productDataTable.Columns.Add("NumberOfItems", typeof(int));

            // Populate the DataTable with product data
            foreach (var product in csvReadWrite.Products)
            {
                DataRow row = productDataTable.NewRow();
                row["Id"] = product.Id;
                row["Name"] = product.Name;
                row["Price"] = product.Price;
                row["NumberOfItems"] = product.NumberOfItems;
                productDataTable.Rows.Add(row);
            }

            // Bind the DataTable to the DataGridView
            dataGridViewProducts.DataSource = productDataTable;

            // MessageBox.Show($"loadproducts-product-microsoft!!!{csvReadWrite.Products[7].NumberOfItems}");
        }

        // *************************************************
        private void AddToTrolley(int productId, int quantity, bool isRefund)
        {
            // Set the mode based on the first product added
            if (isRefundMode == null)
            {
                isRefundMode = isRefund;
            }
            else if (isRefundMode != isRefund)
            {
                MessageBox.Show("The trolley is already in a different mode. Please complete the current action before switching modes.");
                return;
            }

            // Find the product in the Products list
            var product = csvReadWrite.Products.FirstOrDefault(p => p.Id == productId);

            if (product == null)
            {
                MessageBox.Show("Product not found.");
                return;
            }

            // Validate stock for purchases
            if (!isRefund && product.NumberOfItems < quantity)
            {
                MessageBox.Show($"Not enough stock available. Only {product.NumberOfItems} items left.");
                return;
            }

            // Check if the product already exists in the trolley
            var trolleyProduct = customerTrolley.FirstOrDefault(p => p.Id == productId);

            if (trolleyProduct != null)
            {
                // Validate combined quantity for purchases
                if (!isRefund && product.NumberOfItems < (trolleyProduct.NumberOfItems + quantity))
                {
                    MessageBox.Show($"Not enough stock available. Only {product.NumberOfItems} items left.");
                    return;
                }

                // Update the quantity in the trolley
                trolleyProduct.NumberOfItems += quantity;
            }
            else
            {
                // Add a new product to the trolley
                customerTrolley.Add(new Product(product.Id, product.Name, product.Price, product.Category, quantity));
            }

            // Update the trolley DataGridView
            UpdateTrolley();
        }

        //***************************************
        private void buttonAddToPurchase_Click(object sender, EventArgs e)
        {
            if (dataGridViewProducts.SelectedRows.Count > 0)
            {
                int productId = (int)dataGridViewProducts.SelectedRows[0].Cells["Id"].Value;

                string input = Microsoft.VisualBasic.Interaction.InputBox(
                    "Enter the quantity to add to the trolley:",
                    "Add to Purchase",
                    "1");

                if (int.TryParse(input, out int quantity) && quantity > 0)
                {
                    // Add the product to the trolley
                    // AddToTrolley(productId, quantity, isRefund: false);

                    // Reduce the stock for the selected product
                    var product = csvReadWrite.Products.FirstOrDefault(p => p.Id == productId);
                    if (product != null)
                    {
                        // product.NumberOfItems -= quantity;
                        if (product.NumberOfItems < quantity)
                            MessageBox.Show($"Stock reduced with {quantity} items for Product ID {product.Id} is not working. Remaining stock: {product.NumberOfItems}");
                        else
                            AddToTrolley(productId, quantity, isRefund: false);
                    }
                }
                else
                {
                    MessageBox.Show("Invalid quantity. Please enter a positive number.");
                }
            }
            else
            {
                MessageBox.Show("Please select a product to add to the trolley.");
            }
        }

        // *****************************************
        // buttonAddToRefund_Click(object sender, EventArgs e)
        private void buttonAddToRefund_Click(object sender, EventArgs e)
        {
            if (dataGridViewProducts.SelectedRows.Count > 0)
            {
                int productId = (int)dataGridViewProducts.SelectedRows[0].Cells["Id"].Value;

                string input = Microsoft.VisualBasic.Interaction.InputBox(
                    "Enter the quantity to add to the trolley:",
                    "Add to Refund",
                    "1");

                if (int.TryParse(input, out int quantity) && quantity > 0)
                {
                    AddToTrolley(productId, quantity, isRefund: true);
                }
                else
                {
                    MessageBox.Show("Invalid quantity. Please enter a positive number.");
                }
            }
            else
            {
                MessageBox.Show("Please select a product to add to the trolley.");
            }
        }
        
        //****************************************
        // UpdateTrolley() 
        private void UpdateTrolley() // Kallas i AddToTrolley
        {
            // MessageBox.Show("UpdateTrolley called");

            if (InvokeRequired)
            {
                Invoke(new Action(UpdateTrolley));
                return;
            }

            // Create a DataTable to hold the trolley data
            DataTable trolleyDataTable = new DataTable();

            // Define the columns
            trolleyDataTable.Columns.Add("Id", typeof(int));
            trolleyDataTable.Columns.Add("Name", typeof(string));
            trolleyDataTable.Columns.Add("Price", typeof(int));
            trolleyDataTable.Columns.Add("Quantity", typeof(int));

            // Populate the DataTable with trolley data
            foreach (var product in customerTrolley)
            {
                DataRow row = trolleyDataTable.NewRow();
                row["Id"] = product.Id;
                row["Name"] = product.Name;
                row["Price"] = product.Price;
                row["Quantity"] = product.NumberOfItems;
                trolleyDataTable.Rows.Add(row);
            }
            //MessageBox.Show($"here3{Product.NumberOfItems}");
            // Bind the DataTable to the trolley DataGridView
            dataGridViewTrolley.DataSource = null; // Clear the existing data source  
            dataGridViewTrolley.DataSource = trolleyDataTable;
        }

        // *************************************************
        // buttonProcessPurchase_Click(object sender, EventArgs e)
        private void buttonProcessPurchase_Click(object sender, EventArgs e)
        {
            // MessageBox.Show("buttonProcessPurchase_Click called");

            int totalCost = 0;

            if ((bool)isRefundMode)
            {
                MessageBox.Show("Please continue with refund products process before processing to the purchase.");
                return;
            }

            /*
            // Tracker: Check the initial state of all products in stock
            foreach (var product in csvReadWrite.Products)
            {
                MessageBox.Show($"Initial stock: Product ID {product.Id}, Stock: {product.NumberOfItems}");
            }
            */

            foreach (var product in customerTrolley)
            {
                var productInStock = csvReadWrite.Products.FirstOrDefault(p => p.Id == product.Id);
                if (productInStock != null)
                {
                    // Tracker: Check the stock before updating
                    // MessageBox.Show($"Before stock update: Product ID {product.Id}, Stock: {productInStock.NumberOfItems}, Trolley Quantity: {product.NumberOfItems}");

                    // Update the stock
                    productInStock.NumberOfItems -= product.NumberOfItems;

                    // Tracker: Check the stock after updating
                    // MessageBox.Show($"After stock update: Product ID {product.Id}, Updated Stock: {productInStock.NumberOfItems}");
                }

                // Calculate the total cost
                totalCost += product.Price * product.NumberOfItems;
            }

            // MessageBox.Show("All products in the trolley processed");

            receipt = new Receipt(new List<Product>(customerTrolley));
            MessageBox.Show($"Purchase completed. Total cost: {totalCost}.");

            csvReadWrite.WriteFile();
            receiptTextBox.Text = receipt.ToString();

            ClearTrolley(); // Clear the trolley and reset the mode

            // MessageBox.Show("Calling LoadProducts()");

            // Update the product list in the DataGridView
            LoadProducts();
        }

        // *****************************************
        // ClearTrolley()
        private void ClearTrolley()
        {
            customerTrolley.Clear();
            isRefundMode = null; // Reset the mode
            UpdateTrolley();
        }

        // *************************************************
        // Hur_info_Click(object sender, EventArgs e)
        private void Hur_info_Click(object sender, EventArgs e)
        {
            MessageBox.Show("För att lägga till en vara i kundkorgen, skriv in varans ID i rutan och tryck på knappen 'Lägg till'.\n\n" +
                "För att ta bort en vara från kundkorgen, välj varan i listan och tryck på knappen 'Ta bort'.\n\n" +
                "För att betala, tryck på knappen 'Betala'.");

        }

        // *************************************************
        // Update the instantiation of ReceiptDocument to use the correct namespace for the Product list.
        // buttonSaveAsPdf_Click(object sender, EventArgs e)
        private void buttonSaveAsPdf_Click(object sender, EventArgs e)
        {
            if (this.receipt == null) // Use 'this.receipt' to refer to the field explicitly
            {
                MessageBox.Show("No receipt available. Please process a purchase first.");
                return;
            }

            // Fix: Ensure the type matches the expected constructor argument
            var receiptDocument = new ReceiptDocument(customerTrolley.Cast<Product>().ToList()); // Use Cast<Product>() to ensure type compatibility
            QuestPDF.Settings.License = LicenseType.Community;
            receiptDocument.GeneratePdf("Receipt.pdf");
            MessageBox.Show("Receipt saved as PDF.");
        }

        // *************************************************
        // button6_Click(object sender, EventArgs e)
        private void button6_Click(object sender, EventArgs e)
        {
            this.Hide();
            // this.Close();
            //form1.Show();

        }

        // *************************************************
        // PrintDocument_PrintPage(object sender, PrintPageEventArgs e)
        private void PrintDocument_PrintPage(object sender, PrintPageEventArgs e)
        {
            if (receipt == null)
            {
                MessageBox.Show("No receipt available. Please process a purchase first.");
                return;
            }

            // Define the receipt content
            string receiptContent = receipt.ToString();

            // Define the font and layout
            Font font = new Font("Arial", 12);
            float lineHeight = font.GetHeight(e.Graphics);
            float x = e.MarginBounds.Left;
            float y = e.MarginBounds.Top;

            // Print each line of the receipt
            foreach (string line in receiptContent.Split('\n'))
            {
                e.Graphics.DrawString(line, font, Brushes.Black, x, y);
                y += lineHeight;
            }
        }

        // *************************************************
        // buttonPrintReceipt_Click(object sender, EventArgs e)
        private void buttonPrintReceipt_Click(object sender, EventArgs e)
        {
            if (receipt == null)
            {
                MessageBox.Show("No receipt available. Please process a purchase first.");
                return;
            }

            // Attach the PrintPage event handler
            printDocument.PrintPage += PrintDocument_PrintPage;

            // Show the print dialog
            PrintDialog printDialog = new PrintDialog
            {
                Document = printDocument
            };

            if (printDialog.ShowDialog() == DialogResult.OK)
            {
                printDocument.Print();
            }

            // Detach the PrintPage event handler to avoid duplicate calls
            printDocument.PrintPage -= PrintDocument_PrintPage;
        }

        // *************************************************
        // buttonPrintToPaper_Click(object sender, EventArgs e)
        private void buttonPrintToPaper_Click(object sender, EventArgs e)
        {
            if (receipt == null)
            {
                MessageBox.Show("No receipt available. Please process a purchase first.");
                return;
            }

            // Attach the PrintPage event handler
            printDocument.PrintPage += PrintDocument_PrintPage;

            // Show the print dialog
            PrintDialog printDialog = new PrintDialog
            {
                Document = printDocument
            };

            if (printDialog.ShowDialog() == DialogResult.OK)
            {
                printDocument.Print();
            }

            // Detach the PrintPage event handler to avoid duplicate calls
            printDocument.PrintPage -= PrintDocument_PrintPage;
        }

        // *************************************************
        // REFUND - Method to handle the refund process
        // buttonRefund_Click(object sender, EventArgs e)
        private void buttonRefund_Click(object sender, EventArgs e)
        {
            if ((bool)!isRefundMode)
            {
                MessageBox.Show("Please continue with the purchase process before doing the refund.");
                return;
            }

            try
            {
                foreach (var product in customerTrolley)
                {
                    var productInStock = csvReadWrite.Products.FirstOrDefault(p => p.Id == product.Id);
                    if (productInStock != null)
                    {
                        productInStock.NumberOfItems += product.NumberOfItems;
                    }
                }

                string refundReceipt = GenerateRefundReceipt();
                receiptTextBox.Text = refundReceipt;

                csvReadWrite.WriteFile();
                MessageBox.Show("Refund processed successfully!");

                ClearTrolley(); // Clear the trolley and reset the mode
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Error processing refund: {ex.Message}");
            }
            //
            LoadProducts();

        }

        // *************************************************

        // GenerateRefundReceipt()
        private string GenerateRefundReceipt()
        {
            // Example refund receipt generation logic
            StringBuilder receipt = new StringBuilder();
            receipt.AppendLine("                     Återbäringskvitto          ");
            receipt.AppendLine("                 - Affärsystem för alla -       ");
            receipt.AppendLine($"               Date: {DateTime.Now}            ");
            receipt.AppendLine("------------------------------------------------");

            int totalRefund = 0; // Variable to store the total refund amount

            foreach (DataGridViewRow row in dataGridViewTrolley.Rows)
            {
                if (row.Cells["Name"].Value != null && row.Cells["Price"].Value != null && row.Cells["Quantity"].Value != null)
                {
                    var productName = row.Cells["Name"].Value.ToString();
                    int price = Convert.ToInt32(row.Cells["Price"].Value);
                    int quantity = Convert.ToInt32(row.Cells["Quantity"].Value);
                    int lineTotal = price * quantity;

                    // Add the line total to the total refund
                    totalRefund += lineTotal;

                    // Add product details to the receipt
                    receipt.AppendLine($"{productName}");
                    receipt.AppendLine($"{quantity} x {price} = {lineTotal}");
                }

            }

            receipt.AppendLine("------------------------------------------------");
            receipt.AppendLine($"Total återbäring:  {totalRefund}"); // Add the total refund amount
            receipt.AppendLine("------------------------------------------------");

            return receipt.ToString();

        }

        // *************************************************
        // button7_Click(object sender, EventArgs e)
        private void button7_Click(object sender, EventArgs e)
        {
            receiptTextBox.Text = "";

        }
    }
}
