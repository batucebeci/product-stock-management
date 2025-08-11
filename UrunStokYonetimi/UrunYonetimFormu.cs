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
    public partial class UrunYonetimFormu : Form
    {
        public UrunYonetimFormu()
        {
            InitializeComponent();
        }
        SqlConnection con = new SqlConnection("Data Source=.; Initial Catalog=urunStok; Integrated Security=True");


        private void UrunEkleButton_Click(object sender, EventArgs e)//ekleme
        {
            // textBoxlara girilen bilgileri veri tabanına ekliyoruz.
            con.Open();
            string model, renk, hacim, ener;
            model = modelNoTextBox.Text;
            renk = urunRengiTextBox.Text;
            hacim = hacimTextBox.Text;
            ener = enerjiSinifiTextBox.Text;

            SqlCommand command = new SqlCommand("select * from Urunler where modelNo = '" + model + "'", con);
            SqlDataReader reader = command.ExecuteReader();

            if (reader.Read())
            {
                MessageBox.Show("Bu model numarasina sahip urun var.","!");
            }
            else
            {
                reader.Close();
                SqlCommand ekle = new SqlCommand("insert into Urunler(modelNo,urunRengi,hacim,enerjiSinifi) values('" + model + "','" + renk + "','" + hacim + "','" + ener + "')", con);
                ekle.ExecuteNonQuery();
            }
            con.Close();
        }

        DataTable dt;
        private void UrunAraButton_Click(object sender, EventArgs e)//arama
        {
            //veri tabanındaki ürünleri arıyoruz.
            con.Open();
            SqlDataAdapter da = new SqlDataAdapter("select * from Urunler where modelNo like  '" + modelNoAramaTextBox.Text + "%'", con);
            dt = new DataTable();
            da.Fill(dt);
            urunlerDataGridView.DataSource = dt;
            con.Close();
      
        }

        private void UrunGuncelleButton_Click(object sender, EventArgs e)//güncelleme
        {
            //textBoxlarıa girilen bilgileri güncelliyor
            con.Open();
            int rowindex = urunlerDataGridView.CurrentCell.RowIndex;
            SqlCommand sql = new SqlCommand("update Urunler set urunrengi='" + urunRengiTextBox.Text + "',hacim='" + hacimTextBox.Text + "',enerjiSinifi='" + enerjiSinifiTextBox.Text + "' where modelNo='" + modelNoTextBox.Text + "'", con);
            sql.ExecuteReader();
            con.Close();
            urunAraButton.PerformClick();
        }

        private void UrunSilButton_Click(object sender, EventArgs e)//silme
        {
            //veri tabanındaki ürünleri siliyoruz.
            con.Open();
            int rowindex = urunlerDataGridView.CurrentCell.RowIndex;
            SqlCommand sql = new SqlCommand("delete from Urunler where modelNo = '" + urunlerDataGridView.Rows[rowindex].Cells[0].Value.ToString() + "'", con);
            sql.ExecuteReader();
            con.Close();
            urunAraButton.PerformClick();
        }

        private void TumUrunleriGetirButton_Click(object sender, EventArgs e)//hepsini getir
        {
            //veri tabanındaki tüm ürünleri getiriyor.
            con.Open();
            SqlDataAdapter da = new SqlDataAdapter("select * from Urunler", con);
            dt = new DataTable();
            da.Fill(dt);
            urunlerDataGridView.DataSource = dt;
            con.Close();
        }


        private void UrunlerDataGridView_SelectionChanged(object sender, EventArgs e)
        {
            //sectigimiz degerleri textBoxa atıyor.
            int rowindex = urunlerDataGridView.CurrentCell.RowIndex;
            modelNoTextBox.Text = urunlerDataGridView.Rows[rowindex].Cells[0].Value.ToString();
            urunRengiTextBox.Text = urunlerDataGridView.Rows[rowindex].Cells[1].Value.ToString();
            hacimTextBox.Text = urunlerDataGridView.Rows[rowindex].Cells[2].Value.ToString();
            enerjiSinifiTextBox.Text = urunlerDataGridView.Rows[rowindex].Cells[3].Value.ToString();

        }

       
    }
}
