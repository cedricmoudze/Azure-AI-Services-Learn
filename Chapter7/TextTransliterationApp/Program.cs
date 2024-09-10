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
        Console.OutputEncoding = System.Text.Encoding.UTF8;

        var client = new TextTranslationClient(
            new AzureKeyCredential(apiKey), new Uri(endpoint));

        // Vietnamese text taken from the MS documentation
        // Translates to "This is the problem" as per Google Translator
        string inputText = "这是个测试。";

        Response<IReadOnlyList<TransliteratedText>> response = 
            await client.TransliterateAsync(language: "zh-Hans", 
            fromScript: "Hans", 
            toScript: "Latn", inputText);
        IReadOnlyList<TransliteratedText> transliterations = 
            response.Value;
        TransliteratedText transliteration = 
            transliterations.FirstOrDefault();
        Console.WriteLine($"Transliterated Text: " +
            $"{transliteration.Text}");
        Console.ReadLine();
    }
}
