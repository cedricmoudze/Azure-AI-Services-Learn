using Azure.AI.Translation.Text;
using Azure;

class Program
{
    private static readonly string endpoint = 
        "your-endpoint";
    private static readonly string apiKey = 
        "your-api-key";

    static async Task Main(string[] args)
    {
        var client = new TextTranslationClient(
            new AzureKeyCredential(apiKey), 
            new Uri(endpoint));

        Console.WriteLine("Enter text to translate:");
        string inputText = Console.ReadLine();

        TextTranslationTranslateOptions options = 
            new TextTranslationTranslateOptions(
                    targetLanguages: new[] { "cs", "es", "de" },
                    content: new[] { inputText }
);

        //var response = await client.TranslateAsync("es", inputText);
        var response = await client.TranslateAsync(options);

        foreach (TranslatedTextItem translation in response.Value)
        {
            Console.WriteLine($"Detected languages of the input text: {translation?.DetectedLanguage?.Language} with score: {translation?.DetectedLanguage?.Confidence}.");

            Console.WriteLine($"Text was translated to: '{translation?.Translations?.FirstOrDefault().TargetLanguage}' and the result is: '{translation?.Translations?.FirstOrDefault()?.Text}'.");
        }
    }
}
