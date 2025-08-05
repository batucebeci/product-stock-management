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
    public partial class CalisanEkleFormu : Form
    {
        public CalisanEkleFormu()
        {
            InitializeComponent();
        }

        SqlConnection con = new SqlConnection();


        private void CalisanEkleFormu_Load(object sender, EventArgs e)
        {
            con = new SqlConnection("Data Source=.; Initial Catalog=urunStok; Integrated Security=True");

        }

        private void CalisanEkleButton_Click(object sender, EventArgs e)
        {
            //butona tıklandıgında textBoxlara girilen verinin veri tabanına kaydedilmesi saglanıyor.Ayrıca çalısanların girilenn bilgilerini ve aynı calısanın girilip girilmedigini kontrol ediyoruz.
            con.Open();
            string tc, pass, name, surname, gender;
            tc = calisanTcTextBox.Text;
            pass = sicilNoTextBox.Text;
            name = adTextBox.Text;
            surname = soyadTextBox.Text;
            if (tc == "" || pass == "")
            {
                MessageBox.Show("Bos alanlari doldurunuz.","!");
            }
            else
            {
                SqlCommand command = new SqlCommand("select * from Calısan where tc='" + tc + "'", con);
                SqlDataReader reader = command.ExecuteReader();

                if (reader.Read())
                {
                    MessageBox.Show("Bu tcye sahip calisan var.","!");
                }
                else
                {
                    reader.Close();

                    if (erkekRadioButton.Checked)
                    {
                        gender = erkekRadioButton.Text;
                        SqlCommand ekle = new SqlCommand("insert into Calısan(tc,sicil_No,ad,soyad,cinsiyet) values('" + tc + "','" + pass + "','" + name + "','" + surname + "','" + gender + "')", con);
                        ekle.ExecuteNonQuery();
                    }
                    else if (kadinRadioButton.Checked)
                    {
                        gender = kadinRadioButton.Text;
                        SqlCommand ekle = new SqlCommand("insert into Calısan(tc,sicil_No,ad,soyad,cinsiyet) values('" + tc + "','" + pass + "','" + name + "','" + surname + "','" + gender + "')", con);
                        ekle.ExecuteNonQuery();
                    }                 
                }
            }
            con.Close();
        }
    }
}
