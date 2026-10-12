namespace ortalamaders
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
        }

        private void button1_Click(object sender, EventArgs e)
        {
            double x = Convert.ToInt32(textBox1.Text);
            double y = Convert.ToInt32(textBox2.Text);
            double z = Convert.ToInt32(textBox3.Text);
            double n = Convert.ToInt32(textBox4.Text);
            double ortalama = x + y + z + n;
            double sonuc = ortalama / 4;
            label5.Text = textBox5.Text + " Ortalaman = " + sonuc.ToString();

        }

        private void textBox1_TextChanged(object sender, EventArgs e)
        {

        }

        private void label3_Click(object sender, EventArgs e)
        {

        }

        private void button2_Click(object sender, EventArgs e)
        {
            
            MessageBox.Show("çýkýþ yapýldý");

        }
    }
}
