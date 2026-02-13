namespace Gestion_RDV
{
    partial class FrmRDVPatient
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
            this.textCodePat = new System.Windows.Forms.TextBox();
            this.lblCodePat = new System.Windows.Forms.Label();
            this.btnAnnuler = new System.Windows.Forms.Button();
            this.btnOk = new System.Windows.Forms.Button();
            this.dataGridViewRDV = new System.Windows.Forms.DataGridView();
            this.groupBox2 = new System.Windows.Forms.GroupBox();
            this.textAdrPat = new System.Windows.Forms.TextBox();
            this.label3 = new System.Windows.Forms.Label();
            this.radioF = new System.Windows.Forms.RadioButton();
            this.radioM = new System.Windows.Forms.RadioButton();
            this.label2 = new System.Windows.Forms.Label();
            this.textNomPat = new System.Windows.Forms.TextBox();
            this.textDateNaiss = new System.Windows.Forms.TextBox();
            this.label1 = new System.Windows.Forms.Label();
            this.lblcodeP = new System.Windows.Forms.Label();
            this.groupBox3 = new System.Windows.Forms.GroupBox();
            this.btnDeleterdv = new System.Windows.Forms.Button();
            this.cmbCodeMed = new System.Windows.Forms.ComboBox();
            this.btnAddrdv = new System.Windows.Forms.Button();
            this.lblCodeMed = new System.Windows.Forms.Label();
            this.timerdv = new System.Windows.Forms.DateTimePicker();
            this.daterdv = new System.Windows.Forms.DateTimePicker();
            this.lblHeurerdv = new System.Windows.Forms.Label();
            this.textNumrdv = new System.Windows.Forms.TextBox();
            this.lblDaterdv = new System.Windows.Forms.Label();
            this.lblNumrdv = new System.Windows.Forms.Label();
            this.groupBox1.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dataGridViewRDV)).BeginInit();
            this.groupBox2.SuspendLayout();
            this.groupBox3.SuspendLayout();
            this.SuspendLayout();
            // 
            // groupBox1
            // 
            this.groupBox1.Controls.Add(this.textCodePat);
            this.groupBox1.Controls.Add(this.lblCodePat);
            this.groupBox1.Controls.Add(this.btnAnnuler);
            this.groupBox1.Controls.Add(this.btnOk);
            this.groupBox1.Font = new System.Drawing.Font("Times New Roman", 10.8F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.groupBox1.Location = new System.Drawing.Point(37, 12);
            this.groupBox1.Name = "groupBox1";
            this.groupBox1.Size = new System.Drawing.Size(697, 69);
            this.groupBox1.TabIndex = 3;
            this.groupBox1.TabStop = false;
            this.groupBox1.Text = "SAISIR LA DATE";
            // 
            // textCodePat
            // 
            this.textCodePat.Location = new System.Drawing.Point(271, 23);
            this.textCodePat.Name = "textCodePat";
            this.textCodePat.Size = new System.Drawing.Size(109, 28);
            this.textCodePat.TabIndex = 8;
            // 
            // lblCodePat
            // 
            this.lblCodePat.AutoSize = true;
            this.lblCodePat.Font = new System.Drawing.Font("Times New Roman", 10.2F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblCodePat.Location = new System.Drawing.Point(116, 28);
            this.lblCodePat.Name = "lblCodePat";
            this.lblCodePat.Size = new System.Drawing.Size(120, 19);
            this.lblCodePat.TabIndex = 7;
            this.lblCodePat.Text = "CODE PATIENT";
            // 
            // btnAnnuler
            // 
            this.btnAnnuler.Location = new System.Drawing.Point(549, 23);
            this.btnAnnuler.Name = "btnAnnuler";
            this.btnAnnuler.Size = new System.Drawing.Size(95, 29);
            this.btnAnnuler.TabIndex = 5;
            this.btnAnnuler.Text = "Annuler";
            this.btnAnnuler.UseVisualStyleBackColor = true;
            this.btnAnnuler.Click += new System.EventHandler(this.btnAnnuler_Click);
            // 
            // btnOk
            // 
            this.btnOk.Location = new System.Drawing.Point(419, 22);
            this.btnOk.Name = "btnOk";
            this.btnOk.Size = new System.Drawing.Size(75, 29);
            this.btnOk.TabIndex = 4;
            this.btnOk.Text = "OK";
            this.btnOk.UseVisualStyleBackColor = true;
            this.btnOk.Click += new System.EventHandler(this.btnOk_Click);
            // 
            // dataGridViewRDV
            // 
            this.dataGridViewRDV.AllowUserToOrderColumns = true;
            this.dataGridViewRDV.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.dataGridViewRDV.Location = new System.Drawing.Point(35, 220);
            this.dataGridViewRDV.Name = "dataGridViewRDV";
            this.dataGridViewRDV.ReadOnly = true;
            this.dataGridViewRDV.RowHeadersWidth = 51;
            this.dataGridViewRDV.RowTemplate.Height = 24;
            this.dataGridViewRDV.Size = new System.Drawing.Size(713, 201);
            this.dataGridViewRDV.TabIndex = 4;
            this.dataGridViewRDV.CellContentClick += new System.Windows.Forms.DataGridViewCellEventHandler(this.dataGridViewRDV_CellClick);
            // 
            // groupBox2
            // 
            this.groupBox2.Controls.Add(this.textAdrPat);
            this.groupBox2.Controls.Add(this.label3);
            this.groupBox2.Controls.Add(this.radioF);
            this.groupBox2.Controls.Add(this.radioM);
            this.groupBox2.Controls.Add(this.label2);
            this.groupBox2.Controls.Add(this.textNomPat);
            this.groupBox2.Controls.Add(this.textDateNaiss);
            this.groupBox2.Controls.Add(this.label1);
            this.groupBox2.Controls.Add(this.lblcodeP);
            this.groupBox2.Font = new System.Drawing.Font("Times New Roman", 10.2F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.groupBox2.Location = new System.Drawing.Point(37, 87);
            this.groupBox2.Name = "groupBox2";
            this.groupBox2.Size = new System.Drawing.Size(697, 117);
            this.groupBox2.TabIndex = 6;
            this.groupBox2.TabStop = false;
            this.groupBox2.Text = "INFO PATIENT";
            // 
            // textAdrPat
            // 
            this.textAdrPat.Location = new System.Drawing.Point(530, 33);
            this.textAdrPat.Name = "textAdrPat";
            this.textAdrPat.ReadOnly = true;
            this.textAdrPat.Size = new System.Drawing.Size(142, 27);
            this.textAdrPat.TabIndex = 11;
            // 
            // label3
            // 
            this.label3.AutoSize = true;
            this.label3.Font = new System.Drawing.Font("Times New Roman", 10.2F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label3.Location = new System.Drawing.Point(382, 36);
            this.label3.Name = "label3";
            this.label3.Size = new System.Drawing.Size(81, 19);
            this.label3.TabIndex = 10;
            this.label3.Text = "ADRESSE";
            // 
            // radioF
            // 
            this.radioF.AutoSize = true;
            this.radioF.Cursor = System.Windows.Forms.Cursors.Hand;
            this.radioF.Font = new System.Drawing.Font("Times New Roman", 10.2F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.radioF.Location = new System.Drawing.Point(633, 78);
            this.radioF.Name = "radioF";
            this.radioF.Size = new System.Drawing.Size(39, 23);
            this.radioF.TabIndex = 9;
            this.radioF.Text = "F";
            this.radioF.UseVisualStyleBackColor = true;
            // 
            // radioM
            // 
            this.radioM.AutoSize = true;
            this.radioM.Cursor = System.Windows.Forms.Cursors.Hand;
            this.radioM.Font = new System.Drawing.Font("Times New Roman", 10.2F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.radioM.Location = new System.Drawing.Point(531, 78);
            this.radioM.Name = "radioM";
            this.radioM.Size = new System.Drawing.Size(45, 23);
            this.radioM.TabIndex = 8;
            this.radioM.Text = "M";
            this.radioM.UseVisualStyleBackColor = true;
            // 
            // label2
            // 
            this.label2.AutoSize = true;
            this.label2.Font = new System.Drawing.Font("Times New Roman", 10.2F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label2.Location = new System.Drawing.Point(382, 82);
            this.label2.Name = "label2";
            this.label2.Size = new System.Drawing.Size(50, 19);
            this.label2.TabIndex = 7;
            this.label2.Text = "SEXE";
            // 
            // textNomPat
            // 
            this.textNomPat.Location = new System.Drawing.Point(199, 30);
            this.textNomPat.Name = "textNomPat";
            this.textNomPat.ReadOnly = true;
            this.textNomPat.Size = new System.Drawing.Size(142, 27);
            this.textNomPat.TabIndex = 6;
            // 
            // textDateNaiss
            // 
            this.textDateNaiss.Location = new System.Drawing.Point(199, 74);
            this.textDateNaiss.Name = "textDateNaiss";
            this.textDateNaiss.ReadOnly = true;
            this.textDateNaiss.Size = new System.Drawing.Size(142, 27);
            this.textDateNaiss.TabIndex = 3;
            // 
            // label1
            // 
            this.label1.AutoSize = true;
            this.label1.Font = new System.Drawing.Font("Times New Roman", 10.2F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label1.Location = new System.Drawing.Point(21, 75);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(143, 19);
            this.label1.TabIndex = 1;
            this.label1.Text = "DATE NAISSANCE";
            // 
            // lblcodeP
            // 
            this.lblcodeP.AutoSize = true;
            this.lblcodeP.Font = new System.Drawing.Font("Times New Roman", 10.2F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblcodeP.Location = new System.Drawing.Point(21, 33);
            this.lblcodeP.Name = "lblcodeP";
            this.lblcodeP.Size = new System.Drawing.Size(48, 19);
            this.lblcodeP.TabIndex = 0;
            this.lblcodeP.Text = "NOM";
            // 
            // groupBox3
            // 
            this.groupBox3.Controls.Add(this.btnDeleterdv);
            this.groupBox3.Controls.Add(this.cmbCodeMed);
            this.groupBox3.Controls.Add(this.btnAddrdv);
            this.groupBox3.Controls.Add(this.lblCodeMed);
            this.groupBox3.Controls.Add(this.timerdv);
            this.groupBox3.Controls.Add(this.daterdv);
            this.groupBox3.Controls.Add(this.lblHeurerdv);
            this.groupBox3.Controls.Add(this.textNumrdv);
            this.groupBox3.Controls.Add(this.lblDaterdv);
            this.groupBox3.Controls.Add(this.lblNumrdv);
            this.groupBox3.Font = new System.Drawing.Font("Times New Roman", 10.2F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.groupBox3.Location = new System.Drawing.Point(11, 427);
            this.groupBox3.Name = "groupBox3";
            this.groupBox3.Size = new System.Drawing.Size(752, 117);
            this.groupBox3.TabIndex = 7;
            this.groupBox3.TabStop = false;
            this.groupBox3.Text = "RENDEZ-VOUS";
            // 
            // btnDeleterdv
            // 
            this.btnDeleterdv.Location = new System.Drawing.Point(594, 75);
            this.btnDeleterdv.Name = "btnDeleterdv";
            this.btnDeleterdv.Size = new System.Drawing.Size(143, 30);
            this.btnDeleterdv.TabIndex = 17;
            this.btnDeleterdv.Text = "SUPPRIMER";
            this.btnDeleterdv.UseVisualStyleBackColor = true;
            this.btnDeleterdv.Click += new System.EventHandler(this.btnDeleterdv_Click);
            // 
            // cmbCodeMed
            // 
            this.cmbCodeMed.Font = new System.Drawing.Font("Times New Roman", 10.2F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.cmbCodeMed.FormattingEnabled = true;
            this.cmbCodeMed.Location = new System.Drawing.Point(464, 87);
            this.cmbCodeMed.Name = "cmbCodeMed";
            this.cmbCodeMed.Size = new System.Drawing.Size(99, 27);
            this.cmbCodeMed.TabIndex = 16;
            // 
            // btnAddrdv
            // 
            this.btnAddrdv.Location = new System.Drawing.Point(594, 33);
            this.btnAddrdv.Name = "btnAddrdv";
            this.btnAddrdv.Size = new System.Drawing.Size(143, 30);
            this.btnAddrdv.TabIndex = 15;
            this.btnAddrdv.Text = "ENREGISTRER";
            this.btnAddrdv.UseVisualStyleBackColor = true;
            this.btnAddrdv.Click += new System.EventHandler(this.btnAddrdv_Click);
            // 
            // lblCodeMed
            // 
            this.lblCodeMed.AutoSize = true;
            this.lblCodeMed.Font = new System.Drawing.Font("Times New Roman", 10.2F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblCodeMed.Location = new System.Drawing.Point(312, 93);
            this.lblCodeMed.Name = "lblCodeMed";
            this.lblCodeMed.Size = new System.Drawing.Size(133, 19);
            this.lblCodeMed.TabIndex = 14;
            this.lblCodeMed.Text = "CODE MEDECIN";
            // 
            // timerdv
            // 
            this.timerdv.Font = new System.Drawing.Font("Times New Roman", 10.2F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.timerdv.Format = System.Windows.Forms.DateTimePickerFormat.Time;
            this.timerdv.Location = new System.Drawing.Point(464, 27);
            this.timerdv.Name = "timerdv";
            this.timerdv.Size = new System.Drawing.Size(99, 27);
            this.timerdv.TabIndex = 13;
            // 
            // daterdv
            // 
            this.daterdv.Font = new System.Drawing.Font("Times New Roman", 10.2F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.daterdv.Format = System.Windows.Forms.DateTimePickerFormat.Short;
            this.daterdv.Location = new System.Drawing.Point(165, 87);
            this.daterdv.Name = "daterdv";
            this.daterdv.Size = new System.Drawing.Size(126, 27);
            this.daterdv.TabIndex = 12;
            // 
            // lblHeurerdv
            // 
            this.lblHeurerdv.AutoSize = true;
            this.lblHeurerdv.Font = new System.Drawing.Font("Times New Roman", 10.2F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblHeurerdv.Location = new System.Drawing.Point(312, 33);
            this.lblHeurerdv.Name = "lblHeurerdv";
            this.lblHeurerdv.Size = new System.Drawing.Size(102, 19);
            this.lblHeurerdv.TabIndex = 10;
            this.lblHeurerdv.Text = "HEURE RDV";
            // 
            // textNumrdv
            // 
            this.textNumrdv.Location = new System.Drawing.Point(165, 28);
            this.textNumrdv.Name = "textNumrdv";
            this.textNumrdv.ReadOnly = true;
            this.textNumrdv.Size = new System.Drawing.Size(126, 27);
            this.textNumrdv.TabIndex = 6;
            // 
            // lblDaterdv
            // 
            this.lblDaterdv.AutoSize = true;
            this.lblDaterdv.Font = new System.Drawing.Font("Times New Roman", 10.2F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblDaterdv.Location = new System.Drawing.Point(21, 75);
            this.lblDaterdv.Name = "lblDaterdv";
            this.lblDaterdv.Size = new System.Drawing.Size(87, 19);
            this.lblDaterdv.TabIndex = 1;
            this.lblDaterdv.Text = "DATE RDV";
            // 
            // lblNumrdv
            // 
            this.lblNumrdv.AutoSize = true;
            this.lblNumrdv.Font = new System.Drawing.Font("Times New Roman", 10.2F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblNumrdv.Location = new System.Drawing.Point(21, 33);
            this.lblNumrdv.Name = "lblNumrdv";
            this.lblNumrdv.Size = new System.Drawing.Size(119, 19);
            this.lblNumrdv.TabIndex = 0;
            this.lblNumrdv.Text = "NUMERO RDV";
            // 
            // FrmRDVPatient
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(8F, 16F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(775, 553);
            this.Controls.Add(this.groupBox3);
            this.Controls.Add(this.groupBox2);
            this.Controls.Add(this.dataGridViewRDV);
            this.Controls.Add(this.groupBox1);
            this.Name = "FrmRDVPatient";
            this.Text = "Afficher Les RDV D\'un Patient";
            this.groupBox1.ResumeLayout(false);
            this.groupBox1.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dataGridViewRDV)).EndInit();
            this.groupBox2.ResumeLayout(false);
            this.groupBox2.PerformLayout();
            this.groupBox3.ResumeLayout(false);
            this.groupBox3.PerformLayout();
            this.ResumeLayout(false);

        }

        #endregion

        private System.Windows.Forms.GroupBox groupBox1;
        private System.Windows.Forms.Button btnAnnuler;
        private System.Windows.Forms.Button btnOk;
        private System.Windows.Forms.DataGridView dataGridViewRDV;
        private System.Windows.Forms.GroupBox groupBox2;
        private System.Windows.Forms.TextBox textAdrPat;
        private System.Windows.Forms.Label label3;
        private System.Windows.Forms.RadioButton radioF;
        private System.Windows.Forms.RadioButton radioM;
        private System.Windows.Forms.Label label2;
        private System.Windows.Forms.TextBox textNomPat;
        private System.Windows.Forms.TextBox textDateNaiss;
        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.Label lblcodeP;
        private System.Windows.Forms.TextBox textCodePat;
        private System.Windows.Forms.Label lblCodePat;
        private System.Windows.Forms.GroupBox groupBox3;
        private System.Windows.Forms.Label lblHeurerdv;
        private System.Windows.Forms.TextBox textNumrdv;
        private System.Windows.Forms.Label lblDaterdv;
        private System.Windows.Forms.Label lblNumrdv;
        private System.Windows.Forms.Label lblCodeMed;
        private System.Windows.Forms.DateTimePicker timerdv;
        private System.Windows.Forms.DateTimePicker daterdv;
        private System.Windows.Forms.Button btnAddrdv;
        private System.Windows.Forms.ComboBox cmbCodeMed;
        private System.Windows.Forms.Button btnDeleterdv;
    }
}