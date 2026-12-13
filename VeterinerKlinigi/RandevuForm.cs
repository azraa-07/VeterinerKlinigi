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
    public partial class RandevuForm : Form
    {
        private int seciliRandevuNo = 0;
        public RandevuForm()
        {
            InitializeComponent();
            RandevulariListele();
            RandevuSecenekleriniDoldur();
        }

        private void RandevulariListele(string aranan = "")
        {
            try
            {
                using (var baglanti = Veritabani.BaglantiOlustur())
                {
                    baglanti.Open();

                    string sorgu = @"SELECT r.""randevuNo"",
                h.""ad"" AS hayvan,
                CONCAT(v.""ad"", ' ', v.""soyad"") AS veteriner,
                CONCAT(a.""ad"", ' ', a.""soyad"") AS asistan,
                r.""randevuZamani"",
                r.""durum"",
                r.""hayvanNo"",
                r.""veterinerNo"",
                r.""asistanNo""
                FROM ""Randevu"" r
                INNER JOIN ""Hayvan"" h
                    ON r.""hayvanNo"" = h.""hayvanNo""
                INNER JOIN ""Kisi"" v
                    ON r.""veterinerNo"" = v.""kisiNo""
                INNER JOIN ""Kisi"" a
                    ON r.""asistanNo"" = a.""kisiNo""
                WHERE h.""ad"" ILIKE @aranan
                ORDER BY r.""randevuZamani""";

                    using var adapter =
                        new NpgsqlDataAdapter(sorgu, baglanti);
                    adapter.SelectCommand!.Parameters.AddWithValue(
                    "@aranan", "%" + aranan + "%");

                    DataTable tablo = new DataTable();
                    adapter.Fill(tablo);

                    dgvRandevular.DataSource = tablo;
                    dgvRandevular.Columns["hayvanNo"]!.Visible = false;
                    dgvRandevular.Columns["veterinerNo"]!.Visible = false;
                    dgvRandevular.Columns["asistanNo"]!.Visible = false;

                    seciliRandevuNo = 0;
                    dgvRandevular.ClearSelection();
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message);
            }
        }

        private void RandevuSecenekleriniDoldur()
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

                    // Asistanlar
                    string asistanSorgu = @"SELECT k.""kisiNo"",
                CONCAT(k.ad, ' ', k.soyad) AS adsoyad
                FROM ""Kisi"" k
                INNER JOIN ""Asistan"" a
                ON k.""kisiNo"" = a.""kisiNo""";

                    using var adapter3 =
                        new NpgsqlDataAdapter(asistanSorgu, baglanti);

                    DataTable asistanlar = new DataTable();
                    adapter3.Fill(asistanlar);

                    cmbAsistan.DisplayMember = "adsoyad";
                    cmbAsistan.ValueMember = "kisiNo";
                    cmbAsistan.DataSource = asistanlar;

                    // Randevu durumlari
                    cmbDurum.Items.Clear();
                    cmbDurum.Items.Add("Bekliyor");
                    cmbDurum.Items.Add("Tamamlandi");
                    cmbDurum.Items.Add("Iptal");
                    cmbDurum.SelectedIndex = 0;
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message);
            }
        }

        private void btnRandevuEkle_Click(object sender, EventArgs e)
        {
            if (cmbHayvan.SelectedIndex == -1 ||
    cmbVeteriner.SelectedIndex == -1 ||
    cmbAsistan.SelectedIndex == -1)
            {
                MessageBox.Show("Lutfen tum alanlari doldurunuz.");
                return;
            }

            try
            {
                using (var baglanti = Veritabani.BaglantiOlustur())
                {
                    baglanti.Open();

                    string sorgu = @"SELECT ""RandevuOlustur""
            (@hayvan, @veteriner, @asistan, @zaman)";

                    using var komut = new NpgsqlCommand(sorgu, baglanti);

                    komut.Parameters.AddWithValue("@hayvan",
                        Convert.ToInt32(cmbHayvan.SelectedValue));

                    komut.Parameters.AddWithValue("@veteriner",
                        Convert.ToInt32(cmbVeteriner.SelectedValue));

                    komut.Parameters.AddWithValue("@asistan",
                        Convert.ToInt32(cmbAsistan.SelectedValue));

                    DateTime secilen = dtpRandevuZamani.Value;

                    DateTime zaman = new DateTime(
                        secilen.Year, secilen.Month, secilen.Day,
                        secilen.Hour, secilen.Minute, 0);

                    komut.Parameters.AddWithValue("@zaman",
                        NpgsqlTypes.NpgsqlDbType.Timestamp, zaman);

                    int yeniNo = Convert.ToInt32(komut.ExecuteScalar());

                    RandevulariListele();
                    cmbDurum.SelectedIndex = 0;

                    MessageBox.Show("Randevu olusturuldu. Randevu No: " + yeniNo);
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

        private void dgvRandevular_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex >= 0)
            {
                var satir = dgvRandevular.Rows[e.RowIndex];

                seciliRandevuNo = Convert.ToInt32(
                    satir.Cells["randevuNo"].Value);

                cmbHayvan.SelectedValue =
                    satir.Cells["hayvanNo"].Value;

                cmbVeteriner.SelectedValue =
                    satir.Cells["veterinerNo"].Value;

                cmbAsistan.SelectedValue =
                    satir.Cells["asistanNo"].Value;

                dtpRandevuZamani.Value = Convert.ToDateTime(
                    satir.Cells["randevuZamani"].Value);

                cmbDurum.SelectedItem =
                    satir.Cells["durum"].Value?.ToString();
            }
        }

        private void btnRandevuGuncelle_Click(object sender, EventArgs e)
        {
            if (seciliRandevuNo == 0)
            {
                MessageBox.Show("Lutfen bir randevu seciniz.");
                return;
            }

            if (cmbHayvan.SelectedIndex == -1 ||
                cmbVeteriner.SelectedIndex == -1 ||
                cmbAsistan.SelectedIndex == -1 ||
                cmbDurum.SelectedIndex == -1)
            {
                MessageBox.Show("Lutfen tum alanlari doldurunuz.");
                return;
            }

            try
            {
                using (var baglanti = Veritabani.BaglantiOlustur())
                {
                    baglanti.Open();

                    string sorgu = @"UPDATE ""Randevu""
            SET ""hayvanNo"" = @hayvan,
                ""veterinerNo"" = @veteriner,
                ""asistanNo"" = @asistan,
                ""randevuZamani"" = @zaman,
                ""durum"" = @durum
            WHERE ""randevuNo"" = @no";

                    using var komut = new NpgsqlCommand(sorgu, baglanti);

                    komut.Parameters.AddWithValue("@hayvan",
                        Convert.ToInt32(cmbHayvan.SelectedValue));

                    komut.Parameters.AddWithValue("@veteriner",
                        Convert.ToInt32(cmbVeteriner.SelectedValue));

                    komut.Parameters.AddWithValue("@asistan",
                        Convert.ToInt32(cmbAsistan.SelectedValue));

                    DateTime secilen = dtpRandevuZamani.Value;

                    DateTime zaman = new DateTime(
                        secilen.Year, secilen.Month, secilen.Day,
                        secilen.Hour, secilen.Minute, 0);

                    komut.Parameters.AddWithValue("@zaman",
                        NpgsqlTypes.NpgsqlDbType.Timestamp, zaman);

                    komut.Parameters.AddWithValue("@durum",
                        cmbDurum.Text);

                    komut.Parameters.AddWithValue("@no",
                        seciliRandevuNo);

                    if (komut.ExecuteNonQuery() == 0)
                    {
                        MessageBox.Show("Randevu bulunamadi.");
                        return;
                    }
                }

                RandevulariListele();
                MessageBox.Show("Randevu basariyla guncellendi.");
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

        private void btnRandevuIptal_Click(object sender, EventArgs e)
        {
            if (seciliRandevuNo == 0)
            {
                MessageBox.Show("Lutfen bir randevu seciniz.");
                return;
            }

            DialogResult sonuc = MessageBox.Show(
                "Secilen randevuyu iptal etmek istiyor musunuz?",
                "Iptal Onayi",
                MessageBoxButtons.YesNo,
                MessageBoxIcon.Warning);

            if (sonuc != DialogResult.Yes)
                return;

            try
            {
                using (var baglanti = Veritabani.BaglantiOlustur())
                {
                    baglanti.Open();

                    string sorgu = @"UPDATE ""Randevu""
            SET ""durum"" = 'Iptal'
            WHERE ""randevuNo"" = @no";

                    using var komut = new NpgsqlCommand(sorgu, baglanti);

                    komut.Parameters.AddWithValue("@no",
                        seciliRandevuNo);

                    if (komut.ExecuteNonQuery() == 0)
                    {
                        MessageBox.Show("Randevu bulunamadi.");
                        return;
                    }
                }

                RandevulariListele();
                cmbDurum.SelectedItem = "Iptal";

                MessageBox.Show("Randevu basariyla iptal edildi.");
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

        private void label6_Click(object sender, EventArgs e)
        {

        }

        private void btnRandevuAra_Click(object sender, EventArgs e)
        {
            RandevulariListele(txtRandevuAra.Text.Trim());
        }
    }
}
