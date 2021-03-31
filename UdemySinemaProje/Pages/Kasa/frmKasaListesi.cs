using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Text;
using System.Linq;
using System.Threading.Tasks;
using System.Windows.Forms;
using DevExpress.XtraEditors;

namespace UdemySinemaProje.Pages.Kasa
{
    public partial class frmKasaListesi : DevExpress.XtraEditors.XtraForm
    {
        SinemaDBDataContext _db = new SinemaDBDataContext();
        public frmKasaListesi()
        {
            InitializeComponent();
        }

        private void btnArama_Click(object sender, EventArgs e)
        {
            Ara();            
        }

        private void Ara()
        {
            var kasa = _db.TblKasas.Where(x=>x.KasaKodu.Contains(txtKasaKodu.Text) && x.KasaAd.Contains(txtKasaAdi.Text) && x.Aciklama.Contains(txtAciklama.Text));
            Liste.DataSource = kasa;
        }

        private void Temizle()
        {
            txtAciklama.Text = "";
            txtKasaAdi.Text = "";
            txtKasaKodu.Text = "";
        }

        private void btnTemizle_Click(object sender, EventArgs e)
        {
            Temizle();
        }

        private void btnArama_Click_1(object sender, EventArgs e)
        {
            Ara(); 
        }

        private void btnTemizle_Click_1(object sender, EventArgs e)
        {
            Temizle();
        }

    }
}