using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using static System.Windows.Forms.VisualStyles.VisualStyleElement.Button;

namespace radiobuttın1
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
        }



        private void button1_Click(object sender, EventArgs e)
        {
            int gs = Convert.ToInt32(textBox1.Text);

            label2.Text = "";

            if (radioButton1.Checked)
            {
                if (gs % 2 == 0)
                    label2.Text = "çift sayıdır";
                else
                    label2.Text = "çift sayı değildir";
            }

            if (radioButton2.Checked)
            {
                if (gs % 2 != 0)
                    label2.Text = "tek sayıdır";
                else
                    label2.Text = "tek sayı değildir";
            }

            if (radioButton3.Checked)
            {
                if (gs % 5 == 0)
                    label2.Text = "5 in katıdır";
                else
                    label2.Text = "5 in katı değildir";
            }

            if (radioButton4.Checked)
            {
                if (gs % 10 == 0)
                    label2.Text = "10 un katıdır";
                else
                    label2.Text = "10 un katı değildir";
            }

            if (radioButton5.Checked)
            {
                if (gs % 6 == 0)
                    label2.Text = "sayı çift ve 3 ün katıdır";
                else
                    label2.Text = "sayı çift ve 3 ün katı değildir";
                        
            }
        }
    }
}



                
                
                   