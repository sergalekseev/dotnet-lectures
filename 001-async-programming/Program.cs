using System;
using System.Diagnostics;
using System.Net.Http;

// Initial synchronous code: Downloads files as binary, gets length in memory (blocks the main thread)

class Program
{
    static HttpClient httpClient = new HttpClient();

    static void Main(string[] args)
    {
        Stopwatch sw = Stopwatch.StartNew();

        // Synchronous download (blocks)
        DownloadFileSync("https://www.gutenberg.org/files/84/84-0.txt");
        DownloadFileSync("https://www.gutenberg.org/files/768/768-0.txt");
        DownloadFileSync("https://www.gutenberg.org/files/2701/2701-0.txt");
        DownloadFileSync("https://www.gutenberg.org/files/1342/1342-0.txt");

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