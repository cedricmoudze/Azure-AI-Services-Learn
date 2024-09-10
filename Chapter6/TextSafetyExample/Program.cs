using System;
using System.Threading.Tasks;
using Azure;
using Azure.AI.ContentSafety;

namespace TextSafetyExample
{
    class Program
    {
        private static readonly string contentSafetyEndpoint = 
            "your-endpoint";
        private static readonly string contentSafetyApiKey = 
            "your-api-key";

        static async Task Main(string[] args)
        {
            var client = new ContentSafetyClient(
                new Uri(contentSafetyEndpoint), 
                new AzureKeyCredential(contentSafetyApiKey));

            string textToModerate = 
            "I think AI Services Succinctly is a good learning resource.";
            Console.WriteLine("Text to moderate:");
            Console.WriteLine(textToModerate);

            var moderationRequest = new AnalyzeTextOptions(textToModerate);
            Response<AnalyzeTextResult> result = 
            await client.AnalyzeTextAsync(moderationRequest);

            Console.WriteLine("\nModeration Results:");
            if (result.Value.BlocklistsMatch != null)
            {
                Console.WriteLine("Blocked text match found:");
                foreach (var block in result.Value.BlocklistsMatch)
                { 
                    Console.WriteLine($"Name: {block.BlocklistName}, term: {block.BlocklistItemText}");
                }
            }

            if (result.Value.CategoriesAnalysis != null)
            {
                Console.WriteLine("\nCategory Analysis:");
                foreach (var category in result.Value.CategoriesAnalysis)
                {
                    Console.WriteLine($"Category: {category.Category}, Confidence: {category.Severity}");
                }
            }
        }
    }
}
