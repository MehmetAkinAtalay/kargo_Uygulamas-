namespace kargo_Uygulaması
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
            txtAğırlık = new TextBox();
            txtAlıcı = new TextBox();
            rbHızlıKargo = new RadioButton();
            rbStandart = new RadioButton();
            btnHesapla = new Button();
            label1 = new Label();
            lblSonuç = new Label();
            label3 = new Label();
            SuspendLayout();
            // 
            // txtAğırlık
            // 
            txtAğırlık.Location = new Point(117, 73);
            txtAğırlık.Name = "txtAğırlık";
            txtAğırlık.Size = new Size(100, 23);
            txtAğırlık.TabIndex = 0;
            txtAğırlık.TextChanged += txtAğırlık_TextChanged;
            // 
            // txtAlıcı
            // 
            txtAlıcı.Location = new Point(117, 114);
            txtAlıcı.Name = "txtAlıcı";
            txtAlıcı.Size = new Size(100, 23);
            txtAlıcı.TabIndex = 1;
            // 
            // rbHızlıKargo
            // 
            rbHızlıKargo.AutoSize = true;
            rbHızlıKargo.Location = new Point(117, 216);
            rbHızlıKargo.Name = "rbHızlıKargo";
            rbHızlıKargo.Size = new Size(95, 19);
            rbHızlıKargo.TabIndex = 2;
            rbHızlıKargo.TabStop = true;
            rbHızlıKargo.Text = "HIZLI KARGO";
            rbHızlıKargo.UseVisualStyleBackColor = true;
            // 
            // rbStandart
            // 
            rbStandart.AutoSize = true;
            rbStandart.Location = new Point(117, 176);
            rbStandart.Name = "rbStandart";
            rbStandart.Size = new Size(125, 19);
            rbStandart.TabIndex = 3;
            rbStandart.TabStop = true;
            rbStandart.Text = "STANDART KARGO";
            rbStandart.UseVisualStyleBackColor = true;
            // 
            // btnHesapla
            // 
            btnHesapla.Location = new Point(117, 275);
            btnHesapla.Name = "btnHesapla";
            btnHesapla.Size = new Size(125, 35);
            btnHesapla.TabIndex = 4;
            btnHesapla.Text = "ÜCRET HESAPLA";
            btnHesapla.UseVisualStyleBackColor = true;
            btnHesapla.Click += btnHesapla_Click;
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Location = new Point(30, 117);
            label1.Name = "label1";
            label1.Size = new Size(57, 15);
            label1.TabIndex = 5;
            label1.Text = "ALICI ADI";
            // 
            // lblSonuç
            // 
            lblSonuç.AutoSize = true;
            lblSonuç.Location = new Point(132, 337);
            lblSonuç.Name = "lblSonuç";
            lblSonuç.Size = new Size(0, 15);
            lblSonuç.TabIndex = 6;
            // 
            // label3
            // 
            label3.AutoSize = true;
            label3.Location = new Point(30, 76);
            label3.Name = "label3";
            label3.Size = new Size(49, 15);
            label3.TabIndex = 7;
            label3.Text = "AĞIRLIK";
            // 
            // Form1
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(800, 450);
            Controls.Add(label3);
            Controls.Add(lblSonuç);
            Controls.Add(label1);
            Controls.Add(btnHesapla);
            Controls.Add(rbStandart);
            Controls.Add(rbHızlıKargo);
            Controls.Add(txtAlıcı);
            Controls.Add(txtAğırlık);
            Name = "Form1";
            Text = "Form1";
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private TextBox txtAğırlık;
        private TextBox txtAlıcı;
        private RadioButton rbHızlıKargo;
        private RadioButton rbStandart;
        private Button btnHesapla;
        private Label label1;
        private Label lblSonuç;
        private Label label3;
    }
}
