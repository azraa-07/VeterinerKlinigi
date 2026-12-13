namespace VeterinerKlinigi
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
        }

        private void button1_Click(object sender, EventArgs e)
        {
            try
            {
                using (var baglanti = Veritabani.BaglantiOlustur())
                {
                    baglanti.Open();
                    MessageBox.Show("Veritabani baglantisi basarili!");
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message);
            }
        }

        private void btnStok_Click(object sender, EventArgs e)
        {
            StokForm form = new StokForm();
            form.ShowDialog();
        }

        private void btnMusteriHayvan_Click(object sender, EventArgs e)
        {
            MusteriHayvanForm form = new MusteriHayvanForm();
            form.ShowDialog();
        }

        private void btnRandevu_Click(object sender, EventArgs e)
        {
            RandevuForm form = new RandevuForm();
            form.ShowDialog();
        }

        private void btnMuayene_Click(object sender, EventArgs e)
        {
            MuayeneForm form = new MuayeneForm();
            form.ShowDialog();
        }

        private void btnAsi_Click(object sender, EventArgs e)
        {
            AsiForm form = new AsiForm();
            form.ShowDialog();
        }

        private void btnFatura_Click(object sender, EventArgs e)
        {
            FaturaForm form = new FaturaForm();
            form.ShowDialog();
        }
    }
}
