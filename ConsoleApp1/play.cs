//using System;
//using System.Collections.Generic;
//using System.Linq;
//using System.Text;
//using System.Threading.Tasks;
//using System.Threading;

//namespace ConsoleApp1
//{
//    internal class play
//    {
//        public void MyMethod()
//        {
//            Console.WriteLine("Thread is Running!");
//        }
//        static void Main(string[] args)
//        {
//            play p = new play();
//            Thread t=new Thread(p.MyMethod);
//            t.Start();
//            Thread.Sleep(1000);
//            Console.WriteLine("Main Thread is Running!");
//            t.Join();
//            Console.WriteLine("Thread has finished. Main thread is exiting...");





//        }
//    }
//}
