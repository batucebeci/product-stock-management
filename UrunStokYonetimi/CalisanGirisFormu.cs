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
    public partial class CalisanGirisFormu : Form
    {
        public CalisanGirisFormu()
        {
            InitializeComponent();
        }
        SqlConnection con = new SqlConnection();

        private void CalisanGirisFormu_Load(object sender, EventArgs e)
        {
            con = new SqlConnection("Data Source=.; Initial Catalog=urunStok; Integrated Security=True");

        }
        private void CalisanGirisButton_Click(object sender, EventArgs e)
        {
            // calisan bilgilerinin tc ve şifresininn dogrulugunu kontrol ediyor.
            // calisan bilgileri yanlissa ona göre mesaj veriyor Tc veya Sifre yanlis.
            con.Open();
            string user;
            string pass;

            user = calisanTcTextBox.Text;
            pass = calisanSifreTextBox.Text;
            if (user == "" || pass == "")
            {
                MessageBox.Show("Bos alanlari doldurunuz.","!");
            }
            else
            {
                SqlCommand command = new SqlCommand("select * from Calısan where tc='" + user + "' and sicil_No='" + pass + "'", con);
                SqlDataReader reader = command.ExecuteReader();

                if (reader.Read())
                {
                    UrunYonetimFormu frm = new UrunYonetimFormu();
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
