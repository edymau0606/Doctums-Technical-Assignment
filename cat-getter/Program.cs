using System;
using System.IO;
using System.Net;
using System.Net.Http;
using System.Text;
using System.Text.Json;
using System.Threading.Tasks;

class Program
{
    static async Task Main()
    {
        string url = "https://catfact.ninja/fact";
        using HttpClient client = new HttpClient();

        // Prepare CSV file for catfacts comming in
        string fileName = $"{DateTime.UtcNow:yyyy-MM-dd-HHmmss}-catfacts.csv";
        await using StreamWriter writer = new StreamWriter(fileName, false, Encoding.UTF8);

        await writer.WriteLineAsync("fact,length");

        // Get data from the catfact API 20 times
        for (int i = 0; i < 20; i++)
        {
            string response = await client.GetStringAsync(url);
            var catFact = JsonSerializer.Deserialize<CatFact>(response);

            await writer.WriteLineAsync($"\"{catFact.fact.Replace("\"", "\"\"")}\",{catFact.length}");
        }

        // Upload CSV file to the laria-net FTP
        string ftpUrl = "ftp://laria-net.com/" + fileName;
        FtpWebRequest request = (FtpWebRequest)WebRequest.Create(ftpUrl);
        request.Method = WebRequestMethods.Ftp.UploadFile;
        request.Credentials = new NetworkCredential("doctums.dev.tests@laria-net.com", "pN7[Fv2oIoTa");

        byte[] fileContents = await File.ReadAllBytesAsync(fileName);
        request.ContentLength = fileContents.Length;

        await using Stream requestStream = request.GetRequestStream();
        await requestStream.WriteAsync(fileContents, 0, fileContents.Length);

        using FtpWebResponse responseFtp = (FtpWebResponse)request.GetResponse();
        Console.WriteLine($"Upload status: {responseFtp.StatusDescription}");
    }
}

public class CatFact
{
    public string fact { get; set; }
    public int length { get; set; }
}
