using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace lab8
{
    public partial class Form1 : Form
    {
        int sost = 0;
        int t = 0;
        bool holdButtonPressed = false;
        public Form1()
        {
            InitializeComponent();
        }

        private void button1_Click(object sender, EventArgs e)
        {
            timer1.Enabled = true;
            if (sost == 0) 
            {
                sost = 1;
            }
        }

        private void timer1_Tick(object sender, EventArgs e)
        {
            switch (sost)
            {
                case 1:
                    if (door1.Width > 8)
                    {
                        door1.Width -= 1;
                        door2.Width -= 1;
                        door2.Left += 1;

                    }
                    else
                    {
                        sost = 3; 
                        t = 0;
                    }
                    break;

                case 2:
                    if (door1.Width < 65)
                    {
                        door1.Width += 1;
                        door2.Width += 1;
                        door2.Left -= 1;
                    }
                    else
                    {
                        sost = 0;
                        timer1.Enabled = false;
                    }
                    break;

                case 3:
                    if (!holdButtonPressed)
                    {
                        t++;
                        if (t > 50)
                        {
                            sost = 2;
                        }
                    }
                    break;
            }
        }

        private void button2_MouseDown(object sender, MouseEventArgs e)
        {
            holdButtonPressed = true;

            if (sost == 2)
            {
                sost = 1;
            }
            else if (sost == 0)
            {
                sost = 1;
            }
            timer1.Enabled = true;
        }

        private void button2_MouseUp(object sender, MouseEventArgs e)
        {
            holdButtonPressed = false;

            if (sost == 3)
            { 
                t = 0; 
            }
        }
    }
}
