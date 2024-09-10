using System;
using System.IO;
using System.Windows;
using System.Windows.Media;
using System.Windows.Media.Imaging;
using Microsoft.Azure.CognitiveServices.Vision.ComputerVision;
using Microsoft.Azure.CognitiveServices.Vision.ComputerVision.Models;

namespace ImageAnalysisApp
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
                UploadedImage.Source = new BitmapImage(new Uri(filePath));
                using (var imageStream = File.OpenRead(filePath))
                {
                    var features = new List<VisualFeatureTypes?> 
                    { 
                        VisualFeatureTypes.Tags, 
                        VisualFeatureTypes.Description, 
                        VisualFeatureTypes.Objects 
                    };
                    var analysis = await client.
                        AnalyzeImageInStreamAsync(imageStream, features);

                    string result = $"Description: " +
                        $"{analysis.Description.Captions[0].Text}\n";
                    result += "Tags: " + string.Join(", ", 
                        analysis.Tags.Select(tag => tag.Name)) + "\n";
                    result += "Objects:\n";

                    foreach (var obj in analysis.Objects)
                    {
                        result += $"- {obj.ObjectProperty} at " +
                            $"{obj.Rectangle.X},{obj.Rectangle.Y}\n";
                    }

                    AnalysisResult.Text = result;
                }
            }
        }
    }
}
