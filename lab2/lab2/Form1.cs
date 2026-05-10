using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Security.Cryptography;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace lab2
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
        }

        private void textBox1_TextChanged(object sender, EventArgs e)
        {

        }

        private void button1_Click(object sender, EventArgs e)
        {
            pictureBox2.Visible = false;
            pictureBox3.Visible = false;
            pictureBox1.Visible = true;

            double r1, r2, r3;

            
            if (double.TryParse(textBox1.Text, out r1) &&
                double.TryParse(textBox2.Text, out r2) &&
                double.TryParse(textBox3.Text, out r3))
            {
                
                double ro = 1 / (1 / r1 + 1 / r2 + 1 / r3);
                label5.Text = ro.ToString();
            }
            else
            {
                
                label5.Text = "Ошибка ввода!";
            }
        }

        private void button2_Click(object sender, EventArgs e)
        {
            pictureBox2.Visible = true;
            pictureBox3.Visible = false;
            pictureBox1.Visible = false;

            double r1, r2, r3;


            if (double.TryParse(textBox1.Text, out r1) &&
                double.TryParse(textBox2.Text, out r2) &&
                double.TryParse(textBox3.Text, out r3))
            {

                double ro = r1 + r2 + r3;
                label5.Text = ro.ToString();
            }
            else
            {

                label5.Text = "Ошибка ввода!";
            }
        }

        private void button3_Click(object sender, EventArgs e)
        {
            pictureBox2.Visible = false;
            pictureBox3.Visible = true;
            pictureBox1.Visible = false;

            double r1, r2, r3;


            if (double.TryParse(textBox1.Text, out r1) &&
                double.TryParse(textBox2.Text, out r2) &&
                double.TryParse(textBox3.Text, out r3))
            {
                if (r1 == 0 || r2 == 0 || r3 == 0)
                {
                    label5.Text = "Ошибка: 0 Ом";
                }
                else
                {
                    double r23 = 1 / (1 / r2 + 1 / r3);

                    double ro = r1 + r23;

                    label5.Text = ro.ToString();
                }
            }
            else
            {

                label5.Text = "Ошибка ввода!";
            }
        }

        private void label5_Click(object sender, EventArgs e)
        {
            
        }

        private void pictureBox3_Click(object sender, EventArgs e)
        {

        }
    }
}
