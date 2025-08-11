using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading;
using System.Threading.Tasks;

namespace MultiThreading
{
    class myclass
    {
        public void method1()
        {
            for (int i = 0; i < 10; i++)
            {
                Console.WriteLine("Method1: " + i);
                //System.Threading.Thread.Sleep(100); // Simulate work
            }
        }
        public void method2()
        {
            for (int i = 0; i < 10; i++)
            {
                Console.WriteLine("Method2: " + i);
                //System.Threading.Thread.Sleep(100); // Simulate work
            }
        }
    }
    internal class Program
    {
        static void Main(string[] args)
        {
            myclass mc = new myclass();
            // Create two threads
          
            ThreadStart ts1 = new ThreadStart(mc.method1);
            Thread thread1 = new Thread(ts1);
            thread1.Start(); // Start the first thread
            ThreadStart ts2 = new ThreadStart(mc.method2);
            Thread thread2 = new Thread(ts2);
            thread2.Start(); // Start the second thread
        }
    }
}
