namespace UdemySinemaProje.Pages.Film
{
    partial class frmFilmListesi
    {
        /// <summary>
        /// Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        /// Clean up any resources being used.
        /// </summary>
        /// <param name="disposing">true if managed resources should be disposed; otherwise, false.</param>
        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Windows Form Designer generated code

        /// <summary>
        /// Required method for Designer support - do not modify
        /// the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(frmFilmListesi));
            this.groupControl1 = new DevExpress.XtraEditors.GroupControl();
            this.btnTemizle = new DevExpress.XtraEditors.SimpleButton();
            this.btnAra = new DevExpress.XtraEditors.SimpleButton();
            this.txtAktif = new DevExpress.XtraEditors.CheckEdit();
            this.txtFilmTuru = new DevExpress.XtraEditors.TextEdit();
            this.txtFilmAdi = new DevExpress.XtraEditors.TextEdit();
            this.txtFilmKodu = new DevExpress.XtraEditors.TextEdit();
            this.labelControl3 = new DevExpress.XtraEditors.LabelControl();
            this.labelControl2 = new DevExpress.XtraEditors.LabelControl();
            this.labelControl1 = new DevExpress.XtraEditors.LabelControl();
            this.Liste = new DevExpress.XtraGrid.GridControl();
            this.gridView1 = new DevExpress.XtraGrid.Views.Grid.GridView();
            this.panelControl1 = new DevExpress.XtraEditors.PanelControl();
            this.bbtnCikis = new DevExpress.XtraEditors.SimpleButton();
            this.btnSeansDuzenle = new DevExpress.XtraEditors.SimpleButton();
            ((System.ComponentModel.ISupportInitialize)(this.groupControl1)).BeginInit();
            this.groupControl1.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.txtAktif.Properties)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.txtFilmTuru.Properties)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.txtFilmAdi.Properties)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.txtFilmKodu.Properties)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.Liste)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.gridView1)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.panelControl1)).BeginInit();
            this.panelControl1.SuspendLayout();
            this.SuspendLayout();
            // 
            // groupControl1
            // 
            this.groupControl1.Controls.Add(this.btnTemizle);
            this.groupControl1.Controls.Add(this.btnAra);
            this.groupControl1.Controls.Add(this.txtAktif);
            this.groupControl1.Controls.Add(this.txtFilmTuru);
            this.groupControl1.Controls.Add(this.txtFilmAdi);
            this.groupControl1.Controls.Add(this.txtFilmKodu);
            this.groupControl1.Controls.Add(this.labelControl3);
            this.groupControl1.Controls.Add(this.labelControl2);
            this.groupControl1.Controls.Add(this.labelControl1);
            this.groupControl1.Dock = System.Windows.Forms.DockStyle.Top;
            this.groupControl1.Location = new System.Drawing.Point(0, 0);
            this.groupControl1.Name = "groupControl1";
            this.groupControl1.Size = new System.Drawing.Size(807, 82);
            this.groupControl1.TabIndex = 0;
            this.groupControl1.Text = "Fil Bilgileri";
            // 
            // btnTemizle
            // 
            this.btnTemizle.Image = ((System.Drawing.Image)(resources.GetObject("btnTemizle.Image")));
            this.btnTemizle.Location = new System.Drawing.Point(612, 47);
            this.btnTemizle.Name = "btnTemizle";
            this.btnTemizle.Size = new System.Drawing.Size(113, 23);
            this.btnTemizle.TabIndex = 5;
            this.btnTemizle.Text = "Temizle";
            this.btnTemizle.Click += new System.EventHandler(this.btnTemizle_Click);
            // 
            // btnAra
            // 
            this.btnAra.Image = ((System.Drawing.Image)(resources.GetObject("btnAra.Image")));
            this.btnAra.Location = new System.Drawing.Point(493, 47);
            this.btnAra.Name = "btnAra";
            this.btnAra.Size = new System.Drawing.Size(113, 23);
            this.btnAra.TabIndex = 4;
            this.btnAra.Text = "Ara";
            this.btnAra.Click += new System.EventHandler(this.btnAra_Click);
            // 
            // txtAktif
            // 
            this.txtAktif.Location = new System.Drawing.Point(423, 49);
            this.txtAktif.Name = "txtAktif";
            this.txtAktif.Properties.Caption = "Aktif";
            this.txtAktif.Size = new System.Drawing.Size(75, 19);
            this.txtAktif.TabIndex = 3;
            // 
            // txtFilmTuru
            // 
            this.txtFilmTuru.Location = new System.Drawing.Point(280, 49);
            this.txtFilmTuru.Name = "txtFilmTuru";
            this.txtFilmTuru.Size = new System.Drawing.Size(127, 20);
            this.txtFilmTuru.TabIndex = 2;
            // 
            // txtFilmAdi
            // 
            this.txtFilmAdi.Location = new System.Drawing.Point(146, 49);
            this.txtFilmAdi.Name = "txtFilmAdi";
            this.txtFilmAdi.Size = new System.Drawing.Size(127, 20);
            this.txtFilmAdi.TabIndex = 1;
            // 
            // txtFilmKodu
            // 
            this.txtFilmKodu.Location = new System.Drawing.Point(13, 49);
            this.txtFilmKodu.Name = "txtFilmKodu";
            this.txtFilmKodu.Size = new System.Drawing.Size(127, 20);
            this.txtFilmKodu.TabIndex = 0;
            // 
            // labelControl3
            // 
            this.labelControl3.Location = new System.Drawing.Point(280, 29);
            this.labelControl3.Name = "labelControl3";
            this.labelControl3.Size = new System.Drawing.Size(43, 13);
            this.labelControl3.TabIndex = 0;
            this.labelControl3.Text = "Film Turu";
            // 
            // labelControl2
            // 
            this.labelControl2.Location = new System.Drawing.Point(146, 29);
            this.labelControl2.Name = "labelControl2";
            this.labelControl2.Size = new System.Drawing.Size(36, 13);
            this.labelControl2.TabIndex = 0;
            this.labelControl2.Text = "Film Adi";
            // 
            // labelControl1
            // 
            this.labelControl1.Location = new System.Drawing.Point(13, 29);
            this.labelControl1.Name = "labelControl1";
            this.labelControl1.Size = new System.Drawing.Size(45, 13);
            this.labelControl1.TabIndex = 0;
            this.labelControl1.Text = "Film Kodu";
            // 
            // Liste
            // 
            this.Liste.Dock = System.Windows.Forms.DockStyle.Fill;
            this.Liste.Location = new System.Drawing.Point(0, 82);
            this.Liste.MainView = this.gridView1;
            this.Liste.Name = "Liste";
            this.Liste.Size = new System.Drawing.Size(807, 326);
            this.Liste.TabIndex = 0;
            this.Liste.ViewCollection.AddRange(new DevExpress.XtraGrid.Views.Base.BaseView[] {
            this.gridView1});
            // 
            // gridView1
            // 
            this.gridView1.GridControl = this.Liste;
            this.gridView1.Name = "gridView1";
            this.gridView1.OptionsBehavior.Editable = false;
            this.gridView1.OptionsView.ShowGroupPanel = false;
            this.gridView1.DoubleClick += new System.EventHandler(this.gridView1_DoubleClick);
            // 
            // panelControl1
            // 
            this.panelControl1.Controls.Add(this.bbtnCikis);
            this.panelControl1.Controls.Add(this.btnSeansDuzenle);
            this.panelControl1.Dock = System.Windows.Forms.DockStyle.Bottom;
            this.panelControl1.Location = new System.Drawing.Point(0, 408);
            this.panelControl1.Name = "panelControl1";
            this.panelControl1.Size = new System.Drawing.Size(807, 47);
            this.panelControl1.TabIndex = 2;
            // 
            // bbtnCikis
            // 
            this.bbtnCikis.Image = ((System.Drawing.Image)(resources.GetObject("bbtnCikis.Image")));
            this.bbtnCikis.Location = new System.Drawing.Point(682, 6);
            this.bbtnCikis.Name = "bbtnCikis";
            this.bbtnCikis.Size = new System.Drawing.Size(113, 35);
            this.bbtnCikis.TabIndex = 1;
            this.bbtnCikis.Text = "Çıkış";
            // 
            // btnSeansDuzenle
            // 
            this.btnSeansDuzenle.Image = ((System.Drawing.Image)(resources.GetObject("btnSeansDuzenle.Image")));
            this.btnSeansDuzenle.Location = new System.Drawing.Point(563, 6);
            this.btnSeansDuzenle.Name = "btnSeansDuzenle";
            this.btnSeansDuzenle.Size = new System.Drawing.Size(113, 35);
            this.btnSeansDuzenle.TabIndex = 0;
            this.btnSeansDuzenle.Text = "Seans Duzenle";
            // 
            // frmFilmListesi
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(807, 455);
            this.Controls.Add(this.Liste);
            this.Controls.Add(this.panelControl1);
            this.Controls.Add(this.groupControl1);
            this.Name = "frmFilmListesi";
            this.Text = "Film Listesi";
            this.Load += new System.EventHandler(this.frmFilmListesi_Load);
            ((System.ComponentModel.ISupportInitialize)(this.groupControl1)).EndInit();
            this.groupControl1.ResumeLayout(false);
            this.groupControl1.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.txtAktif.Properties)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.txtFilmTuru.Properties)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.txtFilmAdi.Properties)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.txtFilmKodu.Properties)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.Liste)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.gridView1)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.panelControl1)).EndInit();
            this.panelControl1.ResumeLayout(false);
            this.ResumeLayout(false);

        }

        #endregion

        private DevExpress.XtraEditors.GroupControl groupControl1;
        private DevExpress.XtraEditors.SimpleButton btnTemizle;
        private DevExpress.XtraEditors.SimpleButton btnAra;
        private DevExpress.XtraEditors.CheckEdit txtAktif;
        private DevExpress.XtraEditors.TextEdit txtFilmTuru;
        private DevExpress.XtraEditors.TextEdit txtFilmAdi;
        private DevExpress.XtraEditors.TextEdit txtFilmKodu;
        private DevExpress.XtraEditors.LabelControl labelControl3;
        private DevExpress.XtraEditors.LabelControl labelControl2;
        private DevExpress.XtraEditors.LabelControl labelControl1;
        private DevExpress.XtraGrid.GridControl Liste;
        private DevExpress.XtraGrid.Views.Grid.GridView gridView1;
        private DevExpress.XtraEditors.PanelControl panelControl1;
        private DevExpress.XtraEditors.SimpleButton bbtnCikis;
        private DevExpress.XtraEditors.SimpleButton btnSeansDuzenle;
    }
}