namespace CalculadoraInversion
{
    partial class Form1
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
            this.nupProv1 = new System.Windows.Forms.NumericUpDown();
            this.nupProv2 = new System.Windows.Forms.NumericUpDown();
            this.nupProv3 = new System.Windows.Forms.NumericUpDown();
            this.lblProvincia = new System.Windows.Forms.Label();
            this.label1 = new System.Windows.Forms.Label();
            this.label2 = new System.Windows.Forms.Label();
            this.label3 = new System.Windows.Forms.Label();
            this.label4 = new System.Windows.Forms.Label();
            this.nupNac1 = new System.Windows.Forms.NumericUpDown();
            this.nupHip2 = new System.Windows.Forms.NumericUpDown();
            this.nupNac3 = new System.Windows.Forms.NumericUpDown();
            this.nupNac2 = new System.Windows.Forms.NumericUpDown();
            this.nupHip3 = new System.Windows.Forms.NumericUpDown();
            this.nupHip1 = new System.Windows.Forms.NumericUpDown();
            this.btnCalcular = new System.Windows.Forms.Button();
            this.label5 = new System.Windows.Forms.Label();
            this.label6 = new System.Windows.Forms.Label();
            this.label7 = new System.Windows.Forms.Label();
            this.label8 = new System.Windows.Forms.Label();
            this.nupCap = new System.Windows.Forms.NumericUpDown();
            this.label9 = new System.Windows.Forms.Label();
            this.lblCalculo = new System.Windows.Forms.Label();
            ((System.ComponentModel.ISupportInitialize)(this.nupProv1)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.nupProv2)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.nupProv3)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.nupNac1)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.nupHip2)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.nupNac3)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.nupNac2)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.nupHip3)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.nupHip1)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.nupCap)).BeginInit();
            this.SuspendLayout();
            // 
            // nupProv1
            // 
            this.nupProv1.DecimalPlaces = 2;
            this.nupProv1.Location = new System.Drawing.Point(107, 100);
            this.nupProv1.Maximum = new decimal(new int[] {
            1000,
            0,
            0,
            0});
            this.nupProv1.Name = "nupProv1";
            this.nupProv1.Size = new System.Drawing.Size(59, 20);
            this.nupProv1.TabIndex = 0;
            // 
            // nupProv2
            // 
            this.nupProv2.DecimalPlaces = 2;
            this.nupProv2.Location = new System.Drawing.Point(187, 100);
            this.nupProv2.Maximum = new decimal(new int[] {
            1000,
            0,
            0,
            0});
            this.nupProv2.Name = "nupProv2";
            this.nupProv2.Size = new System.Drawing.Size(59, 20);
            this.nupProv2.TabIndex = 1;
            // 
            // nupProv3
            // 
            this.nupProv3.DecimalPlaces = 2;
            this.nupProv3.Location = new System.Drawing.Point(270, 100);
            this.nupProv3.Maximum = new decimal(new int[] {
            1000,
            0,
            0,
            0});
            this.nupProv3.Name = "nupProv3";
            this.nupProv3.Size = new System.Drawing.Size(59, 20);
            this.nupProv3.TabIndex = 2;
            // 
            // lblProvincia
            // 
            this.lblProvincia.AutoSize = true;
            this.lblProvincia.Location = new System.Drawing.Point(12, 107);
            this.lblProvincia.Name = "lblProvincia";
            this.lblProvincia.Size = new System.Drawing.Size(65, 13);
            this.lblProvincia.TabIndex = 3;
            this.lblProvincia.Text = "PROVINCIA";
            // 
            // label1
            // 
            this.label1.AutoSize = true;
            this.label1.Location = new System.Drawing.Point(12, 152);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(48, 13);
            this.label1.TabIndex = 4;
            this.label1.Text = "NACION";
            // 
            // label2
            // 
            this.label2.AutoSize = true;
            this.label2.Location = new System.Drawing.Point(12, 197);
            this.label2.Name = "label2";
            this.label2.Size = new System.Drawing.Size(80, 13);
            this.label2.TabIndex = 5;
            this.label2.Text = "HIPOTECARIO";
            // 
            // label3
            // 
            this.label3.AutoSize = true;
            this.label3.Location = new System.Drawing.Point(26, 70);
            this.label3.Name = "label3";
            this.label3.Size = new System.Drawing.Size(51, 13);
            this.label3.TabIndex = 6;
            this.label3.Text = "BANCOS";
            // 
            // label4
            // 
            this.label4.AutoSize = true;
            this.label4.Location = new System.Drawing.Point(136, 21);
            this.label4.Name = "label4";
            this.label4.Size = new System.Drawing.Size(110, 13);
            this.label4.TabIndex = 7;
            this.label4.Text = "TASAS DE INTERES";
            // 
            // nupNac1
            // 
            this.nupNac1.DecimalPlaces = 2;
            this.nupNac1.Location = new System.Drawing.Point(107, 145);
            this.nupNac1.Maximum = new decimal(new int[] {
            1000,
            0,
            0,
            0});
            this.nupNac1.Name = "nupNac1";
            this.nupNac1.Size = new System.Drawing.Size(59, 20);
            this.nupNac1.TabIndex = 3;
            // 
            // nupHip2
            // 
            this.nupHip2.DecimalPlaces = 2;
            this.nupHip2.Location = new System.Drawing.Point(187, 190);
            this.nupHip2.Maximum = new decimal(new int[] {
            1000,
            0,
            0,
            0});
            this.nupHip2.Name = "nupHip2";
            this.nupHip2.Size = new System.Drawing.Size(59, 20);
            this.nupHip2.TabIndex = 7;
            // 
            // nupNac3
            // 
            this.nupNac3.DecimalPlaces = 2;
            this.nupNac3.Location = new System.Drawing.Point(270, 145);
            this.nupNac3.Maximum = new decimal(new int[] {
            1000,
            0,
            0,
            0});
            this.nupNac3.Name = "nupNac3";
            this.nupNac3.Size = new System.Drawing.Size(59, 20);
            this.nupNac3.TabIndex = 5;
            // 
            // nupNac2
            // 
            this.nupNac2.DecimalPlaces = 2;
            this.nupNac2.Location = new System.Drawing.Point(187, 145);
            this.nupNac2.Maximum = new decimal(new int[] {
            1000,
            0,
            0,
            0});
            this.nupNac2.Name = "nupNac2";
            this.nupNac2.Size = new System.Drawing.Size(59, 20);
            this.nupNac2.TabIndex = 4;
            // 
            // nupHip3
            // 
            this.nupHip3.DecimalPlaces = 2;
            this.nupHip3.Location = new System.Drawing.Point(270, 190);
            this.nupHip3.Maximum = new decimal(new int[] {
            1000,
            0,
            0,
            0});
            this.nupHip3.Name = "nupHip3";
            this.nupHip3.Size = new System.Drawing.Size(59, 20);
            this.nupHip3.TabIndex = 8;
            // 
            // nupHip1
            // 
            this.nupHip1.DecimalPlaces = 2;
            this.nupHip1.Location = new System.Drawing.Point(107, 190);
            this.nupHip1.Maximum = new decimal(new int[] {
            1000,
            0,
            0,
            0});
            this.nupHip1.Name = "nupHip1";
            this.nupHip1.Size = new System.Drawing.Size(59, 20);
            this.nupHip1.TabIndex = 6;
            // 
            // btnCalcular
            // 
            this.btnCalcular.Location = new System.Drawing.Point(82, 301);
            this.btnCalcular.Name = "btnCalcular";
            this.btnCalcular.Size = new System.Drawing.Size(199, 23);
            this.btnCalcular.TabIndex = 10;
            this.btnCalcular.Text = "CALCULAR MAXIMO RENDIMIENTO";
            this.btnCalcular.UseVisualStyleBackColor = true;
            this.btnCalcular.Click += new System.EventHandler(this.btnCalcular_Click);
            // 
            // label5
            // 
            this.label5.AutoSize = true;
            this.label5.Location = new System.Drawing.Point(114, 65);
            this.label5.Name = "label5";
            this.label5.Size = new System.Drawing.Size(39, 13);
            this.label5.TabIndex = 10;
            this.label5.Text = "AÑO 1";
            // 
            // label6
            // 
            this.label6.AutoSize = true;
            this.label6.Location = new System.Drawing.Point(193, 65);
            this.label6.Name = "label6";
            this.label6.Size = new System.Drawing.Size(39, 13);
            this.label6.TabIndex = 11;
            this.label6.Text = "AÑO 2";
            // 
            // label7
            // 
            this.label7.AutoSize = true;
            this.label7.Location = new System.Drawing.Point(277, 65);
            this.label7.Name = "label7";
            this.label7.Size = new System.Drawing.Size(39, 13);
            this.label7.TabIndex = 12;
            this.label7.Text = "AÑO 3";
            // 
            // label8
            // 
            this.label8.AutoSize = true;
            this.label8.Location = new System.Drawing.Point(19, 259);
            this.label8.Name = "label8";
            this.label8.Size = new System.Drawing.Size(54, 13);
            this.label8.TabIndex = 13;
            this.label8.Text = "CAPITAL:";
            // 
            // nupCap
            // 
            this.nupCap.Location = new System.Drawing.Point(94, 252);
            this.nupCap.Maximum = new decimal(new int[] {
            -1486618625,
            232830643,
            0,
            0});
            this.nupCap.Minimum = new decimal(new int[] {
            1,
            0,
            0,
            0});
            this.nupCap.Name = "nupCap";
            this.nupCap.Size = new System.Drawing.Size(175, 20);
            this.nupCap.TabIndex = 9;
            this.nupCap.TextAlign = System.Windows.Forms.HorizontalAlignment.Center;
            this.nupCap.Value = new decimal(new int[] {
            1,
            0,
            0,
            0});
            // 
            // label9
            // 
            this.label9.AutoSize = true;
            this.label9.Location = new System.Drawing.Point(79, 254);
            this.label9.Name = "label9";
            this.label9.Size = new System.Drawing.Size(13, 13);
            this.label9.TabIndex = 15;
            this.label9.Text = "$";
            // 
            // lblCalculo
            // 
            this.lblCalculo.AutoSize = true;
            this.lblCalculo.Location = new System.Drawing.Point(114, 338);
            this.lblCalculo.Name = "lblCalculo";
            this.lblCalculo.Size = new System.Drawing.Size(10, 13);
            this.lblCalculo.TabIndex = 16;
            this.lblCalculo.Text = ".";
            // 
            // Form1
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(349, 403);
            this.Controls.Add(this.lblCalculo);
            this.Controls.Add(this.label9);
            this.Controls.Add(this.nupCap);
            this.Controls.Add(this.label8);
            this.Controls.Add(this.label7);
            this.Controls.Add(this.label6);
            this.Controls.Add(this.label5);
            this.Controls.Add(this.btnCalcular);
            this.Controls.Add(this.nupHip1);
            this.Controls.Add(this.nupHip3);
            this.Controls.Add(this.nupNac2);
            this.Controls.Add(this.nupNac3);
            this.Controls.Add(this.nupHip2);
            this.Controls.Add(this.nupNac1);
            this.Controls.Add(this.label4);
            this.Controls.Add(this.label3);
            this.Controls.Add(this.label2);
            this.Controls.Add(this.label1);
            this.Controls.Add(this.lblProvincia);
            this.Controls.Add(this.nupProv3);
            this.Controls.Add(this.nupProv2);
            this.Controls.Add(this.nupProv1);
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedSingle;
            this.MaximizeBox = false;
            this.Name = "Form1";
            this.SizeGripStyle = System.Windows.Forms.SizeGripStyle.Hide;
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "CALCULADORA";
            this.Load += new System.EventHandler(this.Form1_Load);
            ((System.ComponentModel.ISupportInitialize)(this.nupProv1)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.nupProv2)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.nupProv3)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.nupNac1)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.nupHip2)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.nupNac3)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.nupNac2)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.nupHip3)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.nupHip1)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.nupCap)).EndInit();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.NumericUpDown nupProv1;
        private System.Windows.Forms.NumericUpDown nupProv2;
        private System.Windows.Forms.NumericUpDown nupProv3;
        private System.Windows.Forms.Label lblProvincia;
        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.Label label2;
        private System.Windows.Forms.Label label3;
        private System.Windows.Forms.Label label4;
        private System.Windows.Forms.NumericUpDown nupNac1;
        private System.Windows.Forms.NumericUpDown nupHip2;
        private System.Windows.Forms.NumericUpDown nupNac3;
        private System.Windows.Forms.NumericUpDown nupNac2;
        private System.Windows.Forms.NumericUpDown nupHip3;
        private System.Windows.Forms.NumericUpDown nupHip1;
        private System.Windows.Forms.Button btnCalcular;
        private System.Windows.Forms.Label label5;
        private System.Windows.Forms.Label label6;
        private System.Windows.Forms.Label label7;
        private System.Windows.Forms.Label label8;
        private System.Windows.Forms.NumericUpDown nupCap;
        private System.Windows.Forms.Label label9;
        private System.Windows.Forms.Label lblCalculo;
    }
}

