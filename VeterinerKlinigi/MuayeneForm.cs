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
    public partial class MuayeneForm : Form
    {
        private int seciliMuayeneNo = 0;
        private int seciliReceteNo = 0;
        public MuayeneForm()
        {
            InitializeComponent();
            MuayeneleriListele();
            ReceteSecenekleriniDoldur();
            MuayeneSecenekleriniDoldur();
            ReceteleriListele();
            ReceteSecenekleriniDoldur();

            cmbHayvan.SelectedIndexChanged +=
                (s, e) => MuayeneRandevulariniDoldur();

            cmbVeteriner.SelectedIndexChanged +=
                (s, e) => MuayeneRandevulariniDoldur();

            cmbGirisTuru.SelectedIndexChanged +=
                (s, e) => MuayeneRandevulariniDoldur();

            MuayeneRandevulariniDoldur();
        }

        private void label15_Click(object sender, EventArgs e)
        {

        }

        private void MuayeneleriListele(string aranan = "")
        {
            try
            {
                using (var baglanti = Veritabani.BaglantiOlustur())
                {
                    baglanti.Open();

                    string sorgu = @"SELECT m.""muayeneNo"",
                    h.ad AS hayvan,
                    CONCAT(k.ad, ' ', k.soyad) AS veteriner,
                    m.""girisTuru"",
                    m.""randevuNo"",
                    m.""muayeneZamani"",
                    m.sikayet,
                    m.teshis,
                    m.kilo,
                    m.""muayeneUcreti""::numeric AS ucret,
                    m.""hayvanNo"",
                    m.""veterinerNo""
                    FROM ""Muayene"" m
                    INNER JOIN ""Hayvan"" h
                        ON m.""hayvanNo"" = h.""hayvanNo""
                    INNER JOIN ""Kisi"" k
                        ON m.""veterinerNo"" = k.""kisiNo""
                    WHERE h.ad ILIKE @aranan
                    ORDER BY m.""muayeneNo""";

                    using var adapter =
                        new NpgsqlDataAdapter(sorgu, baglanti);

                    DataTable tablo = new DataTable();
                    adapter.SelectCommand!.Parameters.AddWithValue(
                    "@aranan", "%" + aranan + "%");
                    adapter.Fill(tablo);

                    dgvMuayeneler.DataSource = tablo;
                    dgvMuayeneler.Columns["hayvanNo"]!.Visible = false;
                    dgvMuayeneler.Columns["veterinerNo"]!.Visible = false;
                    seciliMuayeneNo = 0;
                    dgvMuayeneler.ClearSelection();
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message);
            }
        }

        private void MuayeneSecenekleriniDoldur()
        {
            try
            {
                using (var baglanti = Veritabani.BaglantiOlustur())
                {
                    baglanti.Open();

                    // Hayvanlar
                    string hayvanSorgu = @"SELECT ""hayvanNo"", ad
                                   FROM ""Hayvan""";

                    using var adapter1 =
                        new NpgsqlDataAdapter(hayvanSorgu, baglanti);

                    DataTable hayvanlar = new DataTable();
                    adapter1.Fill(hayvanlar);

                    cmbHayvan.DisplayMember = "ad";
                    cmbHayvan.ValueMember = "hayvanNo";
                    cmbHayvan.DataSource = hayvanlar;

                    // Veterinerler
                    string veterinerSorgu = @"SELECT k.""kisiNo"",
                CONCAT(k.ad, ' ', k.soyad) AS adsoyad
                FROM ""Kisi"" k
                INNER JOIN ""Veteriner"" v
                ON k.""kisiNo"" = v.""kisiNo""";

                    using var adapter2 =
                        new NpgsqlDataAdapter(veterinerSorgu, baglanti);

                    DataTable veterinerler = new DataTable();
                    adapter2.Fill(veterinerler);

                    cmbVeteriner.DisplayMember = "adsoyad";
                    cmbVeteriner.ValueMember = "kisiNo";
                    cmbVeteriner.DataSource = veterinerler;

                    // Giris turleri
                    cmbGirisTuru.Items.Clear();
                    cmbGirisTuru.Items.Add("Randevulu");
                    cmbGirisTuru.Items.Add("Randevusuz");
                    cmbGirisTuru.Items.Add("Acil");

                    cmbGirisTuru.SelectedIndex = 1;
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message);
            }
        }

        private void MuayeneRandevulariniDoldur()
        {
            cmbRandevu.DataSource = null;

            cmbRandevu.Enabled =
                cmbGirisTuru.Text == "Randevulu";

            if (!cmbRandevu.Enabled)
                return;

            if (cmbHayvan.SelectedValue is not int hayvanNo ||
                cmbVeteriner.SelectedValue is not int veterinerNo)
                return;

            try
            {
                using (var baglanti = Veritabani.BaglantiOlustur())
                {
                    baglanti.Open();

                    string sorgu = @"SELECT ""randevuNo"",
                TO_CHAR(""randevuZamani"",
                'DD.MM.YYYY HH24:MI') AS zaman
                FROM ""Randevu""
                WHERE ""hayvanNo"" = @hayvan
                AND ""veterinerNo"" = @veteriner
                AND durum <> 'Iptal'
                ORDER BY ""randevuZamani""";

                    using var adapter =
                        new NpgsqlDataAdapter(sorgu, baglanti);

                    adapter.SelectCommand!.Parameters
                        .AddWithValue("@hayvan", hayvanNo);

                    adapter.SelectCommand!.Parameters
                        .AddWithValue("@veteriner", veterinerNo);

                    DataTable tablo = new DataTable();
                    adapter.Fill(tablo);

                    cmbRandevu.DisplayMember = "zaman";
                    cmbRandevu.ValueMember = "randevuNo";
                    cmbRandevu.DataSource = tablo;
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message);
            }
        }

        private void btnMuayeneEkle_Click(object sender, EventArgs e)
        {
            if (cmbHayvan.SelectedIndex == -1 ||
    cmbVeteriner.SelectedIndex == -1 ||
    cmbGirisTuru.SelectedIndex == -1 ||
    txtSikayet.Text.Trim() == "")
            {
                MessageBox.Show("Zorunlu alanlari doldurunuz.");
                return;
            }

            if (!decimal.TryParse(txtMuayeneUcreti.Text,
                out decimal ucret) || ucret <= 0)
            {
                MessageBox.Show("Gecerli bir muayene ucreti giriniz.");
                return;
            }

            object kilo = DBNull.Value;

            if (txtKilo.Text.Trim() != "")
            {
                if (!decimal.TryParse(txtKilo.Text,
                    out decimal girilenKilo) || girilenKilo <= 0)
                {
                    MessageBox.Show("Gecerli bir kilo giriniz.");
                    return;
                }

                kilo = girilenKilo;
            }

            object randevuNo = DBNull.Value;

            if (cmbGirisTuru.Text == "Randevulu")
            {
                if (cmbRandevu.SelectedIndex == -1)
                {
                    MessageBox.Show("Lutfen bir randevu seciniz.");
                    return;
                }

                randevuNo = Convert.ToInt32(cmbRandevu.SelectedValue);
            }

            try
            {
                using (var baglanti = Veritabani.BaglantiOlustur())
                {
                    baglanti.Open();

                    string sorgu = @"INSERT INTO ""Muayene""
            (""hayvanNo"", ""veterinerNo"", ""randevuNo"",
             ""muayeneZamani"", ""girisTuru"",
             sikayet, teshis, kilo, ""muayeneUcreti"")
            VALUES
            (@hayvan, @veteriner, @randevu,
             @zaman, @giris, @sikayet, NULLIF(@teshis, ''),
             @kilo, CAST(@ucret AS money))";

                    using var komut = new NpgsqlCommand(sorgu, baglanti);

                    komut.Parameters.AddWithValue("@hayvan",
                        Convert.ToInt32(cmbHayvan.SelectedValue));

                    komut.Parameters.AddWithValue("@veteriner",
                        Convert.ToInt32(cmbVeteriner.SelectedValue));

                    komut.Parameters.AddWithValue("@randevu",
                        NpgsqlTypes.NpgsqlDbType.Integer, randevuNo);

                    komut.Parameters.AddWithValue("@zaman",
                        NpgsqlTypes.NpgsqlDbType.Timestamp,
                        dtpMuayeneZamani.Value);

                    komut.Parameters.AddWithValue("@giris",
                        cmbGirisTuru.Text);

                    komut.Parameters.AddWithValue("@sikayet",
                        txtSikayet.Text.Trim());

                    komut.Parameters.AddWithValue("@teshis",
                        txtTeshis.Text.Trim());

                    komut.Parameters.AddWithValue("@kilo",
                        NpgsqlTypes.NpgsqlDbType.Numeric, kilo);

                    komut.Parameters.AddWithValue("@ucret", ucret);

                    komut.ExecuteNonQuery();
                }

                MuayeneleriListele();

                MessageBox.Show("Muayene basariyla eklendi.");
            }
            catch (PostgresException ex) when (ex.SqlState == "23505")
            {
                if (ex.ConstraintName == "MuayeneZamanKontrol")
                {
                    MessageBox.Show("Veterinerin bu saatte baska bir muayenesi var.");
                }
                else if (ex.ConstraintName == "Muayene_randevuNo_key")
                {
                    MessageBox.Show("Bu randevuya ait bir muayene zaten mevcut.");
                }
                else
                {
                    MessageBox.Show(ex.MessageText);
                }
            }
            catch (PostgresException ex)
            {
                MessageBox.Show(ex.MessageText);
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message);
            }
        }

        private void dgvMuayeneler_CellClick(
     object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex >= 0)
            {
                var satir = dgvMuayeneler.Rows[e.RowIndex];

                seciliMuayeneNo = Convert.ToInt32(
                    satir.Cells["muayeneNo"].Value);

                cmbHayvan.SelectedValue =
                    satir.Cells["hayvanNo"].Value;

                cmbVeteriner.SelectedValue =
                    satir.Cells["veterinerNo"].Value;

                cmbGirisTuru.SelectedItem =
                    satir.Cells["girisTuru"].Value?.ToString();

                MuayeneRandevulariniDoldur();

                if (satir.Cells["randevuNo"].Value != DBNull.Value)
                {
                    cmbRandevu.SelectedValue =
                        satir.Cells["randevuNo"].Value;
                }

                dtpMuayeneZamani.Value = Convert.ToDateTime(
                    satir.Cells["muayeneZamani"].Value);

                txtSikayet.Text =
                    satir.Cells["sikayet"].Value?.ToString() ?? "";

                txtTeshis.Text =
                    satir.Cells["teshis"].Value?.ToString() ?? "";

                txtKilo.Text =
                    satir.Cells["kilo"].Value?.ToString() ?? "";

                txtMuayeneUcreti.Text =
                    satir.Cells["ucret"].Value?.ToString() ?? "";
            }
        }

        private void btnMuayeneSil_Click(object sender, EventArgs e)
        {
            if (seciliMuayeneNo == 0)
            {
                MessageBox.Show("Lutfen bir muayene seciniz.");
                return;
            }

            DialogResult sonuc = MessageBox.Show(
                "Secilen muayeneyi silmek istiyor musunuz?",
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

                    string sorgu = @"DELETE FROM ""Muayene""
            WHERE ""muayeneNo"" = @no";

                    using var komut = new NpgsqlCommand(sorgu, baglanti);

                    komut.Parameters.AddWithValue("@no",
                        seciliMuayeneNo);

                    if (komut.ExecuteNonQuery() == 0)
                    {
                        MessageBox.Show("Muayene bulunamadi.");
                        return;
                    }
                }

                MuayeneleriListele();

                MessageBox.Show("Muayene basariyla silindi.");
            }
            catch (PostgresException ex) when (ex.SqlState == "23503")
            {
                MessageBox.Show("Baglantili kayitlari olan muayene silinemez.");
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message);
            }
        }

        private void btnMuayeneGuncelle_Click(object sender, EventArgs e)
        {
            if (seciliMuayeneNo == 0)
            {
                MessageBox.Show("Lutfen bir muayene seciniz.");
                return;
            }

            if (cmbHayvan.SelectedIndex == -1 ||
                cmbVeteriner.SelectedIndex == -1 ||
                cmbGirisTuru.SelectedIndex == -1 ||
                txtSikayet.Text.Trim() == "")
            {
                MessageBox.Show("Zorunlu alanlari doldurunuz.");
                return;
            }

            if (!decimal.TryParse(txtMuayeneUcreti.Text,
                out decimal ucret) || ucret <= 0)
            {
                MessageBox.Show("Gecerli bir muayene ucreti giriniz.");
                return;
            }

            object kilo = DBNull.Value;

            if (txtKilo.Text.Trim() != "")
            {
                if (!decimal.TryParse(txtKilo.Text,
                    out decimal girilenKilo) || girilenKilo <= 0)
                {
                    MessageBox.Show("Gecerli bir kilo giriniz.");
                    return;
                }

                kilo = girilenKilo;
            }

            object randevuNo = DBNull.Value;

            if (cmbGirisTuru.Text == "Randevulu")
            {
                if (cmbRandevu.SelectedIndex == -1)
                {
                    MessageBox.Show("Lutfen bir randevu seciniz.");
                    return;
                }

                randevuNo = Convert.ToInt32(cmbRandevu.SelectedValue);
            }

            try
            {
                using (var baglanti = Veritabani.BaglantiOlustur())
                {
                    baglanti.Open();

                    string sorgu = @"UPDATE ""Muayene""
            SET ""hayvanNo"" = @hayvan,
                ""veterinerNo"" = @veteriner,
                ""randevuNo"" = @randevu,
                ""muayeneZamani"" = @zaman,
                ""girisTuru"" = @giris,
                sikayet = @sikayet,
                teshis = NULLIF(@teshis, ''),
                kilo = @kilo,
                ""muayeneUcreti"" = CAST(@ucret AS money)
            WHERE ""muayeneNo"" = @no";

                    using var komut = new NpgsqlCommand(sorgu, baglanti);

                    komut.Parameters.AddWithValue("@hayvan",
                        Convert.ToInt32(cmbHayvan.SelectedValue));

                    komut.Parameters.AddWithValue("@veteriner",
                        Convert.ToInt32(cmbVeteriner.SelectedValue));

                    komut.Parameters.AddWithValue("@randevu",
                        NpgsqlTypes.NpgsqlDbType.Integer, randevuNo);

                    komut.Parameters.AddWithValue("@zaman",
                        NpgsqlTypes.NpgsqlDbType.Timestamp,
                        dtpMuayeneZamani.Value);

                    komut.Parameters.AddWithValue("@giris",
                        cmbGirisTuru.Text);

                    komut.Parameters.AddWithValue("@sikayet",
                        txtSikayet.Text.Trim());

                    komut.Parameters.AddWithValue("@teshis",
                        txtTeshis.Text.Trim());

                    komut.Parameters.AddWithValue("@kilo",
                        NpgsqlTypes.NpgsqlDbType.Numeric, kilo);

                    komut.Parameters.AddWithValue("@ucret", ucret);

                    komut.Parameters.AddWithValue("@no",
                        seciliMuayeneNo);

                    if (komut.ExecuteNonQuery() == 0)
                    {
                        MessageBox.Show("Muayene bulunamadi.");
                        return;
                    }
                }

                MuayeneleriListele();

                MessageBox.Show("Muayene basariyla guncellendi.");
            }
            catch (PostgresException ex) when (ex.SqlState == "23505")
            {
                if (ex.ConstraintName == "MuayeneZamanKontrol")
                {
                    MessageBox.Show("Veterinerin bu saatte baska bir muayenesi var.");
                }
                else if (ex.ConstraintName == "Muayene_randevuNo_key")
                {
                    MessageBox.Show("Bu randevuya ait bir muayene zaten mevcut.");
                }
                else
                {
                    MessageBox.Show(ex.MessageText);
                }
            }
            catch (PostgresException ex)
            {
                MessageBox.Show(ex.MessageText);
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message);
            }
        }

        private void btnMuayeneSayisi_Click(object sender, EventArgs e)
        {
            if (cmbVeteriner.SelectedIndex == -1)
            {
                MessageBox.Show("Lutfen bir veteriner seciniz.");
                return;
            }

            try
            {
                using (var baglanti = Veritabani.BaglantiOlustur())
                {
                    baglanti.Open();

                    string sorgu = @"SELECT ""VeterinerMuayeneSayisi""(@no)";

                    using var komut = new NpgsqlCommand(sorgu, baglanti);

                    komut.Parameters.AddWithValue("@no",
                        Convert.ToInt32(cmbVeteriner.SelectedValue));

                    long sayi = Convert.ToInt64(komut.ExecuteScalar());

                    MessageBox.Show("Toplam muayene sayisi: " + sayi);
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message);
            }
        }

        private void btnMuayeneAra_Click(object sender, EventArgs e)
        {
            MuayeneleriListele(txtMuayeneAra.Text.Trim());
        }

        private void btnReceteyeIlacEkle_Click(object sender, EventArgs e)
        {
            if (seciliReceteNo == 0)
            {
                MessageBox.Show("Lutfen bir recete seciniz.");
                return;
            }

            if (cmbIlac.SelectedIndex == -1)
            {
                MessageBox.Show("Lutfen bir ilac seciniz.");
                return;
            }

            try
            {
                using (var baglanti = Veritabani.BaglantiOlustur())
                {
                    baglanti.Open();

                    string sorgu = @"INSERT INTO ""ReceteDetay""
            (""receteNo"", ""ilacNo"", miktar,
             ""kullanimAciklamasi"")
            VALUES (@recete, @ilac, @miktar,
                    NULLIF(@aciklama, ''))";

                    using var komut = new NpgsqlCommand(sorgu, baglanti);

                    komut.Parameters.AddWithValue("@recete",
                        seciliReceteNo);

                    komut.Parameters.AddWithValue("@ilac",
                        Convert.ToInt32(cmbIlac.SelectedValue));

                    komut.Parameters.AddWithValue("@miktar",
                        Convert.ToInt32(nudMiktar.Value));

                    komut.Parameters.AddWithValue("@aciklama",
                        txtKullanimAciklamasi.Text.Trim());

                    komut.ExecuteNonQuery();
                }

                ReceteDetaylariniListele();

                MessageBox.Show("Ilac receteye eklendi.");
            }
            catch (PostgresException ex) when (ex.SqlState == "23505")
            {
                MessageBox.Show("Bu ilac recetede zaten mevcut.");
            }
            catch (PostgresException ex)
            {
                MessageBox.Show(ex.MessageText);
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message);
            }
        }

        private void ReceteleriListele()
        {
            try
            {
                using (var baglanti = Veritabani.BaglantiOlustur())
                {
                    baglanti.Open();

                    string sorgu = @"SELECT r.""receteNo"",
                r.""muayeneNo"",
                h.ad AS hayvan,
                r.""receteTarihi""
                FROM ""Recete"" r
                INNER JOIN ""Muayene"" m
                    ON r.""muayeneNo"" = m.""muayeneNo""
                INNER JOIN ""Hayvan"" h
                    ON m.""hayvanNo"" = h.""hayvanNo""
                ORDER BY r.""receteNo""";

                    using var adapter =
                        new NpgsqlDataAdapter(sorgu, baglanti);

                    DataTable tablo = new DataTable();
                    adapter.Fill(tablo);

                    dgvReceteler.DataSource = tablo;
                    dgvReceteler.ClearSelection();
                    seciliReceteNo = 0;
                    dgvReceteDetaylari.DataSource = null;
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message);
            }
        }
        private void ReceteSecenekleriniDoldur()
        {
            try
            {
                using (var baglanti = Veritabani.BaglantiOlustur())
                {
                    baglanti.Open();

                    // Muayeneler
                    string muayeneSorgu = @"SELECT m.""muayeneNo"",
                CONCAT(m.""muayeneNo"", ' - ', h.ad) AS bilgi
                FROM ""Muayene"" m
                INNER JOIN ""Hayvan"" h
                    ON m.""hayvanNo"" = h.""hayvanNo""
                ORDER BY m.""muayeneNo""";

                    using var adapter1 =
                        new NpgsqlDataAdapter(muayeneSorgu, baglanti);

                    DataTable muayeneler = new DataTable();
                    adapter1.Fill(muayeneler);

                    cmbMuayene.DisplayMember = "bilgi";
                    cmbMuayene.ValueMember = "muayeneNo";
                    cmbMuayene.DataSource = muayeneler;

                    // Ilaclar
                    string ilacSorgu = @"SELECT ""ilacNo"", ""ilacAdi""
                                  FROM ""Ilac""";

                    using var adapter2 =
                        new NpgsqlDataAdapter(ilacSorgu, baglanti);

                    DataTable ilaclar = new DataTable();
                    adapter2.Fill(ilaclar);

                    cmbIlac.DisplayMember = "ilacAdi";
                    cmbIlac.ValueMember = "ilacNo";
                    cmbIlac.DataSource = ilaclar;

                    nudMiktar.Minimum = 1;
                    nudMiktar.Maximum = 10000;
                    nudMiktar.Value = 1;
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message);
            }
        }

        private void btnReceteEkle_Click(object sender, EventArgs e)
        {
            if (cmbMuayene.SelectedIndex == -1)
            {
                MessageBox.Show("Lutfen bir muayene seciniz.");
                return;
            }

            try
            {
                using (var baglanti = Veritabani.BaglantiOlustur())
                {
                    baglanti.Open();

                    string sorgu = @"INSERT INTO ""Recete""
            (""muayeneNo"", ""receteTarihi"")
            VALUES (@muayene, @tarih)";

                    using var komut = new NpgsqlCommand(sorgu, baglanti);

                    komut.Parameters.AddWithValue("@muayene",
                        Convert.ToInt32(cmbMuayene.SelectedValue));

                    komut.Parameters.AddWithValue("@tarih",
                        NpgsqlTypes.NpgsqlDbType.Date,
                        dtpReceteTarihi.Value.Date);

                    komut.ExecuteNonQuery();
                }

                ReceteleriListele();

                MessageBox.Show("Recete basariyla olusturuldu.");
            }
            catch (PostgresException ex) when (ex.SqlState == "23505")
            {
                MessageBox.Show("Bu muayeneye ait bir recete zaten mevcut.");
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message);
            }
        }

        private void ReceteDetaylariniListele()
        {
            try
            {
                using (var baglanti = Veritabani.BaglantiOlustur())
                {
                    baglanti.Open();

                    string sorgu = @"SELECT d.""ilacNo"",
                i.""ilacAdi"",
                d.miktar,
                d.""kullanimAciklamasi""
                FROM ""ReceteDetay"" d
                INNER JOIN ""Ilac"" i
                    ON d.""ilacNo"" = i.""ilacNo""
                WHERE d.""receteNo"" = @no";

                    using var adapter =
                        new NpgsqlDataAdapter(sorgu, baglanti);

                    adapter.SelectCommand!.Parameters.AddWithValue(
                        "@no", seciliReceteNo);

                    DataTable tablo = new DataTable();
                    adapter.Fill(tablo);

                    dgvReceteDetaylari.DataSource = tablo;
                    dgvReceteDetaylari.ClearSelection();
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message);
            }
        }

        private void dgvReceteler_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex >= 0)
            {
                seciliReceteNo = Convert.ToInt32(
                    dgvReceteler.Rows[e.RowIndex]
                    .Cells["receteNo"].Value);

                cmbMuayene.SelectedValue =
                dgvReceteler.Rows[e.RowIndex]
                .Cells["muayeneNo"].Value;

                var tarih = dgvReceteler.Rows[e.RowIndex]
.Cells["receteTarihi"].Value;

                if (tarih is DateOnly gun)
                {
                    dtpReceteTarihi.Value =
                        gun.ToDateTime(TimeOnly.MinValue);
                }
                else
                {
                    dtpReceteTarihi.Value = Convert.ToDateTime(tarih);
                }

                ReceteDetaylariniListele();
            }
        }

        private void btnRecetedenIlacSil_Click(object sender, EventArgs e)
        {
            if (seciliReceteNo == 0 ||
    dgvReceteDetaylari.SelectedRows.Count == 0)
            {
                MessageBox.Show("Lutfen cikarilacak ilaci seciniz.");
                return;
            }

            int ilacNo = Convert.ToInt32(
                dgvReceteDetaylari.SelectedRows[0]
                .Cells["ilacNo"].Value);

            try
            {
                using (var baglanti = Veritabani.BaglantiOlustur())
                {
                    baglanti.Open();

                    string sorgu = @"DELETE FROM ""ReceteDetay""
            WHERE ""receteNo"" = @recete
            AND ""ilacNo"" = @ilac";

                    using var komut = new NpgsqlCommand(sorgu, baglanti);

                    komut.Parameters.AddWithValue("@recete",
                        seciliReceteNo);

                    komut.Parameters.AddWithValue("@ilac", ilacNo);

                    if (komut.ExecuteNonQuery() == 0)
                    {
                        MessageBox.Show("Kayit bulunamadi.");
                        return;
                    }
                }

                ReceteDetaylariniListele();

                MessageBox.Show("Ilac receteden cikarildi.");
            }
            catch (PostgresException ex)
            {
                MessageBox.Show(ex.MessageText);
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message);
            }
        }

        private void btnReceteSil_Click(object sender, EventArgs e)
        {
            if (seciliReceteNo == 0)
            {
                MessageBox.Show("Lutfen bir recete seciniz.");
                return;
            }

            DialogResult sonuc = MessageBox.Show(
                "Secilen receteyi silmek istiyor musunuz?",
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

                    string sorgu = @"DELETE FROM ""Recete""
            WHERE ""receteNo"" = @no";

                    using var komut = new NpgsqlCommand(sorgu, baglanti);

                    komut.Parameters.AddWithValue("@no", seciliReceteNo);

                    if (komut.ExecuteNonQuery() == 0)
                    {
                        MessageBox.Show("Recete bulunamadi.");
                        return;
                    }
                }

                ReceteleriListele();

                MessageBox.Show("Recete basariyla silindi.");
            }
            catch (PostgresException ex) when (ex.SqlState == "23503")
            {
                MessageBox.Show("Baglantili kayitlari olan recete silinemez.");
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message);
            }
        }
    }

}

