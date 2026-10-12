using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace artıproje
{
    public partial class Form1: Form
    {
        public Form1()
        {
            InitializeComponent();
        }

        private void button1_Click(object sender, EventArgs e)
        {
           double x = Convert.ToDouble(textBox1.Text);    
           double y = Convert.ToDouble(textBox2.Text);
           double c = Convert.ToDouble(textBox3.Text);
           double z = Convert.ToDouble(textBox5.Text);
           double b = Convert.ToDouble(textBox6.Text);

            double sonuc = ((x * y + c / z) - b);
            sonuc *= sonuc;

            textBox4.Text = sonuc.ToString();

        }

        private void label7_Click(object sender, EventArgs e)
        {

        }
    }
}
