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
    public partial class FaturaForm : Form
    {
        private int seciliFaturaNo = 0;
        private int seciliOdemeNo = 0;

        public FaturaForm()
        {
            InitializeComponent();

            nudMiktar.Minimum = 1;
            nudMiktar.Maximum = 10000;
            nudMiktar.Value = 1;

            cmbIslemTuru.Items.Clear();
            cmbIslemTuru.Items.Add("Muayene");
            cmbIslemTuru.Items.Add("Asi");
            cmbIslemTuru.Items.Add("Ilac");
            cmbIslemTuru.Items.Add("Urun");

            MusterileriDoldur();
            FaturalariListele();

            btnFaturaEkle.Click += (s, e) => FaturaOlustur();
            btnFaturaSil.Click += (s, e) => FaturaSil();
            btnMusteriBorcu.Click += (s, e) => MusteriBorcuGoster();

            dgvFaturalar.CellClick += FaturaSatirSec;

            btnDetayEkle.Click += (s, e) => FaturaDetayEkle();
            btnDetaySil.Click += (s, e) => FaturaDetaySil();

            cmbIslemTuru.SelectedIndexChanged +=
                (s, e) => IslemSecenekleriniDoldur();

            cmbIslemTuru.SelectedIndex = 0;
            btnOdemeEkle.Click += (s, e) => OdemeKaydet(false);
            btnOdemeGuncelle.Click += (s, e) => OdemeKaydet(true);
            btnOdemeSil.Click += (s, e) => OdemeSil();

            dgvOdemeler.CellClick += OdemeSatirSec;

            OdemeleriYenile();
        }

        private void MusterileriDoldur()
        {
            try
            {
                using var baglanti = Veritabani.BaglantiOlustur();
                baglanti.Open();

                string sorgu = @"SELECT k.""kisiNo"",
            CONCAT(k.ad, ' ', k.soyad) AS adsoyad
            FROM ""Kisi"" k
            INNER JOIN ""Musteri"" m
                ON k.""kisiNo"" = m.""kisiNo""
            ORDER BY k.""kisiNo""";

                using var adapter =
                    new NpgsqlDataAdapter(sorgu, baglanti);

                DataTable tablo = new DataTable();
                adapter.Fill(tablo);

                cmbMusteri.DisplayMember = "adsoyad";
                cmbMusteri.ValueMember = "kisiNo";
                cmbMusteri.DataSource = tablo;
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message);
            }
        }

        private void FaturalariListele()
        {
            try
            {
                using var baglanti = Veritabani.BaglantiOlustur();
                baglanti.Open();

                string sorgu = @"SELECT f.""faturaNo"",
            CONCAT(k.ad, ' ', k.soyad) AS musteri,
            f.""faturaTarihi"",
            f.""toplamTutar""::numeric AS toplam,
            f.durum,
            f.""musteriNo""
            FROM ""Fatura"" f
            INNER JOIN ""Kisi"" k
                ON f.""musteriNo"" = k.""kisiNo""
            ORDER BY f.""faturaNo""";

                using var adapter =
                    new NpgsqlDataAdapter(sorgu, baglanti);

                DataTable tablo = new DataTable();
                adapter.Fill(tablo);

                dgvFaturalar.DataSource = tablo;
                dgvFaturalar.Columns["musteriNo"]!.Visible = false;

                dgvFaturalar.ClearSelection();

                seciliFaturaNo = 0;
                dgvFaturaDetaylari.DataSource = null;
                cmbIslem.DataSource = null;
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message);
            }
        }
        private void FaturaOlustur()
        {
            if (cmbMusteri.SelectedIndex == -1)
            {
                MessageBox.Show("Lutfen bir musteri seciniz.");
                return;
            }

            try
            {
                using var baglanti = Veritabani.BaglantiOlustur();
                baglanti.Open();

                string sorgu = @"INSERT INTO ""Fatura""
            (""musteriNo"", ""faturaTarihi"")
            VALUES (@musteri, @tarih)";

                using var komut = new NpgsqlCommand(sorgu, baglanti);

                komut.Parameters.AddWithValue("@musteri",
                    Convert.ToInt32(cmbMusteri.SelectedValue));

                komut.Parameters.AddWithValue("@tarih",
                    NpgsqlTypes.NpgsqlDbType.Date,
                    dtpFaturaTarihi.Value.Date);

                komut.ExecuteNonQuery();

                FaturalariListele();
                OdemeleriYenile();

                MessageBox.Show("Fatura basariyla olusturuldu.");
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message);
            }
        }
        private void FaturaDetaylariniListele()
        {
            try
            {
                using var baglanti = Veritabani.BaglantiOlustur();
                baglanti.Open();

                string sorgu = @"SELECT ""faturaDetayNo"",
            aciklama,
            miktar,
            ""birimFiyati""::numeric AS fiyat,
            miktar * ""birimFiyati""::numeric AS tutar
            FROM ""FaturaDetay""
            WHERE ""faturaNo"" = @no
            ORDER BY ""faturaDetayNo""";

                using var adapter =
                    new NpgsqlDataAdapter(sorgu, baglanti);

                adapter.SelectCommand!.Parameters.AddWithValue(
                    "@no", seciliFaturaNo);

                DataTable tablo = new DataTable();
                adapter.Fill(tablo);

                dgvFaturaDetaylari.DataSource = tablo;
                dgvFaturaDetaylari.ClearSelection();
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message);
            }
        }

        private void FaturaSatirSec(object? sender,
            DataGridViewCellEventArgs e)
        {
            if (e.RowIndex < 0)
                return;

            var satir = dgvFaturalar.Rows[e.RowIndex];

            seciliFaturaNo =
                Convert.ToInt32(satir.Cells["faturaNo"].Value);

            cmbMusteri.SelectedValue =
                satir.Cells["musteriNo"].Value;

            var tarih = satir.Cells["faturaTarihi"].Value;

            if (tarih is DateOnly gun)
                dtpFaturaTarihi.Value =
                    gun.ToDateTime(TimeOnly.MinValue);
            else
                dtpFaturaTarihi.Value = Convert.ToDateTime(tarih);

            FaturaDetaylariniListele();
            IslemSecenekleriniDoldur();
        }
        private void FaturaSil()
        {
            if (seciliFaturaNo == 0 ||
                dgvFaturalar.SelectedRows.Count == 0 ||
                Convert.ToInt32(dgvFaturalar.SelectedRows[0]
                    .Cells["faturaNo"].Value) != seciliFaturaNo)
            {
                MessageBox.Show("Lutfen bir fatura seciniz.");
                return;
            }

            if (MessageBox.Show("Secilen fatura silinsin mi?",
                "Silme Onayi",
                MessageBoxButtons.YesNo,
                MessageBoxIcon.Warning) != DialogResult.Yes)
                return;

            try
            {
                using var baglanti = Veritabani.BaglantiOlustur();
                baglanti.Open();

                string sorgu = @"DELETE FROM ""Fatura""
            WHERE ""faturaNo"" = @no";

                using var komut = new NpgsqlCommand(sorgu, baglanti);

                komut.Parameters.AddWithValue("@no", seciliFaturaNo);

                if (komut.ExecuteNonQuery() == 0)
                {
                    MessageBox.Show("Fatura bulunamadi.");
                    return;
                }

                FaturalariListele();
                OdemeleriYenile();

                MessageBox.Show("Fatura basariyla silindi.");
            }
            catch (PostgresException ex) when (ex.SqlState == "23503")
            {
                MessageBox.Show(
                    "Baglantili kayitlari olan fatura silinemez.");
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message);
            }
        }
        private void MusteriBorcuGoster()
        {
            if (cmbMusteri.SelectedIndex == -1)
            {
                MessageBox.Show("Lutfen bir musteri seciniz.");
                return;
            }

            try
            {
                using var baglanti = Veritabani.BaglantiOlustur();
                baglanti.Open();

                string sorgu =
                    @"SELECT ""MusteriBorcuHesapla""(@musteri)";

                using var komut = new NpgsqlCommand(sorgu, baglanti);

                komut.Parameters.AddWithValue("@musteri",
                    Convert.ToInt32(cmbMusteri.SelectedValue));

                decimal borc =
                    Convert.ToDecimal(komut.ExecuteScalar());

                MessageBox.Show(
                    cmbMusteri.Text +
                    "\nToplam borc: " + borc.ToString("N2") + " TL");
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message);
            }
        }
        private string IslemSorgusu(out string sutun)
        {
            switch (cmbIslemTuru.Text)
            {
                case "Muayene":
                    sutun = "muayeneNo";

                    return @"SELECT m.""muayeneNo"" AS no,
                CONCAT('Muayene - ', h.ad, ' #',
                    m.""muayeneNo"") AS bilgi,
                m.""muayeneUcreti"" AS fiyat
                FROM ""Muayene"" m
                INNER JOIN ""Hayvan"" h
                    ON m.""hayvanNo"" = h.""hayvanNo""
                INNER JOIN ""Fatura"" f
                    ON h.""musteriNo"" = f.""musteriNo""
                WHERE f.""faturaNo"" = @fatura
                AND NOT EXISTS (
                    SELECT 1 FROM ""FaturaDetay"" d
                    WHERE d.""muayeneNo"" = m.""muayeneNo""
                )";

                case "Asi":
                    sutun = "asiKaydiNo";

                    return @"SELECT a.""asiKaydiNo"" AS no,
                CONCAT(t.""asiAdi"", ' - ', h.ad,
                    ' #', a.""asiKaydiNo"") AS bilgi,
                a.""asiUcreti"" AS fiyat
                FROM ""AsiKaydi"" a
                INNER JOIN ""Hayvan"" h
                    ON a.""hayvanNo"" = h.""hayvanNo""
                INNER JOIN ""AsiTuru"" t
                    ON a.""asiTuruNo"" = t.""asiTuruNo""
                INNER JOIN ""Fatura"" f
                    ON h.""musteriNo"" = f.""musteriNo""
                WHERE f.""faturaNo"" = @fatura
                AND NOT EXISTS (
                    SELECT 1 FROM ""FaturaDetay"" d
                    WHERE d.""asiKaydiNo"" = a.""asiKaydiNo""
                )";

                case "Ilac":
                    sutun = "ilacNo";

                    return @"SELECT ""ilacNo"" AS no,
                ""ilacAdi"" AS bilgi,
                ""birimFiyati"" AS fiyat
                FROM ""Ilac""";

                case "Urun":
                    sutun = "urunNo";

                    return @"SELECT ""urunNo"" AS no,
                ""urunAdi"" AS bilgi,
                ""birimFiyati"" AS fiyat
                FROM ""Urun""";

                default:
                    sutun = "";
                    return "";
            }
        }

        private void IslemSecenekleriniDoldur()
        {
            cmbIslem.DataSource = null;

            bool hizmet = cmbIslemTuru.Text == "Muayene" ||
                          cmbIslemTuru.Text == "Asi";

            nudMiktar.Maximum = hizmet ? 1 : 10000;
            nudMiktar.Enabled = !hizmet;

            if (seciliFaturaNo == 0)
                return;

            try
            {
                string sorgu = IslemSorgusu(out string sutun);

                if (sorgu == "")
                    return;

                using var baglanti = Veritabani.BaglantiOlustur();
                baglanti.Open();

                using var adapter =
                    new NpgsqlDataAdapter(sorgu, baglanti);

                if (hizmet)
                {
                    adapter.SelectCommand!.Parameters.AddWithValue(
                        "@fatura", seciliFaturaNo);
                }

                DataTable tablo = new DataTable();
                adapter.Fill(tablo);

                cmbIslem.DisplayMember = "bilgi";
                cmbIslem.ValueMember = "no";
                cmbIslem.DataSource = tablo;
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message);
            }
        }
        private bool FaturaSeciliMi()
        {
            if (seciliFaturaNo == 0 ||
                dgvFaturalar.SelectedRows.Count == 0)
                return false;

            return Convert.ToInt32(
                dgvFaturalar.SelectedRows[0]
                .Cells["faturaNo"].Value) == seciliFaturaNo;
        }

        private void FaturaDetayEkle()
        {
            if (!FaturaSeciliMi())
            {
                MessageBox.Show("Lutfen bir fatura seciniz.");
                return;
            }

            if (cmbIslem.SelectedValue is not int islemNo)
            {
                MessageBox.Show("Lutfen bir islem seciniz.");
                return;
            }

            try
            {
                string kaynak = IslemSorgusu(out string sutun);

                if (kaynak == "")
                    return;

                using var baglanti = Veritabani.BaglantiOlustur();
                baglanti.Open();

                string sorgu = $@"INSERT INTO ""FaturaDetay""
            (""faturaNo"", ""{sutun}"", aciklama,
             miktar, ""birimFiyati"")
            SELECT @fatura, no, bilgi, @miktar, fiyat
            FROM ({kaynak}) AS kaynak
            WHERE no = @islem";

                using var komut = new NpgsqlCommand(sorgu, baglanti);

                komut.Parameters.AddWithValue(
                    "@fatura", seciliFaturaNo);

                komut.Parameters.AddWithValue(
                    "@islem", islemNo);

                komut.Parameters.AddWithValue(
                    "@miktar", Convert.ToInt32(nudMiktar.Value));

                if (komut.ExecuteNonQuery() == 0)
                {
                    MessageBox.Show("Islem bulunamadi veya zaten faturalanmis.");
                    return;
                }

                FaturalariListele();

                MessageBox.Show("Islem faturaya eklendi.");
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
        private void FaturaDetaySil()
        {
            if (!FaturaSeciliMi() ||
                dgvFaturaDetaylari.SelectedRows.Count == 0)
            {
                MessageBox.Show("Cikarilacak islemi seciniz.");
                return;
            }

            int detayNo = Convert.ToInt32(
                dgvFaturaDetaylari.SelectedRows[0]
                .Cells["faturaDetayNo"].Value);

            if (MessageBox.Show("Secilen islem faturadan cikarilsin mi?",
                "Silme Onayi",
                MessageBoxButtons.YesNo,
                MessageBoxIcon.Warning) != DialogResult.Yes)
                return;

            try
            {
                using var baglanti = Veritabani.BaglantiOlustur();
                baglanti.Open();

                string sorgu = @"DELETE FROM ""FaturaDetay""
            WHERE ""faturaDetayNo"" = @detay
            AND ""faturaNo"" = @fatura";

                using var komut = new NpgsqlCommand(sorgu, baglanti);

                komut.Parameters.AddWithValue("@detay", detayNo);
                komut.Parameters.AddWithValue("@fatura", seciliFaturaNo);

                if (komut.ExecuteNonQuery() == 0)
                {
                    MessageBox.Show("Kayit bulunamadi.");
                    return;
                }

                FaturalariListele();

                MessageBox.Show("Islem faturadan cikarildi.");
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
        private void OdemeleriYenile()
        {
            try
            {
                using var baglanti = Veritabani.BaglantiOlustur();
                baglanti.Open();

                string faturaSorgu = @"SELECT f.""faturaNo"",
            CONCAT(f.""faturaNo"", ' - ',
                k.ad, ' ', k.soyad) AS bilgi
            FROM ""Fatura"" f
            INNER JOIN ""Kisi"" k
                ON f.""musteriNo"" = k.""kisiNo""
            ORDER BY f.""faturaNo""";

                using var adapter1 =
                    new NpgsqlDataAdapter(faturaSorgu, baglanti);

                DataTable faturalar = new DataTable();
                adapter1.Fill(faturalar);

                cmbFatura.DisplayMember = "bilgi";
                cmbFatura.ValueMember = "faturaNo";
                cmbFatura.DataSource = faturalar;

                string odemeSorgu = @"SELECT o.""odemeNo"",
            o.""faturaNo"",
            CONCAT(k.ad, ' ', k.soyad) AS musteri,
            o.""odemeTarihi"",
            o.""odemeTutari""::numeric AS tutar
            FROM ""Odeme"" o
            INNER JOIN ""Fatura"" f
                ON o.""faturaNo"" = f.""faturaNo""
            INNER JOIN ""Kisi"" k
                ON f.""musteriNo"" = k.""kisiNo""
            ORDER BY o.""odemeNo""";

                using var adapter2 =
                    new NpgsqlDataAdapter(odemeSorgu, baglanti);

                DataTable odemeler = new DataTable();
                adapter2.Fill(odemeler);

                dgvOdemeler.DataSource = odemeler;
                dgvOdemeler.ClearSelection();

                seciliOdemeNo = 0;
                txtOdemeTutari.Clear();
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message);
            }
        }

        private void OdemeSatirSec(object? sender,
            DataGridViewCellEventArgs e)
        {
            if (e.RowIndex < 0)
                return;

            var satir = dgvOdemeler.Rows[e.RowIndex];

            seciliOdemeNo =
                Convert.ToInt32(satir.Cells["odemeNo"].Value);

            cmbFatura.SelectedValue =
                satir.Cells["faturaNo"].Value;

            txtOdemeTutari.Text =
                satir.Cells["tutar"].Value?.ToString();

            var tarih = satir.Cells["odemeTarihi"].Value;

            if (tarih is DateOnly gun)
                dtpOdemeTarihi.Value =
                    gun.ToDateTime(TimeOnly.MinValue);
            else
                dtpOdemeTarihi.Value = Convert.ToDateTime(tarih);
        }

        private bool OdemeSeciliMi()
        {
            return seciliOdemeNo != 0 &&
                dgvOdemeler.SelectedRows.Count > 0 &&
                Convert.ToInt32(dgvOdemeler.SelectedRows[0]
                    .Cells["odemeNo"].Value) == seciliOdemeNo;
        }
        private void OdemeKaydet(bool guncelle)
        {
            if (cmbFatura.SelectedValue is not int faturaNo)
            {
                MessageBox.Show("Lutfen bir fatura seciniz.");
                return;
            }

            if (!decimal.TryParse(txtOdemeTutari.Text,
                out decimal tutar) || tutar <= 0)
            {
                MessageBox.Show("Gecerli bir odeme tutari giriniz.");
                return;
            }

            if (guncelle && !OdemeSeciliMi())
            {
                MessageBox.Show("Lutfen bir odeme seciniz.");
                return;
            }

            if (guncelle && Convert.ToInt32(
                dgvOdemeler.SelectedRows[0]
                .Cells["faturaNo"].Value) != faturaNo)
            {
                MessageBox.Show("Odemenin faturasi degistirilemez.");
                return;
            }

            try
            {
                using var baglanti = Veritabani.BaglantiOlustur();
                baglanti.Open();

                string sorgu;

                if (guncelle)
                {
                    sorgu = @"UPDATE ""Odeme""
                SET ""odemeTarihi"" = @tarih,
                    ""odemeTutari"" = CAST(@tutar AS money)
                WHERE ""odemeNo"" = @no
                AND ""faturaNo"" = @fatura";
                }
                else
                {
                    sorgu = @"INSERT INTO ""Odeme""
                (""faturaNo"", ""odemeTarihi"",
                 ""odemeTutari"")
                VALUES (@fatura, @tarih,
                        CAST(@tutar AS money))";
                }

                using var komut = new NpgsqlCommand(sorgu, baglanti);

                komut.Parameters.AddWithValue("@fatura", faturaNo);

                komut.Parameters.AddWithValue("@tarih",
                    NpgsqlTypes.NpgsqlDbType.Date,
                    dtpOdemeTarihi.Value.Date);

                komut.Parameters.AddWithValue("@tutar", tutar);

                if (guncelle)
                    komut.Parameters.AddWithValue("@no", seciliOdemeNo);

                if (komut.ExecuteNonQuery() == 0)
                {
                    MessageBox.Show("Kayit bulunamadi.");
                    return;
                }

                FaturalariListele();
                OdemeleriYenile();

                MessageBox.Show(guncelle
                    ? "Odeme basariyla guncellendi."
                    : "Odeme basariyla eklendi.");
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
        private void OdemeSil()
        {
            if (!OdemeSeciliMi())
            {
                MessageBox.Show("Lutfen bir odeme seciniz.");
                return;
            }

            if (MessageBox.Show("Secilen odeme silinsin mi?",
                "Silme Onayi",
                MessageBoxButtons.YesNo,
                MessageBoxIcon.Warning) != DialogResult.Yes)
                return;

            try
            {
                using var baglanti = Veritabani.BaglantiOlustur();
                baglanti.Open();

                string sorgu = @"DELETE FROM ""Odeme""
            WHERE ""odemeNo"" = @no";

                using var komut = new NpgsqlCommand(sorgu, baglanti);

                komut.Parameters.AddWithValue("@no", seciliOdemeNo);

                if (komut.ExecuteNonQuery() == 0)
                {
                    MessageBox.Show("Odeme bulunamadi.");
                    return;
                }

                FaturalariListele();
                OdemeleriYenile();

                MessageBox.Show("Odeme basariyla silindi.");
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
    }

}
