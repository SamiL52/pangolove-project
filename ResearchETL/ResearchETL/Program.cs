using System;
using System.Runtime.ConstrainedExecution;
using Azure.Storage.Blobs;
using Newtonsoft.Json;

namespace ResearchETL
{
    class ResearchETL
    {
        // Main method: entry point of the program
        public static async Task Main(string[] args)
        {
            AzureConnector azureConnector = new AzureConnector();
            ArticleParser articleParser = new ArticleParser();
            DatabaseConnector databaseConnector = new DatabaseConnector();

            string text = await azureConnector.DownloadArticleTextFileAsync("pangolove_articles_2.txt");
            List<Article> articles = articleParser.ParseArticles(text);

            foreach (Article article in articles)
            {
                Console.WriteLine($"Journal Name: {article.JournalName}");
                Console.WriteLine($"Title: {article.Title}");
                Console.WriteLine($"Year: {article.Year}");
                Console.WriteLine($"Author: {article.Author}");
                Console.WriteLine($"Abstract: {article.Abstract}");
                Console.WriteLine("");
            }

            Console.WriteLine($"Number of artiles: {articles.Count}");

            string json = JsonConvert.SerializeObject(articles, Formatting.Indented);

            await File.WriteAllTextAsync("articles.json", json);

            await databaseConnector.uploadJsonToDatabaseAsync(json);
        }
    }
}