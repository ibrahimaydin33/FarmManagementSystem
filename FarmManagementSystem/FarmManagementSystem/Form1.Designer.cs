using System;

namespace FarmManagementSystem
{
    partial class Form1
    {
        /// <summary>
        ///Gerekli tasarımcı değişkeni.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        ///Kullanılan tüm kaynakları temizleyin.
        /// </summary>
        ///<param name="disposing">yönetilen kaynaklar dispose edilmeliyse doğru; aksi halde yanlış.</param>
        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Windows Form Designer üretilen kod

        /// <summary>
        /// Tasarımcı desteği için gerekli metot - bu metodun 
        ///içeriğini kod düzenleyici ile değiştirmeyin.
        /// </summary>
        private void InitializeComponent()
        {
            this.tabControl1 = new System.Windows.Forms.TabControl();
            this.tabPage1 = new System.Windows.Forms.TabPage();
            this.btnDeleteField = new System.Windows.Forms.Button();
            this.btnUpdateField = new System.Windows.Forms.Button();
            this.btnAddField = new System.Windows.Forms.Button();
            this.txtLocation = new System.Windows.Forms.TextBox();
            this.txtFieldSize = new System.Windows.Forms.TextBox();
            this.txtFieldName = new System.Windows.Forms.TextBox();
            this.label3 = new System.Windows.Forms.Label();
            this.label2 = new System.Windows.Forms.Label();
            this.label1 = new System.Windows.Forms.Label();
            this.dgvFields = new System.Windows.Forms.DataGridView();
            this.tabPage2 = new System.Windows.Forms.TabPage();
            this.groupBox1 = new System.Windows.Forms.GroupBox();
            this.btnSaveExpense = new System.Windows.Forms.Button();
            this.dtpExpenseDate = new System.Windows.Forms.DateTimePicker();
            this.label11 = new System.Windows.Forms.Label();
            this.txtUnitPrice = new System.Windows.Forms.TextBox();
            this.label10 = new System.Windows.Forms.Label();
            this.txtPerAcreQty = new System.Windows.Forms.TextBox();
            this.label9 = new System.Windows.Forms.Label();
            this.cmbExpenseType = new System.Windows.Forms.ComboBox();
            this.label8 = new System.Windows.Forms.Label();
            this.lblFieldInfo = new System.Windows.Forms.Label();
            this.cmbExpenseFields = new System.Windows.Forms.ComboBox();
            this.label7 = new System.Windows.Forms.Label();
            this.dgvCycles = new System.Windows.Forms.DataGridView();
            this.btnAddCycle = new System.Windows.Forms.Button();
            this.chkIsHarvested = new System.Windows.Forms.CheckBox();
            this.label6 = new System.Windows.Forms.Label();
            this.dtpPlantingDate = new System.Windows.Forms.DateTimePicker();
            this.label5 = new System.Windows.Forms.Label();
            this.txtCropName = new System.Windows.Forms.TextBox();
            this.label4 = new System.Windows.Forms.Label();
            this.cmbFields = new System.Windows.Forms.ComboBox();
            this.tabPage3 = new System.Windows.Forms.TabPage();
            this.btnGeneralReport = new System.Windows.Forms.Button();
            this.dgvGeneralReport = new System.Windows.Forms.DataGridView();
            this.groupBox3 = new System.Windows.Forms.GroupBox();
            this.lblResult = new System.Windows.Forms.Label();
            this.btnCalculateAndSave = new System.Windows.Forms.Button();
            this.txtRealSalePrice = new System.Windows.Forms.TextBox();
            this.label15 = new System.Windows.Forms.Label();
            this.lblSuggestion = new System.Windows.Forms.Label();
            this.btnGetSuggestion = new System.Windows.Forms.Button();
            this.txtInflationRate = new System.Windows.Forms.TextBox();
            this.label14 = new System.Windows.Forms.Label();
            this.txtYieldPerAcre = new System.Windows.Forms.TextBox();
            this.label13 = new System.Windows.Forms.Label();
            this.groupBox2 = new System.Windows.Forms.GroupBox();
            this.lblTotalCost = new System.Windows.Forms.Label();
            this.dgvAnalysis = new System.Windows.Forms.DataGridView();
            this.cmbAnalysisCycles = new System.Windows.Forms.ComboBox();
            this.label12 = new System.Windows.Forms.Label();
            this.label16 = new System.Windows.Forms.Label();
            this.dtpHarvestDate = new System.Windows.Forms.DateTimePicker();
            this.label17 = new System.Windows.Forms.Label();
            this.cmbSeasons = new System.Windows.Forms.ComboBox();
            this.lblGrandTotalExpense = new System.Windows.Forms.Label();
            this.lblGrandTotalIncome = new System.Windows.Forms.Label();
            this.lblGrandTotalProfit = new System.Windows.Forms.Label();
            this.tabControl1.SuspendLayout();
            this.tabPage1.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dgvFields)).BeginInit();
            this.tabPage2.SuspendLayout();
            this.groupBox1.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dgvCycles)).BeginInit();
            this.tabPage3.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dgvGeneralReport)).BeginInit();
            this.groupBox3.SuspendLayout();
            this.groupBox2.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dgvAnalysis)).BeginInit();
            this.SuspendLayout();
            // 
            // tabControl1
            // 
            this.tabControl1.Controls.Add(this.tabPage1);
            this.tabControl1.Controls.Add(this.tabPage2);
            this.tabControl1.Controls.Add(this.tabPage3);
            this.tabControl1.Location = new System.Drawing.Point(60, 29);
            this.tabControl1.Name = "tabControl1";
            this.tabControl1.SelectedIndex = 0;
            this.tabControl1.Size = new System.Drawing.Size(1066, 916);
            this.tabControl1.TabIndex = 0;
            // 
            // tabPage1
            // 
            this.tabPage1.Controls.Add(this.btnDeleteField);
            this.tabPage1.Controls.Add(this.btnUpdateField);
            this.tabPage1.Controls.Add(this.btnAddField);
            this.tabPage1.Controls.Add(this.txtLocation);
            this.tabPage1.Controls.Add(this.txtFieldSize);
            this.tabPage1.Controls.Add(this.txtFieldName);
            this.tabPage1.Controls.Add(this.label3);
            this.tabPage1.Controls.Add(this.label2);
            this.tabPage1.Controls.Add(this.label1);
            this.tabPage1.Controls.Add(this.dgvFields);
            this.tabPage1.Location = new System.Drawing.Point(4, 25);
            this.tabPage1.Name = "tabPage1";
            this.tabPage1.Padding = new System.Windows.Forms.Padding(3);
            this.tabPage1.Size = new System.Drawing.Size(1058, 866);
            this.tabPage1.TabIndex = 0;
            this.tabPage1.Text = "Tarlalar";
            this.tabPage1.UseVisualStyleBackColor = true;
            // 
            // btnDeleteField
            // 
            this.btnDeleteField.Location = new System.Drawing.Point(243, 278);
            this.btnDeleteField.Name = "btnDeleteField";
            this.btnDeleteField.Size = new System.Drawing.Size(75, 52);
            this.btnDeleteField.TabIndex = 9;
            this.btnDeleteField.Text = "SİL";
            this.btnDeleteField.UseVisualStyleBackColor = true;
            this.btnDeleteField.Click += new System.EventHandler(this.btnDeleteField_Click);
            // 
            // btnUpdateField
            // 
            this.btnUpdateField.Location = new System.Drawing.Point(129, 278);
            this.btnUpdateField.Name = "btnUpdateField";
            this.btnUpdateField.Size = new System.Drawing.Size(86, 52);
            this.btnUpdateField.TabIndex = 8;
            this.btnUpdateField.Text = "GÜNCELLE";
            this.btnUpdateField.UseVisualStyleBackColor = true;
            this.btnUpdateField.Click += new System.EventHandler(this.btnUpdateField_Click);
            // 
            // btnAddField
            // 
            this.btnAddField.Location = new System.Drawing.Point(28, 278);
            this.btnAddField.Name = "btnAddField";
            this.btnAddField.Size = new System.Drawing.Size(75, 52);
            this.btnAddField.TabIndex = 7;
            this.btnAddField.Text = "EKLE";
            this.btnAddField.UseVisualStyleBackColor = true;
            this.btnAddField.Click += new System.EventHandler(this.btnAddField_Click);
            // 
            // txtLocation
            // 
            this.txtLocation.Location = new System.Drawing.Point(140, 110);
            this.txtLocation.Name = "txtLocation";
            this.txtLocation.Size = new System.Drawing.Size(143, 22);
            this.txtLocation.TabIndex = 6;
            // 
            // txtFieldSize
            // 
            this.txtFieldSize.Location = new System.Drawing.Point(140, 63);
            this.txtFieldSize.Name = "txtFieldSize";
            this.txtFieldSize.Size = new System.Drawing.Size(143, 22);
            this.txtFieldSize.TabIndex = 5;
            // 
            // txtFieldName
            // 
            this.txtFieldName.Location = new System.Drawing.Point(140, 24);
            this.txtFieldName.Name = "txtFieldName";
            this.txtFieldName.Size = new System.Drawing.Size(143, 22);
            this.txtFieldName.TabIndex = 4;
            // 
            // label3
            // 
            this.label3.AutoSize = true;
            this.label3.Location = new System.Drawing.Point(6, 116);
            this.label3.Name = "label3";
            this.label3.Size = new System.Drawing.Size(51, 16);
            this.label3.TabIndex = 3;
            this.label3.Text = "Konum:";
            this.label3.Click += new System.EventHandler(this.label3_Click);
            // 
            // label2
            // 
            this.label2.AutoSize = true;
            this.label2.Location = new System.Drawing.Point(6, 69);
            this.label2.Name = "label2";
            this.label2.Size = new System.Drawing.Size(98, 16);
            this.label2.TabIndex = 2;
            this.label2.Text = "Boyut (Dönüm):";
            // 
            // label1
            // 
            this.label1.AutoSize = true;
            this.label1.Location = new System.Drawing.Point(6, 24);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(65, 16);
            this.label1.TabIndex = 1;
            this.label1.Text = "Tarla Adı:";
            // 
            // dgvFields
            // 
            this.dgvFields.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.dgvFields.Location = new System.Drawing.Point(492, 24);
            this.dgvFields.Name = "dgvFields";
            this.dgvFields.RowHeadersWidth = 51;
            this.dgvFields.RowTemplate.Height = 24;
            this.dgvFields.Size = new System.Drawing.Size(473, 292);
            this.dgvFields.TabIndex = 0;
            this.dgvFields.CellClick += new System.Windows.Forms.DataGridViewCellEventHandler(this.dgvFields_CellClick);
            // 
            // tabPage2
            // 
            this.tabPage2.Controls.Add(this.groupBox1);
            this.tabPage2.Controls.Add(this.dgvCycles);
            this.tabPage2.Controls.Add(this.btnAddCycle);
            this.tabPage2.Controls.Add(this.chkIsHarvested);
            this.tabPage2.Controls.Add(this.label6);
            this.tabPage2.Controls.Add(this.dtpPlantingDate);
            this.tabPage2.Controls.Add(this.label5);
            this.tabPage2.Controls.Add(this.txtCropName);
            this.tabPage2.Controls.Add(this.label4);
            this.tabPage2.Controls.Add(this.cmbFields);
            this.tabPage2.Location = new System.Drawing.Point(4, 25);
            this.tabPage2.Name = "tabPage2";
            this.tabPage2.Padding = new System.Windows.Forms.Padding(3);
            this.tabPage2.Size = new System.Drawing.Size(1058, 866);
            this.tabPage2.TabIndex = 1;
            this.tabPage2.Text = "Üretim ve Giderler";
            this.tabPage2.UseVisualStyleBackColor = true;
            // 
            // groupBox1
            // 
            this.groupBox1.Controls.Add(this.btnSaveExpense);
            this.groupBox1.Controls.Add(this.dtpExpenseDate);
            this.groupBox1.Controls.Add(this.label11);
            this.groupBox1.Controls.Add(this.txtUnitPrice);
            this.groupBox1.Controls.Add(this.label10);
            this.groupBox1.Controls.Add(this.txtPerAcreQty);
            this.groupBox1.Controls.Add(this.label9);
            this.groupBox1.Controls.Add(this.cmbExpenseType);
            this.groupBox1.Controls.Add(this.label8);
            this.groupBox1.Controls.Add(this.lblFieldInfo);
            this.groupBox1.Controls.Add(this.cmbExpenseFields);
            this.groupBox1.Controls.Add(this.label7);
            this.groupBox1.Location = new System.Drawing.Point(40, 344);
            this.groupBox1.Name = "groupBox1";
            this.groupBox1.Size = new System.Drawing.Size(549, 496);
            this.groupBox1.TabIndex = 9;
            this.groupBox1.TabStop = false;
            this.groupBox1.Text = "Akıllı Gider Hesaplama";
            // 
            // btnSaveExpense
            // 
            this.btnSaveExpense.BackColor = System.Drawing.Color.Chartreuse;
            this.btnSaveExpense.Font = new System.Drawing.Font("Microsoft Sans Serif", 10.2F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(162)));
            this.btnSaveExpense.Location = new System.Drawing.Point(231, 374);
            this.btnSaveExpense.Name = "btnSaveExpense";
            this.btnSaveExpense.Size = new System.Drawing.Size(127, 89);
            this.btnSaveExpense.TabIndex = 11;
            this.btnSaveExpense.Text = "HESAPLA VE KAYDET";
            this.btnSaveExpense.UseVisualStyleBackColor = false;
            this.btnSaveExpense.Click += new System.EventHandler(this.btnSaveExpense_Click);
            // 
            // dtpExpenseDate
            // 
            this.dtpExpenseDate.Location = new System.Drawing.Point(231, 335);
            this.dtpExpenseDate.Name = "dtpExpenseDate";
            this.dtpExpenseDate.Size = new System.Drawing.Size(200, 22);
            this.dtpExpenseDate.TabIndex = 10;
            // 
            // label11
            // 
            this.label11.AutoSize = true;
            this.label11.Location = new System.Drawing.Point(13, 340);
            this.label11.Name = "label11";
            this.label11.Size = new System.Drawing.Size(103, 16);
            this.label11.TabIndex = 9;
            this.label11.Text = "Harcama Tarihi:";
            // 
            // txtUnitPrice
            // 
            this.txtUnitPrice.Location = new System.Drawing.Point(231, 276);
            this.txtUnitPrice.Name = "txtUnitPrice";
            this.txtUnitPrice.Size = new System.Drawing.Size(136, 22);
            this.txtUnitPrice.TabIndex = 8;
            // 
            // label10
            // 
            this.label10.AutoSize = true;
            this.label10.Location = new System.Drawing.Point(13, 279);
            this.label10.Name = "label10";
            this.label10.Size = new System.Drawing.Size(102, 16);
            this.label10.TabIndex = 7;
            this.label10.Text = "Birim Fiyatı (TL):";
            // 
            // txtPerAcreQty
            // 
            this.txtPerAcreQty.Location = new System.Drawing.Point(231, 206);
            this.txtPerAcreQty.Name = "txtPerAcreQty";
            this.txtPerAcreQty.Size = new System.Drawing.Size(136, 22);
            this.txtPerAcreQty.TabIndex = 6;
            // 
            // label9
            // 
            this.label9.AutoSize = true;
            this.label9.Location = new System.Drawing.Point(13, 206);
            this.label9.Name = "label9";
            this.label9.Size = new System.Drawing.Size(178, 16);
            this.label9.TabIndex = 5;
            this.label9.Text = "Dönüm Başına Miktar (Kg/Lt):";
            // 
            // cmbExpenseType
            // 
            this.cmbExpenseType.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cmbExpenseType.FormattingEnabled = true;
            this.cmbExpenseType.Items.AddRange(new object[] {
            "Gübre",
            "Su",
            "Tohum",
            "İlaç",
            "Mazot",
            "İşçilik",
            "Diğer"});
            this.cmbExpenseType.Location = new System.Drawing.Point(231, 153);
            this.cmbExpenseType.Name = "cmbExpenseType";
            this.cmbExpenseType.Size = new System.Drawing.Size(136, 24);
            this.cmbExpenseType.TabIndex = 4;
            // 
            // label8
            // 
            this.label8.AutoSize = true;
            this.label8.Location = new System.Drawing.Point(6, 153);
            this.label8.Name = "label8";
            this.label8.Size = new System.Drawing.Size(73, 16);
            this.label8.TabIndex = 3;
            this.label8.Text = "Gider Türü:";
            // 
            // lblFieldInfo
            // 
            this.lblFieldInfo.AutoSize = true;
            this.lblFieldInfo.Font = new System.Drawing.Font("Microsoft Sans Serif", 9F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(162)));
            this.lblFieldInfo.ForeColor = System.Drawing.Color.Red;
            this.lblFieldInfo.Location = new System.Drawing.Point(231, 78);
            this.lblFieldInfo.Name = "lblFieldInfo";
            this.lblFieldInfo.Size = new System.Drawing.Size(189, 18);
            this.lblFieldInfo.TabIndex = 2;
            this.lblFieldInfo.Text = "Lütfen bir tarla seçiniz...";
            // 
            // cmbExpenseFields
            // 
            this.cmbExpenseFields.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cmbExpenseFields.FormattingEnabled = true;
            this.cmbExpenseFields.Location = new System.Drawing.Point(231, 36);
            this.cmbExpenseFields.Name = "cmbExpenseFields";
            this.cmbExpenseFields.Size = new System.Drawing.Size(178, 24);
            this.cmbExpenseFields.TabIndex = 1;
            this.cmbExpenseFields.SelectedIndexChanged += new System.EventHandler(this.cmbExpenseFields_SelectedIndexChanged);
            // 
            // label7
            // 
            this.label7.AutoSize = true;
            this.label7.Location = new System.Drawing.Point(13, 45);
            this.label7.Name = "label7";
            this.label7.Size = new System.Drawing.Size(141, 16);
            this.label7.TabIndex = 0;
            this.label7.Text = "İşlem Yapılacak Tarla:";
            // 
            // dgvCycles
            // 
            this.dgvCycles.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.dgvCycles.Location = new System.Drawing.Point(494, 16);
            this.dgvCycles.Name = "dgvCycles";
            this.dgvCycles.RowHeadersWidth = 51;
            this.dgvCycles.RowTemplate.Height = 24;
            this.dgvCycles.Size = new System.Drawing.Size(540, 322);
            this.dgvCycles.TabIndex = 8;
            // 
            // btnAddCycle
            // 
            this.btnAddCycle.Location = new System.Drawing.Point(103, 205);
            this.btnAddCycle.Name = "btnAddCycle";
            this.btnAddCycle.Size = new System.Drawing.Size(85, 48);
            this.btnAddCycle.TabIndex = 7;
            this.btnAddCycle.Text = "EKİMİ KAYDET";
            this.btnAddCycle.UseVisualStyleBackColor = true;
            this.btnAddCycle.Click += new System.EventHandler(this.btnAddCycle_Click);
            // 
            // chkIsHarvested
            // 
            this.chkIsHarvested.AutoSize = true;
            this.chkIsHarvested.Location = new System.Drawing.Point(103, 166);
            this.chkIsHarvested.Name = "chkIsHarvested";
            this.chkIsHarvested.Size = new System.Drawing.Size(102, 20);
            this.chkIsHarvested.TabIndex = 6;
            this.chkIsHarvested.Text = "Hasat Edildi";
            this.chkIsHarvested.UseVisualStyleBackColor = true;
            // 
            // label6
            // 
            this.label6.AutoSize = true;
            this.label6.Location = new System.Drawing.Point(12, 123);
            this.label6.Name = "label6";
            this.label6.Size = new System.Drawing.Size(77, 16);
            this.label6.TabIndex = 5;
            this.label6.Text = "Ekim Tarihi:";
            // 
            // dtpPlantingDate
            // 
            this.dtpPlantingDate.Location = new System.Drawing.Point(103, 118);
            this.dtpPlantingDate.Name = "dtpPlantingDate";
            this.dtpPlantingDate.Size = new System.Drawing.Size(200, 22);
            this.dtpPlantingDate.TabIndex = 4;
            // 
            // label5
            // 
            this.label5.AutoSize = true;
            this.label5.Location = new System.Drawing.Point(9, 69);
            this.label5.Name = "label5";
            this.label5.Size = new System.Drawing.Size(61, 16);
            this.label5.TabIndex = 3;
            this.label5.Text = "Ürün Adı:";
            // 
            // txtCropName
            // 
            this.txtCropName.Location = new System.Drawing.Point(103, 64);
            this.txtCropName.Name = "txtCropName";
            this.txtCropName.Size = new System.Drawing.Size(121, 22);
            this.txtCropName.TabIndex = 2;
            // 
            // label4
            // 
            this.label4.AutoSize = true;
            this.label4.Location = new System.Drawing.Point(6, 16);
            this.label4.Name = "label4";
            this.label4.Size = new System.Drawing.Size(91, 16);
            this.label4.TabIndex = 1;
            this.label4.Text = "Tarla Seçiniz :";
            // 
            // cmbFields
            // 
            this.cmbFields.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cmbFields.FormattingEnabled = true;
            this.cmbFields.Location = new System.Drawing.Point(103, 13);
            this.cmbFields.Name = "cmbFields";
            this.cmbFields.Size = new System.Drawing.Size(121, 24);
            this.cmbFields.TabIndex = 0;
            // 
            // tabPage3
            // 
            this.tabPage3.Controls.Add(this.lblGrandTotalProfit);
            this.tabPage3.Controls.Add(this.lblGrandTotalIncome);
            this.tabPage3.Controls.Add(this.lblGrandTotalExpense);
            this.tabPage3.Controls.Add(this.cmbSeasons);
            this.tabPage3.Controls.Add(this.label17);
            this.tabPage3.Controls.Add(this.btnGeneralReport);
            this.tabPage3.Controls.Add(this.dgvGeneralReport);
            this.tabPage3.Controls.Add(this.groupBox3);
            this.tabPage3.Controls.Add(this.groupBox2);
            this.tabPage3.Location = new System.Drawing.Point(4, 25);
            this.tabPage3.Name = "tabPage3";
            this.tabPage3.Padding = new System.Windows.Forms.Padding(3);
            this.tabPage3.Size = new System.Drawing.Size(1058, 887);
            this.tabPage3.TabIndex = 2;
            this.tabPage3.Text = "Maliyet Analizi";
            this.tabPage3.UseVisualStyleBackColor = true;
            // 
            // btnGeneralReport
            // 
            this.btnGeneralReport.BackColor = System.Drawing.Color.Aquamarine;
            this.btnGeneralReport.Font = new System.Drawing.Font("Microsoft Sans Serif", 10.2F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(162)));
            this.btnGeneralReport.Location = new System.Drawing.Point(813, 765);
            this.btnGeneralReport.Name = "btnGeneralReport";
            this.btnGeneralReport.Size = new System.Drawing.Size(161, 83);
            this.btnGeneralReport.TabIndex = 3;
            this.btnGeneralReport.Text = "TÜM SEZON GENEL RAPORU";
            this.btnGeneralReport.UseVisualStyleBackColor = false;
            this.btnGeneralReport.Click += new System.EventHandler(this.btnGeneralReport_Click);
            // 
            // dgvGeneralReport
            // 
            this.dgvGeneralReport.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.dgvGeneralReport.Location = new System.Drawing.Point(22, 482);
            this.dgvGeneralReport.Name = "dgvGeneralReport";
            this.dgvGeneralReport.RowHeadersWidth = 51;
            this.dgvGeneralReport.RowTemplate.Height = 24;
            this.dgvGeneralReport.Size = new System.Drawing.Size(1011, 268);
            this.dgvGeneralReport.TabIndex = 2;
            // 
            // groupBox3
            // 
            this.groupBox3.Controls.Add(this.dtpHarvestDate);
            this.groupBox3.Controls.Add(this.label16);
            this.groupBox3.Controls.Add(this.lblResult);
            this.groupBox3.Controls.Add(this.btnCalculateAndSave);
            this.groupBox3.Controls.Add(this.txtRealSalePrice);
            this.groupBox3.Controls.Add(this.label15);
            this.groupBox3.Controls.Add(this.lblSuggestion);
            this.groupBox3.Controls.Add(this.btnGetSuggestion);
            this.groupBox3.Controls.Add(this.txtInflationRate);
            this.groupBox3.Controls.Add(this.label14);
            this.groupBox3.Controls.Add(this.txtYieldPerAcre);
            this.groupBox3.Controls.Add(this.label13);
            this.groupBox3.Location = new System.Drawing.Point(492, 32);
            this.groupBox3.Name = "groupBox3";
            this.groupBox3.Size = new System.Drawing.Size(541, 428);
            this.groupBox3.TabIndex = 1;
            this.groupBox3.TabStop = false;
            this.groupBox3.Text = "Satış ve Kâr Hesaplama";
            // 
            // lblResult
            // 
            this.lblResult.AutoSize = true;
            this.lblResult.Font = new System.Drawing.Font("Microsoft Sans Serif", 13.8F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(162)));
            this.lblResult.Location = new System.Drawing.Point(21, 363);
            this.lblResult.Name = "lblResult";
            this.lblResult.Size = new System.Drawing.Size(140, 29);
            this.lblResult.TabIndex = 9;
            this.lblResult.Text = "SONUÇ: ...";
            // 
            // btnCalculateAndSave
            // 
            this.btnCalculateAndSave.BackColor = System.Drawing.Color.Chartreuse;
            this.btnCalculateAndSave.Font = new System.Drawing.Font("Microsoft Sans Serif", 9F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(162)));
            this.btnCalculateAndSave.Location = new System.Drawing.Point(321, 335);
            this.btnCalculateAndSave.Name = "btnCalculateAndSave";
            this.btnCalculateAndSave.Size = new System.Drawing.Size(137, 68);
            this.btnCalculateAndSave.TabIndex = 8;
            this.btnCalculateAndSave.Text = "HESAPLA VE KAYDET";
            this.btnCalculateAndSave.UseVisualStyleBackColor = false;
            this.btnCalculateAndSave.Click += new System.EventHandler(this.btnCalculateAndSave_Click);
            // 
            // txtRealSalePrice
            // 
            this.txtRealSalePrice.Location = new System.Drawing.Point(261, 283);
            this.txtRealSalePrice.Name = "txtRealSalePrice";
            this.txtRealSalePrice.Size = new System.Drawing.Size(184, 22);
            this.txtRealSalePrice.TabIndex = 7;
            // 
            // label15
            // 
            this.label15.AutoSize = true;
            this.label15.Location = new System.Drawing.Point(23, 289);
            this.label15.Name = "label15";
            this.label15.Size = new System.Drawing.Size(149, 16);
            this.label15.TabIndex = 6;
            this.label15.Text = "Sizin Satış Fiyatınız (TL):";
            // 
            // lblSuggestion
            // 
            this.lblSuggestion.AutoSize = true;
            this.lblSuggestion.Font = new System.Drawing.Font("Microsoft Sans Serif", 9F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(162)));
            this.lblSuggestion.Location = new System.Drawing.Point(13, 104);
            this.lblSuggestion.Name = "lblSuggestion";
            this.lblSuggestion.Size = new System.Drawing.Size(148, 18);
            this.lblSuggestion.TabIndex = 5;
            this.lblSuggestion.Text = "Öneri Bekleniyor...";
            // 
            // btnGetSuggestion
            // 
            this.btnGetSuggestion.BackColor = System.Drawing.Color.Yellow;
            this.btnGetSuggestion.Font = new System.Drawing.Font("Microsoft Sans Serif", 9F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(162)));
            this.btnGetSuggestion.Location = new System.Drawing.Point(321, 122);
            this.btnGetSuggestion.Name = "btnGetSuggestion";
            this.btnGetSuggestion.Size = new System.Drawing.Size(137, 59);
            this.btnGetSuggestion.TabIndex = 4;
            this.btnGetSuggestion.Text = "ENFLASYONLU ÖNERİ AL";
            this.btnGetSuggestion.UseVisualStyleBackColor = false;
            this.btnGetSuggestion.Click += new System.EventHandler(this.btnGetSuggestion_Click);
            // 
            // txtInflationRate
            // 
            this.txtInflationRate.Location = new System.Drawing.Point(261, 60);
            this.txtInflationRate.Name = "txtInflationRate";
            this.txtInflationRate.Size = new System.Drawing.Size(184, 22);
            this.txtInflationRate.TabIndex = 3;
            // 
            // label14
            // 
            this.label14.AutoSize = true;
            this.label14.Location = new System.Drawing.Point(23, 63);
            this.label14.Name = "label14";
            this.label14.Size = new System.Drawing.Size(155, 16);
            this.label14.TabIndex = 2;
            this.label14.Text = "Yıllık Enflasyon Oranı (%)";
            // 
            // txtYieldPerAcre
            // 
            this.txtYieldPerAcre.Location = new System.Drawing.Point(261, 21);
            this.txtYieldPerAcre.Name = "txtYieldPerAcre";
            this.txtYieldPerAcre.Size = new System.Drawing.Size(184, 22);
            this.txtYieldPerAcre.TabIndex = 1;
            // 
            // label13
            // 
            this.label13.AutoSize = true;
            this.label13.Location = new System.Drawing.Point(23, 29);
            this.label13.Name = "label13";
            this.label13.Size = new System.Drawing.Size(163, 16);
            this.label13.TabIndex = 0;
            this.label13.Text = "Dönüm Başına Verim (Kg):";
            // 
            // groupBox2
            // 
            this.groupBox2.Controls.Add(this.lblTotalCost);
            this.groupBox2.Controls.Add(this.dgvAnalysis);
            this.groupBox2.Controls.Add(this.cmbAnalysisCycles);
            this.groupBox2.Controls.Add(this.label12);
            this.groupBox2.Location = new System.Drawing.Point(22, 32);
            this.groupBox2.Name = "groupBox2";
            this.groupBox2.Size = new System.Drawing.Size(444, 388);
            this.groupBox2.TabIndex = 0;
            this.groupBox2.TabStop = false;
            this.groupBox2.Text = "Gider Detayları";
            // 
            // lblTotalCost
            // 
            this.lblTotalCost.AutoSize = true;
            this.lblTotalCost.Font = new System.Drawing.Font("Microsoft Sans Serif", 7.8F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(162)));
            this.lblTotalCost.ForeColor = System.Drawing.Color.Red;
            this.lblTotalCost.Location = new System.Drawing.Point(7, 305);
            this.lblTotalCost.Name = "lblTotalCost";
            this.lblTotalCost.Size = new System.Drawing.Size(174, 16);
            this.lblTotalCost.TabIndex = 3;
            this.lblTotalCost.Text = "TOPLAM MALİYET: 0 TL";
            // 
            // dgvAnalysis
            // 
            this.dgvAnalysis.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.dgvAnalysis.Location = new System.Drawing.Point(10, 81);
            this.dgvAnalysis.Name = "dgvAnalysis";
            this.dgvAnalysis.RowHeadersWidth = 51;
            this.dgvAnalysis.RowTemplate.Height = 24;
            this.dgvAnalysis.Size = new System.Drawing.Size(420, 167);
            this.dgvAnalysis.TabIndex = 2;
            // 
            // cmbAnalysisCycles
            // 
            this.cmbAnalysisCycles.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cmbAnalysisCycles.FormattingEnabled = true;
            this.cmbAnalysisCycles.Location = new System.Drawing.Point(176, 27);
            this.cmbAnalysisCycles.Name = "cmbAnalysisCycles";
            this.cmbAnalysisCycles.Size = new System.Drawing.Size(152, 24);
            this.cmbAnalysisCycles.TabIndex = 1;
            this.cmbAnalysisCycles.SelectedIndexChanged += new System.EventHandler(this.cmbAnalysisCycles_SelectedIndexChanged);
            // 
            // label12
            // 
            this.label12.AutoSize = true;
            this.label12.Location = new System.Drawing.Point(6, 30);
            this.label12.Name = "label12";
            this.label12.Size = new System.Drawing.Size(133, 16);
            this.label12.TabIndex = 0;
            this.label12.Text = "Analiz Edilecek Ürün:";
            // 
            // label16
            // 
            this.label16.AutoSize = true;
            this.label16.Location = new System.Drawing.Point(23, 232);
            this.label16.Name = "label16";
            this.label16.Size = new System.Drawing.Size(123, 16);
            this.label16.TabIndex = 10;
            this.label16.Text = "Satış / Hasat Tarihi:";
            // 
            // dtpHarvestDate
            // 
            this.dtpHarvestDate.Location = new System.Drawing.Point(258, 232);
            this.dtpHarvestDate.Name = "dtpHarvestDate";
            this.dtpHarvestDate.Size = new System.Drawing.Size(200, 22);
            this.dtpHarvestDate.TabIndex = 11;
            // 
            // label17
            // 
            this.label17.AutoSize = true;
            this.label17.Location = new System.Drawing.Point(382, 773);
            this.label17.Name = "label17";
            this.label17.Size = new System.Drawing.Size(137, 16);
            this.label17.TabIndex = 4;
            this.label17.Text = "Raporlanacak Sezon:";
            
            // 
            // cmbSeasons
            // 
            this.cmbSeasons.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cmbSeasons.FormattingEnabled = true;
            this.cmbSeasons.Location = new System.Drawing.Point(561, 773);
            this.cmbSeasons.Name = "cmbSeasons";
            this.cmbSeasons.Size = new System.Drawing.Size(154, 24);
            this.cmbSeasons.TabIndex = 5;
            // 
            // lblGrandTotalExpense
            // 
            this.lblGrandTotalExpense.AutoSize = true;
            this.lblGrandTotalExpense.Font = new System.Drawing.Font("Microsoft Sans Serif", 9F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(162)));
            this.lblGrandTotalExpense.ForeColor = System.Drawing.Color.Red;
            this.lblGrandTotalExpense.Location = new System.Drawing.Point(19, 765);
            this.lblGrandTotalExpense.Name = "lblGrandTotalExpense";
            this.lblGrandTotalExpense.Size = new System.Drawing.Size(153, 18);
            this.lblGrandTotalExpense.TabIndex = 6;
            this.lblGrandTotalExpense.Text = "Toplam Gider: 0 TL";
            // 
            // lblGrandTotalIncome
            // 
            this.lblGrandTotalIncome.AutoSize = true;
            this.lblGrandTotalIncome.Font = new System.Drawing.Font("Microsoft Sans Serif", 9F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(162)));
            this.lblGrandTotalIncome.ForeColor = System.Drawing.Color.DarkTurquoise;
            this.lblGrandTotalIncome.Location = new System.Drawing.Point(19, 807);
            this.lblGrandTotalIncome.Name = "lblGrandTotalIncome";
            this.lblGrandTotalIncome.Size = new System.Drawing.Size(148, 18);
            this.lblGrandTotalIncome.TabIndex = 7;
            this.lblGrandTotalIncome.Text = "Toplam Gelir: 0 TL";
            // 
            // lblGrandTotalProfit
            // 
            this.lblGrandTotalProfit.AutoSize = true;
            this.lblGrandTotalProfit.Font = new System.Drawing.Font("Microsoft Sans Serif", 9F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(162)));
            this.lblGrandTotalProfit.ForeColor = System.Drawing.Color.LimeGreen;
            this.lblGrandTotalProfit.Location = new System.Drawing.Point(19, 844);
            this.lblGrandTotalProfit.Name = "lblGrandTotalProfit";
            this.lblGrandTotalProfit.Size = new System.Drawing.Size(151, 18);
            this.lblGrandTotalProfit.TabIndex = 8;
            this.lblGrandTotalProfit.Text = "NET DURUM: 0 TL";
            // 
            // Form1
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(8F, 16F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(1155, 957);
            this.Controls.Add(this.tabControl1);
            this.Name = "Form1";
            this.Text = "Çiftlik Yönetim Sistemi";
            this.Load += new System.EventHandler(this.Form1_Load);
            this.tabControl1.ResumeLayout(false);
            this.tabPage1.ResumeLayout(false);
            this.tabPage1.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dgvFields)).EndInit();
            this.tabPage2.ResumeLayout(false);
            this.tabPage2.PerformLayout();
            this.groupBox1.ResumeLayout(false);
            this.groupBox1.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dgvCycles)).EndInit();
            this.tabPage3.ResumeLayout(false);
            this.tabPage3.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dgvGeneralReport)).EndInit();
            this.groupBox3.ResumeLayout(false);
            this.groupBox3.PerformLayout();
            this.groupBox2.ResumeLayout(false);
            this.groupBox2.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dgvAnalysis)).EndInit();
            this.ResumeLayout(false);

        }

        private void label3_Click(object sender, EventArgs e)
        {
            throw new NotImplementedException();
        }

        #endregion

        private System.Windows.Forms.TabControl tabControl1;
        private System.Windows.Forms.TabPage tabPage1;
        private System.Windows.Forms.TabPage tabPage2;
        private System.Windows.Forms.TabPage tabPage3;
        private System.Windows.Forms.DataGridView dgvFields;
        private System.Windows.Forms.Label label3;
        private System.Windows.Forms.Label label2;
        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.TextBox txtLocation;
        private System.Windows.Forms.TextBox txtFieldSize;
        private System.Windows.Forms.TextBox txtFieldName;
        private System.Windows.Forms.Button btnDeleteField;
        private System.Windows.Forms.Button btnUpdateField;
        private System.Windows.Forms.Button btnAddField;
        private System.Windows.Forms.Label label4;
        private System.Windows.Forms.ComboBox cmbFields;
        private System.Windows.Forms.Label label6;
        private System.Windows.Forms.DateTimePicker dtpPlantingDate;
        private System.Windows.Forms.Label label5;
        private System.Windows.Forms.TextBox txtCropName;
        private System.Windows.Forms.Button btnAddCycle;
        private System.Windows.Forms.CheckBox chkIsHarvested;
        private System.Windows.Forms.DataGridView dgvCycles;
        private System.Windows.Forms.GroupBox groupBox1;
        private System.Windows.Forms.Label lblFieldInfo;
        private System.Windows.Forms.ComboBox cmbExpenseFields;
        private System.Windows.Forms.Label label7;
        private System.Windows.Forms.Label label9;
        private System.Windows.Forms.ComboBox cmbExpenseType;
        private System.Windows.Forms.Label label8;
        private System.Windows.Forms.TextBox txtUnitPrice;
        private System.Windows.Forms.Label label10;
        private System.Windows.Forms.TextBox txtPerAcreQty;
        private System.Windows.Forms.Button btnSaveExpense;
        private System.Windows.Forms.DateTimePicker dtpExpenseDate;
        private System.Windows.Forms.Label label11;
        private System.Windows.Forms.GroupBox groupBox2;
        private System.Windows.Forms.Label label12;
        private System.Windows.Forms.ComboBox cmbAnalysisCycles;
        private System.Windows.Forms.GroupBox groupBox3;
        private System.Windows.Forms.TextBox txtYieldPerAcre;
        private System.Windows.Forms.Label label13;
        private System.Windows.Forms.Label lblTotalCost;
        private System.Windows.Forms.DataGridView dgvAnalysis;
        private System.Windows.Forms.Button btnCalculateAndSave;
        private System.Windows.Forms.TextBox txtRealSalePrice;
        private System.Windows.Forms.Label label15;
        private System.Windows.Forms.Label lblSuggestion;
        private System.Windows.Forms.Button btnGetSuggestion;
        private System.Windows.Forms.TextBox txtInflationRate;
        private System.Windows.Forms.Label label14;
        private System.Windows.Forms.Button btnGeneralReport;
        private System.Windows.Forms.DataGridView dgvGeneralReport;
        private System.Windows.Forms.Label lblResult;
        private System.Windows.Forms.Label label17;
        private System.Windows.Forms.DateTimePicker dtpHarvestDate;
        private System.Windows.Forms.Label label16;
        private System.Windows.Forms.Label lblGrandTotalIncome;
        private System.Windows.Forms.Label lblGrandTotalExpense;
        private System.Windows.Forms.ComboBox cmbSeasons;
        private System.Windows.Forms.Label lblGrandTotalProfit;
    }
}

