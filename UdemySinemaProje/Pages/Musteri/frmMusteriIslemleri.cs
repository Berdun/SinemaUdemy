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
    public partial class frmMusteriIslemleri : DevExpress.XtraEditors.XtraForm
    {
        SinemaDBDataContext _db = new SinemaDBDataContext();
        public frmMusteriIslemleri()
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
            TblMusteri musteri = new TblMusteri();
            musteri.MusteriAdi = txtMusteriAdi.Text;
            musteri.MusteriEmail = txtEmail.Text;
            musteri.MusteriKodu = txtMusteriKodu.Text;
            musteri.MusteriTelefon = txtTelefon.Text;

            _db.TblMusteris.InsertOnSubmit(musteri);
            _db.SubmitChanges();
            MessageBox.Show("Musteri Kayit Isleminiz Basariyla Gerceklesti");
        }

        private void Temizle()
        {
            txtEmail.Text = "";
            txtMusteriAdi.Text = "";
            txtMusteriKodu.Text = "";
            txtTelefon.Text = "";
            cbMail.Checked = false;
            cbMesaj.Checked = false;
        }


    }
}