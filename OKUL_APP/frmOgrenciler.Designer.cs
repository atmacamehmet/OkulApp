namespace OKUL_APP
{
    partial class frmOgrenciler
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
            this.txt_ogrenci_id = new System.Windows.Forms.TextBox();
            this.btnSil = new System.Windows.Forms.Button();
            this.btnGuncelle = new System.Windows.Forms.Button();
            this.btnKaydet = new System.Windows.Forms.Button();
            this.cmbSehir = new System.Windows.Forms.ComboBox();
            this.cmbBolum = new System.Windows.Forms.ComboBox();
            this.label5 = new System.Windows.Forms.Label();
            this.label4 = new System.Windows.Forms.Label();
            this.label3 = new System.Windows.Forms.Label();
            this.label2 = new System.Windows.Forms.Label();
            this.label1 = new System.Windows.Forms.Label();
            this.txtOgrenciSoyad = new System.Windows.Forms.TextBox();
            this.txtOgrenciAd = new System.Windows.Forms.TextBox();
            this.grdOgrenciler = new System.Windows.Forms.DataGridView();
            this.rdmKadin = new System.Windows.Forms.RadioButton();
            this.rdmErkek = new System.Windows.Forms.RadioButton();
            this.label6 = new System.Windows.Forms.Label();
            this.dtpOgrenciler = new System.Windows.Forms.DateTimePicker();
            this.lblAd = new System.Windows.Forms.Label();
            this.lblSoyad = new System.Windows.Forms.Label();
            this.lblBolum = new System.Windows.Forms.Label();
            this.lblSehir = new System.Windows.Forms.Label();
            this.lblDogum = new System.Windows.Forms.Label();
            this.menuOgrenciler = new System.Windows.Forms.MenuStrip();
            this.oGRETMENLERToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.oĞRENCİLERToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.sINAVLARToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.dERSLERToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.bÖLÜMLERToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.sINIFLARToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.lOGLARToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.sONUCLARToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            ((System.ComponentModel.ISupportInitialize)(this.grdOgrenciler)).BeginInit();
            this.menuOgrenciler.SuspendLayout();
            this.SuspendLayout();
            // 
            // txt_ogrenci_id
            // 
            this.txt_ogrenci_id.Location = new System.Drawing.Point(1004, 600);
            this.txt_ogrenci_id.Name = "txt_ogrenci_id";
            this.txt_ogrenci_id.Size = new System.Drawing.Size(183, 20);
            this.txt_ogrenci_id.TabIndex = 60;
            // 
            // btnSil
            // 
            this.btnSil.BackColor = System.Drawing.Color.Yellow;
            this.btnSil.Font = new System.Drawing.Font("Microsoft Sans Serif", 14.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(162)));
            this.btnSil.Location = new System.Drawing.Point(1181, 461);
            this.btnSil.Name = "btnSil";
            this.btnSil.Size = new System.Drawing.Size(105, 66);
            this.btnSil.TabIndex = 58;
            this.btnSil.Text = "SİL";
            this.btnSil.UseVisualStyleBackColor = false;
            this.btnSil.Click += new System.EventHandler(this.btnSil_Click);
            // 
            // btnGuncelle
            // 
            this.btnGuncelle.BackColor = System.Drawing.Color.Blue;
            this.btnGuncelle.Font = new System.Drawing.Font("Microsoft Sans Serif", 14.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(162)));
            this.btnGuncelle.Location = new System.Drawing.Point(1039, 461);
            this.btnGuncelle.Name = "btnGuncelle";
            this.btnGuncelle.Size = new System.Drawing.Size(136, 66);
            this.btnGuncelle.TabIndex = 57;
            this.btnGuncelle.Text = "GÜNCELLE";
            this.btnGuncelle.UseVisualStyleBackColor = false;
            this.btnGuncelle.Click += new System.EventHandler(this.btnGuncelle_Click);
            // 
            // btnKaydet
            // 
            this.btnKaydet.BackColor = System.Drawing.Color.Yellow;
            this.btnKaydet.Font = new System.Drawing.Font("Microsoft Sans Serif", 14.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(162)));
            this.btnKaydet.Location = new System.Drawing.Point(922, 461);
            this.btnKaydet.Name = "btnKaydet";
            this.btnKaydet.Size = new System.Drawing.Size(105, 66);
            this.btnKaydet.TabIndex = 56;
            this.btnKaydet.Text = "KAYDET";
            this.btnKaydet.UseVisualStyleBackColor = false;
            this.btnKaydet.Click += new System.EventHandler(this.btnKaydet_Click);
            // 
            // cmbSehir
            // 
            this.cmbSehir.Font = new System.Drawing.Font("Microsoft Sans Serif", 11.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(162)));
            this.cmbSehir.FormattingEnabled = true;
            this.cmbSehir.Location = new System.Drawing.Point(1064, 287);
            this.cmbSehir.Name = "cmbSehir";
            this.cmbSehir.Size = new System.Drawing.Size(196, 26);
            this.cmbSehir.TabIndex = 54;
            // 
            // cmbBolum
            // 
            this.cmbBolum.Font = new System.Drawing.Font("Microsoft Sans Serif", 11.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(162)));
            this.cmbBolum.FormattingEnabled = true;
            this.cmbBolum.Location = new System.Drawing.Point(1064, 252);
            this.cmbBolum.Name = "cmbBolum";
            this.cmbBolum.Size = new System.Drawing.Size(196, 26);
            this.cmbBolum.TabIndex = 53;
            // 
            // label5
            // 
            this.label5.AutoSize = true;
            this.label5.Font = new System.Drawing.Font("Microsoft Sans Serif", 11.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(162)));
            this.label5.Location = new System.Drawing.Point(919, 325);
            this.label5.Name = "label5";
            this.label5.Size = new System.Drawing.Size(134, 18);
            this.label5.TabIndex = 52;
            this.label5.Text = "DOĞUM TARİHİ:";
            // 
            // label4
            // 
            this.label4.AutoSize = true;
            this.label4.Font = new System.Drawing.Font("Microsoft Sans Serif", 11.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(162)));
            this.label4.Location = new System.Drawing.Point(971, 260);
            this.label4.Name = "label4";
            this.label4.Size = new System.Drawing.Size(72, 18);
            this.label4.TabIndex = 51;
            this.label4.Text = "BOLÜM:";
            // 
            // label3
            // 
            this.label3.AutoSize = true;
            this.label3.Font = new System.Drawing.Font("Microsoft Sans Serif", 11.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(162)));
            this.label3.Location = new System.Drawing.Point(949, 295);
            this.label3.Name = "label3";
            this.label3.Size = new System.Drawing.Size(104, 18);
            this.label3.TabIndex = 50;
            this.label3.Text = "MEMLEKET:";
            // 
            // label2
            // 
            this.label2.AutoSize = true;
            this.label2.Font = new System.Drawing.Font("Microsoft Sans Serif", 11.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(162)));
            this.label2.Location = new System.Drawing.Point(979, 225);
            this.label2.Name = "label2";
            this.label2.Size = new System.Drawing.Size(74, 18);
            this.label2.TabIndex = 49;
            this.label2.Text = "SOYAD: ";
            // 
            // label1
            // 
            this.label1.AutoSize = true;
            this.label1.Font = new System.Drawing.Font("Microsoft Sans Serif", 11.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(162)));
            this.label1.Location = new System.Drawing.Point(1013, 189);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(40, 18);
            this.label1.TabIndex = 48;
            this.label1.Text = "AD: ";
            // 
            // txtOgrenciSoyad
            // 
            this.txtOgrenciSoyad.Font = new System.Drawing.Font("Microsoft Sans Serif", 11.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(162)));
            this.txtOgrenciSoyad.Location = new System.Drawing.Point(1064, 219);
            this.txtOgrenciSoyad.Name = "txtOgrenciSoyad";
            this.txtOgrenciSoyad.Size = new System.Drawing.Size(196, 24);
            this.txtOgrenciSoyad.TabIndex = 44;
            // 
            // txtOgrenciAd
            // 
            this.txtOgrenciAd.Font = new System.Drawing.Font("Microsoft Sans Serif", 11.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(162)));
            this.txtOgrenciAd.Location = new System.Drawing.Point(1064, 189);
            this.txtOgrenciAd.Name = "txtOgrenciAd";
            this.txtOgrenciAd.Size = new System.Drawing.Size(196, 24);
            this.txtOgrenciAd.TabIndex = 43;
            // 
            // grdOgrenciler
            // 
            this.grdOgrenciler.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.grdOgrenciler.Location = new System.Drawing.Point(12, 74);
            this.grdOgrenciler.Name = "grdOgrenciler";
            this.grdOgrenciler.Size = new System.Drawing.Size(885, 546);
            this.grdOgrenciler.TabIndex = 42;
            this.grdOgrenciler.CellMouseClick += new System.Windows.Forms.DataGridViewCellMouseEventHandler(this.grdOgrenciler_CellMouseClick);
            // 
            // rdmKadin
            // 
            this.rdmKadin.AutoSize = true;
            this.rdmKadin.Font = new System.Drawing.Font("Microsoft Sans Serif", 11.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(162)));
            this.rdmKadin.Location = new System.Drawing.Point(1185, 389);
            this.rdmKadin.Name = "rdmKadin";
            this.rdmKadin.Size = new System.Drawing.Size(75, 22);
            this.rdmKadin.TabIndex = 62;
            this.rdmKadin.TabStop = true;
            this.rdmKadin.Text = "KADIN";
            this.rdmKadin.UseVisualStyleBackColor = true;
            // 
            // rdmErkek
            // 
            this.rdmErkek.AutoSize = true;
            this.rdmErkek.Font = new System.Drawing.Font("Microsoft Sans Serif", 11.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(162)));
            this.rdmErkek.Location = new System.Drawing.Point(1064, 389);
            this.rdmErkek.Name = "rdmErkek";
            this.rdmErkek.Size = new System.Drawing.Size(82, 22);
            this.rdmErkek.TabIndex = 61;
            this.rdmErkek.TabStop = true;
            this.rdmErkek.Text = "ERKEK";
            this.rdmErkek.UseVisualStyleBackColor = true;
            // 
            // label6
            // 
            this.label6.AutoSize = true;
            this.label6.Font = new System.Drawing.Font("Microsoft Sans Serif", 11.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(162)));
            this.label6.Location = new System.Drawing.Point(961, 389);
            this.label6.Name = "label6";
            this.label6.Size = new System.Drawing.Size(92, 18);
            this.label6.TabIndex = 63;
            this.label6.Text = "CİNSİYET: ";
            // 
            // dtpOgrenciler
            // 
            this.dtpOgrenciler.CustomFormat = "dd/MM/yyyy";
            this.dtpOgrenciler.Format = System.Windows.Forms.DateTimePickerFormat.Custom;
            this.dtpOgrenciler.Location = new System.Drawing.Point(1064, 325);
            this.dtpOgrenciler.Name = "dtpOgrenciler";
            this.dtpOgrenciler.Size = new System.Drawing.Size(200, 20);
            this.dtpOgrenciler.TabIndex = 64;
            // 
            // lblAd
            // 
            this.lblAd.AutoSize = true;
            this.lblAd.Font = new System.Drawing.Font("Microsoft Sans Serif", 15.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(162)));
            this.lblAd.ForeColor = System.Drawing.Color.Red;
            this.lblAd.Location = new System.Drawing.Point(1265, 189);
            this.lblAd.Name = "lblAd";
            this.lblAd.Size = new System.Drawing.Size(21, 25);
            this.lblAd.TabIndex = 65;
            this.lblAd.Text = "*";
            this.lblAd.Visible = false;
            // 
            // lblSoyad
            // 
            this.lblSoyad.AutoSize = true;
            this.lblSoyad.Font = new System.Drawing.Font("Microsoft Sans Serif", 15.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(162)));
            this.lblSoyad.ForeColor = System.Drawing.Color.Red;
            this.lblSoyad.Location = new System.Drawing.Point(1266, 220);
            this.lblSoyad.Name = "lblSoyad";
            this.lblSoyad.Size = new System.Drawing.Size(21, 25);
            this.lblSoyad.TabIndex = 66;
            this.lblSoyad.Text = "*";
            this.lblSoyad.Visible = false;
            // 
            // lblBolum
            // 
            this.lblBolum.AutoSize = true;
            this.lblBolum.Font = new System.Drawing.Font("Microsoft Sans Serif", 15.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(162)));
            this.lblBolum.ForeColor = System.Drawing.Color.Red;
            this.lblBolum.Location = new System.Drawing.Point(1266, 255);
            this.lblBolum.Name = "lblBolum";
            this.lblBolum.Size = new System.Drawing.Size(21, 25);
            this.lblBolum.TabIndex = 67;
            this.lblBolum.Text = "*";
            this.lblBolum.Visible = false;
            // 
            // lblSehir
            // 
            this.lblSehir.AutoSize = true;
            this.lblSehir.Font = new System.Drawing.Font("Microsoft Sans Serif", 15.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(162)));
            this.lblSehir.ForeColor = System.Drawing.Color.Red;
            this.lblSehir.Location = new System.Drawing.Point(1266, 287);
            this.lblSehir.Name = "lblSehir";
            this.lblSehir.Size = new System.Drawing.Size(21, 25);
            this.lblSehir.TabIndex = 68;
            this.lblSehir.Text = "*";
            this.lblSehir.Visible = false;
            // 
            // lblDogum
            // 
            this.lblDogum.AutoSize = true;
            this.lblDogum.Font = new System.Drawing.Font("Microsoft Sans Serif", 15.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(162)));
            this.lblDogum.ForeColor = System.Drawing.Color.Red;
            this.lblDogum.Location = new System.Drawing.Point(1266, 325);
            this.lblDogum.Name = "lblDogum";
            this.lblDogum.Size = new System.Drawing.Size(21, 25);
            this.lblDogum.TabIndex = 69;
            this.lblDogum.Text = "*";
            this.lblDogum.Visible = false;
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
            this.menuOgrenciler.Size = new System.Drawing.Size(1409, 33);
            this.menuOgrenciler.TabIndex = 70;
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
            this.oĞRENCİLERToolStripMenuItem.Enabled = false;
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
            // frmOgrenciler
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(1409, 664);
            this.Controls.Add(this.lblDogum);
            this.Controls.Add(this.lblSehir);
            this.Controls.Add(this.lblBolum);
            this.Controls.Add(this.lblSoyad);
            this.Controls.Add(this.lblAd);
            this.Controls.Add(this.dtpOgrenciler);
            this.Controls.Add(this.rdmKadin);
            this.Controls.Add(this.rdmErkek);
            this.Controls.Add(this.label6);
            this.Controls.Add(this.txt_ogrenci_id);
            this.Controls.Add(this.btnSil);
            this.Controls.Add(this.btnGuncelle);
            this.Controls.Add(this.btnKaydet);
            this.Controls.Add(this.cmbSehir);
            this.Controls.Add(this.cmbBolum);
            this.Controls.Add(this.label5);
            this.Controls.Add(this.label4);
            this.Controls.Add(this.label3);
            this.Controls.Add(this.label2);
            this.Controls.Add(this.label1);
            this.Controls.Add(this.txtOgrenciSoyad);
            this.Controls.Add(this.txtOgrenciAd);
            this.Controls.Add(this.grdOgrenciler);
            this.Controls.Add(this.menuOgrenciler);
            this.MainMenuStrip = this.menuOgrenciler;
            this.Name = "frmOgrenciler";
            this.Text = "frmOgrenciler";
            this.WindowState = System.Windows.Forms.FormWindowState.Maximized;
            this.Load += new System.EventHandler(this.frmOgrenciler_Load);
            ((System.ComponentModel.ISupportInitialize)(this.grdOgrenciler)).EndInit();
            this.menuOgrenciler.ResumeLayout(false);
            this.menuOgrenciler.PerformLayout();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.TextBox txt_ogrenci_id;
        private System.Windows.Forms.Button btnSil;
        private System.Windows.Forms.Button btnGuncelle;
        private System.Windows.Forms.Button btnKaydet;
        private System.Windows.Forms.ComboBox cmbSehir;
        private System.Windows.Forms.ComboBox cmbBolum;
        private System.Windows.Forms.Label label5;
        private System.Windows.Forms.Label label4;
        private System.Windows.Forms.Label label3;
        private System.Windows.Forms.Label label2;
        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.TextBox txtOgrenciSoyad;
        private System.Windows.Forms.TextBox txtOgrenciAd;
        private System.Windows.Forms.DataGridView grdOgrenciler;
        private System.Windows.Forms.RadioButton rdmKadin;
        private System.Windows.Forms.RadioButton rdmErkek;
        private System.Windows.Forms.Label label6;
        private System.Windows.Forms.DateTimePicker dtpOgrenciler;
        private System.Windows.Forms.Label lblAd;
        private System.Windows.Forms.Label lblSoyad;
        private System.Windows.Forms.Label lblBolum;
        private System.Windows.Forms.Label lblSehir;
        private System.Windows.Forms.Label lblDogum;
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