namespace SuSporKiralama.UI.Formlar
{
    partial class OdemeFormu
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
            layoutControl = new DevExpress.XtraLayout.LayoutControl();
            lblMusteri = new DevExpress.XtraEditors.LabelControl();
            lblEkipmanlar = new DevExpress.XtraEditors.LabelControl();
            lblToplamUcret = new DevExpress.XtraEditors.LabelControl();
            lblMahsup = new DevExpress.XtraEditors.LabelControl();
            lblOdenen = new DevExpress.XtraEditors.LabelControl();
            lblKalanBorc = new DevExpress.XtraEditors.LabelControl();
            spnTutar = new DevExpress.XtraEditors.SpinEdit();
            cmbOdemeTipi = new DevExpress.XtraEditors.ImageComboBoxEdit();
            txtAciklama = new DevExpress.XtraEditors.TextEdit();
            btnKaydet = new DevExpress.XtraEditors.SimpleButton();
            btnIptal = new DevExpress.XtraEditors.SimpleButton();
            Root = new DevExpress.XtraLayout.LayoutControlGroup();
            grpKiralama = new DevExpress.XtraLayout.LayoutControlGroup();
            lciMusteri = new DevExpress.XtraLayout.LayoutControlItem();
            lciEkipmanlar = new DevExpress.XtraLayout.LayoutControlItem();
            lciToplamUcret = new DevExpress.XtraLayout.LayoutControlItem();
            lciMahsup = new DevExpress.XtraLayout.LayoutControlItem();
            lciOdenen = new DevExpress.XtraLayout.LayoutControlItem();
            lciKalanBorc = new DevExpress.XtraLayout.LayoutControlItem();
            lciTutar = new DevExpress.XtraLayout.LayoutControlItem();
            lciOdemeTipi = new DevExpress.XtraLayout.LayoutControlItem();
            lciAciklama = new DevExpress.XtraLayout.LayoutControlItem();
            esiBosluk = new DevExpress.XtraLayout.EmptySpaceItem();
            esiButonSol = new DevExpress.XtraLayout.EmptySpaceItem();
            lciKaydet = new DevExpress.XtraLayout.LayoutControlItem();
            lciIptal = new DevExpress.XtraLayout.LayoutControlItem();
            ((System.ComponentModel.ISupportInitialize)layoutControl).BeginInit();
            layoutControl.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)spnTutar.Properties).BeginInit();
            ((System.ComponentModel.ISupportInitialize)cmbOdemeTipi.Properties).BeginInit();
            ((System.ComponentModel.ISupportInitialize)txtAciklama.Properties).BeginInit();
            ((System.ComponentModel.ISupportInitialize)Root).BeginInit();
            ((System.ComponentModel.ISupportInitialize)grpKiralama).BeginInit();
            ((System.ComponentModel.ISupportInitialize)lciMusteri).BeginInit();
            ((System.ComponentModel.ISupportInitialize)lciEkipmanlar).BeginInit();
            ((System.ComponentModel.ISupportInitialize)lciToplamUcret).BeginInit();
            ((System.ComponentModel.ISupportInitialize)lciMahsup).BeginInit();
            ((System.ComponentModel.ISupportInitialize)lciOdenen).BeginInit();
            ((System.ComponentModel.ISupportInitialize)lciKalanBorc).BeginInit();
            ((System.ComponentModel.ISupportInitialize)lciTutar).BeginInit();
            ((System.ComponentModel.ISupportInitialize)lciOdemeTipi).BeginInit();
            ((System.ComponentModel.ISupportInitialize)lciAciklama).BeginInit();
            ((System.ComponentModel.ISupportInitialize)esiBosluk).BeginInit();
            ((System.ComponentModel.ISupportInitialize)esiButonSol).BeginInit();
            ((System.ComponentModel.ISupportInitialize)lciKaydet).BeginInit();
            ((System.ComponentModel.ISupportInitialize)lciIptal).BeginInit();
            SuspendLayout();
            //
            // layoutControl
            //
            layoutControl.Controls.Add(lblMusteri);
            layoutControl.Controls.Add(lblEkipmanlar);
            layoutControl.Controls.Add(lblToplamUcret);
            layoutControl.Controls.Add(lblMahsup);
            layoutControl.Controls.Add(lblOdenen);
            layoutControl.Controls.Add(lblKalanBorc);
            layoutControl.Controls.Add(spnTutar);
            layoutControl.Controls.Add(cmbOdemeTipi);
            layoutControl.Controls.Add(txtAciklama);
            layoutControl.Controls.Add(btnKaydet);
            layoutControl.Controls.Add(btnIptal);
            layoutControl.Dock = System.Windows.Forms.DockStyle.Fill;
            layoutControl.Location = new System.Drawing.Point(0, 0);
            layoutControl.Name = "layoutControl";
            layoutControl.Root = Root;
            layoutControl.Size = new System.Drawing.Size(440, 330);
            layoutControl.TabIndex = 0;
            //
            // lblMusteri
            //
            lblMusteri.Name = "lblMusteri";
            lblMusteri.StyleController = layoutControl;
            //
            // lblEkipmanlar
            //
            lblEkipmanlar.Name = "lblEkipmanlar";
            lblEkipmanlar.StyleController = layoutControl;
            //
            // lblToplamUcret
            //
            lblToplamUcret.Name = "lblToplamUcret";
            lblToplamUcret.StyleController = layoutControl;
            //
            // lblMahsup
            //
            lblMahsup.Name = "lblMahsup";
            lblMahsup.StyleController = layoutControl;
            //
            // lblOdenen
            //
            lblOdenen.Name = "lblOdenen";
            lblOdenen.StyleController = layoutControl;
            //
            // lblKalanBorc
            //
            lblKalanBorc.Name = "lblKalanBorc";
            lblKalanBorc.StyleController = layoutControl;
            lblKalanBorc.Appearance.Font = new System.Drawing.Font("Tahoma", 11F, System.Drawing.FontStyle.Bold);
            lblKalanBorc.Appearance.Options.UseFont = true;
            //
            // spnTutar
            //
            spnTutar.EditValue = new decimal(new int[] { 0, 0, 0, 0 });
            spnTutar.Name = "spnTutar";
            spnTutar.Properties.Buttons.AddRange(new DevExpress.XtraEditors.Controls.EditorButton[] { new DevExpress.XtraEditors.Controls.EditorButton() });
            spnTutar.Properties.DisplayFormat.FormatString = "c2";
            spnTutar.Properties.DisplayFormat.FormatType = DevExpress.Utils.FormatType.Numeric;
            spnTutar.Properties.Increment = new decimal(new int[] { 50, 0, 0, 0 });
            spnTutar.Properties.MaxValue = new decimal(new int[] { 1000000, 0, 0, 0 });
            spnTutar.Properties.MaskSettings.MaskExpression = "n2";
            spnTutar.StyleController = layoutControl;
            spnTutar.TabIndex = 0;
            //
            // cmbOdemeTipi
            //
            cmbOdemeTipi.Name = "cmbOdemeTipi";
            cmbOdemeTipi.Properties.Buttons.AddRange(new DevExpress.XtraEditors.Controls.EditorButton[] { new DevExpress.XtraEditors.Controls.EditorButton(DevExpress.XtraEditors.Controls.ButtonPredefines.Combo) });
            cmbOdemeTipi.StyleController = layoutControl;
            cmbOdemeTipi.TabIndex = 1;
            //
            // txtAciklama
            //
            txtAciklama.Name = "txtAciklama";
            txtAciklama.Properties.MaxLength = 250;
            txtAciklama.Properties.NullValuePrompt = "İsteğe bağlı";
            txtAciklama.StyleController = layoutControl;
            txtAciklama.TabIndex = 2;
            //
            // btnKaydet
            //
            btnKaydet.Name = "btnKaydet";
            btnKaydet.StyleController = layoutControl;
            btnKaydet.TabIndex = 3;
            btnKaydet.Text = "Ödemeyi Al";
            btnKaydet.Click += btnKaydet_Click;
            //
            // btnIptal
            //
            btnIptal.CausesValidation = false;
            btnIptal.DialogResult = System.Windows.Forms.DialogResult.Cancel;
            btnIptal.Name = "btnIptal";
            btnIptal.StyleController = layoutControl;
            btnIptal.TabIndex = 4;
            btnIptal.Text = "İptal";
            //
            // Root
            //
            Root.EnableIndentsWithoutBorders = DevExpress.Utils.DefaultBoolean.True;
            Root.GroupBordersVisible = false;
            Root.Items.AddRange(new DevExpress.XtraLayout.BaseLayoutItem[] { grpKiralama, lciTutar, lciOdemeTipi, lciAciklama, esiBosluk, esiButonSol, lciKaydet, lciIptal });
            Root.Name = "Root";
            Root.Size = new System.Drawing.Size(440, 330);
            Root.TextVisible = false;
            //
            // grpKiralama
            //
            grpKiralama.Items.AddRange(new DevExpress.XtraLayout.BaseLayoutItem[] { lciMusteri, lciEkipmanlar, lciToplamUcret, lciMahsup, lciOdenen, lciKalanBorc });
            grpKiralama.Location = new System.Drawing.Point(0, 0);
            grpKiralama.Name = "grpKiralama";
            grpKiralama.Size = new System.Drawing.Size(420, 170);
            grpKiralama.Text = "Kiralama";
            //
            // lciMusteri
            //
            lciMusteri.Control = lblMusteri;
            lciMusteri.Location = new System.Drawing.Point(0, 0);
            lciMusteri.Name = "lciMusteri";
            lciMusteri.Size = new System.Drawing.Size(396, 20);
            lciMusteri.Text = "Müşteri";
            lciMusteri.TextSize = new System.Drawing.Size(110, 13);
            //
            // lciEkipmanlar
            //
            lciEkipmanlar.Control = lblEkipmanlar;
            lciEkipmanlar.Location = new System.Drawing.Point(0, 20);
            lciEkipmanlar.Name = "lciEkipmanlar";
            lciEkipmanlar.Size = new System.Drawing.Size(396, 20);
            lciEkipmanlar.Text = "Ekipmanlar";
            lciEkipmanlar.TextSize = new System.Drawing.Size(110, 13);
            //
            // lciToplamUcret
            //
            lciToplamUcret.Control = lblToplamUcret;
            lciToplamUcret.Location = new System.Drawing.Point(0, 40);
            lciToplamUcret.Name = "lciToplamUcret";
            lciToplamUcret.Size = new System.Drawing.Size(396, 20);
            lciToplamUcret.Text = "Toplam ücret";
            lciToplamUcret.TextSize = new System.Drawing.Size(110, 13);
            //
            // lciMahsup
            //
            lciMahsup.Control = lblMahsup;
            lciMahsup.Location = new System.Drawing.Point(0, 60);
            lciMahsup.Name = "lciMahsup";
            lciMahsup.Size = new System.Drawing.Size(396, 20);
            lciMahsup.Text = "Depozitodan mahsup";
            lciMahsup.TextSize = new System.Drawing.Size(110, 13);
            //
            // lciOdenen
            //
            lciOdenen.Control = lblOdenen;
            lciOdenen.Location = new System.Drawing.Point(0, 80);
            lciOdenen.Name = "lciOdenen";
            lciOdenen.Size = new System.Drawing.Size(396, 20);
            lciOdenen.Text = "Ödenen";
            lciOdenen.TextSize = new System.Drawing.Size(110, 13);
            //
            // lciKalanBorc
            //
            lciKalanBorc.Control = lblKalanBorc;
            lciKalanBorc.Location = new System.Drawing.Point(0, 100);
            lciKalanBorc.Name = "lciKalanBorc";
            lciKalanBorc.Size = new System.Drawing.Size(396, 20);
            lciKalanBorc.Text = "Kalan borç";
            lciKalanBorc.TextSize = new System.Drawing.Size(110, 13);
            //
            // lciTutar
            //
            lciTutar.Control = spnTutar;
            lciTutar.Location = new System.Drawing.Point(0, 170);
            lciTutar.Name = "lciTutar";
            lciTutar.Size = new System.Drawing.Size(420, 24);
            lciTutar.Text = "Tutar *";
            lciTutar.TextSize = new System.Drawing.Size(110, 13);
            //
            // lciOdemeTipi
            //
            lciOdemeTipi.Control = cmbOdemeTipi;
            lciOdemeTipi.Location = new System.Drawing.Point(0, 194);
            lciOdemeTipi.Name = "lciOdemeTipi";
            lciOdemeTipi.Size = new System.Drawing.Size(420, 24);
            lciOdemeTipi.Text = "Ödeme tipi *";
            lciOdemeTipi.TextSize = new System.Drawing.Size(110, 13);
            //
            // lciAciklama
            //
            lciAciklama.Control = txtAciklama;
            lciAciklama.Location = new System.Drawing.Point(0, 218);
            lciAciklama.Name = "lciAciklama";
            lciAciklama.Size = new System.Drawing.Size(420, 24);
            lciAciklama.Text = "Açıklama";
            lciAciklama.TextSize = new System.Drawing.Size(110, 13);
            //
            // esiBosluk
            //
            esiBosluk.Location = new System.Drawing.Point(0, 242);
            esiBosluk.Name = "esiBosluk";
            esiBosluk.Size = new System.Drawing.Size(420, 42);
            //
            // esiButonSol
            //
            esiButonSol.Location = new System.Drawing.Point(0, 284);
            esiButonSol.Name = "esiButonSol";
            esiButonSol.Size = new System.Drawing.Size(220, 26);
            //
            // lciKaydet
            //
            lciKaydet.Control = btnKaydet;
            lciKaydet.Location = new System.Drawing.Point(220, 284);
            lciKaydet.Name = "lciKaydet";
            lciKaydet.Size = new System.Drawing.Size(100, 26);
            lciKaydet.TextVisible = false;
            //
            // lciIptal
            //
            lciIptal.Control = btnIptal;
            lciIptal.Location = new System.Drawing.Point(320, 284);
            lciIptal.Name = "lciIptal";
            lciIptal.Size = new System.Drawing.Size(100, 26);
            lciIptal.TextVisible = false;
            //
            // OdemeFormu
            //
            AcceptButton = btnKaydet;
            AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            CancelButton = btnIptal;
            ClientSize = new System.Drawing.Size(440, 330);
            Controls.Add(layoutControl);
            FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedDialog;
            MaximizeBox = false;
            MinimizeBox = false;
            Name = "OdemeFormu";
            ShowInTaskbar = false;
            StartPosition = System.Windows.Forms.FormStartPosition.CenterParent;
            Text = "Ödeme Al";
            ((System.ComponentModel.ISupportInitialize)layoutControl).EndInit();
            layoutControl.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)spnTutar.Properties).EndInit();
            ((System.ComponentModel.ISupportInitialize)cmbOdemeTipi.Properties).EndInit();
            ((System.ComponentModel.ISupportInitialize)txtAciklama.Properties).EndInit();
            ((System.ComponentModel.ISupportInitialize)Root).EndInit();
            ((System.ComponentModel.ISupportInitialize)grpKiralama).EndInit();
            ((System.ComponentModel.ISupportInitialize)lciMusteri).EndInit();
            ((System.ComponentModel.ISupportInitialize)lciEkipmanlar).EndInit();
            ((System.ComponentModel.ISupportInitialize)lciToplamUcret).EndInit();
            ((System.ComponentModel.ISupportInitialize)lciMahsup).EndInit();
            ((System.ComponentModel.ISupportInitialize)lciOdenen).EndInit();
            ((System.ComponentModel.ISupportInitialize)lciKalanBorc).EndInit();
            ((System.ComponentModel.ISupportInitialize)lciTutar).EndInit();
            ((System.ComponentModel.ISupportInitialize)lciOdemeTipi).EndInit();
            ((System.ComponentModel.ISupportInitialize)lciAciklama).EndInit();
            ((System.ComponentModel.ISupportInitialize)esiBosluk).EndInit();
            ((System.ComponentModel.ISupportInitialize)esiButonSol).EndInit();
            ((System.ComponentModel.ISupportInitialize)lciKaydet).EndInit();
            ((System.ComponentModel.ISupportInitialize)lciIptal).EndInit();
            ResumeLayout(false);
        }

        #endregion

        private DevExpress.XtraLayout.LayoutControl layoutControl;
        private DevExpress.XtraEditors.LabelControl lblMusteri;
        private DevExpress.XtraEditors.LabelControl lblEkipmanlar;
        private DevExpress.XtraEditors.LabelControl lblToplamUcret;
        private DevExpress.XtraEditors.LabelControl lblMahsup;
        private DevExpress.XtraEditors.LabelControl lblOdenen;
        private DevExpress.XtraEditors.LabelControl lblKalanBorc;
        private DevExpress.XtraEditors.SpinEdit spnTutar;
        private DevExpress.XtraEditors.ImageComboBoxEdit cmbOdemeTipi;
        private DevExpress.XtraEditors.TextEdit txtAciklama;
        private DevExpress.XtraEditors.SimpleButton btnKaydet;
        private DevExpress.XtraEditors.SimpleButton btnIptal;
        private DevExpress.XtraLayout.LayoutControlGroup Root;
        private DevExpress.XtraLayout.LayoutControlGroup grpKiralama;
        private DevExpress.XtraLayout.LayoutControlItem lciMusteri;
        private DevExpress.XtraLayout.LayoutControlItem lciEkipmanlar;
        private DevExpress.XtraLayout.LayoutControlItem lciToplamUcret;
        private DevExpress.XtraLayout.LayoutControlItem lciMahsup;
        private DevExpress.XtraLayout.LayoutControlItem lciOdenen;
        private DevExpress.XtraLayout.LayoutControlItem lciKalanBorc;
        private DevExpress.XtraLayout.LayoutControlItem lciTutar;
        private DevExpress.XtraLayout.LayoutControlItem lciOdemeTipi;
        private DevExpress.XtraLayout.LayoutControlItem lciAciklama;
        private DevExpress.XtraLayout.EmptySpaceItem esiBosluk;
        private DevExpress.XtraLayout.EmptySpaceItem esiButonSol;
        private DevExpress.XtraLayout.LayoutControlItem lciKaydet;
        private DevExpress.XtraLayout.LayoutControlItem lciIptal;
    }
}
