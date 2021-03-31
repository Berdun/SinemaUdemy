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
    public partial class frmKasaFormu : DevExpress.XtraEditors.XtraForm
    {
        SinemaDBDataContext _db = new SinemaDBDataContext();
        public frmKasaFormu()
        {
            InitializeComponent();
        }

        private void btnKaydet_Click(object sender, EventArgs e)
        {
            Kaydet();
            Temizle();
        }

        private void Kaydet()
        {
            TblKasa kasa = new TblKasa();

            kasa.Aciklama = txtAciklamasi.Text;
            kasa.KasaAd = txtKasaAdi.Text;
            kasa.KasaKodu = txtKasaKodu.Text;

            _db.TblKasas.InsertOnSubmit(kasa);
            _db.SubmitChanges();

            MessageBox.Show("Kayit Islemi Basariyla Gerceklesti.");
        }

        private void Temizle()
        {
            txtAciklamasi.Text = "";
            txtKasaAdi.Text = "";
            txtKasaKodu.Text = "";
        }
    }
}