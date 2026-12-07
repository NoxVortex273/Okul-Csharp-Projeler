using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace modalma1
{
    public partial class Form1: Form
    {
        public Form1()
        {
            InitializeComponent();
        }

        private void button1_Click(object sender, EventArgs e)
        {
            int dogumyili = Convert.ToInt32(textBox1.Text);
            int yas = 2026 - dogumyili;
            if (yas > 0 && yas <= 2)
            {
                MessageBox.Show("bebeksiniz. yaşınız: " + yas);
            }
            else if (yas > 2 && yas <= 14)
            {
                MessageBox.Show("çocuksunuz. yaşınız: " + yas);
            }
            else if (yas > 14 && yas <= 25)
            {
                MessageBox.Show("gençsiniz. yaşınız: " + yas);
            }
            else if (yas > 25 && yas <= 65)
            {
                MessageBox.Show("yetişkinsiniz. yaşınız: " + yas);
            }
            else if (yas > 65)
            {
                MessageBox.Show("yaşlısınız. yaşınız: " + yas);
            }
            else
            {
                MessageBox.Show("lütfen doğum yılınızı doğru girin");
            }
        }

    }
}
