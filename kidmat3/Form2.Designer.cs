namespace kidmat3
{
    partial class Form2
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
            pictureBox1 = new PictureBox();
            txtCevap = new TextBox();
            btnKontrol = new Button();
            label1 = new Label();
            ((System.ComponentModel.ISupportInitialize)pictureBox1).BeginInit();
            SuspendLayout();
            // 
            // pictureBox1
            // 
            pictureBox1.BackColor = Color.Transparent;
            pictureBox1.Location = new Point(227, 46);
            pictureBox1.Name = "pictureBox1";
            pictureBox1.Size = new Size(505, 274);
            pictureBox1.TabIndex = 0;
            pictureBox1.TabStop = false;
            // 
            // txtCevap
            // 
            txtCevap.BackColor = Color.Silver;
            txtCevap.Location = new Point(399, 391);
            txtCevap.Name = "txtCevap";
            txtCevap.Size = new Size(146, 27);
            txtCevap.TabIndex = 1;
            // 
            // btnKontrol
            // 
            btnKontrol.BackColor = Color.Silver;
            btnKontrol.Location = new Point(374, 438);
            btnKontrol.Name = "btnKontrol";
            btnKontrol.Size = new Size(194, 52);
            btnKontrol.TabIndex = 2;
            btnKontrol.Text = "BİL";
            btnKontrol.UseVisualStyleBackColor = false;
            btnKontrol.Click += btnKontrol_Click;
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.BackColor = Color.Silver;
            label1.Location = new Point(447, 354);
            label1.Name = "label1";
            label1.Size = new Size(52, 20);
            label1.TabIndex = 3;
            label1.Text = "CEVAP";
            // 
            // Form2
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            BackgroundImage = Properties.Resources.form2arkaplan;
            BackgroundImageLayout = ImageLayout.Stretch;
            ClientSize = new Size(933, 499);
            Controls.Add(label1);
            Controls.Add(btnKontrol);
            Controls.Add(txtCevap);
            Controls.Add(pictureBox1);
            DoubleBuffered = true;
            Name = "Form2";
            Text = "MatKid";
            Load += Form2_Load;
            ((System.ComponentModel.ISupportInitialize)pictureBox1).EndInit();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private PictureBox pictureBox1;
        private TextBox txtCevap;
        private Button btnKontrol;
        private Label label1;
    }
}