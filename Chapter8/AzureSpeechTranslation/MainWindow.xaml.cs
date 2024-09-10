using Microsoft.CognitiveServices.Speech;
using Microsoft.CognitiveServices.Speech.Audio;
using Microsoft.CognitiveServices.Speech.Translation;
using System.Windows;

namespace AzureSpeechTranslation
{
    public partial class MainWindow : Window
    {
        private string subscriptionKey =
            "your-api-key";
        private string region =
            "your-region";

        public MainWindow()
        {
            InitializeComponent();
            LoadLanguages();
        }

        private void LoadLanguages()
        {
            CmbLanguages.ItemsSource =
                new[] { "fr-FR", "de-DE", "es-ES", "zh-CN" };
            CmbLanguages.SelectedIndex = 0;
        }

        private async void BtnTranslate_Click(
            object sender, RoutedEventArgs e)
        {
            try
            {
                var config = SpeechTranslationConfig.
                    FromSubscription(subscriptionKey, region);
                config.SpeechRecognitionLanguage =
                    "en-US";
                config.AddTargetLanguage(CmbLanguages.
                    SelectedItem.ToString());

                // Configure microphone input
                using var audioInput =
                    AudioConfig.FromDefaultMicrophoneInput();
                using var recognizer =
                    new TranslationRecognizer(config, audioInput);
                
                var result = await recognizer.RecognizeOnceAsync();
                
                if (result.Reason == ResultReason.TranslatedSpeech)
                {
                    txtTranslation.Text =
                        result.Translations.FirstOrDefault().Value;
                }
                else
                {
                    txtTranslation.Text =
                        "Translation failed: " + 
                        result.Reason.ToString();
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show(
                    $"Error accessing the microphone: {ex.Message}");
            }
        }
    }
}
