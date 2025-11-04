using System;
using System.IO;
using System.Net.Http;
using System.Threading.Tasks;
using System.Diagnostics;
using System.Collections.Generic;

namespace ParallelFileDownload
{
    class Program
    {
        static async Task Main(string[] args)
        {
            var urls = new List<string>
            {
                "https://www.w3.org/WAI/ER/tests/xhtml/testfiles/resources/pdf/dummy.pdf",
                "https://jsonplaceholder.typicode.com/posts",
                "https://www.learningcontainer.com/wp-content/uploads/2020/05/sample-image-file-small-size.jpg"
            };

            var httpClient = new HttpClient();
            var stopwatch = Stopwatch.StartNew();

            Console.WriteLine("Starting parallel downloads...\n");

            var downloadTasks = new List<Task>();

            int index = 1;
            foreach (var url in urls)
            {
                string fileName = $"File_{index++}{Path.GetExtension(url)}";
                downloadTasks.Add(DownloadFileAsync(httpClient, url, fileName));
            }

            await Task.WhenAll(downloadTasks);

            stopwatch.Stop();
            Console.WriteLine($"\n All downloads completed in {stopwatch.ElapsedMilliseconds} ms.");
        }

        static async Task DownloadFileAsync(HttpClient client, string url, string fileName)
        {
            try
            {
                var data = await client.GetByteArrayAsync(url);
                // Use FileStream for async write if WriteAllBytesAsync is unavailable
                using (var fs = new FileStream(fileName, FileMode.Create, FileAccess.Write, FileShare.None, 4096, useAsync: true))
                {
                    await fs.WriteAsync(data, 0, data.Length);
                }
                Console.WriteLine($" Downloaded {fileName} ({data.Length / 1024.0:F2} KB)");
            }
            catch (Exception ex)
            {
                Console.WriteLine($" Error downloading {url}: {ex.Message}");
            }
        }
    }
}
