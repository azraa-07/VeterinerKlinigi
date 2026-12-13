namespace VeterinerKlinigi
{
    partial class MusteriHayvanForm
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
            tabMusteriler = new TabPage();
            btnMusteriAra = new Button();
            btnMusteriSil = new Button();
            btnMusteriGuncelle = new Button();
            btnMusteriEkle = new Button();
            txtEposta = new TextBox();
            txtTelefon = new TextBox();
            txtSoyad = new TextBox();
            txtAd = new TextBox();
            label4 = new Label();
            label3 = new Label();
            label2 = new Label();
            Ad = new Label();
            dgvMusteriler = new DataGridView();
            tabHayvanlar = new TabPage();
            btnHayvanAra = new Button();
            btnHayvanSil = new Button();
            btnHayvanGuncelle = new Button();
            btnHayvanEkle = new Button();
            dtpDogumTarihi = new DateTimePicker();
            cmbCinsiyet = new ComboBox();
            cmbIrk = new ComboBox();
            cmbTur = new ComboBox();
            cmbMusteri = new ComboBox();
            txtHayvanAdi = new TextBox();
            label9 = new Label();
            label8 = new Label();
            label7 = new Label();
            label6 = new Label();
            label5 = new Label();
            label1 = new Label();
            dgvHayvanlar = new DataGridView();
            tabIslemler.SuspendLayout();
            tabMusteriler.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)dgvMusteriler).BeginInit();
            tabHayvanlar.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)dgvHayvanlar).BeginInit();
            SuspendLayout();
            // 
            // tabIslemler
            // 
            tabIslemler.Controls.Add(tabMusteriler);
            tabIslemler.Controls.Add(tabHayvanlar);
            tabIslemler.Dock = DockStyle.Fill;
            tabIslemler.Location = new Point(0, 0);
            tabIslemler.Name = "tabIslemler";
            tabIslemler.SelectedIndex = 0;
            tabIslemler.Size = new Size(1082, 653);
            tabIslemler.TabIndex = 0;
            // 
            // tabMusteriler
            // 
            tabMusteriler.Controls.Add(btnMusteriAra);
            tabMusteriler.Controls.Add(btnMusteriSil);
            tabMusteriler.Controls.Add(btnMusteriGuncelle);
            tabMusteriler.Controls.Add(btnMusteriEkle);
            tabMusteriler.Controls.Add(txtEposta);
            tabMusteriler.Controls.Add(txtTelefon);
            tabMusteriler.Controls.Add(txtSoyad);
            tabMusteriler.Controls.Add(txtAd);
            tabMusteriler.Controls.Add(label4);
            tabMusteriler.Controls.Add(label3);
            tabMusteriler.Controls.Add(label2);
            tabMusteriler.Controls.Add(Ad);
            tabMusteriler.Controls.Add(dgvMusteriler);
            tabMusteriler.Cursor = Cursors.Hand;
            tabMusteriler.Location = new Point(4, 29);
            tabMusteriler.Name = "tabMusteriler";
            tabMusteriler.Padding = new Padding(3);
            tabMusteriler.Size = new Size(1074, 620);
            tabMusteriler.TabIndex = 0;
            tabMusteriler.Text = "Müşteriler";
            tabMusteriler.UseVisualStyleBackColor = true;
            // 
            // btnMusteriAra
            // 
            btnMusteriAra.BackColor = Color.Purple;
            btnMusteriAra.FlatStyle = FlatStyle.Flat;
            btnMusteriAra.Font = new Font("Segoe UI Semibold", 12F, FontStyle.Bold | FontStyle.Italic);
            btnMusteriAra.ForeColor = Color.White;
            btnMusteriAra.Location = new Point(520, 481);
            btnMusteriAra.Name = "btnMusteriAra";
            btnMusteriAra.Size = new Size(150, 35);
            btnMusteriAra.TabIndex = 12;
            btnMusteriAra.Text = "Ara";
            btnMusteriAra.UseVisualStyleBackColor = false;
            btnMusteriAra.Click += btnMusteriAra_Click;
            // 
            // btnMusteriSil
            // 
            btnMusteriSil.BackColor = Color.Purple;
            btnMusteriSil.FlatStyle = FlatStyle.Flat;
            btnMusteriSil.Font = new Font("Segoe UI Semibold", 12F, FontStyle.Bold | FontStyle.Italic);
            btnMusteriSil.ForeColor = Color.White;
            btnMusteriSil.Location = new Point(520, 441);
            btnMusteriSil.Name = "btnMusteriSil";
            btnMusteriSil.Size = new Size(150, 35);
            btnMusteriSil.TabIndex = 11;
            btnMusteriSil.Text = "Sil";
            btnMusteriSil.UseVisualStyleBackColor = false;
            btnMusteriSil.Click += btnMusteriSil_Click;
            // 
            // btnMusteriGuncelle
            // 
            btnMusteriGuncelle.BackColor = Color.Purple;
            btnMusteriGuncelle.FlatStyle = FlatStyle.Flat;
            btnMusteriGuncelle.Font = new Font("Segoe UI Semibold", 12F, FontStyle.Bold | FontStyle.Italic);
            btnMusteriGuncelle.ForeColor = Color.White;
            btnMusteriGuncelle.Location = new Point(520, 397);
            btnMusteriGuncelle.Name = "btnMusteriGuncelle";
            btnMusteriGuncelle.Size = new Size(150, 35);
            btnMusteriGuncelle.TabIndex = 10;
            btnMusteriGuncelle.Text = "Güncelle";
            btnMusteriGuncelle.UseVisualStyleBackColor = false;
            btnMusteriGuncelle.Click += btnMusteriGuncelle_Click;
            // 
            // btnMusteriEkle
            // 
            btnMusteriEkle.BackColor = Color.Purple;
            btnMusteriEkle.FlatStyle = FlatStyle.Flat;
            btnMusteriEkle.Font = new Font("Segoe UI Semibold", 12F, FontStyle.Bold | FontStyle.Italic);
            btnMusteriEkle.ForeColor = Color.White;
            btnMusteriEkle.Location = new Point(520, 353);
            btnMusteriEkle.Name = "btnMusteriEkle";
            btnMusteriEkle.Size = new Size(150, 35);
            btnMusteriEkle.TabIndex = 9;
            btnMusteriEkle.Text = "Ekle";
            btnMusteriEkle.UseVisualStyleBackColor = false;
            btnMusteriEkle.Click += btnMusteriEkle_Click;
            // 
            // txtEposta
            // 
            txtEposta.Font = new Font("Segoe UI", 10.8F, FontStyle.Italic);
            txtEposta.Location = new Point(212, 478);
            txtEposta.Name = "txtEposta";
            txtEposta.Size = new Size(250, 31);
            txtEposta.TabIndex = 8;
            // 
            // txtTelefon
            // 
            txtTelefon.Font = new Font("Segoe UI", 10.8F, FontStyle.Italic);
            txtTelefon.Location = new Point(212, 441);
            txtTelefon.Name = "txtTelefon";
            txtTelefon.Size = new Size(250, 31);
            txtTelefon.TabIndex = 7;
            // 
            // txtSoyad
            // 
            txtSoyad.Font = new Font("Segoe UI", 10.8F, FontStyle.Italic);
            txtSoyad.Location = new Point(212, 398);
            txtSoyad.Name = "txtSoyad";
            txtSoyad.Size = new Size(250, 31);
            txtSoyad.TabIndex = 6;
            // 
            // txtAd
            // 
            txtAd.Font = new Font("Segoe UI", 10.8F, FontStyle.Italic);
            txtAd.Location = new Point(212, 353);
            txtAd.Name = "txtAd";
            txtAd.Size = new Size(250, 31);
            txtAd.TabIndex = 5;
            // 
            // label4
            // 
            label4.AutoSize = true;
            label4.Location = new Point(90, 478);
            label4.Name = "label4";
            label4.Size = new Size(63, 20);
            label4.TabIndex = 4;
            label4.Text = "E-posta:";
            // 
            // label3
            // 
            label3.AutoSize = true;
            label3.Location = new Point(90, 441);
            label3.Name = "label3";
            label3.Size = new Size(61, 20);
            label3.TabIndex = 3;
            label3.Text = "Telefon:";
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.Location = new Point(90, 401);
            label2.Name = "label2";
            label2.Size = new Size(53, 20);
            label2.TabIndex = 2;
            label2.Text = "Soyad:";
            // 
            // Ad
            // 
            Ad.AutoSize = true;
            Ad.Location = new Point(90, 356);
            Ad.Name = "Ad";
            Ad.Size = new Size(31, 20);
            Ad.TabIndex = 1;
            Ad.Text = "Ad:";
            // 
            // dgvMusteriler
            // 
            dgvMusteriler.AllowUserToAddRows = false;
            dgvMusteriler.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            dgvMusteriler.BackgroundColor = Color.White;
            dgvMusteriler.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dgvMusteriler.Location = new Point(20, 20);
            dgvMusteriler.MultiSelect = false;
            dgvMusteriler.Name = "dgvMusteriler";
            dgvMusteriler.ReadOnly = true;
            dgvMusteriler.RowHeadersWidth = 51;
            dgvMusteriler.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            dgvMusteriler.Size = new Size(1030, 280);
            dgvMusteriler.TabIndex = 0;
            dgvMusteriler.CellClick += dgvMusteriler_CellClick;
            // 
            // tabHayvanlar
            // 
            tabHayvanlar.Controls.Add(btnHayvanAra);
            tabHayvanlar.Controls.Add(btnHayvanSil);
            tabHayvanlar.Controls.Add(btnHayvanGuncelle);
            tabHayvanlar.Controls.Add(btnHayvanEkle);
            tabHayvanlar.Controls.Add(dtpDogumTarihi);
            tabHayvanlar.Controls.Add(cmbCinsiyet);
            tabHayvanlar.Controls.Add(cmbIrk);
            tabHayvanlar.Controls.Add(cmbTur);
            tabHayvanlar.Controls.Add(cmbMusteri);
            tabHayvanlar.Controls.Add(txtHayvanAdi);
            tabHayvanlar.Controls.Add(label9);
            tabHayvanlar.Controls.Add(label8);
            tabHayvanlar.Controls.Add(label7);
            tabHayvanlar.Controls.Add(label6);
            tabHayvanlar.Controls.Add(label5);
            tabHayvanlar.Controls.Add(label1);
            tabHayvanlar.Controls.Add(dgvHayvanlar);
            tabHayvanlar.Location = new Point(4, 29);
            tabHayvanlar.Name = "tabHayvanlar";
            tabHayvanlar.Padding = new Padding(3);
            tabHayvanlar.Size = new Size(1074, 620);
            tabHayvanlar.TabIndex = 1;
            tabHayvanlar.Text = "Hayvanlar";
            tabHayvanlar.UseVisualStyleBackColor = true;
            // 
            // btnHayvanAra
            // 
            btnHayvanAra.BackColor = Color.Purple;
            btnHayvanAra.FlatStyle = FlatStyle.Flat;
            btnHayvanAra.Font = new Font("Segoe UI Semibold", 12F, FontStyle.Bold | FontStyle.Italic);
            btnHayvanAra.ForeColor = Color.White;
            btnHayvanAra.Location = new Point(814, 519);
            btnHayvanAra.Name = "btnHayvanAra";
            btnHayvanAra.Size = new Size(150, 40);
            btnHayvanAra.TabIndex = 16;
            btnHayvanAra.Text = "Ara";
            btnHayvanAra.UseVisualStyleBackColor = false;
            btnHayvanAra.Click += btnHayvanAra_Click;
            // 
            // btnHayvanSil
            // 
            btnHayvanSil.BackColor = Color.Purple;
            btnHayvanSil.FlatStyle = FlatStyle.Flat;
            btnHayvanSil.Font = new Font("Segoe UI Semibold", 12F, FontStyle.Bold | FontStyle.Italic);
            btnHayvanSil.ForeColor = Color.White;
            btnHayvanSil.Location = new Point(603, 519);
            btnHayvanSil.Name = "btnHayvanSil";
            btnHayvanSil.Size = new Size(150, 40);
            btnHayvanSil.TabIndex = 15;
            btnHayvanSil.Text = "Sil";
            btnHayvanSil.UseVisualStyleBackColor = false;
            btnHayvanSil.Click += btnHayvanSil_Click;
            // 
            // btnHayvanGuncelle
            // 
            btnHayvanGuncelle.BackColor = Color.Purple;
            btnHayvanGuncelle.FlatStyle = FlatStyle.Flat;
            btnHayvanGuncelle.Font = new Font("Segoe UI Semibold", 12F, FontStyle.Bold | FontStyle.Italic);
            btnHayvanGuncelle.ForeColor = Color.White;
            btnHayvanGuncelle.Location = new Point(360, 519);
            btnHayvanGuncelle.Name = "btnHayvanGuncelle";
            btnHayvanGuncelle.Size = new Size(150, 40);
            btnHayvanGuncelle.TabIndex = 14;
            btnHayvanGuncelle.Text = "Güncelle";
            btnHayvanGuncelle.UseVisualStyleBackColor = false;
            btnHayvanGuncelle.Click += btnHayvanGuncelle_Click;
            // 
            // btnHayvanEkle
            // 
            btnHayvanEkle.BackColor = Color.Purple;
            btnHayvanEkle.FlatStyle = FlatStyle.Flat;
            btnHayvanEkle.Font = new Font("Segoe UI Semibold", 12F, FontStyle.Bold | FontStyle.Italic);
            btnHayvanEkle.ForeColor = Color.White;
            btnHayvanEkle.Location = new Point(125, 519);
            btnHayvanEkle.Name = "btnHayvanEkle";
            btnHayvanEkle.Size = new Size(150, 40);
            btnHayvanEkle.TabIndex = 13;
            btnHayvanEkle.Text = "Ekle";
            btnHayvanEkle.UseVisualStyleBackColor = false;
            btnHayvanEkle.Click += btnHayvanEkle_Click;
            // 
            // dtpDogumTarihi
            // 
            dtpDogumTarihi.Location = new Point(739, 400);
            dtpDogumTarihi.Name = "dtpDogumTarihi";
            dtpDogumTarihi.Size = new Size(250, 27);
            dtpDogumTarihi.TabIndex = 12;
            // 
            // cmbCinsiyet
            // 
            cmbCinsiyet.DropDownStyle = ComboBoxStyle.DropDownList;
            cmbCinsiyet.FormattingEnabled = true;
            cmbCinsiyet.Location = new Point(739, 363);
            cmbCinsiyet.Name = "cmbCinsiyet";
            cmbCinsiyet.Size = new Size(145, 28);
            cmbCinsiyet.TabIndex = 11;
            // 
            // cmbIrk
            // 
            cmbIrk.DropDownStyle = ComboBoxStyle.DropDownList;
            cmbIrk.FormattingEnabled = true;
            cmbIrk.Location = new Point(739, 327);
            cmbIrk.Name = "cmbIrk";
            cmbIrk.Size = new Size(151, 28);
            cmbIrk.TabIndex = 10;
            // 
            // cmbTur
            // 
            cmbTur.DropDownStyle = ComboBoxStyle.DropDownList;
            cmbTur.FormattingEnabled = true;
            cmbTur.Location = new Point(150, 394);
            cmbTur.Name = "cmbTur";
            cmbTur.Size = new Size(151, 28);
            cmbTur.TabIndex = 9;
            // 
            // cmbMusteri
            // 
            cmbMusteri.DropDownStyle = ComboBoxStyle.DropDownList;
            cmbMusteri.FormattingEnabled = true;
            cmbMusteri.Location = new Point(150, 358);
            cmbMusteri.Name = "cmbMusteri";
            cmbMusteri.Size = new Size(151, 28);
            cmbMusteri.TabIndex = 8;
            // 
            // txtHayvanAdi
            // 
            txtHayvanAdi.Location = new Point(150, 324);
            txtHayvanAdi.Name = "txtHayvanAdi";
            txtHayvanAdi.Size = new Size(125, 27);
            txtHayvanAdi.TabIndex = 7;
            // 
            // label9
            // 
            label9.AutoSize = true;
            label9.Location = new Point(616, 400);
            label9.Name = "label9";
            label9.Size = new Size(101, 20);
            label9.TabIndex = 6;
            label9.Text = "Doğum Tarihi:";
            // 
            // label8
            // 
            label8.AutoSize = true;
            label8.Location = new Point(643, 366);
            label8.Name = "label8";
            label8.Size = new Size(63, 20);
            label8.TabIndex = 5;
            label8.Text = "Cinsiyet:";
            label8.Click += label8_Click;
            // 
            // label7
            // 
            label7.AutoSize = true;
            label7.Location = new Point(643, 327);
            label7.Name = "label7";
            label7.Size = new Size(32, 20);
            label7.TabIndex = 4;
            label7.Text = "Irkı:";
            label7.Click += label7_Click;
            // 
            // label6
            // 
            label6.AutoSize = true;
            label6.Location = new Point(54, 394);
            label6.Name = "label6";
            label6.Size = new Size(41, 20);
            label6.TabIndex = 3;
            label6.Text = "Türü:";
            // 
            // label5
            // 
            label5.AutoSize = true;
            label5.Location = new Point(54, 361);
            label5.Name = "label5";
            label5.Size = new Size(53, 20);
            label5.TabIndex = 2;
            label5.Text = "Sahibi:";
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Location = new Point(54, 327);
            label1.Name = "label1";
            label1.Size = new Size(88, 20);
            label1.TabIndex = 1;
            label1.Text = "Hayvan Adı:";
            // 
            // dgvHayvanlar
            // 
            dgvHayvanlar.AllowUserToAddRows = false;
            dgvHayvanlar.AllowUserToDeleteRows = false;
            dgvHayvanlar.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            dgvHayvanlar.BackgroundColor = Color.White;
            dgvHayvanlar.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dgvHayvanlar.Location = new Point(20, 20);
            dgvHayvanlar.MultiSelect = false;
            dgvHayvanlar.Name = "dgvHayvanlar";
            dgvHayvanlar.ReadOnly = true;
            dgvHayvanlar.RowHeadersWidth = 51;
            dgvHayvanlar.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            dgvHayvanlar.Size = new Size(1030, 280);
            dgvHayvanlar.TabIndex = 0;
            dgvHayvanlar.CellClick += dgvHayvanlar_CellClick;
            // 
            // MusteriHayvanForm
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = Color.WhiteSmoke;
            ClientSize = new Size(1082, 653);
            Controls.Add(tabIslemler);
            FormBorderStyle = FormBorderStyle.FixedSingle;
            MaximizeBox = false;
            Name = "MusteriHayvanForm";
            StartPosition = FormStartPosition.CenterScreen;
            Text = "MusteriHayvanForm";
            tabIslemler.ResumeLayout(false);
            tabMusteriler.ResumeLayout(false);
            tabMusteriler.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)dgvMusteriler).EndInit();
            tabHayvanlar.ResumeLayout(false);
            tabHayvanlar.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)dgvHayvanlar).EndInit();
            ResumeLayout(false);
        }

        #endregion

        private TabControl tabIslemler;
        private TabPage tabMusteriler;
        private TabPage tabHayvanlar;
        private DataGridView dgvMusteriler;
        private TextBox txtEposta;
        private TextBox txtTelefon;
        private TextBox txtSoyad;
        private TextBox txtAd;
        private Label label4;
        private Label label3;
        private Label label2;
        private Label Ad;
        private Button btnMusteriAra;
        private Button btnMusteriSil;
        private Button btnMusteriGuncelle;
        private Button btnMusteriEkle;
        private DataGridView dgvHayvanlar;
        private Label label9;
        private Label label8;
        private Label label7;
        private Label label6;
        private Label label5;
        private Label label1;
        private DateTimePicker dtpDogumTarihi;
        private ComboBox cmbCinsiyet;
        private ComboBox cmbIrk;
        private ComboBox cmbTur;
        private ComboBox cmbMusteri;
        private TextBox txtHayvanAdi;
        private Button btnHayvanAra;
        private Button btnHayvanSil;
        private Button btnHayvanGuncelle;
        private Button btnHayvanEkle;
    }
}