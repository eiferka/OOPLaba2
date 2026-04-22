using System;
using System.Diagnostics;
using System.Net.Http;

class Program
{
    static void Main()
    {
        string url1 = "https://jsonplaceholder.typicode.com/posts/1";
        string url2 = "https://jsonplaceholder.typicode.com/users/1";
        string url3 = "https://jsonplaceholder.typicode.com/todos/1";

        Stopwatch stopwatch = new Stopwatch();
        stopwatch.Start();

        HttpClient client = new HttpClient();

        try
        {
            Console.WriteLine("Запрос 1:");
            SendRequest(client, url1);

            Console.WriteLine();
            Console.WriteLine("Запрос 2:");
            SendRequest(client, url2);

            Console.WriteLine();
            Console.WriteLine("Запрос 3:");
            SendRequest(client, url3);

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

    static void SendRequest(HttpClient client, string url)
    {
        HttpResponseMessage response = client.GetAsync(url).Result;

        if (!response.IsSuccessStatusCode)
        {
            throw new Exception("Сервер " + url + " вернул ошибку " + response.StatusCode);
        }

        string json = response.Content.ReadAsStringAsync().Result;

        Console.WriteLine("Адрес: " + url);
        Console.WriteLine("Ответ в формате JSON:");
        Console.WriteLine(json);
    }
}