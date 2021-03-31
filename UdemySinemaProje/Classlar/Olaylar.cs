using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using UdemySinemaProje.Pages.Film;
using UdemySinemaProje.Pages.Kasa;
using UdemySinemaProje.Pages.Musteri;

namespace UdemySinemaProje.Classlar
{
    public class Olaylar
    {
        public void FilmIslemleriGoster()
        {
                frmFilmIslemleri frm = new frmFilmIslemleri();
                frm.MdiParent = frmAnasayfa.ActiveForm;
                frm.Show();
        }

        public void FilmListesiGoster()
        {
            frmFilmListesi frm = new frmFilmListesi();
            frm.ShowDialog();
        }

        public void KasaFormuGoster()
        {
            frmKasaFormu frm = new frmKasaFormu();
            frm.MdiParent = frmAnasayfa.ActiveForm;
            frm.Show();
        }

        public void KasaListesiGoster()
        {
            frmKasaListesi frm = new frmKasaListesi();
            frm.ShowDialog();
        }

        public void GCIslemleriGoster()
        {
            frmGCIslemleri frm = new frmGCIslemleri();
            frm.MdiParent = frmAnasayfa.ActiveForm;
            frm.Show();
        }

        public void MusteriIslemleriGoster()
        {
            frmMusteriIslemleri frm = new frmMusteriIslemleri();
            frm.MdiParent = frmAnasayfa.ActiveForm;
            frm.Show();
        }
        
        public void MusteriListesiGoster()
        {
            frmMusteriListesi frm = new frmMusteriListesi();
            frm.ShowDialog();
        }
        
    }
}
