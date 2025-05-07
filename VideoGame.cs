using Affärssystem;
using System.Diagnostics;
using System.Xml.Linq;

public class VideoGame : Product
{
    public string Platform { get; set; }

    public VideoGame(int id, string name, int price, Category category, int numberOfItems, string platform)
        : base(id, name, price, category, numberOfItems)
    {
        Platform = platform;
    }
  
    public override string ToCsv()
    {
        return $"{Id},{Name},{Price},{Category.Id},{NumberOfItems},{Platform},,,";
    }

}
