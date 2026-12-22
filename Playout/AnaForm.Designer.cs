namespace Playout
{
    partial class AnaForm
    {
        /// <summary>Required designer variable.</summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>Clean up any resources being used.</summary>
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
            components = new System.ComponentModel.Container();
            System.Windows.Forms.DataGridViewCellStyle stilBaslik = new System.Windows.Forms.DataGridViewCellStyle();
            System.Windows.Forms.DataGridViewCellStyle stilHucre = new System.Windows.Forms.DataGridViewCellStyle();
            mnuAna = new System.Windows.Forms.MenuStrip();
            mnuAkis = new System.Windows.Forms.ToolStripMenuItem();
            mnuKaydet = new System.Windows.Forms.ToolStripMenuItem();
            mnuGunKopyala = new System.Windows.Forms.ToolStripMenuItem();
            mnuAc = new System.Windows.Forms.ToolStripMenuItem();
            mnuFarkli = new System.Windows.Forms.ToolStripMenuItem();
            mnuKlasor = new System.Windows.Forms.ToolStripMenuItem();
            mnuAyrac = new System.Windows.Forms.ToolStripSeparator();
            mnuKontrol = new System.Windows.Forms.ToolStripMenuItem();
            mnuKayitlar = new System.Windows.Forms.ToolStripMenuItem();
            mnuViz = new System.Windows.Forms.ToolStripMenuItem();
            mnuSahneKur = new System.Windows.Forms.ToolStripMenuItem();
            pnlUst = new System.Windows.Forms.TableLayoutPanel();
            lblDurum = new System.Windows.Forms.Label();
            kapSimdi = new System.Windows.Forms.Label();
            kapSiradaki = new System.Windows.Forms.Label();
            kapKalan = new System.Windows.Forms.Label();
            kapSaat = new System.Windows.Forms.Label();
            lblSimdi = new System.Windows.Forms.Label();
            lblSiradaki = new System.Windows.Forms.Label();
            lblKalan = new System.Windows.Forms.Label();
            lblSaat = new System.Windows.Forms.Label();
            prgIlerleme = new System.Windows.Forms.ProgressBar();
            pnlDugmeler = new System.Windows.Forms.FlowLayoutPanel();
            btnBaslat = new System.Windows.Forms.Button();
            btnSonraki = new System.Windows.Forms.Button();
            btnSaatli = new System.Windows.Forms.Button();
            btnDurdur = new System.Windows.Forms.Button();
            btnProgramEkle = new System.Windows.Forms.Button();
            btnReklamEkle = new System.Windows.Forms.Button();
            btnTanitimEkle = new System.Windows.Forms.Button();
            btnCanliEkle = new System.Windows.Forms.Button();
            btnKusakEkle = new System.Windows.Forms.Button();
            btnYukari = new System.Windows.Forms.Button();
            btnAsagi = new System.Windows.Forms.Button();
            btnKopyala = new System.Windows.Forms.Button();
            btnSil = new System.Windows.Forms.Button();
            pnlGun = new System.Windows.Forms.FlowLayoutPanel();
            btnGunOnceki = new System.Windows.Forms.Button();
            btnGunSonraki = new System.Windows.Forms.Button();
            btnBugun = new System.Windows.Forms.Button();
            btnYarin = new System.Windows.Forms.Button();
            dtpGun = new System.Windows.Forms.DateTimePicker();
            lblGun = new System.Windows.Forms.Label();
            cmsSatir = new System.Windows.Forms.ContextMenuStrip(components);
            smiKusakYap = new System.Windows.Forms.ToolStripMenuItem();
            smiKusakYukari = new System.Windows.Forms.ToolStripMenuItem();
            smiKusakAsagi = new System.Windows.Forms.ToolStripMenuItem();
            smiKusakKopyala = new System.Windows.Forms.ToolStripMenuItem();
            smiKusakDagit = new System.Windows.Forms.ToolStripMenuItem();
            smiKusakSil = new System.Windows.Forms.ToolStripMenuItem();
            smiAyrac = new System.Windows.Forms.ToolStripSeparator();
            smiCanliBitir = new System.Windows.Forms.ToolStripMenuItem();
            tablo = new System.Windows.Forms.DataGridView();
            colNo = new System.Windows.Forms.DataGridViewTextBoxColumn();
            colSaat = new System.Windows.Forms.DataGridViewTextBoxColumn();
            colGiris = new System.Windows.Forms.DataGridViewTextBoxColumn();
            colFark = new System.Windows.Forms.DataGridViewTextBoxColumn();
            colTur = new System.Windows.Forms.DataGridViewComboBoxColumn();
            colKusak = new System.Windows.Forms.DataGridViewTextBoxColumn();
            colBaslik = new System.Windows.Forms.DataGridViewTextBoxColumn();
            colSure = new System.Windows.Forms.DataGridViewTextBoxColumn();
            colUyari = new System.Windows.Forms.DataGridViewTextBoxColumn();
            pnlSag = new System.Windows.Forms.Panel();
            kapOnizleme = new System.Windows.Forms.Label();
            picOnizleme = new System.Windows.Forms.PictureBox();
            lblSecili = new System.Windows.Forms.Label();
            kapYedek = new System.Windows.Forms.Label();
            lblYedek = new System.Windows.Forms.Label();
            btnYedekSec = new System.Windows.Forms.Button();
            btnYedekSil = new System.Windows.Forms.Button();
            kapSecenek = new System.Windows.Forms.Label();
            chkOtomatik = new System.Windows.Forms.CheckBox();
            chkBasaDon = new System.Windows.Forms.CheckBox();
            chkSaatindeKes = new System.Windows.Forms.CheckBox();
            kapOzet = new System.Windows.Forms.Label();
            lblOzet = new System.Windows.Forms.Label();
            lstKayit = new System.Windows.Forms.ListBox();
            sstAlt = new System.Windows.Forms.StatusStrip();
            sslViz = new System.Windows.Forms.ToolStripStatusLabel();
            sslDosya = new System.Windows.Forms.ToolStripStatusLabel();
            sslIpucu = new System.Windows.Forms.ToolStripStatusLabel();
            tmrEkran = new System.Windows.Forms.Timer(components);
            ipucu = new System.Windows.Forms.ToolTip(components);
            mnuAna.SuspendLayout();
            pnlUst.SuspendLayout();
            pnlDugmeler.SuspendLayout();
            pnlGun.SuspendLayout();
            cmsSatir.SuspendLayout();
            pnlSag.SuspendLayout();
            sstAlt.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)tablo).BeginInit();
            ((System.ComponentModel.ISupportInitialize)picOnizleme).BeginInit();
            SuspendLayout();
            // 
            // mnuAna
            // 
            mnuAna.BackColor = System.Drawing.Color.FromArgb(22, 24, 28);
            mnuAna.ForeColor = System.Drawing.Color.FromArgb(232, 234, 238);
            mnuAna.Items.AddRange(new System.Windows.Forms.ToolStripItem[] { mnuAkis, mnuViz });
            mnuAna.Location = new System.Drawing.Point(0, 0);
            mnuAna.Name = "mnuAna";
            mnuAna.Size = new System.Drawing.Size(1280, 27);
            mnuAna.TabIndex = 0;
            // 
            // mnuAkis
            // 
            mnuAkis.DropDownItems.AddRange(new System.Windows.Forms.ToolStripItem[] { mnuKaydet, mnuGunKopyala, mnuAc, mnuFarkli, mnuAyrac, mnuKontrol, mnuKayitlar, mnuKlasor });
            mnuAkis.Name = "mnuAkis";
            mnuAkis.Text = "Akış";
            // 
            // mnuKaydet
            // 
            mnuKaydet.Name = "mnuKaydet";
            mnuKaydet.ShortcutKeys = System.Windows.Forms.Keys.Control | System.Windows.Forms.Keys.S;
            mnuKaydet.Text = "Şimdi kaydet";
            mnuKaydet.Click += mnuKaydet_Click;
            // 
            // mnuGunKopyala
            // 
            mnuGunKopyala.Name = "mnuGunKopyala";
            mnuGunKopyala.Text = "Önceki günün akışını ekle";
            mnuGunKopyala.Click += mnuGunKopyala_Click;
            // 
            // mnuAc
            // 
            mnuAc.Name = "mnuAc";
            mnuAc.ShortcutKeys = System.Windows.Forms.Keys.Control | System.Windows.Forms.Keys.O;
            mnuAc.Text = "Dosyadan ekle...";
            mnuAc.Click += mnuAc_Click;
            // 
            // mnuFarkli
            // 
            mnuFarkli.Name = "mnuFarkli";
            mnuFarkli.ShortcutKeys = System.Windows.Forms.Keys.Control | System.Windows.Forms.Keys.Shift | System.Windows.Forms.Keys.S;
            mnuFarkli.Text = "Dosyaya ver...";
            mnuFarkli.Click += mnuFarkli_Click;
            // 
            // mnuKlasor
            // 
            mnuKlasor.Name = "mnuKlasor";
            mnuKlasor.Text = "Akış klasörü";
            mnuKlasor.Click += mnuKlasor_Click;
            // 
            // mnuAyrac
            // 
            mnuAyrac.Name = "mnuAyrac";
            // 
            // mnuKontrol
            // 
            mnuKontrol.Name = "mnuKontrol";
            mnuKontrol.ShortcutKeys = System.Windows.Forms.Keys.F9;
            mnuKontrol.Text = "Akışı kontrol et";
            mnuKontrol.Click += mnuKontrol_Click;
            // 
            // mnuKayitlar
            // 
            mnuKayitlar.Name = "mnuKayitlar";
            mnuKayitlar.Text = "Yayın kayıtları klasörü";
            mnuKayitlar.Click += mnuKayitlar_Click;
            // 
            // mnuViz
            // 
            mnuViz.DropDownItems.AddRange(new System.Windows.Forms.ToolStripItem[] { mnuSahneKur });
            mnuViz.Name = "mnuViz";
            mnuViz.Text = "Viz";
            // 
            // mnuSahneKur
            // 
            mnuSahneKur.Name = "mnuSahneKur";
            mnuSahneKur.Text = "Video sahnesini kur (yoksa)";
            mnuSahneKur.Click += mnuSahneKur_Click;
            // 
            // pnlUst
            // 
            pnlUst.BackColor = System.Drawing.Color.FromArgb(22, 24, 28);
            pnlUst.ColumnCount = 5;
            pnlUst.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Absolute, 150F));
            pnlUst.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 50F));
            pnlUst.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 50F));
            pnlUst.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Absolute, 210F));
            pnlUst.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Absolute, 150F));
            pnlUst.Controls.Add(lblDurum, 0, 0);
            pnlUst.Controls.Add(kapSimdi, 1, 0);
            pnlUst.Controls.Add(kapSiradaki, 2, 0);
            pnlUst.Controls.Add(kapKalan, 3, 0);
            pnlUst.Controls.Add(kapSaat, 4, 0);
            pnlUst.Controls.Add(lblSimdi, 1, 1);
            pnlUst.Controls.Add(lblSiradaki, 2, 1);
            pnlUst.Controls.Add(lblKalan, 3, 1);
            pnlUst.Controls.Add(lblSaat, 4, 1);
            pnlUst.Controls.Add(prgIlerleme, 0, 2);
            pnlUst.Dock = System.Windows.Forms.DockStyle.Top;
            pnlUst.Location = new System.Drawing.Point(0, 27);
            pnlUst.Name = "pnlUst";
            pnlUst.Padding = new System.Windows.Forms.Padding(12, 8, 12, 6);
            pnlUst.RowCount = 3;
            pnlUst.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 22F));
            pnlUst.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 100F));
            pnlUst.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 10F));
            pnlUst.SetColumnSpan(prgIlerleme, 5);
            pnlUst.SetRowSpan(lblDurum, 2);
            pnlUst.Size = new System.Drawing.Size(1280, 104);
            pnlUst.TabIndex = 1;
            // 
            // lblDurum
            // 
            lblDurum.BackColor = System.Drawing.Color.FromArgb(75, 80, 92);
            lblDurum.Dock = System.Windows.Forms.DockStyle.Fill;
            lblDurum.Font = new System.Drawing.Font("Segoe UI", 14F, System.Drawing.FontStyle.Bold);
            lblDurum.ForeColor = System.Drawing.Color.White;
            lblDurum.Margin = new System.Windows.Forms.Padding(0, 0, 14, 6);
            lblDurum.Name = "lblDurum";
            lblDurum.Text = "KAPALI";
            lblDurum.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            // 
            // kapSimdi
            // 
            kapSimdi.Dock = System.Windows.Forms.DockStyle.Fill;
            kapSimdi.Font = new System.Drawing.Font("Segoe UI", 8.25F, System.Drawing.FontStyle.Bold);
            kapSimdi.ForeColor = System.Drawing.Color.FromArgb(150, 156, 168);
            kapSimdi.Name = "kapSimdi";
            kapSimdi.Text = "ŞİMDİ";
            kapSimdi.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            // 
            // kapSiradaki
            // 
            kapSiradaki.Dock = System.Windows.Forms.DockStyle.Fill;
            kapSiradaki.Font = new System.Drawing.Font("Segoe UI", 8.25F, System.Drawing.FontStyle.Bold);
            kapSiradaki.ForeColor = System.Drawing.Color.FromArgb(150, 156, 168);
            kapSiradaki.Name = "kapSiradaki";
            kapSiradaki.Text = "SIRADAKİ";
            kapSiradaki.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            // 
            // kapKalan
            // 
            kapKalan.Dock = System.Windows.Forms.DockStyle.Fill;
            kapKalan.Font = new System.Drawing.Font("Segoe UI", 8.25F, System.Drawing.FontStyle.Bold);
            kapKalan.ForeColor = System.Drawing.Color.FromArgb(150, 156, 168);
            kapKalan.Name = "kapKalan";
            kapKalan.Text = "KALAN";
            kapKalan.TextAlign = System.Drawing.ContentAlignment.MiddleRight;
            // 
            // kapSaat
            // 
            kapSaat.Dock = System.Windows.Forms.DockStyle.Fill;
            kapSaat.Font = new System.Drawing.Font("Segoe UI", 8.25F, System.Drawing.FontStyle.Bold);
            kapSaat.ForeColor = System.Drawing.Color.FromArgb(150, 156, 168);
            kapSaat.Name = "kapSaat";
            kapSaat.Text = "SAAT";
            kapSaat.TextAlign = System.Drawing.ContentAlignment.MiddleRight;
            // 
            // lblSimdi
            // 
            lblSimdi.AutoEllipsis = true;
            lblSimdi.Dock = System.Windows.Forms.DockStyle.Fill;
            lblSimdi.Font = new System.Drawing.Font("Segoe UI", 15F, System.Drawing.FontStyle.Bold);
            lblSimdi.ForeColor = System.Drawing.Color.White;
            lblSimdi.Name = "lblSimdi";
            lblSimdi.Text = "—";
            lblSimdi.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            // 
            // lblSiradaki
            // 
            lblSiradaki.AutoEllipsis = true;
            lblSiradaki.Dock = System.Windows.Forms.DockStyle.Fill;
            lblSiradaki.Font = new System.Drawing.Font("Segoe UI", 13F);
            lblSiradaki.ForeColor = System.Drawing.Color.FromArgb(232, 234, 238);
            lblSiradaki.Name = "lblSiradaki";
            lblSiradaki.Text = "—";
            lblSiradaki.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            // 
            // lblKalan
            // 
            lblKalan.AutoEllipsis = true;
            lblKalan.Dock = System.Windows.Forms.DockStyle.Fill;
            lblKalan.Font = new System.Drawing.Font("Consolas", 25F, System.Drawing.FontStyle.Bold);
            lblKalan.ForeColor = System.Drawing.Color.Gold;
            lblKalan.Name = "lblKalan";
            lblKalan.Text = "--:--.-";
            lblKalan.TextAlign = System.Drawing.ContentAlignment.MiddleRight;
            // 
            // lblSaat
            // 
            lblSaat.AutoEllipsis = true;
            lblSaat.Dock = System.Windows.Forms.DockStyle.Fill;
            lblSaat.Font = new System.Drawing.Font("Consolas", 18F);
            lblSaat.ForeColor = System.Drawing.Color.FromArgb(232, 234, 238);
            lblSaat.Name = "lblSaat";
            lblSaat.Text = "00:00:00";
            lblSaat.TextAlign = System.Drawing.ContentAlignment.MiddleRight;
            // 
            // prgIlerleme
            // 
            prgIlerleme.Dock = System.Windows.Forms.DockStyle.Fill;
            prgIlerleme.Margin = new System.Windows.Forms.Padding(0, 3, 0, 0);
            prgIlerleme.Maximum = 1000;
            prgIlerleme.Name = "prgIlerleme";
            prgIlerleme.Style = System.Windows.Forms.ProgressBarStyle.Continuous;
            // 
            // pnlDugmeler
            // 
            pnlDugmeler.AutoSize = true;
            pnlDugmeler.BackColor = System.Drawing.Color.FromArgb(40, 43, 50);
            pnlDugmeler.Controls.Add(btnBaslat);
            pnlDugmeler.Controls.Add(btnSonraki);
            pnlDugmeler.Controls.Add(btnSaatli);
            pnlDugmeler.Controls.Add(btnDurdur);
            pnlDugmeler.Controls.Add(btnProgramEkle);
            pnlDugmeler.Controls.Add(btnReklamEkle);
            pnlDugmeler.Controls.Add(btnTanitimEkle);
            pnlDugmeler.Controls.Add(btnCanliEkle);
            pnlDugmeler.Controls.Add(btnKusakEkle);
            pnlDugmeler.Controls.Add(btnYukari);
            pnlDugmeler.Controls.Add(btnAsagi);
            pnlDugmeler.Controls.Add(btnKopyala);
            pnlDugmeler.Controls.Add(btnSil);
            pnlDugmeler.Dock = System.Windows.Forms.DockStyle.Top;
            pnlDugmeler.Location = new System.Drawing.Point(0, 131);
            pnlDugmeler.Name = "pnlDugmeler";
            pnlDugmeler.Padding = new System.Windows.Forms.Padding(9, 6, 9, 6);
            pnlDugmeler.Size = new System.Drawing.Size(1280, 54);
            pnlDugmeler.TabIndex = 2;
            // 
            // btnBaslat
            // 
            btnBaslat.BackColor = System.Drawing.Color.FromArgb(34, 139, 84);
            btnBaslat.FlatAppearance.BorderSize = 0;
            btnBaslat.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            btnBaslat.ForeColor = System.Drawing.Color.White;
            btnBaslat.Name = "btnBaslat";
            btnBaslat.Size = new System.Drawing.Size(105, 36);
            btnBaslat.TabIndex = 0;
            btnBaslat.Text = "▶ BAŞLAT";
            btnBaslat.UseVisualStyleBackColor = false;
            btnBaslat.Click += btnBaslat_Click;
            // 
            // btnSonraki
            // 
            btnSonraki.BackColor = System.Drawing.Color.FromArgb(52, 116, 176);
            btnSonraki.FlatAppearance.BorderSize = 0;
            btnSonraki.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            btnSonraki.ForeColor = System.Drawing.Color.White;
            btnSonraki.Name = "btnSonraki";
            btnSonraki.Size = new System.Drawing.Size(140, 36);
            btnSonraki.TabIndex = 1;
            btnSonraki.Text = "⏭ SONRAKİ";
            btnSonraki.UseVisualStyleBackColor = false;
            btnSonraki.Click += btnSonraki_Click;
            // 
            // btnSaatli
            // 
            btnSaatli.BackColor = System.Drawing.Color.FromArgb(150, 105, 25);
            btnSaatli.FlatAppearance.BorderSize = 0;
            btnSaatli.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            btnSaatli.ForeColor = System.Drawing.Color.White;
            btnSaatli.Name = "btnSaatli";
            btnSaatli.Size = new System.Drawing.Size(138, 36);
            btnSaatli.TabIndex = 2;
            btnSaatli.Text = "⏱ SAATLİ BAŞLAT";
            btnSaatli.UseVisualStyleBackColor = false;
            btnSaatli.Click += btnSaatli_Click;
            // 
            // btnDurdur
            // 
            btnDurdur.BackColor = System.Drawing.Color.FromArgb(176, 42, 48);
            btnDurdur.FlatAppearance.BorderSize = 0;
            btnDurdur.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            btnDurdur.ForeColor = System.Drawing.Color.White;
            btnDurdur.Name = "btnDurdur";
            btnDurdur.Size = new System.Drawing.Size(105, 36);
            btnDurdur.TabIndex = 3;
            btnDurdur.Text = "■ DURDUR";
            btnDurdur.UseVisualStyleBackColor = false;
            btnDurdur.Click += btnDurdur_Click;
            // 
            // btnProgramEkle
            // 
            btnProgramEkle.Margin = new System.Windows.Forms.Padding(14, 3, 3, 3);
            btnProgramEkle.BackColor = System.Drawing.Color.FromArgb(62, 67, 78);
            btnProgramEkle.FlatAppearance.BorderSize = 0;
            btnProgramEkle.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            btnProgramEkle.ForeColor = System.Drawing.Color.White;
            btnProgramEkle.Name = "btnProgramEkle";
            btnProgramEkle.Size = new System.Drawing.Size(82, 36);
            btnProgramEkle.TabIndex = 4;
            btnProgramEkle.Text = "+ Program";
            btnProgramEkle.UseVisualStyleBackColor = false;
            btnProgramEkle.Click += btnProgramEkle_Click;
            // 
            // btnReklamEkle
            // 
            btnReklamEkle.BackColor = System.Drawing.Color.FromArgb(62, 67, 78);
            btnReklamEkle.FlatAppearance.BorderSize = 0;
            btnReklamEkle.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            btnReklamEkle.ForeColor = System.Drawing.Color.White;
            btnReklamEkle.Name = "btnReklamEkle";
            btnReklamEkle.Size = new System.Drawing.Size(78, 36);
            btnReklamEkle.TabIndex = 5;
            btnReklamEkle.Text = "+ Reklam";
            btnReklamEkle.UseVisualStyleBackColor = false;
            btnReklamEkle.Click += btnReklamEkle_Click;
            // 
            // btnTanitimEkle
            // 
            btnTanitimEkle.BackColor = System.Drawing.Color.FromArgb(62, 67, 78);
            btnTanitimEkle.FlatAppearance.BorderSize = 0;
            btnTanitimEkle.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            btnTanitimEkle.ForeColor = System.Drawing.Color.White;
            btnTanitimEkle.Name = "btnTanitimEkle";
            btnTanitimEkle.Size = new System.Drawing.Size(80, 36);
            btnTanitimEkle.TabIndex = 6;
            btnTanitimEkle.Text = "+ Tanıtım";
            btnTanitimEkle.UseVisualStyleBackColor = false;
            btnTanitimEkle.Click += btnTanitimEkle_Click;
            // 
            // btnCanliEkle
            // 
            btnCanliEkle.BackColor = System.Drawing.Color.FromArgb(62, 67, 78);
            btnCanliEkle.FlatAppearance.BorderSize = 0;
            btnCanliEkle.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            btnCanliEkle.ForeColor = System.Drawing.Color.White;
            btnCanliEkle.Name = "btnCanliEkle";
            btnCanliEkle.Size = new System.Drawing.Size(68, 36);
            btnCanliEkle.TabIndex = 7;
            btnCanliEkle.Text = "+ Canlı";
            btnCanliEkle.UseVisualStyleBackColor = false;
            btnCanliEkle.Click += btnCanliEkle_Click;
            // 
            // btnKusakEkle
            // 
            btnKusakEkle.BackColor = System.Drawing.Color.FromArgb(62, 67, 78);
            btnKusakEkle.FlatAppearance.BorderSize = 0;
            btnKusakEkle.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            btnKusakEkle.ForeColor = System.Drawing.Color.White;
            btnKusakEkle.Name = "btnKusakEkle";
            btnKusakEkle.Size = new System.Drawing.Size(72, 36);
            btnKusakEkle.TabIndex = 8;
            btnKusakEkle.Text = "+ Kuşak";
            btnKusakEkle.UseVisualStyleBackColor = false;
            btnKusakEkle.Click += btnKusakEkle_Click;
            // 
            // btnYukari
            // 
            btnYukari.Margin = new System.Windows.Forms.Padding(14, 3, 3, 3);
            btnYukari.BackColor = System.Drawing.Color.FromArgb(62, 67, 78);
            btnYukari.FlatAppearance.BorderSize = 0;
            btnYukari.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            btnYukari.ForeColor = System.Drawing.Color.White;
            btnYukari.Name = "btnYukari";
            btnYukari.Size = new System.Drawing.Size(36, 36);
            btnYukari.TabIndex = 9;
            btnYukari.Text = "▲";
            btnYukari.UseVisualStyleBackColor = false;
            btnYukari.Click += btnYukari_Click;
            // 
            // btnAsagi
            // 
            btnAsagi.BackColor = System.Drawing.Color.FromArgb(62, 67, 78);
            btnAsagi.FlatAppearance.BorderSize = 0;
            btnAsagi.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            btnAsagi.ForeColor = System.Drawing.Color.White;
            btnAsagi.Name = "btnAsagi";
            btnAsagi.Size = new System.Drawing.Size(36, 36);
            btnAsagi.TabIndex = 10;
            btnAsagi.Text = "▼";
            btnAsagi.UseVisualStyleBackColor = false;
            btnAsagi.Click += btnAsagi_Click;
            // 
            // btnKopyala
            // 
            btnKopyala.BackColor = System.Drawing.Color.FromArgb(62, 67, 78);
            btnKopyala.FlatAppearance.BorderSize = 0;
            btnKopyala.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            btnKopyala.ForeColor = System.Drawing.Color.White;
            btnKopyala.Name = "btnKopyala";
            btnKopyala.Size = new System.Drawing.Size(72, 36);
            btnKopyala.TabIndex = 11;
            btnKopyala.Text = "Kopyala";
            btnKopyala.UseVisualStyleBackColor = false;
            btnKopyala.Click += btnKopyala_Click;
            // 
            // btnSil
            // 
            btnSil.BackColor = System.Drawing.Color.FromArgb(62, 67, 78);
            btnSil.FlatAppearance.BorderSize = 0;
            btnSil.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            btnSil.ForeColor = System.Drawing.Color.White;
            btnSil.Name = "btnSil";
            btnSil.Size = new System.Drawing.Size(44, 36);
            btnSil.TabIndex = 12;
            btnSil.Text = "Sil";
            btnSil.UseVisualStyleBackColor = false;
            btnSil.Click += btnSil_Click;
            // 
            // pnlGun
            // 
            pnlGun.AutoSize = true;
            pnlGun.BackColor = System.Drawing.Color.FromArgb(22, 24, 28);
            pnlGun.Controls.Add(btnGunOnceki);
            pnlGun.Controls.Add(dtpGun);
            pnlGun.Controls.Add(btnGunSonraki);
            pnlGun.Controls.Add(btnBugun);
            pnlGun.Controls.Add(btnYarin);
            pnlGun.Controls.Add(lblGun);
            pnlGun.Dock = System.Windows.Forms.DockStyle.Top;
            pnlGun.Location = new System.Drawing.Point(0, 185);
            pnlGun.Name = "pnlGun";
            pnlGun.Padding = new System.Windows.Forms.Padding(9, 4, 9, 4);
            pnlGun.Size = new System.Drawing.Size(1280, 42);
            pnlGun.TabIndex = 3;
            pnlGun.WrapContents = false;
            // 
            // btnGunOnceki
            // 
            btnGunOnceki.BackColor = System.Drawing.Color.FromArgb(62, 67, 78);
            btnGunOnceki.FlatAppearance.BorderSize = 0;
            btnGunOnceki.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            btnGunOnceki.ForeColor = System.Drawing.Color.White;
            btnGunOnceki.Name = "btnGunOnceki";
            btnGunOnceki.Size = new System.Drawing.Size(34, 28);
            btnGunOnceki.TabIndex = 0;
            btnGunOnceki.Text = "◀";
            btnGunOnceki.UseVisualStyleBackColor = false;
            btnGunOnceki.Click += btnGunOnceki_Click;
            // 
            // btnGunSonraki
            // 
            btnGunSonraki.BackColor = System.Drawing.Color.FromArgb(62, 67, 78);
            btnGunSonraki.FlatAppearance.BorderSize = 0;
            btnGunSonraki.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            btnGunSonraki.ForeColor = System.Drawing.Color.White;
            btnGunSonraki.Name = "btnGunSonraki";
            btnGunSonraki.Size = new System.Drawing.Size(34, 28);
            btnGunSonraki.TabIndex = 1;
            btnGunSonraki.Text = "▶";
            btnGunSonraki.UseVisualStyleBackColor = false;
            btnGunSonraki.Click += btnGunSonraki_Click;
            // 
            // btnBugun
            // 
            btnBugun.BackColor = System.Drawing.Color.FromArgb(62, 67, 78);
            btnBugun.FlatAppearance.BorderSize = 0;
            btnBugun.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            btnBugun.ForeColor = System.Drawing.Color.White;
            btnBugun.Name = "btnBugun";
            btnBugun.Size = new System.Drawing.Size(70, 28);
            btnBugun.TabIndex = 2;
            btnBugun.Text = "Bugün";
            btnBugun.UseVisualStyleBackColor = false;
            btnBugun.Click += btnBugun_Click;
            // 
            // btnYarin
            // 
            btnYarin.BackColor = System.Drawing.Color.FromArgb(62, 67, 78);
            btnYarin.FlatAppearance.BorderSize = 0;
            btnYarin.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            btnYarin.ForeColor = System.Drawing.Color.White;
            btnYarin.Name = "btnYarin";
            btnYarin.Size = new System.Drawing.Size(70, 28);
            btnYarin.TabIndex = 3;
            btnYarin.Text = "Yarın";
            btnYarin.UseVisualStyleBackColor = false;
            btnYarin.Click += btnYarin_Click;
            // 
            // dtpGun
            // 
            dtpGun.CustomFormat = "dd.MM.yyyy";
            dtpGun.Format = System.Windows.Forms.DateTimePickerFormat.Custom;
            dtpGun.Location = new System.Drawing.Point(50, 9);
            dtpGun.Margin = new System.Windows.Forms.Padding(3, 5, 3, 3);
            dtpGun.Name = "dtpGun";
            dtpGun.Size = new System.Drawing.Size(120, 25);
            dtpGun.TabIndex = 4;
            dtpGun.ValueChanged += dtpGun_ValueChanged;
            // 
            // lblGun
            // 
            lblGun.AutoSize = true;
            lblGun.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Bold);
            lblGun.ForeColor = System.Drawing.Color.FromArgb(150, 156, 168);
            lblGun.Margin = new System.Windows.Forms.Padding(14, 8, 3, 3);
            lblGun.Name = "lblGun";
            lblGun.Text = "—";
            // 
            // cmsSatir
            // 
            cmsSatir.Items.AddRange(new System.Windows.Forms.ToolStripItem[] { smiKusakYap, smiKusakYukari, smiKusakAsagi, smiKusakKopyala, smiKusakDagit, smiKusakSil, smiAyrac, smiCanliBitir });
            cmsSatir.Name = "cmsSatir";
            cmsSatir.Opening += cmsSatir_Opening;
            // 
            // smiKusakYap
            // 
            smiKusakYap.Name = "smiKusakYap";
            smiKusakYap.Text = "Bitişik reklamları kuşak yap";
            smiKusakYap.Click += smiKusakYap_Click;
            // 
            // smiKusakYukari
            // 
            smiKusakYukari.Name = "smiKusakYukari";
            smiKusakYukari.Text = "Kuşağı yukarı taşı";
            smiKusakYukari.Click += smiKusakYukari_Click;
            // 
            // smiKusakAsagi
            // 
            smiKusakAsagi.Name = "smiKusakAsagi";
            smiKusakAsagi.Text = "Kuşağı aşağı taşı";
            smiKusakAsagi.Click += smiKusakAsagi_Click;
            // 
            // smiKusakKopyala
            // 
            smiKusakKopyala.Name = "smiKusakKopyala";
            smiKusakKopyala.Text = "Kuşağı kopyala";
            smiKusakKopyala.Click += smiKusakKopyala_Click;
            // 
            // smiKusakDagit
            // 
            smiKusakDagit.Name = "smiKusakDagit";
            smiKusakDagit.Text = "Kuşağı dağıt";
            smiKusakDagit.Click += smiKusakDagit_Click;
            // 
            // smiKusakSil
            // 
            smiKusakSil.Name = "smiKusakSil";
            smiKusakSil.Text = "Kuşağı sil";
            smiKusakSil.Click += smiKusakSil_Click;
            // 
            // smiAyrac
            // 
            smiAyrac.Name = "smiAyrac";
            // 
            // smiCanliBitir
            // 
            smiCanliBitir.Name = "smiCanliBitir";
            smiCanliBitir.Text = "Canlı: süre dolunca kendiliğinden bitsin";
            smiCanliBitir.Click += smiCanliBitir_Click;
            // 
            // tablo
            // 
            tablo.AllowDrop = true;
            tablo.AllowUserToAddRows = false;
            tablo.AllowUserToDeleteRows = false;
            tablo.AllowUserToResizeRows = false;
            tablo.BackgroundColor = System.Drawing.Color.FromArgb(30, 32, 37);
            tablo.BorderStyle = System.Windows.Forms.BorderStyle.None;
            tablo.CellBorderStyle = System.Windows.Forms.DataGridViewCellBorderStyle.SingleHorizontal;
            tablo.ColumnHeadersBorderStyle = System.Windows.Forms.DataGridViewHeaderBorderStyle.Single;
            stilBaslik.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleLeft;
            stilBaslik.BackColor = System.Drawing.Color.FromArgb(22, 24, 28);
            stilBaslik.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold);
            stilBaslik.ForeColor = System.Drawing.Color.FromArgb(150, 156, 168);
            stilBaslik.SelectionBackColor = System.Drawing.Color.FromArgb(22, 24, 28);
            stilBaslik.SelectionForeColor = System.Drawing.Color.FromArgb(150, 156, 168);
            stilBaslik.WrapMode = System.Windows.Forms.DataGridViewTriState.False;
            tablo.ColumnHeadersDefaultCellStyle = stilBaslik;
            tablo.ContextMenuStrip = cmsSatir;
            tablo.ColumnHeadersHeight = 32;
            tablo.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.DisableResizing;
            tablo.Columns.AddRange(new System.Windows.Forms.DataGridViewColumn[] { colNo, colSaat, colGiris, colFark, colTur, colKusak, colBaslik, colSure, colUyari });
            stilHucre.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleLeft;
            stilHucre.BackColor = System.Drawing.Color.FromArgb(30, 32, 37);
            stilHucre.Font = new System.Drawing.Font("Segoe UI", 10F);
            stilHucre.ForeColor = System.Drawing.Color.FromArgb(232, 234, 238);
            stilHucre.SelectionBackColor = System.Drawing.Color.FromArgb(58, 78, 112);
            stilHucre.SelectionForeColor = System.Drawing.Color.White;
            stilHucre.WrapMode = System.Windows.Forms.DataGridViewTriState.False;
            tablo.DefaultCellStyle = stilHucre;
            tablo.Dock = System.Windows.Forms.DockStyle.Fill;
            tablo.EnableHeadersVisualStyles = false;
            tablo.GridColor = System.Drawing.Color.FromArgb(55, 59, 68);
            tablo.Location = new System.Drawing.Point(0, 227);
            tablo.MultiSelect = false;
            tablo.Name = "tablo";
            tablo.RowHeadersVisible = false;
            tablo.RowTemplate.Height = 30;
            tablo.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect;
            tablo.Size = new System.Drawing.Size(990, 393);
            tablo.TabIndex = 3;
            tablo.CellBeginEdit += tablo_CellBeginEdit;
            tablo.CellFormatting += tablo_CellFormatting;
            tablo.CellParsing += tablo_CellParsing;
            tablo.CellValueChanged += tablo_CellValueChanged;
            tablo.CurrentCellDirtyStateChanged += tablo_CurrentCellDirtyStateChanged;
            tablo.DataError += tablo_DataError;
            tablo.CurrentCellChanged += tablo_CurrentCellChanged;
            tablo.MouseDown += tablo_MouseDown;
            tablo.MouseMove += tablo_MouseMove;
            tablo.DragOver += tablo_DragOver;
            tablo.DragDrop += tablo_DragDrop;
            // 
            // colNo
            // 
            colNo.ReadOnly = true;
            colNo.HeaderText = "";
            colNo.Name = "colNo";
            colNo.Resizable = System.Windows.Forms.DataGridViewTriState.False;
            colNo.SortMode = System.Windows.Forms.DataGridViewColumnSortMode.NotSortable;
            colNo.Width = 40;
            // 
            // colSaat
            // 
            colSaat.DataPropertyName = "Saat";
            colSaat.HeaderText = "Sabit saat";
            colSaat.Name = "colSaat";
            colSaat.SortMode = System.Windows.Forms.DataGridViewColumnSortMode.NotSortable;
            colSaat.Width = 82;
            // 
            // colGiris
            // 
            colGiris.ReadOnly = true;
            colGiris.HeaderText = "Giriş";
            colGiris.Name = "colGiris";
            colGiris.SortMode = System.Windows.Forms.DataGridViewColumnSortMode.NotSortable;
            colGiris.Width = 75;
            // 
            // colFark
            // 
            colFark.ReadOnly = true;
            colFark.HeaderText = "Fark";
            colFark.Name = "colFark";
            colFark.SortMode = System.Windows.Forms.DataGridViewColumnSortMode.NotSortable;
            colFark.Width = 82;
            // 
            // colTur
            // 
            colTur.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            colTur.DataPropertyName = "Tur";
            colTur.HeaderText = "Tür";
            colTur.Name = "colTur";
            colTur.SortMode = System.Windows.Forms.DataGridViewColumnSortMode.NotSortable;
            colTur.Width = 92;
            // 
            // colKusak
            // 
            colKusak.ReadOnly = true;
            colKusak.HeaderText = "Kuşak";
            colKusak.Name = "colKusak";
            colKusak.SortMode = System.Windows.Forms.DataGridViewColumnSortMode.NotSortable;
            colKusak.Width = 125;
            // 
            // colBaslik
            // 
            colBaslik.AutoSizeMode = System.Windows.Forms.DataGridViewAutoSizeColumnMode.Fill;
            colBaslik.MinimumWidth = 140;
            colBaslik.DataPropertyName = "Baslik";
            colBaslik.HeaderText = "Başlık";
            colBaslik.Name = "colBaslik";
            colBaslik.SortMode = System.Windows.Forms.DataGridViewColumnSortMode.NotSortable;
            // 
            // colSure
            // 
            colSure.DataPropertyName = "Sure";
            colSure.HeaderText = "Süre";
            colSure.Name = "colSure";
            colSure.SortMode = System.Windows.Forms.DataGridViewColumnSortMode.NotSortable;
            colSure.Width = 72;
            // 
            // colUyari
            // 
            colUyari.ReadOnly = true;
            colUyari.DataPropertyName = "Sorun";
            colUyari.HeaderText = "Uyarı";
            colUyari.Name = "colUyari";
            colUyari.SortMode = System.Windows.Forms.DataGridViewColumnSortMode.NotSortable;
            colUyari.Width = 140;
            // 
            // pnlSag
            // 
            pnlSag.AutoScroll = true;
            pnlSag.BackColor = System.Drawing.Color.FromArgb(40, 43, 50);
            pnlSag.Controls.Add(kapOnizleme);
            pnlSag.Controls.Add(picOnizleme);
            pnlSag.Controls.Add(lblSecili);
            pnlSag.Controls.Add(kapYedek);
            pnlSag.Controls.Add(lblYedek);
            pnlSag.Controls.Add(btnYedekSec);
            pnlSag.Controls.Add(btnYedekSil);
            pnlSag.Controls.Add(kapSecenek);
            pnlSag.Controls.Add(chkOtomatik);
            pnlSag.Controls.Add(chkBasaDon);
            pnlSag.Controls.Add(chkSaatindeKes);
            pnlSag.Controls.Add(kapOzet);
            pnlSag.Controls.Add(lblOzet);
            pnlSag.Dock = System.Windows.Forms.DockStyle.Right;
            pnlSag.Location = new System.Drawing.Point(990, 185);
            pnlSag.Name = "pnlSag";
            pnlSag.Size = new System.Drawing.Size(290, 393);
            pnlSag.TabIndex = 4;
            // 
            // kapOnizleme
            // 
            kapOnizleme.Font = new System.Drawing.Font("Segoe UI", 8.25F, System.Drawing.FontStyle.Bold);
            kapOnizleme.ForeColor = System.Drawing.Color.FromArgb(150, 156, 168);
            kapOnizleme.Location = new System.Drawing.Point(12, 8);
            kapOnizleme.Name = "kapOnizleme";
            kapOnizleme.Size = new System.Drawing.Size(250, 18);
            kapOnizleme.Text = "SEÇİLİ SATIR";
            // 
            // picOnizleme
            // 
            picOnizleme.BackColor = System.Drawing.Color.Black;
            picOnizleme.Location = new System.Drawing.Point(12, 28);
            picOnizleme.Name = "picOnizleme";
            picOnizleme.Size = new System.Drawing.Size(256, 144);
            picOnizleme.SizeMode = System.Windows.Forms.PictureBoxSizeMode.StretchImage;
            picOnizleme.TabStop = false;
            // 
            // lblSecili
            // 
            lblSecili.AutoEllipsis = true;
            lblSecili.ForeColor = System.Drawing.Color.FromArgb(232, 234, 238);
            lblSecili.Location = new System.Drawing.Point(12, 176);
            lblSecili.Name = "lblSecili";
            lblSecili.Size = new System.Drawing.Size(256, 20);
            lblSecili.Text = "—";
            // 
            // kapYedek
            // 
            kapYedek.Font = new System.Drawing.Font("Segoe UI", 8.25F, System.Drawing.FontStyle.Bold);
            kapYedek.ForeColor = System.Drawing.Color.FromArgb(150, 156, 168);
            kapYedek.Location = new System.Drawing.Point(12, 204);
            kapYedek.Name = "kapYedek";
            kapYedek.Size = new System.Drawing.Size(250, 18);
            kapYedek.Text = "YEDEK VİDEO";
            // 
            // lblYedek
            // 
            lblYedek.AutoEllipsis = true;
            lblYedek.ForeColor = System.Drawing.Color.FromArgb(232, 234, 238);
            lblYedek.Location = new System.Drawing.Point(12, 222);
            lblYedek.Name = "lblYedek";
            lblYedek.Size = new System.Drawing.Size(256, 38);
            lblYedek.Text = "Seçilmedi: boşlukta ekran siyah kalır";
            // 
            // btnYedekSec
            // 
            btnYedekSec.Location = new System.Drawing.Point(12, 264);
            btnYedekSec.BackColor = System.Drawing.Color.FromArgb(62, 67, 78);
            btnYedekSec.FlatAppearance.BorderSize = 0;
            btnYedekSec.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            btnYedekSec.ForeColor = System.Drawing.Color.White;
            btnYedekSec.Name = "btnYedekSec";
            btnYedekSec.Size = new System.Drawing.Size(168, 28);
            btnYedekSec.TabIndex = 0;
            btnYedekSec.Text = "Seçili satırı yedek yap";
            btnYedekSec.UseVisualStyleBackColor = false;
            btnYedekSec.Click += btnYedekSec_Click;
            // 
            // btnYedekSil
            // 
            btnYedekSil.Location = new System.Drawing.Point(188, 264);
            btnYedekSil.BackColor = System.Drawing.Color.FromArgb(62, 67, 78);
            btnYedekSil.FlatAppearance.BorderSize = 0;
            btnYedekSil.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            btnYedekSil.ForeColor = System.Drawing.Color.White;
            btnYedekSil.Name = "btnYedekSil";
            btnYedekSil.Size = new System.Drawing.Size(80, 28);
            btnYedekSil.TabIndex = 1;
            btnYedekSil.Text = "Kaldır";
            btnYedekSil.UseVisualStyleBackColor = false;
            btnYedekSil.Click += btnYedekSil_Click;
            // 
            // kapSecenek
            // 
            kapSecenek.Font = new System.Drawing.Font("Segoe UI", 8.25F, System.Drawing.FontStyle.Bold);
            kapSecenek.ForeColor = System.Drawing.Color.FromArgb(150, 156, 168);
            kapSecenek.Location = new System.Drawing.Point(12, 304);
            kapSecenek.Name = "kapSecenek";
            kapSecenek.Size = new System.Drawing.Size(250, 18);
            kapSecenek.Text = "SEÇENEKLER";
            // 
            // chkOtomatik
            // 
            chkOtomatik.AutoSize = true;
            chkOtomatik.ForeColor = System.Drawing.Color.FromArgb(232, 234, 238);
            chkOtomatik.Location = new System.Drawing.Point(12, 324);
            chkOtomatik.Name = "chkOtomatik";
            chkOtomatik.Size = new System.Drawing.Size(220, 23);
            chkOtomatik.TabIndex = 2;
            chkOtomatik.Text = "Saati gelince kendiliğinden başlat";
            chkOtomatik.UseVisualStyleBackColor = true;
            chkOtomatik.CheckedChanged += chkOtomatik_CheckedChanged;
            // 
            // chkBasaDon
            // 
            chkBasaDon.AutoSize = true;
            chkBasaDon.ForeColor = System.Drawing.Color.FromArgb(232, 234, 238);
            chkBasaDon.Location = new System.Drawing.Point(12, 350);
            chkBasaDon.Name = "chkBasaDon";
            chkBasaDon.Size = new System.Drawing.Size(220, 23);
            chkBasaDon.TabIndex = 3;
            chkBasaDon.Text = "Liste bitince başa dön";
            chkBasaDon.UseVisualStyleBackColor = true;
            chkBasaDon.CheckedChanged += chkBasaDon_CheckedChanged;
            // 
            // chkSaatindeKes
            // 
            chkSaatindeKes.AutoSize = true;
            chkSaatindeKes.ForeColor = System.Drawing.Color.FromArgb(232, 234, 238);
            chkSaatindeKes.Location = new System.Drawing.Point(12, 376);
            chkSaatindeKes.Name = "chkSaatindeKes";
            chkSaatindeKes.Size = new System.Drawing.Size(220, 23);
            chkSaatindeKes.TabIndex = 4;
            chkSaatindeKes.Text = "Sabit saat gelince öncekini kes";
            chkSaatindeKes.UseVisualStyleBackColor = true;
            chkSaatindeKes.CheckedChanged += chkSaatindeKes_CheckedChanged;
            // 
            // kapOzet
            // 
            kapOzet.Font = new System.Drawing.Font("Segoe UI", 8.25F, System.Drawing.FontStyle.Bold);
            kapOzet.ForeColor = System.Drawing.Color.FromArgb(150, 156, 168);
            kapOzet.Location = new System.Drawing.Point(12, 412);
            kapOzet.Name = "kapOzet";
            kapOzet.Size = new System.Drawing.Size(250, 18);
            kapOzet.Text = "AKIŞ ÖZETİ";
            // 
            // lblOzet
            // 
            lblOzet.AutoEllipsis = true;
            lblOzet.ForeColor = System.Drawing.Color.FromArgb(232, 234, 238);
            lblOzet.Location = new System.Drawing.Point(12, 432);
            lblOzet.Name = "lblOzet";
            lblOzet.Size = new System.Drawing.Size(256, 100);
            lblOzet.Text = "—";
            // 
            // lstKayit
            // 
            lstKayit.BackColor = System.Drawing.Color.FromArgb(22, 24, 28);
            lstKayit.BorderStyle = System.Windows.Forms.BorderStyle.None;
            lstKayit.Dock = System.Windows.Forms.DockStyle.Bottom;
            lstKayit.ForeColor = System.Drawing.Color.FromArgb(232, 234, 238);
            lstKayit.FormattingEnabled = true;
            lstKayit.IntegralHeight = false;
            lstKayit.Location = new System.Drawing.Point(0, 578);
            lstKayit.Name = "lstKayit";
            lstKayit.Size = new System.Drawing.Size(1280, 120);
            lstKayit.TabIndex = 5;
            // 
            // sstAlt
            // 
            sstAlt.BackColor = System.Drawing.Color.FromArgb(22, 24, 28);
            sstAlt.ForeColor = System.Drawing.Color.FromArgb(232, 234, 238);
            sstAlt.Items.AddRange(new System.Windows.Forms.ToolStripItem[] { sslViz, sslDosya, sslIpucu });
            sstAlt.Location = new System.Drawing.Point(0, 698);
            sstAlt.Name = "sstAlt";
            sstAlt.Size = new System.Drawing.Size(1280, 22);
            sstAlt.SizingGrip = false;
            sstAlt.TabIndex = 6;
            // 
            // sslViz
            // 
            sslViz.Name = "sslViz";
            sslViz.Text = "● Viz aranıyor";
            // 
            // sslDosya
            // 
            sslDosya.Name = "sslDosya";
            sslDosya.Spring = true;
            sslDosya.Text = "—";
            // 
            // sslIpucu
            // 
            sslIpucu.ForeColor = System.Drawing.Color.FromArgb(150, 156, 168);
            sslIpucu.Name = "sslIpucu";
            sslIpucu.Text = "F5 başlat   F6 sonraki   F7 saatli   F8 durdur   Sağ tık: kuşak / canlı";
            // 
            // tmrEkran
            // 
            tmrEkran.Interval = 100;
            tmrEkran.Tick += tmrEkran_Tick;
            // 
            // ipucu
            // 
            ipucu.SetToolTip(btnBaslat, "Seçili satırı hemen yayına verir (F5)");
            ipucu.SetToolTip(btnSonraki, "Sıradaki satıra geçer, canlı yayını bitirir (F6)");
            ipucu.SetToolTip(btnSaatli, "Beklemeyi şimdi başlatır: saati gelene kadar ekranda yedek video döner (F7)");
            ipucu.SetToolTip(btnDurdur, "Yayını durdurur, ekranı boşaltır (F8)");
            ipucu.SetToolTip(btnProgramEkle, "Program videosu ekler");
            ipucu.SetToolTip(btnReklamEkle, "Reklam videosu ekler");
            ipucu.SetToolTip(btnTanitimEkle, "Tanıtım videosu ekler");
            ipucu.SetToolTip(btnCanliEkle, "Canlı yayın satırı ekler; sen bitirene kadar sürer");
            ipucu.SetToolTip(btnKusakEkle, "Seçeceğin reklamları tek kuşak olarak ekler");
            ipucu.SetToolTip(btnYukari, "Satırı yukarı taşır (Alt+Yukarı)");
            ipucu.SetToolTip(btnAsagi, "Satırı aşağı taşır (Alt+Aşağı)");
            ipucu.SetToolTip(btnKopyala, "Satırın kopyasını altına ekler (Ctrl+D)");
            ipucu.SetToolTip(btnSil, "Satırı siler (Delete)");
            // 
            // AnaForm
            // 
            AutoScaleDimensions = new System.Drawing.SizeF(96F, 96F);
            AutoScaleMode = System.Windows.Forms.AutoScaleMode.Dpi;
            BackColor = System.Drawing.Color.FromArgb(30, 32, 37);
            ClientSize = new System.Drawing.Size(1280, 912);
            Controls.Add(tablo);
            Controls.Add(pnlSag);
            Controls.Add(lstKayit);
            Controls.Add(pnlGun);
            Controls.Add(pnlDugmeler);
            Controls.Add(pnlUst);
            Controls.Add(sstAlt);
            Controls.Add(mnuAna);
            Font = new System.Drawing.Font("Segoe UI", 10F);
            KeyPreview = true;
            MainMenuStrip = mnuAna;
            MinimumSize = new System.Drawing.Size(1080, 640);
            Name = "AnaForm";
            StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            Text = "Playout";
            FormClosing += AnaForm_FormClosing;
            Load += AnaForm_Load;
            mnuAna.ResumeLayout(false);
            mnuAna.PerformLayout();
            pnlUst.ResumeLayout(false);
            pnlUst.PerformLayout();
            pnlDugmeler.ResumeLayout(false);
            pnlDugmeler.PerformLayout();
            pnlGun.ResumeLayout(false);
            pnlGun.PerformLayout();
            cmsSatir.ResumeLayout(false);
            cmsSatir.PerformLayout();
            pnlSag.ResumeLayout(false);
            pnlSag.PerformLayout();
            sstAlt.ResumeLayout(false);
            sstAlt.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)tablo).EndInit();
            ((System.ComponentModel.ISupportInitialize)picOnizleme).EndInit();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private System.Windows.Forms.MenuStrip mnuAna;
        private System.Windows.Forms.ToolStripMenuItem mnuAkis;
        private System.Windows.Forms.ToolStripMenuItem mnuKaydet;
        private System.Windows.Forms.ToolStripMenuItem mnuGunKopyala;
        private System.Windows.Forms.ToolStripMenuItem mnuAc;
        private System.Windows.Forms.ToolStripMenuItem mnuFarkli;
        private System.Windows.Forms.ToolStripMenuItem mnuKlasor;
        private System.Windows.Forms.ToolStripSeparator mnuAyrac;
        private System.Windows.Forms.ToolStripMenuItem mnuKontrol;
        private System.Windows.Forms.ToolStripMenuItem mnuKayitlar;
        private System.Windows.Forms.ToolStripMenuItem mnuViz;
        private System.Windows.Forms.ToolStripMenuItem mnuSahneKur;
        private System.Windows.Forms.TableLayoutPanel pnlUst;
        private System.Windows.Forms.Label lblDurum;
        private System.Windows.Forms.Label kapSimdi;
        private System.Windows.Forms.Label kapSiradaki;
        private System.Windows.Forms.Label kapKalan;
        private System.Windows.Forms.Label kapSaat;
        private System.Windows.Forms.Label lblSimdi;
        private System.Windows.Forms.Label lblSiradaki;
        private System.Windows.Forms.Label lblKalan;
        private System.Windows.Forms.Label lblSaat;
        private System.Windows.Forms.ProgressBar prgIlerleme;
        private System.Windows.Forms.FlowLayoutPanel pnlDugmeler;
        private System.Windows.Forms.Button btnBaslat;
        private System.Windows.Forms.Button btnSonraki;
        private System.Windows.Forms.Button btnSaatli;
        private System.Windows.Forms.Button btnDurdur;
        private System.Windows.Forms.Button btnProgramEkle;
        private System.Windows.Forms.Button btnReklamEkle;
        private System.Windows.Forms.Button btnTanitimEkle;
        private System.Windows.Forms.Button btnCanliEkle;
        private System.Windows.Forms.Button btnKusakEkle;
        private System.Windows.Forms.Button btnYukari;
        private System.Windows.Forms.Button btnAsagi;
        private System.Windows.Forms.Button btnKopyala;
        private System.Windows.Forms.Button btnSil;
        private System.Windows.Forms.FlowLayoutPanel pnlGun;
        private System.Windows.Forms.Button btnGunOnceki;
        private System.Windows.Forms.Button btnGunSonraki;
        private System.Windows.Forms.Button btnBugun;
        private System.Windows.Forms.Button btnYarin;
        private System.Windows.Forms.DateTimePicker dtpGun;
        private System.Windows.Forms.Label lblGun;
        private System.Windows.Forms.ContextMenuStrip cmsSatir;
        private System.Windows.Forms.ToolStripMenuItem smiKusakYap;
        private System.Windows.Forms.ToolStripMenuItem smiKusakYukari;
        private System.Windows.Forms.ToolStripMenuItem smiKusakAsagi;
        private System.Windows.Forms.ToolStripMenuItem smiKusakKopyala;
        private System.Windows.Forms.ToolStripMenuItem smiKusakDagit;
        private System.Windows.Forms.ToolStripMenuItem smiKusakSil;
        private System.Windows.Forms.ToolStripSeparator smiAyrac;
        private System.Windows.Forms.ToolStripMenuItem smiCanliBitir;
        private System.Windows.Forms.DataGridView tablo;
        private System.Windows.Forms.DataGridViewTextBoxColumn colNo;
        private System.Windows.Forms.DataGridViewTextBoxColumn colSaat;
        private System.Windows.Forms.DataGridViewTextBoxColumn colGiris;
        private System.Windows.Forms.DataGridViewTextBoxColumn colFark;
        private System.Windows.Forms.DataGridViewComboBoxColumn colTur;
        private System.Windows.Forms.DataGridViewTextBoxColumn colKusak;
        private System.Windows.Forms.DataGridViewTextBoxColumn colBaslik;
        private System.Windows.Forms.DataGridViewTextBoxColumn colSure;
        private System.Windows.Forms.DataGridViewTextBoxColumn colUyari;
        private System.Windows.Forms.Panel pnlSag;
        private System.Windows.Forms.Label kapOnizleme;
        private System.Windows.Forms.PictureBox picOnizleme;
        private System.Windows.Forms.Label lblSecili;
        private System.Windows.Forms.Label kapYedek;
        private System.Windows.Forms.Label lblYedek;
        private System.Windows.Forms.Button btnYedekSec;
        private System.Windows.Forms.Button btnYedekSil;
        private System.Windows.Forms.Label kapSecenek;
        private System.Windows.Forms.CheckBox chkOtomatik;
        private System.Windows.Forms.CheckBox chkBasaDon;
        private System.Windows.Forms.CheckBox chkSaatindeKes;
        private System.Windows.Forms.Label kapOzet;
        private System.Windows.Forms.Label lblOzet;
        private System.Windows.Forms.ListBox lstKayit;
        private System.Windows.Forms.StatusStrip sstAlt;
        private System.Windows.Forms.ToolStripStatusLabel sslViz;
        private System.Windows.Forms.ToolStripStatusLabel sslDosya;
        private System.Windows.Forms.ToolStripStatusLabel sslIpucu;
        private System.Windows.Forms.Timer tmrEkran;
        private System.Windows.Forms.ToolTip ipucu;
    }
}
