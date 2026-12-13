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
    public partial class StokForm : Form
    {
        private bool listeYenileniyor = false;

        public StokForm()
        {
            InitializeComponent();

            btnIlacEkle.Click += (s, e) => StokKaydet(false, false);
            btnIlacGuncelle.Click += (s, e) => StokKaydet(false, true);
            btnIlacSil.Click += (s, e) => StokSil(false);
            btnIlacAra.Click += (s, e) => StokListele(false, txtIlacAdi.Text.Trim());

            btnUrunEkle.Click += (s, e) => StokKaydet(true, false);
            btnUrunGuncelle.Click += (s, e) => StokKaydet(true, true);
            btnUrunSil.Click += (s, e) => StokSil(true);
            btnUrunAra.Click += (s, e) => StokListele(true, txtUrunAdi.Text.Trim());

            dgvIlaclar.SelectionChanged += (s, e) => StokSatirSec(false);
            dgvUrunler.SelectionChanged += (s, e) => StokSatirSec(true);

            KategorileriDoldur();

            StokListele(false);
            StokListele(true);
        }

        private void KategorileriDoldur()
        {
            try
            {
                using var baglanti = Veritabani.BaglantiOlustur();
                baglanti.Open();

                string sorgu = @"SELECT ""kategoriNo"", ""kategoriAdi""
                         FROM ""UrunKategori""
                         ORDER BY ""kategoriAdi""";

                using var adapter =
                    new NpgsqlDataAdapter(sorgu, baglanti);

                DataTable tablo = new DataTable();
                adapter.Fill(tablo);

                cmbKategori.DisplayMember = "kategoriAdi";
                cmbKategori.ValueMember = "kategoriNo";
                cmbKategori.DataSource = tablo;
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message);
            }
        }

        private void StokListele(bool urun, string aranan = "")
        {
            listeYenileniyor = true;

            try
            {
                using var baglanti = Veritabani.BaglantiOlustur();
                baglanti.Open();

                string sorgu;

                if (urun)
                {
                    sorgu = @"SELECT u.""urunNo"" AS no,
                u.""urunAdi"" AS ad,
                k.""kategoriAdi"",
                u.""birimFiyati""::numeric AS fiyat,
                u.""stokMiktari"" AS stok,
                u.""kategoriNo""
                FROM ""Urun"" u
                INNER JOIN ""UrunKategori"" k
                    ON u.""kategoriNo"" = k.""kategoriNo""
                WHERE u.""urunAdi"" ILIKE @aranan
                ORDER BY u.""urunNo""";
                }
                else
                {
                    sorgu = @"SELECT ""ilacNo"" AS no,
                ""ilacAdi"" AS ad,
                ""birimFiyati""::numeric AS fiyat,
                ""stokMiktari"" AS stok
                FROM ""Ilac""
                WHERE ""ilacAdi"" ILIKE @aranan
                ORDER BY ""ilacNo""";
                }

                using var adapter =
                    new NpgsqlDataAdapter(sorgu, baglanti);

                adapter.SelectCommand!.Parameters.AddWithValue(
                    "@aranan", "%" + aranan + "%");

                DataTable tablo = new DataTable();
                adapter.Fill(tablo);

                DataGridView grid = urun ? dgvUrunler : dgvIlaclar;

                grid.DataSource = tablo;

                if (urun)
                    grid.Columns["kategoriNo"]!.Visible = false;

                grid.ClearSelection();
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message);
            }
            finally
            {
                listeYenileniyor = false;
            }
        }

        private void StokSatirSec(bool urun)
        {
            if (listeYenileniyor)
                return;

            DataGridView grid = urun ? dgvUrunler : dgvIlaclar;

            if (grid.SelectedRows.Count == 0)
                return;

            if (grid.SelectedRows[0].DataBoundItem is not DataRowView satir)
                return;

            if (urun)
            {
                txtUrunAdi.Text = satir["ad"].ToString();
                txtUrunFiyati.Text = satir["fiyat"].ToString();
                txtUrunStok.Text = satir["stok"].ToString();

                cmbKategori.SelectedValue = satir["kategoriNo"];
            }
            else
            {
                txtIlacAdi.Text = satir["ad"].ToString();
                txtIlacFiyati.Text = satir["fiyat"].ToString();
                txtIlacStok.Text = satir["stok"].ToString();
            }
        }
        private void StokKaydet(bool urun, bool guncelle)
        {
            string ad = urun
                ? txtUrunAdi.Text.Trim()
                : txtIlacAdi.Text.Trim();

            string fiyatMetni = urun
                ? txtUrunFiyati.Text
                : txtIlacFiyati.Text;

            string stokMetni = urun
                ? txtUrunStok.Text
                : txtIlacStok.Text;

            DataGridView grid = urun ? dgvUrunler : dgvIlaclar;

            if (string.IsNullOrWhiteSpace(ad) || ad.Length > 100)
            {
                MessageBox.Show("Gecerli bir ad giriniz.");
                return;
            }

            if (!decimal.TryParse(fiyatMetni, out decimal fiyat)
                || fiyat < 0)
            {
                MessageBox.Show("Gecerli bir fiyat giriniz.");
                return;
            }

            if (!int.TryParse(stokMetni, out int stok)
                || stok < 0)
            {
                MessageBox.Show("Gecerli bir stok miktari giriniz.");
                return;
            }

            if (urun && cmbKategori.SelectedIndex == -1)
            {
                MessageBox.Show("Bir kategori seciniz.");
                return;
            }

            if (guncelle && grid.SelectedRows.Count == 0)
            {
                MessageBox.Show("Bir kayit seciniz.");
                return;
            }

            try
            {
                using var baglanti = Veritabani.BaglantiOlustur();
                baglanti.Open();

                string sorgu;

                if (urun)
                {
                    if (guncelle)
                    {
                        sorgu = @"UPDATE ""Urun""
                    SET ""urunAdi"" = @ad,
                        ""kategoriNo"" = @kategori,
                        ""birimFiyati"" = CAST(@fiyat AS money),
                        ""stokMiktari"" = @stok
                    WHERE ""urunNo"" = @no";
                    }
                    else
                    {
                        sorgu = @"INSERT INTO ""Urun""
                    (""urunAdi"", ""kategoriNo"",
                     ""birimFiyati"", ""stokMiktari"")
                    VALUES (@ad, @kategori,
                            CAST(@fiyat AS money), @stok)";
                    }
                }
                else
                {
                    if (guncelle)
                    {
                        sorgu = @"UPDATE ""Ilac""
                    SET ""ilacAdi"" = @ad,
                        ""birimFiyati"" = CAST(@fiyat AS money),
                        ""stokMiktari"" = @stok
                    WHERE ""ilacNo"" = @no";
                    }
                    else
                    {
                        sorgu = @"INSERT INTO ""Ilac""
                    (""ilacAdi"", ""birimFiyati"", ""stokMiktari"")
                    VALUES (@ad, CAST(@fiyat AS money), @stok)";
                    }
                }

                using var komut = new NpgsqlCommand(sorgu, baglanti);

                komut.Parameters.AddWithValue("@ad", ad);
                komut.Parameters.AddWithValue("@fiyat", fiyat);
                komut.Parameters.AddWithValue("@stok", stok);

                if (urun)
                {
                    komut.Parameters.AddWithValue("@kategori",
                        Convert.ToInt32(cmbKategori.SelectedValue));
                }

                if (guncelle)
                {
                    komut.Parameters.AddWithValue("@no",
                        Convert.ToInt32(grid.SelectedRows[0]
                        .Cells["no"].Value));
                }

                if (komut.ExecuteNonQuery() == 0)
                {
                    MessageBox.Show("Kayit bulunamadi.");
                    return;
                }

                StokListele(urun);

                MessageBox.Show(guncelle
                    ? "Kayit basariyla guncellendi."
                    : "Kayit basariyla eklendi.");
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
        private void StokSil(bool urun)
        {
            DataGridView grid = urun ? dgvUrunler : dgvIlaclar;

            if (grid.SelectedRows.Count == 0)
            {
                MessageBox.Show("Lutfen bir kayit seciniz.");
                return;
            }

            int no = Convert.ToInt32(
                grid.SelectedRows[0].Cells["no"].Value);

            if (MessageBox.Show("Secilen kayit silinsin mi?",
                "Silme Onayi",
                MessageBoxButtons.YesNo,
                MessageBoxIcon.Warning) != DialogResult.Yes)
                return;

            try
            {
                using var baglanti = Veritabani.BaglantiOlustur();
                baglanti.Open();

                string sorgu = urun
                    ? @"DELETE FROM ""Urun"" WHERE ""urunNo"" = @no"
                    : @"DELETE FROM ""Ilac"" WHERE ""ilacNo"" = @no";

                using var komut = new NpgsqlCommand(sorgu, baglanti);

                komut.Parameters.AddWithValue("@no", no);

                if (komut.ExecuteNonQuery() == 0)
                {
                    MessageBox.Show("Kayit bulunamadi.");
                    return;
                }

                StokListele(urun);

                MessageBox.Show("Kayit basariyla silindi.");
            }
            catch (PostgresException ex) when (ex.SqlState == "23503")
            {
                MessageBox.Show("Baglantili kayitlari olan kayit silinemez.");
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message);
            }
        }
    }
}
