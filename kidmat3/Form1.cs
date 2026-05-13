using System;
using System.Data.SqlClient;
using System.Windows.Forms;
namespace kidmat3
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
        }

        private void btnBasla_Click(object sender, EventArgs e)
        {
            Form2 oyunFormu = new Form2();
            oyunFormu.KullaniciAd = txtAd.Text;
            oyunFormu.KullaniciSoyad = txtSoyad.Text;
            oyunFormu.KullaniciYas = int.Parse(txtYas.Text);
            oyunFormu.SecilenKategori = cmbKategori.SelectedItem.ToString();
            oyunFormu.Show();
            this.Hide();
        }

        private void cmbKategori_SelectedIndexChanged(object sender, EventArgs e)
        {

        }







        private void button1_Click(object sender, EventArgs e)
        {
            string skorlar = "--- EN YÜKSEK 10 SKOR ---\n\n";

            using (SqlConnection baglanti = new SqlConnection("Server=.;Database=kidmat;Trusted_Connection=True;"))
            {
                string sorgu = "SELECT TOP 10 Ad, Soyad, Skor FROM Kullanicilar ORDER BY Skor DESC, Tarih ASC";
                SqlCommand komut = new SqlCommand(sorgu, baglanti);

                try
                {
                    baglanti.Open();
                    SqlDataReader dr = komut.ExecuteReader();

                    int sira = 1;
                    while (dr.Read())
                    {
                        skorlar += $"{sira}. {dr["Ad"]} {dr["Soyad"]} - Puan: {dr["Skor"]}\n";
                        sira++;
                    }
                  
                }
               
            }
            MessageBox.Show(skorlar, "Liderlik Tablosu", MessageBoxButtons.OK );
        }
    }
}
