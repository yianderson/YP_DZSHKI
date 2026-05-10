using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace lab9
{
    public partial class Form1 : Form
    {
        double angle;    
        double v_h;      
        double v_v;      
        double v;
        double g = 0.5;

        public Form1()
        {
            InitializeComponent();
        }

        private void button1_Click(object sender, EventArgs e)
        {
            v = Convert.ToDouble(textBox2.Text);
            angle = Convert.ToDouble(textBox1.Text) * Math.PI / 180;
            v_h = v * Math.Cos(angle);
            v_v = v * Math.Sin(angle);
            timer1.Enabled = true;

            projectile.Left = 124;
            projectile.Top = 273;
        }

        private void timer1_Tick(object sender, EventArgs e)
        {
            projectile.Left += (int)Math.Round(v_h, 0);
            projectile.Top -= (int)Math.Round(v_v, 0);
            v_v -= g;

            if (projectile.Left >= 680 && projectile.Top >= 244 && projectile.Top <= 346)
            {
                timer1.Enabled = false;
                MessageBox.Show("В яблочко!");
            }

            if (projectile.Top >= 361)  
            {
                timer1.Enabled = false;
                projectile.Top = 361;
                MessageBox.Show("Промах");
            }

            if (projectile.Left >= 795)
            {
                timer1.Enabled = false;
                projectile.Top = 795;
                MessageBox.Show("Промах");
            }
        }

    }
}
