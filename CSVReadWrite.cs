

using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text;
using System.Windows.Forms;

namespace Affärssystem
{
    
    public class CSVReadWrite
    {
        public List<Product> Products { get; private set; } = new List<Product>();
        public List<Category> Categories { get; private set; } = new List<Category>();
        public TextBox OutputTextBox { get; set; } = new TextBox();
        public TextBox FirstLineTextBox { get; set; } = new TextBox();
        public string CurrentFilePath { get; set; } = string.Empty;

        public TextBox GetOutputTextBox()
        {
            if (OutputTextBox == null)
            {
                OutputTextBox = new TextBox
                {
                    Multiline = true,
                    ScrollBars = ScrollBars.Vertical,
                    Dock = DockStyle.Fill
                };
            }
            return OutputTextBox;
        }

        /*
        public void ReadFile(string fileName)
        {
            // MessageBox.Show($"Loading file: {fileName}");

            try
            {
                // Clear the existing products list
                Products.Clear();

                // Ensure the file exists
                if (!File.Exists(fileName))
                {
                    MessageBox.Show($"File not found: {fileName}");

                    if (OutputTextBox != null)
                    {
                        OutputTextBox.Text = "File not found.";
                    }
                    return;
                }

                // Read the file
                using (var reader = new StreamReader(fileName))
                {
                    string line;
                    bool isFirstLine = true;
                    while ((line = reader.ReadLine()) != null)
                    {
                        // MessageBox.Show($"line: {line}");

                        if (isFirstLine)
                        {
                            isFirstLine = false;
                            if (FirstLineTextBox != null)
                            {
                                //  FirstLineTextBox.Text = line; 
                            }
                            continue; // Skip the header line
                        }

                        var values = line.Split(',');

                        try
                        {
                            int categoryId = int.Parse(values[3]);
                            var category = (Category)null;
                            foreach (var c in Categories)
                            {
                                if (c.Id == categoryId)
                                {
                                    category = c;
                                    break;
                                }
                            }

                            if (category == null)
                            {
                                Console.WriteLine($"Category not found for line: {line}");
                                if (OutputTextBox != null)
                                {
                                    OutputTextBox.Text += $"Category not found for line: {line}\n";
                                    
                                }
                                continue;
                            }

                            Product product = null;

                            if (category.Name == "Movie" && values.Length >= 7)
                            {
                                product = new Movie(
                                    int.Parse(values[0]),
                                    values[1],
                                    int.Parse(values[2]),
                                    category,
                                    int.Parse(values[4]),
                                    values[5],
                                    values.Length > 6 ? values[6] : string.Empty
                                );
                            }
                            else if (category.Name == "Book" && values.Length >= 9)
                            {
                                product = new Book(
                                    int.Parse(values[0]),
                                    values[1],
                                    int.Parse(values[2]),
                                    category,
                                    int.Parse(values[4]),
                                    values[5],
                                    values[6],
                                    values[7],
                                    values.Length > 8 ? values[8] : string.Empty // Language (optional)

                                );
                            }
                            
                            else if (category.Name == "Video_Game" && values.Length >= 6)
                            {
                                product = new VideoGame(
                                    int.Parse(values[0]),
                                    values[1],
                                    int.Parse(values[2]),
                                    category,
                                    int.Parse(values[4]),
                                    values[5]
                                );
                            }
                            else if (values.Length >= 5) 
                            {
                                product = new Product(
                                    int.Parse(values[0]),
                                    values[1],
                                    int.Parse(values[2]),
                                    category,
                                    int.Parse(values[4])
                                );
                            }
                            else
                            {
                                //Console.WriteLine($"Unexpected number of values for line: {line}");
                                if (OutputTextBox != null)
                                {
                                    OutputTextBox.Text += $"Unexpected number of values!!! for line: {line}\n";
                                }
                                continue;
                            }

                            if (product != null)
                            {
                                Products.Add(product);
                                // MessageBox.Show($"Added {product.GetType().Name}: {product.Name}");
                            }
                        }
                        catch (FormatException ex)
                        {
                            Console.WriteLine($"Error parsing line: {line}. Exception: {ex.Message}");
                            if (OutputTextBox != null)
                            {
                                OutputTextBox.Text += $"Error parsing line: {line}. Exception: {ex.Message}\n";
                            }
                        }
                    }
                }

                // Log the number of products read
                Console.WriteLine($"Read {Products.Count} products from the CSV file.");
                if (OutputTextBox != null)
                {
                    // OutputTextBox.Text = $"Read {Products.Count} products from the CSV file.";
                    OutputTextBox.Text = $"Nyheter till våra medarbetare. 50% rabatterat kaffe till alla anställda";
                }
            }
            catch (Exception ex)
            {
                // Handle exceptions (e.g., log the error, show a message to the user)
                Console.WriteLine($"An error occurred: {ex.Message}");
                if (OutputTextBox != null)
                {
                    OutputTextBox.Text = $"An error occurred: {ex.Message}";
                }
            }
        }
        */

        public void ReadFile(string fileName, TextBox outputTextBox)
        {
            try
            {
                // Clear the existing products list
                Products.Clear();

                // Ensure the file exists
                if (!File.Exists(fileName))
                {
                    MessageBox.Show($"File not found: {fileName}");
                    outputTextBox.Text = "File not found.";
                    return;
                }

                // Read the file
                using (var reader = new StreamReader(fileName))
                {
                    string line;
                    bool isFirstLine = true;

                    while ((line = reader.ReadLine()) != null)
                    {
                        if (isFirstLine)
                        {
                            isFirstLine = false; // Skip the header line
                            continue;
                        }

                        // Parse the CSV line with proper handling of quoted fields
                        var values = ParseCsvLine(line);

                        try
                        {
                            int categoryId = int.Parse(values[3]);
                            var category = Categories.FirstOrDefault(c => c.Id == categoryId);

                            if (category == null)
                            {
                                OutputTextBox.Text += $"Category not found for line: {line}\n";
                                continue;
                            }

                            Product product = null;

                            if (category.Name == "Movie" && values.Length >= 7)
                            {
                                product = new Movie(
                                    int.Parse(values[0]),
                                    values[1],
                                    int.Parse(values[2]),
                                    category,
                                    int.Parse(values[4]),
                                    values[5],
                                    values.Length > 6 ? values[6] : string.Empty
                                );
                            }
                            else if (category.Name == "Book" && values.Length >= 9)
                            {
                                product = new Book(
                                    int.Parse(values[0]),
                                    values[1],
                                    int.Parse(values[2]),
                                    category,
                                    int.Parse(values[4]),
                                    values[5],
                                    values[6],
                                    values[7],
                                    values.Length > 8 ? values[8] : string.Empty
                                );
                            }
                            else if (category.Name == "Video_Game" && values.Length >= 6)
                            {
                                product = new VideoGame(
                                    int.Parse(values[0]),
                                    values[1],
                                    int.Parse(values[2]),
                                    category,
                                    int.Parse(values[4]),
                                    values[5]
                                );
                            }
                            else if (values.Length >= 5)
                            {
                                product = new Product(
                                    int.Parse(values[0]),
                                    values[1],
                                    int.Parse(values[2]),
                                    category,
                                    int.Parse(values[4])
                                );
                            }
                            else
                            {
                                OutputTextBox.Text += $"Unexpected number of values for line: {line}\n";
                                continue;
                            }

                            if (product != null)
                            {
                                Products.Add(product);
                            }
                        }
                        catch (FormatException ex)
                        {
                            OutputTextBox.Text += $"Error parsing line: {line}. Exception: {ex.Message}\n";
                        }
                    }
                }

                OutputTextBox.Text = $"Successfully loaded {Products.Count} products.";
            }
            catch (Exception ex)
            {
                OutputTextBox.Text = $"An error occurred: {ex.Message}";
            }
        }

        // Helper function to parse a CSV line with quoted fields
        private string[] ParseCsvLine(string line)
        {
            var fields = new List<string>();
            var currentField = new StringBuilder();
            bool inQuotes = false;

            foreach (char c in line)
            {
                if (c == '"' && !inQuotes)
                {
                    inQuotes = true; // Start of a quoted field
                }
                else if (c == '"' && inQuotes)
                {
                    inQuotes = false; // End of a quoted field
                }
                else if (c == ',' && !inQuotes)
                {
                    fields.Add(currentField.ToString());
                    currentField.Clear();
                }
                else
                {
                    currentField.Append(c);
                }
            }

            fields.Add(currentField.ToString()); // Add the last field

            MessageBox.Show($"Parsing? {currentField.ToString()} ");

            return fields.ToArray();
        }


        public void WriteFile(string filePath = null)
        {
            if (filePath == null)
            {
                filePath = CurrentFilePath;
            }

            // Ensure the file path is valid
            if (string.IsNullOrEmpty(filePath))
            {
                throw new InvalidOperationException("No file path specified for saving.");
            }

            // Write the products to the file
            using (var writer = new StreamWriter(filePath))
            {
                // Write the header row
                writer.WriteLine("Id,Name,Price,CategoryId,NumberOfItems,Info1,Info2,Info3,Info4");

                MessageBox.Show($"Writing!Written header ");
                                
                foreach (var product in Products)
                {
                    // MessageBox.Show($"Writing products!{product.Id}{product.Name}{product.Category.Name}{product.Price}{product.NumberOfItems} ");
                    MessageBox.Show($"Writing products!");

                    writer.WriteLine(product.ToCsv());
                }
                
            }
        }


        public List<Product> FilterProductsByCategory(int categoryId)
        {
            return Products.Where(p => p.Category.Id == categoryId).ToList();
        }

        public void InitializeCategories()
        {
            Categories.Add(new Category(1, "Generic"));
            Categories.Add(new Category(2, "Movie"));
            Categories.Add(new Category(3, "Book"));
            Categories.Add(new Category(4, "Video_Game")); 

        }

        public void AddCategory(int id, string name)
        {
            Categories.Add(new Category(id, name));
        }

        public void AddProduct(Product product)
        {
            Products.Add(product);
        }
    }
}




