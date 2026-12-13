namespace VeterinerKlinigi
{
    partial class AsiForm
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
            dgvAsilar = new DataGridView();
            label1 = new Label();
            label2 = new Label();
            label3 = new Label();
            label4 = new Label();
            label5 = new Label();
            cmbHayvan = new ComboBox();
            cmbAsiTuru = new ComboBox();
            cmbVeteriner = new ComboBox();
            dtpAsiTarihi = new DateTimePicker();
            txtAsiUcreti = new TextBox();
            btnAsiEkle = new Button();
            btnAsiGuncelle = new Button();
            btnAsiSil = new Button();
            btnYaklasanAsilar = new Button();
            btnTumAsilar = new Button();
            ((System.ComponentModel.ISupportInitialize)dgvAsilar).BeginInit();
            SuspendLayout();
            // 
            // dgvAsilar
            // 
            dgvAsilar.AllowUserToAddRows = false;
            dgvAsilar.AllowUserToDeleteRows = false;
            dgvAsilar.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            dgvAsilar.BackgroundColor = Color.White;
            dgvAsilar.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dgvAsilar.Location = new Point(20, 20);
            dgvAsilar.MultiSelect = false;
            dgvAsilar.Name = "dgvAsilar";
            dgvAsilar.ReadOnly = true;
            dgvAsilar.RowHeadersWidth = 51;
            dgvAsilar.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            dgvAsilar.Size = new Size(1030, 280);
            dgvAsilar.TabIndex = 0;
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Location = new Point(60, 340);
            label1.Name = "label1";
            label1.Size = new Size(58, 20);
            label1.TabIndex = 1;
            label1.Text = "Hayvan";
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.Location = new Point(60, 390);
            label2.Name = "label2";
            label2.Size = new Size(62, 20);
            label2.TabIndex = 2;
            label2.Text = "Aşı Türü";
            // 
            // label3
            // 
            label3.AutoSize = true;
            label3.Location = new Point(60, 440);
            label3.Name = "label3";
            label3.Size = new Size(68, 20);
            label3.TabIndex = 3;
            label3.Text = "Veteriner";
            // 
            // label4
            // 
            label4.AutoSize = true;
            label4.Location = new Point(570, 340);
            label4.Name = "label4";
            label4.Size = new Size(68, 20);
            label4.TabIndex = 4;
            label4.Text = "Aşı Tarihi";
            // 
            // label5
            // 
            label5.AutoSize = true;
            label5.Location = new Point(570, 390);
            label5.Name = "label5";
            label5.Size = new Size(72, 20);
            label5.TabIndex = 5;
            label5.Text = "Aşı Ücreti";
            // 
            // cmbHayvan
            // 
            cmbHayvan.DropDownStyle = ComboBoxStyle.DropDownList;
            cmbHayvan.FormattingEnabled = true;
            cmbHayvan.Location = new Point(210, 335);
            cmbHayvan.Name = "cmbHayvan";
            cmbHayvan.Size = new Size(151, 28);
            cmbHayvan.TabIndex = 6;
            // 
            // cmbAsiTuru
            // 
            cmbAsiTuru.DropDownStyle = ComboBoxStyle.DropDownList;
            cmbAsiTuru.FormattingEnabled = true;
            cmbAsiTuru.Location = new Point(210, 385);
            cmbAsiTuru.Name = "cmbAsiTuru";
            cmbAsiTuru.Size = new Size(151, 28);
            cmbAsiTuru.TabIndex = 7;
            // 
            // cmbVeteriner
            // 
            cmbVeteriner.DropDownStyle = ComboBoxStyle.DropDownList;
            cmbVeteriner.FormattingEnabled = true;
            cmbVeteriner.Location = new Point(210, 435);
            cmbVeteriner.Name = "cmbVeteriner";
            cmbVeteriner.Size = new Size(151, 28);
            cmbVeteriner.TabIndex = 8;
            // 
            // dtpAsiTarihi
            // 
            dtpAsiTarihi.Location = new Point(720, 335);
            dtpAsiTarihi.Name = "dtpAsiTarihi";
            dtpAsiTarihi.Size = new Size(143, 27);
            dtpAsiTarihi.TabIndex = 9;
            // 
            // txtAsiUcreti
            // 
            txtAsiUcreti.Location = new Point(720, 385);
            txtAsiUcreti.Name = "txtAsiUcreti";
            txtAsiUcreti.Size = new Size(125, 27);
            txtAsiUcreti.TabIndex = 10;
            // 
            // btnAsiEkle
            // 
            btnAsiEkle.BackColor = Color.Purple;
            btnAsiEkle.Font = new Font("Segoe UI Semibold", 12F, FontStyle.Bold | FontStyle.Italic);
            btnAsiEkle.ForeColor = Color.White;
            btnAsiEkle.Location = new Point(41, 533);
            btnAsiEkle.Name = "btnAsiEkle";
            btnAsiEkle.Size = new Size(180, 40);
            btnAsiEkle.TabIndex = 11;
            btnAsiEkle.Text = "Ekle";
            btnAsiEkle.UseVisualStyleBackColor = false;
            // 
            // btnAsiGuncelle
            // 
            btnAsiGuncelle.BackColor = Color.Purple;
            btnAsiGuncelle.Font = new Font("Segoe UI Semibold", 12F, FontStyle.Bold | FontStyle.Italic);
            btnAsiGuncelle.ForeColor = Color.White;
            btnAsiGuncelle.Location = new Point(259, 533);
            btnAsiGuncelle.Name = "btnAsiGuncelle";
            btnAsiGuncelle.Size = new Size(180, 40);
            btnAsiGuncelle.TabIndex = 12;
            btnAsiGuncelle.Text = "Güncelle";
            btnAsiGuncelle.UseVisualStyleBackColor = false;
            // 
            // btnAsiSil
            // 
            btnAsiSil.BackColor = Color.Purple;
            btnAsiSil.Font = new Font("Segoe UI Semibold", 12F, FontStyle.Bold | FontStyle.Italic);
            btnAsiSil.ForeColor = Color.White;
            btnAsiSil.Location = new Point(474, 533);
            btnAsiSil.Name = "btnAsiSil";
            btnAsiSil.Size = new Size(180, 40);
            btnAsiSil.TabIndex = 13;
            btnAsiSil.Text = "Sil";
            btnAsiSil.UseVisualStyleBackColor = false;
            // 
            // btnYaklasanAsilar
            // 
            btnYaklasanAsilar.BackColor = Color.Purple;
            btnYaklasanAsilar.Font = new Font("Segoe UI Semibold", 12F, FontStyle.Bold | FontStyle.Italic);
            btnYaklasanAsilar.ForeColor = Color.White;
            btnYaklasanAsilar.Location = new Point(683, 529);
            btnYaklasanAsilar.Name = "btnYaklasanAsilar";
            btnYaklasanAsilar.Size = new Size(180, 40);
            btnYaklasanAsilar.TabIndex = 14;
            btnYaklasanAsilar.Text = "Yaklaşan Aşılar";
            btnYaklasanAsilar.UseVisualStyleBackColor = false;
            // 
            // btnTumAsilar
            // 
            btnTumAsilar.BackColor = Color.Purple;
            btnTumAsilar.Font = new Font("Segoe UI Semibold", 12F, FontStyle.Bold | FontStyle.Italic);
            btnTumAsilar.ForeColor = Color.White;
            btnTumAsilar.Location = new Point(890, 529);
            btnTumAsilar.Name = "btnTumAsilar";
            btnTumAsilar.Size = new Size(180, 40);
            btnTumAsilar.TabIndex = 15;
            btnTumAsilar.Text = "Tüm Aşılar";
            btnTumAsilar.UseVisualStyleBackColor = false;
            // 
            // AsiForm
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = Color.WhiteSmoke;
            ClientSize = new Size(1082, 653);
            Controls.Add(btnTumAsilar);
            Controls.Add(btnYaklasanAsilar);
            Controls.Add(btnAsiSil);
            Controls.Add(btnAsiGuncelle);
            Controls.Add(btnAsiEkle);
            Controls.Add(txtAsiUcreti);
            Controls.Add(dtpAsiTarihi);
            Controls.Add(cmbVeteriner);
            Controls.Add(cmbAsiTuru);
            Controls.Add(cmbHayvan);
            Controls.Add(label5);
            Controls.Add(label4);
            Controls.Add(label3);
            Controls.Add(label2);
            Controls.Add(label1);
            Controls.Add(dgvAsilar);
            FormBorderStyle = FormBorderStyle.FixedSingle;
            MinimizeBox = false;
            Name = "AsiForm";
            StartPosition = FormStartPosition.CenterScreen;
            Text = "Aşı Yönetimi";
            ((System.ComponentModel.ISupportInitialize)dgvAsilar).EndInit();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private DataGridView dgvAsilar;
        private Label label1;
        private Label label2;
        private Label label3;
        private Label label4;
        private Label label5;
        private ComboBox cmbHayvan;
        private ComboBox cmbAsiTuru;
        private ComboBox cmbVeteriner;
        private DateTimePicker dtpAsiTarihi;
        private TextBox txtAsiUcreti;
        private Button btnAsiEkle;
        private Button btnAsiGuncelle;
        private Button btnAsiSil;
        private Button btnYaklasanAsilar;
        private Button btnTumAsilar;
    }
}