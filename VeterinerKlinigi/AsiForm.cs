using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using Npgsql;


namespace VeterinerKlinigi
{
    public partial class AsiForm : Form
    {
        public AsiForm()
        {
            InitializeComponent();
            AsiEkraniniHazirla();
        }
        private void AsiEkraniniHazirla()
        {
            btnAsiEkle.Click += (s, e) => AsiKaydet(false);
            btnAsiGuncelle.Click += (s, e) => AsiKaydet(true);
            btnAsiSil.Click += (s, e) => AsiSil();
            btnTumAsilar.Click += (s, e) => AsilariListele();
            btnYaklasanAsilar.Click += (s, e) => YaklasanAsilariListele();

            dgvAsilar.CellClick += AsiSatirSec;

            try
            {
                ComboDoldur(cmbHayvan,
                    @"SELECT ""hayvanNo"", ad FROM ""Hayvan""",
                    "ad", "hayvanNo");

                ComboDoldur(cmbAsiTuru,
                    @"SELECT ""asiTuruNo"", ""asiAdi"" FROM ""AsiTuru""",
                    "asiAdi", "asiTuruNo");

                ComboDoldur(cmbVeteriner,
                    @"SELECT k.""kisiNo"",
                CONCAT(k.ad, ' ', k.soyad) AS adsoyad
                FROM ""Kisi"" k
                INNER JOIN ""Veteriner"" v
                ON k.""kisiNo"" = v.""kisiNo""",
                    "adsoyad", "kisiNo");

                AsilariListele();
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message);
            }
        }

        private DataTable TabloGetir(string sorgu)
        {
            using var baglanti = Veritabani.BaglantiOlustur();
            baglanti.Open();

            using var adapter = new NpgsqlDataAdapter(sorgu, baglanti);

            DataTable tablo = new DataTable();
            adapter.Fill(tablo);

            return tablo;
        }

        private void ComboDoldur(ComboBox kutu, string sorgu,
            string gorunen, string deger)
        {
            kutu.DisplayMember = gorunen;
            kutu.ValueMember = deger;
            kutu.DataSource = TabloGetir(sorgu);
        }

        private void AsilariListele()
        {
            try
            {
                string sorgu = @"SELECT a.""asiKaydiNo"",
            h.ad AS hayvan,
            t.""asiAdi"",
            CONCAT(k.ad, ' ', k.soyad) AS veteriner,
            a.""asiTarihi"",
            a.""sonrakiAsiTarihi"",
            a.""asiUcreti""::numeric AS ucret,
            a.""hayvanNo"",
            a.""asiTuruNo"",
            a.""veterinerNo""
            FROM ""AsiKaydi"" a
            INNER JOIN ""Hayvan"" h
                ON a.""hayvanNo"" = h.""hayvanNo""
            INNER JOIN ""AsiTuru"" t
                ON a.""asiTuruNo"" = t.""asiTuruNo""
            INNER JOIN ""Kisi"" k
                ON a.""veterinerNo"" = k.""kisiNo""
            ORDER BY a.""asiKaydiNo""";

                dgvAsilar.DataSource = TabloGetir(sorgu);

                dgvAsilar.Columns["hayvanNo"]!.Visible = false;
                dgvAsilar.Columns["asiTuruNo"]!.Visible = false;
                dgvAsilar.Columns["veterinerNo"]!.Visible = false;

                dgvAsilar.ClearSelection();

                btnAsiGuncelle.Enabled = true;
                btnAsiSil.Enabled = true;
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message);
            }
        }
        private void AsiKaydet(bool guncelle)
        {
            if (cmbHayvan.SelectedIndex == -1 ||
                cmbAsiTuru.SelectedIndex == -1 ||
                cmbVeteriner.SelectedIndex == -1)
            {
                MessageBox.Show("Zorunlu alanlari doldurunuz.");
                return;
            }

            if (!decimal.TryParse(txtAsiUcreti.Text,
                out decimal ucret) || ucret < 0)
            {
                MessageBox.Show("Gecerli bir ucret giriniz.");
                return;
            }

            if (guncelle && dgvAsilar.SelectedRows.Count == 0)
            {
                MessageBox.Show("Bir asi kaydi seciniz.");
                return;
            }

            try
            {
                using var baglanti = Veritabani.BaglantiOlustur();
                baglanti.Open();

                string sorgu;

                if (guncelle)
                {
                    sorgu = @"UPDATE ""AsiKaydi""
                SET ""hayvanNo"" = @hayvan,
                    ""asiTuruNo"" = @tur,
                    ""veterinerNo"" = @veteriner,
                    ""asiTarihi"" = @tarih,
                    ""asiUcreti"" = CAST(@ucret AS money)
                WHERE ""asiKaydiNo"" = @no";
                }
                else
                {
                    sorgu = @"INSERT INTO ""AsiKaydi""
                (""hayvanNo"", ""asiTuruNo"",
                 ""veterinerNo"", ""asiTarihi"", ""asiUcreti"")
                VALUES (@hayvan, @tur, @veteriner,
                        @tarih, CAST(@ucret AS money))";
                }

                using var komut = new NpgsqlCommand(sorgu, baglanti);

                komut.Parameters.AddWithValue("@hayvan",
                    Convert.ToInt32(cmbHayvan.SelectedValue));

                komut.Parameters.AddWithValue("@tur",
                    Convert.ToInt32(cmbAsiTuru.SelectedValue));

                komut.Parameters.AddWithValue("@veteriner",
                    Convert.ToInt32(cmbVeteriner.SelectedValue));

                komut.Parameters.AddWithValue("@tarih",
                    NpgsqlTypes.NpgsqlDbType.Date,
                    dtpAsiTarihi.Value.Date);

                komut.Parameters.AddWithValue("@ucret", ucret);

                if (guncelle)
                {
                    komut.Parameters.AddWithValue("@no",
                        Convert.ToInt32(dgvAsilar.SelectedRows[0]
                        .Cells["asiKaydiNo"].Value));
                }

                if (komut.ExecuteNonQuery() == 0)
                {
                    MessageBox.Show("Kayit bulunamadi.");
                    return;
                }

                AsilariListele();

                MessageBox.Show(guncelle
                    ? "Asi basariyla guncellendi."
                    : "Asi basariyla eklendi.");
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message);
            }
        }
        private void AsiSatirSec(object? sender,
    DataGridViewCellEventArgs e)
        {
            if (e.RowIndex < 0 ||
                !dgvAsilar.Columns.Contains("asiKaydiNo"))
                return;

            var satir = dgvAsilar.Rows[e.RowIndex];

            cmbHayvan.SelectedValue =
                satir.Cells["hayvanNo"].Value;

            cmbAsiTuru.SelectedValue =
                satir.Cells["asiTuruNo"].Value;

            cmbVeteriner.SelectedValue =
                satir.Cells["veterinerNo"].Value;

            var tarih = satir.Cells["asiTarihi"].Value;

            if (tarih is DateOnly gun)
                dtpAsiTarihi.Value = gun.ToDateTime(TimeOnly.MinValue);
            else
                dtpAsiTarihi.Value = Convert.ToDateTime(tarih);

            txtAsiUcreti.Text =
                satir.Cells["ucret"].Value?.ToString();
        }

        private void AsiSil()
        {
            if (dgvAsilar.SelectedRows.Count == 0 ||
                !dgvAsilar.Columns.Contains("asiKaydiNo"))
            {
                MessageBox.Show("Bir asi kaydi seciniz.");
                return;
            }

            if (MessageBox.Show("Asi kaydi silinsin mi?",
                "Silme Onayi", MessageBoxButtons.YesNo)
                != DialogResult.Yes)
                return;

            try
            {
                using var baglanti = Veritabani.BaglantiOlustur();
                baglanti.Open();

                string sorgu = @"DELETE FROM ""AsiKaydi""
            WHERE ""asiKaydiNo"" = @no";

                using var komut = new NpgsqlCommand(sorgu, baglanti);

                komut.Parameters.AddWithValue("@no",
                    Convert.ToInt32(dgvAsilar.SelectedRows[0]
                    .Cells["asiKaydiNo"].Value));

                if (komut.ExecuteNonQuery() == 0)
                {
                    MessageBox.Show("Kayit bulunamadi.");
                    return;
                }

                AsilariListele();
                MessageBox.Show("Asi kaydi silindi.");
            }
            catch (PostgresException ex) when (ex.SqlState == "23503")
            {
                MessageBox.Show("Baglantili kayitlari olan asi silinemez.");
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message);
            }
        }
        private void YaklasanAsilariListele()
        {
            try
            {
                string sorgu =
                    @"SELECT * FROM ""YaklasanAsilariGetir""(30)";

                dgvAsilar.DataSource = TabloGetir(sorgu);
                dgvAsilar.ClearSelection();

                btnAsiGuncelle.Enabled = false;
                btnAsiSil.Enabled = false;
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message);
            }
        }
    }
}
