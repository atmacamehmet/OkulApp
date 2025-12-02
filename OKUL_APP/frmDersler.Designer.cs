namespace OKUL_APP
{
    partial class frmDersler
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
            this.grdDersler = new System.Windows.Forms.DataGridView();
            this.lblDersAd = new System.Windows.Forms.Label();
            this.label1 = new System.Windows.Forms.Label();
            this.txtDersAd = new System.Windows.Forms.TextBox();
            this.btnSil = new System.Windows.Forms.Button();
            this.btnGuncelle = new System.Windows.Forms.Button();
            this.btnKaydet = new System.Windows.Forms.Button();
            this.txtId = new System.Windows.Forms.TextBox();
            this.menuOgrenciler = new System.Windows.Forms.MenuStrip();
            this.oGRETMENLERToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.oĞRENCİLERToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.sINAVLARToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.dERSLERToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.bÖLÜMLERToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.sINIFLARToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.lOGLARToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.sONUCLARToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            ((System.ComponentModel.ISupportInitialize)(this.grdDersler)).BeginInit();
            this.menuOgrenciler.SuspendLayout();
            this.SuspendLayout();
            // 
            // grdDersler
            // 
            this.grdDersler.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.grdDersler.Location = new System.Drawing.Point(12, 76);
            this.grdDersler.Name = "grdDersler";
            this.grdDersler.Size = new System.Drawing.Size(716, 399);
            this.grdDersler.TabIndex = 0;
            this.grdDersler.CellMouseClick += new System.Windows.Forms.DataGridViewCellMouseEventHandler(this.grdDersler_CellMouseClick);
            // 
            // lblDersAd
            // 
            this.lblDersAd.AutoSize = true;
            this.lblDersAd.BackColor = System.Drawing.SystemColors.Control;
            this.lblDersAd.Font = new System.Drawing.Font("Microsoft Sans Serif", 14.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(162)));
            this.lblDersAd.ForeColor = System.Drawing.Color.Red;
            this.lblDersAd.Location = new System.Drawing.Point(1083, 152);
            this.lblDersAd.Name = "lblDersAd";
            this.lblDersAd.Size = new System.Drawing.Size(18, 24);
            this.lblDersAd.TabIndex = 70;
            this.lblDersAd.Text = "*";
            // 
            // label1
            // 
            this.label1.AutoSize = true;
            this.label1.Font = new System.Drawing.Font("Microsoft Sans Serif", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(162)));
            this.label1.Location = new System.Drawing.Point(788, 152);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(74, 20);
            this.label1.TabIndex = 69;
            this.label1.Text = "Ders Adı:";
            // 
            // txtDersAd
            // 
            this.txtDersAd.Font = new System.Drawing.Font("Microsoft Sans Serif", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(162)));
            this.txtDersAd.Location = new System.Drawing.Point(873, 146);
            this.txtDersAd.Name = "txtDersAd";
            this.txtDersAd.Size = new System.Drawing.Size(204, 26);
            this.txtDersAd.TabIndex = 68;
            // 
            // btnSil
            // 
            this.btnSil.BackColor = System.Drawing.Color.Yellow;
            this.btnSil.Font = new System.Drawing.Font("Microsoft Sans Serif", 14.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(162)));
            this.btnSil.Location = new System.Drawing.Point(1035, 232);
            this.btnSil.Name = "btnSil";
            this.btnSil.Size = new System.Drawing.Size(105, 66);
            this.btnSil.TabIndex = 73;
            this.btnSil.Text = "SİL";
            this.btnSil.UseVisualStyleBackColor = false;
            this.btnSil.Click += new System.EventHandler(this.btnSil_Click);
            // 
            // btnGuncelle
            // 
            this.btnGuncelle.BackColor = System.Drawing.Color.Blue;
            this.btnGuncelle.Font = new System.Drawing.Font("Microsoft Sans Serif", 14.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(162)));
            this.btnGuncelle.Location = new System.Drawing.Point(893, 232);
            this.btnGuncelle.Name = "btnGuncelle";
            this.btnGuncelle.Size = new System.Drawing.Size(136, 66);
            this.btnGuncelle.TabIndex = 72;
            this.btnGuncelle.Text = "GÜNCELLE";
            this.btnGuncelle.UseVisualStyleBackColor = false;
            this.btnGuncelle.Click += new System.EventHandler(this.btnGuncelle_Click);
            // 
            // btnKaydet
            // 
            this.btnKaydet.BackColor = System.Drawing.Color.Yellow;
            this.btnKaydet.Font = new System.Drawing.Font("Microsoft Sans Serif", 14.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(162)));
            this.btnKaydet.Location = new System.Drawing.Point(776, 232);
            this.btnKaydet.Name = "btnKaydet";
            this.btnKaydet.Size = new System.Drawing.Size(105, 66);
            this.btnKaydet.TabIndex = 71;
            this.btnKaydet.Text = "KAYDET";
            this.btnKaydet.UseVisualStyleBackColor = false;
            this.btnKaydet.Click += new System.EventHandler(this.btnKaydet_Click);
            // 
            // txtId
            // 
            this.txtId.Location = new System.Drawing.Point(776, 489);
            this.txtId.Name = "txtId";
            this.txtId.Size = new System.Drawing.Size(91, 20);
            this.txtId.TabIndex = 74;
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
            this.menuOgrenciler.Size = new System.Drawing.Size(1179, 33);
            this.menuOgrenciler.TabIndex = 76;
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
            this.dERSLERToolStripMenuItem.Enabled = false;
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
            // frmDersler
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(1179, 502);
            this.Controls.Add(this.menuOgrenciler);
            this.Controls.Add(this.txtId);
            this.Controls.Add(this.btnSil);
            this.Controls.Add(this.btnGuncelle);
            this.Controls.Add(this.btnKaydet);
            this.Controls.Add(this.lblDersAd);
            this.Controls.Add(this.label1);
            this.Controls.Add(this.txtDersAd);
            this.Controls.Add(this.grdDersler);
            this.Name = "frmDersler";
            this.Text = "frmDersler";
            this.Load += new System.EventHandler(this.frmDersler_Load);
            ((System.ComponentModel.ISupportInitialize)(this.grdDersler)).EndInit();
            this.menuOgrenciler.ResumeLayout(false);
            this.menuOgrenciler.PerformLayout();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.DataGridView grdDersler;
        private System.Windows.Forms.Label lblDersAd;
        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.TextBox txtDersAd;
        private System.Windows.Forms.Button btnSil;
        private System.Windows.Forms.Button btnGuncelle;
        private System.Windows.Forms.Button btnKaydet;
        private System.Windows.Forms.TextBox txtId;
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