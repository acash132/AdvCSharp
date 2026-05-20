//using System;
//using System.Collections.Generic;
//using System.Linq;
//using System.Text;
//using System.Threading.Tasks;
//using System.Threading;

//namespace ConsoleApp1
//{
//    internal class ThreadLifeCycle
//    {
//        static void Main(string[] args)
//        {
//            Thread t1 = new Thread(() =>
//            {
//                Console.WriteLine("Thread is running...");
//                Thread.Sleep(2000);
//                Console.WriteLine("Thread is exiting...");
//            });
//            Console.WriteLine("Starting thread...");
//            t1.Start();
//            Console.WriteLine("Main thread is doing other work...");
//            Thread.Sleep(1000);
//            Console.WriteLine("Main thread is waiting for the thread to finish...");
//            t1.Join();
//            Console.WriteLine("Thread has finished. Main thread is exiting...");
//        }
//    }
//}
