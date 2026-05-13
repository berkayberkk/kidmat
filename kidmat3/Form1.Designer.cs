namespace kidmat3
{
    partial class Form1
    {
        /// <summary>
        ///  Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        ///  Clean up any resources being used.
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
        ///  Required method for Designer support - do not modify
        ///  the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            txtAd = new TextBox();
            txtSoyad = new TextBox();
            txtYas = new TextBox();
            cmbKategori = new ComboBox();
            btnBasla = new Button();
            label1 = new Label();
            label2 = new Label();
            label3 = new Label();
            label4 = new Label();
            lıderbtn = new Button();
            SuspendLayout();
            // 
            // txtAd
            // 
            txtAd.BackColor = Color.FromArgb(224, 224, 224);
            txtAd.Location = new Point(376, 306);
            txtAd.Name = "txtAd";
            txtAd.Size = new Size(121, 27);
            txtAd.TabIndex = 0;
            // 
            // txtSoyad
            // 
            txtSoyad.BackColor = Color.FromArgb(224, 224, 224);
            txtSoyad.Location = new Point(542, 306);
            txtSoyad.Name = "txtSoyad";
            txtSoyad.Size = new Size(123, 27);
            txtSoyad.TabIndex = 1;
            // 
            // txtYas
            // 
            txtYas.BackColor = Color.FromArgb(224, 224, 224);
            txtYas.Location = new Point(487, 361);
            txtYas.Name = "txtYas";
            txtYas.Size = new Size(65, 27);
            txtYas.TabIndex = 2;
            // 
            // cmbKategori
            // 
            cmbKategori.BackColor = Color.FromArgb(224, 224, 224);
            cmbKategori.FormattingEnabled = true;
            cmbKategori.Items.AddRange(new object[] { "Sebzeler", "Meyveler" });
            cmbKategori.Location = new Point(448, 427);
            cmbKategori.Name = "cmbKategori";
            cmbKategori.Size = new Size(151, 28);
            cmbKategori.TabIndex = 3;
            cmbKategori.SelectedIndexChanged += cmbKategori_SelectedIndexChanged;
            // 
            // btnBasla
            // 
            btnBasla.BackColor = Color.FromArgb(224, 224, 224);
            btnBasla.Location = new Point(423, 471);
            btnBasla.Name = "btnBasla";
            btnBasla.Size = new Size(207, 55);
            btnBasla.TabIndex = 4;
            btnBasla.Text = "KAYIT";
            btnBasla.UseVisualStyleBackColor = false;
            btnBasla.Click += btnBasla_Click;
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Location = new Point(417, 275);
            label1.Name = "label1";
            label1.Size = new Size(38, 20);
            label1.TabIndex = 5;
            label1.Text = "İSİM";
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.Location = new Point(570, 276);
            label2.Name = "label2";
            label2.Size = new Size(65, 20);
            label2.TabIndex = 6;
            label2.Text = "SOYİSİM";
            // 
            // label3
            // 
            label3.AutoSize = true;
            label3.Location = new Point(503, 333);
            label3.Name = "label3";
            label3.Size = new Size(34, 20);
            label3.TabIndex = 7;
            label3.Text = "YAŞ";
            // 
            // label4
            // 
            label4.AutoSize = true;
            label4.Location = new Point(481, 398);
            label4.Name = "label4";
            label4.Size = new Size(77, 20);
            label4.TabIndex = 8;
            label4.Text = "KATEGORİ";
            // 
            // lıderbtn
            // 
            lıderbtn.Location = new Point(859, 12);
            lıderbtn.Name = "lıderbtn";
            lıderbtn.Size = new Size(94, 29);
            lıderbtn.TabIndex = 9;
            lıderbtn.Text = "Liderlik";
            lıderbtn.UseVisualStyleBackColor = true;
            lıderbtn.Click += button1_Click;
            // 
            // Form1
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            BackgroundImage = Properties.Resources.yenibg;
            BackgroundImageLayout = ImageLayout.Zoom;
            ClientSize = new Size(975, 534);
            Controls.Add(lıderbtn);
            Controls.Add(label4);
            Controls.Add(label3);
            Controls.Add(label2);
            Controls.Add(label1);
            Controls.Add(btnBasla);
            Controls.Add(cmbKategori);
            Controls.Add(txtYas);
            Controls.Add(txtSoyad);
            Controls.Add(txtAd);
            DoubleBuffered = true;
            Name = "Form1";
            Text = "MatKid";
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private TextBox txtAd;
        private TextBox txtSoyad;
        private TextBox txtYas;
        private ComboBox cmbKategori;
        private Button btnBasla;
        private Label label1;
        private Label label2;
        private Label label3;
        private Label label4;
        private Button lıderbtn;
    }
}
