using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Drawing.Configuration;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace ülkeler
{
    public partial class Form1: Form
    {
        public Form1()
        {
            InitializeComponent();
        }

        private void button2_Click(object sender, EventArgs e)
        {
            label1.Text = "ANKARA";
            label1.ForeColor = Color.DarkRed;
        }

        private void button3_Click(object sender, EventArgs e)
        {
            label1.Text = "SOFYA";
            label1.ForeColor = Color.DarkGreen;
        }

        private void button1_Click(object sender, EventArgs e)
        {
            label1.Text = "BAKÜ";
            label1.ForeColor = Color.Aqua;
        }

        private void button5_Click(object sender, EventArgs e)
        {
            float boyut = label1.Font.Size + 2f;
            label1.Font = new Font(label1.Font.FontFamily, boyut, label1.Font.Style);  


        }
    }
}
