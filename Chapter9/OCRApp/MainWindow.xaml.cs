using Microsoft.Azure.CognitiveServices.Vision.ComputerVision;
using System.IO;
using System.Windows;
using System.Windows.Media.Imaging;

namespace OCRApp
{
    public partial class MainWindow : Window
    {
        private readonly string 
            subscriptionKey = "your-api-key";
        private readonly string 
            endpoint = "your-endpoint";
        private readonly ComputerVisionClient client;

        public MainWindow()
        {
            InitializeComponent();
            client = new ComputerVisionClient(
                new ApiKeyServiceClientCredentials(subscriptionKey))
            {
                Endpoint = endpoint
            };
        }

        private async void UploadImage_Click(object sender, RoutedEventArgs e)
        {
            var openFileDialog = new Microsoft.Win32.OpenFileDialog();
            openFileDialog.Filter = 
                "Image files (*.jpg, *.jpeg, *.png)|*.jpg;*.jpeg;*.png";

            if (openFileDialog.ShowDialog() == true)
            {
                string filePath = openFileDialog.FileName;
                UploadedImage.Source = 
                    new BitmapImage(new Uri(filePath));
                using (var imageStream = File.OpenRead(filePath))
                {
                    var ocrResult = await client.
                        RecognizePrintedTextInStreamAsync(true, imageStream);

                    string result = "Extracted text:\n";

                    foreach (var region in ocrResult.Regions)
                    {
                        foreach (var line in region.Lines)
                        {
                            result += string.Join(" ", 
                                line.Words.Select(word => word.Text)) + "\n";
                        }
                    }

                    AnalysisResult.Text = result;
                }
            }
        }
    }
}
