using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.IO;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace lab5
{
    public partial class Form1 : Form
    {
        private string currentFileName = string.Empty;

        public Form1()
        {
            InitializeComponent();
        }

        private void схToolStripMenuItem_Click(object sender, EventArgs e)
        {
            saveFileDialog1.Filter = "Текстовые файлы (*.txt)|*.txt|Все файлы (*.*)|*.*";
            saveFileDialog1.DefaultExt = "txt";

            if (saveFileDialog1.ShowDialog() == DialogResult.OK)
            {
                try
                {
                    currentFileName = saveFileDialog1.FileName;
                    richTextBox1.SaveFile(currentFileName, RichTextBoxStreamType.PlainText);
                    this.Text = Path.GetFileName(currentFileName);
                }
                catch (Exception ex)
                {
                    MessageBox.Show("Ошибка при сохранении файла: " + ex.Message);
                }
            }
        }

        private void новыйToolStripMenuItem_Click(object sender, EventArgs e)
        {
            richTextBox1.Clear();
            currentFileName = string.Empty;
            this.Text = "Безымянный";
        }

        private void открытьToolStripMenuItem_Click(object sender, EventArgs e)
        {

            openFileDialog1.Filter = "Текстовые файлы (*.txt)|*.txt|Все файлы (*.*)|*.*";

            if (openFileDialog1.ShowDialog() == DialogResult.OK)
            {
                try
                {
                    currentFileName = openFileDialog1.FileName;
                    richTextBox1.LoadFile(currentFileName, RichTextBoxStreamType.PlainText);
                    this.Text = Path.GetFileName(currentFileName);
                }
                catch (Exception ex)
                {
                    MessageBox.Show("Ошибка при открытии файла: " + ex.Message);
                }
            }
        }

        private void сохранитьToolStripMenuItem_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrEmpty(currentFileName))
            {

                схToolStripMenuItem_Click(sender, e);
            }
            else
            {
                try
                {
                    richTextBox1.SaveFile(currentFileName, RichTextBoxStreamType.PlainText);
                }
                catch (Exception ex)
                {
                    MessageBox.Show("Ошибка при сохранении файла: " + ex.Message);
                }
            }
        }

        private void выходToolStripMenuItem_Click(object sender, EventArgs e)
        {
            Application.Exit();
        }

        private void шрифтToolStripMenuItem_Click(object sender, EventArgs e)
        {

            fontDialog1.Font = richTextBox1.Font;

            if (fontDialog1.ShowDialog() == DialogResult.OK)
            {

                richTextBox1.Font = fontDialog1.Font;
            }
        }

        private void цветФонToolStripMenuItem_Click(object sender, EventArgs e)
        {
            colorDialog1.Color = richTextBox1.BackColor;

            if (colorDialog1.ShowDialog() == DialogResult.OK)
            {
                richTextBox1.BackColor = colorDialog1.Color;
            }
        }
    }
}
