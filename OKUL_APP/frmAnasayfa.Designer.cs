namespace OKUL_APP
{
    partial class frmAnasayfa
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
            this.components = new System.ComponentModel.Container();
            this.contextMenuStrip1 = new System.Windows.Forms.ContextMenuStrip(this.components);
            this.grdOgretmenler = new System.Windows.Forms.DataGridView();
            this.txtOgretmenAd = new System.Windows.Forms.TextBox();
            this.txtOgretmenSoyad = new System.Windows.Forms.TextBox();
            this.mskOgretmenDogumTarihi = new System.Windows.Forms.MaskedTextBox();
            this.rdmYapti = new System.Windows.Forms.RadioButton();
            this.rdmYapmadi = new System.Windows.Forms.RadioButton();
            this.label1 = new System.Windows.Forms.Label();
            this.label2 = new System.Windows.Forms.Label();
            this.label3 = new System.Windows.Forms.Label();
            this.label4 = new System.Windows.Forms.Label();
            this.label5 = new System.Windows.Forms.Label();
            this.cmbDers = new System.Windows.Forms.ComboBox();
            this.cmbSehir = new System.Windows.Forms.ComboBox();
            this.label7 = new System.Windows.Forms.Label();
            this.btnKaydet = new System.Windows.Forms.Button();
            this.btnGuncelle = new System.Windows.Forms.Button();
            this.btnSil = new System.Windows.Forms.Button();
            this.label6 = new System.Windows.Forms.Label();
            this.rdmErkek = new System.Windows.Forms.RadioButton();
            this.rdmKadin = new System.Windows.Forms.RadioButton();
            this.groupBox1 = new System.Windows.Forms.GroupBox();
            ((System.ComponentModel.ISupportInitialize)(this.grdOgretmenler)).BeginInit();
            this.groupBox1.SuspendLayout();
            this.SuspendLayout();
            // 
            // contextMenuStrip1
            // 
            this.contextMenuStrip1.Name = "contextMenuStrip1";
            this.contextMenuStrip1.Size = new System.Drawing.Size(61, 4);
            // 
            // grdOgretmenler
            // 
            this.grdOgretmenler.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.grdOgretmenler.Location = new System.Drawing.Point(12, 3);
            this.grdOgretmenler.Name = "grdOgretmenler";
            this.grdOgretmenler.Size = new System.Drawing.Size(885, 546);
            this.grdOgretmenler.TabIndex = 0;
            this.grdOgretmenler.CellMouseClick += new System.Windows.Forms.DataGridViewCellMouseEventHandler(this.grdOgretmenler_CellMouseClick);
            // 
            // txtOgretmenAd
            // 
            this.txtOgretmenAd.Font = new System.Drawing.Font("Microsoft Sans Serif", 11.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(162)));
            this.txtOgretmenAd.Location = new System.Drawing.Point(1074, 86);
            this.txtOgretmenAd.Name = "txtOgretmenAd";
            this.txtOgretmenAd.Size = new System.Drawing.Size(196, 24);
            this.txtOgretmenAd.TabIndex = 1;
            // 
            // txtOgretmenSoyad
            // 
            this.txtOgretmenSoyad.Font = new System.Drawing.Font("Microsoft Sans Serif", 11.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(162)));
            this.txtOgretmenSoyad.Location = new System.Drawing.Point(1074, 116);
            this.txtOgretmenSoyad.Name = "txtOgretmenSoyad";
            this.txtOgretmenSoyad.Size = new System.Drawing.Size(196, 24);
            this.txtOgretmenSoyad.TabIndex = 4;
            // 
            // mskOgretmenDogumTarihi
            // 
            this.mskOgretmenDogumTarihi.Font = new System.Drawing.Font("Microsoft Sans Serif", 11.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(162)));
            this.mskOgretmenDogumTarihi.Location = new System.Drawing.Point(1074, 216);
            this.mskOgretmenDogumTarihi.Mask = "00/00/0000";
            this.mskOgretmenDogumTarihi.Name = "mskOgretmenDogumTarihi";
            this.mskOgretmenDogumTarihi.Size = new System.Drawing.Size(196, 24);
            this.mskOgretmenDogumTarihi.TabIndex = 5;
            this.mskOgretmenDogumTarihi.ValidatingType = typeof(System.DateTime);
            // 
            // rdmYapti
            // 
            this.rdmYapti.AutoSize = true;
            this.rdmYapti.Font = new System.Drawing.Font("Microsoft Sans Serif", 11.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(162)));
            this.rdmYapti.Location = new System.Drawing.Point(1074, 345);
            this.rdmYapti.Name = "rdmYapti";
            this.rdmYapti.Size = new System.Drawing.Size(71, 22);
            this.rdmYapti.TabIndex = 8;
            this.rdmYapti.TabStop = true;
            this.rdmYapti.Text = "YAPTI";
            this.rdmYapti.UseVisualStyleBackColor = true;
            // 
            // rdmYapmadi
            // 
            this.rdmYapmadi.AutoSize = true;
            this.rdmYapmadi.Font = new System.Drawing.Font("Microsoft Sans Serif", 11.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(162)));
            this.rdmYapmadi.Location = new System.Drawing.Point(1179, 345);
            this.rdmYapmadi.Name = "rdmYapmadi";
            this.rdmYapmadi.Size = new System.Drawing.Size(97, 22);
            this.rdmYapmadi.TabIndex = 9;
            this.rdmYapmadi.TabStop = true;
            this.rdmYapmadi.Text = "YAPMADI";
            this.rdmYapmadi.UseVisualStyleBackColor = true;
            // 
            // label1
            // 
            this.label1.AutoSize = true;
            this.label1.Font = new System.Drawing.Font("Microsoft Sans Serif", 11.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(162)));
            this.label1.Location = new System.Drawing.Point(1023, 86);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(40, 18);
            this.label1.TabIndex = 10;
            this.label1.Text = "AD: ";
            // 
            // label2
            // 
            this.label2.AutoSize = true;
            this.label2.Font = new System.Drawing.Font("Microsoft Sans Serif", 11.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(162)));
            this.label2.Location = new System.Drawing.Point(989, 122);
            this.label2.Name = "label2";
            this.label2.Size = new System.Drawing.Size(74, 18);
            this.label2.TabIndex = 11;
            this.label2.Text = "SOYAD: ";
            // 
            // label3
            // 
            this.label3.AutoSize = true;
            this.label3.Font = new System.Drawing.Font("Microsoft Sans Serif", 11.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(162)));
            this.label3.Location = new System.Drawing.Point(959, 192);
            this.label3.Name = "label3";
            this.label3.Size = new System.Drawing.Size(104, 18);
            this.label3.TabIndex = 12;
            this.label3.Text = "MEMLEKET:";
            // 
            // label4
            // 
            this.label4.AutoSize = true;
            this.label4.Font = new System.Drawing.Font("Microsoft Sans Serif", 11.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(162)));
            this.label4.Location = new System.Drawing.Point(1004, 157);
            this.label4.Name = "label4";
            this.label4.Size = new System.Drawing.Size(59, 18);
            this.label4.TabIndex = 13;
            this.label4.Text = "DERS:";
            // 
            // label5
            // 
            this.label5.AutoSize = true;
            this.label5.Font = new System.Drawing.Font("Microsoft Sans Serif", 11.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(162)));
            this.label5.Location = new System.Drawing.Point(929, 222);
            this.label5.Name = "label5";
            this.label5.Size = new System.Drawing.Size(134, 18);
            this.label5.TabIndex = 14;
            this.label5.Text = "DOĞUM TARİHİ:";
            // 
            // cmbDers
            // 
            this.cmbDers.Font = new System.Drawing.Font("Microsoft Sans Serif", 11.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(162)));
            this.cmbDers.FormattingEnabled = true;
            this.cmbDers.Location = new System.Drawing.Point(1074, 149);
            this.cmbDers.Name = "cmbDers";
            this.cmbDers.Size = new System.Drawing.Size(196, 26);
            this.cmbDers.TabIndex = 15;
            // 
            // cmbSehir
            // 
            this.cmbSehir.Font = new System.Drawing.Font("Microsoft Sans Serif", 11.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(162)));
            this.cmbSehir.FormattingEnabled = true;
            this.cmbSehir.Location = new System.Drawing.Point(1074, 184);
            this.cmbSehir.Name = "cmbSehir";
            this.cmbSehir.Size = new System.Drawing.Size(196, 26);
            this.cmbSehir.TabIndex = 16;
            // 
            // label7
            // 
            this.label7.AutoSize = true;
            this.label7.Font = new System.Drawing.Font("Microsoft Sans Serif", 11.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(162)));
            this.label7.Location = new System.Drawing.Point(966, 345);
            this.label7.Name = "label7";
            this.label7.Size = new System.Drawing.Size(97, 18);
            this.label7.TabIndex = 18;
            this.label7.Text = "ASKERLİK: ";
            // 
            // btnKaydet
            // 
            this.btnKaydet.BackColor = System.Drawing.Color.Yellow;
            this.btnKaydet.Font = new System.Drawing.Font("Microsoft Sans Serif", 14.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(162)));
            this.btnKaydet.Location = new System.Drawing.Point(969, 373);
            this.btnKaydet.Name = "btnKaydet";
            this.btnKaydet.Size = new System.Drawing.Size(105, 53);
            this.btnKaydet.TabIndex = 19;
            this.btnKaydet.Text = "KAYDET";
            this.btnKaydet.UseVisualStyleBackColor = false;
            this.btnKaydet.Click += new System.EventHandler(this.btnKaydet_Click);
            // 
            // btnGuncelle
            // 
            this.btnGuncelle.BackColor = System.Drawing.Color.Blue;
            this.btnGuncelle.Font = new System.Drawing.Font("Microsoft Sans Serif", 14.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(162)));
            this.btnGuncelle.Location = new System.Drawing.Point(1086, 373);
            this.btnGuncelle.Name = "btnGuncelle";
            this.btnGuncelle.Size = new System.Drawing.Size(136, 53);
            this.btnGuncelle.TabIndex = 20;
            this.btnGuncelle.Text = "GÜNCELLE";
            this.btnGuncelle.UseVisualStyleBackColor = false;
            this.btnGuncelle.Click += new System.EventHandler(this.btnGuncelle_Click);
            // 
            // btnSil
            // 
            this.btnSil.BackColor = System.Drawing.Color.Yellow;
            this.btnSil.Font = new System.Drawing.Font("Microsoft Sans Serif", 14.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(162)));
            this.btnSil.Location = new System.Drawing.Point(1228, 373);
            this.btnSil.Name = "btnSil";
            this.btnSil.Size = new System.Drawing.Size(105, 53);
            this.btnSil.TabIndex = 21;
            this.btnSil.Text = "SİL";
            this.btnSil.UseVisualStyleBackColor = false;
            this.btnSil.Click += new System.EventHandler(this.btnSil_Click);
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
            // groupBox1
            // 
            this.groupBox1.Controls.Add(this.rdmKadin);
            this.groupBox1.Controls.Add(this.rdmErkek);
            this.groupBox1.Controls.Add(this.label6);
            this.groupBox1.Location = new System.Drawing.Point(962, 261);
            this.groupBox1.Name = "groupBox1";
            this.groupBox1.Size = new System.Drawing.Size(308, 52);
            this.groupBox1.TabIndex = 22;
            this.groupBox1.TabStop = false;
            this.groupBox1.Text = "groupBox1";
            // 
            // frmAnasayfa
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(1482, 709);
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
            this.Controls.Add(this.mskOgretmenDogumTarihi);
            this.Controls.Add(this.txtOgretmenSoyad);
            this.Controls.Add(this.txtOgretmenAd);
            this.Controls.Add(this.grdOgretmenler);
            this.Name = "frmAnasayfa";
            this.Text = "frmOgretmenler";
            this.Load += new System.EventHandler(this.frmOgretmenler_Load);
            ((System.ComponentModel.ISupportInitialize)(this.grdOgretmenler)).EndInit();
            this.groupBox1.ResumeLayout(false);
            this.groupBox1.PerformLayout();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion
        private System.Windows.Forms.ContextMenuStrip contextMenuStrip1;
        private System.Windows.Forms.DataGridView grdOgretmenler;
        private System.Windows.Forms.TextBox txtOgretmenAd;
        private System.Windows.Forms.TextBox txtOgretmenSoyad;
        private System.Windows.Forms.MaskedTextBox mskOgretmenDogumTarihi;
        private System.Windows.Forms.RadioButton rdmYapti;
        private System.Windows.Forms.RadioButton rdmYapmadi;
        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.Label label2;
        private System.Windows.Forms.Label label3;
        private System.Windows.Forms.Label label4;
        private System.Windows.Forms.Label label5;
        private System.Windows.Forms.ComboBox cmbDers;
        private System.Windows.Forms.ComboBox cmbSehir;
        private System.Windows.Forms.Label label7;
        private System.Windows.Forms.Button btnKaydet;
        private System.Windows.Forms.Button btnGuncelle;
        private System.Windows.Forms.Button btnSil;
        private System.Windows.Forms.Label label6;
        private System.Windows.Forms.RadioButton rdmErkek;
        private System.Windows.Forms.RadioButton rdmKadin;
        private System.Windows.Forms.GroupBox groupBox1;
    }
}