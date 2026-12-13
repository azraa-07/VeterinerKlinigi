namespace VeterinerKlinigi
{
    partial class Form1
    {
        /// <summary>
        ///  Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        ///  Clean up any resources being used.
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
        ///  Required method for Designer support - do not modify
        ///  the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            lblBaslik = new Label();
            btnMusteriHayvan = new Button();
            btnRandevu = new Button();
            btnMuayene = new Button();
            btnAsi = new Button();
            btnStok = new Button();
            btnFatura = new Button();
            SuspendLayout();
            // 
            // lblBaslik
            // 
            lblBaslik.AutoSize = true;
            lblBaslik.Font = new Font("Segoe UI", 22.2F, FontStyle.Bold | FontStyle.Italic, GraphicsUnit.Point, 162);
            lblBaslik.ForeColor = Color.Purple;
            lblBaslik.Location = new Point(194, 38);
            lblBaslik.Name = "lblBaslik";
            lblBaslik.Size = new Size(689, 50);
            lblBaslik.TabIndex = 0;
            lblBaslik.Text = "\tVETERİNER KLİNİĞİ YÖNETİM SİSTEMİ";
            // 
            // btnMusteriHayvan
            // 
            btnMusteriHayvan.BackColor = Color.Purple;
            btnMusteriHayvan.Cursor = Cursors.Hand;
            btnMusteriHayvan.FlatStyle = FlatStyle.Flat;
            btnMusteriHayvan.Font = new Font("Segoe UI", 14F, FontStyle.Bold);
            btnMusteriHayvan.ForeColor = Color.White;
            btnMusteriHayvan.Location = new Point(160, 180);
            btnMusteriHayvan.Name = "btnMusteriHayvan";
            btnMusteriHayvan.Size = new Size(300, 75);
            btnMusteriHayvan.TabIndex = 1;
            btnMusteriHayvan.Text = "Müşteri ve Hayvan";
            btnMusteriHayvan.UseVisualStyleBackColor = false;
            btnMusteriHayvan.Click += btnMusteriHayvan_Click;
            // 
            // btnRandevu
            // 
            btnRandevu.BackColor = Color.Purple;
            btnRandevu.Cursor = Cursors.Hand;
            btnRandevu.FlatStyle = FlatStyle.Flat;
            btnRandevu.Font = new Font("Segoe UI", 14F, FontStyle.Bold);
            btnRandevu.ForeColor = Color.White;
            btnRandevu.Location = new Point(160, 300);
            btnRandevu.Name = "btnRandevu";
            btnRandevu.Size = new Size(300, 75);
            btnRandevu.TabIndex = 2;
            btnRandevu.Text = "Randevular";
            btnRandevu.UseVisualStyleBackColor = false;
            btnRandevu.Click += btnRandevu_Click;
            // 
            // btnMuayene
            // 
            btnMuayene.BackColor = Color.Purple;
            btnMuayene.Cursor = Cursors.Hand;
            btnMuayene.FlatStyle = FlatStyle.Flat;
            btnMuayene.Font = new Font("Segoe UI", 14F, FontStyle.Bold);
            btnMuayene.ForeColor = Color.White;
            btnMuayene.Location = new Point(160, 420);
            btnMuayene.Name = "btnMuayene";
            btnMuayene.Size = new Size(300, 75);
            btnMuayene.TabIndex = 3;
            btnMuayene.Text = "Muayene ve Reçete";
            btnMuayene.UseVisualStyleBackColor = false;
            btnMuayene.Click += btnMuayene_Click;
            // 
            // btnAsi
            // 
            btnAsi.BackColor = Color.Purple;
            btnAsi.Cursor = Cursors.Hand;
            btnAsi.FlatStyle = FlatStyle.Flat;
            btnAsi.Font = new Font("Segoe UI", 14F, FontStyle.Bold);
            btnAsi.ForeColor = Color.White;
            btnAsi.Location = new Point(620, 180);
            btnAsi.Name = "btnAsi";
            btnAsi.Size = new Size(300, 75);
            btnAsi.TabIndex = 4;
            btnAsi.Text = "Aşı İşlemleri";
            btnAsi.UseVisualStyleBackColor = false;
            btnAsi.Click += btnAsi_Click;
            // 
            // btnStok
            // 
            btnStok.BackColor = Color.Purple;
            btnStok.Cursor = Cursors.Hand;
            btnStok.FlatStyle = FlatStyle.Flat;
            btnStok.Font = new Font("Segoe UI", 14F, FontStyle.Bold);
            btnStok.ForeColor = Color.White;
            btnStok.Location = new Point(620, 300);
            btnStok.Name = "btnStok";
            btnStok.Size = new Size(300, 75);
            btnStok.TabIndex = 5;
            btnStok.Text = "İlaç ve Ürünler";
            btnStok.UseVisualStyleBackColor = false;
            btnStok.Click += btnStok_Click;
            // 
            // btnFatura
            // 
            btnFatura.BackColor = Color.Purple;
            btnFatura.Cursor = Cursors.Hand;
            btnFatura.FlatStyle = FlatStyle.Flat;
            btnFatura.Font = new Font("Segoe UI", 14F, FontStyle.Bold);
            btnFatura.ForeColor = Color.White;
            btnFatura.Location = new Point(620, 420);
            btnFatura.Name = "btnFatura";
            btnFatura.Size = new Size(300, 75);
            btnFatura.TabIndex = 6;
            btnFatura.Text = "\tFatura ve Ödeme";
            btnFatura.UseVisualStyleBackColor = false;
            btnFatura.Click += btnFatura_Click;
            // 
            // Form1
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = Color.WhiteSmoke;
            ClientSize = new Size(1082, 653);
            Controls.Add(btnFatura);
            Controls.Add(btnStok);
            Controls.Add(btnAsi);
            Controls.Add(btnMuayene);
            Controls.Add(btnRandevu);
            Controls.Add(btnMusteriHayvan);
            Controls.Add(lblBaslik);
            FormBorderStyle = FormBorderStyle.FixedSingle;
            MaximizeBox = false;
            Name = "Form1";
            StartPosition = FormStartPosition.CenterScreen;
            Text = "Veteriner Kliniği Yönetim Sistemi";
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Label lblBaslik;
        private Button btnMusteriHayvan;
        private Button btnRandevu;
        private Button btnMuayene;
        private Button btnAsi;
        private Button btnStok;
        private Button btnFatura;
    }
}
