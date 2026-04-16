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
    public partial class Form2 : Form
    {
        public Form2()
        {
            InitializeComponent();
        }
        SqlConnection bgl = new SqlConnection(@"Data Source=.\SQLEXPRESS;Initial Catalog=DbBankamatık;Integrated Security=True;Encrypt=True;TrustServerCertificate=True");

        public string hesap;
        private void Form2_Load(object sender, EventArgs e)
        {
            bgl.Open();
            lblHesapNo.Text = hesap;
            SqlCommand con = new SqlCommand("SELECT*FROM TBLKISILER WHERE HESAPNO=@P1",bgl);
            con.Parameters.AddWithValue("@p1", hesap);
            SqlDataReader dr = con.ExecuteReader();
            while(dr.Read())
            {
                lblAdSoyad.Text = dr[1] + " " + dr[2];
                lblTC.Text = dr[3].ToString();
                lblTelefon.Text = dr[4].ToString();
                
            }
            bgl.Close();
        }

        private void btnGönder_Click(object sender, EventArgs e)
        {
            //gönderilen hesabın para artışı
            bgl.Open();
            SqlCommand komut = new SqlCommand("UPDATE TBLHESAP SET BAKIYE=BAKIYE+@P1 WHERE HESAPNO=@P2", bgl);
            komut.Parameters.AddWithValue("@p1",decimal.Parse(txtTutar.Text));
            komut.Parameters.AddWithValue("@p2", mskHesapNo.Text);
            komut.ExecuteNonQuery();
            bgl.Close();
           

            //azalış
            bgl.Open();
            SqlCommand komut2 = new SqlCommand("UPDATE TBLHESAP SET BAKIYE=BAKIYE-@k1 WHERE HESAPNO=@k2", bgl);
            komut2.Parameters.AddWithValue("@k1", decimal.Parse(txtTutar.Text));
            komut2.Parameters.AddWithValue("@k2", hesap);
            komut2.ExecuteNonQuery();
            bgl.Close();
            MessageBox.Show("İşlem Gerçekleşti");



        }
    }
}
