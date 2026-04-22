using System;
using System.Diagnostics;
using System.Net.Http;
using System.Threading.Tasks;

class Program
{
    static async Task Main()
    {
        string url1 = "https://jsonplaceholder.typicode.com/posts/1";
        string url2 = "https://jsonplaceholder.typicode.com/users/1";
        string url3 = "https://jsonplaceholder.typicode.com/todos/1";

        Stopwatch stopwatch = new Stopwatch();
        stopwatch.Start();

        HttpClient client = new HttpClient();

        try
        {
            Task<string> task1 = SendRequest(client, url1);
            Task<string> task2 = SendRequest(client, url2);
            Task<string> task3 = SendRequest(client, url3);

            string[] results = await Task.WhenAll(task1, task2, task3);

            Console.WriteLine("Запрос 1:");
            Console.WriteLine("Адрес: " + url1);
            Console.WriteLine("Ответ в формате JSON:");
            Console.WriteLine(results[0]);

            Console.WriteLine();
            Console.WriteLine("Запрос 2:");
            Console.WriteLine("Адрес: " + url2);
            Console.WriteLine("Ответ в формате JSON:");
            Console.WriteLine(results[1]);

            Console.WriteLine();
            Console.WriteLine("Запрос 3:");
            Console.WriteLine("Адрес: " + url3);
            Console.WriteLine("Ответ в формате JSON:");
            Console.WriteLine(results[2]);

            stopwatch.Stop();
            Console.WriteLine();
            Console.WriteLine("Общее время работы: " + stopwatch.ElapsedMilliseconds + " мс");
        }
        catch (Exception ex)
        {
            stopwatch.Stop();
            Console.WriteLine();
            Console.WriteLine("Ошибка: " + ex.Message);
            Console.WriteLine("Время работы до ошибки: " + stopwatch.ElapsedMilliseconds + " мс");
        }
    }

    static async Task<string> SendRequest(HttpClient client, string url)
    {
        HttpResponseMessage response = await client.GetAsync(url);

        if (!response.IsSuccessStatusCode)
        {
            throw new Exception("Сервер " + url + " вернул ошибку " + response.StatusCode);
        }

        string json = await response.Content.ReadAsStringAsync();
        return json;
    }
}