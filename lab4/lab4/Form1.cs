using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace lab4
{
    public partial class Form1 : Form
    {
        string greeting;
        string recipient;
        string eventName;
        string place;
        string sender;
        DateTime eventDate;

        public Form1()
        {
            InitializeComponent();
        }

        private void buttonPreview_Click(object sender, EventArgs e)
        {

            if (radioButton1.Checked)
                greeting = radioButton1.Text;
            else if (radioButton2.Checked)
                greeting = radioButton2.Text;
            else if (radioButton3.Checked)
                greeting = radioButton3.Text;

            recipient = comboBox1.Text;

            eventName = textBoxEvent.Text;

            place = textBoxPlace.Text;

            sender = textBoxSender.Text;

            eventDate = monthCalendar1.SelectionStart;

            textBoxOutput.Clear();
            textBoxOutput.Text = greeting + " " + recipient + "!\r\n\r\n";
            if (checkBox1.Checked)
            {
                textBoxOutput.Text += "Приглашаю Вас c супругой на " + eventName + "\r\n";
            }
            else
            {
                textBoxOutput.Text += "Приглашаю Вас на " + eventName + "\r\n";
            }
            textBoxOutput.Text += "которое состоится " + place + "\r\n";
            textBoxOutput.Text += eventDate.ToLongDateString() + ".\r\n\r\n";
            if (checkBox2.Checked)
            {
                textBoxOutput.Text += "Искренне Ваш,\r\n" + sender;
            }
            else
            {
                textBoxOutput.Text += sender;
            }
        }

        private void buttonReady_Click(object sender, EventArgs e)
        {

            int copies = (int)numericUpDownCopies.Value;


            string currentText = textBoxOutput.Text;

            textBoxOutput.Clear();

            for (int i = 0; i < copies; i++)
            {
                textBoxOutput.Text += currentText;

                if (i < copies - 1)
                {
                    textBoxOutput.Text += "\r\n\r\n----------------------\r\n\r\n";
                }
            }
        }

        private void buttonClear_Click(object sender, EventArgs e)
        {

            textBoxEvent.Clear();
            textBoxPlace.Clear();
            textBoxOutput.Clear();


            radioButton1.Checked = true;

            monthCalendar1.SelectionStart = DateTime.Now;

            checkBox1.Checked = false;
            checkBox2.Checked = false;

            numericUpDownCopies.Value = 1;
        }
    }
}
