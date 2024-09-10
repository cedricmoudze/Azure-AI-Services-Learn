using Azure;
using Azure.AI.FormRecognizer.DocumentAnalysis;
using Microsoft.Win32;
using System.IO;
using System.Windows;

namespace InvoiceProcessorApp
{
    public partial class MainWindow : Window
    {
        private readonly string 
            endpoint = "your-endpoint";
        private readonly string 
            apiKey = "your-api-key";

        public MainWindow()
        {
            InitializeComponent();
        }

        private async void BtnSelectFile_Click(object sender, RoutedEventArgs e)
        {
            OpenFileDialog openFileDialog = new OpenFileDialog();
            openFileDialog.Filter = "PDF files (*.pdf)|*.pdf";
            if (openFileDialog.ShowDialog() == true)
            {
                string filePath = openFileDialog.FileName;
                await ExtractInvoiceData(filePath);
            }
        }

        private async Task ExtractInvoiceData(string filePath)
        {
            var credential = new AzureKeyCredential(apiKey);
            var client = new DocumentAnalysisClient(new Uri(endpoint), credential);

            using var stream = new FileStream(filePath, FileMode.Open);
            AnalyzeDocumentOperation operation = 
                await client.AnalyzeDocumentAsync(
                    WaitUntil.Completed, "prebuilt-invoice", stream);

            AnalyzeResult result = operation.Value;

            string invoiceNumber = 
                result.Documents[0].Fields["InvoiceId"].Content;
            string totalAmount = 
                result.Documents[0].Fields["AmountDue"].Content;
            string dueDate = 
                result.Documents[0].Fields["DueDate"].Content;

            TxtInvoiceData.Text = 
                $"Invoice Number: {invoiceNumber}\nTotal Amount: " +
                $"{totalAmount}\nDue Date: {dueDate}";
        }
    }
}
