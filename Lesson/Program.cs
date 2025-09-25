using System;
using System.Threading;

class Program
{
    static Mutex mutex = new Mutex();

    static Semaphore semaphore = new Semaphore(3, 3);

    static SemaphoreSlim semaphoreSlim = new SemaphoreSlim(3, 3);

    static void Main()
    {
        // #MUTEX 
        Thread t1 = new Thread(UseMutex);
        Thread t2 = new Thread(UseMutex);
        t1.Start();
        t2.Start();

        // #SEMAPHORE 
        Thread t3 = new Thread(UseSemaphore);
        Thread t4 = new Thread(UseSemaphore);
        Thread t5 = new Thread(UseSemaphore);
        Thread t6 = new Thread(UseSemaphore);
        t3.Start();
        t4.Start();
        t5.Start();
        t6.Start();

        // #SEMAPHORESLIM 
        Thread t7 = new Thread(UseSemaphoreSlim);
        Thread t8 = new Thread(UseSemaphoreSlim);
        Thread t9 = new Thread(UseSemaphoreSlim);
        t7.Start();
        t8.Start();
        t9.Start();
    }

    // #MUTEX
    static void UseMutex()
    {
        Console.WriteLine($"{Thread.CurrentThread.ManagedThreadId} is trying to access with Mutex...");
        mutex.WaitOne();
        Console.WriteLine($"{Thread.CurrentThread.ManagedThreadId} entered the critical section with Mutex.");
        Thread.Sleep(2000);
        Console.WriteLine($"{Thread.CurrentThread.ManagedThreadId} leaving the critical section with Mutex.");
        mutex.ReleaseMutex();
    }

    // #SEMAPHORE
    static void UseSemaphore()
    {
        Console.WriteLine($"{Thread.CurrentThread.ManagedThreadId} is trying to access with Semaphore...");
        semaphore.WaitOne();
        Console.WriteLine($"{Thread.CurrentThread.ManagedThreadId} entered the critical section with Semaphore.");
        Thread.Sleep(2000);
        Console.WriteLine($"{Thread.CurrentThread.ManagedThreadId} leaving the critical section with Semaphore.");
        semaphore.Release();
    }

    // #SEMAPHORESLIM
    static void UseSemaphoreSlim()
    {
        Console.WriteLine($"{Thread.CurrentThread.ManagedThreadId} is trying to access with SemaphoreSlim...");
        semaphoreSlim.Wait();
        Console.WriteLine($"{Thread.CurrentThread.ManagedThreadId} entered the critical section with SemaphoreSlim.");
        Thread.Sleep(2000);
        Console.WriteLine($"{Thread.CurrentThread.ManagedThreadId} leaving the critical section with SemaphoreSlim.");
        semaphoreSlim.Release();
    }
}