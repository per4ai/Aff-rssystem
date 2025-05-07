using Affärssystem;
using System.Diagnostics;
using System.Xml.Linq;

public class Book : Product
{
    public string Author { get; set; }
    public string Genre { get; set; }
    public string Format { get; set; }
    public string Language { get; set; }

    public Book(int id, string name, int price, Category category,int numberOfItems, string author, string genre, string format, string language)
        : base(id, name, price, category, numberOfItems)
    {
        Author = author;
        Genre = genre;
        Format = format;
        Language = language;
    }
   
    public override string ToCsv()
    {
        return $"{Id},{Name},{Price},{Category.Id},{NumberOfItems},{Author},{Genre},{Format},{Language}";
    }

}

