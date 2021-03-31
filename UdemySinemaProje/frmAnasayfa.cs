using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Windows.Forms;
using UdemySinemaProje.Classlar;

namespace UdemySinemaProje
{
    public partial class frmAnasayfa : DevExpress.XtraBars.Ribbon.RibbonForm
    {
        Olaylar olaylar = new Olaylar();
        public static int FilmId = -1; 
        public frmAnasayfa()
        {
            InitializeComponent();
        }

        private void barButtonItem2_ItemClick(object sender, DevExpress.XtraBars.ItemClickEventArgs e)
        {
            olaylar.FilmIslemleriGoster();
        }

        private void barButtonItem3_ItemClick(object sender, DevExpress.XtraBars.ItemClickEventArgs e)
        {
            olaylar.FilmListesiGoster();
        }

        private void barButtonItem1_ItemClick(object sender, DevExpress.XtraBars.ItemClickEventArgs e)
        {

        }

        private void barButtonItem4_ItemClick(object sender, DevExpress.XtraBars.ItemClickEventArgs e)
        {
            olaylar.KasaFormuGoster();
        }

        private void barButtonItem5_ItemClick(object sender, DevExpress.XtraBars.ItemClickEventArgs e)
        {
            olaylar.KasaListesiGoster();
        }

        private void barButtonItem6_ItemClick(object sender, DevExpress.XtraBars.ItemClickEventArgs e)
        {
            
        }

        private void barButtonItem9_ItemClick(object sender, DevExpress.XtraBars.ItemClickEventArgs e)
        {
            olaylar.MusteriIslemleriGoster();
        }

        private void barButtonItem10_ItemClick(object sender, DevExpress.XtraBars.ItemClickEventArgs e)
        {
            olaylar.MusteriListesiGoster();

            //Musteri Listesindeki Musteri Ad bolumu kontrol edilecek
        }

        private void barButtonItem11_ItemClick(object sender, DevExpress.XtraBars.ItemClickEventArgs e)
        {
            olaylar.GCIslemleriGoster();
        }

        private void frmAnasayfa_Load(object sender, EventArgs e)
        {

        }
    }
}
