namespace VeterinerKlinigi
{
    partial class RandevuForm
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
            dgvRandevular = new DataGridView();
            label1 = new Label();
            label2 = new Label();
            label3 = new Label();
            label4 = new Label();
            label5 = new Label();
            cmbHayvan = new ComboBox();
            cmbVeteriner = new ComboBox();
            cmbAsistan = new ComboBox();
            cmbDurum = new ComboBox();
            dtpRandevuZamani = new DateTimePicker();
            btnRandevuEkle = new Button();
            btnRandevuGuncelle = new Button();
            btnRandevuIptal = new Button();
            btnRandevuAra = new Button();
            label6 = new Label();
            txtRandevuAra = new TextBox();
            ((System.ComponentModel.ISupportInitialize)dgvRandevular).BeginInit();
            SuspendLayout();
            // 
            // dgvRandevular
            // 
            dgvRandevular.AllowUserToAddRows = false;
            dgvRandevular.AllowUserToDeleteRows = false;
            dgvRandevular.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            dgvRandevular.BackgroundColor = Color.White;
            dgvRandevular.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dgvRandevular.Location = new Point(20, 20);
            dgvRandevular.MultiSelect = false;
            dgvRandevular.Name = "dgvRandevular";
            dgvRandevular.ReadOnly = true;
            dgvRandevular.RowHeadersWidth = 51;
            dgvRandevular.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            dgvRandevular.Size = new Size(1030, 280);
            dgvRandevular.TabIndex = 0;
            dgvRandevular.CellClick += dgvRandevular_CellClick;
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Location = new Point(80, 350);
            label1.Name = "label1";
            label1.Size = new Size(61, 20);
            label1.TabIndex = 1;
            label1.Text = "Hayvan:";
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.Location = new Point(77, 390);
            label2.Name = "label2";
            label2.Size = new Size(71, 20);
            label2.TabIndex = 2;
            label2.Text = "Veteriner:";
            // 
            // label3
            // 
            label3.AutoSize = true;
            label3.Location = new Point(80, 433);
            label3.Name = "label3";
            label3.Size = new Size(59, 20);
            label3.TabIndex = 3;
            label3.Text = "Asistan:";
            // 
            // label4
            // 
            label4.AutoSize = true;
            label4.Location = new Point(80, 475);
            label4.Name = "label4";
            label4.Size = new Size(123, 20);
            label4.TabIndex = 4;
            label4.Text = "Randevu Zamanı:";
            // 
            // label5
            // 
            label5.AutoSize = true;
            label5.Location = new Point(80, 520);
            label5.Name = "label5";
            label5.Size = new Size(57, 20);
            label5.TabIndex = 5;
            label5.Text = "Durum:";
            // 
            // cmbHayvan
            // 
            cmbHayvan.DropDownStyle = ComboBoxStyle.DropDownList;
            cmbHayvan.FormattingEnabled = true;
            cmbHayvan.Location = new Point(200, 345);
            cmbHayvan.Name = "cmbHayvan";
            cmbHayvan.Size = new Size(250, 28);
            cmbHayvan.TabIndex = 6;
            // 
            // cmbVeteriner
            // 
            cmbVeteriner.DropDownStyle = ComboBoxStyle.DropDownList;
            cmbVeteriner.FormattingEnabled = true;
            cmbVeteriner.Location = new Point(197, 390);
            cmbVeteriner.Name = "cmbVeteriner";
            cmbVeteriner.Size = new Size(151, 28);
            cmbVeteriner.TabIndex = 7;
            // 
            // cmbAsistan
            // 
            cmbAsistan.DropDownStyle = ComboBoxStyle.DropDownList;
            cmbAsistan.FormattingEnabled = true;
            cmbAsistan.Location = new Point(197, 433);
            cmbAsistan.Name = "cmbAsistan";
            cmbAsistan.Size = new Size(250, 28);
            cmbAsistan.TabIndex = 8;
            // 
            // cmbDurum
            // 
            cmbDurum.DropDownStyle = ComboBoxStyle.DropDownList;
            cmbDurum.FormattingEnabled = true;
            cmbDurum.Location = new Point(202, 520);
            cmbDurum.Name = "cmbDurum";
            cmbDurum.Size = new Size(151, 28);
            cmbDurum.TabIndex = 9;
            // 
            // dtpRandevuZamani
            // 
            dtpRandevuZamani.CustomFormat = "dd.MM.yyyy HH:mm";
            dtpRandevuZamani.Format = DateTimePickerFormat.Custom;
            dtpRandevuZamani.Location = new Point(202, 475);
            dtpRandevuZamani.Name = "dtpRandevuZamani";
            dtpRandevuZamani.Size = new Size(250, 27);
            dtpRandevuZamani.TabIndex = 10;
            // 
            // btnRandevuEkle
            // 
            btnRandevuEkle.BackColor = Color.Purple;
            btnRandevuEkle.Cursor = Cursors.Hand;
            btnRandevuEkle.Font = new Font("Segoe UI Semibold", 12F, FontStyle.Bold | FontStyle.Italic);
            btnRandevuEkle.ForeColor = Color.White;
            btnRandevuEkle.Location = new Point(80, 575);
            btnRandevuEkle.Name = "btnRandevuEkle";
            btnRandevuEkle.Size = new Size(200, 40);
            btnRandevuEkle.TabIndex = 11;
            btnRandevuEkle.Text = "Randevu Oluştur";
            btnRandevuEkle.UseVisualStyleBackColor = false;
            btnRandevuEkle.Click += btnRandevuEkle_Click;
            // 
            // btnRandevuGuncelle
            // 
            btnRandevuGuncelle.BackColor = Color.Purple;
            btnRandevuGuncelle.Cursor = Cursors.Hand;
            btnRandevuGuncelle.Font = new Font("Segoe UI Semibold", 12F, FontStyle.Bold | FontStyle.Italic);
            btnRandevuGuncelle.ForeColor = Color.White;
            btnRandevuGuncelle.Location = new Point(320, 575);
            btnRandevuGuncelle.Name = "btnRandevuGuncelle";
            btnRandevuGuncelle.Size = new Size(200, 40);
            btnRandevuGuncelle.TabIndex = 12;
            btnRandevuGuncelle.Text = "Güncelle";
            btnRandevuGuncelle.UseVisualStyleBackColor = false;
            btnRandevuGuncelle.Click += btnRandevuGuncelle_Click;
            // 
            // btnRandevuIptal
            // 
            btnRandevuIptal.BackColor = Color.Purple;
            btnRandevuIptal.Cursor = Cursors.Hand;
            btnRandevuIptal.Font = new Font("Segoe UI Semibold", 12F, FontStyle.Bold | FontStyle.Italic);
            btnRandevuIptal.ForeColor = Color.White;
            btnRandevuIptal.Location = new Point(560, 575);
            btnRandevuIptal.Name = "btnRandevuIptal";
            btnRandevuIptal.Size = new Size(200, 40);
            btnRandevuIptal.TabIndex = 13;
            btnRandevuIptal.Text = "İptal";
            btnRandevuIptal.UseVisualStyleBackColor = false;
            btnRandevuIptal.Click += btnRandevuIptal_Click;
            // 
            // btnRandevuAra
            // 
            btnRandevuAra.BackColor = Color.Purple;
            btnRandevuAra.Cursor = Cursors.Hand;
            btnRandevuAra.Font = new Font("Segoe UI Semibold", 12F, FontStyle.Bold | FontStyle.Italic);
            btnRandevuAra.ForeColor = Color.White;
            btnRandevuAra.Location = new Point(800, 575);
            btnRandevuAra.Name = "btnRandevuAra";
            btnRandevuAra.Size = new Size(200, 40);
            btnRandevuAra.TabIndex = 14;
            btnRandevuAra.Text = "Ara";
            btnRandevuAra.UseVisualStyleBackColor = false;
            btnRandevuAra.Click += btnRandevuAra_Click;
            // 
            // label6
            // 
            label6.AutoSize = true;
            label6.Location = new Point(650, 350);
            label6.Name = "label6";
            label6.Size = new Size(135, 20);
            label6.TabIndex = 15;
            label6.Text = "Hayvan Adı ile Ara:";
            label6.Click += label6_Click;
            // 
            // txtRandevuAra
            // 
            txtRandevuAra.Location = new Point(650, 385);
            txtRandevuAra.Name = "txtRandevuAra";
            txtRandevuAra.Size = new Size(250, 27);
            txtRandevuAra.TabIndex = 16;
            // 
            // RandevuForm
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = Color.WhiteSmoke;
            ClientSize = new Size(1082, 653);
            Controls.Add(txtRandevuAra);
            Controls.Add(label6);
            Controls.Add(btnRandevuAra);
            Controls.Add(btnRandevuIptal);
            Controls.Add(btnRandevuGuncelle);
            Controls.Add(btnRandevuEkle);
            Controls.Add(dtpRandevuZamani);
            Controls.Add(cmbDurum);
            Controls.Add(cmbAsistan);
            Controls.Add(cmbVeteriner);
            Controls.Add(cmbHayvan);
            Controls.Add(label5);
            Controls.Add(label4);
            Controls.Add(label3);
            Controls.Add(label2);
            Controls.Add(label1);
            Controls.Add(dgvRandevular);
            FormBorderStyle = FormBorderStyle.FixedSingle;
            MaximizeBox = false;
            Name = "RandevuForm";
            StartPosition = FormStartPosition.CenterScreen;
            Text = "Randevu Yönetimi";
            ((System.ComponentModel.ISupportInitialize)dgvRandevular).EndInit();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private DataGridView dgvRandevular;
        private Label label1;
        private Label label2;
        private Label label3;
        private Label label4;
        private Label label5;
        private ComboBox cmbHayvan;
        private ComboBox cmbVeteriner;
        private ComboBox cmbAsistan;
        private ComboBox cmbDurum;
        private DateTimePicker dtpRandevuZamani;
        private Button btnRandevuEkle;
        private Button btnRandevuGuncelle;
        private Button btnRandevuIptal;
        private Button btnRandevuAra;
        private Label label6;
        private TextBox txtRandevuAra;
    }
}