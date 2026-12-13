using Npgsql;
using System.Data;

using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace VeterinerKlinigi
{

    public partial class MusteriHayvanForm : Form
    {
        private int seciliMusteriNo = 0;
        private int seciliHayvanNo = 0;

        private void MusterileriListele(string aranan = "")
        {
            try
            {
                using (var baglanti = Veritabani.BaglantiOlustur())
                {
                    baglanti.Open();

                    string sorgu = @"SELECT k.""kisiNo"", k.""ad"",
                k.""soyad"", k.""telNo"", k.""eposta""
                FROM ""Kisi"" k
                INNER JOIN ""Musteri"" m
                ON k.""kisiNo"" = m.""kisiNo""
                WHERE CONCAT(k.""ad"", ' ', k.""soyad"")
                ILIKE @aranan
                ORDER BY k.""kisiNo""";

                    NpgsqlDataAdapter adapter =
                        new NpgsqlDataAdapter(sorgu, baglanti);
                    adapter.SelectCommand!.Parameters.AddWithValue(
                   "@aranan", "%" + aranan + "%");

                    DataTable tablo = new DataTable();
                    adapter.Fill(tablo);

                    dgvMusteriler.DataSource = tablo;
                    seciliMusteriNo = 0;
                    dgvMusteriler.ClearSelection();
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message);
            }
        }
        public MusteriHayvanForm()
        {
            InitializeComponent();
            MusterileriListele();
            HayvanlariListele();
            HayvanSecenekleriniDoldur();

            cmbTur.SelectedIndexChanged += (s, e) => IrklariListele();
            IrklariListele();
        }

        private void btnMusteriEkle_Click(object sender, EventArgs e)
        {
            if (txtAd.Text.Trim() == "" ||
    txtSoyad.Text.Trim() == "" ||
    txtTelefon.Text.Trim() == "")
            {
                MessageBox.Show("Zorunlu alanlari doldurunuz.");
                return;
            }

            try
            {
                using (var baglanti = Veritabani.BaglantiOlustur())
                {
                    baglanti.Open();

                    using (var islem = baglanti.BeginTransaction())
                    {
                        string sorgu = @"INSERT INTO ""Kisi""
                (""ad"", ""soyad"", ""telNo"", ""eposta"")
                VALUES (@ad, @soyad, @telefon, @eposta)
                RETURNING ""kisiNo""";

                        NpgsqlCommand komut =
                            new NpgsqlCommand(sorgu, baglanti, islem);

                        komut.Parameters.AddWithValue("@ad", txtAd.Text.Trim());
                        komut.Parameters.AddWithValue("@soyad", txtSoyad.Text.Trim());
                        komut.Parameters.AddWithValue("@telefon", txtTelefon.Text.Trim());
                        komut.Parameters.AddWithValue("@eposta", txtEposta.Text.Trim());

                        int kisiNo = Convert.ToInt32(komut.ExecuteScalar());

                        string sorgu2 = @"INSERT INTO ""Musteri"" (""kisiNo"")
                              VALUES (@no)";

                        NpgsqlCommand komut2 =
                            new NpgsqlCommand(sorgu2, baglanti, islem);

                        komut2.Parameters.AddWithValue("@no", kisiNo);
                        komut2.ExecuteNonQuery();

                        islem.Commit();
                    }
                }

                MusterileriListele();
                HayvanSecenekleriniDoldur();
                IrklariListele();
                HayvanlariListele();
                MessageBox.Show("Musteri basariyla eklendi.");
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message);
            }
        }

        private void dgvMusteriler_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex >= 0)
            {
                seciliMusteriNo = Convert.ToInt32(
    dgvMusteriler.Rows[e.RowIndex].Cells["kisiNo"].Value);
                txtAd.Text = dgvMusteriler.Rows[e.RowIndex]
                    .Cells["ad"].Value?.ToString() ?? "";

                txtSoyad.Text = dgvMusteriler.Rows[e.RowIndex]
                    .Cells["soyad"].Value?.ToString() ?? "";

                txtTelefon.Text = dgvMusteriler.Rows[e.RowIndex]
                    .Cells["telNo"].Value?.ToString() ?? "";

                txtEposta.Text = dgvMusteriler.Rows[e.RowIndex]
                    .Cells["eposta"].Value?.ToString() ?? "";
            }
        }

        private void btnMusteriGuncelle_Click(object sender, EventArgs e)
        {
            if (seciliMusteriNo == 0)
            {
                MessageBox.Show("Lutfen bir musteri seciniz.");
                return;
            }

            if (txtAd.Text.Trim() == "" ||
                txtSoyad.Text.Trim() == "" ||
                txtTelefon.Text.Trim() == "")
            {
                MessageBox.Show("Zorunlu alanlari doldurunuz.");
                return;
            }

            try
            {
                using (var baglanti = Veritabani.BaglantiOlustur())
                {
                    baglanti.Open();

                    string sorgu = @"UPDATE ""Kisi""
            SET ""ad"" = @ad,
                ""soyad"" = @soyad,
                ""telNo"" = @telefon,
                ""eposta"" = NULLIF(@eposta, '')
            WHERE ""kisiNo"" = @no";

                    NpgsqlCommand komut =
                        new NpgsqlCommand(sorgu, baglanti);

                    komut.Parameters.AddWithValue("@ad", txtAd.Text.Trim());
                    komut.Parameters.AddWithValue("@soyad", txtSoyad.Text.Trim());
                    komut.Parameters.AddWithValue("@telefon", txtTelefon.Text.Trim());
                    komut.Parameters.AddWithValue("@eposta", txtEposta.Text.Trim());
                    komut.Parameters.AddWithValue("@no", seciliMusteriNo);

                    komut.ExecuteNonQuery();
                }

                MusterileriListele();
                HayvanSecenekleriniDoldur();
                IrklariListele();
                HayvanlariListele();
                MessageBox.Show("Musteri basariyla guncellendi.");
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message);
            }
        }

        private void btnMusteriSil_Click(object sender, EventArgs e)
        {
            if (seciliMusteriNo == 0)
            {
                MessageBox.Show("Lutfen bir musteri seciniz.");
                return;
            }

            DialogResult cevap = MessageBox.Show(
                "Secilen musteriyi silmek istiyor musunuz?",
                "Silme Onayi",
                MessageBoxButtons.YesNo,
                MessageBoxIcon.Warning);

            if (cevap != DialogResult.Yes)
            {
                return;
            }

            try
            {
                using (var baglanti = Veritabani.BaglantiOlustur())
                {
                    baglanti.Open();

                    using (var islem = baglanti.BeginTransaction())
                    {
                        string sorgu = @"DELETE FROM ""Musteri""
                             WHERE ""kisiNo"" = @no";

                        NpgsqlCommand komut =
                            new NpgsqlCommand(sorgu, baglanti, islem);

                        komut.Parameters.AddWithValue("@no", seciliMusteriNo);

                        if (komut.ExecuteNonQuery() == 0)
                        {
                            throw new Exception("Musteri bulunamadi.");
                        }

                        string sorgu2 = @"DELETE FROM ""Kisi""
                              WHERE ""kisiNo"" = @no";

                        NpgsqlCommand komut2 =
                            new NpgsqlCommand(sorgu2, baglanti, islem);

                        komut2.Parameters.AddWithValue("@no", seciliMusteriNo);
                        komut2.ExecuteNonQuery();

                        islem.Commit();
                    }
                }

                MusterileriListele();
                HayvanSecenekleriniDoldur();
                IrklariListele();
                HayvanlariListele();

                txtAd.Clear();
                txtSoyad.Clear();
                txtTelefon.Clear();
                txtEposta.Clear();

                MessageBox.Show("Musteri basariyla silindi.");
            }
            catch (PostgresException ex) when (ex.SqlState == "23503")
            {
                MessageBox.Show("Baglantili kayitlari olan musteri silinemez.");
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message);
            }
        }

        private void btnMusteriAra_Click(object sender, EventArgs e)
        {
            MusterileriListele(txtAd.Text.Trim());

        }
        private void HayvanlariListele(string aranan = "")
        {
            try
            {
                using (var baglanti = Veritabani.BaglantiOlustur())
                {
                    baglanti.Open();

                    string sorgu = @"SELECT h.""hayvanNo"",
                h.""ad"", h.""cinsiyet"", h.""dogumTarihi"",
                t.""turAdi"", i.""irkAdi"",
                CONCAT(k.""ad"", ' ', k.""soyad"") AS sahip,
                h.""musteriNo"", h.""turNo"", h.""irkNo""
                FROM ""Hayvan"" h
                INNER JOIN ""Kisi"" k
                ON h.""musteriNo"" = k.""kisiNo""
                INNER JOIN ""HayvanTuru"" t
                ON h.""turNo"" = t.""turNo""
                INNER JOIN ""HayvanIrki"" i
                ON h.""irkNo"" = i.""irkNo""
                WHERE h.""ad"" ILIKE @aranan
                ORDER BY h.""hayvanNo""";

                    using var adapter =
                        new NpgsqlDataAdapter(sorgu, baglanti);

                    adapter.SelectCommand!.Parameters.AddWithValue(
    "@aranan", "%" + aranan + "%");

                    DataTable tablo = new DataTable();
                    adapter.Fill(tablo);

                    dgvHayvanlar.DataSource = tablo;
                    dgvHayvanlar.Columns["musteriNo"]!.Visible = false;
                    dgvHayvanlar.Columns["turNo"]!.Visible = false;
                    dgvHayvanlar.Columns["irkNo"]!.Visible = false;

                    seciliHayvanNo = 0;
                    dgvHayvanlar.ClearSelection();
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message);
            }
        }

        private void label7_Click(object sender, EventArgs e)
        {

        }

        private void label8_Click(object sender, EventArgs e)
        {

        }

        private void HayvanSecenekleriniDoldur()
        {
            try
            {
                using (var baglanti = Veritabani.BaglantiOlustur())
                {
                    baglanti.Open();

                    string musteriSorgu = @"SELECT k.""kisiNo"",
                CONCAT(k.""ad"", ' ', k.""soyad"") AS adsoyad
                FROM ""Kisi"" k
                INNER JOIN ""Musteri"" m
                ON k.""kisiNo"" = m.""kisiNo""";

                    using var adapter1 =
                        new NpgsqlDataAdapter(musteriSorgu, baglanti);

                    DataTable musteriler = new DataTable();
                    adapter1.Fill(musteriler);

                    cmbMusteri.DisplayMember = "adsoyad";
                    cmbMusteri.ValueMember = "kisiNo";
                    cmbMusteri.DataSource = musteriler;

                    string turSorgu = @"SELECT * FROM ""HayvanTuru""";

                    using var adapter2 =
                        new NpgsqlDataAdapter(turSorgu, baglanti);

                    DataTable turler = new DataTable();
                    adapter2.Fill(turler);

                    cmbTur.DisplayMember = "turAdi";
                    cmbTur.ValueMember = "turNo";
                    cmbTur.DataSource = turler;

                    cmbCinsiyet.Items.Clear();
                    cmbCinsiyet.Items.Add("Disi");
                    cmbCinsiyet.Items.Add("Erkek");
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message);
            }
        }

        private void IrklariListele()
        {
            if (cmbTur.SelectedValue is not int turNo)
                return;

            try
            {
                using (var baglanti = Veritabani.BaglantiOlustur())
                {
                    baglanti.Open();

                    string sorgu = @"SELECT ""irkNo"", ""irkAdi""
                FROM ""HayvanIrki""
                WHERE ""turNo"" = @turNo";

                    using var adapter =
                        new NpgsqlDataAdapter(sorgu, baglanti);

                    adapter.SelectCommand!.Parameters
                        .AddWithValue("@turNo", turNo);

                    DataTable tablo = new DataTable();
                    adapter.Fill(tablo);

                    cmbIrk.DisplayMember = "irkAdi";
                    cmbIrk.ValueMember = "irkNo";
                    cmbIrk.DataSource = tablo;
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message);
            }
        }

        private void btnHayvanEkle_Click(object sender, EventArgs e)
        {
            if (txtHayvanAdi.Text.Trim() == "" ||
    cmbMusteri.SelectedIndex == -1 ||
    cmbTur.SelectedIndex == -1 ||
    cmbIrk.SelectedIndex == -1 ||
    cmbCinsiyet.SelectedIndex == -1)
            {
                MessageBox.Show("Lutfen tum alanlari doldurunuz.");
                return;
            }

            if (dtpDogumTarihi.Value.Date > DateTime.Today)
            {
                MessageBox.Show("Dogum tarihi gelecekte olamaz.");
                return;
            }

            try
            {
                using (var baglanti = Veritabani.BaglantiOlustur())
                {
                    baglanti.Open();

                    string sorgu = @"INSERT INTO ""Hayvan""
            (""musteriNo"", ""turNo"", ""irkNo"",
             ""ad"", ""cinsiyet"", ""dogumTarihi"")
            VALUES (@musteri, @tur, @irk,
                    @ad, @cinsiyet, @tarih)";

                    using var komut = new NpgsqlCommand(sorgu, baglanti);

                    komut.Parameters.AddWithValue("@musteri",
                        Convert.ToInt32(cmbMusteri.SelectedValue));

                    komut.Parameters.AddWithValue("@tur",
                        Convert.ToInt32(cmbTur.SelectedValue));

                    komut.Parameters.AddWithValue("@irk",
                        Convert.ToInt32(cmbIrk.SelectedValue));

                    komut.Parameters.AddWithValue("@ad",
                        txtHayvanAdi.Text.Trim());

                    komut.Parameters.AddWithValue("@cinsiyet",
                        cmbCinsiyet.Text);

                    komut.Parameters.AddWithValue("@tarih",
                        NpgsqlTypes.NpgsqlDbType.Date,
                        dtpDogumTarihi.Value.Date);

                    komut.ExecuteNonQuery();
                }

                HayvanlariListele();
                txtHayvanAdi.Clear();

                MessageBox.Show("Hayvan basariyla eklendi.");
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message);
            }
        }

        private void dgvHayvanlar_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex >= 0)
            {
                var satir = dgvHayvanlar.Rows[e.RowIndex];

                seciliHayvanNo = Convert.ToInt32(
                    satir.Cells["hayvanNo"].Value);

                txtHayvanAdi.Text =
                    satir.Cells["ad"].Value?.ToString() ?? "";

                cmbMusteri.SelectedValue =
                    satir.Cells["musteriNo"].Value;

                cmbTur.SelectedValue =
                    satir.Cells["turNo"].Value;

                cmbIrk.SelectedValue =
                    satir.Cells["irkNo"].Value;

                cmbCinsiyet.SelectedItem =
                    satir.Cells["cinsiyet"].Value?.ToString();

                if (DateTime.TryParse(
                    satir.Cells["dogumTarihi"].Value?.ToString(),
                    out DateTime tarih))
                {
                    dtpDogumTarihi.Value = tarih;
                }
            }
        }

        private void btnHayvanGuncelle_Click(object sender, EventArgs e)
        {
            if (seciliHayvanNo == 0)
            {
                MessageBox.Show("Lutfen bir hayvan seciniz.");
                return;
            }

            if (txtHayvanAdi.Text.Trim() == "" ||
                cmbMusteri.SelectedIndex == -1 ||
                cmbTur.SelectedIndex == -1 ||
                cmbIrk.SelectedIndex == -1 ||
                cmbCinsiyet.SelectedIndex == -1)
            {
                MessageBox.Show("Lutfen tum alanlari doldurunuz.");
                return;
            }

            if (dtpDogumTarihi.Value.Date > DateTime.Today)
            {
                MessageBox.Show("Dogum tarihi gelecekte olamaz.");
                return;
            }

            try
            {
                using (var baglanti = Veritabani.BaglantiOlustur())
                {
                    baglanti.Open();

                    string sorgu = @"UPDATE ""Hayvan""
            SET ""musteriNo"" = @musteri,
                ""turNo"" = @tur,
                ""irkNo"" = @irk,
                ""ad"" = @ad,
                ""cinsiyet"" = @cinsiyet,
                ""dogumTarihi"" = @tarih
            WHERE ""hayvanNo"" = @no";

                    using var komut = new NpgsqlCommand(sorgu, baglanti);

                    komut.Parameters.AddWithValue("@musteri",
                        Convert.ToInt32(cmbMusteri.SelectedValue));

                    komut.Parameters.AddWithValue("@tur",
                        Convert.ToInt32(cmbTur.SelectedValue));

                    komut.Parameters.AddWithValue("@irk",
                        Convert.ToInt32(cmbIrk.SelectedValue));

                    komut.Parameters.AddWithValue("@ad",
                        txtHayvanAdi.Text.Trim());

                    komut.Parameters.AddWithValue("@cinsiyet",
                        cmbCinsiyet.Text);

                    komut.Parameters.AddWithValue("@tarih",
                        NpgsqlTypes.NpgsqlDbType.Date,
                        dtpDogumTarihi.Value.Date);

                    komut.Parameters.AddWithValue("@no", seciliHayvanNo);

                    if (komut.ExecuteNonQuery() == 0)
                    {
                        MessageBox.Show("Hayvan bulunamadi.");
                        return;
                    }
                }

                HayvanlariListele();
                MessageBox.Show("Hayvan basariyla guncellendi.");
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message);
            }
        }

        private void btnHayvanSil_Click(object sender, EventArgs e)
        {
            if (seciliHayvanNo == 0)
            {
                MessageBox.Show("Lutfen bir hayvan seciniz.");
                return;
            }

            DialogResult sonuc = MessageBox.Show(
                "Secilen hayvani silmek istiyor musunuz?",
                "Silme Onayi",
                MessageBoxButtons.YesNo,
                MessageBoxIcon.Warning);

            if (sonuc != DialogResult.Yes)
                return;

            try
            {
                using (var baglanti = Veritabani.BaglantiOlustur())
                {
                    baglanti.Open();

                    string sorgu = @"DELETE FROM ""Hayvan""
                         WHERE ""hayvanNo"" = @no";

                    using var komut = new NpgsqlCommand(sorgu, baglanti);

                    komut.Parameters.AddWithValue("@no", seciliHayvanNo);

                    if (komut.ExecuteNonQuery() == 0)
                    {
                        MessageBox.Show("Hayvan bulunamadi.");
                        return;
                    }
                }

                HayvanlariListele();
                txtHayvanAdi.Clear();

                MessageBox.Show("Hayvan basariyla silindi.");
            }
            catch (PostgresException ex) when (ex.SqlState == "23503")
            {
                MessageBox.Show("Baglantili kayitlari olan hayvan silinemez.");
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message);
            }
        }

        private void btnHayvanAra_Click(object sender, EventArgs e)
        {
            HayvanlariListele(txtHayvanAdi.Text.Trim());
        }
    }
}
