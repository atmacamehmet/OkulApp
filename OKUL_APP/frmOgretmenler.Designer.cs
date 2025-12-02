namespace OKUL_APP
{
    partial class frmOgretmenler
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
            this.groupBox1 = new System.Windows.Forms.GroupBox();
            this.rdmKadin = new System.Windows.Forms.RadioButton();
            this.rdmErkek = new System.Windows.Forms.RadioButton();
            this.label6 = new System.Windows.Forms.Label();
            this.btnSil = new System.Windows.Forms.Button();
            this.btnGuncelle = new System.Windows.Forms.Button();
            this.btnKaydet = new System.Windows.Forms.Button();
            this.label7 = new System.Windows.Forms.Label();
            this.cmbSehir = new System.Windows.Forms.ComboBox();
            this.cmbDers = new System.Windows.Forms.ComboBox();
            this.label5 = new System.Windows.Forms.Label();
            this.label4 = new System.Windows.Forms.Label();
            this.label3 = new System.Windows.Forms.Label();
            this.label2 = new System.Windows.Forms.Label();
            this.label1 = new System.Windows.Forms.Label();
            this.rdmYapmadi = new System.Windows.Forms.RadioButton();
            this.rdmYapti = new System.Windows.Forms.RadioButton();
            this.txtOgretmenSoyad = new System.Windows.Forms.TextBox();
            this.txtOgretmenAd = new System.Windows.Forms.TextBox();
            this.grdOgretmenler = new System.Windows.Forms.DataGridView();
            this.textBox1 = new System.Windows.Forms.TextBox();
            this.dtpOgretmenler = new System.Windows.Forms.DateTimePicker();
            this.lblDogum = new System.Windows.Forms.Label();
            this.lblSehir = new System.Windows.Forms.Label();
            this.lblDers = new System.Windows.Forms.Label();
            this.lblSoyad = new System.Windows.Forms.Label();
            this.lblAd = new System.Windows.Forms.Label();
            this.menuOgrenciler = new System.Windows.Forms.MenuStrip();
            this.oGRETMENLERToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.oĞRENCİLERToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.sINAVLARToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.dERSLERToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.bÖLÜMLERToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.sINIFLARToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.lOGLARToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.sONUCLARToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.groupBox1.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.grdOgretmenler)).BeginInit();
            this.menuOgrenciler.SuspendLayout();
            this.SuspendLayout();
            // 
            // groupBox1
            // 
            this.groupBox1.Controls.Add(this.rdmKadin);
            this.groupBox1.Controls.Add(this.rdmErkek);
            this.groupBox1.Controls.Add(this.label6);
            this.groupBox1.Location = new System.Drawing.Point(949, 339);
            this.groupBox1.Name = "groupBox1";
            this.groupBox1.Size = new System.Drawing.Size(308, 52);
            this.groupBox1.TabIndex = 40;
            this.groupBox1.TabStop = false;
            this.groupBox1.Text = "groupBox1";
            // 
            // rdmKadin
            // 
            this.rdmKadin.AutoSize = true;
            this.rdmKadin.Font = new System.Drawing.Font("Microsoft Sans Serif", 11.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(162)));
            this.rdmKadin.Location = new System.Drawing.Point(227, 19);
            this.rdmKadin.Name = "rdmKadin";
            this.rdmKadin.Size = new System.Drawing.Size(75, 22);
            this.rdmKadin.TabIndex = 7;
            this.rdmKadin.TabStop = true;
            this.rdmKadin.Text = "KADIN";
            this.rdmKadin.UseVisualStyleBackColor = true;
            // 
            // rdmErkek
            // 
            this.rdmErkek.AutoSize = true;
            this.rdmErkek.Font = new System.Drawing.Font("Microsoft Sans Serif", 11.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(162)));
            this.rdmErkek.Location = new System.Drawing.Point(122, 19);
            this.rdmErkek.Name = "rdmErkek";
            this.rdmErkek.Size = new System.Drawing.Size(82, 22);
            this.rdmErkek.TabIndex = 6;
            this.rdmErkek.TabStop = true;
            this.rdmErkek.Text = "ERKEK";
            this.rdmErkek.UseVisualStyleBackColor = true;
            // 
            // label6
            // 
            this.label6.AutoSize = true;
            this.label6.Font = new System.Drawing.Font("Microsoft Sans Serif", 11.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(162)));
            this.label6.Location = new System.Drawing.Point(19, 21);
            this.label6.Name = "label6";
            this.label6.Size = new System.Drawing.Size(92, 18);
            this.label6.TabIndex = 17;
            this.label6.Text = "CİNSİYET: ";
            // 
            // btnSil
            // 
            this.btnSil.BackColor = System.Drawing.Color.Yellow;
            this.btnSil.Font = new System.Drawing.Font("Microsoft Sans Serif", 14.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(162)));
            this.btnSil.Location = new System.Drawing.Point(1215, 451);
            this.btnSil.Name = "btnSil";
            this.btnSil.Size = new System.Drawing.Size(105, 53);
            this.btnSil.TabIndex = 39;
            this.btnSil.Text = "SİL";
            this.btnSil.UseVisualStyleBackColor = false;
            this.btnSil.Click += new System.EventHandler(this.btnSil_Click_1);
            // 
            // btnGuncelle
            // 
            this.btnGuncelle.BackColor = System.Drawing.Color.Blue;
            this.btnGuncelle.Font = new System.Drawing.Font("Microsoft Sans Serif", 14.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(162)));
            this.btnGuncelle.Location = new System.Drawing.Point(1073, 451);
            this.btnGuncelle.Name = "btnGuncelle";
            this.btnGuncelle.Size = new System.Drawing.Size(136, 53);
            this.btnGuncelle.TabIndex = 38;
            this.btnGuncelle.Text = "GÜNCELLE";
            this.btnGuncelle.UseVisualStyleBackColor = false;
            this.btnGuncelle.Click += new System.EventHandler(this.btnGuncelle_Click);
            // 
            // btnKaydet
            // 
            this.btnKaydet.BackColor = System.Drawing.Color.Yellow;
            this.btnKaydet.Font = new System.Drawing.Font("Microsoft Sans Serif", 14.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(162)));
            this.btnKaydet.Location = new System.Drawing.Point(956, 451);
            this.btnKaydet.Name = "btnKaydet";
            this.btnKaydet.Size = new System.Drawing.Size(105, 53);
            this.btnKaydet.TabIndex = 37;
            this.btnKaydet.Text = "KAYDET";
            this.btnKaydet.UseVisualStyleBackColor = false;
            this.btnKaydet.Click += new System.EventHandler(this.btnKaydet_Click);
            // 
            // label7
            // 
            this.label7.AutoSize = true;
            this.label7.Font = new System.Drawing.Font("Microsoft Sans Serif", 11.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(162)));
            this.label7.Location = new System.Drawing.Point(953, 423);
            this.label7.Name = "label7";
            this.label7.Size = new System.Drawing.Size(97, 18);
            this.label7.TabIndex = 36;
            this.label7.Text = "ASKERLİK: ";
            // 
            // cmbSehir
            // 
            this.cmbSehir.Font = new System.Drawing.Font("Microsoft Sans Serif", 11.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(162)));
            this.cmbSehir.FormattingEnabled = true;
            this.cmbSehir.Location = new System.Drawing.Point(1061, 262);
            this.cmbSehir.Name = "cmbSehir";
            this.cmbSehir.Size = new System.Drawing.Size(196, 26);
            this.cmbSehir.TabIndex = 35;
            // 
            // cmbDers
            // 
            this.cmbDers.Font = new System.Drawing.Font("Microsoft Sans Serif", 11.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(162)));
            this.cmbDers.FormattingEnabled = true;
            this.cmbDers.Location = new System.Drawing.Point(1061, 227);
            this.cmbDers.Name = "cmbDers";
            this.cmbDers.Size = new System.Drawing.Size(196, 26);
            this.cmbDers.TabIndex = 34;
            // 
            // label5
            // 
            this.label5.AutoSize = true;
            this.label5.Font = new System.Drawing.Font("Microsoft Sans Serif", 11.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(162)));
            this.label5.Location = new System.Drawing.Point(916, 300);
            this.label5.Name = "label5";
            this.label5.Size = new System.Drawing.Size(134, 18);
            this.label5.TabIndex = 33;
            this.label5.Text = "DOĞUM TARİHİ:";
            // 
            // label4
            // 
            this.label4.AutoSize = true;
            this.label4.Font = new System.Drawing.Font("Microsoft Sans Serif", 11.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(162)));
            this.label4.Location = new System.Drawing.Point(991, 235);
            this.label4.Name = "label4";
            this.label4.Size = new System.Drawing.Size(59, 18);
            this.label4.TabIndex = 32;
            this.label4.Text = "DERS:";
            // 
            // label3
            // 
            this.label3.AutoSize = true;
            this.label3.Font = new System.Drawing.Font("Microsoft Sans Serif", 11.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(162)));
            this.label3.Location = new System.Drawing.Point(946, 270);
            this.label3.Name = "label3";
            this.label3.Size = new System.Drawing.Size(104, 18);
            this.label3.TabIndex = 31;
            this.label3.Text = "MEMLEKET:";
            // 
            // label2
            // 
            this.label2.AutoSize = true;
            this.label2.Font = new System.Drawing.Font("Microsoft Sans Serif", 11.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(162)));
            this.label2.Location = new System.Drawing.Point(976, 200);
            this.label2.Name = "label2";
            this.label2.Size = new System.Drawing.Size(74, 18);
            this.label2.TabIndex = 30;
            this.label2.Text = "SOYAD: ";
            // 
            // label1
            // 
            this.label1.AutoSize = true;
            this.label1.Font = new System.Drawing.Font("Microsoft Sans Serif", 11.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(162)));
            this.label1.Location = new System.Drawing.Point(1010, 164);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(40, 18);
            this.label1.TabIndex = 29;
            this.label1.Text = "AD: ";
            // 
            // rdmYapmadi
            // 
            this.rdmYapmadi.AutoSize = true;
            this.rdmYapmadi.Font = new System.Drawing.Font("Microsoft Sans Serif", 11.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(162)));
            this.rdmYapmadi.Location = new System.Drawing.Point(1166, 423);
            this.rdmYapmadi.Name = "rdmYapmadi";
            this.rdmYapmadi.Size = new System.Drawing.Size(97, 22);
            this.rdmYapmadi.TabIndex = 28;
            this.rdmYapmadi.TabStop = true;
            this.rdmYapmadi.Text = "YAPMADI";
            this.rdmYapmadi.UseVisualStyleBackColor = true;
            // 
            // rdmYapti
            // 
            this.rdmYapti.AutoSize = true;
            this.rdmYapti.Font = new System.Drawing.Font("Microsoft Sans Serif", 11.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(162)));
            this.rdmYapti.Location = new System.Drawing.Point(1061, 423);
            this.rdmYapti.Name = "rdmYapti";
            this.rdmYapti.Size = new System.Drawing.Size(71, 22);
            this.rdmYapti.TabIndex = 27;
            this.rdmYapti.TabStop = true;
            this.rdmYapti.Text = "YAPTI";
            this.rdmYapti.UseVisualStyleBackColor = true;
            // 
            // txtOgretmenSoyad
            // 
            this.txtOgretmenSoyad.Font = new System.Drawing.Font("Microsoft Sans Serif", 11.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(162)));
            this.txtOgretmenSoyad.Location = new System.Drawing.Point(1061, 194);
            this.txtOgretmenSoyad.Name = "txtOgretmenSoyad";
            this.txtOgretmenSoyad.Size = new System.Drawing.Size(196, 24);
            this.txtOgretmenSoyad.TabIndex = 25;
            // 
            // txtOgretmenAd
            // 
            this.txtOgretmenAd.Font = new System.Drawing.Font("Microsoft Sans Serif", 11.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(162)));
            this.txtOgretmenAd.Location = new System.Drawing.Point(1061, 164);
            this.txtOgretmenAd.Name = "txtOgretmenAd";
            this.txtOgretmenAd.Size = new System.Drawing.Size(196, 24);
            this.txtOgretmenAd.TabIndex = 24;
            // 
            // grdOgretmenler
            // 
            this.grdOgretmenler.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.grdOgretmenler.Location = new System.Drawing.Point(-1, 81);
            this.grdOgretmenler.Name = "grdOgretmenler";
            this.grdOgretmenler.Size = new System.Drawing.Size(885, 546);
            this.grdOgretmenler.TabIndex = 23;
            this.grdOgretmenler.CellMouseClick += new System.Windows.Forms.DataGridViewCellMouseEventHandler(this.grdOgretmenler_CellMouseClick);
            // 
            // textBox1
            // 
            this.textBox1.Location = new System.Drawing.Point(994, 627);
            this.textBox1.Name = "textBox1";
            this.textBox1.Size = new System.Drawing.Size(183, 20);
            this.textBox1.TabIndex = 41;
            // 
            // dtpOgretmenler
            // 
            this.dtpOgretmenler.CustomFormat = "dd/MM/yyyy";
            this.dtpOgretmenler.Format = System.Windows.Forms.DateTimePickerFormat.Custom;
            this.dtpOgretmenler.Location = new System.Drawing.Point(1062, 300);
            this.dtpOgretmenler.Name = "dtpOgretmenler";
            this.dtpOgretmenler.Size = new System.Drawing.Size(195, 20);
            this.dtpOgretmenler.TabIndex = 65;
            // 
            // lblDogum
            // 
            this.lblDogum.AutoSize = true;
            this.lblDogum.Font = new System.Drawing.Font("Microsoft Sans Serif", 15.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(162)));
            this.lblDogum.ForeColor = System.Drawing.Color.Red;
            this.lblDogum.Location = new System.Drawing.Point(1263, 300);
            this.lblDogum.Name = "lblDogum";
            this.lblDogum.Size = new System.Drawing.Size(21, 25);
            this.lblDogum.TabIndex = 74;
            this.lblDogum.Text = "*";
            this.lblDogum.Visible = false;
            // 
            // lblSehir
            // 
            this.lblSehir.AutoSize = true;
            this.lblSehir.Font = new System.Drawing.Font("Microsoft Sans Serif", 15.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(162)));
            this.lblSehir.ForeColor = System.Drawing.Color.Red;
            this.lblSehir.Location = new System.Drawing.Point(1263, 262);
            this.lblSehir.Name = "lblSehir";
            this.lblSehir.Size = new System.Drawing.Size(21, 25);
            this.lblSehir.TabIndex = 73;
            this.lblSehir.Text = "*";
            this.lblSehir.Visible = false;
            // 
            // lblDers
            // 
            this.lblDers.AutoSize = true;
            this.lblDers.Font = new System.Drawing.Font("Microsoft Sans Serif", 15.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(162)));
            this.lblDers.ForeColor = System.Drawing.Color.Red;
            this.lblDers.Location = new System.Drawing.Point(1263, 225);
            this.lblDers.Name = "lblDers";
            this.lblDers.Size = new System.Drawing.Size(21, 25);
            this.lblDers.TabIndex = 72;
            this.lblDers.Text = "*";
            this.lblDers.Visible = false;
            // 
            // lblSoyad
            // 
            this.lblSoyad.AutoSize = true;
            this.lblSoyad.Font = new System.Drawing.Font("Microsoft Sans Serif", 15.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(162)));
            this.lblSoyad.ForeColor = System.Drawing.Color.Red;
            this.lblSoyad.Location = new System.Drawing.Point(1263, 194);
            this.lblSoyad.Name = "lblSoyad";
            this.lblSoyad.Size = new System.Drawing.Size(21, 25);
            this.lblSoyad.TabIndex = 71;
            this.lblSoyad.Text = "*";
            this.lblSoyad.Visible = false;
            // 
            // lblAd
            // 
            this.lblAd.AutoSize = true;
            this.lblAd.Font = new System.Drawing.Font("Microsoft Sans Serif", 15.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(162)));
            this.lblAd.ForeColor = System.Drawing.Color.Red;
            this.lblAd.Location = new System.Drawing.Point(1263, 164);
            this.lblAd.Name = "lblAd";
            this.lblAd.Size = new System.Drawing.Size(21, 25);
            this.lblAd.TabIndex = 70;
            this.lblAd.Text = "*";
            this.lblAd.Visible = false;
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
            this.bÖLÜMLERToolStripMenuItem,
            this.sINIFLARToolStripMenuItem,
            this.lOGLARToolStripMenuItem,
            this.sONUCLARToolStripMenuItem});
            this.menuOgrenciler.Location = new System.Drawing.Point(0, 0);
            this.menuOgrenciler.Name = "menuOgrenciler";
            this.menuOgrenciler.Size = new System.Drawing.Size(1400, 33);
            this.menuOgrenciler.TabIndex = 75;
            this.menuOgrenciler.Text = "Menu";
            // 
            // oGRETMENLERToolStripMenuItem
            // 
            this.oGRETMENLERToolStripMenuItem.Enabled = false;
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
            // bÖLÜMLERToolStripMenuItem
            // 
            this.bÖLÜMLERToolStripMenuItem.Name = "bÖLÜMLERToolStripMenuItem";
            this.bÖLÜMLERToolStripMenuItem.Size = new System.Drawing.Size(124, 29);
            this.bÖLÜMLERToolStripMenuItem.Text = "BÖLÜMLER";
            this.bÖLÜMLERToolStripMenuItem.Click += new System.EventHandler(this.bÖLÜMLERToolStripMenuItem_Click);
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
            // sONUCLARToolStripMenuItem
            // 
            this.sONUCLARToolStripMenuItem.Name = "sONUCLARToolStripMenuItem";
            this.sONUCLARToolStripMenuItem.Size = new System.Drawing.Size(125, 29);
            this.sONUCLARToolStripMenuItem.Text = "SONUCLAR";
            this.sONUCLARToolStripMenuItem.Click += new System.EventHandler(this.sONUCLARToolStripMenuItem_Click);
            // 
            // frmOgretmenler
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(1400, 641);
            this.Controls.Add(this.menuOgrenciler);
            this.Controls.Add(this.lblDogum);
            this.Controls.Add(this.lblSehir);
            this.Controls.Add(this.lblDers);
            this.Controls.Add(this.lblSoyad);
            this.Controls.Add(this.lblAd);
            this.Controls.Add(this.dtpOgretmenler);
            this.Controls.Add(this.textBox1);
            this.Controls.Add(this.groupBox1);
            this.Controls.Add(this.btnSil);
            this.Controls.Add(this.btnGuncelle);
            this.Controls.Add(this.btnKaydet);
            this.Controls.Add(this.label7);
            this.Controls.Add(this.cmbSehir);
            this.Controls.Add(this.cmbDers);
            this.Controls.Add(this.label5);
            this.Controls.Add(this.label4);
            this.Controls.Add(this.label3);
            this.Controls.Add(this.label2);
            this.Controls.Add(this.label1);
            this.Controls.Add(this.rdmYapmadi);
            this.Controls.Add(this.rdmYapti);
            this.Controls.Add(this.txtOgretmenSoyad);
            this.Controls.Add(this.txtOgretmenAd);
            this.Controls.Add(this.grdOgretmenler);
            this.Name = "frmOgretmenler";
            this.Text = "frmOgretmenle2";
            this.Load += new System.EventHandler(this.frmOgretmenle2_Load);
            this.groupBox1.ResumeLayout(false);
            this.groupBox1.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.grdOgretmenler)).EndInit();
            this.menuOgrenciler.ResumeLayout(false);
            this.menuOgrenciler.PerformLayout();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.GroupBox groupBox1;
        private System.Windows.Forms.RadioButton rdmKadin;
        private System.Windows.Forms.RadioButton rdmErkek;
        private System.Windows.Forms.Label label6;
        private System.Windows.Forms.Button btnSil;
        private System.Windows.Forms.Button btnGuncelle;
        private System.Windows.Forms.Button btnKaydet;
        private System.Windows.Forms.Label label7;
        private System.Windows.Forms.ComboBox cmbSehir;
        private System.Windows.Forms.ComboBox cmbDers;
        private System.Windows.Forms.Label label5;
        private System.Windows.Forms.Label label4;
        private System.Windows.Forms.Label label3;
        private System.Windows.Forms.Label label2;
        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.RadioButton rdmYapmadi;
        private System.Windows.Forms.RadioButton rdmYapti;
        private System.Windows.Forms.TextBox txtOgretmenSoyad;
        private System.Windows.Forms.TextBox txtOgretmenAd;
        private System.Windows.Forms.DataGridView grdOgretmenler;
        private System.Windows.Forms.TextBox textBox1;
        private System.Windows.Forms.DateTimePicker dtpOgretmenler;
        private System.Windows.Forms.Label lblDogum;
        private System.Windows.Forms.Label lblSehir;
        private System.Windows.Forms.Label lblDers;
        private System.Windows.Forms.Label lblSoyad;
        private System.Windows.Forms.Label lblAd;
        private System.Windows.Forms.MenuStrip menuOgrenciler;
        private System.Windows.Forms.ToolStripMenuItem oGRETMENLERToolStripMenuItem;
        private System.Windows.Forms.ToolStripMenuItem oĞRENCİLERToolStripMenuItem;
        private System.Windows.Forms.ToolStripMenuItem sINAVLARToolStripMenuItem;
        private System.Windows.Forms.ToolStripMenuItem dERSLERToolStripMenuItem;
        private System.Windows.Forms.ToolStripMenuItem bÖLÜMLERToolStripMenuItem;
        private System.Windows.Forms.ToolStripMenuItem sINIFLARToolStripMenuItem;
        private System.Windows.Forms.ToolStripMenuItem lOGLARToolStripMenuItem;
        private System.Windows.Forms.ToolStripMenuItem sONUCLARToolStripMenuItem;
    }
}