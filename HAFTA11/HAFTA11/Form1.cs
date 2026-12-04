using static System.Windows.Forms.VisualStyles.VisualStyleElement;

namespace HAFTA11
{
    public partial class Form1 : Form
    {
        public Form1()
        {

            InitializeComponent();
        }

        private void textBox2_TextChanged(object sender, EventArgs e)
        {

        }

        private void button1_Click(object sender, EventArgs e)
        {
            String ad = textBox1.Text.Trim();
            int vize = Convert.ToInt32(textBox2.Text);
            int final = Convert.ToInt32(textBox3.Text);
            double ortalama = (vize * 0.4) + (final * 0.6);
            label5.Text = "Ortalama: " + ortalama.ToString("F2");
            if (ortalama >= 60)
            {
                label6.Text = " - Geçti";
                label6.ForeColor = Color.Green;
            }
            else
            {
                label6.Text = " - Kaldı";
                label6.ForeColor = Color.Red;
            }
            if (String.IsNullOrWhiteSpace(ad))
            {
                MessageBox.Show("Lütfen adınızı giriniz.");
                textBox1.Focus();
                return;
            }
            if (!int.TryParse(textBox2.Text, out vize) || vize < 0 || vize > 100)
            {
                MessageBox.Show("Lütfen geçerli bir vize notu giriniz (0-100).");
                textBox2.Focus();
                return;
            }
            if (!int.TryParse(textBox3.Text, out final) || final < 0 || final > 100)
            {
                MessageBox.Show("Lütfen geçerli bir final notu giriniz (0-100).");
                textBox3.Focus();
                return;
            }
            string harfNotu;

            if (ortalama >= 90)
            {
                harfNotu = "AA";
            }
            else if (ortalama >= 85)
            {
                harfNotu = "BA";
            }
            else if (ortalama >= 80)
            {
                harfNotu = "BB";
            }
            else if (ortalama >= 75)
            {
                harfNotu = "CB";
            }
            else if (ortalama >= 70)
            {
                harfNotu = "CC";
            }
            else if (ortalama >= 65)
            {
                harfNotu = "DC";
            }
            else if (ortalama >= 60)
            {
                harfNotu = "DD";
            }
            else
            {
                harfNotu = "FF";
            }
            label7.Text = harfNotu;


        }

        private void button2_Click(object sender, EventArgs e)
        {
            textBox1.Clear();

            textBox2.Clear();
            textBox3.Clear();
            label1.Text = "";
            label5.Text = "";
            label6.Text = "";

        }

        private void button3_Click(object sender, EventArgs e)
        {
            this.Close();
        }

        private void label7_Click(object sender, EventArgs e)
        {

        }

        //sınıf ortalaması hesaplama ama i uzunlukta olacak ekle butonuna basınca textbox sayısı kadar not girilecek ve ortalama hesaplanacak
        /*private void button4_Click(object sender, EventArgs e)
        {
            double toplam = 0;
            int sayac = 0;
            int sayi = Convert.ToInt32(TextBox.Text);
            foreach (Control control in this.Controls)
            {
                if (control ==  TextBox  && TextBox.Name.StartsWith("textBox"))
                {
                    if (double.TryParse(TextBox .Text, out double not))
                    {
                        toplam += not;
                        sayac++;
                    }
                }
            }
            if (sayac > 0)
            {
                double sinifOrtalamasi = toplam / sayac;
                MessageBox.Show("Sınıf Ortalaması: " + sinifOrtalamasi.ToString("F2"));
            }
            else
            {
                MessageBox.Show("Hiçbir not girilmedi.");
            }
        }*/
    }
}
