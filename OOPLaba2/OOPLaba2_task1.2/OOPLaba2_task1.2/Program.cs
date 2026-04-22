using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.IO;
using System.Threading;

class Program
{
    static Semaphore semaphore = new Semaphore(3, 3);
    static Mutex mutex = new Mutex();
    static object locker = new object();

    static List<string> results = new List<string>();
    static int totalSum = 0;

    static void Main()
    {
        Stopwatch sw = Stopwatch.StartNew();

        string fileName = "sets.txt";

        if (!File.Exists(fileName))
            CreateFile(fileName);

        string[] lines = File.ReadAllLines(fileName);

        Thread[] threads = new Thread[lines.Length];

        for (int i = 0; i < lines.Length; i++)
        {
            int setNumber = i + 1;
            string line = lines[i];

            threads[i] = new Thread(() => ProcessSet(setNumber, line));
            threads[i].Start();
        }

        for (int i = 0; i < threads.Length; i++)
            threads[i].Join();

        sw.Stop();

        Console.WriteLine("Результаты:");
        for (int i = 0; i < results.Count; i++)
            Console.WriteLine(results[i]);

        Console.WriteLine();
        Console.WriteLine("Общий итог: " + totalSum);
        Console.WriteLine("Время выполнения: " + sw.ElapsedMilliseconds + " мс");
    }

    static void ProcessSet(int setNumber, string line)
    {
        semaphore.WaitOne();

        try
        {
            string[] parts = line.Split(' ');
            int sum = 0;

            for (int i = 0; i < parts.Length; i++)
            {
                sum += Convert.ToInt32(parts[i]);
            }

            int threadId = Thread.CurrentThread.ManagedThreadId;

            lock (locker)
            {
                results.Add("Набор " + setNumber + ": сумма = " + sum + ", поток = " + threadId);
            }

            mutex.WaitOne();
            try
            {
                totalSum += sum;
            }
            finally
            {
                mutex.ReleaseMutex();
            }
        }
        finally
        {
            semaphore.Release();
        }
    }

    static void CreateFile(string fileName)
    {
        Random rnd = new Random();
        List<string> lines = new List<string>();

        for (int i = 0; i < 15; i++)
        {
            string line = "";

            for (int j = 0; j < 100; j++)
            {
                int number = rnd.Next(1, 101);
                line += number.ToString();

                if (j != 99)
                    line += " ";
            }

            lines.Add(line);
        }

        File.WriteAllLines(fileName, lines);
    }
}