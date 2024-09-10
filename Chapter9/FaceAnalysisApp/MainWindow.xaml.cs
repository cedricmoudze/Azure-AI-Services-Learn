using System;
using System.IO;
using System.Linq;
using System.Windows;
using System.Windows.Media.Imaging;
using Microsoft.Azure.CognitiveServices.Vision.Face;
using Microsoft.Azure.CognitiveServices.Vision.Face.Models;

namespace FaceAnalysisApp
{
    /// <summary>
    /// Interaction logic for MainWindow.xaml
    /// </summary>
    public partial class MainWindow : Window
    {
        private readonly string subscriptionKey = "your-key-here";
        private readonly string endpoint = "your-endpoint-here";
        private readonly FaceClient faceClient;

        public MainWindow()
        {
            InitializeComponent();
            faceClient = new FaceClient(
                new ApiKeyServiceClientCredentials(subscriptionKey))
            {
                Endpoint = endpoint
            };
        }

        private async void UploadImage_Click(object sender, 
            RoutedEventArgs e)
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
                    var faceAttributes = new FaceAttributeType[] 
                    { 
                        FaceAttributeType.Age, 
                        FaceAttributeType.Emotion 
                    };
                    var faces = await faceClient.
                        Face.DetectWithStreamAsync(imageStream, 
                        returnFaceAttributes: faceAttributes);

                    string result = "Detected faces:\n";

                    foreach (var face in faces)
                    {
                        result += $"- Face detected with age: {face.FaceAttributes.Age}, " +
                            $"Emotion: {face.FaceAttributes.Emotion.ToRankedList().
                            FirstOrDefault().Key}\n";
                    }

                    AnalysisResult.Text = result;
                }
            }
        }
    }
}