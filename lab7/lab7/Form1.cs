using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace lab7
{
    public partial class Form1 : Form
    {
        DateTime startTime;
        public Form1()
        {
            InitializeComponent();
            timer1.Interval = 1000;
            timer1.Enabled = true;
        }

        private void Form1_Load(object sender, EventArgs e)
        {
            maskedTextBox1.Text = DateTime.Now.ToString();

            maskedTextBox6.Text = DateTime.Now.ToLongTimeString();

            maskedTextBox5.Text = DateTime.Now.ToLongDateString();

            DateTime birthDate = new DateTime(2007, 4, 25);
            maskedTextBox2.Text = birthDate.ToLongDateString();

            startTime = DateTime.Now;

        }

        private void timer1_Tick(object sender, EventArgs e)
        {
            maskedTextBox3.Text = DateTime.Now.ToLongTimeString();

            TimeSpan elapsed = DateTime.Now.Subtract(startTime);
            maskedTextBox4.Text = Math.Round(elapsed.TotalSeconds, 0).ToString();
         }
    }
}
