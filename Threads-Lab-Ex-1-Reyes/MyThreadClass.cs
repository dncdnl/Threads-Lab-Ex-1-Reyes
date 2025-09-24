using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading;
using System.Threading.Tasks;

namespace Threads_Lab_Ex_1_Reyes
{
    internal class MyThreadClass
    {
        // Created a static method named Thread1
        public static void Thread1()
        {
            //Creating a For loop that terminates the thread in the fifth attempt
            for(int x = 0; x <= 5; x++)
            {
                // Displaying the current thread and suspending the thread for 1.5 seconds
                Thread thread =Thread.CurrentThread;
                Console.WriteLine("Name of Thread: " + thread.Name + " = " + x);
                Thread.Sleep(1500);
            }

        }
    }
}
