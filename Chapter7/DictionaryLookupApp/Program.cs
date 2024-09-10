using Azure;
using Azure.AI.Translation.Text;

class Program
{
    private static readonly string endpoint =
        "your-endpoint";
    private static readonly string apiKey =
        "your-api-key";

    static async Task Main(string[] args)
    {
        // Create a client for the Azure AI Translator Text service
        var client = new TextTranslationClient(
            new AzureKeyCredential(apiKey), new Uri(endpoint));

        string sourceLanguage = "en";
        string targetLanguage = "es";
        string inputText = "fly";

        // Step 1: Look up dictionary entries for the given word (from English to Spanish)
        Response<IReadOnlyList<DictionaryLookupItem>> entriesResponse =
            await client.LookupDictionaryEntriesAsync(sourceLanguage,
            targetLanguage, inputText).ConfigureAwait(false);
        IReadOnlyList<DictionaryLookupItem> dictionaryEntries =
            entriesResponse.Value;
        DictionaryLookupItem dictionaryEntry =
            dictionaryEntries.FirstOrDefault();

        if (dictionaryEntry != null &&
            dictionaryEntry.Translations.Any())
        {
            Console.WriteLine($"For the given input '{inputText}', " +
                $"{dictionaryEntry.Translations.Count} " +
                $"entries were found in the dictionary.");

            // Display the first entry and its confidence
            var firstTranslation = dictionaryEntry.
                Translations.FirstOrDefault();
            Console.WriteLine($"First entry: '{firstTranslation?.DisplayTarget}', " +
                $"confidence: {firstTranslation?.Confidence}.");

            // Step 2: Fetch example sentences for the first translation
            IEnumerable<InputTextWithTranslation> inputTextElements = new[]
            {
                new InputTextWithTranslation(inputText,
                firstTranslation.DisplayTarget)
            };

            Response<IReadOnlyList<DictionaryExampleItem>> examplesResponse =
                await client.LookupDictionaryExamplesAsync(
                sourceLanguage,
                targetLanguage,
                inputTextElements
            ).ConfigureAwait(false);

            IReadOnlyList<DictionaryExampleItem> examples = examplesResponse.Value;
            DictionaryExampleItem exampleEntry = examples.FirstOrDefault();

            if (exampleEntry != null && exampleEntry.Examples.Any())
            {
                Console.WriteLine(
                    $"\nExamples for translation '{firstTranslation.DisplayTarget}':");
                foreach (var example in exampleEntry.Examples)
                {
                    Console.WriteLine($" - Source: {example.SourcePrefix} " +
                        $"{inputText} {example.SourceSuffix}");
                    Console.WriteLine($"   -> Target: {example.TargetPrefix} " +
                        $"{firstTranslation.DisplayTarget} {example.TargetSuffix}");
                }
            }
            else
            {
                Console.WriteLine("No examples found for this translation.");
            }
        }
        else
        {
            Console.WriteLine("No translations found.");
        }

        Console.ReadLine();
    }
}
