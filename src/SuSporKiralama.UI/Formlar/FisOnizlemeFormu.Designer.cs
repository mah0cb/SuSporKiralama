namespace SuSporKiralama.UI.Formlar
{
    partial class FisOnizlemeFormu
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
            ribbonControl = new DevExpress.XtraBars.Ribbon.RibbonControl();
            btnYazdir = new DevExpress.XtraBars.BarButtonItem();
            btnPdfKaydet = new DevExpress.XtraBars.BarButtonItem();
            btnYakinlastir = new DevExpress.XtraBars.BarButtonItem();
            btnUzaklastir = new DevExpress.XtraBars.BarButtonItem();
            btnSayfaGenisligi = new DevExpress.XtraBars.BarButtonItem();
            btnTumSayfa = new DevExpress.XtraBars.BarButtonItem();
            btnKapat = new DevExpress.XtraBars.BarButtonItem();
            rpFis = new DevExpress.XtraBars.Ribbon.RibbonPage();
            rpgCikti = new DevExpress.XtraBars.Ribbon.RibbonPageGroup();
            rpgYakinlastirma = new DevExpress.XtraBars.Ribbon.RibbonPageGroup();
            rpgPencere = new DevExpress.XtraBars.Ribbon.RibbonPageGroup();
            documentViewer = new DevExpress.XtraPrinting.Preview.DocumentViewer();
            ((System.ComponentModel.ISupportInitialize)ribbonControl).BeginInit();
            SuspendLayout();
            //
            // ribbonControl
            //
            ribbonControl.ExpandCollapseItem.Id = 0;
            ribbonControl.Items.AddRange(new DevExpress.XtraBars.BarItem[] { ribbonControl.ExpandCollapseItem, btnYazdir, btnPdfKaydet, btnYakinlastir, btnUzaklastir, btnSayfaGenisligi, btnTumSayfa, btnKapat });
            ribbonControl.Location = new System.Drawing.Point(0, 0);
            ribbonControl.MaxItemId = 8;
            ribbonControl.Name = "ribbonControl";
            ribbonControl.Pages.AddRange(new DevExpress.XtraBars.Ribbon.RibbonPage[] { rpFis });
            ribbonControl.ShowApplicationButton = DevExpress.Utils.DefaultBoolean.False;
            ribbonControl.ShowToolbarCustomizeItem = false;
            ribbonControl.Size = new System.Drawing.Size(900, 158);
            ribbonControl.Toolbar.ShowCustomizeItem = false;
            ribbonControl.ToolbarLocation = DevExpress.XtraBars.Ribbon.RibbonQuickAccessToolbarLocation.Hidden;
            //
            // btnYazdir
            //
            btnYazdir.Caption = "Yazdır";
            btnYazdir.Id = 1;
            btnYazdir.Name = "btnYazdir";
            btnYazdir.RibbonStyle = DevExpress.XtraBars.Ribbon.RibbonItemStyles.Large;
            btnYazdir.ItemClick += btnYazdir_ItemClick;
            //
            // btnPdfKaydet
            //
            btnPdfKaydet.Caption = "PDF Kaydet";
            btnPdfKaydet.Id = 2;
            btnPdfKaydet.Name = "btnPdfKaydet";
            btnPdfKaydet.RibbonStyle = DevExpress.XtraBars.Ribbon.RibbonItemStyles.Large;
            btnPdfKaydet.ItemClick += btnPdfKaydet_ItemClick;
            //
            // btnYakinlastir
            //
            btnYakinlastir.Caption = "Yakınlaştır";
            btnYakinlastir.Id = 3;
            btnYakinlastir.Name = "btnYakinlastir";
            btnYakinlastir.RibbonStyle = DevExpress.XtraBars.Ribbon.RibbonItemStyles.Large;
            btnYakinlastir.ItemClick += btnYakinlastir_ItemClick;
            //
            // btnUzaklastir
            //
            btnUzaklastir.Caption = "Uzaklaştır";
            btnUzaklastir.Id = 4;
            btnUzaklastir.Name = "btnUzaklastir";
            btnUzaklastir.RibbonStyle = DevExpress.XtraBars.Ribbon.RibbonItemStyles.Large;
            btnUzaklastir.ItemClick += btnUzaklastir_ItemClick;
            //
            // btnSayfaGenisligi
            //
            btnSayfaGenisligi.Caption = "Sayfa Genişliği";
            btnSayfaGenisligi.Id = 5;
            btnSayfaGenisligi.Name = "btnSayfaGenisligi";
            btnSayfaGenisligi.RibbonStyle = DevExpress.XtraBars.Ribbon.RibbonItemStyles.Large;
            btnSayfaGenisligi.ItemClick += btnSayfaGenisligi_ItemClick;
            //
            // btnTumSayfa
            //
            btnTumSayfa.Caption = "Tüm Sayfa";
            btnTumSayfa.Id = 6;
            btnTumSayfa.Name = "btnTumSayfa";
            btnTumSayfa.RibbonStyle = DevExpress.XtraBars.Ribbon.RibbonItemStyles.Large;
            btnTumSayfa.ItemClick += btnTumSayfa_ItemClick;
            //
            // btnKapat
            //
            btnKapat.Caption = "Kapat";
            btnKapat.Id = 7;
            btnKapat.Name = "btnKapat";
            btnKapat.RibbonStyle = DevExpress.XtraBars.Ribbon.RibbonItemStyles.Large;
            btnKapat.ItemClick += btnKapat_ItemClick;
            //
            // rpFis
            //
            rpFis.Groups.AddRange(new DevExpress.XtraBars.Ribbon.RibbonPageGroup[] { rpgCikti, rpgYakinlastirma, rpgPencere });
            rpFis.Name = "rpFis";
            rpFis.Text = "Fiş";
            //
            // rpgCikti
            //
            rpgCikti.ItemLinks.Add(btnYazdir);
            rpgCikti.ItemLinks.Add(btnPdfKaydet);
            rpgCikti.Name = "rpgCikti";
            rpgCikti.Text = "Çıktı";
            //
            // rpgYakinlastirma
            //
            rpgYakinlastirma.ItemLinks.Add(btnYakinlastir);
            rpgYakinlastirma.ItemLinks.Add(btnUzaklastir);
            rpgYakinlastirma.ItemLinks.Add(btnSayfaGenisligi);
            rpgYakinlastirma.ItemLinks.Add(btnTumSayfa);
            rpgYakinlastirma.Name = "rpgYakinlastirma";
            rpgYakinlastirma.Text = "Yakınlaştırma";
            //
            // rpgPencere
            //
            rpgPencere.ItemLinks.Add(btnKapat);
            rpgPencere.Name = "rpgPencere";
            rpgPencere.Text = "Pencere";
            //
            // documentViewer
            //
            documentViewer.Dock = System.Windows.Forms.DockStyle.Fill;
            documentViewer.IsMetric = true;
            documentViewer.Location = new System.Drawing.Point(0, 158);
            documentViewer.Name = "documentViewer";
            documentViewer.ShowPageMargins = false;
            documentViewer.Size = new System.Drawing.Size(900, 542);
            documentViewer.TabIndex = 0;
            //
            // FisOnizlemeFormu
            //
            AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            ClientSize = new System.Drawing.Size(900, 700);
            Controls.Add(documentViewer);
            Controls.Add(ribbonControl);
            MinimizeBox = false;
            MinimumSize = new System.Drawing.Size(640, 480);
            Name = "FisOnizlemeFormu";
            Ribbon = ribbonControl;
            ShowInTaskbar = false;
            StartPosition = System.Windows.Forms.FormStartPosition.CenterParent;
            Text = "Kiralama Fişi";
            Shown += FisOnizlemeFormu_Shown;
            ((System.ComponentModel.ISupportInitialize)ribbonControl).EndInit();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private DevExpress.XtraBars.Ribbon.RibbonControl ribbonControl;
        private DevExpress.XtraBars.BarButtonItem btnYazdir;
        private DevExpress.XtraBars.BarButtonItem btnPdfKaydet;
        private DevExpress.XtraBars.BarButtonItem btnYakinlastir;
        private DevExpress.XtraBars.BarButtonItem btnUzaklastir;
        private DevExpress.XtraBars.BarButtonItem btnSayfaGenisligi;
        private DevExpress.XtraBars.BarButtonItem btnTumSayfa;
        private DevExpress.XtraBars.BarButtonItem btnKapat;
        private DevExpress.XtraBars.Ribbon.RibbonPage rpFis;
        private DevExpress.XtraBars.Ribbon.RibbonPageGroup rpgCikti;
        private DevExpress.XtraBars.Ribbon.RibbonPageGroup rpgYakinlastirma;
        private DevExpress.XtraBars.Ribbon.RibbonPageGroup rpgPencere;
        private DevExpress.XtraPrinting.Preview.DocumentViewer documentViewer;
    }
}
