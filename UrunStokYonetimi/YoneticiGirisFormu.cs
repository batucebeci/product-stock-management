using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Data.SqlClient;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace UrunStokYonetimi
{
    public partial class YoneticiGirisFormu : Form
    {
        public YoneticiGirisFormu()
        {
            InitializeComponent();
        }
        // sql veritabını ile projeyi baglıyoruz ve veri cekiyoruz.
        SqlConnection con = new SqlConnection();
       

        private void YoneticiGirisFormu_Load(object sender, EventArgs e)
        {
            con = new SqlConnection("Data Source=.; Initial Catalog=urunStok; Integrated Security=True");
        }

        private void YoneticiGirisButton_Click(object sender, EventArgs e)
        {
            // veri tabanına girilen bilgilerle projdeki tc ve şifrenin dogru olup olmadıgını kontrol ediyoruz.
            con.Open();
            string user;
            string pass;

            user = yoneticiTcTextBox.Text;
            pass = yoneticiSifreTextBox.Text;
            if (user == "" || pass == "")
            {
                MessageBox.Show("Bos alanlari doldurunuz.","!");
            }
            else
            {
                SqlCommand command = new SqlCommand("select * from Yonetici where yonetici_tc='" + user + "' and sicil_numarasi='" + pass + "'", con);
                SqlDataReader reader = command.ExecuteReader();

                if (reader.Read())
                {
                    YoneticiMenuFormu frm = new YoneticiMenuFormu();
                    frm.Show();
                    this.Hide();
                }
                else
                {
                    MessageBox.Show("Tc veya Sifre yanlis.","!");
                }
            }
            con.Close();
        }

    }
}
