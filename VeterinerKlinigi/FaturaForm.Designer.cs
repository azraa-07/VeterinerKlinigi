namespace VeterinerKlinigi
{
    partial class FaturaForm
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
            tabFaturaIslemleri = new TabControl();
            tabFaturalar = new TabPage();
            btnMusteriBorcu = new Button();
            btnDetaySil = new Button();
            btnDetayEkle = new Button();
            btnFaturaSil = new Button();
            btnFaturaEkle = new Button();
            nudMiktar = new NumericUpDown();
            cmbIslem = new ComboBox();
            cmbIslemTuru = new ComboBox();
            dtpFaturaTarihi = new DateTimePicker();
            cmbMusteri = new ComboBox();
            label7 = new Label();
            label6 = new Label();
            label5 = new Label();
            label4 = new Label();
            label3 = new Label();
            label2 = new Label();
            label1 = new Label();
            dgvFaturaDetaylari = new DataGridView();
            dgvFaturalar = new DataGridView();
            tabOdemeler = new TabPage();
            btnOdemeSil = new Button();
            btnOdemeGuncelle = new Button();
            btnOdemeEkle = new Button();
            txtOdemeTutari = new TextBox();
            dtpOdemeTarihi = new DateTimePicker();
            cmbFatura = new ComboBox();
            label10 = new Label();
            label9 = new Label();
            label8 = new Label();
            dgvOdemeler = new DataGridView();
            tabFaturaIslemleri.SuspendLayout();
            tabFaturalar.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)nudMiktar).BeginInit();
            ((System.ComponentModel.ISupportInitialize)dgvFaturaDetaylari).BeginInit();
            ((System.ComponentModel.ISupportInitialize)dgvFaturalar).BeginInit();
            tabOdemeler.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)dgvOdemeler).BeginInit();
            SuspendLayout();
            // 
            // tabFaturaIslemleri
            // 
            tabFaturaIslemleri.Controls.Add(tabFaturalar);
            tabFaturaIslemleri.Controls.Add(tabOdemeler);
            tabFaturaIslemleri.Dock = DockStyle.Fill;
            tabFaturaIslemleri.Location = new Point(0, 0);
            tabFaturaIslemleri.Name = "tabFaturaIslemleri";
            tabFaturaIslemleri.SelectedIndex = 0;
            tabFaturaIslemleri.Size = new Size(1082, 653);
            tabFaturaIslemleri.TabIndex = 0;
            // 
            // tabFaturalar
            // 
            tabFaturalar.Controls.Add(btnMusteriBorcu);
            tabFaturalar.Controls.Add(btnDetaySil);
            tabFaturalar.Controls.Add(btnDetayEkle);
            tabFaturalar.Controls.Add(btnFaturaSil);
            tabFaturalar.Controls.Add(btnFaturaEkle);
            tabFaturalar.Controls.Add(nudMiktar);
            tabFaturalar.Controls.Add(cmbIslem);
            tabFaturalar.Controls.Add(cmbIslemTuru);
            tabFaturalar.Controls.Add(dtpFaturaTarihi);
            tabFaturalar.Controls.Add(cmbMusteri);
            tabFaturalar.Controls.Add(label7);
            tabFaturalar.Controls.Add(label6);
            tabFaturalar.Controls.Add(label5);
            tabFaturalar.Controls.Add(label4);
            tabFaturalar.Controls.Add(label3);
            tabFaturalar.Controls.Add(label2);
            tabFaturalar.Controls.Add(label1);
            tabFaturalar.Controls.Add(dgvFaturaDetaylari);
            tabFaturalar.Controls.Add(dgvFaturalar);
            tabFaturalar.Location = new Point(4, 29);
            tabFaturalar.Name = "tabFaturalar";
            tabFaturalar.Padding = new Padding(3);
            tabFaturalar.Size = new Size(1074, 620);
            tabFaturalar.TabIndex = 0;
            tabFaturalar.Text = "Faturalar";
            tabFaturalar.UseVisualStyleBackColor = true;
            // 
            // btnMusteriBorcu
            // 
            btnMusteriBorcu.BackColor = Color.Purple;
            btnMusteriBorcu.Font = new Font("Segoe UI Semibold", 12F, FontStyle.Bold | FontStyle.Italic);
            btnMusteriBorcu.ForeColor = Color.White;
            btnMusteriBorcu.Location = new Point(870, 533);
            btnMusteriBorcu.Name = "btnMusteriBorcu";
            btnMusteriBorcu.Size = new Size(180, 40);
            btnMusteriBorcu.TabIndex = 18;
            btnMusteriBorcu.Text = "Müşteri Borcu";
            btnMusteriBorcu.UseVisualStyleBackColor = false;
            // 
            // btnDetaySil
            // 
            btnDetaySil.BackColor = Color.Purple;
            btnDetaySil.Font = new Font("Segoe UI Semibold", 12F, FontStyle.Bold | FontStyle.Italic);
            btnDetaySil.ForeColor = Color.White;
            btnDetaySil.Location = new Point(655, 533);
            btnDetaySil.Name = "btnDetaySil";
            btnDetaySil.Size = new Size(180, 40);
            btnDetaySil.TabIndex = 17;
            btnDetaySil.Text = "İşlem Çıkar";
            btnDetaySil.UseVisualStyleBackColor = false;
            // 
            // btnDetayEkle
            // 
            btnDetayEkle.BackColor = Color.Purple;
            btnDetayEkle.Font = new Font("Segoe UI Semibold", 12F, FontStyle.Bold | FontStyle.Italic);
            btnDetayEkle.ForeColor = Color.White;
            btnDetayEkle.Location = new Point(447, 533);
            btnDetayEkle.Name = "btnDetayEkle";
            btnDetayEkle.Size = new Size(180, 40);
            btnDetayEkle.TabIndex = 16;
            btnDetayEkle.Text = "İşlem Ekle";
            btnDetayEkle.UseVisualStyleBackColor = false;
            // 
            // btnFaturaSil
            // 
            btnFaturaSil.BackColor = Color.Purple;
            btnFaturaSil.Font = new Font("Segoe UI Semibold", 12F, FontStyle.Bold | FontStyle.Italic);
            btnFaturaSil.ForeColor = Color.White;
            btnFaturaSil.Location = new Point(233, 533);
            btnFaturaSil.Name = "btnFaturaSil";
            btnFaturaSil.Size = new Size(180, 40);
            btnFaturaSil.TabIndex = 15;
            btnFaturaSil.Text = "Fatura Sil";
            btnFaturaSil.UseVisualStyleBackColor = false;
            // 
            // btnFaturaEkle
            // 
            btnFaturaEkle.BackColor = Color.Purple;
            btnFaturaEkle.Font = new Font("Segoe UI Semibold", 12F, FontStyle.Bold | FontStyle.Italic);
            btnFaturaEkle.ForeColor = Color.White;
            btnFaturaEkle.Location = new Point(20, 533);
            btnFaturaEkle.Name = "btnFaturaEkle";
            btnFaturaEkle.Size = new Size(180, 40);
            btnFaturaEkle.TabIndex = 14;
            btnFaturaEkle.Text = "Fatura Oluştur";
            btnFaturaEkle.UseVisualStyleBackColor = false;
            // 
            // nudMiktar
            // 
            nudMiktar.Location = new Point(694, 413);
            nudMiktar.Name = "nudMiktar";
            nudMiktar.Size = new Size(150, 27);
            nudMiktar.TabIndex = 13;
            // 
            // cmbIslem
            // 
            cmbIslem.DropDownStyle = ComboBoxStyle.DropDownList;
            cmbIslem.FormattingEnabled = true;
            cmbIslem.Location = new Point(694, 362);
            cmbIslem.Name = "cmbIslem";
            cmbIslem.Size = new Size(151, 28);
            cmbIslem.TabIndex = 12;
            // 
            // cmbIslemTuru
            // 
            cmbIslemTuru.DropDownStyle = ComboBoxStyle.DropDownList;
            cmbIslemTuru.FormattingEnabled = true;
            cmbIslemTuru.Location = new Point(694, 317);
            cmbIslemTuru.Name = "cmbIslemTuru";
            cmbIslemTuru.Size = new Size(151, 28);
            cmbIslemTuru.TabIndex = 11;
            // 
            // dtpFaturaTarihi
            // 
            dtpFaturaTarihi.Location = new Point(163, 370);
            dtpFaturaTarihi.Name = "dtpFaturaTarihi";
            dtpFaturaTarihi.Size = new Size(250, 27);
            dtpFaturaTarihi.TabIndex = 10;
            // 
            // cmbMusteri
            // 
            cmbMusteri.DropDownStyle = ComboBoxStyle.DropDownList;
            cmbMusteri.FormattingEnabled = true;
            cmbMusteri.Location = new Point(163, 312);
            cmbMusteri.Name = "cmbMusteri";
            cmbMusteri.Size = new Size(132, 28);
            cmbMusteri.TabIndex = 9;
            // 
            // label7
            // 
            label7.AutoSize = true;
            label7.Location = new Point(550, 420);
            label7.Name = "label7";
            label7.Size = new Size(51, 20);
            label7.TabIndex = 8;
            label7.Text = "Miktar";
            // 
            // label6
            // 
            label6.AutoSize = true;
            label6.Location = new Point(550, 370);
            label6.Name = "label6";
            label6.Size = new Size(44, 20);
            label6.TabIndex = 7;
            label6.Text = "İşlem";
            // 
            // label5
            // 
            label5.AutoSize = true;
            label5.Location = new Point(550, 320);
            label5.Name = "label5";
            label5.Size = new Size(77, 20);
            label5.TabIndex = 6;
            label5.Text = "İşlem Türü";
            // 
            // label4
            // 
            label4.AutoSize = true;
            label4.Location = new Point(40, 370);
            label4.Name = "label4";
            label4.Size = new Size(88, 20);
            label4.TabIndex = 5;
            label4.Text = "Fatura Tarihi";
            // 
            // label3
            // 
            label3.AutoSize = true;
            label3.Location = new Point(40, 320);
            label3.Name = "label3";
            label3.Size = new Size(58, 20);
            label3.TabIndex = 4;
            label3.Text = "Müşteri\t";
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.Location = new Point(550, 17);
            label2.Name = "label2";
            label2.Size = new Size(90, 20);
            label2.TabIndex = 3;
            label2.Text = "Fatura İçerği";
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Location = new Point(20, 17);
            label1.Name = "label1";
            label1.Size = new Size(66, 20);
            label1.TabIndex = 2;
            label1.Text = "Faturalar";
            // 
            // dgvFaturaDetaylari
            // 
            dgvFaturaDetaylari.AllowUserToAddRows = false;
            dgvFaturaDetaylari.AllowUserToDeleteRows = false;
            dgvFaturaDetaylari.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            dgvFaturaDetaylari.BackgroundColor = Color.White;
            dgvFaturaDetaylari.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dgvFaturaDetaylari.Location = new Point(550, 40);
            dgvFaturaDetaylari.MultiSelect = false;
            dgvFaturaDetaylari.Name = "dgvFaturaDetaylari";
            dgvFaturaDetaylari.ReadOnly = true;
            dgvFaturaDetaylari.RowHeadersWidth = 51;
            dgvFaturaDetaylari.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            dgvFaturaDetaylari.Size = new Size(500, 240);
            dgvFaturaDetaylari.TabIndex = 1;
            // 
            // dgvFaturalar
            // 
            dgvFaturalar.AllowUserToAddRows = false;
            dgvFaturalar.AllowUserToDeleteRows = false;
            dgvFaturalar.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            dgvFaturalar.BackgroundColor = Color.White;
            dgvFaturalar.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dgvFaturalar.Location = new Point(20, 40);
            dgvFaturalar.MultiSelect = false;
            dgvFaturalar.Name = "dgvFaturalar";
            dgvFaturalar.ReadOnly = true;
            dgvFaturalar.RowHeadersWidth = 51;
            dgvFaturalar.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            dgvFaturalar.Size = new Size(500, 240);
            dgvFaturalar.TabIndex = 0;
            // 
            // tabOdemeler
            // 
            tabOdemeler.Controls.Add(btnOdemeSil);
            tabOdemeler.Controls.Add(btnOdemeGuncelle);
            tabOdemeler.Controls.Add(btnOdemeEkle);
            tabOdemeler.Controls.Add(txtOdemeTutari);
            tabOdemeler.Controls.Add(dtpOdemeTarihi);
            tabOdemeler.Controls.Add(cmbFatura);
            tabOdemeler.Controls.Add(label10);
            tabOdemeler.Controls.Add(label9);
            tabOdemeler.Controls.Add(label8);
            tabOdemeler.Controls.Add(dgvOdemeler);
            tabOdemeler.Location = new Point(4, 29);
            tabOdemeler.Name = "tabOdemeler";
            tabOdemeler.Padding = new Padding(3);
            tabOdemeler.Size = new Size(1074, 620);
            tabOdemeler.TabIndex = 1;
            tabOdemeler.Text = "Ödemeler";
            tabOdemeler.UseVisualStyleBackColor = true;
            // 
            // btnOdemeSil
            // 
            btnOdemeSil.BackColor = Color.Purple;
            btnOdemeSil.Font = new Font("Segoe UI Semibold", 12F, FontStyle.Bold | FontStyle.Italic);
            btnOdemeSil.ForeColor = Color.White;
            btnOdemeSil.Location = new Point(750, 550);
            btnOdemeSil.Name = "btnOdemeSil";
            btnOdemeSil.Size = new Size(200, 40);
            btnOdemeSil.TabIndex = 9;
            btnOdemeSil.Text = "Ödeme Sil";
            btnOdemeSil.UseVisualStyleBackColor = false;
            // 
            // btnOdemeGuncelle
            // 
            btnOdemeGuncelle.BackColor = Color.Purple;
            btnOdemeGuncelle.Font = new Font("Segoe UI Semibold", 12F, FontStyle.Bold | FontStyle.Italic);
            btnOdemeGuncelle.ForeColor = Color.White;
            btnOdemeGuncelle.Location = new Point(450, 550);
            btnOdemeGuncelle.Name = "btnOdemeGuncelle";
            btnOdemeGuncelle.Size = new Size(200, 40);
            btnOdemeGuncelle.TabIndex = 8;
            btnOdemeGuncelle.Text = "Güncelle";
            btnOdemeGuncelle.UseVisualStyleBackColor = false;
            // 
            // btnOdemeEkle
            // 
            btnOdemeEkle.BackColor = Color.Purple;
            btnOdemeEkle.Font = new Font("Segoe UI Semibold", 12F, FontStyle.Bold | FontStyle.Italic);
            btnOdemeEkle.ForeColor = Color.White;
            btnOdemeEkle.Location = new Point(150, 550);
            btnOdemeEkle.Name = "btnOdemeEkle";
            btnOdemeEkle.Size = new Size(200, 40);
            btnOdemeEkle.TabIndex = 7;
            btnOdemeEkle.Text = "Ödeme Ekle";
            btnOdemeEkle.UseVisualStyleBackColor = false;
            // 
            // txtOdemeTutari
            // 
            txtOdemeTutari.Location = new Point(203, 440);
            txtOdemeTutari.Name = "txtOdemeTutari";
            txtOdemeTutari.Size = new Size(125, 27);
            txtOdemeTutari.TabIndex = 6;
            // 
            // dtpOdemeTarihi
            // 
            dtpOdemeTarihi.Location = new Point(177, 390);
            dtpOdemeTarihi.Name = "dtpOdemeTarihi";
            dtpOdemeTarihi.Size = new Size(250, 27);
            dtpOdemeTarihi.TabIndex = 5;
            // 
            // cmbFatura
            // 
            cmbFatura.DropDownStyle = ComboBoxStyle.DropDownList;
            cmbFatura.FormattingEnabled = true;
            cmbFatura.Location = new Point(177, 332);
            cmbFatura.Name = "cmbFatura";
            cmbFatura.Size = new Size(151, 28);
            cmbFatura.TabIndex = 4;
            // 
            // label10
            // 
            label10.AutoSize = true;
            label10.Location = new Point(60, 440);
            label10.Name = "label10";
            label10.Size = new Size(100, 20);
            label10.TabIndex = 3;
            label10.Text = "Ödeme Tutarı";
            // 
            // label9
            // 
            label9.AutoSize = true;
            label9.Location = new Point(60, 390);
            label9.Name = "label9";
            label9.Size = new Size(97, 20);
            label9.TabIndex = 2;
            label9.Text = "Ödeme Tarihi";
            // 
            // label8
            // 
            label8.AutoSize = true;
            label8.Location = new Point(60, 340);
            label8.Name = "label8";
            label8.Size = new Size(49, 20);
            label8.TabIndex = 1;
            label8.Text = "Fatura";
            // 
            // dgvOdemeler
            // 
            dgvOdemeler.AllowUserToAddRows = false;
            dgvOdemeler.BackgroundColor = Color.White;
            dgvOdemeler.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dgvOdemeler.Location = new Point(20, 20);
            dgvOdemeler.Name = "dgvOdemeler";
            dgvOdemeler.RowHeadersWidth = 51;
            dgvOdemeler.Size = new Size(1030, 280);
            dgvOdemeler.TabIndex = 0;
            // 
            // FaturaForm
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = Color.WhiteSmoke;
            ClientSize = new Size(1082, 653);
            Controls.Add(tabFaturaIslemleri);
            FormBorderStyle = FormBorderStyle.FixedSingle;
            MaximizeBox = false;
            Name = "FaturaForm";
            StartPosition = FormStartPosition.CenterScreen;
            Text = "\tFatura ve Ödeme Yönetimi";
            tabFaturaIslemleri.ResumeLayout(false);
            tabFaturalar.ResumeLayout(false);
            tabFaturalar.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)nudMiktar).EndInit();
            ((System.ComponentModel.ISupportInitialize)dgvFaturaDetaylari).EndInit();
            ((System.ComponentModel.ISupportInitialize)dgvFaturalar).EndInit();
            tabOdemeler.ResumeLayout(false);
            tabOdemeler.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)dgvOdemeler).EndInit();
            ResumeLayout(false);
        }

        #endregion

        private TabControl tabFaturaIslemleri;
        private TabPage tabFaturalar;
        private DataGridView dgvFaturaDetaylari;
        private DataGridView dgvFaturalar;
        private TabPage tabOdemeler;
        private Label label7;
        private Label label6;
        private Label label5;
        private Label label4;
        private Label label3;
        private Label label2;
        private Label label1;
        private Button btnMusteriBorcu;
        private Button btnDetaySil;
        private Button btnDetayEkle;
        private Button btnFaturaSil;
        private Button btnFaturaEkle;
        private NumericUpDown nudMiktar;
        private ComboBox cmbIslem;
        private ComboBox cmbIslemTuru;
        private DateTimePicker dtpFaturaTarihi;
        private ComboBox cmbMusteri;
        private Label label10;
        private Label label9;
        private Label label8;
        private DataGridView dgvOdemeler;
        private Button btnOdemeSil;
        private Button btnOdemeGuncelle;
        private Button btnOdemeEkle;
        private TextBox txtOdemeTutari;
        private DateTimePicker dtpOdemeTarihi;
        private ComboBox cmbFatura;
    }
}