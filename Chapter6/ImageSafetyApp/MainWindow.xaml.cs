using Azure;
using Azure.AI.ContentSafety;
using Microsoft.Win32;
using System;
using System.IO;
using System.Threading.Tasks;
using System.Windows;
using System.Windows.Media.Imaging;

namespace ImageSafetyApp
{
    public partial class MainWindow : Window
    {
        private static readonly string 
            contentSafetyEndpoint = "your-endpoint";
        private static readonly string 
            contentSafetyApiKey = "your-api-key";

        public MainWindow()
        {
            InitializeComponent();
        }

        private async void SelectImageButton_Click(object sender, 
        RoutedEventArgs e)
        {
            OpenFileDialog openFileDialog = new OpenFileDialog();
            openFileDialog.Filter = 
            "Image files (*.jpg, *.png)|*.jpg;*.png";

            if (openFileDialog.ShowDialog() == true)
            {
                string imagePath = openFileDialog.FileName;
                SourceImage.Source = 
                   new BitmapImage(new Uri(imagePath));
                await ModerateImage(imagePath);
            }
        }

        private async Task ModerateImage(string imagePath)
        {
            var client = new ContentSafetyClient(
                new Uri(contentSafetyEndpoint), 
                new AzureKeyCredential(contentSafetyApiKey));
            string moderationResult = string.Empty;

            using (var imageStream = File.OpenRead(imagePath))
            {
                BinaryData imageData = 
                    BinaryData.FromStream(imageStream);
                var contentSafetyImageData = 
                    new ContentSafetyImageData(imageData);
                var moderationRequest = 
                    new AnalyzeImageOptions(contentSafetyImageData);
                Response<AnalyzeImageResult> result = 
                    await client.AnalyzeImageAsync(moderationRequest);
                foreach(var item in result.Value.CategoriesAnalysis)
                {
                    moderationResult = string.Concat(
                        moderationResult, $"\nCategory: {item.Category}, Severity: {item.Severity}");
                }
                ModerationResult.Text = moderationResult;
            }
        }
    }
}