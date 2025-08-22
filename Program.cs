using System;
using System.IO;
using UglyToad.PdfPig;
using Elastic.Transport;
using Elastic.Clients.Elasticsearch;

public class PdfDoc
{
    public string Id { get; set; }
    public string FileName { get; set; }
    public string Content { get; set; }
}

class Program
{
    static async Task SearchPdf(ElasticsearchClient client, string query)
    {
        var searchResponse = await client.SearchAsync<PdfDoc>(s => s
            .Index("pdf_index")
            .Query(q => q
                .Match(m => m
                    .Field(f => f.Content)
                    .Query(query)
                )
            )
        );

        if (!searchResponse.IsValidResponse)
        {
            Console.WriteLine($"Search failed: {searchResponse.DebugInformation}");
            return;
        }

        Console.WriteLine($"Found {searchResponse.Hits.Count} results for '{query}':");
        foreach (var hit in searchResponse.Hits)
        {
            Console.WriteLine($"- {hit.Source.FileName} (score: {hit.Score})");
        }
    }



    static async Task Main(string[] args)
    {
        //1 Connect to ElasticSearch
      var settings = new ElasticsearchClientSettings(new Uri("http://localhost:9200"))
          .Authentication(new ApiKey("aDRIUHlaZ0JJOThyeEt5dkVuUTg6YWZTbDZYVjhEd2lGNmNWOUR5QzFMdw==")); // local gen apikey anyways change this to env later


      var client = new ElasticsearchClient(settings);
      


        // 2. Extract text from PDF
        string filePath = "Assignment4.pdf"; // put a PDF in your project folder
        string text = "";
        using (var pdf = PdfDocument.Open(filePath))
        {
            foreach (var page in pdf.GetPages())
            {
                text += page.Text + Environment.NewLine;
            }
        }

        /*
        // 3. Index into Elasticsearch
        var doc = new PdfDoc
        {
            Id = Guid.NewGuid().ToString(),
            FileName = Path.GetFileName(filePath),
            Content = text
        };

       var indexResponse = await client.IndexAsync(doc, i => i.Index("pdf_index"));

         if (indexResponse.IsValidResponse)
         {
            Console.WriteLine("Indexed successfully");
         }
         else
         {
            Console.WriteLine($"Failed: {indexResponse.DebugInformation}");
         }
        */

        await SearchPdf(client, "the");
    }
}
