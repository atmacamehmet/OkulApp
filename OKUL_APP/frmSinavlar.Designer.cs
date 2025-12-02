namespace OKUL_APP
{
    partial class frmSinavlar
    {
        /// <summary>
        /// Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        /// Clean up any resources being used.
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
        /// Required method for Designer support - do not modify
        /// the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            this.txtSinavAd = new System.Windows.Forms.TextBox();
            this.cmbSinav_Tipi = new System.Windows.Forms.ComboBox();
            this.cmbDers = new System.Windows.Forms.ComboBox();
            this.dtpSinavlar = new System.Windows.Forms.DateTimePicker();
            this.txtNotlar = new System.Windows.Forms.TextBox();
            this.cmbSinif = new System.Windows.Forms.ComboBox();
            this.label1 = new System.Windows.Forms.Label();
            this.label6 = new System.Windows.Forms.Label();
            this.label7 = new System.Windows.Forms.Label();
            this.grdSinavlar = new System.Windows.Forms.DataGridView();
            this.label8 = new System.Windows.Forms.Label();
            this.label9 = new System.Windows.Forms.Label();
            this.label10 = new System.Windows.Forms.Label();
            this.btnSil = new System.Windows.Forms.Button();
            this.btnGuncelle = new System.Windows.Forms.Button();
            this.btnKaydet = new System.Windows.Forms.Button();
            this.txt_Id = new System.Windows.Forms.TextBox();
            this.cmbOgrenci = new System.Windows.Forms.ComboBox();
            this.cmbOgretmenler = new System.Windows.Forms.ComboBox();
            this.label2 = new System.Windows.Forms.Label();
            this.label3 = new System.Windows.Forms.Label();
            this.lblSinavAd = new System.Windows.Forms.Label();
            this.lblOgrenci = new System.Windows.Forms.Label();
            this.lblOgretmen = new System.Windows.Forms.Label();
            this.lblSinavTipi = new System.Windows.Forms.Label();
            this.lblDers = new System.Windows.Forms.Label();
            this.lblSinavTarihi = new System.Windows.Forms.Label();
            this.lblNot = new System.Windows.Forms.Label();
            this.lblSinif = new System.Windows.Forms.Label();
            this.menuOgrenciler = new System.Windows.Forms.MenuStrip();
            this.oGRETMENLERToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.oĞRENCİLERToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.sINAVLARToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.dERSLERToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.bölümlerToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.sINIFLARToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.lOGLARToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.lblOgrenciNo = new System.Windows.Forms.Label();
            this.txtAra = new System.Windows.Forms.TextBox();
            this.btnAra = new System.Windows.Forms.Button();
            this.lblAra = new System.Windows.Forms.Label();
            this.sONUCLARToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            ((System.ComponentModel.ISupportInitialize)(this.grdSinavlar)).BeginInit();
            this.menuOgrenciler.SuspendLayout();
            this.SuspendLayout();
            // 
            // txtSinavAd
            // 
            this.txtSinavAd.Font = new System.Drawing.Font("Microsoft Sans Serif", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(162)));
            this.txtSinavAd.Location = new System.Drawing.Point(1413, 175);
            this.txtSinavAd.Name = "txtSinavAd";
            this.txtSinavAd.Size = new System.Drawing.Size(204, 26);
            this.txtSinavAd.TabIndex = 1;
            // 
            // cmbSinav_Tipi
            // 
            this.cmbSinav_Tipi.Font = new System.Drawing.Font("Microsoft Sans Serif", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(162)));
            this.cmbSinav_Tipi.FormattingEnabled = true;
            this.cmbSinav_Tipi.Location = new System.Drawing.Point(1413, 311);
            this.cmbSinav_Tipi.Name = "cmbSinav_Tipi";
            this.cmbSinav_Tipi.Size = new System.Drawing.Size(204, 28);
            this.cmbSinav_Tipi.TabIndex = 6;
            // 
            // cmbDers
            // 
            this.cmbDers.Font = new System.Drawing.Font("Microsoft Sans Serif", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(162)));
            this.cmbDers.FormattingEnabled = true;
            this.cmbDers.Location = new System.Drawing.Point(1413, 266);
            this.cmbDers.Name = "cmbDers";
            this.cmbDers.Size = new System.Drawing.Size(204, 28);
            this.cmbDers.TabIndex = 7;
            this.cmbDers.SelectedIndexChanged += new System.EventHandler(this.cmbDers_SelectedIndexChanged);
            // 
            // dtpSinavlar
            // 
            this.dtpSinavlar.Font = new System.Drawing.Font("Microsoft Sans Serif", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(162)));
            this.dtpSinavlar.Location = new System.Drawing.Point(1413, 409);
            this.dtpSinavlar.Name = "dtpSinavlar";
            this.dtpSinavlar.Size = new System.Drawing.Size(204, 26);
            this.dtpSinavlar.TabIndex = 8;
            // 
            // txtNotlar
            // 
            this.txtNotlar.Font = new System.Drawing.Font("Microsoft Sans Serif", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(162)));
            this.txtNotlar.Location = new System.Drawing.Point(1413, 453);
            this.txtNotlar.Name = "txtNotlar";
            this.txtNotlar.Size = new System.Drawing.Size(204, 26);
            this.txtNotlar.TabIndex = 9;
            // 
            // cmbSinif
            // 
            this.cmbSinif.Font = new System.Drawing.Font("Microsoft Sans Serif", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(162)));
            this.cmbSinif.FormattingEnabled = true;
            this.cmbSinif.Location = new System.Drawing.Point(1413, 495);
            this.cmbSinif.Name = "cmbSinif";
            this.cmbSinif.Size = new System.Drawing.Size(204, 28);
            this.cmbSinif.TabIndex = 10;
            // 
            // label1
            // 
            this.label1.AutoSize = true;
            this.label1.Font = new System.Drawing.Font("Microsoft Sans Serif", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(162)));
            this.label1.Location = new System.Drawing.Point(1328, 181);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(79, 20);
            this.label1.TabIndex = 11;
            this.label1.Text = "Sınav Adı:";
            // 
            // label6
            // 
            this.label6.AutoSize = true;
            this.label6.Font = new System.Drawing.Font("Microsoft Sans Serif", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(162)));
            this.label6.Location = new System.Drawing.Point(1327, 319);
            this.label6.Name = "label6";
            this.label6.Size = new System.Drawing.Size(80, 20);
            this.label6.TabIndex = 16;
            this.label6.Text = "Sınav Tipi:";
            // 
            // label7
            // 
            this.label7.AutoSize = true;
            this.label7.Font = new System.Drawing.Font("Microsoft Sans Serif", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(162)));
            this.label7.Location = new System.Drawing.Point(1354, 277);
            this.label7.Name = "label7";
            this.label7.Size = new System.Drawing.Size(47, 20);
            this.label7.TabIndex = 17;
            this.label7.Text = "Ders:";
            // 
            // grdSinavlar
            // 
            this.grdSinavlar.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.grdSinavlar.Location = new System.Drawing.Point(12, 63);
            this.grdSinavlar.Name = "grdSinavlar";
            this.grdSinavlar.Size = new System.Drawing.Size(1234, 766);
            this.grdSinavlar.TabIndex = 0;
            this.grdSinavlar.CellMouseClick += new System.Windows.Forms.DataGridViewCellMouseEventHandler(this.grdSinavlar_CellMouseClick);
            // 
            // label8
            // 
            this.label8.AutoSize = true;
            this.label8.Font = new System.Drawing.Font("Microsoft Sans Serif", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(162)));
            this.label8.Location = new System.Drawing.Point(1313, 415);
            this.label8.Name = "label8";
            this.label8.Size = new System.Drawing.Size(94, 20);
            this.label8.TabIndex = 18;
            this.label8.Text = "Sınav Tarihi:";
            // 
            // label9
            // 
            this.label9.AutoSize = true;
            this.label9.Font = new System.Drawing.Font("Microsoft Sans Serif", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(162)));
            this.label9.Location = new System.Drawing.Point(1369, 459);
            this.label9.Name = "label9";
            this.label9.Size = new System.Drawing.Size(38, 20);
            this.label9.TabIndex = 19;
            this.label9.Text = "Not:";
            // 
            // label10
            // 
            this.label10.AutoSize = true;
            this.label10.Font = new System.Drawing.Font("Microsoft Sans Serif", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(162)));
            this.label10.Location = new System.Drawing.Point(1363, 503);
            this.label10.Name = "label10";
            this.label10.Size = new System.Drawing.Size(44, 20);
            this.label10.TabIndex = 20;
            this.label10.Text = "Sınıf:";
            // 
            // btnSil
            // 
            this.btnSil.BackColor = System.Drawing.Color.Yellow;
            this.btnSil.Font = new System.Drawing.Font("Microsoft Sans Serif", 14.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(162)));
            this.btnSil.Location = new System.Drawing.Point(1555, 579);
            this.btnSil.Name = "btnSil";
            this.btnSil.Size = new System.Drawing.Size(105, 66);
            this.btnSil.TabIndex = 61;
            this.btnSil.Text = "SİL";
            this.btnSil.UseVisualStyleBackColor = false;
            this.btnSil.Click += new System.EventHandler(this.btnSil_Click);
            // 
            // btnGuncelle
            // 
            this.btnGuncelle.BackColor = System.Drawing.Color.Blue;
            this.btnGuncelle.Font = new System.Drawing.Font("Microsoft Sans Serif", 14.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(162)));
            this.btnGuncelle.Location = new System.Drawing.Point(1413, 579);
            this.btnGuncelle.Name = "btnGuncelle";
            this.btnGuncelle.Size = new System.Drawing.Size(136, 66);
            this.btnGuncelle.TabIndex = 60;
            this.btnGuncelle.Text = "GÜNCELLE";
            this.btnGuncelle.UseVisualStyleBackColor = false;
            this.btnGuncelle.Click += new System.EventHandler(this.btnGuncelle_Click);
            // 
            // btnKaydet
            // 
            this.btnKaydet.BackColor = System.Drawing.Color.Yellow;
            this.btnKaydet.Font = new System.Drawing.Font("Microsoft Sans Serif", 14.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(162)));
            this.btnKaydet.Location = new System.Drawing.Point(1296, 579);
            this.btnKaydet.Name = "btnKaydet";
            this.btnKaydet.Size = new System.Drawing.Size(105, 66);
            this.btnKaydet.TabIndex = 59;
            this.btnKaydet.Text = "KAYDET";
            this.btnKaydet.UseVisualStyleBackColor = false;
            this.btnKaydet.Click += new System.EventHandler(this.btnKaydet_Click);
            // 
            // txt_Id
            // 
            this.txt_Id.Location = new System.Drawing.Point(1480, 809);
            this.txt_Id.Name = "txt_Id";
            this.txt_Id.Size = new System.Drawing.Size(100, 20);
            this.txt_Id.TabIndex = 62;
            // 
            // cmbOgrenci
            // 
            this.cmbOgrenci.Font = new System.Drawing.Font("Microsoft Sans Serif", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(162)));
            this.cmbOgrenci.FormattingEnabled = true;
            this.cmbOgrenci.Location = new System.Drawing.Point(1413, 222);
            this.cmbOgrenci.Name = "cmbOgrenci";
            this.cmbOgrenci.Size = new System.Drawing.Size(204, 28);
            this.cmbOgrenci.TabIndex = 63;
            this.cmbOgrenci.SelectedIndexChanged += new System.EventHandler(this.cmbOgrenci_SelectedIndexChanged);
            // 
            // cmbOgretmenler
            // 
            this.cmbOgretmenler.Font = new System.Drawing.Font("Microsoft Sans Serif", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(162)));
            this.cmbOgretmenler.FormattingEnabled = true;
            this.cmbOgretmenler.Location = new System.Drawing.Point(1413, 362);
            this.cmbOgretmenler.Name = "cmbOgretmenler";
            this.cmbOgretmenler.Size = new System.Drawing.Size(204, 28);
            this.cmbOgretmenler.TabIndex = 64;
            // 
            // label2
            // 
            this.label2.AutoSize = true;
            this.label2.Font = new System.Drawing.Font("Microsoft Sans Serif", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(162)));
            this.label2.Location = new System.Drawing.Point(1266, 230);
            this.label2.Name = "label2";
            this.label2.Size = new System.Drawing.Size(141, 20);
            this.label2.TabIndex = 65;
            this.label2.Text = "Öğrenci Ad Soyad:";
            // 
            // label3
            // 
            this.label3.AutoSize = true;
            this.label3.Font = new System.Drawing.Font("Microsoft Sans Serif", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(162)));
            this.label3.Location = new System.Drawing.Point(1252, 365);
            this.label3.Name = "label3";
            this.label3.Size = new System.Drawing.Size(161, 20);
            this.label3.TabIndex = 66;
            this.label3.Text = "Öğretmen Ad Soyad: ";
            // 
            // lblSinavAd
            // 
            this.lblSinavAd.AutoSize = true;
            this.lblSinavAd.BackColor = System.Drawing.SystemColors.Control;
            this.lblSinavAd.Font = new System.Drawing.Font("Microsoft Sans Serif", 14.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(162)));
            this.lblSinavAd.ForeColor = System.Drawing.Color.Red;
            this.lblSinavAd.Location = new System.Drawing.Point(1596, 181);
            this.lblSinavAd.Name = "lblSinavAd";
            this.lblSinavAd.Size = new System.Drawing.Size(18, 24);
            this.lblSinavAd.TabIndex = 67;
            this.lblSinavAd.Text = "*";
            // 
            // lblOgrenci
            // 
            this.lblOgrenci.AutoSize = true;
            this.lblOgrenci.BackColor = System.Drawing.SystemColors.Control;
            this.lblOgrenci.Font = new System.Drawing.Font("Microsoft Sans Serif", 14.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(162)));
            this.lblOgrenci.ForeColor = System.Drawing.Color.Red;
            this.lblOgrenci.Location = new System.Drawing.Point(1596, 230);
            this.lblOgrenci.Name = "lblOgrenci";
            this.lblOgrenci.Size = new System.Drawing.Size(18, 24);
            this.lblOgrenci.TabIndex = 68;
            this.lblOgrenci.Text = "*";
            // 
            // lblOgretmen
            // 
            this.lblOgretmen.AutoSize = true;
            this.lblOgretmen.BackColor = System.Drawing.SystemColors.Control;
            this.lblOgretmen.Font = new System.Drawing.Font("Microsoft Sans Serif", 14.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(162)));
            this.lblOgretmen.ForeColor = System.Drawing.Color.Red;
            this.lblOgretmen.Location = new System.Drawing.Point(1596, 370);
            this.lblOgretmen.Name = "lblOgretmen";
            this.lblOgretmen.Size = new System.Drawing.Size(18, 24);
            this.lblOgretmen.TabIndex = 69;
            this.lblOgretmen.Text = "*";
            // 
            // lblSinavTipi
            // 
            this.lblSinavTipi.AutoSize = true;
            this.lblSinavTipi.BackColor = System.Drawing.SystemColors.Control;
            this.lblSinavTipi.Font = new System.Drawing.Font("Microsoft Sans Serif", 14.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(162)));
            this.lblSinavTipi.ForeColor = System.Drawing.Color.Red;
            this.lblSinavTipi.Location = new System.Drawing.Point(1596, 319);
            this.lblSinavTipi.Name = "lblSinavTipi";
            this.lblSinavTipi.Size = new System.Drawing.Size(18, 24);
            this.lblSinavTipi.TabIndex = 70;
            this.lblSinavTipi.Text = "*";
            // 
            // lblDers
            // 
            this.lblDers.AutoSize = true;
            this.lblDers.BackColor = System.Drawing.SystemColors.Control;
            this.lblDers.Font = new System.Drawing.Font("Microsoft Sans Serif", 14.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(162)));
            this.lblDers.ForeColor = System.Drawing.Color.Red;
            this.lblDers.Location = new System.Drawing.Point(1596, 274);
            this.lblDers.Name = "lblDers";
            this.lblDers.Size = new System.Drawing.Size(18, 24);
            this.lblDers.TabIndex = 71;
            this.lblDers.Text = "*";
            // 
            // lblSinavTarihi
            // 
            this.lblSinavTarihi.AutoSize = true;
            this.lblSinavTarihi.BackColor = System.Drawing.SystemColors.Control;
            this.lblSinavTarihi.Font = new System.Drawing.Font("Microsoft Sans Serif", 14.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(162)));
            this.lblSinavTarihi.ForeColor = System.Drawing.Color.Red;
            this.lblSinavTarihi.Location = new System.Drawing.Point(1596, 415);
            this.lblSinavTarihi.Name = "lblSinavTarihi";
            this.lblSinavTarihi.Size = new System.Drawing.Size(18, 24);
            this.lblSinavTarihi.TabIndex = 72;
            this.lblSinavTarihi.Text = "*";
            // 
            // lblNot
            // 
            this.lblNot.AutoSize = true;
            this.lblNot.BackColor = System.Drawing.SystemColors.Control;
            this.lblNot.Font = new System.Drawing.Font("Microsoft Sans Serif", 14.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(162)));
            this.lblNot.ForeColor = System.Drawing.Color.Red;
            this.lblNot.Location = new System.Drawing.Point(1596, 459);
            this.lblNot.Name = "lblNot";
            this.lblNot.Size = new System.Drawing.Size(18, 24);
            this.lblNot.TabIndex = 73;
            this.lblNot.Text = "*";
            // 
            // lblSinif
            // 
            this.lblSinif.AutoSize = true;
            this.lblSinif.BackColor = System.Drawing.SystemColors.Control;
            this.lblSinif.Font = new System.Drawing.Font("Microsoft Sans Serif", 14.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(162)));
            this.lblSinif.ForeColor = System.Drawing.Color.Red;
            this.lblSinif.Location = new System.Drawing.Point(1596, 503);
            this.lblSinif.Name = "lblSinif";
            this.lblSinif.Size = new System.Drawing.Size(18, 24);
            this.lblSinif.TabIndex = 74;
            this.lblSinif.Text = "*";
            // 
            // menuOgrenciler
            // 
            this.menuOgrenciler.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(0)))), ((int)(((byte)(0)))), ((int)(((byte)(192)))));
            this.menuOgrenciler.Font = new System.Drawing.Font("Segoe UI", 14.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(162)));
            this.menuOgrenciler.Items.AddRange(new System.Windows.Forms.ToolStripItem[] {
            this.oGRETMENLERToolStripMenuItem,
            this.oĞRENCİLERToolStripMenuItem,
            this.sINAVLARToolStripMenuItem,
            this.dERSLERToolStripMenuItem,
            this.bölümlerToolStripMenuItem,
            this.sINIFLARToolStripMenuItem,
            this.lOGLARToolStripMenuItem,
            this.sONUCLARToolStripMenuItem});
            this.menuOgrenciler.Location = new System.Drawing.Point(0, 0);
            this.menuOgrenciler.Name = "menuOgrenciler";
            this.menuOgrenciler.Size = new System.Drawing.Size(1649, 33);
            this.menuOgrenciler.TabIndex = 75;
            this.menuOgrenciler.Text = "Menu";
            // 
            // oGRETMENLERToolStripMenuItem
            // 
            this.oGRETMENLERToolStripMenuItem.Name = "oGRETMENLERToolStripMenuItem";
            this.oGRETMENLERToolStripMenuItem.Size = new System.Drawing.Size(160, 29);
            this.oGRETMENLERToolStripMenuItem.Text = "ÖĞRETMENLER";
            this.oGRETMENLERToolStripMenuItem.Click += new System.EventHandler(this.oGRETMENLERToolStripMenuItem_Click);
            // 
            // oĞRENCİLERToolStripMenuItem
            // 
            this.oĞRENCİLERToolStripMenuItem.Name = "oĞRENCİLERToolStripMenuItem";
            this.oĞRENCİLERToolStripMenuItem.Size = new System.Drawing.Size(139, 29);
            this.oĞRENCİLERToolStripMenuItem.Text = "ÖĞRENCİLER";
            this.oĞRENCİLERToolStripMenuItem.Click += new System.EventHandler(this.oĞRENCİLERToolStripMenuItem_Click);
            // 
            // sINAVLARToolStripMenuItem
            // 
            this.sINAVLARToolStripMenuItem.Enabled = false;
            this.sINAVLARToolStripMenuItem.Name = "sINAVLARToolStripMenuItem";
            this.sINAVLARToolStripMenuItem.Size = new System.Drawing.Size(116, 29);
            this.sINAVLARToolStripMenuItem.Text = "SINAVLAR";
            this.sINAVLARToolStripMenuItem.Click += new System.EventHandler(this.sINAVLARToolStripMenuItem_Click);
            // 
            // dERSLERToolStripMenuItem
            // 
            this.dERSLERToolStripMenuItem.Name = "dERSLERToolStripMenuItem";
            this.dERSLERToolStripMenuItem.Size = new System.Drawing.Size(103, 29);
            this.dERSLERToolStripMenuItem.Text = "DERSLER";
            this.dERSLERToolStripMenuItem.Click += new System.EventHandler(this.dERSLERToolStripMenuItem_Click);
            // 
            // bölümlerToolStripMenuItem
            // 
            this.bölümlerToolStripMenuItem.Name = "bölümlerToolStripMenuItem";
            this.bölümlerToolStripMenuItem.Size = new System.Drawing.Size(105, 29);
            this.bölümlerToolStripMenuItem.Text = "Bölümler";
            this.bölümlerToolStripMenuItem.Click += new System.EventHandler(this.bölümlerToolStripMenuItem_Click);
            // 
            // sINIFLARToolStripMenuItem
            // 
            this.sINIFLARToolStripMenuItem.Name = "sINIFLARToolStripMenuItem";
            this.sINIFLARToolStripMenuItem.Size = new System.Drawing.Size(107, 29);
            this.sINIFLARToolStripMenuItem.Text = "SINIFLAR";
            this.sINIFLARToolStripMenuItem.Click += new System.EventHandler(this.sINIFLARToolStripMenuItem_Click);
            // 
            // lOGLARToolStripMenuItem
            // 
            this.lOGLARToolStripMenuItem.Name = "lOGLARToolStripMenuItem";
            this.lOGLARToolStripMenuItem.Size = new System.Drawing.Size(97, 29);
            this.lOGLARToolStripMenuItem.Text = "LOGLAR";
            this.lOGLARToolStripMenuItem.Click += new System.EventHandler(this.lOGLARToolStripMenuItem_Click);
            // 
            // lblOgrenciNo
            // 
            this.lblOgrenciNo.AutoSize = true;
            this.lblOgrenciNo.Font = new System.Drawing.Font("Microsoft Sans Serif", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(162)));
            this.lblOgrenciNo.Location = new System.Drawing.Point(1319, 92);
            this.lblOgrenciNo.Name = "lblOgrenciNo";
            this.lblOgrenciNo.Size = new System.Drawing.Size(88, 20);
            this.lblOgrenciNo.TabIndex = 77;
            this.lblOgrenciNo.Text = "ÖğrenciNo:";
            // 
            // txtAra
            // 
            this.txtAra.Font = new System.Drawing.Font("Microsoft Sans Serif", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(162)));
            this.txtAra.Location = new System.Drawing.Point(1413, 86);
            this.txtAra.Name = "txtAra";
            this.txtAra.Size = new System.Drawing.Size(204, 26);
            this.txtAra.TabIndex = 76;
            // 
            // btnAra
            // 
            this.btnAra.BackColor = System.Drawing.Color.Blue;
            this.btnAra.Font = new System.Drawing.Font("Microsoft Sans Serif", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(162)));
            this.btnAra.ForeColor = System.Drawing.Color.Yellow;
            this.btnAra.Location = new System.Drawing.Point(1413, 124);
            this.btnAra.Name = "btnAra";
            this.btnAra.Size = new System.Drawing.Size(204, 31);
            this.btnAra.TabIndex = 79;
            this.btnAra.Text = "ARA";
            this.btnAra.UseVisualStyleBackColor = false;
            this.btnAra.Click += new System.EventHandler(this.btnAra_Click);
            // 
            // lblAra
            // 
            this.lblAra.AutoSize = true;
            this.lblAra.BackColor = System.Drawing.SystemColors.Control;
            this.lblAra.Font = new System.Drawing.Font("Microsoft Sans Serif", 14.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(162)));
            this.lblAra.ForeColor = System.Drawing.Color.Red;
            this.lblAra.Location = new System.Drawing.Point(1619, 92);
            this.lblAra.Name = "lblAra";
            this.lblAra.Size = new System.Drawing.Size(18, 24);
            this.lblAra.TabIndex = 80;
            this.lblAra.Text = "*";
            // 
            // sONUCLARToolStripMenuItem
            // 
            this.sONUCLARToolStripMenuItem.Name = "sONUCLARToolStripMenuItem";
            this.sONUCLARToolStripMenuItem.Size = new System.Drawing.Size(125, 29);
            this.sONUCLARToolStripMenuItem.Text = "SONUCLAR";
            this.sONUCLARToolStripMenuItem.Click += new System.EventHandler(this.sONUCLARToolStripMenuItem_Click);
            // 
            // frmSinavlar
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(1649, 841);
            this.Controls.Add(this.lblAra);
            this.Controls.Add(this.btnAra);
            this.Controls.Add(this.lblOgrenciNo);
            this.Controls.Add(this.txtAra);
            this.Controls.Add(this.menuOgrenciler);
            this.Controls.Add(this.lblSinif);
            this.Controls.Add(this.lblNot);
            this.Controls.Add(this.lblSinavTarihi);
            this.Controls.Add(this.lblDers);
            this.Controls.Add(this.lblSinavTipi);
            this.Controls.Add(this.lblOgretmen);
            this.Controls.Add(this.lblOgrenci);
            this.Controls.Add(this.lblSinavAd);
            this.Controls.Add(this.label3);
            this.Controls.Add(this.label2);
            this.Controls.Add(this.cmbOgretmenler);
            this.Controls.Add(this.cmbOgrenci);
            this.Controls.Add(this.txt_Id);
            this.Controls.Add(this.btnSil);
            this.Controls.Add(this.btnGuncelle);
            this.Controls.Add(this.btnKaydet);
            this.Controls.Add(this.label10);
            this.Controls.Add(this.label9);
            this.Controls.Add(this.label8);
            this.Controls.Add(this.label7);
            this.Controls.Add(this.label6);
            this.Controls.Add(this.label1);
            this.Controls.Add(this.cmbSinif);
            this.Controls.Add(this.txtNotlar);
            this.Controls.Add(this.dtpSinavlar);
            this.Controls.Add(this.cmbDers);
            this.Controls.Add(this.cmbSinav_Tipi);
            this.Controls.Add(this.txtSinavAd);
            this.Controls.Add(this.grdSinavlar);
            this.Name = "frmSinavlar";
            this.Text = "frmSinavlar";
            this.Load += new System.EventHandler(this.frmSinavlar_Load);
            ((System.ComponentModel.ISupportInitialize)(this.grdSinavlar)).EndInit();
            this.menuOgrenciler.ResumeLayout(false);
            this.menuOgrenciler.PerformLayout();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion
        private System.Windows.Forms.TextBox txtSinavAd;
        private System.Windows.Forms.ComboBox cmbSinav_Tipi;
        private System.Windows.Forms.ComboBox cmbDers;
        private System.Windows.Forms.DateTimePicker dtpSinavlar;
        private System.Windows.Forms.TextBox txtNotlar;
        private System.Windows.Forms.ComboBox cmbSinif;
        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.Label label6;
        private System.Windows.Forms.Label label7;
        private System.Windows.Forms.DataGridView grdSinavlar;
        private System.Windows.Forms.Label label8;
        private System.Windows.Forms.Label label9;
        private System.Windows.Forms.Label label10;
        private System.Windows.Forms.Button btnSil;
        private System.Windows.Forms.Button btnGuncelle;
        private System.Windows.Forms.Button btnKaydet;
        private System.Windows.Forms.TextBox txt_Id;
        private System.Windows.Forms.ComboBox cmbOgrenci;
        private System.Windows.Forms.ComboBox cmbOgretmenler;
        private System.Windows.Forms.Label label2;
        private System.Windows.Forms.Label label3;
        private System.Windows.Forms.Label lblSinavAd;
        private System.Windows.Forms.Label lblOgrenci;
        private System.Windows.Forms.Label lblOgretmen;
        private System.Windows.Forms.Label lblSinavTipi;
        private System.Windows.Forms.Label lblDers;
        private System.Windows.Forms.Label lblSinavTarihi;
        private System.Windows.Forms.Label lblNot;
        private System.Windows.Forms.Label lblSinif;
        private System.Windows.Forms.MenuStrip menuOgrenciler;
        private System.Windows.Forms.ToolStripMenuItem oGRETMENLERToolStripMenuItem;
        private System.Windows.Forms.ToolStripMenuItem oĞRENCİLERToolStripMenuItem;
        private System.Windows.Forms.ToolStripMenuItem sINAVLARToolStripMenuItem;
        private System.Windows.Forms.ToolStripMenuItem dERSLERToolStripMenuItem;
        private System.Windows.Forms.ToolStripMenuItem bölümlerToolStripMenuItem;
        private System.Windows.Forms.ToolStripMenuItem sINIFLARToolStripMenuItem;
        private System.Windows.Forms.ToolStripMenuItem lOGLARToolStripMenuItem;
        private System.Windows.Forms.Label lblOgrenciNo;
        private System.Windows.Forms.TextBox txtAra;
        private System.Windows.Forms.Button btnAra;
        private System.Windows.Forms.Label lblAra;
        private System.Windows.Forms.ToolStripMenuItem sONUCLARToolStripMenuItem;
    }
}