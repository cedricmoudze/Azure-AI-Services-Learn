using Azure;
using Azure.Search.Documents;
using Newtonsoft.Json;
using System.Collections.ObjectModel;
using System.IO;
using System.Windows;

namespace AzureSearchWpfApp
{
    public partial class MainWindow : Window
    {
        private SearchClient searchClient;
        private ObservableCollection<Product> _products;
        private ObservableCollection<Product> Products
        {
            get { return _products; }
            set { _products = value; }
        }

        public MainWindow()
        {
            InitializeComponent();
            InitializeSearchClient();
            Products = new ObservableCollection<Product>();
        }

        private void InitializeSearchClient()
        {
            string serviceEndpoint =
                "your-endpoint";
            string indexName = "main";
            string apiKey =
                "your-api-key";

            var credential = new AzureKeyCredential(apiKey);
            searchClient = new SearchClient(
                new Uri(serviceEndpoint), indexName, credential);
        }

        private async Task PerformSearch(string query)
        {
            try
            {
                var options = new SearchOptions
                {
                    IncludeTotalCount = true
                };
                var response = await searchClient.
                    SearchAsync<Product>(query, options);
                Products.Clear();
                var result = response.Value.GetResults();
                foreach (var item in result)
                {
                    Products.Add(item.Document);
                }
                ResultsList.ItemsSource = Products;
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Error performing search: {ex.Message}");
            }
        }

        private async Task LoadDataAsync()
        {
            // Read the JSON file
            string jsonData = File.ReadAllText("data.json");
            var products = JsonConvert.
                DeserializeObject<List<Product>>(jsonData);

            // Upload data to Azure AI Search index
            await UploadDataToIndex(products);
        }

        private async Task UploadDataToIndex(List<Product> products)
        {
            try
            {
                // Upload the documents to the search index
                await searchClient.UploadDocumentsAsync(products);
                MessageBox.
                    Show("Data successfully uploaded to Azure Search.");
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Error uploading data to Azure Search: " +
                    $"{ex.Message}");
            }
        }

        private async void Window_Loaded(object sender,
            RoutedEventArgs e)
        {
            await LoadDataAsync();
        }

        private async void SearchButton_Click(object sender,
            RoutedEventArgs e)
        {
            string query = SearchBox.Text;
            if (!string.IsNullOrWhiteSpace(query))
            {
                await PerformSearch(query);
            }
        }
    }

    public class Product
    {
        public string Id { get; set; }
        public string ProductName { get; set; }
        public string Category { get; set; }
        public double Price { get; set; }
    }
}
