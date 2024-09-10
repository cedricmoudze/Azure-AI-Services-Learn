using Azure;
using Azure.AI.Translation.Document;

class Program
{
    // Define constants for your Azure Translator resource and Blob Storage.
    private static readonly string endpoint =
        "your-service-endpoint";
    private static readonly string apiKey =
        "your-api-key";
    static async Task Main(string[] args)
    {
        // Create the Document Translation client
        var client = new DocumentTranslationClient(
            new Uri(endpoint), new AzureKeyCredential(apiKey));

        Uri sourceSasUri = new Uri("your-source-sas-url");
        Uri targetSasUri = new Uri("your-target-sas-url");

        // Create a translation operation
        DocumentTranslationInput input = 
            new DocumentTranslationInput(sourceSasUri, 
            targetSasUri, "es"); // Translate to Spanish

        Console.WriteLine("Translation started...");

        DocumentTranslationOperation operation = 
            await client.StartTranslationAsync(input);

        // Wait for the translation to complete
        await operation.WaitForCompletionAsync();

        Console.WriteLine("Document translation completed.");
        Console.ReadLine();
    }
}
