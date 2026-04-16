using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using System.Data.SqlClient;
namespace Project_BankaTest
{
    public partial class Form3 : Form
    {
        public Form3()
        {
            InitializeComponent();
        }
        SqlConnection bgl = new SqlConnection(@"Data Source=.\SQLEXPRESS;Initial Catalog=DbBankamatık;Integrated Security=True;Encrypt=True;TrustServerCertificate=True");
        void Temizle()
        {
            txtAd.Text = "";
            txtSoyad.Text = "";
            mskTC.Text = "";
            mskTelefon.Text = "";
            mskHesapNo.Text = "";
            txtSıfre.Text = "";
        }
        private void btnKaydet_Click(object sender, EventArgs e)
        {
            bgl.Open();
            SqlCommand komut = new SqlCommand("INSERT INTO TBLKISILER (AD,SOYAD,TC,TELEFON,HESAPNO,SIFRE) VALUES (@P1,@P2,@P3,@P4,@P5,@P6)",bgl);
            komut.Parameters.AddWithValue("@p1", txtAd.Text);
            komut.Parameters.AddWithValue("@p2", txtSoyad.Text);
            komut.Parameters.AddWithValue("@p3", mskTC.Text);
            komut.Parameters.AddWithValue("@p4", mskTelefon.Text);
            komut.Parameters.AddWithValue("@p5", mskHesapNo.Text);
            komut.Parameters.AddWithValue("@p6", txtSıfre.Text);
            komut.ExecuteNonQuery();
            bgl.Close();
            MessageBox.Show("Müşteri Bilgileri Sisteme Ksydedildi!");
            Temizle();
        }

        private void btnHesapNo_Click(object sender, EventArgs e)
        {
            Random R = new Random();
            int sayı =R.Next(100000,1000000);
            mskHesapNo.Text= sayı.ToString();
        }
    }
}
