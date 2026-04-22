using System;
using System.Diagnostics;
using System.Threading;

class Program
{
    static int primeCount = 0;

    static object monitorLock = new object();
    static object consoleLock = new object();

    static Mutex mutex = new Mutex();
    static Semaphore semaphore = new Semaphore(1, 1);

    static int syncType = 1;
    // 1 = Monitor
    // 2 = Mutex
    // 3 = Semaphore

    static void Main()
    {
        Console.WriteLine("Выберите вариант:");
        Console.WriteLine("1 - Monitor");
        Console.WriteLine("2 - Mutex");
        Console.WriteLine("3 - Semaphore");

        syncType = Convert.ToInt32(Console.ReadLine());

        Stopwatch sw = Stopwatch.StartNew();

        int threadCount = 4;
        Thread[] threads = new Thread[threadCount];

        int start = 1;
        int end = 10000;
        int part = (end - start + 1) / threadCount;

        for (int i = 0; i < threadCount; i++)
        {
            int threadNumber = i + 1;
            int localStart = start + i * part;
            int localEnd;

            if (i == threadCount - 1)
                localEnd = end;
            else
                localEnd = localStart + part - 1;

            threads[i] = new Thread(() => CountPrimes(localStart, localEnd, threadNumber));
            threads[i].Start();
        }

        for (int i = 0; i < threadCount; i++)
            threads[i].Join();

        sw.Stop();

        Console.WriteLine();
        Console.WriteLine("Всего простых чисел: " + primeCount);
        Console.WriteLine("Время выполнения: " + sw.ElapsedMilliseconds + " мс");
    }

    static void CountPrimes(int start, int end, int threadNumber)
    {
        for (int i = start; i <= end; i++)
        {
            lock (consoleLock)
            {
                Console.WriteLine("Поток " + threadNumber + ": проверяет " + i);
            }

            if (IsPrime(i))
            {
                AddPrime();

                lock (consoleLock)
                {
                    Console.WriteLine("Поток " + threadNumber + ": найдено простое число " + i);
                }
            }
        }
    }

    static void AddPrime()
    {
        if (syncType == 1)
        {
            Monitor.Enter(monitorLock);
            try
            {
                primeCount++;
            }
            finally
            {
                Monitor.Exit(monitorLock);
            }
        }
        else if (syncType == 2)
        {
            mutex.WaitOne();
            try
            {
                primeCount++;
            }
            finally
            {
                mutex.ReleaseMutex();
            }
        }
        else if (syncType == 3)
        {
            semaphore.WaitOne();
            try
            {
                primeCount++;
            }
            finally
            {
                semaphore.Release();
            }
        }
    }

    static bool IsPrime(int n)
    {
        if (n < 2)
            return false;

        for (int i = 2; i <= Math.Sqrt(n); i++)
        {
            if (n % i == 0)
                return false;
        }

        return true;
    }
}