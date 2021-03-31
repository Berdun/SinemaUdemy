namespace UdemySinemaProje.Pages.Musteri
{
    partial class frmMusteriListesi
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
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(frmMusteriListesi));
            this.panelControl1 = new DevExpress.XtraEditors.PanelControl();
            this.btnArama = new DevExpress.XtraEditors.SimpleButton();
            this.btnTemizle = new DevExpress.XtraEditors.SimpleButton();
            this.cbEmail = new System.Windows.Forms.CheckBox();
            this.cbSms = new System.Windows.Forms.CheckBox();
            this.txtEmail = new DevExpress.XtraEditors.TextEdit();
            this.txtTelefon = new DevExpress.XtraEditors.TextEdit();
            this.labelControl4 = new DevExpress.XtraEditors.LabelControl();
            this.txtMusteriAd = new DevExpress.XtraEditors.TextEdit();
            this.labelControl3 = new DevExpress.XtraEditors.LabelControl();
            this.txtMusteriKodu = new DevExpress.XtraEditors.TextEdit();
            this.labelControl2 = new DevExpress.XtraEditors.LabelControl();
            this.labelControl1 = new DevExpress.XtraEditors.LabelControl();
            this.Liste = new DevExpress.XtraGrid.GridControl();
            this.gridView1 = new DevExpress.XtraGrid.Views.Grid.GridView();
            this.Id = new DevExpress.XtraGrid.Columns.GridColumn();
            this.MusteriKodu = new DevExpress.XtraGrid.Columns.GridColumn();
            this.MusteriAdi = new DevExpress.XtraGrid.Columns.GridColumn();
            this.MusteriTelefon = new DevExpress.XtraGrid.Columns.GridColumn();
            this.MusteriEmail = new DevExpress.XtraGrid.Columns.GridColumn();
            ((System.ComponentModel.ISupportInitialize)(this.panelControl1)).BeginInit();
            this.panelControl1.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.txtEmail.Properties)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.txtTelefon.Properties)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.txtMusteriAd.Properties)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.txtMusteriKodu.Properties)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.Liste)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.gridView1)).BeginInit();
            this.SuspendLayout();
            // 
            // panelControl1
            // 
            this.panelControl1.Controls.Add(this.btnArama);
            this.panelControl1.Controls.Add(this.btnTemizle);
            this.panelControl1.Controls.Add(this.cbEmail);
            this.panelControl1.Controls.Add(this.cbSms);
            this.panelControl1.Controls.Add(this.txtEmail);
            this.panelControl1.Controls.Add(this.txtTelefon);
            this.panelControl1.Controls.Add(this.labelControl4);
            this.panelControl1.Controls.Add(this.txtMusteriAd);
            this.panelControl1.Controls.Add(this.labelControl3);
            this.panelControl1.Controls.Add(this.txtMusteriKodu);
            this.panelControl1.Controls.Add(this.labelControl2);
            this.panelControl1.Controls.Add(this.labelControl1);
            this.panelControl1.Dock = System.Windows.Forms.DockStyle.Top;
            this.panelControl1.Location = new System.Drawing.Point(0, 0);
            this.panelControl1.Name = "panelControl1";
            this.panelControl1.Size = new System.Drawing.Size(926, 54);
            this.panelControl1.TabIndex = 0;
            // 
            // btnArama
            // 
            this.btnArama.Image = ((System.Drawing.Image)(resources.GetObject("btnArama.Image")));
            this.btnArama.Location = new System.Drawing.Point(719, 22);
            this.btnArama.Name = "btnArama";
            this.btnArama.Size = new System.Drawing.Size(97, 23);
            this.btnArama.TabIndex = 18;
            this.btnArama.Text = "Arama";
            this.btnArama.Click += new System.EventHandler(this.btnArama_Click);
            // 
            // btnTemizle
            // 
            this.btnTemizle.Image = ((System.Drawing.Image)(resources.GetObject("btnTemizle.Image")));
            this.btnTemizle.Location = new System.Drawing.Point(822, 22);
            this.btnTemizle.Name = "btnTemizle";
            this.btnTemizle.Size = new System.Drawing.Size(97, 23);
            this.btnTemizle.TabIndex = 19;
            this.btnTemizle.Text = "Temizle";
            this.btnTemizle.Click += new System.EventHandler(this.btnTemizle_Click);
            // 
            // cbEmail
            // 
            this.cbEmail.AutoSize = true;
            this.cbEmail.Location = new System.Drawing.Point(634, 28);
            this.cbEmail.Name = "cbEmail";
            this.cbEmail.Size = new System.Drawing.Size(79, 17);
            this.cbEmail.TabIndex = 2;
            this.cbEmail.Text = "Email Kabul";
            this.cbEmail.UseVisualStyleBackColor = true;
            // 
            // cbSms
            // 
            this.cbSms.AutoSize = true;
            this.cbSms.Location = new System.Drawing.Point(520, 28);
            this.cbSms.Name = "cbSms";
            this.cbSms.Size = new System.Drawing.Size(75, 17);
            this.cbSms.TabIndex = 2;
            this.cbSms.Text = "SMS Kabul";
            this.cbSms.UseVisualStyleBackColor = true;
            // 
            // txtEmail
            // 
            this.txtEmail.Location = new System.Drawing.Point(392, 25);
            this.txtEmail.Name = "txtEmail";
            this.txtEmail.Size = new System.Drawing.Size(121, 20);
            this.txtEmail.TabIndex = 1;
            // 
            // txtTelefon
            // 
            this.txtTelefon.Location = new System.Drawing.Point(265, 25);
            this.txtTelefon.Name = "txtTelefon";
            this.txtTelefon.Size = new System.Drawing.Size(121, 20);
            this.txtTelefon.TabIndex = 1;
            // 
            // labelControl4
            // 
            this.labelControl4.Location = new System.Drawing.Point(392, 6);
            this.labelControl4.Name = "labelControl4";
            this.labelControl4.Size = new System.Drawing.Size(30, 13);
            this.labelControl4.TabIndex = 0;
            this.labelControl4.Text = "EMAIL";
            // 
            // txtMusteriAd
            // 
            this.txtMusteriAd.Location = new System.Drawing.Point(138, 25);
            this.txtMusteriAd.Name = "txtMusteriAd";
            this.txtMusteriAd.Size = new System.Drawing.Size(121, 20);
            this.txtMusteriAd.TabIndex = 1;
            // 
            // labelControl3
            // 
            this.labelControl3.Location = new System.Drawing.Point(265, 6);
            this.labelControl3.Name = "labelControl3";
            this.labelControl3.Size = new System.Drawing.Size(44, 13);
            this.labelControl3.TabIndex = 0;
            this.labelControl3.Text = "TELEFON";
            // 
            // txtMusteriKodu
            // 
            this.txtMusteriKodu.Location = new System.Drawing.Point(11, 25);
            this.txtMusteriKodu.Name = "txtMusteriKodu";
            this.txtMusteriKodu.Size = new System.Drawing.Size(121, 20);
            this.txtMusteriKodu.TabIndex = 1;
            // 
            // labelControl2
            // 
            this.labelControl2.Location = new System.Drawing.Point(138, 6);
            this.labelControl2.Name = "labelControl2";
            this.labelControl2.Size = new System.Drawing.Size(65, 13);
            this.labelControl2.TabIndex = 0;
            this.labelControl2.Text = "MUSTERI ADI";
            // 
            // labelControl1
            // 
            this.labelControl1.Location = new System.Drawing.Point(11, 6);
            this.labelControl1.Name = "labelControl1";
            this.labelControl1.Size = new System.Drawing.Size(75, 13);
            this.labelControl1.TabIndex = 0;
            this.labelControl1.Text = "MUSTERI KODU";
            // 
            // Liste
            // 
            this.Liste.Dock = System.Windows.Forms.DockStyle.Fill;
            this.Liste.Location = new System.Drawing.Point(0, 54);
            this.Liste.MainView = this.gridView1;
            this.Liste.Name = "Liste";
            this.Liste.Size = new System.Drawing.Size(926, 326);
            this.Liste.TabIndex = 1;
            this.Liste.ViewCollection.AddRange(new DevExpress.XtraGrid.Views.Base.BaseView[] {
            this.gridView1});
            // 
            // gridView1
            // 
            this.gridView1.Columns.AddRange(new DevExpress.XtraGrid.Columns.GridColumn[] {
            this.Id,
            this.MusteriKodu,
            this.MusteriAdi,
            this.MusteriTelefon,
            this.MusteriEmail});
            this.gridView1.GridControl = this.Liste;
            this.gridView1.Name = "gridView1";
            this.gridView1.OptionsView.ShowGroupPanel = false;
            // 
            // Id
            // 
            this.Id.Caption = "Id";
            this.Id.FieldName = "Id";
            this.Id.Name = "Id";
            this.Id.OptionsColumn.AllowEdit = false;
            this.Id.OptionsColumn.ReadOnly = true;
            // 
            // MusteriKodu
            // 
            this.MusteriKodu.Caption = "MusteriKodu";
            this.MusteriKodu.FieldName = "MusteriKodu";
            this.MusteriKodu.Name = "MusteriKodu";
            this.MusteriKodu.OptionsColumn.AllowEdit = false;
            this.MusteriKodu.OptionsColumn.ReadOnly = true;
            this.MusteriKodu.Visible = true;
            this.MusteriKodu.VisibleIndex = 0;
            // 
            // MusteriAdi
            // 
            this.MusteriAdi.Caption = "Musteri Adi";
            this.MusteriAdi.FieldName = "MusteriAdi";
            this.MusteriAdi.Name = "MusteriAdi";
            this.MusteriAdi.OptionsColumn.AllowEdit = false;
            this.MusteriAdi.OptionsColumn.ReadOnly = true;
            this.MusteriAdi.Visible = true;
            this.MusteriAdi.VisibleIndex = 1;
            // 
            // MusteriTelefon
            // 
            this.MusteriTelefon.Caption = "MusteriTelefon";
            this.MusteriTelefon.FieldName = "MusteriTelefon";
            this.MusteriTelefon.Name = "MusteriTelefon";
            this.MusteriTelefon.OptionsColumn.AllowEdit = false;
            this.MusteriTelefon.OptionsColumn.ReadOnly = true;
            this.MusteriTelefon.Visible = true;
            this.MusteriTelefon.VisibleIndex = 2;
            // 
            // MusteriEmail
            // 
            this.MusteriEmail.Caption = "MusteriEmail";
            this.MusteriEmail.FieldName = "MusteriEmail";
            this.MusteriEmail.Name = "MusteriEmail";
            this.MusteriEmail.OptionsColumn.AllowEdit = false;
            this.MusteriEmail.OptionsColumn.ReadOnly = true;
            this.MusteriEmail.Visible = true;
            this.MusteriEmail.VisibleIndex = 3;
            // 
            // frmMusteriListesi
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(926, 380);
            this.Controls.Add(this.Liste);
            this.Controls.Add(this.panelControl1);
            this.Name = "frmMusteriListesi";
            this.Text = "Musteri Listesi";
            ((System.ComponentModel.ISupportInitialize)(this.panelControl1)).EndInit();
            this.panelControl1.ResumeLayout(false);
            this.panelControl1.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.txtEmail.Properties)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.txtTelefon.Properties)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.txtMusteriAd.Properties)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.txtMusteriKodu.Properties)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.Liste)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.gridView1)).EndInit();
            this.ResumeLayout(false);

        }

        #endregion

        private DevExpress.XtraEditors.PanelControl panelControl1;
        private System.Windows.Forms.CheckBox cbEmail;
        private System.Windows.Forms.CheckBox cbSms;
        private DevExpress.XtraEditors.TextEdit txtEmail;
        private DevExpress.XtraEditors.TextEdit txtTelefon;
        private DevExpress.XtraEditors.LabelControl labelControl4;
        private DevExpress.XtraEditors.TextEdit txtMusteriAd;
        private DevExpress.XtraEditors.LabelControl labelControl3;
        private DevExpress.XtraEditors.TextEdit txtMusteriKodu;
        private DevExpress.XtraEditors.LabelControl labelControl2;
        private DevExpress.XtraEditors.LabelControl labelControl1;
        private DevExpress.XtraGrid.GridControl Liste;
        private DevExpress.XtraGrid.Views.Grid.GridView gridView1;
        private DevExpress.XtraGrid.Columns.GridColumn Id;
        private DevExpress.XtraGrid.Columns.GridColumn MusteriKodu;
        private DevExpress.XtraGrid.Columns.GridColumn MusteriAdi;
        private DevExpress.XtraGrid.Columns.GridColumn MusteriTelefon;
        private DevExpress.XtraGrid.Columns.GridColumn MusteriEmail;
        private DevExpress.XtraEditors.SimpleButton btnArama;
        private DevExpress.XtraEditors.SimpleButton btnTemizle;
    }
}