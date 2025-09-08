namespace KriptovanjePrekoAES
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
            this.label1 = new System.Windows.Forms.Label();
            this.dtpDatum = new System.Windows.Forms.DateTimePicker();
            this.lblDatum = new System.Windows.Forms.Label();
            this.txtRezultatKriptovanja = new System.Windows.Forms.TextBox();
            this.lblRezultatKriptovanja = new System.Windows.Forms.Label();
            this.gbKriptovanjeDatuma = new System.Windows.Forms.GroupBox();
            this.lblDatumCopy = new System.Windows.Forms.Label();
            this.gbDekriptovanjeDatuma = new System.Windows.Forms.GroupBox();
            this.btnDekript = new System.Windows.Forms.Button();
            this.txtKriptovanDatum = new System.Windows.Forms.TextBox();
            this.lblDekriptovanjeDatuma = new System.Windows.Forms.Label();
            this.lblRezultatDekriptovanja = new System.Windows.Forms.Label();
            this.lblKriptovanDatum = new System.Windows.Forms.Label();
            this.txtRezultatDekriptovanja = new System.Windows.Forms.TextBox();
            this.gbDekriptovanjePassword = new System.Windows.Forms.GroupBox();
            this.btnDekriptujPassword = new System.Windows.Forms.Button();
            this.txtKriptovanPassword = new System.Windows.Forms.TextBox();
            this.lblPasswordCopy = new System.Windows.Forms.Label();
            this.label5 = new System.Windows.Forms.Label();
            this.lblRezultatPassword = new System.Windows.Forms.Label();
            this.label7 = new System.Windows.Forms.Label();
            this.txtDekirptovanPassword = new System.Windows.Forms.TextBox();
            this.groupBox1 = new System.Windows.Forms.GroupBox();
            this.btnKriptujPassword = new System.Windows.Forms.Button();
            this.txtPassword = new System.Windows.Forms.TextBox();
            this.lblKriptPasswordCopy = new System.Windows.Forms.Label();
            this.label3 = new System.Windows.Forms.Label();
            this.label4 = new System.Windows.Forms.Label();
            this.label6 = new System.Windows.Forms.Label();
            this.txtRezultatPassword = new System.Windows.Forms.TextBox();
            this.gbKriptovanjeDatuma.SuspendLayout();
            this.gbDekriptovanjeDatuma.SuspendLayout();
            this.gbDekriptovanjePassword.SuspendLayout();
            this.groupBox1.SuspendLayout();
            this.SuspendLayout();
            // 
            // label1
            // 
            this.label1.AutoSize = true;
            this.label1.Font = new System.Drawing.Font("Trebuchet MS", 20.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label1.Location = new System.Drawing.Point(7, 22);
            this.label1.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(266, 35);
            this.label1.TabIndex = 0;
            this.label1.Text = "Kriptovanje datuma";
            // 
            // dtpDatum
            // 
            this.dtpDatum.Font = new System.Drawing.Font("Trebuchet MS", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.dtpDatum.Format = System.Windows.Forms.DateTimePickerFormat.Custom;
            this.dtpDatum.Location = new System.Drawing.Point(10, 79);
            this.dtpDatum.Margin = new System.Windows.Forms.Padding(4);
            this.dtpDatum.Name = "dtpDatum";
            this.dtpDatum.Size = new System.Drawing.Size(368, 21);
            this.dtpDatum.TabIndex = 1;
            this.dtpDatum.ValueChanged += new System.EventHandler(this.dtpDatum_ValueChanged);
            // 
            // lblDatum
            // 
            this.lblDatum.AutoSize = true;
            this.lblDatum.Font = new System.Drawing.Font("Trebuchet MS", 9.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblDatum.Location = new System.Drawing.Point(7, 57);
            this.lblDatum.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.lblDatum.Name = "lblDatum";
            this.lblDatum.Size = new System.Drawing.Size(46, 18);
            this.lblDatum.TabIndex = 2;
            this.lblDatum.Text = "Datum";
            this.lblDatum.Click += new System.EventHandler(this.label2_Click);
            // 
            // txtRezultatKriptovanja
            // 
            this.txtRezultatKriptovanja.Font = new System.Drawing.Font("Trebuchet MS", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.txtRezultatKriptovanja.Location = new System.Drawing.Point(10, 136);
            this.txtRezultatKriptovanja.Margin = new System.Windows.Forms.Padding(4);
            this.txtRezultatKriptovanja.Name = "txtRezultatKriptovanja";
            this.txtRezultatKriptovanja.ReadOnly = true;
            this.txtRezultatKriptovanja.Size = new System.Drawing.Size(368, 21);
            this.txtRezultatKriptovanja.TabIndex = 3;
            // 
            // lblRezultatKriptovanja
            // 
            this.lblRezultatKriptovanja.AutoSize = true;
            this.lblRezultatKriptovanja.Font = new System.Drawing.Font("Trebuchet MS", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblRezultatKriptovanja.Location = new System.Drawing.Point(7, 114);
            this.lblRezultatKriptovanja.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.lblRezultatKriptovanja.Name = "lblRezultatKriptovanja";
            this.lblRezultatKriptovanja.Size = new System.Drawing.Size(118, 18);
            this.lblRezultatKriptovanja.TabIndex = 4;
            this.lblRezultatKriptovanja.Text = "Rezultat kriptovanja";
            this.lblRezultatKriptovanja.Click += new System.EventHandler(this.lblRezultat_Click);
            // 
            // gbKriptovanjeDatuma
            // 
            this.gbKriptovanjeDatuma.Controls.Add(this.lblDatumCopy);
            this.gbKriptovanjeDatuma.Controls.Add(this.label1);
            this.gbKriptovanjeDatuma.Controls.Add(this.lblRezultatKriptovanja);
            this.gbKriptovanjeDatuma.Controls.Add(this.lblDatum);
            this.gbKriptovanjeDatuma.Controls.Add(this.txtRezultatKriptovanja);
            this.gbKriptovanjeDatuma.Controls.Add(this.dtpDatum);
            this.gbKriptovanjeDatuma.Font = new System.Drawing.Font("Trebuchet MS", 8.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.gbKriptovanjeDatuma.Location = new System.Drawing.Point(14, 17);
            this.gbKriptovanjeDatuma.Margin = new System.Windows.Forms.Padding(4);
            this.gbKriptovanjeDatuma.Name = "gbKriptovanjeDatuma";
            this.gbKriptovanjeDatuma.Padding = new System.Windows.Forms.Padding(4);
            this.gbKriptovanjeDatuma.Size = new System.Drawing.Size(388, 188);
            this.gbKriptovanjeDatuma.TabIndex = 5;
            this.gbKriptovanjeDatuma.TabStop = false;
            this.gbKriptovanjeDatuma.Text = "Kriptovanje datuma";
            // 
            // lblDatumCopy
            // 
            this.lblDatumCopy.AutoSize = true;
            this.lblDatumCopy.Font = new System.Drawing.Font("Trebuchet MS", 8.25F, System.Drawing.FontStyle.Italic, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblDatumCopy.Location = new System.Drawing.Point(10, 161);
            this.lblDatumCopy.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.lblDatumCopy.Name = "lblDatumCopy";
            this.lblDatumCopy.Size = new System.Drawing.Size(88, 16);
            this.lblDatumCopy.TabIndex = 5;
            this.lblDatumCopy.Text = "tekst je kopiran";
            // 
            // gbDekriptovanjeDatuma
            // 
            this.gbDekriptovanjeDatuma.Controls.Add(this.btnDekript);
            this.gbDekriptovanjeDatuma.Controls.Add(this.txtKriptovanDatum);
            this.gbDekriptovanjeDatuma.Controls.Add(this.lblDekriptovanjeDatuma);
            this.gbDekriptovanjeDatuma.Controls.Add(this.lblRezultatDekriptovanja);
            this.gbDekriptovanjeDatuma.Controls.Add(this.lblKriptovanDatum);
            this.gbDekriptovanjeDatuma.Controls.Add(this.txtRezultatDekriptovanja);
            this.gbDekriptovanjeDatuma.Font = new System.Drawing.Font("Trebuchet MS", 8.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.gbDekriptovanjeDatuma.Location = new System.Drawing.Point(14, 213);
            this.gbDekriptovanjeDatuma.Margin = new System.Windows.Forms.Padding(4);
            this.gbDekriptovanjeDatuma.Name = "gbDekriptovanjeDatuma";
            this.gbDekriptovanjeDatuma.Padding = new System.Windows.Forms.Padding(4);
            this.gbDekriptovanjeDatuma.Size = new System.Drawing.Size(388, 203);
            this.gbDekriptovanjeDatuma.TabIndex = 6;
            this.gbDekriptovanjeDatuma.TabStop = false;
            this.gbDekriptovanjeDatuma.Text = "Dekriptovanje datuma";
            // 
            // btnDekript
            // 
            this.btnDekript.Location = new System.Drawing.Point(13, 104);
            this.btnDekript.Name = "btnDekript";
            this.btnDekript.Size = new System.Drawing.Size(365, 41);
            this.btnDekript.TabIndex = 7;
            this.btnDekript.Text = "Dekriptuj datum";
            this.btnDekript.UseVisualStyleBackColor = true;
            this.btnDekript.Click += new System.EventHandler(this.btnDekript_Click);
            // 
            // txtKriptovanDatum
            // 
            this.txtKriptovanDatum.Location = new System.Drawing.Point(10, 78);
            this.txtKriptovanDatum.Name = "txtKriptovanDatum";
            this.txtKriptovanDatum.Size = new System.Drawing.Size(368, 20);
            this.txtKriptovanDatum.TabIndex = 6;
            // 
            // lblDekriptovanjeDatuma
            // 
            this.lblDekriptovanjeDatuma.AutoSize = true;
            this.lblDekriptovanjeDatuma.Font = new System.Drawing.Font("Trebuchet MS", 20.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblDekriptovanjeDatuma.Location = new System.Drawing.Point(7, 22);
            this.lblDekriptovanjeDatuma.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.lblDekriptovanjeDatuma.Name = "lblDekriptovanjeDatuma";
            this.lblDekriptovanjeDatuma.Size = new System.Drawing.Size(297, 35);
            this.lblDekriptovanjeDatuma.TabIndex = 0;
            this.lblDekriptovanjeDatuma.Text = "Dekriptovanje datuma";
            // 
            // lblRezultatDekriptovanja
            // 
            this.lblRezultatDekriptovanja.AutoSize = true;
            this.lblRezultatDekriptovanja.Font = new System.Drawing.Font("Trebuchet MS", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblRezultatDekriptovanja.Location = new System.Drawing.Point(7, 148);
            this.lblRezultatDekriptovanja.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.lblRezultatDekriptovanja.Name = "lblRezultatDekriptovanja";
            this.lblRezultatDekriptovanja.Size = new System.Drawing.Size(132, 18);
            this.lblRezultatDekriptovanja.TabIndex = 4;
            this.lblRezultatDekriptovanja.Text = "Rezultat dekriptovanja";
            this.lblRezultatDekriptovanja.Click += new System.EventHandler(this.lblRezultatDekriptovanja_Click);
            // 
            // lblKriptovanDatum
            // 
            this.lblKriptovanDatum.AutoSize = true;
            this.lblKriptovanDatum.Font = new System.Drawing.Font("Trebuchet MS", 9.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblKriptovanDatum.Location = new System.Drawing.Point(7, 57);
            this.lblKriptovanDatum.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.lblKriptovanDatum.Name = "lblKriptovanDatum";
            this.lblKriptovanDatum.Size = new System.Drawing.Size(105, 18);
            this.lblKriptovanDatum.TabIndex = 2;
            this.lblKriptovanDatum.Text = "Kriptovan datum";
            // 
            // txtRezultatDekriptovanja
            // 
            this.txtRezultatDekriptovanja.Font = new System.Drawing.Font("Trebuchet MS", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.txtRezultatDekriptovanja.Location = new System.Drawing.Point(10, 170);
            this.txtRezultatDekriptovanja.Margin = new System.Windows.Forms.Padding(4);
            this.txtRezultatDekriptovanja.Name = "txtRezultatDekriptovanja";
            this.txtRezultatDekriptovanja.ReadOnly = true;
            this.txtRezultatDekriptovanja.Size = new System.Drawing.Size(368, 21);
            this.txtRezultatDekriptovanja.TabIndex = 3;
            // 
            // gbDekriptovanjePassword
            // 
            this.gbDekriptovanjePassword.Controls.Add(this.btnDekriptujPassword);
            this.gbDekriptovanjePassword.Controls.Add(this.txtKriptovanPassword);
            this.gbDekriptovanjePassword.Controls.Add(this.lblPasswordCopy);
            this.gbDekriptovanjePassword.Controls.Add(this.label5);
            this.gbDekriptovanjePassword.Controls.Add(this.lblRezultatPassword);
            this.gbDekriptovanjePassword.Controls.Add(this.label7);
            this.gbDekriptovanjePassword.Controls.Add(this.txtDekirptovanPassword);
            this.gbDekriptovanjePassword.Font = new System.Drawing.Font("Trebuchet MS", 8.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.gbDekriptovanjePassword.Location = new System.Drawing.Point(410, 241);
            this.gbDekriptovanjePassword.Margin = new System.Windows.Forms.Padding(4);
            this.gbDekriptovanjePassword.Name = "gbDekriptovanjePassword";
            this.gbDekriptovanjePassword.Padding = new System.Windows.Forms.Padding(4);
            this.gbDekriptovanjePassword.Size = new System.Drawing.Size(388, 220);
            this.gbDekriptovanjePassword.TabIndex = 6;
            this.gbDekriptovanjePassword.TabStop = false;
            this.gbDekriptovanjePassword.Text = "Dekriptovanje password";
            // 
            // btnDekriptujPassword
            // 
            this.btnDekriptujPassword.Location = new System.Drawing.Point(10, 104);
            this.btnDekriptujPassword.Name = "btnDekriptujPassword";
            this.btnDekriptujPassword.Size = new System.Drawing.Size(368, 41);
            this.btnDekriptujPassword.TabIndex = 8;
            this.btnDekriptujPassword.Text = "Dekriptuj password";
            this.btnDekriptujPassword.UseVisualStyleBackColor = true;
            this.btnDekriptujPassword.Click += new System.EventHandler(this.btnDekriptujPassword_Click);
            // 
            // txtKriptovanPassword
            // 
            this.txtKriptovanPassword.Location = new System.Drawing.Point(10, 78);
            this.txtKriptovanPassword.Name = "txtKriptovanPassword";
            this.txtKriptovanPassword.Size = new System.Drawing.Size(368, 20);
            this.txtKriptovanPassword.TabIndex = 8;
            // 
            // lblPasswordCopy
            // 
            this.lblPasswordCopy.AutoSize = true;
            this.lblPasswordCopy.Font = new System.Drawing.Font("Trebuchet MS", 8.25F, System.Drawing.FontStyle.Italic, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblPasswordCopy.Location = new System.Drawing.Point(8, 196);
            this.lblPasswordCopy.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.lblPasswordCopy.Name = "lblPasswordCopy";
            this.lblPasswordCopy.Size = new System.Drawing.Size(88, 16);
            this.lblPasswordCopy.TabIndex = 5;
            this.lblPasswordCopy.Text = "tekst je kopiran";
            // 
            // label5
            // 
            this.label5.AutoSize = true;
            this.label5.Font = new System.Drawing.Font("Trebuchet MS", 20.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label5.Location = new System.Drawing.Point(7, 22);
            this.label5.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.label5.Name = "label5";
            this.label5.Size = new System.Drawing.Size(321, 35);
            this.label5.TabIndex = 0;
            this.label5.Text = "Dekriptovanje password";
            // 
            // lblRezultatPassword
            // 
            this.lblRezultatPassword.AutoSize = true;
            this.lblRezultatPassword.Font = new System.Drawing.Font("Trebuchet MS", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblRezultatPassword.Location = new System.Drawing.Point(7, 148);
            this.lblRezultatPassword.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.lblRezultatPassword.Name = "lblRezultatPassword";
            this.lblRezultatPassword.Size = new System.Drawing.Size(132, 18);
            this.lblRezultatPassword.TabIndex = 4;
            this.lblRezultatPassword.Text = "Rezultat dekriptovanja";
            this.lblRezultatPassword.Click += new System.EventHandler(this.lblRezultatPassword_Click);
            // 
            // label7
            // 
            this.label7.AutoSize = true;
            this.label7.Font = new System.Drawing.Font("Trebuchet MS", 9.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label7.Location = new System.Drawing.Point(7, 57);
            this.label7.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.label7.Name = "label7";
            this.label7.Size = new System.Drawing.Size(61, 18);
            this.label7.TabIndex = 2;
            this.label7.Text = "Password";
            // 
            // txtDekirptovanPassword
            // 
            this.txtDekirptovanPassword.Font = new System.Drawing.Font("Trebuchet MS", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.txtDekirptovanPassword.Location = new System.Drawing.Point(10, 170);
            this.txtDekirptovanPassword.Margin = new System.Windows.Forms.Padding(4);
            this.txtDekirptovanPassword.Name = "txtDekirptovanPassword";
            this.txtDekirptovanPassword.ReadOnly = true;
            this.txtDekirptovanPassword.Size = new System.Drawing.Size(368, 21);
            this.txtDekirptovanPassword.TabIndex = 3;
            // 
            // groupBox1
            // 
            this.groupBox1.Controls.Add(this.btnKriptujPassword);
            this.groupBox1.Controls.Add(this.txtPassword);
            this.groupBox1.Controls.Add(this.lblKriptPasswordCopy);
            this.groupBox1.Controls.Add(this.label3);
            this.groupBox1.Controls.Add(this.label4);
            this.groupBox1.Controls.Add(this.label6);
            this.groupBox1.Controls.Add(this.txtRezultatPassword);
            this.groupBox1.Font = new System.Drawing.Font("Trebuchet MS", 8.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.groupBox1.Location = new System.Drawing.Point(410, 13);
            this.groupBox1.Margin = new System.Windows.Forms.Padding(4);
            this.groupBox1.Name = "groupBox1";
            this.groupBox1.Padding = new System.Windows.Forms.Padding(4);
            this.groupBox1.Size = new System.Drawing.Size(388, 220);
            this.groupBox1.TabIndex = 9;
            this.groupBox1.TabStop = false;
            this.groupBox1.Text = "Kriptovanje password";
            // 
            // btnKriptujPassword
            // 
            this.btnKriptujPassword.Location = new System.Drawing.Point(10, 104);
            this.btnKriptujPassword.Name = "btnKriptujPassword";
            this.btnKriptujPassword.Size = new System.Drawing.Size(368, 41);
            this.btnKriptujPassword.TabIndex = 8;
            this.btnKriptujPassword.Text = "Kriptuj password";
            this.btnKriptujPassword.UseVisualStyleBackColor = true;
            this.btnKriptujPassword.Click += new System.EventHandler(this.btnKriptujPassword_Click);
            // 
            // txtPassword
            // 
            this.txtPassword.Location = new System.Drawing.Point(10, 78);
            this.txtPassword.Name = "txtPassword";
            this.txtPassword.Size = new System.Drawing.Size(368, 20);
            this.txtPassword.TabIndex = 8;
            // 
            // lblKriptPasswordCopy
            // 
            this.lblKriptPasswordCopy.AutoSize = true;
            this.lblKriptPasswordCopy.Font = new System.Drawing.Font("Trebuchet MS", 8.25F, System.Drawing.FontStyle.Italic, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblKriptPasswordCopy.Location = new System.Drawing.Point(8, 196);
            this.lblKriptPasswordCopy.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.lblKriptPasswordCopy.Name = "lblKriptPasswordCopy";
            this.lblKriptPasswordCopy.Size = new System.Drawing.Size(88, 16);
            this.lblKriptPasswordCopy.TabIndex = 5;
            this.lblKriptPasswordCopy.Text = "tekst je kopiran";
            // 
            // label3
            // 
            this.label3.AutoSize = true;
            this.label3.Font = new System.Drawing.Font("Trebuchet MS", 20.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label3.Location = new System.Drawing.Point(7, 22);
            this.label3.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.label3.Name = "label3";
            this.label3.Size = new System.Drawing.Size(290, 35);
            this.label3.TabIndex = 0;
            this.label3.Text = "Kriptovanje password";
            // 
            // label4
            // 
            this.label4.AutoSize = true;
            this.label4.Font = new System.Drawing.Font("Trebuchet MS", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label4.Location = new System.Drawing.Point(7, 148);
            this.label4.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.label4.Name = "label4";
            this.label4.Size = new System.Drawing.Size(118, 18);
            this.label4.TabIndex = 4;
            this.label4.Text = "Rezultat kriptovanja";
            this.label4.Click += new System.EventHandler(this.label4_Click);
            // 
            // label6
            // 
            this.label6.AutoSize = true;
            this.label6.Font = new System.Drawing.Font("Trebuchet MS", 9.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label6.Location = new System.Drawing.Point(7, 57);
            this.label6.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.label6.Name = "label6";
            this.label6.Size = new System.Drawing.Size(61, 18);
            this.label6.TabIndex = 2;
            this.label6.Text = "Password";
            // 
            // txtRezultatPassword
            // 
            this.txtRezultatPassword.Font = new System.Drawing.Font("Trebuchet MS", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.txtRezultatPassword.Location = new System.Drawing.Point(10, 170);
            this.txtRezultatPassword.Margin = new System.Windows.Forms.Padding(4);
            this.txtRezultatPassword.Name = "txtRezultatPassword";
            this.txtRezultatPassword.ReadOnly = true;
            this.txtRezultatPassword.Size = new System.Drawing.Size(368, 21);
            this.txtRezultatPassword.TabIndex = 3;
            // 
            // Form1
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(7F, 18F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(808, 467);
            this.Controls.Add(this.groupBox1);
            this.Controls.Add(this.gbDekriptovanjePassword);
            this.Controls.Add(this.gbDekriptovanjeDatuma);
            this.Controls.Add(this.gbKriptovanjeDatuma);
            this.Font = new System.Drawing.Font("Trebuchet MS", 9.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.Margin = new System.Windows.Forms.Padding(4);
            this.MaximizeBox = false;
            this.Name = "Form1";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "Forma za kriptovanje/dekriptovanje parametara";
            this.Load += new System.EventHandler(this.Form1_Load);
            this.gbKriptovanjeDatuma.ResumeLayout(false);
            this.gbKriptovanjeDatuma.PerformLayout();
            this.gbDekriptovanjeDatuma.ResumeLayout(false);
            this.gbDekriptovanjeDatuma.PerformLayout();
            this.gbDekriptovanjePassword.ResumeLayout(false);
            this.gbDekriptovanjePassword.PerformLayout();
            this.groupBox1.ResumeLayout(false);
            this.groupBox1.PerformLayout();
            this.ResumeLayout(false);

        }

        #endregion

        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.DateTimePicker dtpDatum;
        private System.Windows.Forms.Label lblDatum;
        private System.Windows.Forms.TextBox txtRezultatKriptovanja;
        private System.Windows.Forms.Label lblRezultatKriptovanja;
        private System.Windows.Forms.GroupBox gbKriptovanjeDatuma;
        private System.Windows.Forms.Label lblDatumCopy;
        private System.Windows.Forms.GroupBox gbDekriptovanjeDatuma;
        private System.Windows.Forms.TextBox txtKriptovanDatum;
        private System.Windows.Forms.Label lblDekriptovanjeDatuma;
        private System.Windows.Forms.Label lblRezultatDekriptovanja;
        private System.Windows.Forms.Label lblKriptovanDatum;
        private System.Windows.Forms.TextBox txtRezultatDekriptovanja;
        private System.Windows.Forms.Button btnDekript;
        private System.Windows.Forms.GroupBox gbDekriptovanjePassword;
        private System.Windows.Forms.Button btnDekriptujPassword;
        private System.Windows.Forms.TextBox txtKriptovanPassword;
        private System.Windows.Forms.Label label5;
        private System.Windows.Forms.Label lblRezultatPassword;
        private System.Windows.Forms.Label label7;
        private System.Windows.Forms.TextBox txtDekirptovanPassword;
        private System.Windows.Forms.Label lblPasswordCopy;
        private System.Windows.Forms.GroupBox groupBox1;
        private System.Windows.Forms.Button btnKriptujPassword;
        private System.Windows.Forms.TextBox txtPassword;
        private System.Windows.Forms.Label lblKriptPasswordCopy;
        private System.Windows.Forms.Label label3;
        private System.Windows.Forms.Label label4;
        private System.Windows.Forms.Label label6;
        private System.Windows.Forms.TextBox txtRezultatPassword;
    }
}

