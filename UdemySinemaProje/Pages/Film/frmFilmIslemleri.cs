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
using UdemySinemaProje.Classlar;

namespace UdemySinemaProje.Pages.Film
{
    public partial class frmFilmIslemleri : DevExpress.XtraEditors.XtraForm
    {
        SinemaDBDataContext _db = new SinemaDBDataContext();
        Olaylar olaylar = new Olaylar();
        int filmId = -1;
        bool duzenle = false;

        public frmFilmIslemleri()
        {
            InitializeComponent();
        }

        private void Kaydet()
        {
            TblFilm film = new TblFilm();
            film.Aktif = txtAktif.Checked;
            film.FilmAd = txtFilmAdi.Text;
            film.FilmMensei = txtMensei.Text;
            film.FilmKodu = txtFilmKodu.Text;
            film.FilmTuru = txtTuru.Text;
            film.Konu = txtKonu.Text;
            film.Oyuncu = txtOyuncu.Text;
            film.SalonAd = txtSalon.Text;
            film.SalonKod = txtSalon.Text;
            film.Yonetmen = txtYonetmen.Text;
            film.FilmAfisi = txtResim.Text;

            _db.TblFilms.InsertOnSubmit(film);
            _db.SubmitChanges();

            MessageBox.Show("Kayit islemi basariyla tamamlanmistir");


        }

        private void simpleButton1_Click(object sender, EventArgs e)
        {
            if (duzenle)
            {
                Duzenle();
            }
            else
            {
                Kaydet();
            }           

            Temizle();
        }

        private void Temizle()
        {
            filmId = -1;
            txtAktif.Checked = true;
            txtFilmAdi.Text = "";
            txtFilmKodu.Text = "";
            txtKonu.Text = "";
            txtMensei.Text = "";
            txtOyuncu.Text = "";
            txtResim.Text = "";
            txtSalon.Text = "";
            txtTuru.Text = "";
            txtYonetmen.Text = "";
            imgAfis1.Image = Image.FromFile(@"D:\Users\BAHA\Documents\Visual Studio 2013\Projects\SinemaUygulamasi\resimler\4.jpg");
            imgAfis2.Image = Image.FromFile(@"D:\Users\BAHA\Documents\Visual Studio 2013\Projects\SinemaUygulamasi\resimler\4.jpg");

            duzenle = false;
           
        }

        private void txtResim_ButtonClick(object sender, DevExpress.XtraEditors.Controls.ButtonPressedEventArgs e)
        {
            ResimEkle();
        }

        private void ResimEkle()
        {
            try
            {
            OpenFileDialog Dosya = new OpenFileDialog();
            Dosya.ShowDialog();
            txtResim.Text = Dosya.FileName;
            imgAfis1.Image = Image.FromFile(txtResim.Text);
            imgAfis2.Image = Image.FromFile(txtResim.Text);
            }
            catch (Exception)
            {
                MessageBox.Show("Resim Secilemedi");
            }
        }

        private void txtFilmKodu_ButtonClick(object sender, DevExpress.XtraEditors.Controls.ButtonPressedEventArgs e)
        {
            olaylar.FilmListesiGoster();
            filmId = frmAnasayfa.FilmId;
            TblFilm film = _db.TblFilms.FirstOrDefault(x => x.Id == filmId);
            txtAktif.Checked = (film.Aktif == true) ? true : false;
            txtFilmAdi.Text = film.FilmAd;
            txtFilmKodu.Text = film.FilmKodu;
            txtKonu.Text = film.Konu;
            txtMensei.Text = film.FilmMensei;
            txtOyuncu.Text = film.Oyuncu;
            txtResim.Text = film.FilmAfisi;
            txtSalon.Text = film.SalonAd;
            txtTuru.Text = film.FilmTuru;
            txtYonetmen.Text = film.Yonetmen;
            imgAfis1.Image = Image.FromFile(film.FilmAfisi);
            imgAfis2.Image = Image.FromFile(film.FilmAfisi);
            duzenle = true;
        }

        private void Duzenle()
        {
            TblFilm film = _db.TblFilms.FirstOrDefault(x=>x.Id == filmId);

            film.Aktif = txtAktif.Checked;
            film.FilmAd = txtFilmAdi.Text;
            film.FilmKodu = txtFilmKodu.Text;
            film.FilmMensei = txtMensei.Text;
            film.FilmTuru = txtTuru.Text;
            film.Konu = txtKonu.Text;
            film.Oyuncu = txtOyuncu.Text;
            film.SalonAd = txtSalon.Text;
            film.SalonKod = txtSalon.Text;
            film.Yonetmen = txtYonetmen.Text;
            film.FilmAfisi = txtResim.Text;

            _db.SubmitChanges();
            MessageBox.Show("Duzenleme isleminiz basariyla gerceklesti");
            frmAnasayfa.FilmId = film.Id;
        }

    }
}