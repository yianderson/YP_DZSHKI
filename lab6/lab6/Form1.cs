using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace lab6
{
    public partial class Form1 : Form
    {
        double firstOperand;
        double secondOperand;
        double result;
        string operation;
        bool isNewNumber = true;
        bool isPointUsed = false;

        public Form1()
        {
            InitializeComponent();
        }

        private void textBox1_TextChanged(object sender, EventArgs e)
        {

        }

        private void Form1_Load(object sender, EventArgs e)
        {

        }

        private void button1_Click(object sender, EventArgs e)
        {
            Button clickedkButton = (Button)sender;
            if (isNewNumber)
            {
                textBox1.Text = "";
                isNewNumber = false;
            }
            textBox1.Text += clickedkButton.Text;
        }

        private void button11_Click(object sender, EventArgs e)
        {
            Button clickedkButton = (Button)sender;
            if (isNewNumber)
            {
                textBox1.Text = "";
                isNewNumber = false;
            }
            textBox1.Text += clickedkButton.Text;
        }

        private void button10_Click(object sender, EventArgs e)
        {
            Button clickedkButton = (Button)sender;
            if (isNewNumber)
            {
                textBox1.Text = "";
                isNewNumber = false;
            }
            textBox1.Text += clickedkButton.Text;
        }

        private void button9_Click(object sender, EventArgs e)
        {
            Button clickedkButton = (Button)sender;
            if (isNewNumber)
            {
                textBox1.Text = "";
                isNewNumber = false;
            }
            textBox1.Text += clickedkButton.Text;
        }

        private void button8_Click(object sender, EventArgs e)
        {
            Button clickedkButton = (Button)sender;
            if (isNewNumber)
            {
                textBox1.Text = "";
                isNewNumber = false;
            }
            textBox1.Text += clickedkButton.Text;
        }

        private void button7_Click(object sender, EventArgs e)
        {
            Button clickedkButton = (Button)sender;
            if (isNewNumber)
            {
                textBox1.Text = "";
                isNewNumber = false;
            }
            textBox1.Text += clickedkButton.Text;
        }

        private void button6_Click(object sender, EventArgs e)
        {
            Button clickedkButton = (Button)sender;
            if (isNewNumber)
            {
                textBox1.Text = "";
                isNewNumber = false;
            }
            textBox1.Text += clickedkButton.Text;
        }

        private void button5_Click(object sender, EventArgs e)
        {
            Button clickedkButton = (Button)sender;
            if (isNewNumber)
            {
                textBox1.Text = "";
                isNewNumber = false;
            }
            textBox1.Text += clickedkButton.Text;
        }

        private void button4_Click(object sender, EventArgs e)
        {
            Button clickedkButton = (Button)sender;
            if (isNewNumber)
            {
                textBox1.Text = "";
                isNewNumber = false;
            }
            textBox1.Text += clickedkButton.Text;
        }

        private void button3_Click(object sender, EventArgs e)
        {
            Button clickedkButton = (Button)sender;
            if (isNewNumber)
            {
                textBox1.Text = "";
                isNewNumber = false;
            }
            textBox1.Text += clickedkButton.Text;
        }

        private void button13_Click(object sender, EventArgs e)
        {
            firstOperand = Convert.ToDouble(textBox1.Text);
            operation = "+";
            isNewNumber = true;
            isPointUsed = false;
        }

        private void button14_Click(object sender, EventArgs e)
        {
            firstOperand = Convert.ToDouble(textBox1.Text);
            operation = "-";
            isNewNumber = true;
            isPointUsed = false;
        }

        private void button20_Click(object sender, EventArgs e)
        {
            try
            {
                secondOperand = Convert.ToDouble(textBox1.Text);

                switch (operation)
                {
                    case "+":
                        result = firstOperand + secondOperand;
                        break;

                    case "-":
                        result = firstOperand - secondOperand;
                        break;

                    case "*":
                        result = firstOperand * secondOperand;
                        break;

                    case "/":
                        if (secondOperand == 0)
                        {
                            MessageBox.Show("Ошибка");
                            textBox1.Text = "0";
                            isNewNumber = true;
                            isPointUsed = false;
                            return;
                        }

                        else
                        {
                            result = firstOperand / secondOperand;
                        }
                        break;

                    default:
                        result = secondOperand;
                        break;
                }

                textBox1.Text = result.ToString();
            }

            catch (FormatException)
            {
                MessageBox.Show("Ошибка ввода");
                textBox1.Text = "0";
                isNewNumber = true;
                isPointUsed = false;
            }

            catch (Exception ex)
            {
                MessageBox.Show("Произошла ошибка");
            }
            isNewNumber = true;
            isPointUsed = false;
        }

        private void button15_Click(object sender, EventArgs e)
        {
            firstOperand = Convert.ToDouble(textBox1.Text);
            operation = "*";
            isNewNumber = true;
            isPointUsed = false;
        }

        private void button16_Click(object sender, EventArgs e)
        {
            firstOperand = Convert.ToDouble(textBox1.Text);
            operation = "-";
            isNewNumber = true;
            isPointUsed = false;
        }

        private void button2_Click(object sender, EventArgs e)
        {
            if (isNewNumber)
            {
                textBox1.Text = "0,";
                isNewNumber = false;
                isPointUsed = true;
                return;

            }

            if (!isPointUsed)
            {
                textBox1.Text += ",";
                isPointUsed = true;

            }

        }

        private void button17_Click(object sender, EventArgs e)
        {
            double currentValue = Convert.ToDouble(textBox1.Text);
            currentValue = -currentValue;
            textBox1.Text = currentValue.ToString();
        }

        private void button18_Click(object sender, EventArgs e)
        {
            double currentValue = Convert.ToDouble(textBox1.Text);
            if (currentValue == 0)
            {
                MessageBox.Show("Ошибка");
                return;
            }
            double result = 1 / currentValue;
            textBox1.Text = result.ToString();
            isNewNumber = true;
            isPointUsed = false;
        }

        private void button19_Click(object sender, EventArgs e)
        {
            double currentValue = Convert.ToDouble(textBox1.Text);
            if (currentValue < 0)
            {
                MessageBox.Show("Ошибка");
                return;
            }
            double result = Math.Sqrt(currentValue);
            textBox1.Text = result.ToString();
            isNewNumber = true;
            isPointUsed = false;
        }

        private void button12_Click(object sender, EventArgs e)
        {
            textBox1.Text = "0";
            firstOperand = 0;
            secondOperand = 0;
            result = 0;
            operation = "";
            isNewNumber = true;
            isPointUsed = false;
        }
    }
}
