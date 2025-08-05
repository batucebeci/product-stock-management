using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace UrunStokYonetimi
{
    public partial class GirisSecimFormu : Form
    {
        public GirisSecimFormu()
        {
            InitializeComponent();
        }
        //yönetici ve calisan girişi için 2 farklı form olusturuyoruz.

        private void YoneticiGirisButton_Click(object sender, EventArgs e)
        {
            // Yonetici giris ekranini acar.
            YoneticiGirisFormu frm = new YoneticiGirisFormu();
            frm.Show();
            this.Hide();
        }

        private void CalisanGirisButton_Click(object sender, EventArgs e)
        {
            // Calisan giris ekranini acar.
            CalisanGirisFormu frm = new CalisanGirisFormu();
            frm.Show();
            this.Hide();
        }
    }
}
