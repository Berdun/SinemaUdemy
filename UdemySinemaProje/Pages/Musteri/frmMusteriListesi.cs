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

namespace UdemySinemaProje.Pages.Musteri
{
    public partial class frmMusteriListesi : DevExpress.XtraEditors.XtraForm
    {
        SinemaDBDataContext _db = new SinemaDBDataContext();
        public frmMusteriListesi()
        {
            InitializeComponent();
        }

        private void btnArama_Click(object sender, EventArgs e)
        {
            Ara();
        }

        private void Ara()
        {
            var musteriler = _db.TblMusteris.Where(x=>x.MusteriKodu.Contains(txtMusteriKodu.Text) && x.MusteriAdi.Contains(txtMusteriAd.Text) && x.MusteriEmail.Contains(txtEmail.Text) && x.MusteriTelefon.Contains(txtTelefon.Text));
            Liste.DataSource = musteriler;
        }

        private void btnTemizle_Click(object sender, EventArgs e)
        {
            Temizle();
        }

        private void Temizle()
        {
            txtEmail.Text = "";
            txtMusteriAd.Text = "";
            txtMusteriKodu.Text = "";
            txtTelefon.Text = "";
        }

    }
}