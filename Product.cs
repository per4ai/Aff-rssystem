using Affärssystem;
using System.Diagnostics;
using System.Xml.Linq;

namespace Affärssystem
{

    public class Product
    {
        public int Id { get; set; }
        public string Name { get; set; }
        public int Price { get; set; } // Change Price to int
        public Category Category { get; set; }
        public int NumberOfItems { get; set; } // New property

        // *************************************************
        public Product(int id, string name, int price, Category category, int numberOfItems)
        {
            Id = id;
            Name = name;
            Price = price;
            Category = category;
            NumberOfItems = numberOfItems;

        }
        /*
        public virtual string ToCsv()
        {
            return $"{Id},{Name},{Price},{Category.Id},{NumberOfItems}";
        }
        */

        // *************************************************
        public virtual string ToCsv()
        {
            // Helper function to escape and quote fields
            string EscapeField(string field)
            {
                if (field.Contains(",") || field.Contains("\"") || field.Contains("\n"))
                {
                    // Escape double quotes and wrap the field in quotes
                    return $"\"{field.Replace("\"", "\"\"")}\"";
                }
                return field;
            }
            MessageBox.Show($"{Id},{EscapeField(Name)},{Price},{EscapeField(Category.Name)},{NumberOfItems}");

            return $"{Id},{EscapeField(Name)},{Price},{EscapeField(Category.Name)},{NumberOfItems}";
        }

        /*
        public virtual string ToCsv(string field)
        {
            MessageBox.Show($"ToCsv");
            // loop thrue all Products entities and fields check for commas
            // MessageBox.Show($"ToCsv: {Id},{Name},{Price},{Category.Name},{NumberOfItems}");

            foreach (var field in new[] { Id.ToString(), Name, Price.ToString(), Category.Name, NumberOfItems.ToString() })
            {
                // Check if the field contains a comma
                if (field.Contains(','))
                {
                    MessageBox.Show($"Field contains a comma: {field}");
                    field = field.Replace(field, "\"field\"");

                    // field = field.Replace(field, "\"field\"");
                }
            }

            // MessageBox.Show($"ToCsv: {Id},{Name},{Price},{Category.Name},{NumberOfItems}");
            // Helper function to escape and quote fields
            string EscapeField(string field)
            {
                MessageBox.Show($ "EscapeField: {field}");
                
                    // if (field.Contains(",") || field.Contains("\"") || field.Contains("\n"))
                    if (field.Contains(','))
                    {
                        MessageBox.Show($"commas!!!");

                    // Escape double quotes and wrap the field in quotes

                    // string escapedField = "test";
                    // escapedField = escapedField.Replace(escapedField, "\"escapedField\"");
                    // Console.WriteLine($"The final string: {escapedField}");

                    field = field.Replace(field, "\"field\"");

                    // return $"{field}";
                    return field;

                    // string escapedField = field.Replace("\"", "\"\"");
                    // return "\"" + escapedField + "\"";
                }
                MessageBox.Show($"Return field: {field}");

                return field;
            }
            MessageBox.Show($"Testing: {Id},{EscapeField(Name)},{Price},{EscapeField(Category.Name)},{NumberOfItems}");

            return $"{Id},{EscapeField(Name)},{Price},{EscapeField(Category.Name)},{NumberOfItems}";
        }
        */


    }
}