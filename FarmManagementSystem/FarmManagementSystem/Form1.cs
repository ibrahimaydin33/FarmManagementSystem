using System;
using System.Collections.Generic;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Windows.Forms;
using System.Data.SqlClient;
using FarmManagementSystem.Data;
using FarmManagementSystem.Models;

namespace FarmManagementSystem
{
    public partial class Form1 : Form
    {
        // --- DEĞİŞKENLER ---
        int selectedFieldID = 0;

        int expenseFieldID = 0;
        decimal expenseFieldSize = 0;
        int activeCycleID = 0;

        int analysisCycleID = 0;
        decimal analysisFieldSize = 0;
        decimal totalCostAmount = 0;

        public Form1()
        {
            InitializeComponent();
        }

        private void Form1_Load(object sender, EventArgs e)
        {
            TumListeleriYenile();
            LoadSeasons(); // Program açılınca veritabanındaki yıllara bakıp sezonları oluşturacak
        }

        private void TumListeleriYenile()
        {
            LoadFields();
            LoadFieldsBox();
            LoadExpenseFieldsBox();
            LoadCycles();
            LoadAnalysisBox();
        }

        // ============================================================
        // 1. SEKME: TARLALAR (Standart)
        // ============================================================
        private void LoadFields()
        {
            using (SqlConnection conn = DatabaseHelper.GetConnection())
            {
                try
                {
                    conn.Open();
                    SqlDataAdapter adapter = new SqlDataAdapter("SELECT * FROM Fields", conn);
                    DataTable dt = new DataTable();
                    adapter.Fill(dt);
                    dgvFields.DataSource = dt;
                }
                catch (Exception ex) { MessageBox.Show("Hata: " + ex.Message); }
            }
        }

        private void dgvFields_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex >= 0)
            {
                DataGridViewRow row = dgvFields.Rows[e.RowIndex];
                selectedFieldID = Convert.ToInt32(row.Cells["FieldID"].Value);
                txtFieldName.Text = row.Cells["FieldName"].Value.ToString();
                txtFieldSize.Text = row.Cells["FieldSize"].Value.ToString();
                txtLocation.Text = row.Cells["Location"].Value.ToString();
            }
        }

        private void btnAddField_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrWhiteSpace(txtFieldName.Text)) return;
            using (SqlConnection conn = DatabaseHelper.GetConnection())
            {
                conn.Open();
                SqlCommand cmd = new SqlCommand("INSERT INTO Fields (FieldName, FieldSize, Location) VALUES (@name, @size, @loc)", conn);
                cmd.Parameters.AddWithValue("@name", txtFieldName.Text);
                cmd.Parameters.AddWithValue("@size", decimal.Parse(txtFieldSize.Text));
                cmd.Parameters.AddWithValue("@loc", txtLocation.Text);
                cmd.ExecuteNonQuery();
            }
            MessageBox.Show("Tarla Eklendi");
            TumListeleriYenile(); TemizleFields();
        }

        
        private void btnUpdateField_Click(object sender, EventArgs e)
        { // 1. Kontrol: Bir tarla seçilmiş mi?
            if (selectedFieldID == 0)
            {
                MessageBox.Show("Lütfen listeden güncellenecek tarlayı seçiniz.");
                return;
            }

            // 2. Kontrol: İsim ve boyut girilmiş mi?
            if (string.IsNullOrWhiteSpace(txtFieldName.Text) || string.IsNullOrWhiteSpace(txtFieldSize.Text))
            {
                MessageBox.Show("Lütfen tarla adı ve boyutunu giriniz.");
                return;
            }

            // 3. Veritabanı Güncelleme İşlemi
            using (SqlConnection conn = DatabaseHelper.GetConnection())
            {
                try
                {
                    conn.Open();
                    string query = "UPDATE Fields SET FieldName=@name, FieldSize=@size, Location=@loc WHERE FieldID=@id";

                    using (SqlCommand cmd = new SqlCommand(query, conn))
                    {
                        cmd.Parameters.AddWithValue("@name", txtFieldName.Text);

                        // Sayısal değer kontrolü
                        if (decimal.TryParse(txtFieldSize.Text, out decimal size))
                        {
                            cmd.Parameters.AddWithValue("@size", size);
                        }
                        else
                        {
                            MessageBox.Show("Boyut alanına geçerli bir sayı giriniz.");
                            return;
                        }

                        cmd.Parameters.AddWithValue("@loc", txtLocation.Text);
                        cmd.Parameters.AddWithValue("@id", selectedFieldID); // Hangi tarla güncellenecek?

                        cmd.ExecuteNonQuery();
                    }

                    MessageBox.Show("Tarla bilgileri başarıyla güncellendi!");

                    
                    TumListeleriYenile();
                    TemizleFields();
                }
                catch (Exception ex)
                {
                    MessageBox.Show("Güncelleme Hatası: " + ex.Message);
                }
            }
        }

        private void btnDeleteField_Click(object sender, EventArgs e)
        {
            if (selectedFieldID == 0) return;
            if (MessageBox.Show("Bu tarlayı silmek istediğinize emin misiniz?", "Onay", MessageBoxButtons.YesNo) == DialogResult.Yes)
            {
                using (SqlConnection conn = DatabaseHelper.GetConnection())
                {
                    try
                    {
                        conn.Open();
                        SqlCommand cmd = new SqlCommand("DELETE FROM Fields WHERE FieldID=@id", conn);
                        cmd.Parameters.AddWithValue("@id", selectedFieldID);
                        cmd.ExecuteNonQuery();
                        MessageBox.Show("Tarla Silindi.");
                        TumListeleriYenile(); TemizleFields();
                    }
                    catch (SqlException ex)
                    {
                        if (ex.Number == 547) MessageBox.Show("BU TARLA SİLİNEMEZ! İçinde kayıtlı veriler var.");
                        else MessageBox.Show("Hata: " + ex.Message);
                    }
                }
            }
        }
        private void TemizleFields() { txtFieldName.Clear(); txtFieldSize.Clear(); txtLocation.Clear(); selectedFieldID = 0; }


        // ============================================================
        // 2. SEKME: EKİM VE GİDER 
        // ============================================================
        private void LoadFieldsBox()
        {
            using (SqlConnection conn = DatabaseHelper.GetConnection())
            {
                conn.Open();
                SqlDataReader reader = new SqlCommand("SELECT * FROM Fields", conn).ExecuteReader();
                cmbFields.Items.Clear();
                while (reader.Read())
                {
                    Field f = new Field { FieldID = (int)reader["FieldID"], FieldName = reader["FieldName"].ToString() };
                    cmbFields.Items.Add(f);
                }
            }
        }

        private void btnAddCycle_Click(object sender, EventArgs e)
        {
            if (cmbFields.SelectedItem == null) { MessageBox.Show("Tarla seç!"); return; }
            Field selected = (Field)cmbFields.SelectedItem;

            using (SqlConnection conn = DatabaseHelper.GetConnection())
            {
                conn.Open();

                // --- KONTROL BAŞLANGICI ---
                // Bu tarlada Hasat Edilmemiş (IsHarvested = 0) bir kayıt var mı?
                string checkQuery = "SELECT COUNT(*) FROM CropCycles WHERE FieldID=@fid AND IsHarvested=0";
                SqlCommand checkCmd = new SqlCommand(checkQuery, conn);
                checkCmd.Parameters.AddWithValue("@fid", selected.FieldID);
                int count = (int)checkCmd.ExecuteScalar();

                if (count > 0)
                {
                    MessageBox.Show("DUR! 🛑\n\nBu tarlada zaten ekili bir ürün var ve henüz hasat edilmemiş görünüyor.\n\nYeni ekim yapmak için önce 'Maliyet Analizi' kısmından mevcut ürünü hesaplayıp hasat işlemini bitirmelisiniz.", "Tarla Dolu Hatası", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return; // İşlemi iptal et, kaydetme.
                }
                // --- KONTROL BİTİŞİ ---

                string query = "INSERT INTO CropCycles (FieldID, CropName, PlantingDate, IsHarvested) VALUES (@fid, @crop, @date, 0)"; // 0 = Hasat Edilmedi
                SqlCommand cmd = new SqlCommand(query, conn);
                cmd.Parameters.AddWithValue("@fid", selected.FieldID);
                cmd.Parameters.AddWithValue("@crop", txtCropName.Text);
                cmd.Parameters.AddWithValue("@date", dtpPlantingDate.Value);

                cmd.ExecuteNonQuery();
            }
            MessageBox.Show("Ekim Kaydedildi!");
            TumListeleriYenile();
        }

        private void LoadCycles()
        {
            using (SqlConnection conn = DatabaseHelper.GetConnection())
            {
                conn.Open();
                // Sadece Aktif (Hasat Edilmemiş) Ekimleri Gösterelim 
                string query = @"SELECT C.CycleID, F.FieldName, C.CropName, C.PlantingDate FROM CropCycles C INNER JOIN Fields F ON C.FieldID = F.FieldID WHERE C.IsHarvested = 0";
                SqlDataAdapter da = new SqlDataAdapter(query, conn);
                DataTable dt = new DataTable();
                da.Fill(dt);
                dgvCycles.DataSource = dt;
            }
        }

        private void LoadExpenseFieldsBox()
        { 
            using (SqlConnection conn = DatabaseHelper.GetConnection())
            {
                conn.Open();
                SqlDataReader reader = new SqlCommand("SELECT * FROM Fields", conn).ExecuteReader();
                cmbExpenseFields.Items.Clear();
                while (reader.Read())
                {
                    Field f = new Field
                    {
                        FieldID = (int)reader["FieldID"],
                        FieldName = reader["FieldName"].ToString(),
                        FieldSize = Convert.ToDecimal(reader["FieldSize"])
                    };
                    cmbExpenseFields.Items.Add(f);
                }
            }
        }

        private void cmbExpenseFields_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (cmbExpenseFields.SelectedItem == null) return;
            Field selected = (Field)cmbExpenseFields.SelectedItem;
            expenseFieldID = selected.FieldID;
            expenseFieldSize = selected.FieldSize;

            using (SqlConnection conn = DatabaseHelper.GetConnection())
            {
                conn.Open();
                // Sadece AKTİF ekimi getiriyoruz
                string query = "SELECT TOP 1 CycleID, CropName FROM CropCycles WHERE FieldID=@fid AND IsHarvested=0 ORDER BY PlantingDate DESC";
                SqlCommand cmd = new SqlCommand(query, conn);
                cmd.Parameters.AddWithValue("@fid", expenseFieldID);
                SqlDataReader reader = cmd.ExecuteReader();
                if (reader.Read())
                {
                    activeCycleID = Convert.ToInt32(reader["CycleID"]);
                    lblFieldInfo.Text = $"Seçilen: {selected.FieldName}\nBoyut: {expenseFieldSize} Dönüm\nEkili Ürün: {reader["CropName"]}";
                    lblFieldInfo.ForeColor = Color.Green;
                }
                else
                {
                    lblFieldInfo.Text = "Bu tarlada aktif (hasat edilmemiş) ürün yok!";
                    lblFieldInfo.ForeColor = Color.Red;
                    activeCycleID = 0;
                }
            }
        }

        private void btnSaveExpense_Click(object sender, EventArgs e)
        {
            // Standart kayıt kodu
            if (activeCycleID == 0 || string.IsNullOrWhiteSpace(cmbExpenseType.Text)) return;
            decimal donumBasi, birimFiyat;
            if (!decimal.TryParse(txtPerAcreQty.Text, out donumBasi) || !decimal.TryParse(txtUnitPrice.Text, out birimFiyat))
            {
                MessageBox.Show("Sayı giriniz!"); return;
            }
            decimal toplamTutar = expenseFieldSize * donumBasi * birimFiyat;
            if (MessageBox.Show($"Toplam Tutar: {toplamTutar:N2} TL. Kaydedilsin mi?", "Onay", MessageBoxButtons.YesNo) == DialogResult.Yes)
            {
                using (SqlConnection conn = DatabaseHelper.GetConnection())
                {
                    conn.Open();
                    string query = "INSERT INTO Expenses (CycleID, ExpenseType, Amount, ExpenseDate) VALUES (@cid, @type, @amount, @date)";
                    SqlCommand cmd = new SqlCommand(query, conn);
                    cmd.Parameters.AddWithValue("@cid", activeCycleID);
                    cmd.Parameters.AddWithValue("@type", cmbExpenseType.Text);
                    cmd.Parameters.AddWithValue("@amount", toplamTutar);
                    cmd.Parameters.AddWithValue("@date", dtpExpenseDate.Value);
                    cmd.ExecuteNonQuery();
                }
                MessageBox.Show("Gider Kaydedildi!");
                txtPerAcreQty.Clear(); txtUnitPrice.Clear();
            }
        }


        // ============================================================
        // 3. SEKME: ANALİZ VE RAPOR 
        // ============================================================

        private void LoadAnalysisBox()
        {
            using (SqlConnection conn = DatabaseHelper.GetConnection())
            {
                conn.Open();
                // Sadece Hasat Edilmemişleri getiriyoruz 
                string query = @"
                    SELECT C.CycleID, F.FieldName, F.FieldSize, C.CropName, C.PlantingDate 
                    FROM CropCycles C 
                    INNER JOIN Fields F ON C.FieldID = F.FieldID
                    WHERE C.IsHarvested = 0";

                SqlCommand cmd = new SqlCommand(query, conn);
                SqlDataReader reader = cmd.ExecuteReader();

                cmbAnalysisCycles.Items.Clear();
                while (reader.Read())
                {
                    ComboItem item = new ComboItem();
                    item.ID = Convert.ToInt32(reader["CycleID"]);
                    item.Size = Convert.ToDecimal(reader["FieldSize"]);
                    string tarih = Convert.ToDateTime(reader["PlantingDate"]).ToShortDateString();
                    item.Text = $"{reader["FieldName"]} - {reader["CropName"]} ({tarih})";
                    cmbAnalysisCycles.Items.Add(item);
                }
            }
        }

        private void cmbAnalysisCycles_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (cmbAnalysisCycles.SelectedItem == null) return;
            ComboItem selected = (ComboItem)cmbAnalysisCycles.SelectedItem;
            analysisCycleID = selected.ID;
            analysisFieldSize = selected.Size;

            using (SqlConnection conn = DatabaseHelper.GetConnection())
            {
                conn.Open();
                // Giderleri Listele
                SqlDataAdapter adapter = new SqlDataAdapter("SELECT ExpenseType, Amount, ExpenseDate FROM Expenses WHERE CycleID=" + analysisCycleID, conn);
                DataTable dt = new DataTable();
                adapter.Fill(dt);
                dgvAnalysis.DataSource = dt;

                // Toplamı Bul
                SqlCommand cmd = new SqlCommand("SELECT SUM(Amount) FROM Expenses WHERE CycleID=" + analysisCycleID, conn);
                object result = cmd.ExecuteScalar();
                totalCostAmount = (result != DBNull.Value) ? Convert.ToDecimal(result) : 0;
                lblTotalCost.Text = $"TOPLAM MALİYET: {totalCostAmount:N2} TL";
            }
        }

        private void btnGetSuggestion_Click(object sender, EventArgs e)
        {
            // Öneri kodu (Veritabanına dokunmaz (önemlii))
            if (analysisCycleID == 0) return;
            decimal donumBasiVerim, enflasyon;
            if (!decimal.TryParse(txtYieldPerAcre.Text, out donumBasiVerim) || !decimal.TryParse(txtInflationRate.Text, out enflasyon))
            {
                MessageBox.Show("Verim ve Enflasyon giriniz."); return;
            }
            decimal toplamUrun = analysisFieldSize * donumBasiVerim;
            if (toplamUrun == 0) return;

            decimal enflasyonluMaliyet = totalCostAmount + (totalCostAmount * enflasyon / 100);
            decimal onerilenFiyat = enflasyonluMaliyet / toplamUrun;

            lblSuggestion.Text = $"ÖNERİLEN FİYAT: {onerilenFiyat:N2} TL";
            lblSuggestion.ForeColor = Color.DarkOrange;
        }

        private void btnCalculateAndSave_Click(object sender, EventArgs e)
        {
            if (analysisCycleID == 0) return;

            decimal donumBasiVerim, satisFiyati;
            if (!decimal.TryParse(txtYieldPerAcre.Text, out donumBasiVerim) || !decimal.TryParse(txtRealSalePrice.Text, out satisFiyati))
            {
                MessageBox.Show("Verim ve Satış Fiyatı giriniz!"); return;
            }

            decimal toplamHasat = analysisFieldSize * donumBasiVerim;
            decimal toplamGelir = toplamHasat * satisFiyati;
            decimal karZarar = toplamGelir - totalCostAmount;

            // GÜNCELLEME: Artık HarvestDate'i kaydediyoruz ve IsHarvested=1 yapıyoruz.
            using (SqlConnection conn = DatabaseHelper.GetConnection())
            {
                conn.Open();
                string query = @"UPDATE CropCycles 
                                 SET HarvestAmount=@qty, SalePrice=@price, HarvestDate=@hDate, IsHarvested=1 
                                 WHERE CycleID=@id";

                SqlCommand cmd = new SqlCommand(query, conn);
                cmd.Parameters.AddWithValue("@qty", toplamHasat);
                cmd.Parameters.AddWithValue("@price", satisFiyati);
                cmd.Parameters.AddWithValue("@hDate", dtpHarvestDate.Value); // Seçilen Tarih
                cmd.Parameters.AddWithValue("@id", analysisCycleID);
                cmd.ExecuteNonQuery();
            }

            lblResult.Text = $"SONUÇ: {karZarar:N2} TL";
            MessageBox.Show($"Kayıt Başarılı! Tarla hasat edildi olarak işaretlendi ve boşa çıktı.\nKâr: {karZarar:N2} TL");

            // Listeleri yenileme kody 
            TumListeleriYenile();
            cmbAnalysisCycles.SelectedItem = null;
            lblTotalCost.Text = "TOPLAM MALİYET: 0 TL";
            dgvAnalysis.DataSource = null;
        }

        // ---  SEZONLARI YÜKLEME ---
        private void LoadSeasons()
        {
            // Basit mantık: Veritabanındaki en eski ve en yeni yıla bakıp aralığı dolduruyoruz.
            // Eğer hiç veri yoksa varsayılan olarak bu yılı ekliyoruz.
            cmbSeasons.Items.Clear();
            int baslangicYili = DateTime.Now.Year - 1;
            int bitisYili = DateTime.Now.Year + 1;

            using (SqlConnection conn = DatabaseHelper.GetConnection())
            {
                try
                {
                    conn.Open();
                    // En eski ekim tarihini ve en yeni hasat tarihini aldığımız kısım
                    SqlCommand cmd = new SqlCommand("SELECT MIN(PlantingDate), MAX(HarvestDate) FROM CropCycles", conn);
                    SqlDataReader reader = cmd.ExecuteReader();
                    if (reader.Read() && reader[0] != DBNull.Value)
                    {
                        baslangicYili = Convert.ToDateTime(reader[0]).Year;
                        if (reader[1] != DBNull.Value)
                            bitisYili = Convert.ToDateTime(reader[1]).Year;
                        else
                            bitisYili = DateTime.Now.Year + 1;
                    }
                }
                catch { }
            }

            // Döngüyle yılları ekleyelim (akılda kalması için: 2024-2025, 2025-2026 gibi)
            for (int i = baslangicYili; i <= bitisYili; i++)
            {
                cmbSeasons.Items.Add($"{i}-{i + 1}");
            }
            // Varsayılan olarak sonuncuyu seç
            if (cmbSeasons.Items.Count > 0) cmbSeasons.SelectedIndex = cmbSeasons.Items.Count - 1;
        }

        // ---  SEZONLUK RAPOR VE TOPLAMLAR ---
        private void btnGeneralReport_Click(object sender, EventArgs e)
        {
            if (cmbSeasons.SelectedItem == null) return;

            // Seçilen Sezonu Ayrıştır (Örn: "2025-2026" -> Bas:2025, Bit:2026)
            string secilenSezon = cmbSeasons.SelectedItem.ToString();
            string[] yillar = secilenSezon.Split('-');
            int yil1 = int.Parse(yillar[0]);
            int yil2 = int.Parse(yillar[1]);

            // Sezon Mantığı: Hasat Tarihi (HarvestDate) bu yıllar içinde olanları getir.
            // VEYA Hasat edilmemişse Ekim Tarihi bu aralıkta olanları getir.
            using (SqlConnection conn = DatabaseHelper.GetConnection())
            {
                conn.Open();
                string query = @"
                    SELECT 
                        F.FieldName AS 'Tarla',
                        C.CropName AS 'Ürün',
                        C.HarvestAmount AS 'Hasat (Kg)',
                        ISNULL(E.TotalExpense, 0) AS 'Gider',
                        (C.HarvestAmount * C.SalePrice) AS 'Gelir',
                        ((C.HarvestAmount * C.SalePrice) - ISNULL(E.TotalExpense, 0)) AS 'Kâr/Zarar',
                        C.HarvestDate AS 'Hasat Tarihi'
                    FROM CropCycles C
                    INNER JOIN Fields F ON C.FieldID = F.FieldID
                    LEFT JOIN (
                        SELECT CycleID, SUM(Amount) as TotalExpense FROM Expenses GROUP BY CycleID
                    ) E ON C.CycleID = E.CycleID
                    WHERE 
                        (YEAR(C.HarvestDate) = @y1 OR YEAR(C.HarvestDate) = @y2)
                        OR
                        (C.IsHarvested = 0 AND (YEAR(C.PlantingDate) = @y1 OR YEAR(C.PlantingDate) = @y2))";

                SqlDataAdapter adapter = new SqlDataAdapter(query, conn);
                adapter.SelectCommand.Parameters.AddWithValue("@y1", yil1);
                adapter.SelectCommand.Parameters.AddWithValue("@y2", yil2);

                DataTable dt = new DataTable();
                adapter.Fill(dt);
                dgvGeneralReport.DataSource = dt;

                // --- BÜYÜK TOPLAMLARI HESAPLA ---
                decimal grandTotalExpense = 0;
                decimal grandTotalIncome = 0;
                decimal grandTotalProfit = 0;

                foreach (DataRow row in dt.Rows)
                {
                    grandTotalExpense += Convert.ToDecimal(row["Gider"]);
                    grandTotalIncome += Convert.ToDecimal(row["Gelir"]);
                    grandTotalProfit += Convert.ToDecimal(row["Kâr/Zarar"]);
                }

                // Etiketlere Yaz
                lblGrandTotalExpense.Text = $"TOPLAM GİDER: {grandTotalExpense:N2} TL";
                lblGrandTotalIncome.Text = $"TOPLAM GELİR: {grandTotalIncome:N2} TL";
                lblGrandTotalProfit.Text = $"NET DURUM: {grandTotalProfit:N2} TL";

                // Renge karar ver
                lblGrandTotalProfit.ForeColor = (grandTotalProfit >= 0) ? Color.Green : Color.Red;
            }
        }
    }

    public class ComboItem { public int ID { get; set; } public string Text { get; set; } public decimal Size { get; set; } public override string ToString() { return Text; } }
}