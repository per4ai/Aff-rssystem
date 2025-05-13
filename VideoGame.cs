using Affärssystem;
using System.Diagnostics;
using System.Xml.Linq;

public class VideoGame : Product
{
    public string Platform { get; set; }

    // *************************************************
    public VideoGame(int id, string name, int price, Category category, int numberOfItems, string platform)
        : base(id, name, price, category, numberOfItems)
    {
        Platform = platform;
    }

    // *************************************************
    /*
    public override string ToCsv()
    {
        return $"{Id},{Name},{Price},{Category.Id},{NumberOfItems},{Platform},,,";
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
        return $"{Id},{EscapeField(Name)},{Price},{Category.Id},{NumberOfItems},{EscapeField(Platform)},,,";
    }

    
}
