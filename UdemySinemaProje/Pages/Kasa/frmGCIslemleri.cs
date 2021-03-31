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
    public partial class frmGCIslemleri : DevExpress.XtraEditors.XtraForm
    {
        SinemaDBDataContext _db = new SinemaDBDataContext();
        public frmGCIslemleri()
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
            string GCKod = "G";
            TblKasaHar kasaHar = new TblKasaHar();
            kasaHar.Aciklama = txtAciklama.Text;
            kasaHar.KasaKoodu = txtKasaKodu.Text;
            kasaHar.Tutar = Convert.ToDecimal(txtTutar.Text);
            kasaHar.Tarih = txtTarih.DateTime;
            GCKod = rdGiris.Checked  ? "G" : "C";
            kasaHar.GCKodu = GCKod;

            _db.TblKasaHars.InsertOnSubmit(kasaHar);
            _db.SubmitChanges();
            MessageBox.Show("Kayit Islemi basariyla gerceklesti");
            
        }

        private void Temizle()
        {
            txtAciklama.Text = "";
            txtKasaAdi.Text = "";
            txtKasaKodu.Text = "";
            txtTarih.DateTime = DateTime.Now;
            txtTutar.Text = "0,00";
            rdGiris.Checked = true;
        }

    }
}