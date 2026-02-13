namespace Gestion_RDV
{
    partial class FrmRechercherRDVParDate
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
            this.dataGridViewRDV = new System.Windows.Forms.DataGridView();
            this.btnOk = new System.Windows.Forms.Button();
            this.btnAnnuler = new System.Windows.Forms.Button();
            this.groupBox3 = new System.Windows.Forms.GroupBox();
            this.label5 = new System.Windows.Forms.Label();
            this.textSpecialite = new System.Windows.Forms.TextBox();
            this.lblNomMed = new System.Windows.Forms.Label();
            this.groupBox2 = new System.Windows.Forms.GroupBox();
            this.radioF = new System.Windows.Forms.RadioButton();
            this.radioM = new System.Windows.Forms.RadioButton();
            this.textDateNaiss = new System.Windows.Forms.TextBox();
            this.label2 = new System.Windows.Forms.Label();
            this.label1 = new System.Windows.Forms.Label();
            this.lblcodeP = new System.Windows.Forms.Label();
            this.textNomPat = new System.Windows.Forms.TextBox();
            this.textNomMed = new System.Windows.Forms.TextBox();
            this.dateSearch = new System.Windows.Forms.DateTimePicker();
            this.groupBox1.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dataGridViewRDV)).BeginInit();
            this.groupBox3.SuspendLayout();
            this.groupBox2.SuspendLayout();
            this.SuspendLayout();
            // 
            // groupBox1
            // 
            this.groupBox1.Controls.Add(this.dateSearch);
            this.groupBox1.Controls.Add(this.btnAnnuler);
            this.groupBox1.Controls.Add(this.btnOk);
            this.groupBox1.Font = new System.Drawing.Font("Times New Roman", 10.8F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.groupBox1.Location = new System.Drawing.Point(35, 12);
            this.groupBox1.Name = "groupBox1";
            this.groupBox1.Size = new System.Drawing.Size(697, 69);
            this.groupBox1.TabIndex = 2;
            this.groupBox1.TabStop = false;
            this.groupBox1.Text = "SAISIR LA DATE";
            // 
            // dataGridViewRDV
            // 
            this.dataGridViewRDV.AllowUserToOrderColumns = true;
            this.dataGridViewRDV.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.dataGridViewRDV.Location = new System.Drawing.Point(12, 101);
            this.dataGridViewRDV.Name = "dataGridViewRDV";
            this.dataGridViewRDV.ReadOnly = true;
            this.dataGridViewRDV.RowHeadersWidth = 51;
            this.dataGridViewRDV.RowTemplate.Height = 24;
            this.dataGridViewRDV.Size = new System.Drawing.Size(752, 239);
            this.dataGridViewRDV.TabIndex = 3;
            // 
            // btnOk
            // 
            this.btnOk.Location = new System.Drawing.Point(387, 23);
            this.btnOk.Name = "btnOk";
            this.btnOk.Size = new System.Drawing.Size(75, 29);
            this.btnOk.TabIndex = 4;
            this.btnOk.Text = "OK";
            this.btnOk.UseVisualStyleBackColor = true;
            this.btnOk.Click += new System.EventHandler(this.btnOk_Click);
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
            // groupBox3
            // 
            this.groupBox3.Controls.Add(this.textNomMed);
            this.groupBox3.Controls.Add(this.label5);
            this.groupBox3.Controls.Add(this.textSpecialite);
            this.groupBox3.Controls.Add(this.lblNomMed);
            this.groupBox3.Font = new System.Drawing.Font("Times New Roman", 10.2F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.groupBox3.Location = new System.Drawing.Point(12, 359);
            this.groupBox3.Name = "groupBox3";
            this.groupBox3.Size = new System.Drawing.Size(363, 167);
            this.groupBox3.TabIndex = 4;
            this.groupBox3.TabStop = false;
            this.groupBox3.Text = "MEDECIN";
            // 
            // label5
            // 
            this.label5.AutoSize = true;
            this.label5.Font = new System.Drawing.Font("Times New Roman", 10.2F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label5.Location = new System.Drawing.Point(6, 33);
            this.label5.Name = "label5";
            this.label5.Size = new System.Drawing.Size(48, 19);
            this.label5.TabIndex = 15;
            this.label5.Text = "NOM";
            // 
            // textSpecialite
            // 
            this.textSpecialite.Location = new System.Drawing.Point(200, 82);
            this.textSpecialite.Name = "textSpecialite";
            this.textSpecialite.ReadOnly = true;
            this.textSpecialite.Size = new System.Drawing.Size(140, 27);
            this.textSpecialite.TabIndex = 5;
            // 
            // lblNomMed
            // 
            this.lblNomMed.AutoSize = true;
            this.lblNomMed.Font = new System.Drawing.Font("Times New Roman", 10.2F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblNomMed.Location = new System.Drawing.Point(6, 82);
            this.lblNomMed.Name = "lblNomMed";
            this.lblNomMed.Size = new System.Drawing.Size(99, 19);
            this.lblNomMed.TabIndex = 4;
            this.lblNomMed.Text = "SPECIALITE";
            // 
            // groupBox2
            // 
            this.groupBox2.Controls.Add(this.textNomPat);
            this.groupBox2.Controls.Add(this.radioF);
            this.groupBox2.Controls.Add(this.radioM);
            this.groupBox2.Controls.Add(this.textDateNaiss);
            this.groupBox2.Controls.Add(this.label2);
            this.groupBox2.Controls.Add(this.label1);
            this.groupBox2.Controls.Add(this.lblcodeP);
            this.groupBox2.Font = new System.Drawing.Font("Times New Roman", 10.2F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.groupBox2.Location = new System.Drawing.Point(404, 359);
            this.groupBox2.Name = "groupBox2";
            this.groupBox2.Size = new System.Drawing.Size(360, 167);
            this.groupBox2.TabIndex = 5;
            this.groupBox2.TabStop = false;
            this.groupBox2.Text = "PATIENT";
            // 
            // radioF
            // 
            this.radioF.AutoSize = true;
            this.radioF.Cursor = System.Windows.Forms.Cursors.Hand;
            this.radioF.Font = new System.Drawing.Font("Times New Roman", 10.2F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.radioF.Location = new System.Drawing.Point(288, 119);
            this.radioF.Name = "radioF";
            this.radioF.Size = new System.Drawing.Size(39, 23);
            this.radioF.TabIndex = 5;
            this.radioF.Text = "F";
            this.radioF.UseVisualStyleBackColor = true;
            // 
            // radioM
            // 
            this.radioM.AutoSize = true;
            this.radioM.Cursor = System.Windows.Forms.Cursors.Hand;
            this.radioM.Font = new System.Drawing.Font("Times New Roman", 10.2F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.radioM.Location = new System.Drawing.Point(186, 119);
            this.radioM.Name = "radioM";
            this.radioM.Size = new System.Drawing.Size(45, 23);
            this.radioM.TabIndex = 4;
            this.radioM.Text = "M";
            this.radioM.UseVisualStyleBackColor = true;
            // 
            // textDateNaiss
            // 
            this.textDateNaiss.Location = new System.Drawing.Point(186, 74);
            this.textDateNaiss.Name = "textDateNaiss";
            this.textDateNaiss.ReadOnly = true;
            this.textDateNaiss.Size = new System.Drawing.Size(142, 27);
            this.textDateNaiss.TabIndex = 3;
            // 
            // label2
            // 
            this.label2.AutoSize = true;
            this.label2.Font = new System.Drawing.Font("Times New Roman", 10.2F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label2.Location = new System.Drawing.Point(21, 119);
            this.label2.Name = "label2";
            this.label2.Size = new System.Drawing.Size(50, 19);
            this.label2.TabIndex = 2;
            this.label2.Text = "SEXE";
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
            // textNomPat
            // 
            this.textNomPat.Location = new System.Drawing.Point(185, 30);
            this.textNomPat.Name = "textNomPat";
            this.textNomPat.ReadOnly = true;
            this.textNomPat.Size = new System.Drawing.Size(142, 27);
            this.textNomPat.TabIndex = 6;
            // 
            // textNomMed
            // 
            this.textNomMed.Location = new System.Drawing.Point(200, 30);
            this.textNomMed.Name = "textNomMed";
            this.textNomMed.ReadOnly = true;
            this.textNomMed.Size = new System.Drawing.Size(140, 27);
            this.textNomMed.TabIndex = 16;
            // 
            // dateSearch
            // 
            this.dateSearch.Format = System.Windows.Forms.DateTimePickerFormat.Short;
            this.dateSearch.Location = new System.Drawing.Point(155, 23);
            this.dateSearch.Name = "dateSearch";
            this.dateSearch.Size = new System.Drawing.Size(149, 28);
            this.dateSearch.TabIndex = 6;
            // 
            // FrmRechercherRDVParDate
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(8F, 16F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(776, 532);
            this.Controls.Add(this.groupBox3);
            this.Controls.Add(this.groupBox2);
            this.Controls.Add(this.groupBox1);
            this.Controls.Add(this.dataGridViewRDV);
            this.Name = "FrmRechercherRDVParDate";
            this.Text = "Rechercher RDV Par Date";
            this.groupBox1.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)(this.dataGridViewRDV)).EndInit();
            this.groupBox3.ResumeLayout(false);
            this.groupBox3.PerformLayout();
            this.groupBox2.ResumeLayout(false);
            this.groupBox2.PerformLayout();
            this.ResumeLayout(false);

        }

        #endregion

        private System.Windows.Forms.GroupBox groupBox1;
        private System.Windows.Forms.DataGridView dataGridViewRDV;
        private System.Windows.Forms.Button btnOk;
        private System.Windows.Forms.Button btnAnnuler;
        private System.Windows.Forms.GroupBox groupBox3;
        private System.Windows.Forms.Label label5;
        private System.Windows.Forms.TextBox textSpecialite;
        private System.Windows.Forms.Label lblNomMed;
        private System.Windows.Forms.GroupBox groupBox2;
        private System.Windows.Forms.RadioButton radioF;
        private System.Windows.Forms.RadioButton radioM;
        private System.Windows.Forms.TextBox textDateNaiss;
        private System.Windows.Forms.Label label2;
        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.Label lblcodeP;
        private System.Windows.Forms.TextBox textNomMed;
        private System.Windows.Forms.TextBox textNomPat;
        private System.Windows.Forms.DateTimePicker dateSearch;
    }
}