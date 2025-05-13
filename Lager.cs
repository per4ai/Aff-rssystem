using System;
using System.Data;

using System.IO;
using System.Net;
using System.Windows.Forms;
using System.Windows.Forms.Design;
using System.Xml;
using System.Xml.Linq;
using static System.Net.WebRequestMethods;
using static System.Runtime.InteropServices.JavaScript.JSType;
using static System.Windows.Forms.VisualStyles.VisualStyleElement;

namespace Affärssystem
{
    public partial class Lager : Form
    {
        private CSVReadWrite csvReadWrite;

        // private CentLagerXMLAPI centLagerXMLAPI;

        // *************************************************
        public Lager(CSVReadWrite csvReadWrite)
        {
            InitializeComponent();
            this.csvReadWrite = csvReadWrite;
            csvReadWrite.InitializeCategories();

            // centLagerXMLAPI = new CentLagerXMLAPI();

            // Clear the ComboBox items to avoid duplicates
            comboBoxCategory.Items.Clear();
            // Use a HashSet to ensure unique category names
            HashSet<string> uniqueCategories = new HashSet<string>();

            foreach (var category in csvReadWrite.Categories)
            {
                if (uniqueCategories.Add(category.Name)) // Add only if it's not already in the HashSet
                {
                    comboBoxCategory.Items.Add(category.Name);
                    // comboBoxCategory.SelectedItem = "Generic"; // Set default selected item 
                }

            }

            LoadProducts();

            textBox11.Text = "Här kommunicerar vi instruktioner till användaren:\n" + Environment.NewLine +
                "* En princip kan vara att använda sig av kategorierna och avgränsa" + Environment.NewLine +
                " sin arbetsdata om man t ex ska lägga till en produkt ellet ta bort" + Environment.NewLine +
                " en produkt från databasen.\n" + Environment.NewLine +
                "* Leverans-påfyll innebär att enskild produkt är vald och man anger antalet av enheter som ska läggas till.\n" + Environment.NewLine +
                "* * Sök med attribut är en ny funktion, varsågod!\n"; // Set the default text for the label    

        }

        // *************************************************
        private void buttonLoadFile_Click(object sender, EventArgs e) // Load button clicked
        {
            using (OpenFileDialog openFileDialog = new OpenFileDialog())
            {
                openFileDialog.Filter = "CSV files (*.csv)|*.csv|All files (*.*)|*.*";
                if (openFileDialog.ShowDialog() == DialogResult.OK)
                {
                    string filePath = openFileDialog.FileName;
                    csvReadWrite.OutputTextBox = textBox2;
                    textBox13.Text = filePath;
                    //textBox1.Text = File.ReadAllText(filePath); // Display the content of the file
                    csvReadWrite.ReadFile(filePath,
                    //textBox1.Text = File.ReadAllText(filePath); // Display the content of the file
                    csvReadWrite.GetOutputTextBox());
                    // textBox2.Text = $"Loaded {csvReadWrite.Products.Count} products from the CSV file.";
                    // comboBoxCategory.SelectedItem when loading file
                    comboBoxCategory.SelectedItem = "Generic";

                    LoadProducts();
                }
            }
        }

        private DataTable productDataTable;

        // *************************************************
        private void LoadProducts()
        {
            // Create a DataTable to hold the product data
            productDataTable = new DataTable();

            // Define the columns
            productDataTable.Columns.Add("Id", typeof(int));
            productDataTable.Columns.Add("Name", typeof(string));
            productDataTable.Columns.Add("Price", typeof(int));
            productDataTable.Columns.Add("Category", typeof(string));
            productDataTable.Columns.Add("NumberOfItems", typeof(int)); // Assuming you want to show the number of items 
            productDataTable.Columns.Add("Info1", typeof(string));
            productDataTable.Columns.Add("Info2", typeof(string));
            productDataTable.Columns.Add("Info3", typeof(string));
            productDataTable.Columns.Add("Info4", typeof(string));

            // Populate the DataTable with product data
            foreach (var product in csvReadWrite.Products)
            {
                AddProductToDataTable(product);
            }

            // Bind the DataTable to the DataGridView
            dataGridView1.DataSource = productDataTable;

            // Populate the second ComboBox with column names
            PopulateComboBoxWithColumnNames();
        }

        // *************************************************
        private void AddProductToDataTable(Product product)
        {
            DataRow row = productDataTable.NewRow();
            row["Id"] = product.Id;
            row["Name"] = product.Name;
            row["Price"] = product.Price;
            row["Category"] = product.Category.Name;
            row["NumberOfItems"] = product.NumberOfItems; // Assuming you want to show the number of items

            if (product is Movie movie)
            {
                row["Info1"] = movie.Format;
                row["Info2"] = movie.PlayTime.ToString();
                row["Info3"] = string.Empty;
                row["Info4"] = string.Empty;
            }
            else if (product is Book book)
            {
                row["Info1"] = book.Author;
                row["Info2"] = book.Genre;
                row["Info3"] = book.Format;
                row["Info4"] = book.Language;
            }

            else if (product is VideoGame videoGame)
            {
                row["Info1"] = videoGame.Platform;
                row["Info2"] = string.Empty;
                row["Info3"] = string.Empty;
                row["Info4"] = string.Empty;
            }
            else
            {
                row["Info1"] = string.Empty; // No additional info for other types
                row["Info2"] = string.Empty;
                row["Info3"] = string.Empty;
                row["Info4"] = string.Empty;
            }

            productDataTable.Rows.Add(row);
        }

        // *************************************************
        private void AddNewProduct(Product product)
        {
            // Add the product to the Products list
            csvReadWrite.AddProduct(product);

            // Add the product to the DataTable
            AddProductToDataTable(product);
        }

        // *************************************************
        private void DeleteProductFromDataTable(int productId)
        {
            // Find the row with the specified product ID
            DataRow[] rows = productDataTable.Select($"Id = {productId}");
            if (rows.Length > 0)
            {
                // Remove the row from the DataTable
                productDataTable.Rows.Remove(rows[0]);
            }
        }

        // *************************************************
        private void UpdateColumnNames(string categoryName)
        {
            if (categoryName == "Movie")
            {
                dataGridView1.Columns["Info1"].HeaderText = "Format";
                dataGridView1.Columns["Info2"].HeaderText = "PlayTime";
                dataGridView1.Columns["Info3"].Visible = false;
                dataGridView1.Columns["Info4"].Visible = false;

                // Update labels
                label9.Text = "Format";
                label14.Text = "PlayTime";
                label13.Text = string.Empty;
                label12.Text = string.Empty;
            }
            else if (categoryName == "Book")
            {
                dataGridView1.Columns["Info1"].HeaderText = "Author";
                dataGridView1.Columns["Info2"].HeaderText = "Genre";
                dataGridView1.Columns["Info3"].HeaderText = "Format";
                dataGridView1.Columns["Info4"].HeaderText = "Language";
                dataGridView1.Columns["Info3"].Visible = true;
                dataGridView1.Columns["Info4"].Visible = true;

                // Update labels
                label9.Text = "Author";
                label14.Text = "Genre";
                label13.Text = "Format";
                label12.Text = "Language";
            }

            else if (categoryName == "Video_Game")
            {
                dataGridView1.Columns["Info1"].HeaderText = "Platform";
                dataGridView1.Columns["Info2"].Visible = false;
                dataGridView1.Columns["Info3"].Visible = false;
                dataGridView1.Columns["Info4"].Visible = false;

                // Update labels
                label9.Text = "Platform";
                label14.Text = string.Empty;
                label13.Text = string.Empty;
                label12.Text = string.Empty;
            }
            else
            {
                dataGridView1.Columns["Info1"].HeaderText = "Info1";
                dataGridView1.Columns["Info2"].HeaderText = "Info2";
                dataGridView1.Columns["Info3"].HeaderText = "Info3";
                dataGridView1.Columns["Info4"].HeaderText = "Info4";
                dataGridView1.Columns["Info1"].Visible = true;
                dataGridView1.Columns["Info2"].Visible = true;
                dataGridView1.Columns["Info3"].Visible = true;
                dataGridView1.Columns["Info4"].Visible = true;

                // Update labels
                label9.Text = "Info1";
                label14.Text = "Info2";
                label13.Text = "Info3";
                label12.Text = "Info4";
            }
            label11.Text = "NumbersOfItems";
        }

        // *************************************************
        private void comboBoxCategory_SelectedIndexChanged(object sender, EventArgs e)
        {
            try
            {
                if (comboBoxCategory.SelectedItem == null)
                {
                    // Handle the case is null  and then selected item is set to "Generic"
                    MessageBox.Show("Please select a category.");
                    comboBoxCategory.SelectedItem = "Generic";
                    return;
                }
                var selectedCategory = comboBoxCategory.SelectedItem.ToString();
                // UpdateColumnNames(selectedCategory);

                // Update comboBox1 with relevant column names
                UpdateComboBox1WithRelevantColumns(selectedCategory);

                // Filter the products based on the selected category
                DataView dataView = new DataView(productDataTable);

                dataView.RowFilter = $"Category = '{selectedCategory}'";

                if (selectedCategory == "Generic")
                {
                    // Show all products if "Generic" is selected
                    dataView.RowFilter = string.Empty;
                }

                // Bind the filtered DataView to the DataGridView
                dataGridView1.DataSource = dataView;

                // Synchronize column names or UI components
                UpdateColumnNames(selectedCategory);

                ClearTextBoxes(); // Clear the textboxes when a new category is selected
                textBox4.Text = selectedCategory; // Display the selected category in the TextBox
                searchTextBox.Text = string.Empty; // Clear the search text when a new category is selected
            }
            catch (Exception ex)
            {
                MessageBox.Show($"An error occurred while updating the category: {ex.Message}");
            }

        }

        // *************************************************
        private void buttonAddProduct_Click(object sender, EventArgs e)
        {
            try
            {
                // Get the selected category
                string selectedCategory = comboBoxCategory.SelectedItem?.ToString();

                if (string.IsNullOrEmpty(selectedCategory))
                {
                    MessageBox.Show("Please select a category before adding a product.");
                    return;
                }

                // Parse and validate the fields
                int id = int.Parse(textBox1.Text);
                if (id < 0)
                {
                    MessageBox.Show("Product ID cannot be negative.");
                    return;
                }

                string name = textBox2.Text;

                int price = int.Parse(textBox3.Text);
                if (price < 0)
                {
                    MessageBox.Show("Price cannot be negative.");
                    return;
                }

                var category = csvReadWrite.Categories.FirstOrDefault(c => c.Name == selectedCategory);
                if (category == null)
                {
                    MessageBox.Show("Invalid category selected.");
                    return;
                }

                int currentId = csvReadWrite.Products.FirstOrDefault(p => p.Id == id)?.Id ?? 0;
                if (currentId == id)
                {
                    MessageBox.Show($"Product ID {id} already exists in the database.");
                    return;
                }

                // Create the product based on the selected category
                Product newProduct;
                switch (selectedCategory)
                {
                    case "Movie":
                        string format = textBox5.Text;
                        string playTime = textBox6.Text;
                        newProduct = new Movie(id, name, price, category, 1, format, playTime);
                        break;

                    case "Book":
                        string author = textBox5.Text;
                        string genre = textBox6.Text;
                        string bookFormat = textBox7.Text;
                        string language = textBox8.Text;
                        newProduct = new Book(id, name, price, category, 1, author, genre, bookFormat, language);
                        break;

                    case "Video_Game":
                        string platform = textBox5.Text;
                        newProduct = new VideoGame(id, name, price, category, 1, platform);
                        break;

                    default:
                        // Generic product
                        newProduct = new Product(id, name, price, category, 1);
                        break;
                }

                // Add the new product
                AddNewProduct(newProduct);

                // Clear the textboxes after adding the product
                ClearTextBoxes();

                MessageBox.Show("Product added successfully!");
            }
            catch (FormatException)
            {
                MessageBox.Show("Invalid input. Please ensure all fields are filled in correctly.");
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Error adding product: {ex.Message}");
            }
            // Error respons for input format as commas
            textBox12.Text = csvReadWrite.OutputTextBox.Text;

        }

        // *************************************************
        private void ClearTextBoxes()
        {
            textBox1.Clear();
            textBox2.Clear();
            textBox3.Clear();
            textBox4.Clear();
            textBox5.Clear();
            textBox6.Clear();
            textBox7.Clear();
            textBox8.Clear();
            textBox9.Clear();
        }

        // *************************************************
        private void ButtonAddAllProducts_Click(object sender, EventArgs e)
        {

            comboBoxCategory.SelectedItem = "Generic";

            UpdateColumnNames("Generic");
            // Add all products to the DataTable
            dataGridView1.DataSource = new DataView(productDataTable);

        }

        // *************************************************
        private void dataGridview1_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {
            try
            {
                // Ensure the clicked row is valid
                if (e.RowIndex >= 0 && e.RowIndex < dataGridView1.Rows.Count)
                {
                    // Get the selected row
                    var selectedRow = dataGridView1.Rows[e.RowIndex];

                    // Populate the text boxes with values from the DataGridView
                    textBox1.Text = selectedRow.Cells["Id"].Value?.ToString();
                    textBox2.Text = selectedRow.Cells["Name"].Value?.ToString();
                    textBox3.Text = selectedRow.Cells["Price"].Value?.ToString();
                    textBox4.Text = selectedRow.Cells["Category"].Value?.ToString();
                    textBox9.Text = selectedRow.Cells["NumberOfItems"].Value?.ToString();
                    textBox5.Text = selectedRow.Cells["Info1"].Value?.ToString();
                    textBox6.Text = selectedRow.Cells["Info2"].Value?.ToString();
                    textBox7.Text = selectedRow.Cells["Info3"].Value?.ToString();
                    textBox8.Text = selectedRow.Cells["Info4"].Value?.ToString();

                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Error: {ex.Message}");
            }
        }

        // *************************************************
        private void selectedProductDetails_Click(object sender, EventArgs e)
        {
            try
            {
                // Ensure a row is selected in the DataGridView
                if (dataGridView1.SelectedRows.Count > 0)
                {
                    // Get the selected row
                    var selectedRow = dataGridView1.SelectedRows[0];
                    var selectedProduct = selectedRow.DataBoundItem as DataRowView;

                    if (selectedProduct != null)
                    {
                        // Get the product ID from the selected row
                        int productId = (int)selectedProduct["Id"];

                        // Find the product in the Products list
                        var product = csvReadWrite.Products.FirstOrDefault(p => p.Id == productId);

                        if (product != null)
                        {
                            // Display the product details in a message box
                            MessageBox.Show($"Product ID: {product.Id}\nName: {product.Name}\nPrice: {product.Price}\nCategory: {product.Category.Name}\nEnheter: {product.NumberOfItems}");
                        }
                    }
                }
                else
                {
                    MessageBox.Show("Please select a product from the table.");
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Error: {ex.Message}");
            }
        }

        // *************************************************
        private void buttonDeleteProduct_Click(object sender, EventArgs e)
        {

            try
            {
                // Ensure a category is selected
                string selectedCategory = comboBoxCategory.SelectedItem?.ToString();
                if (string.IsNullOrEmpty(selectedCategory))
                {
                    MessageBox.Show("Please select a category before deleting a product.");
                    return;
                }

                // Parse the product ID from the TextBox
                if (!int.TryParse(textBox1.Text, out int id))
                {
                    MessageBox.Show("Invalid Product ID. Please enter a valid number.");
                    return;
                }

                // Find the product in the Products list
                var product = csvReadWrite.Products.FirstOrDefault(p => p.Id == id);
                if (product == null)
                {
                    MessageBox.Show($"Product with ID {id} does not exist in the database.");
                    return;
                }

                // Check the number of items in the database
                if (product.NumberOfItems > 0)
                {
                    var confirmation = MessageBox.Show(
                        $"The product with ID {id} has {product.NumberOfItems} items in stock. Are you sure you want to delete it?",
                        "Warning!",
                        MessageBoxButtons.YesNoCancel,
                        MessageBoxIcon.Warning,
                        MessageBoxDefaultButton.Button3);

                    if (confirmation == DialogResult.Yes)
                    {
                        // Remove the product from the Products list
                        csvReadWrite.Products.Remove(product);

                        // Remove the product from the DataTable
                        DeleteProductFromDataTable(id);

                        // Clear the textboxes
                        ClearTextBoxes();

                        MessageBox.Show($"Product with ID {id} has been deleted.");
                    }
                    else if (confirmation == DialogResult.No)
                    {
                        MessageBox.Show("Deletion canceled. Consider reducing the stock before deleting the product.");
                    }
                    // If Cancel, do nothing
                }
                else
                {
                    // If no items are in stock, delete the product without confirmation
                    csvReadWrite.Products.Remove(product);
                    DeleteProductFromDataTable(id);
                    ClearTextBoxes();
                    MessageBox.Show($"Product with ID {id} has been deleted.");
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"An error occurred while deleting the product: {ex.Message}");
            }

        }

        // *************************************************
        private void button6_Click(object sender, EventArgs e)
        {
            this.Hide();
        }

        // *************************************************
        private void button9_Click(object sender, EventArgs e)
        {
            try
            {
                if (string.IsNullOrEmpty(csvReadWrite.CurrentFilePath))
                {
                    using (SaveFileDialog saveFileDialog = new SaveFileDialog())
                    {
                        saveFileDialog.Filter = "CSV files (*.csv)|*.csv|All files (*.*)|*.*";
                        if (saveFileDialog.ShowDialog() == DialogResult.OK)
                        {
                            csvReadWrite.WriteFile(saveFileDialog.FileName);
                        }
                    }
                }
                else
                {
                    csvReadWrite.WriteFile();
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Error saving file: {ex.Message}");
            }
        }

        // *************************************************
        private void buttonLeverance_Click(object sender, EventArgs e)
        {
            try
            {
                if (dataGridView1.SelectedRows.Count > 0)
                {
                    // Get the selected row
                    var selectedRow = dataGridView1.SelectedRows[0];
                    int productId = Convert.ToInt32(selectedRow.Cells["Id"].Value);

                    // Find the product in the Products list
                    var product = csvReadWrite.Products.FirstOrDefault(p => p.Id == productId);
                    if (product == null)
                    {
                        MessageBox.Show("Selected product not found in the database.");
                        return;
                    }

                    // Prompt the user to enter the number of items to add
                    string input = Microsoft.VisualBasic.Interaction.InputBox(
                        "Enter the number of items to add to the stock:",
                        "Leverance",
                        "0");

                    if (int.TryParse(input, out int itemsToAdd) && itemsToAdd > 0)
                    {
                        // Update the product's stock
                        product.NumberOfItems += itemsToAdd;

                        // Update the DataTable
                        selectedRow.Cells["NumberOfItems"].Value = product.NumberOfItems;

                        MessageBox.Show($"Successfully added {itemsToAdd} items to the stock of product '{product.Name}'.");
                    }
                    else
                    {
                        MessageBox.Show("Invalid input. Please enter a positive number.");
                    }
                }
                else
                {
                    MessageBox.Show("Please select a product from the table.");
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"An error occurred: {ex.Message}");
            }
        }

        // *************************************************
        private void textBoxSearch_TextChanged(object sender, EventArgs e)
        {
            try
            {
                if (productDataTable != null && comboBox1.SelectedItem != null)
                {
                    string selectedColumn = comboBox1.SelectedItem.ToString(); // Column name selected
                    string searchText = searchTextBox.Text; // Get user's search input

                    // dataGridView1.DataSource = productDataTable.DefaultView;

                    MessageBox.Show(productDataTable.Columns.Count.ToString());

                    // Ensure column exists
                    if (!productDataTable.Columns.Contains(selectedColumn))
                    {
                        MessageBox.Show($"Column '{selectedColumn}' does not exist in the data table.");
                        return;
                    }

                    // Handle search logic for strings and non-strings
                    string filterExpression = string.Empty;
                    if (string.IsNullOrEmpty(searchText))
                    {
                        productDataTable.DefaultView.RowFilter = string.Empty; // Show all rows
                    }
                    else if (productDataTable.Columns[selectedColumn].DataType == typeof(string))
                    {
                        // Case-insensitive search for strings
                        filterExpression = $"CONVERT([{selectedColumn}], System.String) LIKE '%{searchText}%'";
                    }
                    else
                    {
                        // Exact match for numeric or other types
                        if (decimal.TryParse(searchText, out _))
                        {
                            filterExpression = $"{selectedColumn} = {searchText}";
                        }
                        else
                        {
                            MessageBox.Show("Invalid search input for numeric column.");
                            return;
                        }
                    }

                    // Apply filter
                    productDataTable.DefaultView.RowFilter = filterExpression;
                }
                else
                {
                    // Reset filter if no input or no column selected
                    productDataTable.DefaultView.RowFilter = string.Empty;
                }

                // Update DataGridView
                dataGridView1.DataSource = productDataTable.DefaultView;
            }
            catch (Exception ex)
            {
                MessageBox.Show($"An error occurred during the search: {ex.Message}");
            }
        }

        // *************************************************
        private void comboBoxCategory_SelectedSearchIndexChanged(object sender, EventArgs e)
        {
            if (productDataTable != null)
            {
                string selectedCategory = comboBoxCategory.SelectedItem?.ToString();

                // Create a DataView from the DataTable
                DataView dataView = productDataTable.DefaultView;

                // Apply the filter
                if (!string.IsNullOrEmpty(selectedCategory) && selectedCategory != "Generic")
                {
                    dataView.RowFilter = $"Category = '{selectedCategory}'";
                }
                else
                {
                    // Show all products if "Generic" is selected
                    dataView.RowFilter = string.Empty;
                }

                // Update the DataGridView
                dataGridView1.DataSource = dataView;
            }
        }

        // *************************************************
        private void PopulateComboBoxWithColumnNames()
        {
            // Clear existing items to avoid duplicates
            comboBox1.Items.Clear();

            // Add all column names from the DataTable
            foreach (DataColumn column in productDataTable.Columns)
            {
                comboBox1.Items.Add(column.ColumnName);
            }

            // Optionally, select the first column by default
            if (comboBox1.Items.Count > 0)
            {
                comboBox1.SelectedIndex = 0;
            }
        }

        // *************************************************
        private void UpdateComboBox1WithRelevantColumns(string categoryName)
        {
            // Clear existing items to avoid duplicates
            comboBox1.Items.Clear();
            // Add relevant column names based on the selected category
            if (categoryName == "Movie")
            {
                comboBox1.Items.Add("Format");
                comboBox1.Items.Add("PlayTime");
            }
            else if (categoryName == "Book")
            {
                comboBox1.Items.Add("Author");
                comboBox1.Items.Add("Genre");
                comboBox1.Items.Add("Format");
                comboBox1.Items.Add("Language");
            }
            else if (categoryName == "Video_Game")
            {
                comboBox1.Items.Add("Platform");
            }
            else
            {
                // Add all columns for Generic or other categories
                foreach (DataColumn column in productDataTable.Columns)
                {
                    comboBox1.Items.Add(column.ColumnName);
                }
            }
            // Optionally, select the first column by default
            if (comboBox1.Items.Count > 0)
            {
                comboBox1.SelectedIndex = 0;
            }
        }

        // *************************************************
        private void label18_Click(object sender, EventArgs e)
        {

        }

        // *************************************************
        // Example for huvudlagerSync_Click
        private void huvudlagerSync_Click(object sender, EventArgs e)
        {
            try
            {
                // Step 1: Download the XML using WebClient
                WebClient client = new WebClient();
                string xmlContent = client.DownloadString("https://hex.cse.kau.se/~jonavest/csharp-api/"); // Replace with your actual API URL
                // alternative URL for testing error
                // string xmlContent = client.DownloadString("https://hex.cse.kau.se/~jonavest/csharp-api/?action=error"); // Replace with your actual API URL

                // Step 2: Load the XML into an XmlDocument
                XmlDocument doc = new XmlDocument();
                doc.LoadXml(xmlContent);

                // Check if the XML content is empty or contains an error message
                if (string.IsNullOrEmpty(xmlContent) || xmlContent.Contains("<error>"))
                {
                    MessageBox.Show("No data found in the XML response.");
                    return;
                }

                textBox12.Text = doc.InnerXml.ToString();
                // show number of nodes
                productCountTextBox.Text = doc.SelectNodes("//products/*").Count.ToString();
                // show meta data last update
                lastUpdateTextBox.Text = doc.SelectSingleNode("//metadata/lastupdate")?.InnerText ?? "No last update found";
                // show meta data number of products
                lastSeedTextBox.Text = doc.SelectSingleNode("//metadata/lastseed")?.InnerText ?? "No number of last seed";

                SetupProductDataTable();

                // Step 3: Loop through all product nodes in the XML
                foreach (XmlNode productNode in doc.SelectNodes("//products/*"))
                {
                    int id = int.Parse(productNode["id"]?.InnerText ?? "0");

                    // textBox1.Text = productNode["id"]?.InnerText ?? "0";

                    string name = productNode["name"]?.InnerText ?? "";

                    // textBox2.Text = productNode["name"]?.InnerText ?? "";

                    decimal price = decimal.Parse(productNode["price"]?.InnerText ?? "0");

                    // textBox3.Text = productNode["price"]?.InnerText ?? "0";

                    int numberOfItems = int.Parse(productNode["stock"]?.InnerText ?? "0");

                    // textBox9.Text = productNode["stock"]?.InnerText ?? "0";

                    // Check if the product already exists in the DataTable
                    DataRow existingRow = productDataTable.Rows.Cast<DataRow>().FirstOrDefault(row => (int)row["Id"] == id);
                    // If it exists, update the existing row
                    if (existingRow != null)
                    {
                        DataRow row = existingRow;
                        row["Name"] = name;
                        row["Price"] = price;
                        row["NumberOfItems"] = numberOfItems;
                        // Update the specific fields based on the category
                        string categoryName = productNode.Name.ToLower();
                        switch (categoryName)
                        {
                            case "book":
                                row["Category"] = "Book";
                                //row["Info1"] = productNode["author"]?.InnerText ?? "";
                                row["Info2"] = productNode["genre"]?.InnerText ?? "";
                                row["Info3"] = productNode["format"]?.InnerText ?? "";
                                row["Info4"] = productNode["language"]?.InnerText ?? "";
                                break;
                            case "movie":
                                row["Category"] = "Movie";
                                row["Info1"] = productNode["format"]?.InnerText ?? "";
                                row["Info2"] = productNode["playtime"]?.InnerText ?? "";
                                break;
                            case "game":
                                row["Category"] = "Video_Game";
                                row["Info1"] = productNode["platform"]?.InnerText ?? "";
                                break;
                            default:
                                Console.WriteLine($"Unknown category: {categoryName}");
                                break;
                        }
                        // Update the DataTable
                        productDataTable.AcceptChanges();
                        // Update the DataGridView
                        dataGridView1.DataSource = productDataTable;
                        // Show a message indicating the product was updated
                        //MessageBox.Show($"Product with ID {id} updated successfully.");

                        /*******************************************************/


                        /*******************************************************/

                    }

                    Console.WriteLine("Products successfully loaded into productDataTable.");

                }

                // MessageBox.Show($"Before: ");

                updateProductsFromGrid(dataGridView1);
                // MessageBox.Show($"After: ");

            }
            catch (Exception ex)
            {
                Console.WriteLine($"An error occurred: {ex.Message}");
            }

        }

        // *************************************************
        void updateProductsFromGrid(DataGridView dataGridView)
        {
            var updatedProducts = new List<Product>();
            //MessageBox.Show($"Before row loop: ");

            // Loop through the rows of the DataGridView
            foreach (DataGridViewRow row in dataGridView.Rows)
            {
                // Skip empty or invalid rows
                if (row.Cells["Id"].Value == null || row.Cells["Name"].Value == null)
                    continue;
                // MessageBox.Show($"In row loop 0.9");

                //try
                //{
                // Extract common product fields
                int id = Convert.ToInt32(row.Cells["Id"].Value);
                string name = row.Cells["Name"].Value.ToString();
                int price = Convert.ToInt32(row.Cells["Price"].Value);
                int numberOfItems = Convert.ToInt32(row.Cells["NumberOfItems"].Value);
                string categoryName = row.Cells["CategoryName"]?.Value?.ToString();
                //}
                /*
                catch (Exception ex)
                {
                    MessageBox.Show($"Exception: {ex.Message}");
                    throw;
                }
                */

                // MessageBox.Show($"In row loop 0.95");

                // Fields specific to subclasses
                string format = row.Cells["Format"]?.Value?.ToString();
                string playTime = row.Cells["PlayTime"]?.Value?.ToString();
                string platform = row.Cells["Platform"]?.Value?.ToString();
                string author = row.Cells["Author"]?.Value?.ToString();
                string genre = row.Cells["Genre"]?.Value?.ToString();
                string language = row.Cells["Language"]?.Value?.ToString();

                Product product = null;

                // MessageBox.Show($"In row loop 1");

                // Determine the product type based on the category
                if (categoryName == "Movie")
                {
                    product = new Movie(id, name, price, new Category(2, "Movie"), numberOfItems, format, playTime);
                }
                else if (categoryName == "VideoGame")
                {
                    product = new VideoGame(id, name, price, new Category(4, "Video_Game"), numberOfItems, platform);
                }
                else if (categoryName == "Book")
                {
                    product = new Book(id, name, price, new Category(3, "Book"), numberOfItems, author, genre, format, language);
                }
                else
                {
                    // If category does not match, treat as generic Product
                    product = new Product(id, name, price, new Category(1, "Generic"), numberOfItems);
                }

                // MessageBox.Show($"In row loop 2");

                updatedProducts.Add(product);
                // MessageBox.Show($"one lap row loop and update products");

            }

            // Update the list of products
            var csvReadWrite = new CSVReadWrite(); // Assuming you have access to this in your context
            csvReadWrite.UpdateProducts(updatedProducts);

            MessageBox.Show("Products updated successfully!");
        }

        private void UpdateProductInDataGrid(Product product)
        {
            // Assume the unique identifier is "ProductId"

            string productId = product.Id.ToString();

            bool productFound = false;

            foreach (DataGridViewRow row in dataGridView1.Rows)
            {
                // Check if the current row matches the product by ProductId
                if (row.Cells["ProductId"].Value?.ToString() == productId)
                {
                    // Update the relevant fields
                    row.Cells["Price"].Value = product.Price;
                    row.Cells["NumberOfItems"].Value = product.NumberOfItems;

                    productFound = true;

                    // Break once we find and update the row
                    break;
                }
            }

            if (!productFound)
            {
                MessageBox.Show($"Product with ID {productId} does not exist!");
            }
            else
            {
                MessageBox.Show($"Product with ID {productId} updated successfully.");
            }
        }

        // *************************************************
        private void SetupProductDataTable()
        {
            if (productDataTable.Columns.Count == 0)
            {
                // General columns
                productDataTable.Columns.Add("Id", typeof(int));
                productDataTable.Columns.Add("Name", typeof(string));
                productDataTable.Columns.Add("Price", typeof(decimal));
                productDataTable.Columns.Add("NumberOfItems", typeof(int));
                productDataTable.Columns.Add("Category", typeof(string));

                // Book-specific columns
                productDataTable.Columns.Add("Author", typeof(string));
                productDataTable.Columns.Add("Genre", typeof(string));
                productDataTable.Columns.Add("Format", typeof(string));
                productDataTable.Columns.Add("Language", typeof(string));

                // Movie-specific columns
                productDataTable.Columns.Add("PlayTime", typeof(string));

                // Video Game-specific columns
                productDataTable.Columns.Add("Platform", typeof(string));
            }
        }


        private void ParseXMLToDataTable(XmlDocument doc, DataTable dt)
        {
            throw new NotImplementedException();
        }

        // *************************************************
        private void label5_Click(object sender, EventArgs e)
        {

        }


    }
}


