namespace VeterinerKlinigi
{
    partial class MuayeneForm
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
            tabIslemler = new TabControl();
            tabMuayeneler = new TabPage();
            textBox1 = new TextBox();
            txtMuayeneAra = new Label();
            btnMuayeneSayisi = new Button();
            btnMuayeneAra = new Button();
            btnMuayeneSil = new Button();
            btnMuayeneGuncelle = new Button();
            btnMuayeneEkle = new Button();
            txtMuayeneUcreti = new TextBox();
            txtKilo = new TextBox();
            txtSikayet = new TextBox();
            cmbRandevu = new ComboBox();
            cmbGirisTuru = new ComboBox();
            cmbVeteriner = new ComboBox();
            label18 = new Label();
            label17 = new Label();
            label16 = new Label();
            label15 = new Label();
            label14 = new Label();
            label13 = new Label();
            label12 = new Label();
            label11 = new Label();
            dtpMuayeneZamani = new DateTimePicker();
            txtTeshis = new TextBox();
            cmbHayvan = new ComboBox();
            label10 = new Label();
            dgvMuayeneler = new DataGridView();
            tabReceteler = new TabPage();
            btnRecetedenIlacSil = new Button();
            btnReceteyeIlacEkle = new Button();
            btnReceteSil = new Button();
            btnReceteEkle = new Button();
            txtKullanimAciklamasi = new TextBox();
            nudMiktar = new NumericUpDown();
            cmbIlac = new ComboBox();
            dtpReceteTarihi = new DateTimePicker();
            cmbMuayene = new ComboBox();
            label5 = new Label();
            label4 = new Label();
            lblIlac = new Label();
            label2 = new Label();
            label1 = new Label();
            dgvReceteDetaylari = new DataGridView();
            dgvReceteler = new DataGridView();
            tabIslemler.SuspendLayout();
            tabMuayeneler.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)dgvMuayeneler).BeginInit();
            tabReceteler.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)nudMiktar).BeginInit();
            ((System.ComponentModel.ISupportInitialize)dgvReceteDetaylari).BeginInit();
            ((System.ComponentModel.ISupportInitialize)dgvReceteler).BeginInit();
            SuspendLayout();
            // 
            // tabIslemler
            // 
            tabIslemler.Controls.Add(tabMuayeneler);
            tabIslemler.Controls.Add(tabReceteler);
            tabIslemler.Dock = DockStyle.Fill;
            tabIslemler.Location = new Point(0, 0);
            tabIslemler.Name = "tabIslemler";
            tabIslemler.SelectedIndex = 0;
            tabIslemler.Size = new Size(1082, 653);
            tabIslemler.TabIndex = 0;
            // 
            // tabMuayeneler
            // 
            tabMuayeneler.Controls.Add(textBox1);
            tabMuayeneler.Controls.Add(txtMuayeneAra);
            tabMuayeneler.Controls.Add(btnMuayeneSayisi);
            tabMuayeneler.Controls.Add(btnMuayeneAra);
            tabMuayeneler.Controls.Add(btnMuayeneSil);
            tabMuayeneler.Controls.Add(btnMuayeneGuncelle);
            tabMuayeneler.Controls.Add(btnMuayeneEkle);
            tabMuayeneler.Controls.Add(txtMuayeneUcreti);
            tabMuayeneler.Controls.Add(txtKilo);
            tabMuayeneler.Controls.Add(txtSikayet);
            tabMuayeneler.Controls.Add(cmbRandevu);
            tabMuayeneler.Controls.Add(cmbGirisTuru);
            tabMuayeneler.Controls.Add(cmbVeteriner);
            tabMuayeneler.Controls.Add(label18);
            tabMuayeneler.Controls.Add(label17);
            tabMuayeneler.Controls.Add(label16);
            tabMuayeneler.Controls.Add(label15);
            tabMuayeneler.Controls.Add(label14);
            tabMuayeneler.Controls.Add(label13);
            tabMuayeneler.Controls.Add(label12);
            tabMuayeneler.Controls.Add(label11);
            tabMuayeneler.Controls.Add(dtpMuayeneZamani);
            tabMuayeneler.Controls.Add(txtTeshis);
            tabMuayeneler.Controls.Add(cmbHayvan);
            tabMuayeneler.Controls.Add(label10);
            tabMuayeneler.Controls.Add(dgvMuayeneler);
            tabMuayeneler.Location = new Point(4, 29);
            tabMuayeneler.Name = "tabMuayeneler";
            tabMuayeneler.Padding = new Padding(3);
            tabMuayeneler.Size = new Size(1074, 620);
            tabMuayeneler.TabIndex = 0;
            tabMuayeneler.Text = "Muayeneler";
            tabMuayeneler.UseVisualStyleBackColor = true;
            // 
            // textBox1
            // 
            textBox1.Location = new Point(720, 478);
            textBox1.Name = "textBox1";
            textBox1.Size = new Size(250, 27);
            textBox1.TabIndex = 25;
            // 
            // txtMuayeneAra
            // 
            txtMuayeneAra.AutoSize = true;
            txtMuayeneAra.Location = new Point(550, 480);
            txtMuayeneAra.Name = "txtMuayeneAra";
            txtMuayeneAra.Size = new Size(132, 20);
            txtMuayeneAra.TabIndex = 24;
            txtMuayeneAra.Text = "Hayvan Adı ile Ara";
            // 
            // btnMuayeneSayisi
            // 
            btnMuayeneSayisi.BackColor = Color.Purple;
            btnMuayeneSayisi.Cursor = Cursors.Hand;
            btnMuayeneSayisi.FlatStyle = FlatStyle.Flat;
            btnMuayeneSayisi.Font = new Font("Segoe UI Semibold", 12F, FontStyle.Bold | FontStyle.Italic);
            btnMuayeneSayisi.ForeColor = Color.White;
            btnMuayeneSayisi.Location = new Point(844, 555);
            btnMuayeneSayisi.Name = "btnMuayeneSayisi";
            btnMuayeneSayisi.Size = new Size(180, 40);
            btnMuayeneSayisi.TabIndex = 23;
            btnMuayeneSayisi.Text = "Muayene Sayısı";
            btnMuayeneSayisi.UseVisualStyleBackColor = false;
            btnMuayeneSayisi.Click += btnMuayeneSayisi_Click;
            // 
            // btnMuayeneAra
            // 
            btnMuayeneAra.BackColor = Color.Purple;
            btnMuayeneAra.Cursor = Cursors.Hand;
            btnMuayeneAra.FlatStyle = FlatStyle.Flat;
            btnMuayeneAra.Font = new Font("Segoe UI Semibold", 12F, FontStyle.Bold | FontStyle.Italic);
            btnMuayeneAra.ForeColor = Color.White;
            btnMuayeneAra.Location = new Point(645, 555);
            btnMuayeneAra.Name = "btnMuayeneAra";
            btnMuayeneAra.Size = new Size(180, 40);
            btnMuayeneAra.TabIndex = 22;
            btnMuayeneAra.Text = "Ara";
            btnMuayeneAra.UseVisualStyleBackColor = false;
            btnMuayeneAra.Click += btnMuayeneAra_Click;
            // 
            // btnMuayeneSil
            // 
            btnMuayeneSil.BackColor = Color.Purple;
            btnMuayeneSil.Cursor = Cursors.Hand;
            btnMuayeneSil.FlatStyle = FlatStyle.Flat;
            btnMuayeneSil.Font = new Font("Segoe UI Semibold", 12F, FontStyle.Bold | FontStyle.Italic);
            btnMuayeneSil.ForeColor = Color.White;
            btnMuayeneSil.Location = new Point(445, 555);
            btnMuayeneSil.Name = "btnMuayeneSil";
            btnMuayeneSil.Size = new Size(180, 40);
            btnMuayeneSil.TabIndex = 21;
            btnMuayeneSil.Text = "Sil";
            btnMuayeneSil.UseVisualStyleBackColor = false;
            btnMuayeneSil.Click += btnMuayeneSil_Click;
            // 
            // btnMuayeneGuncelle
            // 
            btnMuayeneGuncelle.BackColor = Color.Purple;
            btnMuayeneGuncelle.Cursor = Cursors.Hand;
            btnMuayeneGuncelle.FlatStyle = FlatStyle.Flat;
            btnMuayeneGuncelle.Font = new Font("Segoe UI Semibold", 12F, FontStyle.Bold | FontStyle.Italic);
            btnMuayeneGuncelle.ForeColor = Color.White;
            btnMuayeneGuncelle.Location = new Point(245, 555);
            btnMuayeneGuncelle.Name = "btnMuayeneGuncelle";
            btnMuayeneGuncelle.Size = new Size(180, 40);
            btnMuayeneGuncelle.TabIndex = 20;
            btnMuayeneGuncelle.Text = "Güncelle";
            btnMuayeneGuncelle.UseVisualStyleBackColor = false;
            btnMuayeneGuncelle.Click += btnMuayeneGuncelle_Click;
            // 
            // btnMuayeneEkle
            // 
            btnMuayeneEkle.BackColor = Color.Purple;
            btnMuayeneEkle.Cursor = Cursors.Hand;
            btnMuayeneEkle.FlatStyle = FlatStyle.Flat;
            btnMuayeneEkle.Font = new Font("Segoe UI Semibold", 12F, FontStyle.Bold | FontStyle.Italic);
            btnMuayeneEkle.ForeColor = Color.White;
            btnMuayeneEkle.Location = new Point(45, 555);
            btnMuayeneEkle.Name = "btnMuayeneEkle";
            btnMuayeneEkle.Size = new Size(180, 40);
            btnMuayeneEkle.TabIndex = 19;
            btnMuayeneEkle.Text = "Ekle";
            btnMuayeneEkle.UseVisualStyleBackColor = false;
            btnMuayeneEkle.Click += btnMuayeneEkle_Click;
            // 
            // txtMuayeneUcreti
            // 
            txtMuayeneUcreti.Location = new Point(720, 432);
            txtMuayeneUcreti.Name = "txtMuayeneUcreti";
            txtMuayeneUcreti.Size = new Size(250, 27);
            txtMuayeneUcreti.TabIndex = 18;
            // 
            // txtKilo
            // 
            txtKilo.Location = new Point(720, 382);
            txtKilo.Name = "txtKilo";
            txtKilo.Size = new Size(250, 27);
            txtKilo.TabIndex = 17;
            // 
            // txtSikayet
            // 
            txtSikayet.Location = new Point(720, 280);
            txtSikayet.Name = "txtSikayet";
            txtSikayet.Size = new Size(250, 27);
            txtSikayet.TabIndex = 16;
            // 
            // cmbRandevu
            // 
            cmbRandevu.FormattingEnabled = true;
            cmbRandevu.Location = new Point(190, 432);
            cmbRandevu.Name = "cmbRandevu";
            cmbRandevu.Size = new Size(151, 28);
            cmbRandevu.TabIndex = 15;
            // 
            // cmbGirisTuru
            // 
            cmbGirisTuru.FormattingEnabled = true;
            cmbGirisTuru.Location = new Point(190, 382);
            cmbGirisTuru.Name = "cmbGirisTuru";
            cmbGirisTuru.Size = new Size(151, 28);
            cmbGirisTuru.TabIndex = 14;
            // 
            // cmbVeteriner
            // 
            cmbVeteriner.FormattingEnabled = true;
            cmbVeteriner.Location = new Point(190, 332);
            cmbVeteriner.Name = "cmbVeteriner";
            cmbVeteriner.Size = new Size(151, 28);
            cmbVeteriner.TabIndex = 13;
            // 
            // label18
            // 
            label18.AutoSize = true;
            label18.Location = new Point(550, 385);
            label18.Name = "label18";
            label18.Size = new Size(35, 20);
            label18.TabIndex = 12;
            label18.Text = "Kilo";
            // 
            // label17
            // 
            label17.AutoSize = true;
            label17.Location = new Point(550, 435);
            label17.Name = "label17";
            label17.Size = new Size(112, 20);
            label17.TabIndex = 11;
            label17.Text = "Muayene Ücreti";
            // 
            // label16
            // 
            label16.AutoSize = true;
            label16.Location = new Point(550, 335);
            label16.Name = "label16";
            label16.Size = new Size(48, 20);
            label16.TabIndex = 10;
            label16.Text = "Teşhis";
            // 
            // label15
            // 
            label15.AutoSize = true;
            label15.Location = new Point(550, 285);
            label15.Name = "label15";
            label15.Size = new Size(56, 20);
            label15.TabIndex = 9;
            label15.Text = "Şikayet";
            label15.Click += label15_Click;
            // 
            // label14
            // 
            label14.AutoSize = true;
            label14.Location = new Point(40, 485);
            label14.Name = "label14";
            label14.Size = new Size(123, 20);
            label14.TabIndex = 8;
            label14.Text = "Muayene Zamanı";
            // 
            // label13
            // 
            label13.AutoSize = true;
            label13.Location = new Point(40, 435);
            label13.Name = "label13";
            label13.Size = new Size(70, 20);
            label13.TabIndex = 7;
            label13.Text = "Randevu ";
            // 
            // label12
            // 
            label12.AutoSize = true;
            label12.Location = new Point(40, 385);
            label12.Name = "label12";
            label12.Size = new Size(71, 20);
            label12.TabIndex = 6;
            label12.Text = "Giriş Türü";
            // 
            // label11
            // 
            label11.AutoSize = true;
            label11.Location = new Point(40, 335);
            label11.Name = "label11";
            label11.Size = new Size(68, 20);
            label11.TabIndex = 5;
            label11.Text = "Veteriner";
            // 
            // dtpMuayeneZamani
            // 
            dtpMuayeneZamani.CustomFormat = "dd.MM.yyyy HH:mm";
            dtpMuayeneZamani.Format = DateTimePickerFormat.Custom;
            dtpMuayeneZamani.Location = new Point(190, 480);
            dtpMuayeneZamani.Name = "dtpMuayeneZamani";
            dtpMuayeneZamani.Size = new Size(250, 27);
            dtpMuayeneZamani.TabIndex = 4;
            // 
            // txtTeshis
            // 
            txtTeshis.Location = new Point(720, 328);
            txtTeshis.Name = "txtTeshis";
            txtTeshis.Size = new Size(250, 27);
            txtTeshis.TabIndex = 3;
            // 
            // cmbHayvan
            // 
            cmbHayvan.FormattingEnabled = true;
            cmbHayvan.Location = new Point(190, 280);
            cmbHayvan.Name = "cmbHayvan";
            cmbHayvan.Size = new Size(151, 28);
            cmbHayvan.TabIndex = 2;
            // 
            // label10
            // 
            label10.AutoSize = true;
            label10.Location = new Point(40, 285);
            label10.Name = "label10";
            label10.Size = new Size(58, 20);
            label10.TabIndex = 1;
            label10.Text = "Hayvan";
            // 
            // dgvMuayeneler
            // 
            dgvMuayeneler.AllowUserToAddRows = false;
            dgvMuayeneler.AllowUserToDeleteRows = false;
            dgvMuayeneler.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            dgvMuayeneler.BackgroundColor = Color.White;
            dgvMuayeneler.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dgvMuayeneler.Location = new Point(20, 20);
            dgvMuayeneler.MultiSelect = false;
            dgvMuayeneler.Name = "dgvMuayeneler";
            dgvMuayeneler.ReadOnly = true;
            dgvMuayeneler.RowHeadersWidth = 51;
            dgvMuayeneler.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            dgvMuayeneler.Size = new Size(1030, 240);
            dgvMuayeneler.TabIndex = 0;
            dgvMuayeneler.CellClick += dgvMuayeneler_CellClick;
            // 
            // tabReceteler
            // 
            tabReceteler.Controls.Add(btnRecetedenIlacSil);
            tabReceteler.Controls.Add(btnReceteyeIlacEkle);
            tabReceteler.Controls.Add(btnReceteSil);
            tabReceteler.Controls.Add(btnReceteEkle);
            tabReceteler.Controls.Add(txtKullanimAciklamasi);
            tabReceteler.Controls.Add(nudMiktar);
            tabReceteler.Controls.Add(cmbIlac);
            tabReceteler.Controls.Add(dtpReceteTarihi);
            tabReceteler.Controls.Add(cmbMuayene);
            tabReceteler.Controls.Add(label5);
            tabReceteler.Controls.Add(label4);
            tabReceteler.Controls.Add(lblIlac);
            tabReceteler.Controls.Add(label2);
            tabReceteler.Controls.Add(label1);
            tabReceteler.Controls.Add(dgvReceteDetaylari);
            tabReceteler.Controls.Add(dgvReceteler);
            tabReceteler.Location = new Point(4, 29);
            tabReceteler.Name = "tabReceteler";
            tabReceteler.Padding = new Padding(3);
            tabReceteler.Size = new Size(1074, 620);
            tabReceteler.TabIndex = 1;
            tabReceteler.Text = "Reçeteler";
            tabReceteler.UseVisualStyleBackColor = true;
            // 
            // btnRecetedenIlacSil
            // 
            btnRecetedenIlacSil.BackColor = Color.Purple;
            btnRecetedenIlacSil.Font = new Font("Segoe UI Semibold", 12F, FontStyle.Bold | FontStyle.Italic);
            btnRecetedenIlacSil.ForeColor = Color.White;
            btnRecetedenIlacSil.Location = new Point(795, 530);
            btnRecetedenIlacSil.Name = "btnRecetedenIlacSil";
            btnRecetedenIlacSil.Size = new Size(132, 40);
            btnRecetedenIlacSil.TabIndex = 15;
            btnRecetedenIlacSil.Text = "İlaç Çıkar";
            btnRecetedenIlacSil.UseVisualStyleBackColor = false;
            btnRecetedenIlacSil.Click += btnRecetedenIlacSil_Click;
            // 
            // btnReceteyeIlacEkle
            // 
            btnReceteyeIlacEkle.BackColor = Color.Purple;
            btnReceteyeIlacEkle.Font = new Font("Segoe UI Semibold", 12F, FontStyle.Bold | FontStyle.Italic);
            btnReceteyeIlacEkle.ForeColor = Color.White;
            btnReceteyeIlacEkle.Location = new Point(578, 530);
            btnReceteyeIlacEkle.Name = "btnReceteyeIlacEkle";
            btnReceteyeIlacEkle.Size = new Size(100, 40);
            btnReceteyeIlacEkle.TabIndex = 14;
            btnReceteyeIlacEkle.Text = "İlaç Ekle";
            btnReceteyeIlacEkle.UseVisualStyleBackColor = false;
            btnReceteyeIlacEkle.Click += btnReceteyeIlacEkle_Click;
            // 
            // btnReceteSil
            // 
            btnReceteSil.BackColor = Color.Purple;
            btnReceteSil.Font = new Font("Segoe UI Semibold", 12F, FontStyle.Bold | FontStyle.Italic);
            btnReceteSil.ForeColor = Color.White;
            btnReceteSil.Location = new Point(317, 530);
            btnReceteSil.Name = "btnReceteSil";
            btnReceteSil.Size = new Size(152, 40);
            btnReceteSil.TabIndex = 13;
            btnReceteSil.Text = "Reçete Sil";
            btnReceteSil.UseVisualStyleBackColor = false;
            btnReceteSil.Click += btnReceteSil_Click;
            // 
            // btnReceteEkle
            // 
            btnReceteEkle.BackColor = Color.Purple;
            btnReceteEkle.Font = new Font("Segoe UI Semibold", 12F, FontStyle.Bold | FontStyle.Italic);
            btnReceteEkle.ForeColor = Color.White;
            btnReceteEkle.Location = new Point(45, 530);
            btnReceteEkle.Name = "btnReceteEkle";
            btnReceteEkle.Size = new Size(173, 40);
            btnReceteEkle.TabIndex = 12;
            btnReceteEkle.Text = "Reçete Oluştur";
            btnReceteEkle.UseVisualStyleBackColor = false;
            btnReceteEkle.Click += btnReceteEkle_Click;
            // 
            // txtKullanimAciklamasi
            // 
            txtKullanimAciklamasi.Location = new Point(720, 415);
            txtKullanimAciklamasi.Name = "txtKullanimAciklamasi";
            txtKullanimAciklamasi.Size = new Size(141, 27);
            txtKullanimAciklamasi.TabIndex = 11;
            // 
            // nudMiktar
            // 
            nudMiktar.Location = new Point(720, 365);
            nudMiktar.Name = "nudMiktar";
            nudMiktar.Size = new Size(150, 27);
            nudMiktar.TabIndex = 10;
            // 
            // cmbIlac
            // 
            cmbIlac.DropDownStyle = ComboBoxStyle.DropDownList;
            cmbIlac.FormattingEnabled = true;
            cmbIlac.Location = new Point(720, 315);
            cmbIlac.Name = "cmbIlac";
            cmbIlac.Size = new Size(134, 28);
            cmbIlac.TabIndex = 9;
            // 
            // dtpReceteTarihi
            // 
            dtpReceteTarihi.Location = new Point(190, 365);
            dtpReceteTarihi.Name = "dtpReceteTarihi";
            dtpReceteTarihi.Size = new Size(219, 27);
            dtpReceteTarihi.TabIndex = 8;
            // 
            // cmbMuayene
            // 
            cmbMuayene.DropDownStyle = ComboBoxStyle.DropDownList;
            cmbMuayene.FormattingEnabled = true;
            cmbMuayene.Location = new Point(190, 315);
            cmbMuayene.Name = "cmbMuayene";
            cmbMuayene.Size = new Size(151, 28);
            cmbMuayene.TabIndex = 7;
            // 
            // label5
            // 
            label5.AutoSize = true;
            label5.Location = new Point(550, 420);
            label5.Name = "label5";
            label5.Size = new Size(142, 20);
            label5.TabIndex = 6;
            label5.Text = "Kullanım Açıklaması";
            // 
            // label4
            // 
            label4.AutoSize = true;
            label4.Location = new Point(550, 370);
            label4.Name = "label4";
            label4.Size = new Size(51, 20);
            label4.TabIndex = 5;
            label4.Text = "Miktar";
            // 
            // lblIlac
            // 
            lblIlac.AutoSize = true;
            lblIlac.Location = new Point(550, 320);
            lblIlac.Name = "lblIlac";
            lblIlac.Size = new Size(32, 20);
            lblIlac.TabIndex = 4;
            lblIlac.Text = "İlaç";
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.Location = new Point(40, 370);
            label2.Name = "label2";
            label2.Size = new Size(93, 20);
            label2.TabIndex = 3;
            label2.Text = "Reçete Tarihi";
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Location = new Point(40, 320);
            label1.Name = "label1";
            label1.Size = new Size(69, 20);
            label1.TabIndex = 2;
            label1.Text = "Muayene";
            // 
            // dgvReceteDetaylari
            // 
            dgvReceteDetaylari.AllowUserToAddRows = false;
            dgvReceteDetaylari.AllowUserToDeleteRows = false;
            dgvReceteDetaylari.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            dgvReceteDetaylari.BackgroundColor = Color.White;
            dgvReceteDetaylari.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dgvReceteDetaylari.Location = new Point(550, 40);
            dgvReceteDetaylari.MultiSelect = false;
            dgvReceteDetaylari.Name = "dgvReceteDetaylari";
            dgvReceteDetaylari.ReadOnly = true;
            dgvReceteDetaylari.RowHeadersWidth = 51;
            dgvReceteDetaylari.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            dgvReceteDetaylari.Size = new Size(500, 240);
            dgvReceteDetaylari.TabIndex = 1;
            // 
            // dgvReceteler
            // 
            dgvReceteler.AllowUserToAddRows = false;
            dgvReceteler.AllowUserToDeleteRows = false;
            dgvReceteler.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            dgvReceteler.BackgroundColor = Color.White;
            dgvReceteler.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dgvReceteler.Location = new Point(20, 40);
            dgvReceteler.MultiSelect = false;
            dgvReceteler.Name = "dgvReceteler";
            dgvReceteler.ReadOnly = true;
            dgvReceteler.RowHeadersWidth = 51;
            dgvReceteler.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            dgvReceteler.Size = new Size(500, 240);
            dgvReceteler.TabIndex = 0;
            dgvReceteler.CellClick += dgvReceteler_CellClick;
            // 
            // MuayeneForm
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = Color.WhiteSmoke;
            ClientSize = new Size(1082, 653);
            Controls.Add(tabIslemler);
            FormBorderStyle = FormBorderStyle.FixedSingle;
            MaximizeBox = false;
            Name = "MuayeneForm";
            StartPosition = FormStartPosition.CenterScreen;
            Text = "Muayene ve Reçete Yönetimi";
            tabIslemler.ResumeLayout(false);
            tabMuayeneler.ResumeLayout(false);
            tabMuayeneler.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)dgvMuayeneler).EndInit();
            tabReceteler.ResumeLayout(false);
            tabReceteler.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)nudMiktar).EndInit();
            ((System.ComponentModel.ISupportInitialize)dgvReceteDetaylari).EndInit();
            ((System.ComponentModel.ISupportInitialize)dgvReceteler).EndInit();
            ResumeLayout(false);
        }

        #endregion

        private TabControl tabIslemler;
        private TabPage tabMuayeneler;
        private TabPage tabReceteler;
        private DateTimePicker dtpMuayeneZamani;
        private TextBox txtTeshis;
        private ComboBox cmbHayvan;
        private Label label10;
        private DataGridView dgvMuayeneler;
        private Label label18;
        private Label label17;
        private Label label16;
        private Label label15;
        private Label label14;
        private Label label13;
        private Label label12;
        private Label label11;
        private TextBox txtSikayet;
        private ComboBox cmbRandevu;
        private ComboBox cmbGirisTuru;
        private ComboBox cmbVeteriner;
        private Button btnMuayeneSayisi;
        private Button btnMuayeneAra;
        private Button btnMuayeneSil;
        private Button btnMuayeneGuncelle;
        private Button btnMuayeneEkle;
        private TextBox txtMuayeneUcreti;
        private TextBox txtKilo;
        private TextBox textBox1;
        private Label txtMuayeneAra;
        private DataGridView dgvReceteDetaylari;
        private DataGridView dgvReceteler;
        private Label label1;
        private TextBox txtKullanimAciklamasi;
        private NumericUpDown nudMiktar;
        private ComboBox cmbIlac;
        private DateTimePicker dtpReceteTarihi;
        private ComboBox cmbMuayene;
        private Label label5;
        private Label label4;
        private Label lblIlac;
        private Label label2;
        private Button btnRecetedenIlacSil;
        private Button btnReceteyeIlacEkle;
        private Button btnReceteSil;
        private Button btnReceteEkle;
    }
}