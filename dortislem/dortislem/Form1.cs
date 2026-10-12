namespace dortislem
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
        }

        private void button1_Click(object sender, EventArgs e)
        {
            //Toplama iþlemi
            int x1 = Convert.ToInt32(textBox1.Text);
            int x2 = Convert.ToInt32(textBox2.Text);
            int sonuc = x1 + x2;
            label3.Text = sonuc.ToString();


        }

        private void button2_Click(object sender, EventArgs e)
        {
            //çýkarma
            int x1 = Convert.ToInt32(textBox1.Text);
            int x2 = Convert.ToInt32(textBox2.Text);
            int sonuc = x1 - x2;
            label3.Text = sonuc.ToString();
        }

        private void button3_Click(object sender, EventArgs e)
        {
            //çarpma
            int x1 = Convert.ToInt32(textBox1.Text);
            int x2 = Convert.ToInt32(textBox2.Text);
            int sonuc = x1 * x2;
            label3.Text = sonuc.ToString();
        }

        private void button4_Click(object sender, EventArgs e)
        {
            //bölme
            double x1 = Convert.ToInt32(textBox1.Text);
            double x2 = Convert.ToInt32(textBox2.Text);
            double sonuc = x1 / x2;
            label3.Text = sonuc.ToString();

        }
    }
}
