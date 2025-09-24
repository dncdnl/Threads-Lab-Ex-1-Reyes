using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace Threads_Lab_Ex_1_Reyes
{
    public partial class frmBasicThread : Form
    {
        public frmBasicThread()
        {
            InitializeComponent();
        }

        private void btnRun_Click(object sender, EventArgs e)
        {
            //Creating a thread object and passing the method to be executed by the thread
            lblThread.Text = "-Before Starting Thread-";
            Console.WriteLine("-Before Starting Thread-");

            //Creating two threads
            Thread ThreadA = new Thread(MyThreadClass.Thread1);
            Thread ThreadB = new Thread(MyThreadClass.Thread1);

            //Giving names to the threads
            ThreadA.Name = "Thread A Process";
            ThreadB.Name = "Thread B Process";

            //Threads are started
            ThreadA.Start();
            ThreadB.Start();

            //Threads are joined
            ThreadA.Join();
            ThreadB.Join();

            //Displaying a message after the threads are done executing
            Console.WriteLine("-End of Thread-");
            lblThread.Text = "-End of Thread-";
        }
    }
}
