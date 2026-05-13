using System;
using System.Data.SqlClient;
using System.Drawing;
using System.IO;
using System.Windows.Forms;

namespace kidmat3
{
    public partial class Form2 : Form
    {
       
        public string KullaniciAd, KullaniciSoyad, SecilenKategori;
        public int KullaniciYas;
        int suankiDogruCevap;
        int toplamSkor = 0;
        int soruSayaci = 0;
        string baglantiCumlesi = "Server=.;Database=kidmat;Trusted_Connection=True;";

        public Form2()
        {
            InitializeComponent();
        }

        private void Form2_Load(object sender, EventArgs e)
        {
            SoruGetir();
        }

        private void SoruGetir()
        {
            using (SqlConnection baglanti = new SqlConnection(baglantiCumlesi))
            {
                string sorgu = "SELECT TOP 1 Resim, DogruCevap FROM Sorular WHERE Kategori=@kat ORDER BY NEWID()";
                SqlCommand komut = new SqlCommand(sorgu, baglanti);
                komut.Parameters.AddWithValue("@kat", SecilenKategori);
                try
                {
                    baglanti.Open();
                    SqlDataReader dr = komut.ExecuteReader();

                    if (dr.Read())
                    {
                        byte[] resimVerisi = (byte[])dr["Resim"];
                        using (MemoryStream ms = new MemoryStream(resimVerisi))
                        {
                            pictureBox1.Image = Image.FromStream(ms);
                            pictureBox1.SizeMode = PictureBoxSizeMode.Zoom;
                        }
                        suankiDogruCevap = (int)dr["DogruCevap"];
                    }
            }

        }
        


        private void btnKontrol_Click(object sender, EventArgs e)
        {
            if (int.TryParse(txtCevap.Text, out int tahmin))
            {
                if (tahmin == suankiDogruCevap)
                {
                    MessageBox.Show("Aferin , Doğru Bildin.");
                    toplamSkor += 10;
                }
                else
                {
                    MessageBox.Show("Yanlış cevap Doğrusu: " + suankiDogruCevap);
                }
                soruSayaci++;
                txtCevap.Clear(); 
                if (soruSayaci < 5) 
                {
                    SoruGetir(); 
                }
                else
                {
                    VeritabaninaKaydet(); 
                }
            }
          
        }







        private void VeritabaninaKaydet()
        {
            using (SqlConnection baglanti = new SqlConnection(baglantiCumlesi))
            {
                string sorgu = "INSERT INTO Kullanicilar (Ad, Soyad, Yas, Kategori, Skor) VALUES (@ad, @soyad, @yas, @kat, @skor)";
                SqlCommand komut = new SqlCommand(sorgu, baglanti);
                komut.Parameters.AddWithValue("@ad", KullaniciAd);
                komut.Parameters.AddWithValue("@soyad", KullaniciSoyad);
                komut.Parameters.AddWithValue("@yas", KullaniciYas);
                komut.Parameters.AddWithValue("@kat", SecilenKategori);
                komut.Parameters.AddWithValue("@skor", toplamSkor);

                baglanti.Open();
                komut.ExecuteNonQuery();
            }

            MessageBox.Show($"Oyun Bitti {KullaniciAd} Toplam Skorun: {toplamSkor}");
            Application.Exit();
        }
    }




}