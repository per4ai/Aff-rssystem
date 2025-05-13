using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Net;
using System.Text;
using System.Threading.Tasks;
using System.Xml;

namespace Affärssystem
{
    public class CentLagerXMLAPI
    {
        private CSVReadWrite csvReadWrite;
        // public List<Product> Products { get; set; } = new List<Product>();

        // public List<Category> Categories { get; set; } = new List<Category>();

        // public List<SubCategory> SubCategories { get; set; } = new List<SubCategory>();

        public CentLagerXMLAPI(CSVReadWrite csvReadWrite) {
            this.csvReadWrite = csvReadWrite;
            csvReadWrite.InitializeCategories();
        }

        public XmlDocument LoadXMLData()
        {
            // string url = "https://hex.cse.kau.se/~jonavest/csharp-api";
            string url = "https://hex.cse.kau.se/~jonavest/csharp-api";

            // WebClient client = new WebClient();
            // var text = client.DownloadString(url);
            WebClient client = new WebClient();

            client.Headers.Add("Content-Type", "application/xml");
            client.Headers.Add("Accept", "application/xml");
            client.Headers.Add("User-Agent", "Mozilla/5.0 (Windows NT 10.0; Win64; x64) AppleWebKit/537.36 (KHTML, like Gecko) Chrome/58.0.3029.110 Safari/537.3");
            client.Headers.Add("Accept-Encoding", "gzip, deflate");
            client.Headers.Add("Accept-Language", "en-US,en;q=0.5");
            client.Headers.Add("Connection", "keep-alive");
            client.Headers.Add("Upgrade-Insecure-Requests", "1");
            client.Headers.Add("Cache-Control", "max-age=0");
            client.Headers.Add("Pragma", "no-cache");
            var text = client.DownloadString(url);
            // var text = client.DownloadString("https://hex.cse.kau.se/~jonavest/csharp-api");

            XmlDocument doc = new XmlDocument();
            doc.LoadXml(text);

            return doc;
        }

        public DataTable ParseXMLDocToDataTable(XmlDocument xmlDocument)
        {
            DataTable dt = new DataTable();
            dt.TableName = "Products";
            dt.Columns.Add(xmlDocument.DocumentElement.Name, typeof(string));
            dt.Columns.Add(xmlDocument.DocumentElement.Name, typeof(string));
            dt.Columns.Add("Id", typeof(int));
            dt.Columns.Add("Name", typeof(string));
            dt.Columns.Add("Price", typeof(int));
            dt.Columns.Add("Category", typeof(string));
            dt.Columns.Add("NumberOfItems", typeof(int));
            dt.Columns.Add("info1", typeof(string));
            dt.Columns.Add("info2", typeof(string));
            dt.Columns.Add("info3", typeof(string));
            dt.Columns.Add("info4", typeof(string));

            // for each (XmlNode node in xmlDocument.DocumentElement.ChildNodes)
            dt.Columns.Add("Id", typeof(int));

            foreach (var product in csvReadWrite.Products)
            {
                // 


            }

            return dt;


        }


            // doc.Load("https://hex.cse.kau.se/~jonavest/csharp-api");

        // textBox12.Text = doc.InnerXml;
        // Lager.textBox12.Text = doc.FirstChild.FirstChild.Value;
        // textBox12.Text = doc.FirstChild.InnerXml;
        // textBox12.Text = doc.FirstChild.InnerText;
        // textBox12.Text = doc.InnerText;
        // textBox12.Text = doc.InnerXml;

        // Console.WriteLine(doc.FirstChild.InnerXml);
        // Console.Read();

        /*
            DataTable dt = new DataTable();
            dt.Columns.Add("Id", typeof(int));
            dt.Columns.Add("Name", typeof(string));
            dt.Columns.Add("Price", typeof(int));
            dt.Columns.Add("Category", typeof(string));
            dt.Columns.Add("NumberOfItems", typeof(int));
        */


        /*
        foreach (var product in Products)
        {
            // MessageBox.Show($"Product: {product.Id}, {product.Name}, {product.Price}, {product.Category.Name}, {product.NumberOfItems}");
            // Console.WriteLine($"Product: {product.Id}, {product.Name}, {product.Price}, {product.Category.Name}, {product.NumberOfItems}");
            dt.Rows.Add(product.Id, product.Name, product.Price, product.Category.Name, product.NumberOfItems);


        }
    */
    }
}