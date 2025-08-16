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
    public partial class YoneticiMenuFormu : Form
    {
        // calisan eklemek ve cıkarmak ıcın 2 farklı form olsuturuyoruz.
        public YoneticiMenuFormu()
        {
            InitializeComponent();
        }

        private void CalisanEkleButton_Click(object sender, EventArgs e)
        {
            // Calisan ekleme ekranini acar.
            CalisanEkleFormu frm = new CalisanEkleFormu();
            frm.Show();
            this.Hide();
        }

        private void CalisanCikarButton_Click(object sender, EventArgs e)
        {
            // Calisan arama ve silme ekranini acar.
            CalisanAramaSilmeFormu frm = new CalisanAramaSilmeFormu();
            frm.Show();
            this.Hide();
        }
    }
}
