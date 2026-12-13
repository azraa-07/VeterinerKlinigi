namespace VeterinerKlinigi
{
    partial class StokForm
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
            tabStok = new TabControl();
            tabIlaclar = new TabPage();
            tabUrunler = new TabPage();
            dgvIlaclar = new DataGridView();
            label3 = new Label();
            label2 = new Label();
            label1 = new Label();
            txtIlacAdi = new TextBox();
            txtIlacFiyati = new TextBox();
            txtIlacStok = new TextBox();
            btnIlacEkle = new Button();
            btnIlacGuncelle = new Button();
            btnIlacSil = new Button();
            btnIlacAra = new Button();
            dgvUrunler = new DataGridView();
            label4 = new Label();
            label5 = new Label();
            label6 = new Label();
            label7 = new Label();
            txtUrunAdi = new TextBox();
            txtUrunFiyati = new TextBox();
            txtUrunStok = new TextBox();
            cmbKategori = new ComboBox();
            btnUrunEkle = new Button();
            btnUrunGuncelle = new Button();
            btnUrunSil = new Button();
            btnUrunAra = new Button();
            tabStok.SuspendLayout();
            tabIlaclar.SuspendLayout();
            tabUrunler.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)dgvIlaclar).BeginInit();
            ((System.ComponentModel.ISupportInitialize)dgvUrunler).BeginInit();
            SuspendLayout();
            // 
            // tabStok
            // 
            tabStok.Controls.Add(tabIlaclar);
            tabStok.Controls.Add(tabUrunler);
            tabStok.Dock = DockStyle.Fill;
            tabStok.Location = new Point(0, 0);
            tabStok.Name = "tabStok";
            tabStok.SelectedIndex = 0;
            tabStok.Size = new Size(1082, 653);
            tabStok.TabIndex = 0;
            // 
            // tabIlaclar
            // 
            tabIlaclar.Controls.Add(btnIlacAra);
            tabIlaclar.Controls.Add(btnIlacSil);
            tabIlaclar.Controls.Add(btnIlacGuncelle);
            tabIlaclar.Controls.Add(btnIlacEkle);
            tabIlaclar.Controls.Add(txtIlacStok);
            tabIlaclar.Controls.Add(txtIlacFiyati);
            tabIlaclar.Controls.Add(txtIlacAdi);
            tabIlaclar.Controls.Add(label3);
            tabIlaclar.Controls.Add(label2);
            tabIlaclar.Controls.Add(label1);
            tabIlaclar.Controls.Add(dgvIlaclar);
            tabIlaclar.Location = new Point(4, 29);
            tabIlaclar.Name = "tabIlaclar";
            tabIlaclar.Padding = new Padding(3);
            tabIlaclar.Size = new Size(1074, 620);
            tabIlaclar.TabIndex = 0;
            tabIlaclar.Text = "İlaçlar";
            tabIlaclar.UseVisualStyleBackColor = true;
            // 
            // tabUrunler
            // 
            tabUrunler.Controls.Add(btnUrunAra);
            tabUrunler.Controls.Add(btnUrunSil);
            tabUrunler.Controls.Add(btnUrunGuncelle);
            tabUrunler.Controls.Add(btnUrunEkle);
            tabUrunler.Controls.Add(cmbKategori);
            tabUrunler.Controls.Add(txtUrunStok);
            tabUrunler.Controls.Add(txtUrunFiyati);
            tabUrunler.Controls.Add(txtUrunAdi);
            tabUrunler.Controls.Add(label7);
            tabUrunler.Controls.Add(label6);
            tabUrunler.Controls.Add(label5);
            tabUrunler.Controls.Add(label4);
            tabUrunler.Controls.Add(dgvUrunler);
            tabUrunler.Location = new Point(4, 29);
            tabUrunler.Name = "tabUrunler";
            tabUrunler.Padding = new Padding(3);
            tabUrunler.Size = new Size(1074, 620);
            tabUrunler.TabIndex = 1;
            tabUrunler.Text = "Ürünler";
            tabUrunler.UseVisualStyleBackColor = true;
            // 
            // dgvIlaclar
            // 
            dgvIlaclar.AllowUserToAddRows = false;
            dgvIlaclar.AllowUserToDeleteRows = false;
            dgvIlaclar.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            dgvIlaclar.BackgroundColor = Color.White;
            dgvIlaclar.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dgvIlaclar.Location = new Point(17, 15);
            dgvIlaclar.MultiSelect = false;
            dgvIlaclar.Name = "dgvIlaclar";
            dgvIlaclar.ReadOnly = true;
            dgvIlaclar.RowHeadersWidth = 51;
            dgvIlaclar.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            dgvIlaclar.Size = new Size(1030, 280);
            dgvIlaclar.TabIndex = 1;
            // 
            // label3
            // 
            label3.AutoSize = true;
            label3.Location = new Point(60, 416);
            label3.Name = "label3";
            label3.Size = new Size(88, 20);
            label3.TabIndex = 6;
            label3.Text = "Stok Miktarı";
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.Location = new Point(60, 379);
            label2.Name = "label2";
            label2.Size = new Size(83, 20);
            label2.TabIndex = 5;
            label2.Text = "Birim Fiyati";
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Location = new Point(60, 340);
            label1.Name = "label1";
            label1.Size = new Size(59, 20);
            label1.TabIndex = 4;
            label1.Text = "İlaç Adı";
            // 
            // txtIlacAdi
            // 
            txtIlacAdi.Location = new Point(230, 335);
            txtIlacAdi.Name = "txtIlacAdi";
            txtIlacAdi.Size = new Size(250, 27);
            txtIlacAdi.TabIndex = 7;
            // 
            // txtIlacFiyati
            // 
            txtIlacFiyati.Location = new Point(230, 376);
            txtIlacFiyati.Name = "txtIlacFiyati";
            txtIlacFiyati.Size = new Size(250, 27);
            txtIlacFiyati.TabIndex = 8;
            // 
            // txtIlacStok
            // 
            txtIlacStok.Location = new Point(230, 413);
            txtIlacStok.Name = "txtIlacStok";
            txtIlacStok.Size = new Size(250, 27);
            txtIlacStok.TabIndex = 9;
            // 
            // btnIlacEkle
            // 
            btnIlacEkle.BackColor = Color.Purple;
            btnIlacEkle.Font = new Font("Segoe UI Semibold", 12F, FontStyle.Bold | FontStyle.Italic);
            btnIlacEkle.ForeColor = Color.White;
            btnIlacEkle.Location = new Point(100, 550);
            btnIlacEkle.Name = "btnIlacEkle";
            btnIlacEkle.Size = new Size(180, 40);
            btnIlacEkle.TabIndex = 10;
            btnIlacEkle.Text = "Ekle";
            btnIlacEkle.UseVisualStyleBackColor = false;
            // 
            // btnIlacGuncelle
            // 
            btnIlacGuncelle.BackColor = Color.Purple;
            btnIlacGuncelle.Font = new Font("Segoe UI Semibold", 12F, FontStyle.Bold | FontStyle.Italic);
            btnIlacGuncelle.ForeColor = Color.White;
            btnIlacGuncelle.Location = new Point(350, 550);
            btnIlacGuncelle.Name = "btnIlacGuncelle";
            btnIlacGuncelle.Size = new Size(180, 40);
            btnIlacGuncelle.TabIndex = 11;
            btnIlacGuncelle.Text = "Güncelle";
            btnIlacGuncelle.UseVisualStyleBackColor = false;
            // 
            // btnIlacSil
            // 
            btnIlacSil.BackColor = Color.Purple;
            btnIlacSil.Font = new Font("Segoe UI Semibold", 12F, FontStyle.Bold | FontStyle.Italic);
            btnIlacSil.ForeColor = Color.White;
            btnIlacSil.Location = new Point(600, 550);
            btnIlacSil.Name = "btnIlacSil";
            btnIlacSil.Size = new Size(180, 40);
            btnIlacSil.TabIndex = 12;
            btnIlacSil.Text = "Sil";
            btnIlacSil.UseVisualStyleBackColor = false;
            // 
            // btnIlacAra
            // 
            btnIlacAra.BackColor = Color.Purple;
            btnIlacAra.Font = new Font("Segoe UI Semibold", 12F, FontStyle.Bold | FontStyle.Italic);
            btnIlacAra.ForeColor = Color.White;
            btnIlacAra.Location = new Point(850, 550);
            btnIlacAra.Name = "btnIlacAra";
            btnIlacAra.Size = new Size(180, 40);
            btnIlacAra.TabIndex = 13;
            btnIlacAra.Text = "Ara";
            btnIlacAra.UseVisualStyleBackColor = false;
            // 
            // dgvUrunler
            // 
            dgvUrunler.AllowUserToAddRows = false;
            dgvUrunler.AllowUserToDeleteRows = false;
            dgvUrunler.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            dgvUrunler.BackgroundColor = Color.White;
            dgvUrunler.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dgvUrunler.Location = new Point(22, 18);
            dgvUrunler.MultiSelect = false;
            dgvUrunler.Name = "dgvUrunler";
            dgvUrunler.ReadOnly = true;
            dgvUrunler.RowHeadersWidth = 51;
            dgvUrunler.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            dgvUrunler.Size = new Size(1030, 280);
            dgvUrunler.TabIndex = 2;
            // 
            // label4
            // 
            label4.AutoSize = true;
            label4.Location = new Point(60, 340);
            label4.Name = "label4";
            label4.Size = new Size(67, 20);
            label4.TabIndex = 3;
            label4.Text = "Ürün Adı";
            // 
            // label5
            // 
            label5.AutoSize = true;
            label5.Location = new Point(60, 390);
            label5.Name = "label5";
            label5.Size = new Size(66, 20);
            label5.TabIndex = 4;
            label5.Text = "Kategori";
            // 
            // label6
            // 
            label6.AutoSize = true;
            label6.Location = new Point(550, 340);
            label6.Name = "label6";
            label6.Size = new Size(83, 20);
            label6.TabIndex = 5;
            label6.Text = "Birim Fiyatı";
            // 
            // label7
            // 
            label7.AutoSize = true;
            label7.Location = new Point(550, 390);
            label7.Name = "label7";
            label7.Size = new Size(88, 20);
            label7.TabIndex = 6;
            label7.Text = "Stok Miktarı";
            // 
            // txtUrunAdi
            // 
            txtUrunAdi.Location = new Point(230, 335);
            txtUrunAdi.Name = "txtUrunAdi";
            txtUrunAdi.Size = new Size(125, 27);
            txtUrunAdi.TabIndex = 7;
            // 
            // txtUrunFiyati
            // 
            txtUrunFiyati.Location = new Point(720, 335);
            txtUrunFiyati.Name = "txtUrunFiyati";
            txtUrunFiyati.Size = new Size(125, 27);
            txtUrunFiyati.TabIndex = 8;
            // 
            // txtUrunStok
            // 
            txtUrunStok.Location = new Point(720, 385);
            txtUrunStok.Name = "txtUrunStok";
            txtUrunStok.Size = new Size(125, 27);
            txtUrunStok.TabIndex = 9;
            // 
            // cmbKategori
            // 
            cmbKategori.DropDownStyle = ComboBoxStyle.DropDownList;
            cmbKategori.FormattingEnabled = true;
            cmbKategori.Location = new Point(230, 385);
            cmbKategori.Name = "cmbKategori";
            cmbKategori.Size = new Size(151, 28);
            cmbKategori.TabIndex = 10;
            // 
            // btnUrunEkle
            // 
            btnUrunEkle.BackColor = Color.Purple;
            btnUrunEkle.Font = new Font("Segoe UI Semibold", 12F, FontStyle.Bold | FontStyle.Italic);
            btnUrunEkle.ForeColor = Color.White;
            btnUrunEkle.Location = new Point(79, 550);
            btnUrunEkle.Name = "btnUrunEkle";
            btnUrunEkle.Size = new Size(180, 40);
            btnUrunEkle.TabIndex = 11;
            btnUrunEkle.Text = "Ekle";
            btnUrunEkle.UseVisualStyleBackColor = false;
            // 
            // btnUrunGuncelle
            // 
            btnUrunGuncelle.BackColor = Color.Purple;
            btnUrunGuncelle.Font = new Font("Segoe UI Semibold", 12F, FontStyle.Bold | FontStyle.Italic);
            btnUrunGuncelle.ForeColor = Color.White;
            btnUrunGuncelle.Location = new Point(320, 550);
            btnUrunGuncelle.Name = "btnUrunGuncelle";
            btnUrunGuncelle.Size = new Size(180, 40);
            btnUrunGuncelle.TabIndex = 12;
            btnUrunGuncelle.Text = "Güncelle";
            btnUrunGuncelle.UseVisualStyleBackColor = false;
            // 
            // btnUrunSil
            // 
            btnUrunSil.BackColor = Color.Purple;
            btnUrunSil.Font = new Font("Segoe UI Semibold", 12F, FontStyle.Bold | FontStyle.Italic);
            btnUrunSil.ForeColor = Color.White;
            btnUrunSil.Location = new Point(590, 550);
            btnUrunSil.Name = "btnUrunSil";
            btnUrunSil.Size = new Size(180, 40);
            btnUrunSil.TabIndex = 13;
            btnUrunSil.Text = "Sil";
            btnUrunSil.UseVisualStyleBackColor = false;
            // 
            // btnUrunAra
            // 
            btnUrunAra.BackColor = Color.Purple;
            btnUrunAra.Font = new Font("Segoe UI Semibold", 12F, FontStyle.Bold | FontStyle.Italic);
            btnUrunAra.ForeColor = Color.White;
            btnUrunAra.Location = new Point(841, 550);
            btnUrunAra.Name = "btnUrunAra";
            btnUrunAra.Size = new Size(180, 40);
            btnUrunAra.TabIndex = 14;
            btnUrunAra.Text = "Ara";
            btnUrunAra.UseVisualStyleBackColor = false;
            // 
            // StokForm
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = Color.WhiteSmoke;
            ClientSize = new Size(1082, 653);
            Controls.Add(tabStok);
            FormBorderStyle = FormBorderStyle.FixedSingle;
            MaximizeBox = false;
            Name = "StokForm";
            StartPosition = FormStartPosition.CenterScreen;
            Text = "İlaç ve Ürün Yönetimi";
            tabStok.ResumeLayout(false);
            tabIlaclar.ResumeLayout(false);
            tabIlaclar.PerformLayout();
            tabUrunler.ResumeLayout(false);
            tabUrunler.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)dgvIlaclar).EndInit();
            ((System.ComponentModel.ISupportInitialize)dgvUrunler).EndInit();
            ResumeLayout(false);
        }

        #endregion

        private TabControl tabStok;
        private TabPage tabIlaclar;
        private TabPage tabUrunler;
        private TextBox txtIlacStok;
        private TextBox txtIlacFiyati;
        private TextBox txtIlacAdi;
        private Label label3;
        private Label label2;
        private Label label1;
        private DataGridView dgvIlaclar;
        private Button btnIlacAra;
        private Button btnIlacSil;
        private Button btnIlacGuncelle;
        private Button btnIlacEkle;
        private ComboBox cmbKategori;
        private TextBox txtUrunStok;
        private TextBox txtUrunFiyati;
        private TextBox txtUrunAdi;
        private Label label7;
        private Label label6;
        private Label label5;
        private Label label4;
        private DataGridView dgvUrunler;
        private Button btnUrunAra;
        private Button btnUrunSil;
        private Button btnUrunGuncelle;
        private Button btnUrunEkle;
    }
}