using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Diagnostics;
using System.Diagnostics.Eventing.Reader;
using System.Drawing;
using System.Linq;
using System.Reflection.Emit;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace lab3
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
        }

        private void button1_Click(object sender, EventArgs e)
        {
            if (button1.Text == "ВКЛ")
            {
                button1.Text = "ВЫКЛ";  
            }

            else
            {
                button1.Text = "ВКЛ";   
            }
        }

        private void label1_MouseMove(object sender, MouseEventArgs e)
        {
            label1.Top += 3;
            if (label1.Top >= 200)
            {
                label1.Text = "фывафыв";
            }
        }

        private void label2_Click(object sender, EventArgs e)
        {

        }

        private void label3_Click(object sender, EventArgs e)
        {

        }

        private void textBox1_TextChanged(object sender, EventArgs e)
        {
            
            int balls = Convert.ToInt32(textBox1.Text);
            string grade = ""; 

            if (balls >= 144)
            {
                grade = "Отлично";
            }
            else if (balls >= 126) 
            {
                grade = "Хорошо";
            }
            else if (balls >= 108) 
            {
                grade = "Удовл.";
            }
            else 
            {
                grade = "Неудовлетворительно (или нет оценки)";
            }

            textBox2.Text = grade;
        }

        private void textBox2_TextChanged(object sender, EventArgs e)
        {

        }

        private void textBox3_TextChanged(object sender, EventArgs e)
        {
            if (double.TryParse(textBox3.Text, out double x))
            {

                double y = x <= 1 ? x * x : Math.Sqrt(x);


                label7.Text = y.ToString();
            }
        }

        private void textBox4_TextChanged(object sender, EventArgs e)
        {
            if (double.TryParse(textBox4.Text, out double x))
            {

                double y = (x > 0 && x <= 2) ? 0 : x*x;


                label9.Text = y.ToString();
            }
        }

        private void label13_Click(object sender, EventArgs e)
        {
            {
                string sex = textBox5.Text;
                int age = Convert.ToInt32(textBox6.Text);
                string result = "";

                if (sex == "М" && age >= 18 && age < 27)
                {
                    result = "Годен";
                }

                else
                {
                    result = "Не годен";
                }

                label13.Text = result;

            }
        }

        private void textBox7_TextChanged(object sender, EventArgs e)
        {

        }

        private void label13_TextChanged(object sender, EventArgs e)
        {

        }

        private void textBox6_TextChanged(object sender, EventArgs e)
        {
            string sex = textBox5.Text;
            int age = Convert.ToInt32(textBox6.Text);
            string result = "";

            if (sex == "М" && age >= 18 && age < 27)
            {
                result = "Годен";
            }

            else
            {
                result = "Не годен";
            }

            label13.Text = result;
        }

        private void textBox7_TextChanged_1(object sender, EventArgs e)
        {
            {
                string sex = textBox8.Text;
                int age = Convert.ToInt32(textBox7.Text);

                // Тернарный оператор: условие ? значение_если_истина : значение_если_ложь
                string result = (sex == "М" && age >= 18 && age < 27) ? "Годен" : "Не годен";

                label16.Text = result;
            }
        }

        private void textBox9_TextChanged(object sender, EventArgs e)
        {
            if (int.TryParse(textBox9.Text, out int month))
            {
                string season;

                switch (month)
                {
                    case 12:
                    case 1:
                    case 2:
                        season = "Зима";
                        break;
                    case 3:
                    case 4:
                    case 5:
                        season = "Весна";
                        break;
                    case 6:
                    case 7:
                    case 8:
                        season = "Лето";
                        break;
                    case 9:
                    case 10:
                    case 11:
                        season = "Осень";
                        break;
                    default:
                        season = "Введите число от 1 до 12";
                        break;
                }

                label21.Text = season;
            }
        }

        private void button2_Click(object sender, EventArgs e)
        {
            // Подсчитываем количество включенных чекбоксов
            int countChecked = 0;

            if (checkBox1.Checked) countChecked++;
            if (checkBox2.Checked) countChecked++;
            if (checkBox3.Checked) countChecked++;
            if (checkBox4.Checked) countChecked++;

            // Пункт A: Все включены?
            if (countChecked == 4)
                label22.Text = "Да";
            else
                label22.Text = "Нет";

            // Пункт B: Хотя бы один включен?
            if (countChecked >= 1)
                label23.Text = "Да";
            else
                label23.Text = "Нет";

            // Пункт C: Ровно два включены?
            if (countChecked == 2)
                label24.Text = "Да";
            else
                label24.Text = "Нет";
        }
    }
}
