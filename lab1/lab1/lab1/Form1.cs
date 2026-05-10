using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using static System.Windows.Forms.VisualStyles.VisualStyleElement;

namespace lab1
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
        }

        private void maskedTextBox1_MaskInputRejected(object sender, MaskInputRejectedEventArgs e)
        {

        }

        private void label1_Click(object sender, EventArgs e)
        {

        }

        private void button1_Click(object sender, EventArgs e)
        {
            double v, t, s;
            v = Convert.ToDouble(TextBox3.Text); 
            t = Convert.ToDouble(TextBox2.Text); 
            s = v * t; 
            TextBox1.Text = Convert.ToString(s);
        }

        private void button2_Click(object sender, EventArgs e)
        {
            double v, t, s;
            v = Convert.ToDouble(TextBox3.Text); 
            s = Convert.ToDouble(TextBox1.Text);
            t = s / v; 
            TextBox2.Text = Convert.ToString(t);
        }

        private void button3_Click(object sender, EventArgs e)
        {
            double v, t, s;
            t = Convert.ToDouble(TextBox2.Text);
            s = Convert.ToDouble(TextBox1.Text);
            v = s / t;
            TextBox3.Text = Convert.ToString(v);
        }
    }
}
