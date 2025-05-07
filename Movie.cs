using Affärssystem;
using System.Diagnostics;
using System.Xml.Linq;

using System;

namespace Affärssystem
{

    public class Movie : Product
    {
        public string Format { get; set; }
        public string PlayTime { get; set; }

        public Movie(int id, string name, int price, Category category,int numberOfItems, string format, string playTime)
            : base(id, name, price, category, numberOfItems)
        {
            Format = format;
            PlayTime = playTime;
        }

        public override string ToCsv()
        {
            return $"{Id},{Name},{Price},{Category.Id},{NumberOfItems},{Format},{PlayTime},,";
        }

    }

}