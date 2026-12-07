using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Diagnostics.Eventing.Reader;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace termometre1
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
        }

        private void Form1_Load(object sender, EventArgs e)
        {
            label1.Text = string.Empty;
        }

        private void button1_Click(object sender, EventArgs e)
        {
            if (!int.TryParse(textBox1.Text, out int sicaklık))
            {
                MessageBox.Show("Lütfen geçerli bir sayı giriniz!");
                return;
            }

            if (sicaklık >= 30)
            {
                label1.Text = "SICAKKKKKKK";
                panel1.BackColor = Color.Red;
                pictureBox1.Image = Properties.Resources.red;
            }
            else if (sicaklık >= 10)
            {
                label1.Text = "normal";
                panel1.BackColor = Color.Orange;
                pictureBox1.Image = Properties.Resources.sari;
            }
            else if (sicaklık >= 0 && sicaklık > -10)
            {
                label1.Text = "Soğukk";
                panel1.BackColor = Color.Blue;
                pictureBox1.Image = Properties.Resources.cyan;
            }
            else
            {
                label1.Text = "ÇOK SOĞUKK";
                panel1.BackColor = Color.Cyan;
                pictureBox1.Image = Properties.Resources.mavi;
            }
        }
    }
}