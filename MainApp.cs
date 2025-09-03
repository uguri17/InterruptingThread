using System;
using System.Security.Permissions;
using System.Threading;

namespace InterruptingThread
{
    class SideTask
    {
        int count;

        public SideTask(int count)
        {
            this.count = count;
        }

        public void KeepAlive()
        {
            try
            {
                Console.WriteLine("Running thread isn't gonna be interrupted");
                Thread.Sleep(100);

                while (count > 0)
                {
                    Console.WriteLine($"{count--} left");

                    Console.WriteLine("Enterning into WaitJoinSleep State...");
                    Thread.Sleep(10);
                }
                Console.WriteLine("Count: 0");
            }
            catch (ThreadInterruptedException e)
            {
                Console.WriteLine(e);
            }
            finally
            {
                Console.WriteLine("Clearing resource");
            }
        }
    }
    
    class MainApp
    {
        static void Main(string[] args)
        {
            SideTask task = new SideTask(100);
            Thread th1 = new Thread(new ThreadStart(task.KeepAlive));
            th1.IsBackground = false;

            Console.WriteLine("Starting thread...");
            th1.Start();

            Thread.Sleep(100);            

            Console.WriteLine("Interrupting thread...");
            th1.Interrupt();

            Console.WriteLine("Wating until thread stops...");
            th1.Join();

            Console.WriteLine("Finished");
        }
    }
}
