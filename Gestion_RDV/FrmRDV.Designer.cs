namespace Gestion_RDV
{
    partial class FrmRDV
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
            this.groupBox1 = new System.Windows.Forms.GroupBox();
            this.btnquit = new System.Windows.Forms.Button();
            this.btnclear = new System.Windows.Forms.Button();
            this.btnAddrdv = new System.Windows.Forms.Button();
            this.groupBox4 = new System.Windows.Forms.GroupBox();
            this.daterdv = new System.Windows.Forms.DateTimePicker();
            this.lblheure = new System.Windows.Forms.Label();
            this.lblrdv = new System.Windows.Forms.Label();
            this.groupBox3 = new System.Windows.Forms.GroupBox();
            this.cmbCodeMed = new System.Windows.Forms.ComboBox();
            this.label5 = new System.Windows.Forms.Label();
            this.textSpecialite = new System.Windows.Forms.TextBox();
            this.label4 = new System.Windows.Forms.Label();
            this.textNomMed = new System.Windows.Forms.TextBox();
            this.lblNomMed = new System.Windows.Forms.Label();
            this.groupBox2 = new System.Windows.Forms.GroupBox();
            this.cmbCodePat = new System.Windows.Forms.ComboBox();
            this.radioF = new System.Windows.Forms.RadioButton();
            this.radioM = new System.Windows.Forms.RadioButton();
            this.textNomPat = new System.Windows.Forms.TextBox();
            this.label2 = new System.Windows.Forms.Label();
            this.label1 = new System.Windows.Forms.Label();
            this.lblcodeP = new System.Windows.Forms.Label();
            this.timerdv = new System.Windows.Forms.DateTimePicker();
            this.groupBox1.SuspendLayout();
            this.groupBox4.SuspendLayout();
            this.groupBox3.SuspendLayout();
            this.groupBox2.SuspendLayout();
            this.SuspendLayout();
            // 
            // groupBox1
            // 
            this.groupBox1.Controls.Add(this.btnquit);
            this.groupBox1.Controls.Add(this.btnclear);
            this.groupBox1.Controls.Add(this.btnAddrdv);
            this.groupBox1.Controls.Add(this.groupBox4);
            this.groupBox1.Controls.Add(this.groupBox3);
            this.groupBox1.Controls.Add(this.groupBox2);
            this.groupBox1.Font = new System.Drawing.Font("Times New Roman", 10.8F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.groupBox1.Location = new System.Drawing.Point(12, 16);
            this.groupBox1.Name = "groupBox1";
            this.groupBox1.Size = new System.Drawing.Size(776, 400);
            this.groupBox1.TabIndex = 0;
            this.groupBox1.TabStop = false;
            this.groupBox1.Text = "GESTION DES RENDEZ-VOUS";
            // 
            // btnquit
            // 
            this.btnquit.Location = new System.Drawing.Point(606, 334);
            this.btnquit.Name = "btnquit";
            this.btnquit.Size = new System.Drawing.Size(147, 46);
            this.btnquit.TabIndex = 5;
            this.btnquit.Text = "QUITTER";
            this.btnquit.UseVisualStyleBackColor = true;
            this.btnquit.Click += new System.EventHandler(this.btnquit_Click);
            // 
            // btnclear
            // 
            this.btnclear.Location = new System.Drawing.Point(424, 334);
            this.btnclear.Name = "btnclear";
            this.btnclear.Size = new System.Drawing.Size(147, 46);
            this.btnclear.TabIndex = 4;
            this.btnclear.Text = "NOUVEAU";
            this.btnclear.UseVisualStyleBackColor = true;
            this.btnclear.Click += new System.EventHandler(this.btnclear_Click);
            // 
            // btnAddrdv
            // 
            this.btnAddrdv.Location = new System.Drawing.Point(424, 241);
            this.btnAddrdv.Name = "btnAddrdv";
            this.btnAddrdv.Size = new System.Drawing.Size(329, 57);
            this.btnAddrdv.TabIndex = 3;
            this.btnAddrdv.Text = "AJOUTER RDV";
            this.btnAddrdv.UseVisualStyleBackColor = true;
            this.btnAddrdv.Click += new System.EventHandler(this.btnAddrdv_Click);
            // 
            // groupBox4
            // 
            this.groupBox4.Controls.Add(this.timerdv);
            this.groupBox4.Controls.Add(this.daterdv);
            this.groupBox4.Controls.Add(this.lblheure);
            this.groupBox4.Controls.Add(this.lblrdv);
            this.groupBox4.Font = new System.Drawing.Font("Times New Roman", 10.8F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.groupBox4.Location = new System.Drawing.Point(8, 233);
            this.groupBox4.Name = "groupBox4";
            this.groupBox4.Size = new System.Drawing.Size(353, 147);
            this.groupBox4.TabIndex = 2;
            this.groupBox4.TabStop = false;
            // 
            // daterdv
            // 
            this.daterdv.Format = System.Windows.Forms.DateTimePickerFormat.Short;
            this.daterdv.Location = new System.Drawing.Point(159, 37);
            this.daterdv.Name = "daterdv";
            this.daterdv.Size = new System.Drawing.Size(178, 28);
            this.daterdv.TabIndex = 4;
            // 
            // lblheure
            // 
            this.lblheure.AutoSize = true;
            this.lblheure.Location = new System.Drawing.Point(21, 101);
            this.lblheure.Name = "lblheure";
            this.lblheure.Size = new System.Drawing.Size(111, 20);
            this.lblheure.TabIndex = 3;
            this.lblheure.Text = "HEURE RDV";
            // 
            // lblrdv
            // 
            this.lblrdv.AutoSize = true;
            this.lblrdv.Location = new System.Drawing.Point(21, 45);
            this.lblrdv.Name = "lblrdv";
            this.lblrdv.Size = new System.Drawing.Size(97, 20);
            this.lblrdv.TabIndex = 2;
            this.lblrdv.Text = "DATE RDV";
            // 
            // groupBox3
            // 
            this.groupBox3.Controls.Add(this.cmbCodeMed);
            this.groupBox3.Controls.Add(this.label5);
            this.groupBox3.Controls.Add(this.textSpecialite);
            this.groupBox3.Controls.Add(this.label4);
            this.groupBox3.Controls.Add(this.textNomMed);
            this.groupBox3.Controls.Add(this.lblNomMed);
            this.groupBox3.Font = new System.Drawing.Font("Times New Roman", 10.8F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.groupBox3.Location = new System.Drawing.Point(386, 38);
            this.groupBox3.Name = "groupBox3";
            this.groupBox3.Size = new System.Drawing.Size(384, 167);
            this.groupBox3.TabIndex = 1;
            this.groupBox3.TabStop = false;
            // 
            // cmbCodeMed
            // 
            this.cmbCodeMed.FormattingEnabled = true;
            this.cmbCodeMed.Location = new System.Drawing.Point(227, 26);
            this.cmbCodeMed.Name = "cmbCodeMed";
            this.cmbCodeMed.Size = new System.Drawing.Size(140, 28);
            this.cmbCodeMed.TabIndex = 16;
            this.cmbCodeMed.SelectedIndexChanged += new System.EventHandler(this.cmbCodeMed_SelectedIndexChanged);
            // 
            // label5
            // 
            this.label5.AutoSize = true;
            this.label5.Location = new System.Drawing.Point(6, 33);
            this.label5.Name = "label5";
            this.label5.Size = new System.Drawing.Size(145, 20);
            this.label5.TabIndex = 15;
            this.label5.Text = "CODE MEDECIN";
            // 
            // textSpecialite
            // 
            this.textSpecialite.Location = new System.Drawing.Point(228, 116);
            this.textSpecialite.Name = "textSpecialite";
            this.textSpecialite.ReadOnly = true;
            this.textSpecialite.Size = new System.Drawing.Size(140, 28);
            this.textSpecialite.TabIndex = 7;
            // 
            // label4
            // 
            this.label4.AutoSize = true;
            this.label4.Location = new System.Drawing.Point(6, 118);
            this.label4.Name = "label4";
            this.label4.Size = new System.Drawing.Size(198, 20);
            this.label4.TabIndex = 6;
            this.label4.Text = "SPECIALITE MEDECIN";
            // 
            // textNomMed
            // 
            this.textNomMed.Location = new System.Drawing.Point(227, 72);
            this.textNomMed.Name = "textNomMed";
            this.textNomMed.ReadOnly = true;
            this.textNomMed.Size = new System.Drawing.Size(140, 28);
            this.textNomMed.TabIndex = 5;
            // 
            // lblNomMed
            // 
            this.lblNomMed.AutoSize = true;
            this.lblNomMed.Location = new System.Drawing.Point(6, 74);
            this.lblNomMed.Name = "lblNomMed";
            this.lblNomMed.Size = new System.Drawing.Size(138, 20);
            this.lblNomMed.TabIndex = 4;
            this.lblNomMed.Text = "NOM MEDECIN";
            // 
            // groupBox2
            // 
            this.groupBox2.Controls.Add(this.cmbCodePat);
            this.groupBox2.Controls.Add(this.radioF);
            this.groupBox2.Controls.Add(this.radioM);
            this.groupBox2.Controls.Add(this.textNomPat);
            this.groupBox2.Controls.Add(this.label2);
            this.groupBox2.Controls.Add(this.label1);
            this.groupBox2.Controls.Add(this.lblcodeP);
            this.groupBox2.Font = new System.Drawing.Font("Times New Roman", 10.8F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.groupBox2.Location = new System.Drawing.Point(8, 38);
            this.groupBox2.Name = "groupBox2";
            this.groupBox2.Size = new System.Drawing.Size(353, 167);
            this.groupBox2.TabIndex = 1;
            this.groupBox2.TabStop = false;
            // 
            // cmbCodePat
            // 
            this.cmbCodePat.FormattingEnabled = true;
            this.cmbCodePat.Location = new System.Drawing.Point(186, 33);
            this.cmbCodePat.Name = "cmbCodePat";
            this.cmbCodePat.Size = new System.Drawing.Size(142, 28);
            this.cmbCodePat.TabIndex = 14;
            this.cmbCodePat.SelectedIndexChanged += new System.EventHandler(this.cmbCodePat_SelectedIndexChanged);
            // 
            // radioF
            // 
            this.radioF.AutoSize = true;
            this.radioF.Cursor = System.Windows.Forms.Cursors.Hand;
            this.radioF.Location = new System.Drawing.Point(288, 119);
            this.radioF.Name = "radioF";
            this.radioF.Size = new System.Drawing.Size(40, 24);
            this.radioF.TabIndex = 5;
            this.radioF.Text = "F";
            this.radioF.UseVisualStyleBackColor = true;
            // 
            // radioM
            // 
            this.radioM.AutoSize = true;
            this.radioM.Cursor = System.Windows.Forms.Cursors.Hand;
            this.radioM.Location = new System.Drawing.Point(186, 119);
            this.radioM.Name = "radioM";
            this.radioM.Size = new System.Drawing.Size(46, 24);
            this.radioM.TabIndex = 4;
            this.radioM.Text = "M";
            this.radioM.UseVisualStyleBackColor = true;
            // 
            // textNomPat
            // 
            this.textNomPat.Location = new System.Drawing.Point(186, 74);
            this.textNomPat.Name = "textNomPat";
            this.textNomPat.ReadOnly = true;
            this.textNomPat.Size = new System.Drawing.Size(142, 28);
            this.textNomPat.TabIndex = 3;
            // 
            // label2
            // 
            this.label2.AutoSize = true;
            this.label2.Location = new System.Drawing.Point(21, 119);
            this.label2.Name = "label2";
            this.label2.Size = new System.Drawing.Size(132, 20);
            this.label2.TabIndex = 2;
            this.label2.Text = "SEXE PATIENT";
            // 
            // label1
            // 
            this.label1.AutoSize = true;
            this.label1.Location = new System.Drawing.Point(21, 75);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(129, 20);
            this.label1.TabIndex = 1;
            this.label1.Text = "NOM PATIENT";
            // 
            // lblcodeP
            // 
            this.lblcodeP.AutoSize = true;
            this.lblcodeP.Location = new System.Drawing.Point(21, 33);
            this.lblcodeP.Name = "lblcodeP";
            this.lblcodeP.Size = new System.Drawing.Size(136, 20);
            this.lblcodeP.TabIndex = 0;
            this.lblcodeP.Text = "CODE PATIENT";
            // 
            // timerdv
            // 
            this.timerdv.Format = System.Windows.Forms.DateTimePickerFormat.Time;
            this.timerdv.Location = new System.Drawing.Point(159, 93);
            this.timerdv.Name = "timerdv";
            this.timerdv.Size = new System.Drawing.Size(178, 28);
            this.timerdv.TabIndex = 5;
            // 
            // FrmRDV
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(8F, 16F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(800, 428);
            this.Controls.Add(this.groupBox1);
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedSingle;
            this.MaximizeBox = false;
            this.MinimizeBox = false;
            this.Name = "FrmRDV";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "Gestion des RDV";
            this.groupBox1.ResumeLayout(false);
            this.groupBox4.ResumeLayout(false);
            this.groupBox4.PerformLayout();
            this.groupBox3.ResumeLayout(false);
            this.groupBox3.PerformLayout();
            this.groupBox2.ResumeLayout(false);
            this.groupBox2.PerformLayout();
            this.ResumeLayout(false);

        }

        #endregion

        private System.Windows.Forms.GroupBox groupBox1;
        private System.Windows.Forms.Button btnclear;
        private System.Windows.Forms.Button btnAddrdv;
        private System.Windows.Forms.GroupBox groupBox4;
        private System.Windows.Forms.GroupBox groupBox3;
        private System.Windows.Forms.GroupBox groupBox2;
        private System.Windows.Forms.Button btnquit;
        private System.Windows.Forms.Label lblcodeP;
        private System.Windows.Forms.TextBox textNomPat;
        private System.Windows.Forms.Label label2;
        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.RadioButton radioF;
        private System.Windows.Forms.RadioButton radioM;
        private System.Windows.Forms.TextBox textSpecialite;
        private System.Windows.Forms.Label label4;
        private System.Windows.Forms.TextBox textNomMed;
        private System.Windows.Forms.Label lblNomMed;
        private System.Windows.Forms.ComboBox cmbCodePat;
        private System.Windows.Forms.ComboBox cmbCodeMed;
        private System.Windows.Forms.Label label5;
        private System.Windows.Forms.Label lblheure;
        private System.Windows.Forms.Label lblrdv;
        private System.Windows.Forms.DateTimePicker daterdv;
        private System.Windows.Forms.DateTimePicker timerdv;
    }
}