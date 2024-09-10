using Microsoft.CognitiveServices.Speech;
using System.Windows;

namespace AzureTextToSpeech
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
            LoadVoicesAsync();
        }

        private async void LoadVoicesAsync()
        {
            var config = SpeechConfig.
                FromSubscription(subscriptionKey, region);
            var synthesizer =
                new SpeechSynthesizer(config);

            var result =
                await synthesizer.GetVoicesAsync();
            CmbVoices.ItemsSource =
                result.Voices.Select(v => v.ShortName).ToList();
            CmbVoices.SelectedIndex = 0;
        }

        private async void BtnSpeak_Click(
            object sender, RoutedEventArgs e)
        {
            if (string.IsNullOrWhiteSpace(TxtInput.Text)) return;

            var config = SpeechConfig.
                FromSubscription(subscriptionKey, region);
            config.SpeechSynthesisVoiceName =
                CmbVoices.SelectedItem.ToString();

            using var synthesizer = new SpeechSynthesizer(config);
            await synthesizer.SpeakTextAsync(TxtInput.Text);
        }
    }
}
