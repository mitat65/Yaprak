namespace Yaprak
{
    partial class Form1
    {
        /// <summary>
        ///Gerekli tasarýmcý deðiþkeni.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        ///Kullanýlan tüm kaynaklarý temizleyin.
        /// </summary>
        ///<param name="disposing">yönetilen kaynaklar dispose edilmeliyse doðru; aksi halde yanlýþ.</param>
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
        /// Tasarýmcý desteði için gerekli metot - bu metodun 
        ///içeriðini kod düzenleyici ile deðiþtirmeyin.
        /// </summary>
        private void InitializeComponent()
        {
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(Form1));
            this.panel1 = new System.Windows.Forms.Panel();
            this.btArkaPlanRengi = new System.Windows.Forms.Button();
            this.label7 = new System.Windows.Forms.Label();
            this.button1 = new System.Windows.Forms.Button();
            this.btRenk = new System.Windows.Forms.Button();
            this.label6 = new System.Windows.Forms.Label();
            this.label5 = new System.Windows.Forms.Label();
            this.nmBuyutec = new System.Windows.Forms.NumericUpDown();
            this.label4 = new System.Windows.Forms.Label();
            this.nmKalinlik = new System.Windows.Forms.NumericUpDown();
            this.label3 = new System.Windows.Forms.Label();
            this.updwKalite = new System.Windows.Forms.NumericUpDown();
            this.label2 = new System.Windows.Forms.Label();
            this.updwBuYaricap = new System.Windows.Forms.NumericUpDown();
            this.label1 = new System.Windows.Forms.Label();
            this.updwKuYaricap = new System.Windows.Forms.NumericUpDown();
            this.picBax = new System.Windows.Forms.PictureBox();
            this.menuStrip1 = new System.Windows.Forms.MenuStrip();
            this.dosyaToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.kaydetToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.çýkýþToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.yardýmToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.colorDialog1 = new System.Windows.Forms.ColorDialog();
            this.saveFileDialog1 = new System.Windows.Forms.SaveFileDialog();
            this.panel1.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.nmBuyutec)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.nmKalinlik)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.updwKalite)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.updwBuYaricap)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.updwKuYaricap)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.picBax)).BeginInit();
            this.menuStrip1.SuspendLayout();
            this.SuspendLayout();
            // 
            // panel1
            // 
            this.panel1.Controls.Add(this.btArkaPlanRengi);
            this.panel1.Controls.Add(this.label7);
            this.panel1.Controls.Add(this.button1);
            this.panel1.Controls.Add(this.btRenk);
            this.panel1.Controls.Add(this.label6);
            this.panel1.Controls.Add(this.label5);
            this.panel1.Controls.Add(this.nmBuyutec);
            this.panel1.Controls.Add(this.label4);
            this.panel1.Controls.Add(this.nmKalinlik);
            this.panel1.Controls.Add(this.label3);
            this.panel1.Controls.Add(this.updwKalite);
            this.panel1.Controls.Add(this.label2);
            this.panel1.Controls.Add(this.updwBuYaricap);
            this.panel1.Controls.Add(this.label1);
            this.panel1.Controls.Add(this.updwKuYaricap);
            this.panel1.Dock = System.Windows.Forms.DockStyle.Right;
            this.panel1.Location = new System.Drawing.Point(863, 24);
            this.panel1.Name = "panel1";
            this.panel1.Size = new System.Drawing.Size(194, 700);
            this.panel1.TabIndex = 0;
            // 
            // btArkaPlanRengi
            // 
            this.btArkaPlanRengi.Location = new System.Drawing.Point(119, 238);
            this.btArkaPlanRengi.Name = "btArkaPlanRengi";
            this.btArkaPlanRengi.Size = new System.Drawing.Size(63, 26);
            this.btArkaPlanRengi.TabIndex = 14;
            this.btArkaPlanRengi.UseVisualStyleBackColor = true;
            this.btArkaPlanRengi.Click += new System.EventHandler(this.button2_Click);
            // 
            // label7
            // 
            this.label7.AutoSize = true;
            this.label7.Font = new System.Drawing.Font("Segoe UI", 9.75F, ((System.Drawing.FontStyle)((System.Drawing.FontStyle.Bold | System.Drawing.FontStyle.Italic))), System.Drawing.GraphicsUnit.Point, ((byte)(162)));
            this.label7.Location = new System.Drawing.Point(6, 242);
            this.label7.Name = "label7";
            this.label7.Size = new System.Drawing.Size(108, 17);
            this.label7.TabIndex = 13;
            this.label7.Text = "Arka Plan Regi :";
            // 
            // button1
            // 
            this.button1.Location = new System.Drawing.Point(121, 279);
            this.button1.Name = "button1";
            this.button1.Size = new System.Drawing.Size(62, 23);
            this.button1.TabIndex = 12;
            this.button1.Text = "Çiz";
            this.button1.UseVisualStyleBackColor = true;
            this.button1.Click += new System.EventHandler(this.button1_Click);
            // 
            // btRenk
            // 
            this.btRenk.Location = new System.Drawing.Point(119, 205);
            this.btRenk.Name = "btRenk";
            this.btRenk.Size = new System.Drawing.Size(63, 26);
            this.btRenk.TabIndex = 11;
            this.btRenk.UseVisualStyleBackColor = true;
            this.btRenk.Click += new System.EventHandler(this.btRenk_Click);
            // 
            // label6
            // 
            this.label6.AutoSize = true;
            this.label6.Font = new System.Drawing.Font("Segoe UI", 9.75F, ((System.Drawing.FontStyle)((System.Drawing.FontStyle.Bold | System.Drawing.FontStyle.Italic))), System.Drawing.GraphicsUnit.Point, ((byte)(162)));
            this.label6.Location = new System.Drawing.Point(66, 209);
            this.label6.Name = "label6";
            this.label6.Size = new System.Drawing.Size(47, 17);
            this.label6.TabIndex = 10;
            this.label6.Text = "Reng :";
            // 
            // label5
            // 
            this.label5.AutoSize = true;
            this.label5.Font = new System.Drawing.Font("Segoe UI", 9.75F, ((System.Drawing.FontStyle)((System.Drawing.FontStyle.Bold | System.Drawing.FontStyle.Italic))), System.Drawing.GraphicsUnit.Point, ((byte)(162)));
            this.label5.Location = new System.Drawing.Point(49, 176);
            this.label5.Name = "label5";
            this.label5.Size = new System.Drawing.Size(65, 17);
            this.label5.TabIndex = 9;
            this.label5.Text = "Büyüteç :";
            // 
            // nmBuyutec
            // 
            this.nmBuyutec.Font = new System.Drawing.Font("Segoe UI", 9.75F, ((System.Drawing.FontStyle)((System.Drawing.FontStyle.Bold | System.Drawing.FontStyle.Italic))), System.Drawing.GraphicsUnit.Point, ((byte)(162)));
            this.nmBuyutec.Location = new System.Drawing.Point(120, 174);
            this.nmBuyutec.Maximum = new decimal(new int[] {
            100000,
            0,
            0,
            0});
            this.nmBuyutec.Name = "nmBuyutec";
            this.nmBuyutec.Size = new System.Drawing.Size(63, 25);
            this.nmBuyutec.TabIndex = 8;
            this.nmBuyutec.TextAlign = System.Windows.Forms.HorizontalAlignment.Center;
            this.nmBuyutec.ValueChanged += new System.EventHandler(this.nmBuyutec_ValueChanged);
            // 
            // label4
            // 
            this.label4.AutoSize = true;
            this.label4.Font = new System.Drawing.Font("Segoe UI", 9.75F, ((System.Drawing.FontStyle)((System.Drawing.FontStyle.Bold | System.Drawing.FontStyle.Italic))), System.Drawing.GraphicsUnit.Point, ((byte)(162)));
            this.label4.Location = new System.Drawing.Point(50, 145);
            this.label4.Name = "label4";
            this.label4.Size = new System.Drawing.Size(63, 17);
            this.label4.TabIndex = 7;
            this.label4.Text = "Kalýnlýk :";
            // 
            // nmKalinlik
            // 
            this.nmKalinlik.Font = new System.Drawing.Font("Segoe UI", 9.75F, ((System.Drawing.FontStyle)((System.Drawing.FontStyle.Bold | System.Drawing.FontStyle.Italic))), System.Drawing.GraphicsUnit.Point, ((byte)(162)));
            this.nmKalinlik.Increment = new decimal(new int[] {
            5,
            0,
            0,
            0});
            this.nmKalinlik.Location = new System.Drawing.Point(119, 143);
            this.nmKalinlik.Name = "nmKalinlik";
            this.nmKalinlik.Size = new System.Drawing.Size(63, 25);
            this.nmKalinlik.TabIndex = 6;
            this.nmKalinlik.TextAlign = System.Windows.Forms.HorizontalAlignment.Center;
            this.nmKalinlik.Value = new decimal(new int[] {
            10,
            0,
            0,
            0});
            this.nmKalinlik.ValueChanged += new System.EventHandler(this.nmKalinlik_ValueChanged);
            // 
            // label3
            // 
            this.label3.AutoSize = true;
            this.label3.Font = new System.Drawing.Font("Segoe UI", 9.75F, ((System.Drawing.FontStyle)((System.Drawing.FontStyle.Bold | System.Drawing.FontStyle.Italic))), System.Drawing.GraphicsUnit.Point, ((byte)(162)));
            this.label3.Location = new System.Drawing.Point(62, 114);
            this.label3.Name = "label3";
            this.label3.Size = new System.Drawing.Size(52, 17);
            this.label3.TabIndex = 5;
            this.label3.Text = "Kalite :";
            // 
            // updwKalite
            // 
            this.updwKalite.Font = new System.Drawing.Font("Segoe UI", 9.75F, ((System.Drawing.FontStyle)((System.Drawing.FontStyle.Bold | System.Drawing.FontStyle.Italic))), System.Drawing.GraphicsUnit.Point, ((byte)(162)));
            this.updwKalite.Location = new System.Drawing.Point(120, 112);
            this.updwKalite.Name = "updwKalite";
            this.updwKalite.Size = new System.Drawing.Size(63, 25);
            this.updwKalite.TabIndex = 4;
            this.updwKalite.TextAlign = System.Windows.Forms.HorizontalAlignment.Center;
            this.updwKalite.ValueChanged += new System.EventHandler(this.updwKalite_ValueChanged);
            // 
            // label2
            // 
            this.label2.AutoSize = true;
            this.label2.Font = new System.Drawing.Font("Segoe UI", 9.75F, ((System.Drawing.FontStyle)((System.Drawing.FontStyle.Bold | System.Drawing.FontStyle.Italic))), System.Drawing.GraphicsUnit.Point, ((byte)(162)));
            this.label2.Location = new System.Drawing.Point(10, 83);
            this.label2.Name = "label2";
            this.label2.Size = new System.Drawing.Size(105, 17);
            this.label2.TabIndex = 3;
            this.label2.Text = "Büyük Yarýçap :";
            // 
            // updwBuYaricap
            // 
            this.updwBuYaricap.Font = new System.Drawing.Font("Segoe UI", 9.75F, ((System.Drawing.FontStyle)((System.Drawing.FontStyle.Bold | System.Drawing.FontStyle.Italic))), System.Drawing.GraphicsUnit.Point, ((byte)(162)));
            this.updwBuYaricap.Location = new System.Drawing.Point(120, 81);
            this.updwBuYaricap.Name = "updwBuYaricap";
            this.updwBuYaricap.Size = new System.Drawing.Size(63, 25);
            this.updwBuYaricap.TabIndex = 2;
            this.updwBuYaricap.TextAlign = System.Windows.Forms.HorizontalAlignment.Center;
            this.updwBuYaricap.ValueChanged += new System.EventHandler(this.updwBuYaricap_ValueChanged);
            // 
            // label1
            // 
            this.label1.AutoSize = true;
            this.label1.Font = new System.Drawing.Font("Segoe UI", 9.75F, ((System.Drawing.FontStyle)((System.Drawing.FontStyle.Bold | System.Drawing.FontStyle.Italic))), System.Drawing.GraphicsUnit.Point, ((byte)(162)));
            this.label1.Location = new System.Drawing.Point(10, 52);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(104, 17);
            this.label1.TabIndex = 1;
            this.label1.Text = "Küçük Yarýçap :";
            // 
            // updwKuYaricap
            // 
            this.updwKuYaricap.Font = new System.Drawing.Font("Segoe UI", 9.75F, ((System.Drawing.FontStyle)((System.Drawing.FontStyle.Bold | System.Drawing.FontStyle.Italic))), System.Drawing.GraphicsUnit.Point, ((byte)(162)));
            this.updwKuYaricap.Location = new System.Drawing.Point(120, 50);
            this.updwKuYaricap.Name = "updwKuYaricap";
            this.updwKuYaricap.Size = new System.Drawing.Size(63, 25);
            this.updwKuYaricap.TabIndex = 0;
            this.updwKuYaricap.TextAlign = System.Windows.Forms.HorizontalAlignment.Center;
            this.updwKuYaricap.ValueChanged += new System.EventHandler(this.updwKuYaricap_ValueChanged);
            // 
            // picBax
            // 
            this.picBax.BackColor = System.Drawing.SystemColors.Window;
            this.picBax.Dock = System.Windows.Forms.DockStyle.Fill;
            this.picBax.Location = new System.Drawing.Point(0, 24);
            this.picBax.Name = "picBax";
            this.picBax.Size = new System.Drawing.Size(863, 700);
            this.picBax.SizeMode = System.Windows.Forms.PictureBoxSizeMode.Zoom;
            this.picBax.TabIndex = 1;
            this.picBax.TabStop = false;
            // 
            // menuStrip1
            // 
            this.menuStrip1.Items.AddRange(new System.Windows.Forms.ToolStripItem[] {
            this.dosyaToolStripMenuItem,
            this.yardýmToolStripMenuItem});
            this.menuStrip1.Location = new System.Drawing.Point(0, 0);
            this.menuStrip1.Name = "menuStrip1";
            this.menuStrip1.Size = new System.Drawing.Size(1057, 24);
            this.menuStrip1.TabIndex = 2;
            this.menuStrip1.Text = "menuStrip1";
            // 
            // dosyaToolStripMenuItem
            // 
            this.dosyaToolStripMenuItem.DropDownItems.AddRange(new System.Windows.Forms.ToolStripItem[] {
            this.kaydetToolStripMenuItem,
            this.çýkýþToolStripMenuItem});
            this.dosyaToolStripMenuItem.Name = "dosyaToolStripMenuItem";
            this.dosyaToolStripMenuItem.Size = new System.Drawing.Size(51, 20);
            this.dosyaToolStripMenuItem.Text = "Dosya";
            // 
            // kaydetToolStripMenuItem
            // 
            this.kaydetToolStripMenuItem.Name = "kaydetToolStripMenuItem";
            this.kaydetToolStripMenuItem.Size = new System.Drawing.Size(110, 22);
            this.kaydetToolStripMenuItem.Text = "Kaydet";
            this.kaydetToolStripMenuItem.Click += new System.EventHandler(this.kaydetToolStripMenuItem_Click);
            // 
            // çýkýþToolStripMenuItem
            // 
            this.çýkýþToolStripMenuItem.Name = "çýkýþToolStripMenuItem";
            this.çýkýþToolStripMenuItem.Size = new System.Drawing.Size(110, 22);
            this.çýkýþToolStripMenuItem.Text = "Çýkýþ";
            this.çýkýþToolStripMenuItem.Click += new System.EventHandler(this.çýkýþToolStripMenuItem_Click);
            // 
            // yardýmToolStripMenuItem
            // 
            this.yardýmToolStripMenuItem.Name = "yardýmToolStripMenuItem";
            this.yardýmToolStripMenuItem.Size = new System.Drawing.Size(56, 20);
            this.yardýmToolStripMenuItem.Text = "Yardým";
            // 
            // Form1
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(1057, 724);
            this.Controls.Add(this.picBax);
            this.Controls.Add(this.panel1);
            this.Controls.Add(this.menuStrip1);
            this.Icon = ((System.Drawing.Icon)(resources.GetObject("$this.Icon")));
            this.MainMenuStrip = this.menuStrip1;
            this.Name = "Form1";
            this.Text = "Yaprak";
            this.Load += new System.EventHandler(this.Form1_Load);
            this.panel1.ResumeLayout(false);
            this.panel1.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.nmBuyutec)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.nmKalinlik)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.updwKalite)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.updwBuYaricap)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.updwKuYaricap)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.picBax)).EndInit();
            this.menuStrip1.ResumeLayout(false);
            this.menuStrip1.PerformLayout();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.Panel panel1;
        private System.Windows.Forms.PictureBox picBax;
        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.NumericUpDown updwKuYaricap;
        private System.Windows.Forms.Label label2;
        private System.Windows.Forms.NumericUpDown updwBuYaricap;
        private System.Windows.Forms.MenuStrip menuStrip1;
        private System.Windows.Forms.ToolStripMenuItem dosyaToolStripMenuItem;
        private System.Windows.Forms.ToolStripMenuItem yardýmToolStripMenuItem;
        private System.Windows.Forms.ToolStripMenuItem kaydetToolStripMenuItem;
        private System.Windows.Forms.ToolStripMenuItem çýkýþToolStripMenuItem;
        private System.Windows.Forms.Label label4;
        private System.Windows.Forms.NumericUpDown nmKalinlik;
        private System.Windows.Forms.Label label3;
        private System.Windows.Forms.NumericUpDown updwKalite;
        private System.Windows.Forms.Button btRenk;
        private System.Windows.Forms.Label label6;
        private System.Windows.Forms.Label label5;
        private System.Windows.Forms.NumericUpDown nmBuyutec;
        private System.Windows.Forms.ColorDialog colorDialog1;
        private System.Windows.Forms.Button button1;
        private System.Windows.Forms.SaveFileDialog saveFileDialog1;
        private System.Windows.Forms.Button btArkaPlanRengi;
        private System.Windows.Forms.Label label7;
    }
}

