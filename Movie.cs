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

        // *************************************************
        public Movie(int id, string name, int price, Category category,int numberOfItems, string format, string playTime)
            : base(id, name, price, category, numberOfItems)
        {
            Format = format;
            PlayTime = playTime;
        }
        // *************************************************
        /*
        public override string ToCsv()
        {
            return $"{Id},{Name},{Price},{Category.Id},{NumberOfItems},{Format},{PlayTime},,";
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
            return $"{Id},{EscapeField(Name)},{Price},{Category.Id},{NumberOfItems},{EscapeField(Format)},{EscapeField(PlayTime)},,";
        }
               
    }

}