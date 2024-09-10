using Azure;
using Azure.AI.TextAnalytics;
using Microsoft.Win32;
using System.IO;
using System.Windows;

namespace TextAnalysisApp;

/// <summary>
/// Interaction logic for MainWindow.xaml
/// </summary>
public partial class MainWindow : Window
{
    private static readonly
        string endpoint = 
        "your-endpoint";
    private static readonly
        string apiKey = "your-api-key";
    private readonly TextAnalyticsClient _client;

    public MainWindow()
    {
        InitializeComponent();
        var credentials = 
            new AzureKeyCredential(apiKey);
        _client = new TextAnalyticsClient(
            new Uri(endpoint), credentials);
    }

    private void OpenFileButton_Click(object sender, RoutedEventArgs e)
    {
        OpenFileDialog openFileDialog = new OpenFileDialog();
        openFileDialog.Filter = "Text files (*.txt)|*.txt";
        if (openFileDialog.ShowDialog() == true)
        {
            string fileContent = File.ReadAllText(openFileDialog.FileName);
            FileContentTextBox.Text = fileContent;
        }
    }

    private async void AnalyzeSentimentButton_Click(object sender, 
        RoutedEventArgs e)
    {
        string fileContent = FileContentTextBox.Text;
        if (!string.IsNullOrEmpty(fileContent))
        {
            DocumentSentiment sentiment = 
                await _client.AnalyzeSentimentAsync(fileContent);
            ResultLabel.Text = $"Sentiment: {sentiment.Sentiment}";
        }
    }

    private async void ExtractKeyPhrasesButton_Click(object sender, 
        RoutedEventArgs e)
    {
        string fileContent = FileContentTextBox.Text;
        if (!string.IsNullOrEmpty(fileContent))
        {
            KeyPhraseCollection keyPhrases = 
                await _client.ExtractKeyPhrasesAsync(fileContent);
            ResultLabel.Text = 
                $"Key Phrases: {string.Join(", ", keyPhrases)}";
        }
    }

    private async void RecognizeEntitiesButton_Click(object sender, 
        RoutedEventArgs e)
    {
        string fileContent = FileContentTextBox.Text;
        if (!string.IsNullOrEmpty(fileContent))
        {
            CategorizedEntityCollection entities = 
                await _client.RecognizeEntitiesAsync(fileContent);
            string entitiesResult = "";
            foreach (var entity in entities)
            {
                entitiesResult += 
                    $"{entity.Text} ({entity.Category}), ";
            }
            ResultLabel.Text = 
                $"Entities: {entitiesResult.TrimEnd(',', ' ')}";
        }
    }

    private async void DetectLanguageButton_Click(object sender, 
        RoutedEventArgs e)
    {
        string fileContent = FileContentTextBox.Text;
        if (!string.IsNullOrEmpty(fileContent))
        {
            DetectedLanguage language = 
                await _client.DetectLanguageAsync(fileContent);
            ResultLabel.Text = 
                $"Detected Language: {language.Name}";
        }
    }

    private async void SummarizeTextButton_Click(object sender, RoutedEventArgs e)
    {
        string fileContent = FileContentTextBox.Text;

        if (!string.IsNullOrEmpty(fileContent))
        {
            try
            {
                // Start the text summarization operation and wait until it completes
                var summaryOperation = 
                    await _client.ExtractiveSummarizeAsync(
                        WaitUntil.Completed,
                        new List<string> { fileContent });

                // Initialize a string to store the summary
                string summarizedText = "";

                // Process the results asynchronously
                await foreach (var document in summaryOperation.Value)
                {
                    var firstDocument = document.FirstOrDefault();

                    if (firstDocument != null && !firstDocument.HasError)
                    {
                        foreach (var sentence in firstDocument.Sentences)
                        {
                            summarizedText += sentence.Text + " ";
                        }
                    }
                    else
                    {
                        summarizedText = 
                            "An error occurred during text summarization.";
                    }
                }

                // Display the summarized text in the UI
                ResultLabel.Text = $"Summarized Text: {summarizedText}";
            }
            catch (Exception ex)
            {
                ResultLabel.Text = $"An error occurred: {ex.Message}";
            }
        }
    }
}