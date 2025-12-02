namespace OKUL_APP
{
    partial class frmBolumler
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
            this.menuOgrenciler = new System.Windows.Forms.MenuStrip();
            this.oGRETMENLERToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.oĞRENCİLERToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.sINAVLARToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.dERSLERToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.bOLÜMLERToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.sINIFLARToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.lOGLARToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.btnSil = new System.Windows.Forms.Button();
            this.btnGuncelle = new System.Windows.Forms.Button();
            this.btnKaydet = new System.Windows.Forms.Button();
            this.lblBolumAd = new System.Windows.Forms.Label();
            this.label1 = new System.Windows.Forms.Label();
            this.txtBolumAd = new System.Windows.Forms.TextBox();
            this.grdBolumler = new System.Windows.Forms.DataGridView();
            this.txtId = new System.Windows.Forms.TextBox();
            this.sONUCLARToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.menuOgrenciler.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.grdBolumler)).BeginInit();
            this.SuspendLayout();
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
            this.bOLÜMLERToolStripMenuItem,
            this.sINIFLARToolStripMenuItem,
            this.lOGLARToolStripMenuItem,
            this.sONUCLARToolStripMenuItem});
            this.menuOgrenciler.Location = new System.Drawing.Point(0, 0);
            this.menuOgrenciler.Name = "menuOgrenciler";
            this.menuOgrenciler.Size = new System.Drawing.Size(1170, 33);
            this.menuOgrenciler.TabIndex = 84;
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
            // bOLÜMLERToolStripMenuItem
            // 
            this.bOLÜMLERToolStripMenuItem.Enabled = false;
            this.bOLÜMLERToolStripMenuItem.Name = "bOLÜMLERToolStripMenuItem";
            this.bOLÜMLERToolStripMenuItem.Size = new System.Drawing.Size(124, 29);
            this.bOLÜMLERToolStripMenuItem.Text = "BÖLÜMLER";
            this.bOLÜMLERToolStripMenuItem.Click += new System.EventHandler(this.bOLÜMLERToolStripMenuItem_Click);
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
            // btnSil
            // 
            this.btnSil.BackColor = System.Drawing.Color.Yellow;
            this.btnSil.Font = new System.Drawing.Font("Microsoft Sans Serif", 14.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(162)));
            this.btnSil.Location = new System.Drawing.Point(1035, 208);
            this.btnSil.Name = "btnSil";
            this.btnSil.Size = new System.Drawing.Size(105, 66);
            this.btnSil.TabIndex = 83;
            this.btnSil.Text = "SİL";
            this.btnSil.UseVisualStyleBackColor = false;
            this.btnSil.Click += new System.EventHandler(this.btnSil_Click);
            // 
            // btnGuncelle
            // 
            this.btnGuncelle.BackColor = System.Drawing.Color.Blue;
            this.btnGuncelle.Font = new System.Drawing.Font("Microsoft Sans Serif", 14.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(162)));
            this.btnGuncelle.Location = new System.Drawing.Point(893, 208);
            this.btnGuncelle.Name = "btnGuncelle";
            this.btnGuncelle.Size = new System.Drawing.Size(136, 66);
            this.btnGuncelle.TabIndex = 82;
            this.btnGuncelle.Text = "GÜNCELLE";
            this.btnGuncelle.UseVisualStyleBackColor = false;
            this.btnGuncelle.Click += new System.EventHandler(this.btnGuncelle_Click);
            // 
            // btnKaydet
            // 
            this.btnKaydet.BackColor = System.Drawing.Color.Yellow;
            this.btnKaydet.Font = new System.Drawing.Font("Microsoft Sans Serif", 14.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(162)));
            this.btnKaydet.Location = new System.Drawing.Point(776, 208);
            this.btnKaydet.Name = "btnKaydet";
            this.btnKaydet.Size = new System.Drawing.Size(105, 66);
            this.btnKaydet.TabIndex = 81;
            this.btnKaydet.Text = "KAYDET";
            this.btnKaydet.UseVisualStyleBackColor = false;
            this.btnKaydet.Click += new System.EventHandler(this.btnKaydet_Click);
            // 
            // lblBolumAd
            // 
            this.lblBolumAd.AutoSize = true;
            this.lblBolumAd.BackColor = System.Drawing.SystemColors.Control;
            this.lblBolumAd.Font = new System.Drawing.Font("Microsoft Sans Serif", 14.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(162)));
            this.lblBolumAd.ForeColor = System.Drawing.Color.Red;
            this.lblBolumAd.Location = new System.Drawing.Point(1083, 128);
            this.lblBolumAd.Name = "lblBolumAd";
            this.lblBolumAd.Size = new System.Drawing.Size(18, 24);
            this.lblBolumAd.TabIndex = 80;
            this.lblBolumAd.Text = "*";
            // 
            // label1
            // 
            this.label1.AutoSize = true;
            this.label1.Font = new System.Drawing.Font("Microsoft Sans Serif", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(162)));
            this.label1.Location = new System.Drawing.Point(782, 131);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(85, 20);
            this.label1.TabIndex = 79;
            this.label1.Text = "Bölüm Adı:";
            // 
            // txtBolumAd
            // 
            this.txtBolumAd.Font = new System.Drawing.Font("Microsoft Sans Serif", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(162)));
            this.txtBolumAd.Location = new System.Drawing.Point(873, 122);
            this.txtBolumAd.Name = "txtBolumAd";
            this.txtBolumAd.Size = new System.Drawing.Size(204, 26);
            this.txtBolumAd.TabIndex = 78;
            // 
            // grdBolumler
            // 
            this.grdBolumler.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.grdBolumler.Location = new System.Drawing.Point(12, 52);
            this.grdBolumler.Name = "grdBolumler";
            this.grdBolumler.Size = new System.Drawing.Size(716, 399);
            this.grdBolumler.TabIndex = 77;
            this.grdBolumler.CellMouseClick += new System.Windows.Forms.DataGridViewCellMouseEventHandler(this.grdBolumler_CellMouseClick);
            // 
            // txtId
            // 
            this.txtId.Location = new System.Drawing.Point(816, 483);
            this.txtId.Name = "txtId";
            this.txtId.Size = new System.Drawing.Size(100, 20);
            this.txtId.TabIndex = 85;
            // 
            // sONUCLARToolStripMenuItem
            // 
            this.sONUCLARToolStripMenuItem.Name = "sONUCLARToolStripMenuItem";
            this.sONUCLARToolStripMenuItem.Size = new System.Drawing.Size(125, 29);
            this.sONUCLARToolStripMenuItem.Text = "SONUCLAR";
            this.sONUCLARToolStripMenuItem.Click += new System.EventHandler(this.sONUCLARToolStripMenuItem_Click);
            // 
            // frmBolumler
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(1170, 487);
            this.Controls.Add(this.txtId);
            this.Controls.Add(this.menuOgrenciler);
            this.Controls.Add(this.btnSil);
            this.Controls.Add(this.btnGuncelle);
            this.Controls.Add(this.btnKaydet);
            this.Controls.Add(this.lblBolumAd);
            this.Controls.Add(this.label1);
            this.Controls.Add(this.txtBolumAd);
            this.Controls.Add(this.grdBolumler);
            this.Name = "frmBolumler";
            this.Text = "frmBolumler";
            this.Load += new System.EventHandler(this.frmBolumler_Load);
            this.menuOgrenciler.ResumeLayout(false);
            this.menuOgrenciler.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.grdBolumler)).EndInit();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.MenuStrip menuOgrenciler;
        private System.Windows.Forms.ToolStripMenuItem oGRETMENLERToolStripMenuItem;
        private System.Windows.Forms.ToolStripMenuItem oĞRENCİLERToolStripMenuItem;
        private System.Windows.Forms.ToolStripMenuItem sINAVLARToolStripMenuItem;
        private System.Windows.Forms.ToolStripMenuItem dERSLERToolStripMenuItem;
        private System.Windows.Forms.Button btnSil;
        private System.Windows.Forms.Button btnGuncelle;
        private System.Windows.Forms.Button btnKaydet;
        private System.Windows.Forms.Label lblBolumAd;
        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.TextBox txtBolumAd;
        private System.Windows.Forms.DataGridView grdBolumler;
        private System.Windows.Forms.ToolStripMenuItem bOLÜMLERToolStripMenuItem;
        private System.Windows.Forms.TextBox txtId;
        private System.Windows.Forms.ToolStripMenuItem sINIFLARToolStripMenuItem;
        private System.Windows.Forms.ToolStripMenuItem lOGLARToolStripMenuItem;
        private System.Windows.Forms.ToolStripMenuItem sONUCLARToolStripMenuItem;
    }
}