using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace projelabel
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
        }

        private void button1_Click(object sender, EventArgs e)
        {
            int sayi1 = Convert.ToInt32(textBox1.Text);
            int sayi2 = Convert.ToInt32(textBox2.Text);
            int sayi3 = Convert.ToInt32(textBox3.Text);
            
            if (sayi1 > sayi2 && sayi1 > sayi3)
            {
                label1.Text = "1. SAYI EN BÜYÜĞÜDÜR, KARESİ = " + (sayi1*sayi1) + " 'DİR";
            }
            else if (sayi2 > sayi1 && sayi2 > sayi3)
            {
                label1.Text = "2. SAYI EN BÜYÜĞÜDÜR, KARESİ = " + (sayi2*sayi2) + " 'DİR";
            }
            else
            {
                label1.Text = "3. SAYI EN BÜYÜĞÜDÜR, KARESİ = " + (sayi3*sayi3) + " 'DİR";
            }

        }

    }
}
