namespace SuSporKiralama.UI.Ekranlar
{
    partial class KiralamaEkrani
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

        #region Component Designer generated code

        /// <summary>
        /// Required method for Designer support - do not modify
        /// the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            pnlUst = new DevExpress.XtraEditors.PanelControl();
            rgFiltre = new DevExpress.XtraEditors.RadioGroup();
            dtBaslangic = new DevExpress.XtraEditors.DateEdit();
            lblTire = new DevExpress.XtraEditors.LabelControl();
            dtBitis = new DevExpress.XtraEditors.DateEdit();
            splitContainer = new DevExpress.XtraEditors.SplitContainerControl();
            gridControl = new DevExpress.XtraGrid.GridControl();
            gridView = new DevExpress.XtraGrid.Views.Grid.GridView();
            colId = new DevExpress.XtraGrid.Columns.GridColumn();
            colMusteri = new DevExpress.XtraGrid.Columns.GridColumn();
            colBaslangic = new DevExpress.XtraGrid.Columns.GridColumn();
            colPlanlananBitis = new DevExpress.XtraGrid.Columns.GridColumn();
            colGercekBitis = new DevExpress.XtraGrid.Columns.GridColumn();
            colDurum = new DevExpress.XtraGrid.Columns.GridColumn();
            colEkipmanlar = new DevExpress.XtraGrid.Columns.GridColumn();
            colToplamUcret = new DevExpress.XtraGrid.Columns.GridColumn();
            colOdenen = new DevExpress.XtraGrid.Columns.GridColumn();
            colKalanBorc = new DevExpress.XtraGrid.Columns.GridColumn();
            colDepozito = new DevExpress.XtraGrid.Columns.GridColumn();
            colDepozitoDurumu = new DevExpress.XtraGrid.Columns.GridColumn();
            tabDetay = new DevExpress.XtraTab.XtraTabControl();
            tpEkipmanlar = new DevExpress.XtraTab.XtraTabPage();
            gridEkipmanlar = new DevExpress.XtraGrid.GridControl();
            viewEkipmanlar = new DevExpress.XtraGrid.Views.Grid.GridView();
            colEkKod = new DevExpress.XtraGrid.Columns.GridColumn();
            colEkTur = new DevExpress.XtraGrid.Columns.GridColumn();
            colEkModel = new DevExpress.XtraGrid.Columns.GridColumn();
            colEkBirimUcret = new DevExpress.XtraGrid.Columns.GridColumn();
            colEkUcret = new DevExpress.XtraGrid.Columns.GridColumn();
            tpHasarlar = new DevExpress.XtraTab.XtraTabPage();
            gridHasarlar = new DevExpress.XtraGrid.GridControl();
            viewHasarlar = new DevExpress.XtraGrid.Views.Grid.GridView();
            colHaKod = new DevExpress.XtraGrid.Columns.GridColumn();
            colHaAciklama = new DevExpress.XtraGrid.Columns.GridColumn();
            colHaBedel = new DevExpress.XtraGrid.Columns.GridColumn();
            colHaTarih = new DevExpress.XtraGrid.Columns.GridColumn();
            tpOdemeler = new DevExpress.XtraTab.XtraTabPage();
            gridOdemeler = new DevExpress.XtraGrid.GridControl();
            viewOdemeler = new DevExpress.XtraGrid.Views.Grid.GridView();
            colOdTarih = new DevExpress.XtraGrid.Columns.GridColumn();
            colOdTutar = new DevExpress.XtraGrid.Columns.GridColumn();
            colOdTip = new DevExpress.XtraGrid.Columns.GridColumn();
            colOdAciklama = new DevExpress.XtraGrid.Columns.GridColumn();
            ((System.ComponentModel.ISupportInitialize)pnlUst).BeginInit();
            pnlUst.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)rgFiltre.Properties).BeginInit();
            ((System.ComponentModel.ISupportInitialize)dtBaslangic.Properties).BeginInit();
            ((System.ComponentModel.ISupportInitialize)dtBitis.Properties).BeginInit();
            ((System.ComponentModel.ISupportInitialize)splitContainer).BeginInit();
            splitContainer.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)gridControl).BeginInit();
            ((System.ComponentModel.ISupportInitialize)gridView).BeginInit();
            ((System.ComponentModel.ISupportInitialize)tabDetay).BeginInit();
            tabDetay.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)gridEkipmanlar).BeginInit();
            ((System.ComponentModel.ISupportInitialize)viewEkipmanlar).BeginInit();
            ((System.ComponentModel.ISupportInitialize)gridHasarlar).BeginInit();
            ((System.ComponentModel.ISupportInitialize)viewHasarlar).BeginInit();
            ((System.ComponentModel.ISupportInitialize)gridOdemeler).BeginInit();
            ((System.ComponentModel.ISupportInitialize)viewOdemeler).BeginInit();
            tpEkipmanlar.SuspendLayout();
            tpHasarlar.SuspendLayout();
            tpOdemeler.SuspendLayout();
            SuspendLayout();
            //
            // pnlUst
            //
            pnlUst.BorderStyle = DevExpress.XtraEditors.Controls.BorderStyles.NoBorder;
            pnlUst.Controls.Add(rgFiltre);
            pnlUst.Controls.Add(dtBaslangic);
            pnlUst.Controls.Add(lblTire);
            pnlUst.Controls.Add(dtBitis);
            pnlUst.Dock = System.Windows.Forms.DockStyle.Top;
            pnlUst.Location = new System.Drawing.Point(0, 0);
            pnlUst.Name = "pnlUst";
            pnlUst.Size = new System.Drawing.Size(1000, 40);
            pnlUst.TabIndex = 0;
            //
            // rgFiltre
            //
            rgFiltre.EditValue = 0;
            rgFiltre.Location = new System.Drawing.Point(8, 5);
            rgFiltre.Name = "rgFiltre";
            rgFiltre.Properties.Appearance.BackColor = System.Drawing.Color.Transparent;
            rgFiltre.Properties.Appearance.Options.UseBackColor = true;
            rgFiltre.Properties.BorderStyle = DevExpress.XtraEditors.Controls.BorderStyles.NoBorder;
            rgFiltre.Properties.Items.AddRange(new DevExpress.XtraEditors.Controls.RadioGroupItem[] { new DevExpress.XtraEditors.Controls.RadioGroupItem(0, "Aktif"), new DevExpress.XtraEditors.Controls.RadioGroupItem(1, "Gecikmiş"), new DevExpress.XtraEditors.Controls.RadioGroupItem(2, "Bugünkü Rezervasyonlar"), new DevExpress.XtraEditors.Controls.RadioGroupItem(3, "Rezerve"), new DevExpress.XtraEditors.Controls.RadioGroupItem(4, "Tamamlanan"), new DevExpress.XtraEditors.Controls.RadioGroupItem(5, "Tümü"), new DevExpress.XtraEditors.Controls.RadioGroupItem(6, "Bugün Ödenen") });
            rgFiltre.Properties.ItemsLayout = DevExpress.XtraEditors.RadioGroupItemsLayout.Flow;
            rgFiltre.Size = new System.Drawing.Size(750, 28);
            rgFiltre.TabIndex = 0;
            rgFiltre.SelectedIndexChanged += rgFiltre_SelectedIndexChanged;
            //
            // dtBaslangic
            //
            dtBaslangic.EditValue = null;
            dtBaslangic.Location = new System.Drawing.Point(764, 9);
            dtBaslangic.Name = "dtBaslangic";
            dtBaslangic.Properties.AllowNullInput = DevExpress.Utils.DefaultBoolean.False;
            dtBaslangic.Properties.Buttons.AddRange(new DevExpress.XtraEditors.Controls.EditorButton[] { new DevExpress.XtraEditors.Controls.EditorButton(DevExpress.XtraEditors.Controls.ButtonPredefines.Combo) });
            dtBaslangic.Properties.CalendarTimeProperties.Buttons.AddRange(new DevExpress.XtraEditors.Controls.EditorButton[] { new DevExpress.XtraEditors.Controls.EditorButton(DevExpress.XtraEditors.Controls.ButtonPredefines.Combo) });
            dtBaslangic.Properties.EditValueChangedDelay = 600;
            dtBaslangic.Properties.EditValueChangedFiringMode = DevExpress.XtraEditors.Controls.EditValueChangedFiringMode.Buffered;
            dtBaslangic.Size = new System.Drawing.Size(95, 20);
            dtBaslangic.TabIndex = 1;
            dtBaslangic.Visible = false;
            dtBaslangic.EditValueChanged += Tarih_EditValueChanged;
            //
            // lblTire
            //
            lblTire.Location = new System.Drawing.Point(865, 12);
            lblTire.Name = "lblTire";
            lblTire.Size = new System.Drawing.Size(6, 13);
            lblTire.TabIndex = 2;
            lblTire.Text = "–";
            lblTire.Visible = false;
            //
            // dtBitis
            //
            dtBitis.EditValue = null;
            dtBitis.Location = new System.Drawing.Point(877, 9);
            dtBitis.Name = "dtBitis";
            dtBitis.Properties.AllowNullInput = DevExpress.Utils.DefaultBoolean.False;
            dtBitis.Properties.Buttons.AddRange(new DevExpress.XtraEditors.Controls.EditorButton[] { new DevExpress.XtraEditors.Controls.EditorButton(DevExpress.XtraEditors.Controls.ButtonPredefines.Combo) });
            dtBitis.Properties.CalendarTimeProperties.Buttons.AddRange(new DevExpress.XtraEditors.Controls.EditorButton[] { new DevExpress.XtraEditors.Controls.EditorButton(DevExpress.XtraEditors.Controls.ButtonPredefines.Combo) });
            dtBitis.Properties.EditValueChangedDelay = 600;
            dtBitis.Properties.EditValueChangedFiringMode = DevExpress.XtraEditors.Controls.EditValueChangedFiringMode.Buffered;
            dtBitis.Size = new System.Drawing.Size(95, 20);
            dtBitis.TabIndex = 3;
            dtBitis.Visible = false;
            dtBitis.EditValueChanged += Tarih_EditValueChanged;
            //
            // splitContainer
            //
            splitContainer.Dock = System.Windows.Forms.DockStyle.Fill;
            splitContainer.FixedPanel = DevExpress.XtraEditors.SplitFixedPanel.Panel2;
            splitContainer.Horizontal = false;
            splitContainer.Location = new System.Drawing.Point(0, 40);
            splitContainer.Name = "splitContainer";
            splitContainer.Panel1.Controls.Add(gridControl);
            splitContainer.Panel2.Controls.Add(tabDetay);
            splitContainer.Size = new System.Drawing.Size(1000, 520);
            splitContainer.SplitterPosition = 190;
            splitContainer.TabIndex = 1;
            //
            // gridControl
            //
            gridControl.Dock = System.Windows.Forms.DockStyle.Fill;
            gridControl.Location = new System.Drawing.Point(0, 0);
            gridControl.Size = new System.Drawing.Size(1000, 320);
            gridControl.TabIndex = 0;
            gridControl.MainView = gridView;
            gridControl.Name = "gridControl";
            gridControl.ViewCollection.AddRange(new DevExpress.XtraGrid.Views.Base.BaseView[] { gridView });
            //
            // gridView
            //
            gridView.Columns.AddRange(new DevExpress.XtraGrid.Columns.GridColumn[] { colId, colMusteri, colBaslangic, colPlanlananBitis, colGercekBitis, colDurum, colEkipmanlar, colToplamUcret, colOdenen, colKalanBorc, colDepozito, colDepozitoDurumu });
            gridView.GridControl = gridControl;
            gridView.Name = "gridView";
            gridView.OptionsDetail.EnableMasterViewMode = false;
            gridView.FocusedRowObjectChanged += gridView_FocusedRowObjectChanged;
            //
            // colId
            //
            colId.Caption = "No";
            colId.FieldName = "Id";
            colId.Name = "colId";
            colId.Width = 45;
            colId.Visible = true;
            colId.VisibleIndex = 0;
            //
            // colMusteri
            //
            colMusteri.Caption = "Müşteri";
            colMusteri.FieldName = "Musteri";
            colMusteri.Name = "colMusteri";
            colMusteri.Width = 120;
            colMusteri.Visible = true;
            colMusteri.VisibleIndex = 1;
            //
            // colBaslangic
            //
            colBaslangic.Caption = "Başlangıç";
            colBaslangic.DisplayFormat.FormatString = "g";
            colBaslangic.DisplayFormat.FormatType = DevExpress.Utils.FormatType.DateTime;
            colBaslangic.FieldName = "Baslangic";
            colBaslangic.Name = "colBaslangic";
            colBaslangic.Width = 105;
            colBaslangic.Visible = true;
            colBaslangic.VisibleIndex = 2;
            //
            // colPlanlananBitis
            //
            colPlanlananBitis.Caption = "Planlanan Bitiş";
            colPlanlananBitis.DisplayFormat.FormatString = "g";
            colPlanlananBitis.DisplayFormat.FormatType = DevExpress.Utils.FormatType.DateTime;
            colPlanlananBitis.FieldName = "PlanlananBitis";
            colPlanlananBitis.Name = "colPlanlananBitis";
            colPlanlananBitis.Width = 105;
            colPlanlananBitis.Visible = true;
            colPlanlananBitis.VisibleIndex = 3;
            //
            // colGercekBitis
            //
            colGercekBitis.Caption = "Gerçek Bitiş";
            colGercekBitis.DisplayFormat.FormatString = "g";
            colGercekBitis.DisplayFormat.FormatType = DevExpress.Utils.FormatType.DateTime;
            colGercekBitis.FieldName = "GercekBitis";
            colGercekBitis.Name = "colGercekBitis";
            colGercekBitis.Width = 105;
            colGercekBitis.Visible = true;
            colGercekBitis.VisibleIndex = 4;
            //
            // colDurum
            //
            colDurum.Caption = "Durum";
            colDurum.FieldName = "Durum";
            colDurum.Name = "colDurum";
            colDurum.Visible = true;
            colDurum.VisibleIndex = 5;
            //
            // colEkipmanlar
            //
            colEkipmanlar.Caption = "Ekipmanlar";
            colEkipmanlar.FieldName = "Ekipmanlar";
            colEkipmanlar.Name = "colEkipmanlar";
            colEkipmanlar.Width = 190;
            colEkipmanlar.Visible = true;
            colEkipmanlar.VisibleIndex = 6;
            //
            // colToplamUcret
            //
            colToplamUcret.Caption = "Toplam Ücret";
            colToplamUcret.DisplayFormat.FormatString = "c2";
            colToplamUcret.DisplayFormat.FormatType = DevExpress.Utils.FormatType.Numeric;
            colToplamUcret.FieldName = "ToplamUcret";
            colToplamUcret.Name = "colToplamUcret";
            colToplamUcret.Visible = true;
            colToplamUcret.VisibleIndex = 7;
            //
            // colOdenen
            //
            colOdenen.Caption = "Ödenen";
            colOdenen.DisplayFormat.FormatString = "c2";
            colOdenen.DisplayFormat.FormatType = DevExpress.Utils.FormatType.Numeric;
            colOdenen.FieldName = "Odenen";
            colOdenen.Name = "colOdenen";
            colOdenen.Visible = true;
            colOdenen.VisibleIndex = 8;
            //
            // colKalanBorc
            //
            colKalanBorc.Caption = "Kalan Borç";
            colKalanBorc.DisplayFormat.FormatString = "c2";
            colKalanBorc.DisplayFormat.FormatType = DevExpress.Utils.FormatType.Numeric;
            colKalanBorc.FieldName = "KalanBorc";
            colKalanBorc.Name = "colKalanBorc";
            colKalanBorc.Visible = true;
            colKalanBorc.VisibleIndex = 9;
            //
            // colDepozito
            //
            colDepozito.Caption = "Depozito";
            colDepozito.DisplayFormat.FormatString = "c2";
            colDepozito.DisplayFormat.FormatType = DevExpress.Utils.FormatType.Numeric;
            colDepozito.FieldName = "Depozito";
            colDepozito.Name = "colDepozito";
            colDepozito.Visible = true;
            colDepozito.VisibleIndex = 10;
            //
            // colDepozitoDurumu
            //
            colDepozitoDurumu.Caption = "Depozito Durumu";
            colDepozitoDurumu.FieldName = "DepozitoDurumu";
            colDepozitoDurumu.Name = "colDepozitoDurumu";
            colDepozitoDurumu.Visible = true;
            colDepozitoDurumu.VisibleIndex = 11;
            //
            // tabDetay
            //
            tabDetay.Dock = System.Windows.Forms.DockStyle.Fill;
            tabDetay.Location = new System.Drawing.Point(0, 0);
            tabDetay.Name = "tabDetay";
            tabDetay.SelectedTabPage = tpEkipmanlar;
            tabDetay.Size = new System.Drawing.Size(1000, 190);
            tabDetay.TabIndex = 0;
            tabDetay.TabPages.AddRange(new DevExpress.XtraTab.XtraTabPage[] { tpEkipmanlar, tpHasarlar, tpOdemeler });
            //
            // tpEkipmanlar
            //
            tpEkipmanlar.Controls.Add(gridEkipmanlar);
            tpEkipmanlar.Name = "tpEkipmanlar";
            tpEkipmanlar.Size = new System.Drawing.Size(998, 165);
            tpEkipmanlar.Text = "Ekipmanlar ve Ücretler";
            //
            // gridEkipmanlar
            //
            gridEkipmanlar.Dock = System.Windows.Forms.DockStyle.Fill;
            gridEkipmanlar.Location = new System.Drawing.Point(0, 0);
            gridEkipmanlar.Size = new System.Drawing.Size(1000, 165);
            gridEkipmanlar.TabIndex = 0;
            gridEkipmanlar.MainView = viewEkipmanlar;
            gridEkipmanlar.Name = "gridEkipmanlar";
            gridEkipmanlar.ViewCollection.AddRange(new DevExpress.XtraGrid.Views.Base.BaseView[] { viewEkipmanlar });
            //
            // viewEkipmanlar
            //
            viewEkipmanlar.Columns.AddRange(new DevExpress.XtraGrid.Columns.GridColumn[] { colEkKod, colEkTur, colEkModel, colEkBirimUcret, colEkUcret });
            viewEkipmanlar.GridControl = gridEkipmanlar;
            viewEkipmanlar.Name = "viewEkipmanlar";
            viewEkipmanlar.OptionsView.ShowGroupPanel = false;
            //
            // colEkKod
            //
            colEkKod.Caption = "Kod";
            colEkKod.FieldName = "Kod";
            colEkKod.Name = "colEkKod";
            colEkKod.Visible = true;
            colEkKod.VisibleIndex = 0;
            //
            // colEkTur
            //
            colEkTur.Caption = "Tür";
            colEkTur.FieldName = "Tur";
            colEkTur.Name = "colEkTur";
            colEkTur.Visible = true;
            colEkTur.VisibleIndex = 1;
            //
            // colEkModel
            //
            colEkModel.Caption = "Marka / Model";
            colEkModel.FieldName = "MarkaModel";
            colEkModel.Name = "colEkModel";
            colEkModel.Visible = true;
            colEkModel.VisibleIndex = 2;
            //
            // colEkBirimUcret
            //
            colEkBirimUcret.Caption = "Uygulanan Birim Ücret";
            colEkBirimUcret.DisplayFormat.FormatString = "c2";
            colEkBirimUcret.DisplayFormat.FormatType = DevExpress.Utils.FormatType.Numeric;
            colEkBirimUcret.FieldName = "BirimUcret";
            colEkBirimUcret.Name = "colEkBirimUcret";
            colEkBirimUcret.Visible = true;
            colEkBirimUcret.VisibleIndex = 3;
            //
            // colEkUcret
            //
            colEkUcret.Caption = "Hesaplanan Ücret";
            colEkUcret.DisplayFormat.FormatString = "c2";
            colEkUcret.DisplayFormat.FormatType = DevExpress.Utils.FormatType.Numeric;
            colEkUcret.FieldName = "Ucret";
            colEkUcret.Name = "colEkUcret";
            colEkUcret.Visible = true;
            colEkUcret.VisibleIndex = 4;
            //
            // tpHasarlar
            //
            tpHasarlar.Controls.Add(gridHasarlar);
            tpHasarlar.Name = "tpHasarlar";
            tpHasarlar.Size = new System.Drawing.Size(998, 165);
            tpHasarlar.Text = "Hasar Kayıtları";
            //
            // gridHasarlar
            //
            gridHasarlar.Dock = System.Windows.Forms.DockStyle.Fill;
            gridHasarlar.Location = new System.Drawing.Point(0, 0);
            gridHasarlar.Size = new System.Drawing.Size(1000, 165);
            gridHasarlar.TabIndex = 0;
            gridHasarlar.MainView = viewHasarlar;
            gridHasarlar.Name = "gridHasarlar";
            gridHasarlar.ViewCollection.AddRange(new DevExpress.XtraGrid.Views.Base.BaseView[] { viewHasarlar });
            //
            // viewHasarlar
            //
            viewHasarlar.Columns.AddRange(new DevExpress.XtraGrid.Columns.GridColumn[] { colHaKod, colHaAciklama, colHaBedel, colHaTarih });
            viewHasarlar.GridControl = gridHasarlar;
            viewHasarlar.Name = "viewHasarlar";
            viewHasarlar.OptionsView.ShowGroupPanel = false;
            //
            // colHaKod
            //
            colHaKod.Caption = "Ekipman";
            colHaKod.FieldName = "Kod";
            colHaKod.Name = "colHaKod";
            colHaKod.Visible = true;
            colHaKod.VisibleIndex = 0;
            //
            // colHaAciklama
            //
            colHaAciklama.Caption = "Açıklama";
            colHaAciklama.FieldName = "Aciklama";
            colHaAciklama.Name = "colHaAciklama";
            colHaAciklama.Visible = true;
            colHaAciklama.VisibleIndex = 1;
            //
            // colHaBedel
            //
            colHaBedel.Caption = "Hasar Bedeli";
            colHaBedel.DisplayFormat.FormatString = "c2";
            colHaBedel.DisplayFormat.FormatType = DevExpress.Utils.FormatType.Numeric;
            colHaBedel.FieldName = "Bedel";
            colHaBedel.Name = "colHaBedel";
            colHaBedel.Visible = true;
            colHaBedel.VisibleIndex = 2;
            //
            // colHaTarih
            //
            colHaTarih.Caption = "Kayıt Tarihi";
            colHaTarih.DisplayFormat.FormatString = "g";
            colHaTarih.DisplayFormat.FormatType = DevExpress.Utils.FormatType.DateTime;
            colHaTarih.FieldName = "Tarih";
            colHaTarih.Name = "colHaTarih";
            colHaTarih.Visible = true;
            colHaTarih.VisibleIndex = 3;
            //
            // tpOdemeler
            //
            tpOdemeler.Controls.Add(gridOdemeler);
            tpOdemeler.Name = "tpOdemeler";
            tpOdemeler.Size = new System.Drawing.Size(998, 165);
            tpOdemeler.Text = "Ödemeler";
            //
            // gridOdemeler
            //
            gridOdemeler.Dock = System.Windows.Forms.DockStyle.Fill;
            gridOdemeler.Location = new System.Drawing.Point(0, 0);
            gridOdemeler.Size = new System.Drawing.Size(1000, 165);
            gridOdemeler.TabIndex = 0;
            gridOdemeler.MainView = viewOdemeler;
            gridOdemeler.Name = "gridOdemeler";
            gridOdemeler.ViewCollection.AddRange(new DevExpress.XtraGrid.Views.Base.BaseView[] { viewOdemeler });
            //
            // viewOdemeler
            //
            viewOdemeler.Columns.AddRange(new DevExpress.XtraGrid.Columns.GridColumn[] { colOdTarih, colOdTutar, colOdTip, colOdAciklama });
            viewOdemeler.GridControl = gridOdemeler;
            viewOdemeler.Name = "viewOdemeler";
            viewOdemeler.OptionsView.ShowGroupPanel = false;
            //
            // colOdTarih
            //
            colOdTarih.Caption = "Tarih";
            colOdTarih.DisplayFormat.FormatString = "g";
            colOdTarih.DisplayFormat.FormatType = DevExpress.Utils.FormatType.DateTime;
            colOdTarih.FieldName = "Tarih";
            colOdTarih.Name = "colOdTarih";
            colOdTarih.Visible = true;
            colOdTarih.VisibleIndex = 0;
            //
            // colOdTutar
            //
            colOdTutar.Caption = "Tutar";
            colOdTutar.DisplayFormat.FormatString = "c2";
            colOdTutar.DisplayFormat.FormatType = DevExpress.Utils.FormatType.Numeric;
            colOdTutar.FieldName = "Tutar";
            colOdTutar.Name = "colOdTutar";
            colOdTutar.Visible = true;
            colOdTutar.VisibleIndex = 1;
            //
            // colOdTip
            //
            colOdTip.Caption = "Ödeme Tipi";
            colOdTip.FieldName = "Tip";
            colOdTip.Name = "colOdTip";
            colOdTip.Visible = true;
            colOdTip.VisibleIndex = 2;
            //
            // colOdAciklama
            //
            colOdAciklama.Caption = "Açıklama";
            colOdAciklama.FieldName = "Aciklama";
            colOdAciklama.Name = "colOdAciklama";
            colOdAciklama.Visible = true;
            colOdAciklama.VisibleIndex = 3;
            //
            // KiralamaEkrani
            //
            AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            Controls.Add(splitContainer);
            Controls.Add(pnlUst);
            Name = "KiralamaEkrani";
            Size = new System.Drawing.Size(1000, 560);
            Load += KiralamaEkrani_Load;
            ((System.ComponentModel.ISupportInitialize)pnlUst).EndInit();
            pnlUst.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)rgFiltre.Properties).EndInit();
            ((System.ComponentModel.ISupportInitialize)dtBaslangic.Properties).EndInit();
            ((System.ComponentModel.ISupportInitialize)dtBitis.Properties).EndInit();
            ((System.ComponentModel.ISupportInitialize)splitContainer).EndInit();
            splitContainer.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)gridControl).EndInit();
            ((System.ComponentModel.ISupportInitialize)gridView).EndInit();
            ((System.ComponentModel.ISupportInitialize)tabDetay).EndInit();
            tabDetay.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)gridEkipmanlar).EndInit();
            ((System.ComponentModel.ISupportInitialize)viewEkipmanlar).EndInit();
            ((System.ComponentModel.ISupportInitialize)gridHasarlar).EndInit();
            ((System.ComponentModel.ISupportInitialize)viewHasarlar).EndInit();
            ((System.ComponentModel.ISupportInitialize)gridOdemeler).EndInit();
            ((System.ComponentModel.ISupportInitialize)viewOdemeler).EndInit();
            tpEkipmanlar.ResumeLayout(false);
            tpHasarlar.ResumeLayout(false);
            tpOdemeler.ResumeLayout(false);
            ResumeLayout(false);
        }

        #endregion

        private DevExpress.XtraEditors.PanelControl pnlUst;
        private DevExpress.XtraEditors.RadioGroup rgFiltre;
        private DevExpress.XtraEditors.DateEdit dtBaslangic;
        private DevExpress.XtraEditors.LabelControl lblTire;
        private DevExpress.XtraEditors.DateEdit dtBitis;
        private DevExpress.XtraEditors.SplitContainerControl splitContainer;
        private DevExpress.XtraGrid.GridControl gridControl;
        private DevExpress.XtraGrid.Views.Grid.GridView gridView;
        private DevExpress.XtraGrid.Columns.GridColumn colId;
        private DevExpress.XtraGrid.Columns.GridColumn colMusteri;
        private DevExpress.XtraGrid.Columns.GridColumn colBaslangic;
        private DevExpress.XtraGrid.Columns.GridColumn colPlanlananBitis;
        private DevExpress.XtraGrid.Columns.GridColumn colGercekBitis;
        private DevExpress.XtraGrid.Columns.GridColumn colDurum;
        private DevExpress.XtraGrid.Columns.GridColumn colEkipmanlar;
        private DevExpress.XtraGrid.Columns.GridColumn colToplamUcret;
        private DevExpress.XtraGrid.Columns.GridColumn colOdenen;
        private DevExpress.XtraGrid.Columns.GridColumn colKalanBorc;
        private DevExpress.XtraGrid.Columns.GridColumn colDepozito;
        private DevExpress.XtraGrid.Columns.GridColumn colDepozitoDurumu;
        private DevExpress.XtraTab.XtraTabControl tabDetay;
        private DevExpress.XtraTab.XtraTabPage tpEkipmanlar;
        private DevExpress.XtraGrid.GridControl gridEkipmanlar;
        private DevExpress.XtraGrid.Views.Grid.GridView viewEkipmanlar;
        private DevExpress.XtraGrid.Columns.GridColumn colEkKod;
        private DevExpress.XtraGrid.Columns.GridColumn colEkTur;
        private DevExpress.XtraGrid.Columns.GridColumn colEkModel;
        private DevExpress.XtraGrid.Columns.GridColumn colEkBirimUcret;
        private DevExpress.XtraGrid.Columns.GridColumn colEkUcret;
        private DevExpress.XtraTab.XtraTabPage tpHasarlar;
        private DevExpress.XtraGrid.GridControl gridHasarlar;
        private DevExpress.XtraGrid.Views.Grid.GridView viewHasarlar;
        private DevExpress.XtraGrid.Columns.GridColumn colHaKod;
        private DevExpress.XtraGrid.Columns.GridColumn colHaAciklama;
        private DevExpress.XtraGrid.Columns.GridColumn colHaBedel;
        private DevExpress.XtraGrid.Columns.GridColumn colHaTarih;
        private DevExpress.XtraTab.XtraTabPage tpOdemeler;
        private DevExpress.XtraGrid.GridControl gridOdemeler;
        private DevExpress.XtraGrid.Views.Grid.GridView viewOdemeler;
        private DevExpress.XtraGrid.Columns.GridColumn colOdTarih;
        private DevExpress.XtraGrid.Columns.GridColumn colOdTutar;
        private DevExpress.XtraGrid.Columns.GridColumn colOdTip;
        private DevExpress.XtraGrid.Columns.GridColumn colOdAciklama;
    }
}
