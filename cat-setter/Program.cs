using System;
using System.Net.Http;
using System.Text.Json;
using System.Threading.Tasks;
using MySql.Data.MySqlClient;

class Program
{
    static async Task Main()
    {
        string url = "https://catfact.ninja/fact";
        using HttpClient client = new HttpClient();

        string connStr = "Server=laria-net.com;Database=flaria_doctumstest;User=flaria_doctumstestusr;Password=Oy.udN8]t*iC;";

        await using var conn = new MySqlConnection(connStr);
        await conn.OpenAsync();

        // Get data from the catfact API 5 times
        for (int i = 0; i < 5; i++)
        {
            string response = await client.GetStringAsync(url);
            var catFact = JsonSerializer.Deserialize<CatFact>(response);

            Console.WriteLine(response);

            // Insert data to the CatFacts provided DB
            string sql = @"INSERT INTO CatFacts (Fact, FactLength, Timestamp) 
                           VALUES (@fact, @length, @ts)";
            await using var cmd = new MySqlCommand(sql, conn);
            cmd.Parameters.AddWithValue("@fact", catFact.fact);
            cmd.Parameters.AddWithValue("@length", catFact.length);
            cmd.Parameters.AddWithValue("@ts", DateTime.UtcNow);

            await cmd.ExecuteNonQueryAsync();
            Console.WriteLine($"Inserted fact {i + 1}");
        }
    }
}

public class CatFact
{
    public string fact { get; set; }
    public int length { get; set; }
}