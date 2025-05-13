
using System;
using System.Windows.Forms;
using Microsoft.VisualBasic.ApplicationServices;

namespace Affärssystem
{
    public partial class Form1 : Form
    {
        private CSVReadWrite csvReadWrite = new CSVReadWrite();

        // *************************************************
        public Form1()
        {
            InitializeComponent();

            if (csvReadWrite.Categories == null || !csvReadWrite.Categories.Any())
            {
                csvReadWrite.InitializeCategories();
            }

            // Get the directory of the executable
            string baseDirectory = AppDomain.CurrentDomain.BaseDirectory;

            // Define the relative path to the default file
            string defaultFilePath = Path.Combine(baseDirectory, "CSV_DB.csv");

            // MessageBox.Show($"defaultFilePath: {defaultFilePath}");

            if (File.Exists(defaultFilePath))
            {
                // MessageBox.Show($"file exist: {defaultFilePath}");

                try
                {
                    csvReadWrite.ReadFile(defaultFilePath, csvReadWrite.GetOutputTextBox());
                    csvReadWrite.CurrentFilePath = defaultFilePath;
                }
                catch (Exception ex)
                {
                    MessageBox.Show($"Error reading file: {ex.Message}");
                }

                // MessageBox.Show($"Loaded {csvReadWrite.Products.Count} products from the default file.");

            }
            else
            {
                //  textBox2.Text = "Default file not found. Please load a file.";
                MessageBox.Show($"File not found: {defaultFilePath}");

            }
            textBox3.Text = $"Ha en bra dag !";
            textBox2.Text = "Nyheter till våra medarbetare. 50% rabatterat kaffe till alla anställda.";
            textBox1.Text = $"Nu med autoladdning av {csvReadWrite.Products.Count} produkter från default filen. Ni behöver inte ladda filerna manuellt längre !!! Kvitto-, återbäringsfunktioner. Och sök på attribut i Lager. Affärssystem V2";

        }

        // *************************************************
        private void buttonLoadFile_Click(object sender, EventArgs e)
        {
            // MessageBox.Show("Load button clicked in Form1");

            using (OpenFileDialog openFileDialog = new OpenFileDialog())
            {
                openFileDialog.Filter = "CSV files (*.csv)|*.csv|All files (*.*)|*.*";
                if (openFileDialog.ShowDialog() == DialogResult.OK)
                {
                    string filePath = openFileDialog.FileName;
                    csvReadWrite.OutputTextBox = textBox2;
                    csvReadWrite.FirstLineTextBox = textBox1;
                    csvReadWrite.ReadFile(filePath, csvReadWrite.GetOutputTextBox());

                    //csvReadWrite.CurrentFilePath = filePath;

                }
            }
        }

        // *************************************************
        private void buttonOpenLager_Click(object sender, EventArgs e)
        {
            Lager lagerForm = new Lager(csvReadWrite);
            lagerForm.Show();
        }

        // *************************************************
        private void buttonOpenKassa_Click(object sender, EventArgs e)
        {
            Kassa kassaForm = new Kassa(csvReadWrite);
            kassaForm.Show();
        }

        // *************************************************
        private void SaveCSVFile_Click(object sender, EventArgs e)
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
                            //  textBox2.Text = $"Saved {csvReadWrite.Products.Count} products to the file.";
                        }
                    }
                }
                else
                {
                    csvReadWrite.WriteFile();
                    // textBox2.Text = $"Saved {csvReadWrite.Products.Count} products to the file.";
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Error saving file: {ex.Message}");
            }
        }

        // *************************************************
        private void label5_Click(object sender, EventArgs e)
        {

        }

        private void label5_Click_1(object sender, EventArgs e)
        {

        }

        private void label6_Click(object sender, EventArgs e)
        {

        }

        // *************************************************
        private void button1_Click(object sender, EventArgs e)
        {
            // First save the file
            SaveCSVFile_Click(sender, e);
            // This quit the application
            Application.Exit();

        }
    }
}








