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

namespace UdemySinemaProje.Pages.Film
{
    public partial class frmFilmListesi : DevExpress.XtraEditors.XtraForm
    {
        SinemaDBDataContext _db = new SinemaDBDataContext();
        string SecilenId = "-1";

        public frmFilmListesi()
        {
            InitializeComponent();
        }

        private void frmFilmListesi_Load(object sender, EventArgs e)
        {
            VarsayilanListe();
        }

        private void VarsayilanListe()
        {
            var filmler = _db.TblFilms.Where(x => x.Aktif == true);
            Liste.DataSource = filmler;
        }

        private void btnAra_Click(object sender, EventArgs e)
        {
            Ara();
        }

        private void Ara()
        {
            Boolean Aktifmi = (txtAktif.Checked) ? true : false;

            var filmler = _db.TblFilms.Where(x=>x.FilmKodu.Contains(txtFilmKodu.Text) && x.FilmAd.Contains(txtFilmAdi.Text) && x.FilmTuru.Contains(txtFilmTuru.Text) && x.Aktif == Aktifmi);
            Liste.DataSource = filmler;
        }

        private void btnTemizle_Click(object sender, EventArgs e)
        {
            Temizle();
        }

        private void Temizle()
        {
            txtFilmAdi.Text = "";
            txtFilmKodu.Text = "";
            txtFilmTuru.Text = "";
            txtAktif.Checked = true;
            VarsayilanListe();
        }

      void Sec()
        {
            try
            {
                SecilenId = gridView1.GetRowCellValue(gridView1.FocusedRowHandle,"Id").ToString();
                frmAnasayfa.FilmId = Convert.ToInt32(SecilenId);
            }
            catch (Exception)
            {
               
            }
        }

      private void gridView1_DoubleClick(object sender, EventArgs e)
      {
          Sec();
          this.Close();
      }
    }
}