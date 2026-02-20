using System;
using System.Diagnostics;
using System.Net.Http;

// Initial synchronous code: Downloads files as binary, gets length in memory (blocks the main thread)

class Program
{
    static HttpClient httpClient = new HttpClient();

    static string[] urls = {
        "http://ipv4.download.thinkbroadband.com/5MB.zip",
        "http://ipv4.download.thinkbroadband.com/10MB.zip",
        "http://ipv4.download.thinkbroadband.com/20MB.zip",
        "http://ipv4.download.thinkbroadband.com/50MB.zip"
    };

    static async Task Main(string[] args)
    {
        httpClient.DefaultRequestHeaders.UserAgent.ParseAdd("Mozilla/5.0 (Windows NT 10.0; Win64; x64) AppleWebKit/537.36 (KHTML, like Gecko) Chrome/121.0.0.0 Safari/537.36");

        Stopwatch sw = Stopwatch.StartNew();

        foreach (string url in urls)
        {
            DownloadFileSync(url);
        }

        sw.Stop();
        Console.WriteLine($"All files downloaded. Time: {sw.Elapsed.TotalSeconds} sec.");
    }

    static void DownloadFileSync(string url)
    {
        Console.WriteLine($"Starting download {url}");
        byte[] content = httpClient.GetByteArrayAsync(url).Result;  // Blocks!
        Console.WriteLine($"Downloaded {url}, length: {content.Length} bytes");
        // No saving to disk - just get length in memory
    }
}
