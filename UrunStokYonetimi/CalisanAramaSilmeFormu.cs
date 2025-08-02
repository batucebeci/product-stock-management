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
    public partial class CalisanAramaSilmeFormu : Form
    {
        public CalisanAramaSilmeFormu()
        {
            InitializeComponent();
        }
        
        private void CalisanAramaSilmeFormu_Load(object sender, EventArgs e)
        {

        }

        DataTable dt;
        SqlConnection con = new SqlConnection("Data Source=.; Initial Catalog=urunStok; Integrated Security=True");
        // veritabanına kaydedilen bilgilerin silinmesi ve aranmasını saglıyoruz.

        private void CalisanAraButton_Click(object sender, EventArgs e)
        {
            con.Open();
            SqlDataAdapter da = new SqlDataAdapter("select * from Calısan where tc like  '" + calisanTcAramaTextBox.Text + "%'", con);
            dt = new DataTable();
            da.Fill(dt);
            calisanlarDataGridView.DataSource = dt;
            con.Close();
    }

        private void CalisanSilButton_Click(object sender, EventArgs e)
        {
            con.Open();
            int rowindex = calisanlarDataGridView.CurrentCell.RowIndex;            
            SqlCommand sql = new SqlCommand("delete from Calısan where tc = '" + calisanlarDataGridView.Rows[rowindex].Cells[0].Value.ToString() + "'", con);
            sql.ExecuteReader();
            con.Close();
            calisanAraButton.PerformClick();
        }
    }
}
