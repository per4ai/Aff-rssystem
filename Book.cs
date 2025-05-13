using Affärssystem;
using System.Diagnostics;
using System.Xml.Linq;

// *************************************************
public class Book : Product
{
    public string Author { get; set; }
    public string Genre { get; set; }
    public string Format { get; set; }
    public string Language { get; set; }

    // *************************************************
    public Book(int id, string name, int price, Category category,int numberOfItems, string author, string genre, string format, string language)
        : base(id, name, price, category, numberOfItems)
    {
        Author = author;
        Genre = genre;
        Format = format;
        Language = language;
    }

    // *************************************************
    /*
    public override string ToCsv()
    {
        return $"{Id},{Name},{Price},{Category.Id},{NumberOfItems},{Author},{Genre},{Format},{Language}";
    }
    */

    // *************************************************
    public override string ToCsv()
    {
        // Helper function to escape fields for CSV
        string EscapeField(string field)
        {
            if (field != null && (field.Contains(",") || field.Contains("\"") || field.Contains("\n")))
            {
                return $"\"{field.Replace("\"", "\"\"")}\""; // Escape double quotes by doubling them
            }
            return field ?? ""; // Return empty string for null values
        }

        // Extending the base CSV method
        return $"{Id},{EscapeField(Name)},{Price},{Category.Id},{NumberOfItems},{EscapeField(Author)},{EscapeField(Genre)},{EscapeField(Format)},{EscapeField(Language)}";
    }

    
}

