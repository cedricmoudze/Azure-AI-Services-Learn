using Microsoft.CognitiveServices.Speech;
using Microsoft.CognitiveServices.Speech.Audio;
using Microsoft.Win32;
using System.Windows;

namespace AzureSpeechToText
{
    public partial class MainWindow : Window
    {
        private string subscriptionKey = 
            "your-api-key";
        private string region = 
            "your-region-name";

        public MainWindow()
        {
            InitializeComponent();
        }

        private async void BtnOpenFile_Click(
            object sender, RoutedEventArgs e)
        {
            OpenFileDialog openFileDialog = 
                new OpenFileDialog
            {
                Filter = 
                "Audio Files (*.wav)|*.wav|All files (*.*)|*.*"
            };
            if (openFileDialog.ShowDialog() == true)
            {
                LblStatus.Content = "Status: Processing";
                string audioFilePath = 
                    openFileDialog.FileName;
                txtTranscription.Text = 
                    await TranscribeAudioAsync(audioFilePath);
                LblStatus.Content = "Status: Complete";
            }
        }

        private async Task<string> 
            TranscribeAudioAsync(string audioFilePath)
        {
            var config = SpeechConfig.FromSubscription(
                subscriptionKey, region);
            using var audioInput = 
                AudioConfig.FromWavFileInput(audioFilePath);
            using var recognizer = 
                new SpeechRecognizer(config, audioInput);

            var result = await recognizer.RecognizeOnceAsync();
            return result.Text;
        }
    }
}
