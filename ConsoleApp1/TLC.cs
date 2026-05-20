using System;
using System.Threading;

namespace ConsoleApp1
{
    internal class play
    {
        public void MyMethod()
        {
            Console.WriteLine($"\n  [Thread] Current State: {Thread.CurrentThread.ThreadState} (Thread is Running!)");

            Console.WriteLine("  [Thread] Going to sleep for 2 seconds to change state...");
            // Pausing the thread puts it into the WaitSleepJoin state
            Thread.Sleep(2000);

            Console.WriteLine("  [Thread] Woke up and is now finishing its task.");
        }

        static void Main(string[] args)
        {
            // 1. Create an instance of the class to access the non-static MyMethod
            play p = new play();

            // 2. UNSTARTED STATE: Thread object is created but Start() is not called yet
            Thread t = new Thread(p.MyMethod);
            Console.WriteLine($"[Main] State after new Thread(): {t.ThreadState}");

            // 3. RUNNING STATE: Start the thread
            t.Start();
            Console.WriteLine($"[Main] State right after Start(): {t.ThreadState}");

            // Pause the Main thread for half a second to guarantee 't' has time to enter its Sleep() block
            Thread.Sleep(500);

            // 4. WAIT/SLEEP/JOIN STATE: Thread 't' is currently executing Thread.Sleep(2000)
            Console.WriteLine($"[Main] State while thread is sleeping: {t.ThreadState}");

            // 5. STOPPED STATE: Join() blocks the Main thread until thread 't' completely finishes
            t.Join();
            Console.WriteLine($"\n[Main] State after Join() (Thread finished): {t.ThreadState}");

            Console.ReadLine();
        }
    }
}